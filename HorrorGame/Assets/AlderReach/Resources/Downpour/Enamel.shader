Shader "Alder/Storm on enamel"
{
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent" }
        Pass
        {
            Name "Salt, fibre and oxides"
            ZWrite Off ZTest LEqual Cull Off Blend One SrcAlpha ColorMask RGB
            Offset -0.3, -0.65
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Surface
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            float _ARFinish;
            float4 _ARGlassClimate,_ARCageLamp;
            struct Varyings {float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float2 uv:TEXCOORD2;};
            Varyings Vert(float3 vertex:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0)
            {
                Varyings s;
                float3 p=TransformObjectToWorld(vertex);
                s.pos=TransformWorldToHClip(p);
                s.world=GetAbsolutePositionWS(p);
                s.normal=TransformObjectToWorldNormal(n);
                s.uv=uv;
                return s;
            }
            float hash(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1271,.0973,.1532));
                q+=dot(q,q.zyx+25.83);
                return frac((q.x+q.y)*q.z);
            }
            float field(float2 p)
            {
                float2 g=floor(p),a=frac(p);
                a=a*a*(3.-2.*a);
                return lerp(lerp(hash(g),hash(g+float2(1,0)),a.x),
                            lerp(hash(g+float2(0,1)),hash(g+1),a.x),a.y);
            }
            float4 Surface(Varyings i):SV_Target
            {
                float3 p=i.world;
                float3 n=abs(i.normal);
                float d=distance(p,_WorldSpaceCameraPos);
                float range=1-smoothstep(11,24,d);
                float2 s=n.y>.74?p.xz:n.x>n.z?p.zy:p.xy;
                float2 v=i.pos.xy*_ScreenSize.zw-.5;
                float torch=_ARGlassClimate.w*saturate(1-8*dot(v,v));
                float lit=lerp(1,.062,_ARGlassClimate.y)+torch*.88;
                float coarse=field(s*5.3);
                float grain=field(s*137.81+coarse*2.81);
                float rust=field(s*37.23+grain*.48);
                float fleck=field(s*421.71);
                float drip=field(s*float2(85.3,3.12)+.58*coarse);
                float enamel=field(s*float2(211.4,12.6)+coarse*4.2);
                float chalk=smoothstep(.74,.98,grain*.74+rust*.26);
                float flake=smoothstep(.69,.795,coarse*.32+rust*.32+grain*.2+fleck*.16);
                float pits=smoothstep(.735,.91,grain*.49+fleck*.51);
                float wet=pow(saturate(.52*grain+.35*enamel+.32*fleck),12)*_ARGlassClimate.z;
                float scale=1-smoothstep(.0035,.018,length(fwidth(s)));
                float3 glint=float3(.51,.582,.61)*wet*scale;
                float mask=saturate(.94+(drip-.58)*.6+(grain-.62)*.34);
                float3 colour=float3(.21,.095,.026)*flake+float3(.059,.049,.024)*chalk;
                if(_ARFinish>6.5)
                {
                    // Gravity draws fine runnels from the exposed welds, cutting
                    // across the broader scale of pitting in old outdoor paint.
                    float column=field(s*float2(53.3,.95)+float2(grain*.045,.4));
                    float groove=field(s*float2(19.3,1.35)+float2(coarse*.11,2.8));
                    float channel=smoothstep(.59,.83,column*.66+drip*.34);
                    float current=field(s*float2(163,6.2)+float2(coarse,.93*_ARGlassClimate.x));
                    float chip=smoothstep(.658,.745,.21*fleck+.25*grain+.38*rust+.16*groove);
                    float3 eye=normalize(_WorldSpaceCameraPos-p);
                    float3 N=normalize(i.normal);
                    float3 offset=_ARCageLamp.xyz-p;
                    float near=_ARCageLamp.w/(1+.21*dot(offset,offset));
                    float3 beam=normalize(eye+normalize(offset));
                    float highlight=pow(abs(dot(N,beam)),53);
                    float level=abs(dot(N,normalize(offset)));
                    float side=saturate(.63+.33*N.y-.29*N.x);
                    float damp=.055*current*channel+.17*wet;
                    float grainLight=saturate(pits*.42+grain*.39+enamel*.19);
                    float3 amber=float3(1,.475,.143)*near;
                    float3 zinc=float3(.315,.404,.504)*lit;
                    float3 pool=lerp(.07,.94,grainLight)*(zinc*side+amber*.29);
                    mask=saturate(.89+.34*(grain-.58)+.26*(rust-.53)-.19*channel-.19*groove);
                    colour=pool*damp+float3(.19,.071,.023)*chip*(.34+grain);
                    if(_ARFinish<8.5)
                    {
                        mask*=1-.79*chip;
                        colour+=pool*(.18*chalk+.055*current*channel+.82*max(0,N.y)*grainLight*.19);
                        colour+=float3(.29,.192,.062)*smoothstep(.82,.964,grain*.62+rust*.38);
                        if(_ARFinish>7.5)colour+=float3(.038,.069,.099)*grainLight*saturate(.24+N.y);
                    }
                    else if(_ARFinish<9.5)
                    {
                        colour+=grainLight*(.32*glint+pool*.21*saturate(N.y));
                        mask*=.94;
                    }
                    else if(_ARFinish<10.5)
                    {
                        colour*=.42;
                        mask=saturate(mask*.98+.11*coarse-.054*channel);
                        colour+=zinc*.028*channel*current;
                    }
                    else
                    {
                        // Saturated bark, cut boards and worn timber rails.
                        float thin=field(s*float2(6.61,282.13)+1.86*coarse);
                        mask*=.81+.21*thin;
                        colour*=.61;
                        colour+=pool*(.035+.52*wet+.14*channel)*saturate(.25+N.y);
                        colour+=float3(.069,.032,.012)*pits;
                    }
                    // The caged bulb catches the horizontal grate as a broken
                    // elongated reflection. Only mesh bars receive it.
                    float3 reflected=reflect(-eye,N);
                    float lobe=pow(saturate(dot(reflected,normalize(offset))),18);
                    float3 shine=amber*((.16+.84*current)*(.11*level*channel+(.045+.78*grainLight)*highlight)
                        +.85*lobe*(.12+wet*.83+grainLight*.34)*saturate(N.y));
                    if(_ARFinish<10&&_ARFinish>8.5)colour*=.76;
                    if(_ARFinish>11.5)colour*=.55;
                    if(_ARFinish>10.5)mask=min(1,mask+.073);
                    return float4(range*(colour+shine),lerp(1,mask,range));
                }
                if(_ARFinish<1.5)
                {
                    // Under chipped green powder coat, metal shows at the high
                    // spots and a pale lichen blooms beside the splash line.
                    float lichen=smoothstep(.67,.82,grain*.37+rust*.32+coarse*.31+.12*saturate(1-p.y*1.42));
                    mask*=1-.53*flake-.31*lichen;
                    colour+=float3(.096,.105,.027)*lichen*(.36+fleck)+float3(.135,.11,.075)*pits;
                    colour+=float3(.016,.013,.008)*smoothstep(.56,.92,enamel)*coarse;
                    colour+=glint*.21;
                }
                else if(_ARFinish<2.5)
                {
                    float pore=field(s*float2(11.6,285)+.84*coarse);
                    mask*=.68+.32*pore;
                    colour=colour*.23+glint*.12;
                }
                else if(_ARFinish<4.5)
                {
                    mask*=_ARFinish>3.5?.48:.92;
                    colour=colour*.24+glint*.09;
                }
                else
                {
                    // Brass fasteners at the margins of the two differently
                    // sized signs. Dimensions below are in metres.
                    float2 size=_ARFinish>5.5?float2(.334,.149):float2(.420,.321);
                    float2 edge=(.5-abs(i.uv-.5))*size;
                    float margin=min(edge.x,edge.y);
                    float stain=1-smoothstep(.001,.025,margin-.009*(rust+drip-1));
                    float2 q=(edge-float2(.009,.009))/.0056;
                    q*=sign(.5-i.uv);
                    float r=length(q);
                    float aa=clamp(.42*fwidth(r),.06,.52);
                    float screw=1-smoothstep(.8-aa,.8+aa,r);
                    float rim=1-smoothstep(.8,.99+aa,r);
                    float bright=saturate(.54+q.y*.47-q.x*.21);
                    float slot=1-smoothstep(.02,.11+aa,abs(q.x*.82+q.y*.61));
                    float shine=1-smoothstep(.05,.43+aa,length(q-float2(-.32,.41)));
                    float3 brass=float3(.32,.209,.065)*bright*(1-.8*slot)+shine*.53;
                    float track=(1-smoothstep(.001,.006,abs(edge.x-.009)))*drip;
                    mask=saturate(.964+.3*(drip-.5)+.33*(grain-.53)+.33*(fleck-.5)-.32*stain-.4*track-.49*pits);
                    colour=colour*.32+float3(.04,.031,.016)*pits+glint*.078+float3(.016,.011,.005)*grain;
                    colour=lerp(colour,brass,screw);
                    mask*=1-rim;
                }
                if(p.x>0)range*=.35+.56*saturate(-i.normal.x);
                else if(_ARFinish<1.5)colour*=.72;
                return float4(colour*lit*range,lerp(1,mask,range));
            }
            ENDHLSL
        }
    }
}
