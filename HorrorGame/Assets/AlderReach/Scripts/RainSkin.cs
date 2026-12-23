using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Experimental.Rendering;

namespace Alder
{
    /// <summary>
    /// Coat only the exposed parts of the authored surfaces. The first pass
    /// feeds normals and roughness to HDRP lighting and SSR. The second retains
    /// narrow lamp highlights whose source is outside the screen-space trace.
    /// </summary>
    [DisallowMultipleComponent, RequireComponent(typeof(Camera)), DefaultExecutionOrder(987)]
    public sealed class RainSkin : MonoBehaviour
    {
        enum Bed { Street, Trail, Walk, Earth, Lacquer, Stone, Roadside, Timber, Railing, Yard }
        struct Patch
        {
            public MeshRenderer renderer;
            public int slot;
            public Bed bed;
            public float reach;
            public Vector3 nearMin,nearMax;
            public bool seen;
        }

        const int LampLimit=6, PulseLimit=6;
        readonly Vector4[] lights=new Vector4[LampLimit], pulses=new Vector4[PulseLimit];
        readonly float[] costs=new float[LampLimit];
        struct Fixture
        {
            public Light lamp;
            public float radius, scale, visibility;
        }
        Fixture[] fixtures;
        Vector3 fixtureEye;
        readonly Plane[] planes=new Plane[6];
        readonly List<Material> slots=new List<Material>(16);
        Patch[] surfaces;
        int head;
        Camera view;
        AlderWeather weather;
        AlderGame game;
        NightPresence sightings;
        Texture2D basins, lenses;
        Material coat;
        CustomPassVolume film, flare;
        bool missing;

        public int PatchCount => surfaces?.Length??0;
        public int Visible { get; private set; }
        public int DrawnFrames { get; private set; }
        public int ReflectionFrames { get; private set; }
        public int WakeCount { get; private set; }
        public int LampCount { get; private set; }
        public int Autos { get; private set; }

        static readonly int Saved=Shader.PropertyToID("_ARSavedNormals"),
            Points=Shader.PropertyToID("_ARPoints"), Steps=Shader.PropertyToID("_ARSteps"),
            Domain=Shader.PropertyToID("_ARBed"), State=Shader.PropertyToID("_ARState");

        [Serializable]
        sealed class SurfacePass : CustomPass
        {
            [NonSerialized] public RainSkin owner;
            public bool reflection;
            RTHandle saved;
            protected override bool executeInSceneView => false;
            protected override void Setup(ScriptableRenderContext renderContext,CommandBuffer cmd)
            {
                if(!reflection)
                    saved=RTHandles.Alloc(Vector2.one,slices:TextureXR.slices,dimension:TextureXR.dimension,
                        colorFormat:GraphicsFormat.R8G8B8A8_UNorm,useDynamicScale:true,name:"Alder / uncoated normal");
            }
            protected override void Execute(CustomPassContext ctx)
            {
                if(owner && owner.isActiveAndEnabled && owner.coat && ctx.hdCamera.camera==owner.view)
                    owner.Draw(ctx,reflection,saved);
            }
            protected override void Cleanup()
            {
                saved?.Release();
                saved=null;
            }
        }

        CustomPassVolume Install(CustomPassInjectionPoint stage,bool reflection)
        {
            var label=reflection?"Alder / broken lamp trails":"Alder / surface water";
            var container=new GameObject(label) { hideFlags=HideFlags.HideAndDontSave };
            var volume=container.AddComponent<CustomPassVolume>();
            volume.targetCamera=view;
            volume.injectionPoint=stage;
            volume.customPasses.Add(new SurfacePass {
                name=label, owner=this, reflection=reflection,
                targetColorBuffer=CustomPass.TargetBuffer.None, targetDepthBuffer=CustomPass.TargetBuffer.None
            });
            return volume;
        }

        static Texture2D Field(string key,int size)
        {
            var payload=Resources.Load<TextAsset>("Cloudburst/"+key);
            if(!payload || payload.dataSize!=4*size*size)return null;
            var field=new Texture2D(size,size,TextureFormat.RGBA32,true,true) {
                name=key, hideFlags=HideFlags.HideAndDontSave, wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear, anisoLevel=4
            };
            field.SetPixelData(payload.GetData<byte>(),0);
            field.Apply(true,true);
            return field;
        }

        // DownpourField calls this once before it sizes its emitter budgets.
        // Use the existing impact simulation so an object below a rail catches
        // a falling drop. No duplicate particles, physics or persistent scene edits.
        public static DownpourField.Eave[] WithRailCaps(DownpourField.Eave[] edges)
        {
            var creek=GameObject.Find("05   Fern Creek");
            if(!creek || edges==null)return edges;
            var bridge=creek.transform;
            Vector3 Edge(float side,float z)=>bridge.TransformPoint(.718f*side,1.055f,z);
            var first=Edge(-1,-5.91f);
            foreach(var edge in edges)if((edge.a-first).sqrMagnitude<.0001f)return edges;
            var feeds=new List<DownpourField.Eave>(edges.Length+2);
            feeds.AddRange(edges);
            for(int side=-1;side<=1;side+=2)
                feeds.Add(new DownpourField.Eave{a=Edge(side,-5.91f),b=Edge(side,5.91f),rate=13.7f});
            return feeds.ToArray();
        }

        static bool Starts(string s,string key) => s.StartsWith(key,StringComparison.Ordinal);

        void Survey()
        {
            var sites=new List<Patch>(320);
            Autos=0;
            foreach(var r in FindObjectsByType<MeshRenderer>())
            {
                if(!r || r.gameObject.scene!=gameObject.scene)continue;
                string n=r.name;
                bool course=n.EndsWith(" • wearing course",StringComparison.Ordinal);
                bool car=n.EndsWith(" · coachwork",StringComparison.Ordinal);
                bool bridge=Starts(n,"03 / River span · deck");
                Bed kind;
                float metres=95;
                if(course || bridge || n=="Footing   /   Hall asphalt")kind=Bed.Street;
                else if(n=="05 · Fern Creek / sawn deck and joists" || n=="06 · Overlook / weathered timber balustrade"
                    || n=="05 • Fern Creek / splice plates, wedges and checking" || n=="Back garden / timber pales")
                    {kind=Bed.Timber;metres=27;}
                else if(n=="03 / South galvanized handrail"||n=="03 / North galvanized handrail")
                    {kind=Bed.Railing;metres=27;}
                else if(Starts(n,"Watershed ") || Starts(n,"Flood terrace • wet") || Starts(n,"05 · Graded ravine"))
                    {kind=Bed.Earth;metres=42;}
                else if(car){kind=Bed.Lacquer;metres=24;}
                else if(Starts(n,"Wet cobbles • graded fragments")){kind=Bed.Stone;metres=18;}
                else if(n=="Residential / paths and aprons"){kind=Bed.Walk;metres=48;}
                else if(Starts(n,"Main street  /  apron") || n=="Delivery apron" || n=="Service lane taper")
                    kind=Bed.Walk;
                else if(n=="Mill apron"){kind=Bed.Yard;metres=62;}
                else if(Starts(n,"Footfall • muddy gravel") || n=="Civic grounds" ||
                    n=="Relay verge" || n=="Footing   /   Relay gravel" || n=="Footing   /   Lookout stone")
                    {kind=Bed.Roadside;metres=58;}
                else continue;
                // All selected beds and parked chassis are stationary. Cache
                // broad-phase bounds to reject the 1,600+ riverbank batches
                // without querying native Renderer state all along the river.
                var bounds=r.bounds;
                Vector3 extent=Vector3.one*metres;
                r.GetSharedMaterials(slots);
                for(int i=0;i<slots.Count;i++)
                {
                    if(!slots[i]||slots[i].renderQueue>=2501)continue;
                    var label=slots[i].name;
                    var bed=kind;
                    if(car)
                    {
                        if(!Starts(label,"Motor · lacquer "))continue;
                        Autos++;
                    }
                    else if(kind==Bed.Timber)
                    {
                        if(Starts(label,"metal ") || Starts(label,"zinc "))bed=Bed.Railing;
                        else if(!Starts(label,"wood "))continue;
                    }
                    else if(bridge)
                    {
                        if(Starts(label,"Wet • brushed walk"))bed=Bed.Walk;
                        else if(!Starts(label,"asphalt "))continue;
                    }
                    else if(course)
                    {
                        if(Starts(label,"Rain • duff")||Starts(label,"Rain • limestone"))bed=Bed.Trail;
                    }
                    else if(kind==Bed.Walk || kind==Bed.Roadside)
                    {
                        if(Starts(label,"asphalt "))bed=Bed.Street;
                        else if(Starts(label,"gravel ") || Starts(label,"dirt ") ||
                            Starts(label,"North Spur • wind-roughened ruts") || Starts(label,"Footpath • wet silt"))bed=Bed.Roadside;
                        // The civic and residential meshes also batch foliage,
                        // mailbox lettering and wood into these same renderers.
                        else if(!Starts(label,"concrete ") && !Starts(label,"Kerb • ") &&
                            !Starts(label,"Sidewalk • "))continue;
                    }
                    sites.Add(new Patch {renderer=r,slot=i,bed=bed,reach=metres*metres,
                        nearMin=bounds.min-extent,nearMax=bounds.max+extent});
                }
            }
            slots.Clear();
            sites.Sort((a,b)=>((int)a.bed).CompareTo((int)b.bed));
            surfaces=sites.ToArray();
        }

        void Begin()
        {
            game=GetComponent<AlderGame>();
            sightings=GetComponent<NightPresence>();
            weather=GetComponent<AlderWeather>();
            FindFixtures();
            var shader=Resources.Load<Shader>("Cloudburst/RainSkin");
            basins=Field("Basins",1024);
            lenses=Field("Condensation",512);
            if(!shader || !shader.isSupported || !basins || !lenses)
            {
                missing=true;
                Debug.LogWarning("Alder rain surface fields or shader unavailable. Using authored weather materials.",this);
                return;
            }
            coat=CoreUtils.CreateEngineMaterial(shader);
            coat.SetTexture("_ARBasins",basins);
            coat.SetTexture("_ARLenses",lenses);
            Survey();
            film=Install(CustomPassInjectionPoint.AfterOpaqueDepthAndNormal,false);
            flare=Install(CustomPassInjectionPoint.AfterOpaqueColor,true);
        }

        void OnEnable() { view=GetComponent<Camera>(); }
        void OnDisable()
        {
            if(film){film.enabled=false;CoreUtils.Destroy(film.gameObject);}
            if(flare){flare.enabled=false;CoreUtils.Destroy(flare.gameObject);}
            CoreUtils.Destroy(coat);
            CoreUtils.Destroy(basins);
            CoreUtils.Destroy(lenses);
            coat=null;
            surfaces=null;
            missing=false;
            Array.Clear(pulses,0,pulses.Length);
        }

        // Read the existing foot contacts on each locally animated rig. This
        // leaves the motion packet, water currents, audio and physics alone.
        void Step(ReachPlayer player)
        {
            if(!player||!player.body||!player.Grounded||player.Seated||player.Incapacitated||
               player.WaterDepth>.06f||player.InHouse)return;
            var pose=player.body;
            if(!pose.leftStep&&!pose.rightStep)return;
            if((player.transform.position-transform.position).sqrMagnitude>196)return;
            string joint=pose.leftStep?"LFoot":"RFoot";
            foreach(var bone in pose.joints)
                if(bone&&bone.name==joint)
                {
                    Vector3 centre=bone.position+player.transform.forward*.083f;
                    pulses[head]=new Vector4(centre.x,centre.z,Time.time,.63f+.37f*Mathf.Clamp01(player.Speed/ReachPlayer.RunSpeed));
                    head=(head+1)%PulseLimit;
                    WakeCount++;
                    break;
                }
        }

        void LateUpdate()
        {
            if(!Application.isPlaying || !view || !view.enabled || missing)return;
            if(!coat)Begin();
            if(!coat||!game)return;
            Step(game.Local);
            if(sightings && sightings.isActiveAndEnabled && sightings.Current.Visible &&
                (uint)sightings.Current.variant<(uint)sightings.actors.Length){
                var form=sightings.actors[sightings.Current.variant];
                if(form)form.WetContacts(pulses,ref head,transform.position);
            }
            var session=game.Session;
            if(!session || !session.IsListening || session.SpawnManager==null)return;
            foreach(var obj in session.SpawnManager.SpawnedObjectsList)
                if(obj && obj.TryGetComponent<ReachPlayer>(out var player)&&player!=game.Local)Step(player);
        }

        void FindFixtures()
        {
            var found=new List<Fixture>(32);
            var grid=GetComponent<DarkHours>();
            if(grid && grid.circuits!=null)
                foreach(var c in grid.circuits)
                    if(c.street && c.source && !c.failed)
                        found.Add(new Fixture{lamp=c.source,radius=72,scale=1});
            // The mill hoods and arcade lamps are independent of DarkHours.
            foreach(var lamp in FindObjectsByType<Light>())
            {
                if(!lamp || lamp.gameObject.scene!=gameObject.scene)continue;
                if(lamp.name=="Practical ffad57")
                    found.Add(new Fixture{lamp=lamp,radius=39,scale=1.21f});
                else if(lamp.name=="Practical ffd094")
                    found.Add(new Fixture{lamp=lamp,radius=28,scale=2.04f});
            }
            fixtures=found.ToArray();
        }

        void Fixtures(Vector3 eye)
        {
            LampCount=0;
            bool jump=(eye-fixtureEye).sqrMagnitude>25 || ReflectionFrames==0;
            fixtureEye=eye;
            var forward=view.transform.forward;
            for(int i=0;i<fixtures.Length;i++)
            {
                ref var fixture=ref fixtures[i];
                Light lamp=fixture.lamp;
                if(!lamp||!lamp.isActiveAndEnabled||lamp.intensity<.2f)continue;
                Vector3 pos=lamp.transform.position, delta=pos-eye;
                float distance=delta.sqrMagnitude;
                if(distance>fixture.radius*fixture.radius || Vector3.Dot(forward,delta)<-2)continue;
                // Trace from the mirrored footprint, not the eye. A fence
                // can shadow a puddle while its luminaire remains in view.
                const float eyeHeight=1.54f;
                float fraction=eyeHeight/Mathf.Max(.25f,delta.y+2*eyeHeight);
                var receiver=eye+new Vector3(delta.x*fraction,-eyeHeight+.15f,delta.z*fraction);
                var ray=pos-receiver;
                bool blocked=Physics.Raycast(receiver,ray.normalized,ray.magnitude-.34f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                float target=blocked?0:1;
                float access=fixture.visibility=jump?target:
                    Mathf.MoveTowards(fixture.visibility,target,Time.unscaledDeltaTime*4.6f);
                access*=Mathf.Clamp01((1-Mathf.Sqrt(distance)/fixture.radius)*3.4f);
                if(access<.001f)continue;
                int idx=LampCount;
                while(idx>0&&distance<costs[idx-1])idx--;
                if(idx>=LampLimit)continue;
                LampCount=Mathf.Min(LampCount+1,LampLimit);
                for(int j=LampCount-1;j>idx;j--){lights[j]=lights[j-1];costs[j]=costs[j-1];}
                costs[idx]=distance;
                lights[idx]=new Vector4(pos.x,pos.y,pos.z,access*Mathf.Min(lamp.intensity*fixture.scale/7550f,1.8f));
            }
        }

        void Draw(CustomPassContext ctx,bool reflect,RTHandle saved)
        {
            float wet=weather?Mathf.Clamp01(weather.Wetness):1;
            if(wet<.02f || ctx.cameraNormalBuffer?.rt==null||ctx.cameraNormalBuffer.rt.antiAliasing>1)return;
            var cmd=ctx.cmd;
            if(!reflect)
            {
                Vector3 eye=view.transform.position;
                GeometryUtility.CalculateFrustumPlanes(view,planes);
                int count=0, mask=view.cullingMask;
                for(int i=0;i<surfaces.Length;i++)
                {
                    ref var site=ref surfaces[i];
                    site.seen=false;
                    if(eye.x<site.nearMin.x||eye.x>site.nearMax.x||eye.z<site.nearMin.z||
                        eye.z>site.nearMax.z||eye.y<site.nearMin.y||eye.y>site.nearMax.y)continue;
                    var r=site.renderer;
                    if(!r||!r.enabled||r.forceRenderingOff||!r.gameObject.activeInHierarchy||
                        (mask&(1<<r.gameObject.layer))==0)continue;
                    var bounds=r.bounds;
                    if(bounds.SqrDistance(eye)>site.reach||!GeometryUtility.TestPlanesAABB(planes,bounds))continue;
                    site.seen=true;
                    count++;
                }
                Visible=count;
                if(count==0)return;
                DrawnFrames++;
                CustomPassUtils.Copy(ctx,ctx.cameraNormalBuffer,saved);
                cmd.SetGlobalTexture(Saved,saved);
                cmd.SetGlobalVectorArray(Steps,pulses);
                CoreUtils.SetRenderTarget(cmd,ctx.cameraNormalBuffer,ctx.cameraDepthBuffer,ClearFlag.None);
            }
            else
            {
                if(Visible==0)return;
                Fixtures(view.transform.position);
                ReflectionFrames++;
                cmd.SetGlobalTexture(Saved,ctx.cameraNormalBuffer);
                cmd.SetGlobalVectorArray(Points,lights);
                CoreUtils.SetRenderTarget(cmd,ctx.cameraColorBuffer,ctx.cameraDepthBuffer,ClearFlag.None);
            }
            cmd.SetGlobalVector(State,new Vector4(Time.time,wet,LampCount,0));
            int domain=-1;
            for(int i=0;i<surfaces.Length;i++)
            {
                ref var site=ref surfaces[i];
                if(!site.seen||!site.renderer)continue;
                if(reflect && site.bed!=Bed.Street && site.bed!=Bed.Walk && site.bed!=Bed.Trail &&
                    site.bed!=Bed.Roadside && site.bed!=Bed.Yard)continue;
                if(domain!=(int)site.bed)
                {
                    domain=(int)site.bed;
                    cmd.SetGlobalFloat(Domain,domain);
                }
                cmd.DrawRenderer(site.renderer,coat,site.slot,reflect?1:0);
            }
        }
    }
}
