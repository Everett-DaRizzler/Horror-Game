Shader "Alder/Water on window glass"
{
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent" }
        Pass
        {
            Name "Cool pane"
            ZWrite Off ZTest LEqual Cull Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Water
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassSampling.hlsl"
            float4 _ARGlassClimate;
            float _ARStreakWet;

            struct Varyings {float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1;};
            Varyings Vert(float3 vertex:POSITION,float3 n:NORMAL)
            {
                Varyings s;
                float3 p=TransformObjectToWorld(vertex);
                s.pos=TransformWorldToHClip(p);
                s.world=GetAbsolutePositionWS(p);
                s.normal=TransformObjectToWorldNormal(n);
                return s;
            }
            // Rain remains in the frame of the actual window. Small round
            // droplets cling until a wandering downhill rivulet passes.
            float3 random3(float2 id)
            {
                float3 p=frac(id.xyx*float3(.1031,.11369,.13787));
                p+=dot(p,p.yzx+19.19);
                return frac((p.xxy+p.yzz)*p.zyx);
            }
            float3 beads(float2 p,float t)
            {
                float2 tile=floor(p);
                float3 j=random3(tile);
                float2 u=frac(p)-.5-(j.xy-.5)*.6;
                u.y*=.88;
                float cycle=frac(.155*t+j.z);
                float size=lerp(.067,.224,j.x*j.y)*smoothstep(.01,.24,cycle)*(1-.39*smoothstep(.82,1,cycle));
                float e=clamp(fwidth(u.x)*.42,.012,.096);
                float a=1-smoothstep(size-e,size+e,length(u));
                return float3(clamp(u/max(.045,size),-1,1)*a,a);
            }
            float4 slide(float2 p,float time)
            {
                float column=floor(p.x);
                float3 scatter=random3(float2(column,6.21));
                float speed=.21+.46*scatter.y;
                float flow=time*speed+scatter.x*154;
                float f=flow+.028*sin(12*flow)+.025*sin(5.65*flow);
                float y=frac(p.y+f)-.22;
                float wiggle=.033*sin(13*p.y+column*52)+.063*sin(p.y*4.13+column*2.61);
                float x=frac(p.x)-.161-.68*scatter.z-wiggle;
                float r=.087+scatter.x*.076;
                float w=clamp(fwidth(x)*.34,.007,.076);
                float bead=1-smoothstep(r-w,r+w,length(float2(x,y*5.6)));
                float trail=(1-smoothstep(.001,.044+w,abs(x)))*smoothstep(-.01,.012,y)*(1-smoothstep(.05,.68,y));
                float a=max(bead,trail*.71)*(1-smoothstep(.76,.86,scatter.x));
                return float4(a*clamp(float2(x,y*5.6)/r,-1,1),a,trail);
            }
            float4 Water(Varyings i):SV_Target
            {
                float3 delta=i.world-_WorldSpaceCameraPos;
                float dist=length(delta);
                if(dist>17)return 0;
                float2 uv=i.pos.xy*_ScreenSize.zw;
                float2 plane=float2(abs(i.normal.x)>abs(i.normal.z)?i.world.z:i.world.x,i.world.y);
                float time=_ARGlassClimate.x;
                float4 run=slide(plane*float2(13.3,2.23),time*.58);
                float3 film=beads(plane*24,time);
                film+=beads(plane*53.71+281,time*.87)*.71*(1-smoothstep(2,6.5,dist));
                film*=1-saturate(run.w*1.21);
                float2 grad=film.xy+run.xy;
                float wet=saturate(film.z+run.z);
                float pixel=clamp(8.9/max(.63,dist),1.5,8.7);
                float2 shift=pixel*float2(grad.x,-grad.y)*_ScreenSize.zw;
                float3 scene=CustomPassSampleCameraColor(uv+shift,1.2*wet);
                // A glint from the overcast sky and a small, much sharper one
                // from the wearer’s torch, restricted to its central patch.
                float sun=saturate(.73-abs(grad.x+.32)-abs(grad.y-.44));
                float down=saturate(.65-abs(grad.x-.26)-abs(grad.y+.49));
                float glint=sun*sun+.69*down*down;
                float facing=saturate(1-8.5*dot(uv-.5,uv-.5));
                float torch=_ARGlassClimate.w*facing;
                float3 sky=lerp(float3(.36,.505,.69),float3(.032,.057,.086),_ARGlassClimate.y);
                float3 sheen=(sky+(torch+scene)*float3(1.15,.89,.61))*glint;
                float light=1-smoothstep(4,17,dist);
                float weight=wet*_ARGlassClimate.z*light*_ARStreakWet;
                return float4(scene*(.69-.23*grad.y)+sheen*1.23,.84*saturate(weight));
            }
            ENDHLSL
        }
    }
}
