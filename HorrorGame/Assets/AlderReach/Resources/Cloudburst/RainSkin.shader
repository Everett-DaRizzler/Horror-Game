Shader "Hidden/Alder/Cloudburst"
{
    Properties
    {
        [NoScaleOffset] _ARBasins("Depressions / slopes / erosion", 2D) = "gray" {}
        [NoScaleOffset] _ARLenses("Bead / slopes / runaway drops", 2D) = "gray" {}
    }

    HLSLINCLUDE
    #pragma target 4.5
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/NormalBuffer.hlsl"

    TEXTURE2D_X(_ARSavedNormals);
    TEXTURE2D(_ARBasins); SAMPLER(sampler_ARBasins);
    TEXTURE2D(_ARLenses); SAMPLER(sampler_ARLenses);
    float _ARBed;
    float4 _ARState; // clock, wetness, lamp count
    float4 _ARPoints[6]; // live lamp xyz, relative output
    float4 _ARSteps[6];  // shoe xz, strike time, displacement

    struct MeshIn
    {
        float3 positionOS : POSITION;
        float3 normalOS : NORMAL;
        float4 layers : COLOR;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct Surface
    {
        float4 positionCS : SV_POSITION;
        float3 absolute : TEXCOORD0;
        float3 upWS : TEXCOORD1;
        float3 layers : TEXCOORD2;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    Surface ProjectBed(MeshIn input)
    {
        Surface o;
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        float3 positionRWS = TransformObjectToWorld(input.positionOS);
        o.positionCS = TransformWorldToHClip(positionRWS);
        o.absolute = GetAbsolutePositionWS(positionRWS);
        o.upWS = TransformObjectToWorldNormal(input.normalOS);
        o.layers = input.layers.rgb;
        return o;
    }

    float2 twist(float2 uv) {return float2(0.783*uv.x-0.622*uv.y,0.622*uv.x+0.783*uv.y);}
    float2 untwist(float2 uv) {return float2(0.783*uv.x+0.622*uv.y,0.783*uv.y-0.622*uv.x);}
    float4 basin(float2 uv) {return SAMPLE_TEXTURE2D(_ARBasins,sampler_ARBasins,uv);}

    // Opposite slopes of an advancing crest. Centre positions change at every
    // strike. Leave enough room in the cell for the entire last visible wave.
    float3 seed3(float3 p)
    {
        p=frac(p*float3(.1031,.1030,.0973));
        p+=dot(p,p.yzx+33.33);
        return frac((p.xxy+p.yzz)*p.zyx);
    }

    float crest(float d)
    {
        float ridge=saturate(1-abs(d));
        return 6.72*d*ridge*ridge;
    }

    float2 waves(float2 grid,float now,float footprint)
    {
        float2 tile=floor(grid);
        float cycle=now+seed3(float3(tile,5.77)).x;
        float3 jitter=seed3(float3(tile,fmod(floor(cycle),1024.0)));
        float t=frac(cycle);
        float2 delta=frac(grid)-(.346+.308*jitter.xy);
        float r=length(delta);
        float radius=.007+(.217+.062*jitter.z)*(t*(1.62-.62*t));
        float width=.019+.022*t+footprint;
        float d=(r-radius)/width;
        float strength=(1-t)*(1-.47*t)*smoothstep(0,.041,t)*(.32+.68*jitter.z);
        float slope=crest(d)-.44*crest(d+1.4)*smoothstep(.15,.47,t);
        return delta*(strength*slope/max(.008,r));
    }

    float2 footfalls(float2 at)
    {
        float2 result=0;
        [unroll] for(int j=0;j<6;j++)
        {
            float4 strike=_ARSteps[j];
            float age=saturate((_ARState.x-strike.z)*1.5);
            float2 d=at-strike.xy;
            float r=length(d);
            float edge=.076+(.255+.176*strike.w)*(age*(1.64-.64*age));
            float width=.027+.028*age;
            float band=(r-edge)/width;
            float slope=crest(band)+.46*crest(band+1.98);
            result+=d*(slope*strike.w*(1-age)/max(.018,r));
        }
        return result;
    }

    // Paint repels standing water on the crown. Drops on vertical faces
    // coalesce into threads under gravity. World projection keeps bead size in mm.
    void coatPaint(float3 p,float3 up,float amount,inout NormalData data)
    {
        float3 w=up*up;
        w*=w;
        w*=w;
        w/=max(.001,w.x+w.y+w.z);
        float3 q=p/.348;
        float4 x=SAMPLE_TEXTURE2D(_ARLenses,sampler_ARLenses,q.zy);
        float4 y=SAMPLE_TEXTURE2D(_ARLenses,sampler_ARLenses,q.xz);
        float4 z=SAMPLE_TEXTURE2D(_ARLenses,sampler_ARLenses,q.xy);
        float3 slope=w.x*float3(0,x.b-.5,x.g-.5)
            +w.y*float3(y.g-.5,0,y.b-.5)+w.z*float3(z.g-.5,z.b-.5,0);
        float2 side=float2(q.x+q.z,q.y)+float2(0,fmod(_ARState.x*.092,1.0));
        float4 stream=SAMPLE_TEXTURE2D(_ARLenses,sampler_ARLenses,side*float2(.5,1));
        float amountSide=(1-w.y)*stream.a;
        float bead=w.x*x.r+w.y*y.r+w.z*z.r;
        slope+=amountSide*.17*float3(stream.g-.5,stream.b-.5,stream.g-.5);
        float gloss=saturate(.18+.9*bead+.47*amountSide);
        data.normalWS=normalize(data.normalWS+slope*(.82*amount));
        data.perceptualRoughness=lerp(data.perceptualRoughness,.082,amount*gloss);
    }

    float4 WaterFilm(Surface i):SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float4 encoded=LOAD_TEXTURE2D_X(_ARSavedNormals,(uint2)i.positionCS.xy);
        NormalData data;
        DecodeFromNormalBuffer(encoded,data);
        float3 p=i.absolute, up=normalize(i.upWS);
        float distanceM=length(_WorldSpaceCameraPos-p);
        float wet=_ARState.y;
        [branch] if(_ARBed==4)
        {
            coatPaint(p,up,wet*(1-smoothstep(4,18,distanceM)),data);
            EncodeIntoNormalBuffer(data,encoded);
            return encoded;
        }

        bool asphalt=_ARBed==0, trail=_ARBed==1||_ARBed==9, walk=_ARBed==2;
        bool earth=_ARBed==3, stone=_ARBed==5;
        bool wood=_ARBed==7, rail=_ARBed==8;
        float reach=earth?39:(stone?16:((wood||rail)?26:85));
        float fade=wet*(1-smoothstep(reach*.57,reach,distanceM));
        float2 at=p.xz;
        float footprint=max(length(ddx(at)),length(ddy(at)));
        float rippleAA=1-smoothstep(.011,.085,footprint);
        [branch] if(fade<.001)return encoded;
        if((wood||rail) && up.y<.71)
        {
            // Vertical cheeks below the wet cap break the film into runnels.
            float2 side=float2(dot(p.xz,float2(.983,.871)),p.y);
            float2 lane=side*float2(.81,.59)+float2(0,frac(_ARState.x*.211));
            float4 trickle=SAMPLE_TEXTURE2D(_ARLenses,sampler_ARLenses,lane);
            float flux=trickle.a*fade*smoothstep(-.27,.22,up.y);
            float3 slope=float3(trickle.g-.5,trickle.b-.5,trickle.g-.5);
            data.normalWS=normalize(data.normalWS+slope*(flux*.32));
            data.perceptualRoughness=lerp(data.perceptualRoughness,.113,flux*.61);
            EncodeIntoNormalBuffer(data,encoded);
            return encoded;
        }
        if(up.y<.23)return encoded;
        float4 bowl=basin(float2(at.x/13.7,at.y/17.6));
        float4 low=basin(twist(at)/6.059+.7);
        float4 grit=basin(at/2.78);
        float4 mixFine=basin(twist(at)/1.185);
        float held=.70*bowl.r+.41*low.r+.20*grit.r-.155;
        float depression=held-.114*(grit.a-.5)-.052*(mixFine.a-.5);
        float threshold=.53;
        float grade=smoothstep(.956,.9987,up.y);
        float2 drift=float2(.0028,.0009)*fmod(_ARState.x,10000.0);
        float2 breeze=basin(twist(at)/4.31+drift).gb-.5;
        float2 chip=grit.gb-.5+.48*untwist(mixFine.gb-.5);
        float2 pebble=bowl.gb-.5+.54*untwist(low.gb-.5);
        float shelter=1;
        if(asphalt || trail)
        {
            // The road generator paints wheel ruts in red and its soft,
            // crumbling shoulder in green and blue. Do not varnish the grass.
            float shoulder=saturate(i.layers.g+i.layers.b);
            threshold=asphalt?.548:(_ARBed==9?.535:.637);
            depression+=(i.layers.r-.22)*(asphalt?.442:.37);
            depression-=shoulder*(asphalt?.23:.132);
            shelter=1-.76*saturate(i.layers.b);
        }
        else if(earth)
        {
            threshold=.744;
            depression+=.126*i.layers.r-.22*i.layers.b;
            grade*=smoothstep(.987,.9995,up.y);
            shelter=.54+.31*i.layers.r;
        }
        else if(stone)
        {
            threshold=1.6;
            shelter=.68;
        }
        else if(wood||rail)
        {
            threshold=rail?.51:.536;
            depression=low.r*.50+grit.r*.40+bowl.r*.10-.12*(grit.a-.5);
            grade=smoothstep(.78,.991,up.y);
        }
        else threshold=walk?.576:.654;

        // Deepest gutter pans sit 22 cm inside the kerb. Break up the fill
        // around access cuts. Grading attenuates pools on the steeper trails.
        float edge=0;
        if(asphalt || walk)
        {
            float town=smoothstep(-115,-112,p.z)*(1-smoothstep(306,309,p.z));
            edge=(1-smoothstep(.09,.435,abs(abs(p.x)-4.377)))*town;
            depression+=edge*.243;
        }
        float level=depression-threshold-(1-wet)*.32;
        float width=.021+.046*saturate(footprint*10);
        float pool=smoothstep(-width,width,level)*grade;
        float margin=(1-smoothstep(0,.092,abs(level)))*grade;
        float2 moving=0;
        [branch] if(rippleAA>.001 && !stone)
        {
            moving=waves(at*2.12,_ARState.x*1.868,.46*footprint);
            moving+=.87*untwist(waves(twist(at)*3.63,_ARState.x*2.76,.68*footprint));
            moving*=.069;
            if(distanceM<16)moving+=.101*footfalls(at);
            moving*=rippleAA*grade;
        }
        float2 runoff=pebble*.021+breeze*.055;
        float2 standing=runoff+moving+margin*chip*.04;
        float2 land=(pebble*.067+chip*.203)*(asphalt?.76:1);
        if(wood||rail)land*=.49;
        float2 slope=lerp(land+moving*.12,standing,pool);
        float3 sheet=normalize(lerp(up,float3(0,1,0),grade*.88));
        float3 normal=normalize(lerp(data.normalWS,sheet,.946*pool)+float3(slope.x,0,slope.y));
        float grain=grit.a*.7+bowl.r*.3;
        float base=asphalt?.279:(walk?.321:(trail?.404:(stone?.385:.459)));
        if(wood||rail)base=rail?.225:.229;
        float polished=base+(grain-.48)*.212-.056*margin;
        float rough=lerp(data.perceptualRoughness,polished,earth?.32:.63);
        float meniscus=.095+.048*bowl.a+.043*margin+.044*(1-rippleAA);
        rough=lerp(rough,meniscus,pool);
        float amount=saturate(fade*shelter*smoothstep(.23,.78,up.y));
        data.normalWS=normalize(lerp(data.normalWS,normal,amount));
        data.perceptualRoughness=lerp(data.perceptualRoughness,clamp(rough,.061,.78),amount);
        EncodeIntoNormalBuffer(data,encoded);
        return encoded;
    }

    // Integrate a sodium source along the horizontal line to its mirror image.
    // Off-screen lamps still have a footprint. HDRP supplies exposure, fog,
    // ordinary direct lighting, and the screen-space reflected silhouette.
    float LampTrail(float4 light,float3 eye,float3 p,float2 tilt,float breakup,float glint)
    {
        float3 delta=light.xyz-eye;
        float lengthM=max(.01,length(delta.xz));
        float2 axis=delta.xz/lengthM;
        float2 flank=float2(-axis.y,axis.x);
        float2 rel=p.xz-eye.xz;
        float along=dot(rel,axis);
        float crossM=dot(rel,flank);
        float eyeHeight=eye.y-p.y, lightHeight=light.y-p.y;
        if(along<.1 || along>lengthM+1 || lightHeight<1 || eyeHeight<.07)return 0;
        float ideal=lengthM*eyeHeight/(eyeHeight+lightHeight);
        float t=along/lengthM;
        float reach=lerp(.089,.187,smoothstep(ideal-.3,ideal+.6,along));
        float major=(along-ideal)/(lengthM*reach+.42);
        float window=saturate(1-abs(major)*.356);
        window*=smoothstep(.0,.061,t)*(1-smoothstep(.80,1.025,t));
        float variation=clamp(dot(tilt,flank),-.113,.113);
        float minor=crossM+variation*(1.06+.114*along)+breakup*(.089+.023*along);
        float radius=_ARBed==9?.081+.016*along:.054+.011*along;
        float side=minor/radius;
        float wide=exp2(-1.28*major*major-.56*side*side);
        float flare=exp2(-1.74*major*major-2.36*side*side);
        float halo=exp2(-1.83*major*major-.074*side*side);
        float falloff=(1-smoothstep(36,72,lengthM))/(1+.00112*lengthM*lengthM);
        return light.w*window*falloff*(wide*.43+flare*1.66+halo*.029)*glint;
    }

    float4 CatchLight(Surface i):SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        NormalData n;
        DecodeFromNormalBuffer(LOAD_TEXTURE2D_X(_ARSavedNormals,(uint2)i.positionCS.xy),n);
        float3 p=i.absolute;
        float3 eye=_WorldSpaceCameraPos;
        float distanceM=length(eye-p);
        float3 up=normalize(i.upWS);
        float amount=smoothstep(.87,.992,up.y)*(1-smoothstep(46,82,distanceM))*_ARState.y;
        float4 coarse=basin(p.xz/13.7);
        float4 fine=basin(p.xz/2.78);
        float4 wash=basin(twist(p.xz)/6.059+.7);
        float pool=1-smoothstep(.15,.36,n.perceptualRoughness);
        float grain=coarse.a*.42+fine.a*.52+wash.a*.36-.68;
        float breakup=(coarse.g-coarse.b)*.71+.52*(wash.r-.5)+.34*grain;
        float peaks=saturate(.46+grain*1.76+breakup*.32);
        float sparkle=peaks*peaks*(.35+1.18*pool)+.051*pool;
        float gloss=0;
        [branch] if(_ARBed==0||_ARBed==2||_ARBed==9)
        {
            [loop] for(int j=0;j<(int)_ARState.z;j++)
                gloss+=LampTrail(_ARPoints[j],eye,p,n.normalWS.xz,breakup,sparkle);
        }
        float darken=saturate(.084+.077*pool-grain*.271+.132*saturate((.21-fine.a)*6));
        // At storm EV 6.085, 120 cd/m² gives an order-one signal in
        // pre-exposed colour. Keep off-axis concrete below wet asphalt.
        float strength=_ARBed==2 ? 53 : (_ARBed==9 ? 169 : 127);
        float3 radiance=float3(1,.424,.129)*gloss*(strength*GetCurrentExposureMultiplier());
        return float4(radiance*amount,1-darken*amount);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Geometry" }
        Cull Off ZWrite Off ZTest Equal

        Pass
        {
            Name "Surface water"
            Blend Off
            HLSLPROGRAM
            #pragma vertex ProjectBed
            #pragma fragment WaterFilm
            ENDHLSL
        }
        Pass
        {
            Name "Broken light"
            ColorMask RGB
            Blend One SrcAlpha
            HLSLPROGRAM
            #pragma vertex ProjectBed
            #pragma fragment CatchLight
            ENDHLSL
        }
    }
    Fallback Off
}
