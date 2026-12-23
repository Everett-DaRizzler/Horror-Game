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
            ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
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
            // Trace the unit direction to successive forest belts outside the
            // playable terrain. Intersections are anchored to the valley centre
            // so the skyline shifts correctly between the road and lookout.
            float3 spur(float3 eye,float3 ray,float radius,float peak,float seed,float3 behind,float distance)
            {
                float2 dir=normalize(ray.xz+.000001);
                float b=dot(eye.xz,dir);
                float t=sqrt(max(1,b*b-dot(eye.xz,eye.xz)+radius*radius))-b;
                float2 site=eye.xz+dir*t;
                float height=eye.y+t*ray.y/max(.01,length(ray.xz));
                float2 n=site*.00127+seed;
                float slope=octave(n).r;
                float ridge=peak*(1+.78*slope+.31*cellRG(n*.5).y)+78*cellRG(n*1.63).y;
                float2 q=site*.161;
                float2 tips=cellRG(q);
                float needles=cellRG(q*2.11).x;
                float cut=ridge+tips.y*12+needles*9;
                float edge=1-smoothstep(-1.7,1.7,height-cut);
                float fromTop=saturate((cut-height)/max(78,.72*peak));
                float clump=cellRG(n*8.5+height*.0027).x;
                float2 bark=cellRG(q+height*.046);
                float2 fine=cellRG(q*2.3+float2(height*.054,height*.14));
                float pine=.19*bark.y+.14*fine.x+.27*clump+.37*slope;
                float3 wood=lerp(float3(.026,.043,.069),float3(.101,.151,.208),distance)
                           *(.89+pine*.57+.58*fromTop);
                float2 curl=octave(site*.006+float2(_Minutes*.41+seed+height*.002,height*.023));
                float vapor=smoothstep(-.05,.35,curl.x+.24*curl.y+.19*fromTop-.16);
                float3 mist=float3(.148,.216,.29)*(.82+.31*curl.y);
                wood=lerp(wood,mist,.63*vapor+.19*fromTop);
                return lerp(behind,wood,edge);
            }
            float4 Shade(Varyings v):SV_Target
            {
                float3 ray=normalize(v.ray);
                float z=LinearEyeDepth(LoadCameraDepth((uint2)v.pos.xy),_ZBufferParams);
                if(z<42)return 0;
                float range=z/max(.03,abs(mul((float3x3)UNITY_MATRIX_V,ray).z));
                float3 eye=_WorldSpaceCameraPos;
                float3 dusk=lerp(float3(1,1,1),float3(.126,.168,.22),_Night);
                // Wisps caught between the lower trees. No extra fog on nearby
                // clues, glass, character or structures, even when looking up.
                float2 hollow=(eye.xz+ray.xz*min(201,range*.65))*.012;
                float2 mistUV=hollow+float2(_Minutes*.47,(eye.y+ray.y*171)*.031);
                float fogBand=octave(mistUV).r+.34*cellRG(mistUV*.34).y;
                float fog=smoothstep(-.045,.38,fogBand)*smoothstep(42,158,range);
                float3 haze=dusk*float3(.158,.21,.259);
                if(range<155)return float4(haze,.225*fog);
                // Two wind speeds at different elevations. Foreshorten the low,
                // ragged underside toward the vanishing point of the valley.
                float h=max(0,ray.y);
                float2 uv=ray.xz/(.30+h);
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
                float3 silverSky=mid*float3(.86,.98,1.09)+float3(.036,.046,.058);
                float3 farCloud=lerp(float3(.193,.252,.318),silverSky,smoothstep(.045,.34,h));
                if(h<.48){
                    farCloud=spur(eye,ray,3610,657,16.4,farCloud,.96);
                    farCloud=spur(eye,ray,2310,314,23.6,farCloud,.55);
                    farCloud=spur(eye,ray,1520,132,37.5,farCloud,.22);
                }
                float viewHeight=eye.y+ray.y*704;
                float lower=1-smoothstep(14,127,viewHeight);
                float lowMist=saturate(.08+.39*lower+fog*.37+.27*veil.r);
                float3 behind=lerp(farCloud*dusk,haze,lowMist);
                // Thin, moving stratus intersects only distant air. Its lower
                // and upper edges break up differently along the valley.
                float3 sampleA=eye+ray*561;
                float2 air=sampleA.xz*.0047+float2(.53,-.14)*_Minutes;
                float2 upper=air*float2(1.8,.94)+sampleA.y*.0071;
                float oxbow=cellRG(upper).r;
                float band=sampleA.y-132-28*oxbow;
                float2 wisp=octave(air*1.74+float2(band*.0032,band*.026));
                float layer=exp2(-band*band*.00093)*smoothstep(-.22,.47,wisp.r+.33*oxbow);
                float lowerCloud=exp2(-.0022*(band+46)*(band+46))*smoothstep(-.18,.33,wisp.g-.18*oxbow);
                float rising=smoothstep(31,129,eye.y);
                behind=lerp(behind,dusk*float3(.227,.279,.329),(.69*layer+.48*lowerCloud)*rising);
                behind+=dusk*float3(.031,.029,.027)*saturate(.72+veil.r*.46)*(1-rising);
                float influence=smoothstep(155,525,range);
                influence*=lerp(.14,.94,smoothstep(-.034,.094,ray.y+.00042*eye.y));
                return float4(lerp(haze,behind,influence),max(.225*fog,influence));
            }
            ENDHLSL
        }
    }
}
