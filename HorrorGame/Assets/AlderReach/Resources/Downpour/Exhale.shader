Shader "Alder/Exhale"
{
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "RenderType"="Transparent" "Queue"="Transparent+7" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha, Zero One
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Shade
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            struct Varyings { float4 pos:SV_POSITION; float4 uv:TEXCOORD0; float2 light:TEXCOORD1; };
            Varyings Vert(float3 positionOS:POSITION, float4 puff:TEXCOORD0, float2 light:TEXCOORD1)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(positionOS);
                o.uv = puff;
                o.light = light;
                return o;
            }
            float HashAir(float2 p)
            {
                float3 a = frac(p.xyx * float3(.1879,.2147,.1937));
                a += dot(a,a.yzx + 21.53);
                return frac((a.x + a.y) * a.z);
            }
            float Curl(float2 p)
            {
                float2 f = frac(p);
                f = f*f*(3-2*f);
                p = floor(p);
                return lerp(lerp(HashAir(p),HashAir(p+float2(1,0)),f.x),
                    lerp(HashAir(p+float2(0,1)),HashAir(p+1),f.x),f.y);
            }
            float4 Shade(Varyings i):SV_Target
            {
                float2 p = i.uv.xy;
                float age = i.uv.w;
                float2 swirl = p*2.25 + i.uv.z + float2(-age*.56,age*.7);
                float billow = Curl(swirl);
                float thread = Curl(swirl*2.7 + 2*billow - age*.87);
                float fade = saturate(1-dot(p,p));
                float mist = fade*fade * smoothstep(.15,.86,billow*.66 + thread*.34);
                float3 tint = lerp(float3(.29,.335,.39),float3(.048,.067,.095),i.light.y);
                return float4(tint, mist*i.light.x);
            }
            ENDHLSL
        }
    }
}
