using System;
using UnityEngine;
using Unity.Netcode;
using static UnityEngine.Mathf;

namespace Alder
{
    internal struct CaveHunt : INetworkSerializable,IEquatable<CaveHunt>
    {
        public int serial;
        public byte variant;
        public ulong victim;
        public float since;
        public Vector3 anchor;
        public bool Equals(CaveHunt b)=>serial==b.serial&&variant==b.variant&&victim==b.victim&&since==b.since&&anchor.Equals(b.anchor);
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref serial);s.SerializeValue(ref variant);s.SerializeValue(ref victim);
            s.SerializeValue(ref since);s.SerializeValue(ref anchor);
        }
    }
    public sealed partial class ReachPlayer
    {
        readonly NetworkVariable<CaveHunt> hunting=new NetworkVariable<CaveHunt>();
        internal CaveHunt Hunting=>hunting.Value;
        internal void BroadcastHunt(CaveHunt h){if(IsSpawned&&IsServer)hunting.Value=h;}
        internal bool MovingBelow=>Speed>.49f||(!Grounded&&Abs(Vertical)>2.8f);
    }
    public sealed partial class CreationPassage
    {
        readonly Transform[] forms=new Transform[3];
        Transform animal;
        Light organ;
        int beast=-1,lastSerial;
        float nextStir,nextChitter;
        CaveHunt lone;
        bool Threatened;
        CaveHunt Attack=>game.Session&&game.hostBody?game.hostBody.Hunting:lone;
        void Tell(CaveHunt h){
            if(game.Session&&game.hostBody)game.hostBody.BroadcastHunt(h);else lone=h;
        }
        void BuildFauna(){
            animal=Node(below,"The brood",Vector3.zero);
            string[] kinds={"Treadler","Wick","Rafter"};
            DyeBrood();
            portrait=Node(below,"The memory of a face",Vector3.zero);
            for(int i=0;i<3;i++){
                brood[i]=Mold(kinds[i],i,animal);
                forms[i]=brood[i].transform;
                startle[i]=Instantiate(brood[i],portrait,false);
                // Shadowless, transient copies borrow meshes and bone weights.
                foreach(var r in startle[i].GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                    r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    r.updateWhenOffscreen=true;
                }
            }
            organ=BroodLamp(animal,new Color(.847f,.911f,.988f));
            rim=BroodLamp(animal,new Color(.69f,.81f,.96f));
            portraitKey=BroodLamp(portrait,new Color(1,.87f,.76f));
            portraitEdge=BroodLamp(portrait,new Color(.697f,.83f,.967f));
            impression=null;portrait.gameObject.SetActive(false);Threatened=false;
            nextStir=Now+23;animal.gameObject.SetActive(false);lone=default;lastSerial=0;beast=-1;
        }
        static ulong Tag(ReachPlayer p)=>p.IsSpawned?p.OwnerClientId+1:1;
        static bool Provoked(int kind,ReachPlayer p)=>kind switch{
            0=>p.Speed>3.28f,1=>p.BeamOn,_=>p.MovingBelow
        };
        bool Candidate(ReachPlayer p)=>p&&p.InWorld(game)&&!p.Protected&&!p.Seated&&
            p.transform.position.x>Origin.x-60&&!cave.NeedsRescue(p.transform.position);
        void Stir(){
            if(Now<nextStir)return;
            nextStir=Now+.55f;
            int lead=Min(State.solved/4,9);
            var type=(byte)((lead+Attack.serial)%3);
            ReachPlayer choice=null;float highest=-1;
            foreach(var p in ReachPlayer.Walkers){
                if(!Candidate(p))continue;
                int z=cave.Zone(p.transform.position);
                float t=cave.Progress(p.transform.position);
                if(t<.083f||t>.942f||t>.405f&&t<.622f)continue;
                if(!Provoked(type,p))continue;
                float priority=z+t;
                if(priority>highest){highest=priority;choice=p;}
            }
            if(!choice)return;
            var pos=choice.transform.position;
            int zone=cave.Zone(pos);
            float q=cave.Progress(pos);
            Vector3 start=cave.At(zone,Clamp(q+(type==0?-.048f:.036f),.04f,.975f));
            if(Physics.Linecast(pos+Vector3.up*1.24f,start+Vector3.up*1.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return;
            Tell(new CaveHunt{serial=Attack.serial+1,variant=type,victim=Tag(choice),since=Now,anchor=start});
        }
        void TickFauna(){
            var state=Attack;
            if(state.victim==0&&Authority){Stir();state=Attack;}
            Threatened=false;
            ReachPlayer target=null;
            if(state.victim!=0)foreach(var p in ReachPlayer.Walkers)
                if(p&&p.InWorld(game)&&Tag(p)==state.victim){target=p;break;}
            if(!target){
                if(animal.gameObject.activeSelf)animal.gameObject.SetActive(false);
                if(Authority&&state.victim!=0){state.victim=0;Tell(state);nextStir=Now+19;}
                return;
            }
            float age=Max(0,Now-state.since);
            beast=state.variant;
            if(!animal.gameObject.activeSelf||state.serial!=lastSerial){
                for(int i=0;i<3;i++)forms[i].gameObject.SetActive(i==beast);
                animal.gameObject.SetActive(true);lastSerial=state.serial;
                nextChitter=Now;attackDistance=0;oldFoot=state.anchor;
            }
            float rush=Ease(2.25f,5.7f,age);
            Vector3 goal=target.transform.position;
            Vector3 d=goal-state.anchor;d.y=0;
            float reach=Min(1,(Max(0,age-2.25f)*16f)/Max(1,d.magnitude));
            float advance=Min(reach,rush);
            var feet=Vector3.Lerp(state.anchor,goal,advance);
            if(d.sqrMagnitude>.01f)feet-=d.normalized*.52f*advance;
            if(Physics.Raycast(feet+Vector3.up*1.8f,Vector3.down,out var hit,4,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&!hit.collider.GetComponentInParent<ReachPlayer>())feet.y=hit.point.y;
            var direction=d.sqrMagnitude>.01f?Quaternion.LookRotation(d):Quaternion.identity;
            FollowBrood(feet,direction,age,advance);
            if((walker.transform.position-feet).sqrMagnitude<900&&Now>nextChitter){
                nextChitter=Now+Lerp(1.28f,.32f,rush);CallBelow(feet,beast);
            }
            Threatened=walker==target&&!target.Incapacitated;
            if(!Authority)return;
            bool giveUp=age>8||!Candidate(target)||age>=1.68f&&!Provoked(beast,target);
            if(!giveUp&&age>=5.48f&&(goal-feet).sqrMagnitude<1.88f&&
               (!Physics.Linecast(feet+Vector3.up*.92f,goal+Vector3.up*.92f,out var obstruction,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||
                obstruction.collider.GetComponentInParent<ReachPlayer>()==target))
                giveUp=target.CaughtBelow((byte)beast);
            if(giveUp){state.victim=0;Tell(state);nextStir=Now+29+(state.serial*7)%23;}
        }
    }
}
