using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // One local metre is one world metre. Route stationing stays in Z so even
    // a walker on a ledge, in the water or behind a closed door has a unique chainage.
    [DisallowMultipleComponent]
    public sealed partial class Karst : MonoBehaviour
    {
        public const int Zones=10;
        public const float Length=170;
        const float Drop=4.8f;
        const float Sill=1.84f;
        const float End=Zones*Length;
        static Vector3 X=>Vector3.right;
        static Vector3 Y=>Vector3.up;
        static Vector3 Z=>Vector3.forward;
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        readonly Transform[] shutters=new Transform[Zones];
        readonly Transform[] art=new Transform[Zones];
        readonly MeshRenderer[] vault=new MeshRenderer[Zones];
        readonly List<Object> owned=new List<Object>();
        readonly List<Surge> pools=new List<Surge>();
        readonly List<Filament> lamps=new List<Filament>();
        readonly Dictionary<Transform,Transform> physical=new Dictionary<Transform,Transform>(Zones);
        readonly float[] guestPositions=new float[AlderGame.PlayerLimit];
        float nextGuestScan;
        AlderGame sessionOwner;
        Camera eye;
        int opened;
        bool live;

        public static Karst Build(Transform parent,Camera owner=null)
        {
            var node=Child(parent,"The Creation   /   Blackwater strata");
            var cave=node.gameObject.AddComponent<Karst>();
            // A same-process loopback guest shares the host's physical scene.
            // A camera-disabled replica still needs coordinates, not more colliders.
            cave.eye=owner;
            if(owner)cave.sessionOwner=owner.GetComponent<AlderGame>();
            if(owner&&!owner.enabled){node.gameObject.SetActive(false);return cave;}
            cave.Finish();
            return cave;
        }

        static Transform Child(Transform parent,string label)
        {
            var node=new GameObject(label){hideFlags=HideFlags.DontSave}.transform;
            node.SetParent(parent,false);
            return node;
        }

        void Finish()
        {
            Palette();
            CaveAir();
            for(int i=0;i<Zones;i++)
            {
                var root=Child(transform,(i+1).ToString("00")+"   /   "+Title(i));
                art[i]=Child(root,"Relief and working lamps");
                // A host camera leaving a chamber may disable its artwork. The
                // corresponding prop colliders must still block guest hunters.
                physical.Add(art[i],Child(root,"Excavation / collision"));
                var shell=Hull(root,i);
                vault[i]=shell;
                if(Riven(i))BrokenSpan(root,i);
                Bulkhead(root,i);
            }
            live=true;
            Observe();
        }

        static string Title(int zone)=>zone switch{
            0=>"The sink",1=>"Survey line",2=>"The bells",3=>"Sump",
            4=>"Fossil tide",5=>"Distribution",6=>"Silver fault",
            7=>"The moulds",8=>"Isolation",_=>"Storm overflow"
        };

        public Vector3 Spawn=>transform.TransformPoint(V(0,-1.268f,0));
        public Vector3 Sky=>transform.TransformPoint(V(0,42,0));
        public Vector3 Exit=>World(End+12);
        public Vector3 Gate(int zone)=>World((zone+1)*Length);
        public Vector3 Checkpoint(int zone)=>World(zone*Length+(zone==0?19:6));
        public Vector3 Station(int zone,int index)=>World(StationZ(zone,index),1.6f);
        public float StationYaw(int zone,int index)=>transform.eulerAngles.y+180;
        public static float StationT(int index)=>index switch{0=>.16f,1=>.38f,2=>.64f,_=>.86f};
        static float StationZ(int zone,int index)=>(zone+StationT(index))*Length;

        public int Zone(Vector3 world)=>Sector(transform.InverseTransformPoint(world).z);
        static int Sector(float z)=>Clamp(FloorToInt(z/Length),0,Zones-1);
        public float Progress(Vector3 world)
        {
            float z=transform.InverseTransformPoint(world).z;
            return Clamp01(z/Length-Sector(z));
        }
        public Vector3 At(int zone,float fraction,float lateral=0)=>World((zone+Clamp01(fraction))*Length,lateral);
        public float Heading(int zone,float fraction)
        {
            float z=(zone+Clamp01(fraction))*Length;
            return transform.eulerAngles.y+Atan2(Centre(z+1)-Centre(z-1),2)*Rad2Deg;
        }
        Vector3 World(float z,float lateral=0)=>transform.TransformPoint(Path(z,lateral));
        static Vector3 Path(float z,float lateral=0)=>V(Centre(z)+lateral,Level(z),z);
        // The elevation reported for a broken span is that of its decking.
        // Fell into the sump instead? Restart on the launch apron with running room.
        public bool NeedsRescue(Vector3 world)
        {
            var p=transform.InverseTransformPoint(world);
            return p.y<Level(p.z)-2.7f;
        }
        public Vector3 ResetPoint(Vector3 world)
        {
            var p=transform.InverseTransformPoint(world);
            int zone=Sector(p.z);
            return Riven(zone)&&p.z-zone*Length>73?World(zone*Length+71):Checkpoint(zone);
        }
        public float PoolDepth(Vector3 world)
        {
            var p=transform.InverseTransformPoint(world);
            if(p.z< -19||p.z>19||Abs(p.x)>25)return 0;
            return Max(0,-p.y);
        }
        public void SetOpen(int count)
        {
            count=Clamp(count,0,Zones);
            if(count==opened)return;
            opened=count;
            for(int i=0;i<Zones;i++)
                if(shutters[i])shutters[i].localPosition=i<count?Y*3.42f:Vector3.zero;
        }

        // Irregular bends; the transfer spans and the terminal sewer are straight.
        static float Blend(float lo,float hi,float v)=>SmoothStep(0,1,InverseLerp(lo,hi,v));
        static bool Riven(int i)=>i==1||i==3||i==6||i==8;
        static float Iron(float z)
        {
            int zone=Sector(z);
            float u=z-zone*Length;
            if(zone==9)return Blend(124,148,u);
            return Riven(zone)?Blend(51,70,u)*(1-Blend(104,125,u)):0;
        }
        static float BaseCentre(float z)=>6.4f*Sin(z*.046f)+4.35f*Sin(z*.083f)+9.1f*Sin(z*.017f);
        static float Centre(float z)
        {
            if(z>End+21)return BaseCentre(End)-16*Blend(End+21,End+51,z);
            float line=Sector(z)==9?End:Sector(z)*Length+88;
            return Lerp(BaseCentre(z),BaseCentre(line),Iron(z))*Blend(16,51,z);
        }
        static float BaseHeight(float z)=>1.1f+2.85f*Sin(z*.024f)+1.23f*Sin(z*.061f)-8*Sin(z*.00187f);
        static float Level(float z)
        {
            float line=Sector(z)==9?End:Sector(z)*Length+88;
            float h=Lerp(BaseHeight(z),BaseHeight(line),Iron(z));
            if(z>38)return h;
            return Lerp(-1.72f,.65f,Blend(3,18,z))*(1-Blend(19,38,z))+h*Blend(19,38,z);
        }
        static float Width(float z)
        {
            float width=8.3f+3.1f*Sin(.078f*z)+1.65f*Sin(.184f*z-1.83f)+1.2f*Cos(.115f*z);
            float nearGate=Blend(4,20,Abs(Repeat(z+85,Length)-85));
            float body=Lerp(5.7f,Max(4.8f,width),nearGate);
            float band=Sector(z)==9?4.45f:4.4f;
            return Lerp(18.4f,Lerp(body,band,Iron(z)),Blend(12,36,z));
        }
        static float Crown(float z)
        {
            float rise=Max(6.21f,9.85f+3.47f*Sin(z*.056f+.24f)+2.1f*Cos(.101f*z));
            if(Sector(z)==2||Sector(z)==7)rise+=3.85f*Blend(0,13,Abs(Repeat(z+85,Length)-85));
            return Lerp(21.5f,Lerp(rise,6.4f,Sector(z)==9?Iron(z):0),Blend(12,38,z));
        }

        // Physics exists end to end for the host. Decorative strata are generated
        // lazily and retained for return visits. No far lamps or prop draw calls.
        // The sky is visible up the bore, but cannot light the chambers. Keep
        // the override local to the underground coordinates, including during
        // the camera cut back to River Road. No edits to the storm profile.
        void CaveAir(){
            var box=Child(transform,"Limestone / underground light exclusion");
            box.localPosition=V(0,8,End*.5f);
            var trigger=box.gameObject.AddComponent<BoxCollider>();
            trigger.isTrigger=true;trigger.size=V(168,92,End+174);
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            profile.hideFlags=HideFlags.DontSave;owned.Add(profile);
            var sky=profile.Add<IndirectLightingController>();
            sky.indirectDiffuseLightingMultiplier.Override(.37f);
            sky.reflectionLightingMultiplier.Override(.36f);
            sky.reflectionProbeIntensityMultiplier.Override(.75f);
            var fog=profile.Add<Fog>();
            fog.globalLightProbeDimmer.Override(.23f);
            fog.tint.Override(new Color(.146f,.222f,.301f));
            fog.albedo.Override(new Color(.63f,.71f,.761f));
            fog.meanFreePath.Override(43);
            fog.depthExtent.Override(64);
            owned.Add(sky);owned.Add(fog);
            var volume=box.gameObject.AddComponent<Volume>();
            volume.priority=140;volume.isGlobal=false;
            volume.weight=1;volume.blendDistance=1;volume.sharedProfile=profile;
        }

        // Build into inactive objects while the player is still outside the
        // visibility limit. A warp or a late join drains just the missing
        // visible work immediately. No coroutine outlives this cave or runs
        // during a surface camera cut. Loopback observers never call Finish.
        readonly System.Collections.IEnumerator[] jobs=new System.Collections.IEnumerator[Zones];
        readonly int[] progress=new int[Zones]; // 1 for fixtures, then four banks
        bool preparing;

        System.Collections.IEnumerator BuildZone(int zone)
        {
            foreach(var step in Dress(zone))yield return step;
            progress[zone]=1;
            yield return null;
            foreach(var step in Fractures(art[zone],zone))yield return step;
        }

        static int Target(int zone,float z,float ahead)
        {
            int n=1;
            while(n<=4&&BandCentre(zone,n-1)-z<=ahead)n++;
            return n;
        }

        bool Prepare(int zone,float z,bool visible,ref bool available)
        {
            if(progress[zone]==5)return false;
            int target=Target(zone,z,125);
            if(progress[zone]>=target)return false;
            var job=jobs[zone]??=BuildZone(zone);
            int required=visible?Target(zone,z,97):0;
            // Cap speculative work across the whole cave at approximately a
            // millisecond. A native mesh operation is the smallest work unit.
            if(progress[zone]<required){
                available=false;
                while(progress[zone]<required&&job.MoveNext()){}
            }else if(available){
                available=false;
                long until=System.Diagnostics.Stopwatch.GetTimestamp()+System.Diagnostics.Stopwatch.Frequency/1000;
                while(job.MoveNext()&&progress[zone]<target&&System.Diagnostics.Stopwatch.GetTimestamp()<until){}
            }
            if(progress[zone]==5)jobs[zone]=null;
            return progress[zone]<target;
        }

        internal void PrepareLanding()
        {
            if(!live)return;
            bool available=true;
            Prepare(0,0,false,ref available);
        }

        int GuestPositions()
        {
            int n=0;
            if(!sessionOwner||!sessionOwner.Session||!sessionOwner.Session.IsServer)return n;
            foreach(var guest in ReachPlayer.Walkers){
                if(!guest||guest==sessionOwner.Local||!guest.InWorld(sessionOwner))continue;
                var local=transform.InverseTransformPoint(guest.transform.position);
                if(Abs(local.x)>140||local.z< -35||local.z>End+91)continue;
                guestPositions[n++]=local.z;
                if(n==guestPositions.Length)break;
            }
            return n;
        }

        float lastSectionZ=float.NegativeInfinity;
        bool wasNearby;
        void Observe()
        {
            if(!eye||!eye.enabled)
            {
                eye=Camera.main;
                if(!eye)foreach(var game in FindObjectsByType<AlderGame>())
                    if(game.TryGetComponent<Camera>(out var candidate)&&candidate.enabled){eye=candidate;break;}
            }
            var p=eye?transform.InverseTransformPoint(eye.transform.position):Vector3.zero;
            bool nearby=Abs(p.x)<140;
            bool poll=ReachPlayer.Walkers.Count>1&&Time.unscaledTime>=nextGuestScan;
            if(!preparing&&!poll&&nearby==wasNearby&&Abs(p.z-lastSectionZ)<1.8f)return;
            if(!sessionOwner&&eye)sessionOwner=eye.GetComponent<AlderGame>();
            int guests=GuestPositions();
            nextGuestScan=Time.unscaledTime+.135f;
            preparing=false;
            bool available=true;
            lastSectionZ=p.z;wasNearby=nearby;
            // Individual rock sectors are culled below.
            for(int i=0;i<Zones;i++)
            {
                float margin=Abs(p.z-(i+.5f)*Length)-Length*.5f;
                // Leave a generous apron before the longest flashlight throw.
                // Physics stays on for distant co-op players.
                bool visible=nearby&&margin<(art[i].gameObject.activeSelf?101:91);
                // Follow distant guests even when the host stands still. Only
                // the camera can turn on lights and renderers. Guests warm the
                // same seeded batches and their physical props independently.
                if(nearby&&margin<149)preparing|=Prepare(i,p.z,visible,ref available);
                for(int g=0;g<guests&&progress[i]<5;g++){
                    float gap=Abs(guestPositions[g]-(i+.5f)*Length)-Length*.5f;
                    if(gap<109)preparing|=Prepare(i,guestPositions[g],gap<45,ref available);
                }
                if(art[i].gameObject.activeSelf!=visible)art[i].gameObject.SetActive(visible);
                bool ahead=nearby&&margin<153;
                if(vault[i].enabled!=ahead)vault[i].enabled=ahead;
            }
            foreach(var band in beds){
                bool show=nearby&&Abs(band.z-p.z)<91;
                if(band.draw.enabled!=show)band.draw.enabled=show;
            }
        }
        void LateUpdate()
        {
            if(!live)return;
            Observe();
            if(!eye)return;
            var p=transform.InverseTransformPoint(eye.transform.position);
            if(Abs(p.x)>140)return;
            float now=Time.time;
            foreach(var lamp in lamps)
            {
                float metres2=(lamp.position-p).sqrMagnitude;
                bool powered=metres2<46*46;
                if(lamp.bulb.enabled!=powered)lamp.bulb.enabled=powered;
                if(!powered)continue;
                float v=1-Blend(29*29,46*46,metres2);
                if(lamp.phase>=0){
                    float t=now*1.37f+lamp.phase;
                    v*=1-.93f*Blend(.68f,.92f,PerlinNoise(t*.154f,lamp.phase))*Abs(Sin(t*10.8f));
                }
                if(Abs(lamp.bulb.intensity-lamp.power*v)>.35f)lamp.bulb.intensity=lamp.power*v;
            }
            foreach(var pool in pools)if(Abs(pool.z-p.z)<54)pool.Tick(now,p,eye);
        }

        void OnDestroy()
        {
            foreach(var asset in owned)if(asset)Destroy(asset);
            owned.Clear();
        }
    }
}
