Shader "Hidden/Alder/Water underfoot"
{
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" }
        Pass
        {
            Name "Tread"
            Cull Off ZWrite Off ZTest Always ColorMask RGB
            // Modulate the light already on the tiles, rug or boards. There
            // is no luminous footprint when the room or torch switches off.
            Blend DstColor Zero
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Sole
            #pragma fragment Transfer
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/NormalBuffer.hlsl"

            float4 _ARTreadOrigin[48]; // centre in world space and fade
            float4 _ARTreadPlane[48];  // floor normal and left/right sign
            float4 _ARTreadToe[48];    // direction and transferred water

            struct Output
            {
                float4 pos : SV_POSITION;
                nointerpolation float4 origin : TEXCOORD0;
                nointerpolation float4 plane : TEXCOORD1;
                nointerpolation float4 toe : TEXCOORD2;
            };

            Output Sole(uint vertex : SV_VertexID)
            {
                const float2 corners[6] = { float2(-1,-1),float2(1,-1),float2(1,1),
                                           float2(1,1),float2(-1,1),float2(-1,-1) };
                Output v;
                uint index = vertex / 6;
                v.origin = _ARTreadOrigin[index];
                v.plane = _ARTreadPlane[index];
                v.toe = _ARTreadToe[index];
                float3 right = cross(v.plane.xyz,v.toe.xyz);
                float2 unit = corners[vertex % 6];
                float3 bound = v.origin.xyz + right * (.104 * unit.x) + v.toe.xyz * (.202 * unit.y);
                v.pos = TransformWorldToHClip(GetCameraRelativePositionWS(bound));
                return v;
            }

            float stain(float2 p)
            {
                float3 a = frac(p.xyx * float3(.1213,.1097,.1073));
                a += dot(a,a.yzx + 23.17);
                return frac((a.x+a.y)*a.z);
            }

            float grain(float2 p)
            {
                float2 k = floor(p), f = frac(p);
                f = f*f*(3-2*f);
                return lerp(lerp(stain(k),stain(k+float2(1,0)),f.x),
                            lerp(stain(k+float2(0,1)),stain(k+1),f.x),f.y);
            }

            float4 Transfer(Output i) : SV_Target
            {
                uint2 pixel = (uint2)i.pos.xy;
                float depth = LoadCameraDepth(pixel);
                float3 surface = ComputeWorldSpacePosition(i.pos.xy*_ScreenSize.zw, depth, UNITY_MATRIX_I_VP);
                float3 delta = surface - GetCameraRelativePositionWS(i.origin.xyz);
                float3 up = i.plane.xyz, along = i.toe.xyz;
                float2 mm = 1000 * float2(dot(delta,cross(up,along)),dot(delta,along));
                mm.y += 68;
                float pixelSize = max(length(ddx(mm)),length(ddy(mm)));

                // Clip in receiver space. A boot, table leg, wall, or a gap
                // between stairs cannot inherit an impression from below.
                NormalData receiver;
                DecodeFromNormalBuffer(pixel,receiver);
                float plane = 1 - smoothstep(.023,.057,abs(dot(up,delta)));
                plane *= smoothstep(.68,.9,dot(up,receiver.normalWS));
                clip(plane - .001);
                clip(min(89-abs(mm.x), 164-abs(mm.y-68)));

                // Widths sampled from Clothing.Boot's shoeWidth spline at the
                // thirteen lug stations, in mm. Stations 4 and 5 form the arch.
                const float widths[13] = {
                    45.041,53.203,55.077,55.935,55.347,53.18,52.017,
                    55.544,60.588,63.545,64.993,62.101,54.217
                };
                int row = clamp((int)floor((mm.y+69)/21.9+.5),0,12);
                float z = -69+21.9*row;
                float halfWidth = widths[row];
                float offset = 6*smoothstep(28,160,z) - 3*smoothstep(164,220,z);
                float x = abs(mm.x - i.plane.w*offset);
                float pad = halfWidth*.429;
                float dx = (x/pad - 1.073)/.912;
                float dz = (mm.y-z-3.2*dx)/(7.65*.912);
                float2 square = float2(dx*dx,dz*dz);
                float contour = sqrt(sqrt(dot(square,square))) - 1;
                float feet = row < 4 || row > 5 ? 1 : 0;

                // Fibres wick moisture away from the contact pressure. Thin
                // deposits become broken areas before the edges evaporate.
                float water = i.toe.w;
                float2 seed = frac(i.origin.xz*float2(3.14,7.107))*101.9;
                float pool = grain(mm*.041+seed);
                float speckle = grain(mm*.167+seed);
                float grit = lerp(grain(mm*.51-seed),.5,smoothstep(.9,4,pixelSize));
                float density = pool*.33 + speckle*.42 + grit*.25;
                float pressure = .5 + water*.58 + (density-.5)*1.13;
                float dye = saturate(pressure + i.origin.w*.30 - .20);
                float edge = contour + .57*(.52-density) + .14*(1-water);
                float aa = clamp(pixelSize*.073,.067,.67);
                float lug = (1-smoothstep(-aa,aa,edge))*feet;
                float ring = (1-smoothstep(.02,.31+aa,abs(edge)))*feet;
                float runoff = 1 - smoothstep(-5,5,x-halfWidth*.956);
                runoff *= smoothstep(-88,-63,mm.y)*(1-smoothstep(174,222,mm.y));
                runoff *= .16 + .84*smoothstep(5,37,abs(mm.y-31));
                float dots = smoothstep(.65,.87,density)*(1-smoothstep(0,15,x-halfWidth));
                float ink = saturate(.81*lug + .21*runoff*water + .23*dots);
                float wet = sqrt(water) * i.origin.w * dye * plane;
                float3 eye = GetCameraRelativePositionWS(_WorldSpaceCameraPos);
                float grazing = 1-saturate(dot(up,normalize(eye-surface)));
                float rim = ring*(.25+.75*speckle)*(.22+grazing*grazing);
                float3 attenuation = float3(.72,.69,.655)*ink;
                float3 glimmer = float3(.29,.36,.42)*(rim + .44*ink*grazing*grazing);
                return float4(1 + wet*(glimmer-attenuation),1);
            }
            ENDHLSL
        }
    }
}
