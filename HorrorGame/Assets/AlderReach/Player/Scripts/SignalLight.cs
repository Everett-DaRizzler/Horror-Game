using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using Flight = Alder.ReachPlayer.SignalFlight;

namespace Alder
{
    // A single transparent mesh carries all the incandescent ribbons,
    // wind-distorted smoke, hot flecks and angular glare for one signal.
    internal sealed class SignalLight : MonoBehaviour
    {
        Camera eye;
        Mesh mesh;
        Material material;
        Flight shot;
        Light burn;
        HDAdditionalLightData hd;
        AudioSource crackle;
        AudioClip shotClip,burnClip;
        float altitude,measureAt,strength,renderScale;
        bool outdoors;
        readonly List<Vector3> points=new List<Vector3>(3000);
        readonly List<Color> tints=new List<Color>(3000);
        readonly List<Vector3> uv=new List<Vector3>(3000);
        readonly List<int> indices=new List<int>(4500);
        Vector3 cameraPosition,right,up;
        static readonly Color Red=new Color(1f,.009f,.0015f,0);
        static readonly Color Fire=new Color(1f,.115f,.016f,0);
        static readonly Color White=new Color(1f,.52f,.19f,0);
        static readonly Vector3 Wind=new Vector3(-1.72f,0,.68f);

        public static SignalLight Spawn(ReachPlayer owner,Camera eye,Flight shot,float age)
        {
            var root=new GameObject("Distress signal   /   floating ember");
            root.transform.SetParent(owner.transform,false);
            var fx=root.AddComponent<SignalLight>();
            fx.eye=eye;fx.shot=shot;
            root.transform.SetPositionAndRotation(shot.origin,Quaternion.identity);
            var shader=Resources.Load<Shader>("RedSignal/SignalEmber");
            if(shader&&shader.isSupported)
            {
                fx.mesh=new Mesh { name="Arcing flare and smoke",hideFlags=HideFlags.DontSave };
                fx.mesh.MarkDynamic();
                fx.material=new Material(shader){hideFlags=HideFlags.DontSave};
                root.AddComponent<MeshFilter>().sharedMesh=fx.mesh;
                var draw=root.AddComponent<MeshRenderer>();
                draw.sharedMaterial=fx.material;
                draw.receiveShadows=false;
                draw.shadowCastingMode=ShadowCastingMode.Off;
                draw.lightProbeUsage=LightProbeUsage.Off;
                draw.reflectionProbeUsage=ReflectionProbeUsage.Off;
                draw.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            }
            else Debug.LogWarning("The RedSignal/SignalEmber shader is unavailable.");
            var lantern=new GameObject("Parachute star   /   reflected red");
            lantern.transform.SetParent(root.transform,false);
            fx.burn=lantern.AddComponent<Light>();
            fx.burn.type=LightType.Point;
            fx.burn.lightUnit=LightUnit.Candela;
            fx.burn.color=new Color(1f,.111f,.049f);
            fx.burn.shadows=LightShadows.None;
            fx.hd=lantern.AddComponent<HDAdditionalLightData>();
            fx.hd.affectSpecular=true;
            fx.hd.volumetricDimmer=.28f;
            fx.Sound(owner.Local,age);
            return fx;
        }

        static float Unit(int i)
        {
            uint n=unchecked((uint)i*1664525u+1013904223u);
            n=unchecked((n^(n>>16))*2246822519u);
            return (n&0xFFFFFF)/16777216f;
        }
        static float F(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static float Range(Vector3 p,Vector3 q)=>(p-q).magnitude;

        void Sound(bool local,float age)
        {
            // A sharp latch, paper charge, resonating tube and a detached
            // reflection off the distant valley. Keep the report at the gun.
            if(age<.48f)
            {
                var source=gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false;
                source.spatialBlend=local?.06f:1;
                source.dopplerLevel=0;source.minDistance=6;source.maxDistance=435;
                source.rolloffMode=AudioRolloffMode.Linear;
                const int hz=24000;
                float[] pcm=new float[hz*2];
                float low=0,mid=0;
                for(int i=0;i<pcm.Length;i++)
                {
                    float t=i/(float)hz;
                    float noise=Unit(i)-.5f;
                    low=Lerp(low,noise,.048f);mid=Lerp(mid,noise,.39f);
                    float ring=.11f*Sin(16878*t)*Exp(-t*47);
                    float bang=Sin(2*PI*(44*t+3.7f*(1-Exp(-t*46))))*.64f*Exp(-16*t);
                    float air=4.8f*mid*Exp(-23*t)+5.8f*low*Exp(-5*t)+.24f*noise*Exp(-6*t);
                    float s=Min(t*2600,1)*(ring+bang+air);
                    if(i>3013)s+=pcm[i-3013]*.174f;
                    if(i>4971)s+=pcm[i-4971]*.127f;
                    pcm[i]=Clamp(s,-.96f,.96f);
                }
                shotClip=AudioClip.Create("Signal   /   discharge",pcm.Length,1,hz,false);
                shotClip.SetData(pcm,0);
                source.clip=shotClip;source.volume=local?.77f:.51f;
                float lag=local||!eye?0:Range(eye.transform.position,shot.origin)/343f;
                source.time=Max(0,age-lag);
                source.PlayDelayed(Max(0,lag-age));
            }
            crackle=burn.gameObject.AddComponent<AudioSource>();
            crackle.playOnAwake=false;crackle.spatialBlend=1;crackle.dopplerLevel=.16f;
            crackle.rolloffMode=AudioRolloffMode.Logarithmic;
            crackle.minDistance=4f;crackle.maxDistance=155;
            float[] hiss=new float[48000];float bass=0,spark=0;
            for(int i=0;i<hiss.Length;i++){
                float n=Unit(i+793)-.5f;
                bass=Lerp(bass,n,.168f);
                spark=Unit(i+93741)>.9986f?.83f:spark*.96f;
                hiss[i]=Clamp((bass*.83f+n*(.28f+spark))*
                    (.8f+.19f*Sin(i*.0007854f)+.12f*Sin(i*.0020944f)),-1,1);
            }
            burnClip=AudioClip.Create("Signal   /   burning salts",hiss.Length,1,24000,false);
            burnClip.SetData(hiss,0);
            crackle.clip=burnClip;crackle.loop=true;crackle.volume=.16f;crackle.Play();
        }
        void OnDestroy()
        {
            if(mesh)Destroy(mesh);
            if(material)Destroy(material);
            if(shotClip)Destroy(shotClip);
            if(burnClip)Destroy(burnClip);
        }

        // Written in camera-exposed linear color. Angular size has a small
        // lower bound, so the beacon survives fog and subpixel sampling.
        void Corner(Vector3 p,float u,float v,float kind,Color color)
        {
            // At the map diagonals a real flare can be beyond the camera's
            // far plane. Project the visible mesh down its sight rays only.
            // Physics, lights, audio and the obstruction test stay in world space.
            if(renderScale<1f)p=cameraPosition+(p-cameraPosition)*renderScale;
            points.Add(p-shot.origin);
            tints.Add(color);
            uv.Add(new Vector3(u,v,kind));
        }
        void Quad(int n)
        {
            indices.Add(n);indices.Add(n+1);indices.Add(n+2);
            indices.Add(n+2);indices.Add(n+3);indices.Add(n);
        }
        void Sprite(Vector3 p,float rx,float ry,Color color,float kind=0)
        {
            var r=right*rx;
            var u=up*ry;
            int n=points.Count;
            Corner(p-r-u,-1,-1,kind,color);Corner(p+r-u,1,-1,kind,color);
            Corner(p+r+u,1,1,kind,color);Corner(p-r+u,-1,1,kind,color);
            Quad(n);
        }
        void Strip(Vector3 a,Vector3 b,float w1,float w2,Color c1,Color c2)
        {
            Vector3 cross=Vector3.Cross(b-a,cameraPosition-a).normalized;
            if(cross.sqrMagnitude<.1f)return;
            int n=points.Count;
            Corner(a-cross*w1,-1,-1,-1,c1);Corner(a+cross*w1,1,-1,-1,c1);
            Corner(b+cross*w2,1,1,-1,c2);Corner(b-cross*w2,-1,1,-1,c2);
            Quad(n);
        }
        void Illuminate(Vector3 p,float age,bool landed)
        {
            if(age>=measureAt||landed&&altitude>.01f)
            {
                measureAt=age+.17f;
                altitude=landed?0:Physics.Raycast(p,Vector3.down,out var ground,185,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)?ground.distance:185;
                outdoors=!Physics.Raycast(p,Vector3.up,20f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            }
            // Scale power with altitude. A star up in the sky paints the
            // ground. At arm's length the same power would blow out a room.
            float contact=Max(0,age-shot.stop);
            float strike=landed?Exp(-8*contact):0;
            float range=outdoors?Clamp(47f+2.4f*altitude,47,325):10.5f;
            float power=outdoors?2150f+Min(480000f,altitude*altitude*28f):142f;
            float flicker=.91f+.036f*Sin(age*31f)+.086f*PerlinNoise(3.7f,age*19);
            strength=(1-F(14.4f,Flight.Duration,age))*flicker;
            float flash=.85f*Exp(-29f*age)+strike*.73f;
            if(shot.water&&landed)strength*=Lerp(1,.27f,F(0,1,contact));
            burn.transform.position=p+(landed?shot.normal*.16f+Vector3.up*.04f:Vector3.zero);
            burn.range=range;
            hd.volumetricDimmer=outdoors?Lerp(.25f,.44f,F(10f,80f,altitude)):.18f;
            burn.intensity=power*strength*(1+flash);
            crackle.volume=strength*(.115f+.14f*Exp(-age*1.38f)+strike*.15f);
        }
        // The pressure wave clears before the wind can displace the exhaust.
        // Older segments shear sideways, with the first metres still protected
        // by the shooter. This makes even a near-vertical ascent legible from below.
        Vector3 Wake(float t,float lag)
        {
            Vector3 p=shot.Position(t);
            float release=F(.02f,.30f,t)*lag;
            float billow=Sin(6.34f*t+.55f*lag)+.41f*Sin(14.3f*t+.21f*lag);
            return p+Wind*(release*(1.38f+.08f*lag))+
                new Vector3(billow*.46f,.50f+.24f*Cos(5*t),.55f*Sin(8*t+lag))*release;
        }
        void Tracer(float age,float stop,float visible)
        {
            const float linger=9.4f;
            float start=Max(0,age-linger);
            if(start>=stop||stop<.027f)return;
            Vector3 last=shot.Position(stop);
            float lastWidth=.112f+.0028f*Range(last,cameraPosition);
            for(int i=1;i<=84;i++){
                float t=Lerp(stop,start,i/84f),lag=age-t;
                Vector3 here=Wake(t,lag);
                float meters=Range(here,cameraPosition);
                float w=(.124f+.0031f*meters)*Lerp(1,.56f,F(0,linger,lag));
                float residual=(1-F(2.8f,linger,lag))*(.23f+.77f*Exp(-.54f*lag));
                // Let the near-muzzle segment dissolve first. Seen end-on,
                // its wind displacement can fold back over the star.
                float release=.26f*F(.19f,.83f,lag);
                float s=visible*F(1.0f,6f,meters)*F(release,release+.18f,t)*residual;
                float haze=.8f+.20f*Sin(12f*t+.8f*age);
                var hot=Color.Lerp(White,Fire,F(0,.82f,lag));
                var hue=Color.Lerp(Fire,Red,F(.12f,.81f,lag));
                if(shot.stop<Flight.Duration)s*=1-F(.12f,2.1f,age-stop);
                Strip(last,here,lastWidth*5f,w*5f,Red*(.33f*s*haze),Red*(.33f*s*haze));
                Strip(last,here,lastWidth,w,hue*(1.48f*s*haze),hue*(1.42f*s*haze));
                Strip(last,here,lastWidth*.39f,w*.39f,hot*(.87f*s),hot*(.84f*s));
                if(i%3==0){
                    var axis=(here-last).normalized;
                    var fleck=Vector3.Cross(axis,up+right)*w*(1.5f+Unit(i)*3f);
                    Sprite(here+fleck,w*.8f,w*.87f,Fire*(s*1.66f));
                }
                lastWidth=w;last=here;
            }
        }

        // Burning fragments detach and fall below the buoyant star. Their
        // short tapered wakes are distinct from the persistent smoke column.
        void FallingStars(Vector3 center,float age,float visible)
        {
            for(int i=0;i<26;i++){
                float life=.85f+Unit(i+205)*1.77f;
                float dt=Repeat(age+Unit(i+11)*life,life);
                if(dt>age)continue;
                float t=age-dt;
                if(t>=shot.stop||t<.08f)continue;
                Vector3 origin=shot.Position(t);
                Vector3 eject=new Vector3((Unit(i+280)-.5f)*8.4f,.7f+Unit(i+307)*3.6f,(Unit(i+678)-.5f)*7.3f);
                var v=(shot.Position(t+.01f)-origin)*36f+eject+Wind;
                var tangent=v+Vector3.down*(dt*9.8f);
                var p=origin+v*dt+Vector3.down*(4.9f*dt*dt);
                float d=Range(p,cameraPosition);
                float w=.026f+d*.00151f;
                float energy=(1-F(.21f,1,dt/life))*visible*F(.4f,4,d);
                var g=Color.Lerp(White,Fire,Unit(i+191))*(1.75f*energy);
                Strip(p,p-tangent*.153f,w,w*.17f,g,Red*(.035f*energy));
                Sprite(p,w*1.13f,w*1.15f,g);
                Sprite(p,w*6f,w*6f,Red*(.25f*energy),1);
            }
        }
        internal void Draw(float age)
        {
            if(!eye)return;
            transform.SetPositionAndRotation(shot.origin,Quaternion.identity);
            var center=shot.Position(age);
            bool landed=age>=shot.stop;
            Illuminate(center,age,landed);
            if(!mesh)return;
            var view=eye.transform;
            cameraPosition=view.position;right=view.right;up=view.up;
            float distance=Range(center,cameraPosition);
            renderScale=Min(1f,eye.farClipPlane*.96f/(distance+220f));
            float angular=Max(4f,distance);
            float transmission=Lerp(1,.67f,F(40,945,distance));
            points.Clear();indices.Clear();uv.Clear();tints.Clear();
            float visible=strength*transmission;
            float stop=Min(age,shot.stop);

            // Wind-borne, still illuminated smoke edged by the burning trail.
            for(int i=0;i<103;i++){
                int tick=FloorToInt(age*14)-i;
                if(tick<0)break;
                float t=tick/14f,lag=age-t;
                bool stuck=t>=shot.stop;
                if((stuck||t>Flight.Canopy+.4f)&&(tick%3)!=0)continue;
                float scatter=.17f+.24f*lag;
                var wobble=new Vector3(Unit(tick)-.5f,Unit(tick+97)-.5f,Unit(tick+193)-.5f);
                var p=(stuck?shot.impact+Vector3.up*lag*.62f+Wind*(.26f*lag):Wake(t,lag))+wobble*scatter;
                float r=Range(p,cameraPosition);
                float radius=(stuck?.064f:.375f+Min(2.8f,r*.008f))+lag*(stuck?.13f:.82f)*(.61f+Unit(tick+425)*.59f);
                float alpha=(1-F(.55f,stuck?4:7,lag))*F(0,.14f,lag)*F(1.5f,6f,r)*strength;
                var cold=new Color(.023f,.012f,.013f,.165f);
                var hot=new Color(.52f,.036f,.008f,.055f);
                float heat=Exp(-lag*.84f)*(stuck?.26f:1);
                Sprite(p,radius,radius*1.22f,Color.Lerp(cold,hot,heat)*alpha,2+Unit(tick)*94f);
            }
            Tracer(age,stop,visible);
            if(!landed)FallingStars(center,age,visible);

            // Sparks fall away independently from the hot fuel. Scaled
            // glints become a small asterism rather than full-size particles.
            int sparkCount=distance>260?18:63;
            for(int i=0;i<sparkCount;i++)
            {
                float life=.21f+Unit(i+812)*.59f;
                float lag=Repeat(age+Unit(i+448)*life,life);
                if(lag>age)continue;
                float t=age-lag;
                var vel=new Vector3(Unit(i+201)-.5f,Unit(i+341)-.36f,Unit(i+510)-.5f)*5.8f;
                var anchor=shot.Position(t);
                if(t>=shot.stop)
                {
                    vel=Vector3.ProjectOnPlane(vel,shot.normal)*.59f+shot.normal*Unit(i+177)*1.71f;
                    if(t-shot.stop<.2f)vel*=2.6f;
                }
                else vel+=.11f*(shot.Position(t+.02f)-anchor)/.02f;
                Vector3 p=anchor+vel*lag+Vector3.down*(4.9f*lag*lag);
                if(landed&&Vector3.Dot(p-center,shot.normal)<-.01f)continue;
                var width=.007f+angular*.00081f;
                var col=Color.Lerp(Fire,White,Unit(i+915))*((1-lag/life)*visible*1.7f);
                Strip(p,p-(vel+Vector3.down*9.8f*lag)*.024f,width,width*.48f,col,col*.19f);
            }
            // A foreground wall must hide the flare, even the broad bloom
            // quads whose outer corners might otherwise peek around doors.
            bool blocked=distance>.16f&&Physics.Raycast(cameraPosition,(center-cameraPosition).normalized,
                out var obstacle,distance-.106f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&
                !obstacle.collider.GetComponentInParent<ReachPlayer>();
            if(!blocked)
            {
                float v=visible*F(.13f,.51f,distance);
                float core=Max(.058f,angular*.0084f);
                float halo=Min(.31f*distance,1.13f+angular*.185f);
                var toViewer=(cameraPosition-center).normalized;
                var source=center+toViewer*Min(.065f,distance*.046f);
                Sprite(source,halo,halo,Red*(.69f*v),1);
                Sprite(source,halo*.32f,halo*.32f,Red*(1.55f*v),1);
                Sprite(source,core*2.28f,core*2.28f,Red*(1.86f*v));
                Sprite(source,core,core,White*(5.35f*v));
                Sprite(source,halo*.83f,core*.34f,Fire*(.67f*v),1);
                Sprite(source,core*.32f,halo*.44f,Fire*(.43f*v),1);
                if(age<.13f)Sprite(source,halo*.75f,halo*.75f,Fire*((1-age/.13f)*2.45f));
            }
            mesh.Clear(false);
            mesh.SetVertices(points);mesh.SetColors(tints);mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0,true);
        }
    }
}
