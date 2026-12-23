Shader "Alder/Storm light"
{
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "RenderType"="Transparent" "Queue"="Transparent+12" }
        Pass
        {
            Name "Runoff"
            Tags { "LightMode"="ForwardOnly" }
            ZWrite Off ZTest LEqual Cull Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Shade
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            float4 _Street[4],_Bezel,_Beam;
            float _Night,_Wave,_ARShutter;
            struct Varyings { float4 pos:SV_POSITION; float4 light:TEXCOORD0; float3 uv:TEXCOORD1; };
            Varyings Vert(float3 vertexOS:POSITION,float2 uv:TEXCOORD0)
            {
                Varyings o;
                float3 world=TransformObjectToWorld(vertexOS);
                o.pos=TransformWorldToHClip(world);
                float3 p=GetAbsolutePositionWS(world);
                float d=length(p-_WorldSpaceCameraPos);
                float scatter=0;
                [unroll] for(int i=0;i<4;i++)
                {
                    float3 v=p-_Street[i].xyz;
                    float amount=saturate(1-dot(v,v)*.0105);
                    scatter+=_Street[i].w*amount*amount*(1-smoothstep(.14,1.8,v.y));
                }
                float3 offset=p-_Bezel.xyz;
                float focus=dot(offset,_Beam.xyz)*rsqrt(max(.001,dot(offset,offset)));
                float cone=smoothstep(_Beam.w,.96,focus)*_Bezel.w*saturate(1-dot(offset,offset)*.005);
                float3 lamp=lerp(float3(.324,.382,.453),float3(.073,.108,.173),_Night)
                          +float3(.85,.488,.196)*scatter+float3(.52,.44,.325)*cone;
                float wet=smoothstep(.53,1.9,d)*(1-.56*smoothstep(13,66,d));
                o.uv=float3(uv,d);
                o.light=float4(lamp,wet*(1+.29*cone+.6*scatter));
                return o;
            }
            float4 Shade(Varyings i):SV_Target
            {
                float2 uv=i.uv.xy;
                float alpha;
                if(_Wave>.5){
                    // The receding slope and leading lip catch the sky at
                    // different angles. Break the ring where it loses energy.
                    float h=2*uv.x-1;
                    float lip=exp2(-38*(h-.28)*(h-.28));
                    float back=exp2(-24*(h+.44)*(h+.44));
                    alpha=(lip*.232+back*.114)*(1-uv.y)*(1-uv.y*.63);
                    i.light.rgb*=lerp(.23,.92,smoothstep(-.24,.45,h));
                }
                else{
                    float gutter=step(1.5,uv.y);
                    uv.y-=gutter*2;
                    float x=uv.x*8;
                    float profile=saturate(1-abs(frac(x)*2-1));
                    float tip=saturate(uv.y*5)*saturate((1-uv.y)*8);
                    float glint=exp2(-94*(uv.y-.74)*(uv.y-.74));
                    alpha=profile*tip*(.187+.066*floor(x))*(.81+.64*glint);
                    if(_ARShutter>.5){
                        float farSide=smoothstep(1.1,7.3,i.uv.z);
                        float window=saturate(.48+glint*.67+.26*gutter);
                        alpha*=window*(.16+farSide*.63+.27*gutter);
                    }
                }
                return float4(i.light.rgb,saturate(i.light.a*alpha));
            }
            ENDHLSL
        }
    }
}
