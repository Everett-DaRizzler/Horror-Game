Shader "Alder/Passing Front"
{
    Properties { _Lattice ("Noise",2D)="gray"{} }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "RenderType"="Transparent" "Queue"="Transparent-20" }
        Pass
        {
            Name "Scud"
            Tags { "LightMode"="ForwardOnly" }
            ZWrite Off ZTest LEqual Cull Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Shade
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            TEXTURE2D(_Lattice); SAMPLER(sampler_Lattice);
            float _Minutes, _Night;
            struct Varyings { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            Varyings Vert(float3 vertexOS:POSITION)
            {
                Varyings v;
                v.ray=mul((float3x3)UNITY_MATRIX_M,vertexOS);
                v.pos=TransformWorldToHClip(TransformObjectToWorld(vertexOS));
                #if UNITY_REVERSED_Z
                v.pos.z=0.000001*v.pos.w;
                #else
                v.pos.z=0.999999*v.pos.w;
                #endif
                return v;
            }
            float2 cellRG(float2 p)
            {
                float2 f=frac(p);
                float2 uv=(floor(p)+f*f*(3-2*f)+.5)/256;
                return SAMPLE_TEXTURE2D_LOD(_Lattice,sampler_Lattice,uv,0).rg-.5;
            }
            float2 octave(float2 p)
            {
                const float2x2 m=float2x2(1.68,-1.18,1.18,1.68);
                float2 s=0;
                float amp=.63;
                [unroll] for(int j=0;j<7;j++){
                    s+=cellRG(p)*amp;
                    p=mul(m,p)+float2(2.18,5.86);
                    amp*=.554;
                }
                return s;
            }
            float4 Shade(Varyings v):SV_Target
            {
                float3 ray=normalize(v.ray);
                // Two wind speeds at different elevations. Foreshorten the low,
                // ragged underside toward the vanishing point of the valley.
                float h=max(0,ray.y);
                float2 uv=ray.xz/(.36+h);
                float2 wind=float2(.38,-.108)*_Minutes;
                float2 p=uv*float2(3.8,5.9)+wind+float2(31.2,-14.5);
                float2 warp=octave(p*.83+wind*.37);
                float2 veil=octave(p*2+1.63*warp);
                float2 edge=octave(p*4.21+warp*2.97+wind*1.14);
                float top=.76*warp.r+.55*veil.g+.18*edge.r;
                float base=.72*warp.g+.48*veil.r+.19*edge.g;
                float shaft=pow(saturate(dot(ray,normalize(float3(.48,.47,.83)))),5);
                float hole=smoothstep(-.18,.43,top+.17*shaft-.08*h);
                float scud=smoothstep(.012,.32,base-.04*h);
                float silver=pow(saturate(1-abs(base-.014)*7),2)*hole;
                float amber=saturate(shaft*.75+.62*veil.r-.13)*(1-.62*_Night);
                float3 shade=lerp(float3(.046,.067,.103),float3(.089,.093,.148),saturate(.37+warp.r*1.4));
                float3 glint=lerp(float3(.244,.332,.401),float3(.418,.304,.264),amber);
                float3 mid=lerp(shade,glint,hole);
                mid+=silver*float3(.055,.057,.077);
                mid=lerp(mid,shade*(.62+.37*edge.g),scud*.89);
                mid*=lerp(float3(1,1,1),float3(.184,.211,.25),_Night);
                return float4(mid,.82*smoothstep(.115,.52,h));
            }
            ENDHLSL
        }
    }
}
