using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    [DefaultExecutionOrder(865),RequireComponent(typeof(NightShift),typeof(AlderWeather))]
    public sealed class DarkHours:MonoBehaviour
    {
        [Serializable] public struct Circuit
        {
            public Light source;
            public float startPower,nightPower;
            public int seed;
            public bool failed,unstable,street,home;
            public Renderer diffuser;
            public int slot;
            public Color emission;
        }

        [Min(0)] public float dusk=21;
        [Min(1)] public float night=119;
        [Range(1,65)] public float skyLux=18.1f;
        [Range(.1f,14)] public float sunLux=4.15f;
        [Range(0,1)] public float exposureDrop=.028f;
        public Circuit[] circuits=Array.Empty<Circuit>();
        public LastService lastService;
        public float Darkness{get;private set;}
        public float Outage{get;private set;}
        public int Dips{get;private set;}
        public int Failures{get;private set;}
        public int Flickering{get;private set;}
        public int StreetDips{get;private set;}
        NightShift story;
        AlderGame session;
        AlderWeather weather;
        Camera view;
        MaterialPropertyBlock property;
        float[] levels,driveLevel;
        Color[] lampGlass;
        float[] sourceRadius;
        float fogTop;
        Color haze;
        int skyStep=-1;
        HDRISky sky;
        Fog fog;
        Exposure exposure;
        float baseSky,baseEV,baseFog;
        bool live;
        void Start()
        {
            view=GetComponent<Camera>();
            if(!view.enabled)return;
            story=GetComponent<NightShift>();
            session=GetComponent<AlderGame>();
            weather=GetComponent<AlderWeather>();
            if(!weather.storm||!weather.sky)return;
            // Volume.profile creates independent component instances for this play session.
            var copy=weather.sky.profile;
            if(!copy.TryGet(out sky)||!copy.TryGet(out exposure)||!copy.TryGet(out fog))return;
            baseSky=sky.desiredLuxValue.value;
            baseEV=exposure.fixedExposure.value;
            baseFog=fog.meanFreePath.value;
            levels=new float[circuits.Length];
            driveLevel=new float[levels.Length];
            lampGlass=new Color[levels.Length];
            sourceRadius=new float[levels.Length];
            fogTop=fog.maximumHeight.value;
            haze=fog.tint.value;
            property=new MaterialPropertyBlock();
            for(int i=0;i<levels.Length;i++){
                levels[i]=-1;
                var lamp=circuits[i].source;
                driveLevel[i]=lamp?DesignLevel(circuits[i]):1;
                if(lamp&&(circuits[i].street||lamp.name=="Practical ffdeaa"||lamp.name=="Practical ffad57")){
                    lampGlass[i]=lamp.color;
                    sourceRadius[i]=lamp.shapeRadius;
                    if(!circuits[i].street){
                        lamp.color=lamp.name=="Practical ffdeaa"?new Color(1,.651f,.326f):new Color(1,.61f,.314f);
                        lamp.shapeRadius=lamp.name=="Practical ffdeaa"?.115f:.211f;
                    }
                }
                if(circuits[i].failed)Failures++;
                if(circuits[i].unstable)Flickering++;
            }
            live=true;
        }

        // Incandescent pools behind the wet glass and a wider porch penumbra.
        // These multipliers operate upstream of switches and circuit outages.
        static float DesignLevel(Circuit c)
        {
            if(c.street)return 2.17f;
            if(c.source.name=="Practical ffdeaa")return 6.6f;
            if(c.source.name=="Practical ffad57")return 1.53f;
            if(c.home&&c.source.name=="Porch / rain glass")return 1.31f;
            Vector3 p=c.source.transform.position;
            if(p.z>1&&p.z<27&&p.x>9&&p.x<21&&p.y>2.55f&&p.y<2.9f){
                if(p.x<10)return 1.86f;
                return p.x<12?1.39f:1.19f;
            }
            return 1;
        }

        float roomEV;
        void Sunset(float t)
        {
            Darkness=SmoothStep(0,1,InverseLerp(dusk,Max(dusk+1,night),t));
            // Raise the exterior floor just under half a stop. Keep dark
            // rooms dark without dimming the focused beam or lit fixtures.
            weather.sun.intensity=weather.stormLux*Pow(1.34f*sunLux/weather.stormLux,Darkness);
            var player=session?session.Local:null;
            bool inside=player&&!player.Seated&&player.InHouse;
            roomEV=MoveTowards(roomEV,inside?(player.BeamOn?.16f:.48f):0f,Time.deltaTime*1.22f);
            exposure.fixedExposure.value=baseEV+(exposureDrop-.16f)*Darkness+roomEV;
            // Low wet air sits in the cut. The upper trail rises above it
            // gradually, preserving depth cues along the opposite slopes.
            float high=SmoothStep(0,1,InverseLerp(34,171,transform.position.y));
            fog.meanFreePath.value=baseFog*Lerp(1.246f,1.06f,Darkness)*(1+high*1.34f);
            fog.maximumHeight.value=319;
            fog.tint.value=Color.Lerp(haze,new Color(.82f,.849f,.93f),.79f);
            int stage=RoundToInt(Darkness*72);
            if(stage==skyStep)return;
            skyStep=stage;
            float a=stage/72f;
            sky.desiredLuxValue.value=baseSky*Pow(1.38f*skyLux/baseSky,a);
            (RenderPipelineManager.currentPipeline as HDRenderPipeline)?.RequestSkyEnvironmentUpdate();
        }

        // Infrequent short brownouts with a slow recovery. Independent phases
        // are evaluated directly from server time, including for a late join.
        static float Feed(float t,int seed,bool street)
        {
            float period=(street?13.1f:18.4f)+seed%13*.85f;
            float shifted=t+seed*1.121f;
            float u=Repeat(shifted,period);
            float k=Repeat(Sin((Floor(shifted/period)+seed)*3.45f)*173.21f,1);
            float duration=.19f+.81f*k;
            float fall=SmoothStep(0,1,InverseLerp(0,.157f,u));
            float lift=SmoothStep(0,1,InverseLerp(duration,duration+.55f,u));
            float v=1-(.76f+.235f*k)*fall*(1-lift);
            if(k>.57f){
                float q=Clamp01(1-Abs(u-duration-1.08f)/.28f);
                v-=q*q*.61f;
            }
            return Max(.005f,v);
        }
        void LateUpdate()
        {
            if(!live||!view.enabled)return;
            float t=story.Clock;
            Sunset(t);
            if(CreationPassage.Below(view))return;
            float ending=t-story.EndingAt;
            bool black=story.Progress.Ending==1;
            Outage=black?SmoothStep(0,1,InverseLerp(.2f,1.43f,ending)):0;
            Dips=StreetDips=0;
            for(int i=0;i<circuits.Length;i++){
                ref var c=ref circuits[i];
                if(!c.source)continue;
                float feed=c.failed?0:c.unstable?Feed(t,c.seed,c.street):1;
                if(c.unstable&&feed<.5f&&c.source.enabled){
                    Dips++;if(c.street)StreetDips++;
                }
                float weight=feed*Lerp(1,c.nightPower,Darkness);
                if(black&&c.home)weight*=1-SmoothStep(0,1,InverseLerp(0,.46f,ending-.2f-c.seed%12*.075f));
                if(black&&c.street&&Abs(c.source.transform.position.z)<20)weight*=1-Outage;
                if((Abs(weight-levels[i])<.0005f&&weight>0&&weight<1)||weight==levels[i])continue;
                levels[i]=weight;
                if(c.street){
                    // The lamp, its diffuser, rain and pavement all follow one
                    // ballast. A brownout dims the halo with the filament.
                    c.source.color=Color.Lerp(new Color(1,.698f,.413f),lampGlass[i],.29f);
                    c.source.shapeRadius=.144f;
                }
                c.source.intensity=c.startPower*weight*driveLevel[i];
                if(!c.diffuser)continue;
                property.Clear();
                // HDRP emission is already in linear units. A second colour-space conversion
                // would clip the diffuser to a large white disc in the mist.
                var radiance=c.emission*weight;
                if(c.street)radiance*=new Color(1.75f,1.34f,.91f);
                property.SetVector("_EmissiveColor",(Vector4)radiance);
                c.diffuser.SetPropertyBlock(property,c.slot);
            }
            if(lastService)lastService.Tick(story);
        }
        void OnDisable(){
            if(!live)return;
            for(int i=0;i<circuits.Length;i++){
                var c=circuits[i];
                if(c.source){
                    c.source.intensity=c.startPower;
                    if(c.street||lampGlass[i].a>0){c.source.color=lampGlass[i];c.source.shapeRadius=sourceRadius[i];}
                }
                if(c.diffuser)c.diffuser.SetPropertyBlock(null,c.slot);
            }
            if(lastService)lastService.Rest();
            if(sky)sky.desiredLuxValue.value=baseSky;
            if(exposure)exposure.fixedExposure.value=baseEV;
            if(fog){
                fog.meanFreePath.value=baseFog;
                fog.maximumHeight.value=fogTop;
                fog.tint.value=haze;
            }
            if(weather&&weather.sun)weather.sun.intensity=weather.stormLux;
            if(levels!=null)Array.Fill(levels,-1f);
            skyStep=-1;
        }
    }
}
