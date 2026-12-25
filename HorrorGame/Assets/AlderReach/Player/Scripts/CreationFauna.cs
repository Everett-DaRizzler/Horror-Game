using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // Only the server advances the inhabitants. The list index is the
    // permanent bay ID. A late join receives current states, never an event
    // queue of old scares. Resting entries cost no movement packets.
    internal struct CaveHunt:INetworkSerializable,IEquatable<CaveHunt>
    {
        public Vector3 feet;
        public float yaw,since,grip;
        public ulong victim;
        public byte mode;
        public bool Equals(CaveHunt b)=>feet.Equals(b.feet)&&yaw==b.yaw&&since==b.since&&
            grip==b.grip&&victim==b.victim&&mode==b.mode;
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref feet);s.SerializeValue(ref yaw);s.SerializeValue(ref since);
            s.SerializeValue(ref grip);s.SerializeValue(ref victim);s.SerializeValue(ref mode);
        }
    }

    public sealed partial class ReachPlayer
    {
        NetworkList<CaveHunt> residents;
        internal NetworkList<CaveHunt> Residents=>residents;
        void Awake(){residents=new NetworkList<CaveHunt>();}
        internal bool MovingBelow=>Speed>.49f||(!Grounded&&Abs(Vertical)>2.8f);
    }

    public sealed partial class CreationPassage
    {
        const byte Rest=0,Listen=1,Watch=2,Warn=3,Chase=4,Search=5,Return=6,Climb=7;
        const byte Flee=8,Scale=9,Gone=10;
        // The same survival rules apply to everyone.
        // Kind 0 hears running, 1 follows a torch, 2 responds to motion.
        internal static readonly (int zone,int metres,int side,int kind)[] refuges={
            (0,49,1,1), (1,120,-1,0), (2,43,1,2), (2,130,-1,1),
            (3,122,-1,0), (4,51,-1,1), (5,125,1,2), (6,50,1,0),
            (6,135,-1,1), (7,49,-1,2), (8,122,1,1), (9,52,-1,0), (9,126,-1,2)
        };
        sealed class Resident
        {
            internal int zone,kind,side;
            internal float metre,scan,cooldown,send,sighted,lit,speed;
            internal Vector3 home,door;
            internal readonly List<Vector3> trail=new List<Vector3>();
            internal CaveHunt state,drawn;
            internal bool posed,sampled;
            internal float travelled,nextPose,reach,tuck,foldStart;
            internal Transform[] skeleton;
            internal Quaternion[] folded;
            internal Vector3 pelvis;
            internal Apparition rig;
            internal MeshRenderer screen;
            internal Light key,rim;
        }
        Resident[] colony;
        int beast=-1;
        float lastHunt;
        bool Threatened;
        static ulong Tag(ReachPlayer p)=>p.IsSpawned?p.OwnerClientId+1:1;
        static bool Provoked(int kind,ReachPlayer p)=>kind switch{
            0=>p.Speed>3.28f,1=>p.BeamOn,_=>p.MovingBelow
        };

        void BuildFauna()
        {
            if(eye.enabled)DyeBrood();
            Threatened=false;beast=-1;lastHunt=Now;
            colony=new Resident[refuges.Length];
            string[] kinds={"Treadler","Wick","Rafter"};
            for(int i=0;i<colony.Length;i++){
                var (zone,m,side,kind)=refuges[i];
                var r=colony[i]=new Resident{zone=zone,metre=m,side=side,kind=kind};
                r.home=cave.At(zone,m/Karst.Length,Karst.DenDepth*side);
                r.door=cave.At(zone,m/Karst.Length);
                r.state=new CaveHunt{feet=r.home,yaw=-side*90,mode=Rest,since=Now,grip=kind==2?1:0};
                r.drawn=r.state;
                if(!eye.enabled)continue;
                r.screen=cave.Blind(zone,m,side,kind);
                var cradle=Node(below,kinds[kind]+" / "+(zone+1)+"."+m,Vector3.zero);
                r.rig=Mold(kinds[kind],kind,cradle);
                r.skeleton=r.rig.GetComponentsInChildren<Transform>(true);
                r.folded=new Quaternion[r.skeleton.Length];
                r.key=BroodLamp(cradle,new Color(.847f,.911f,.988f));
                r.rim=BroodLamp(cradle,new Color(.69f,.81f,.96f));
                // Position every rig during the chapter build. Encounter logic
                // only moves these bodies. Distance culling is independent.
                cradle.SetPositionAndRotation(r.home+Vector3.up*(4.29f*r.state.grip),
                    Quaternion.Euler(0,r.state.yaw,180*r.state.grip));
                r.rig.gameObject.SetActive(true);
                cradle.gameObject.SetActive(false);
            }
            if(Authority&&game.Session&&game.hostBody){
                var net=game.hostBody.Residents;
                net.Clear();
                foreach(var r in colony)net.Add(r.state);
            }
        }

        void TickFauna()
        {
            if(colony==null||!walker)return;
            float now=Now,dt=Clamp(now-lastHunt,0,.12f);
            lastHunt=now;Threatened=false;beast=-1;
            bool host=Authority;
            var net=game.Session&&game.hostBody?game.hostBody.Residents:null;
            if(host&&net!=null&&net.Count!=colony.Length){
                net.Clear();foreach(var r in colony)net.Add(r.state);
            }
            if(eye.enabled)GeometryUtility.CalculateFrustumPlanes(eye,hunterView);
            ulong local=Tag(walker);
            for(int i=0;i<colony.Length;i++){
                var r=colony[i];
                if(host){
                    AdvanceHunt(r,now,dt);
                    if(net!=null){
                        var previous=net[i];
                        if((previous.mode!=r.state.mode||now>=r.send)&&!previous.Equals(r.state)){
                            net[i]=r.state;r.send=now+.073f;
                        }
                    }
                }else{
                    if(net==null||net.Count!=colony.Length)continue;
                    r.state=net[i];
                }
                if(r.state.victim==local&&!walker.Protected&&(r.state.mode==Warn||r.state.mode==Chase)){
                    Threatened=true;beast=r.kind;
                }
                // Only observers crossing a live, confirmed catch hear it in
                // the world. The victim has a local, recovery-driven cue.
                if(eye.enabled&&r.sampled&&r.drawn.mode!=Flee&&r.state.mode==Flee&&
                    r.state.victim!=local&&now-r.state.since<.82f)
                    HearWitness(r.state.feet,r.kind);
                if(eye.enabled)ShowHunter(r,now,dt,host);
            }
            HearCatch();
        }
    }
}
