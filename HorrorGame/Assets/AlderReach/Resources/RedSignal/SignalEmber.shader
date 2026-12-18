Shader "Alder/Signal ember"
{
    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "Queue" = "Transparent+42" "RenderType" = "Transparent" }
        Pass
        {
            Name "ForwardOnly"
            Tags { "LightMode" = "ForwardOnly" }
            ZWrite Off
            ZTest LEqual
            Cull Off
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

            struct InVertex { float3 positionOS : POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };
            struct Varying { float4 positionCS : SV_POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };
            Varying Vert(InVertex i)
            {
                Varying o;
                o.positionCS = TransformObjectToHClip(i.positionOS);
                o.color = i.color;
                o.uv = i.uv;
                return o;
            }
            // The source and scattering profiles are premultiplied by hand.
            // A zero alpha gives pure additive light. A nonzero alpha gives
            // particulate smoke, with soft noise broken up by the wind.
            float Hash(float2 p)
            {
                float3 a = frac(float3(p.xyx) * .1031);
                a += dot(a, a.yzx + 33.33);
                return frac((a.x + a.y) * a.z);
            }
            float Noise(float2 p)
            {
                float2 f = frac(p); p = floor(p); f = f*f*(3.-2.*f);
                return lerp(lerp(Hash(p),Hash(p+float2(1,0)),f.x),
                            lerp(Hash(p+float2(0,1)),Hash(p+1.),f.x),f.y);
            }
            float4 Frag(Varying i) : SV_Target
            {
                float2 uv = i.uv.xy;
                float t = i.uv.z;
                float q = dot(uv,uv);
                if (t < -.5) q = uv.x*uv.x;
                float a = saturate(1.-q);
                float weight = a*a;
                if (t > .5 && t < 1.5)
                {
                    // Diffuse angular glow with a narrow shoulder.
                    weight = weight / (1.+34.*q);
                }
                else if (t >= 1.5)
                {
                    float2 u = uv*3.6+float2(0.32,0.7)*_Time.y+t;
                    float n = .66*Noise(u)+.34*Noise(2.91*u+7.);
                    weight = saturate(1.2-q*1.6+n*.56)*smoothstep(.19,.84,n)*a;
                }
                return i.color*weight;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
