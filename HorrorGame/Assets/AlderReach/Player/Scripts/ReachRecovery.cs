using Unity.Netcode;
using UnityEngine;

namespace Alder
{
    public sealed partial class ReachPlayer
    {
        // The server timestamps each catch on this avatar. Leave the host's
        // inventory, locks, encounter clock and the other avatar untouched.
        const float DownTime=2.45f, ReturnAt=1.45f, Grace=9f;
        // Attribution and the timestamp must arrive in one network update.
        // By the time the caught client receives this the creature can be hunting a teammate.
        struct Catch : INetworkSerializable, System.IEquatable<Catch>
        {
            public float end;
            public byte kind;
            public bool Equals(Catch b)=>end==b.end&&kind==b.kind;
            public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
            {
                s.SerializeValue(ref end);
                s.SerializeValue(ref kind);
            }
        }
        readonly NetworkVariable<Catch> recovery=new NetworkVariable<Catch>();
        // The server assigns a stable starting place, including when a
        // new guest takes the slot of someone who has left the session.
        readonly NetworkVariable<byte> startSlot=new NetworkVariable<byte>();
        float returnBy;
        bool returned=true;
        int returnPanel=-1;
        public int Deaths {get;private set;}
        float AgeOfHit=>game.inquiry.Clock-returnBy+DownTime;
        public bool Incapacitated=>returnBy>0&&game&&game.inquiry&&game.inquiry.Clock<returnBy;
        public float HitAge=>Incapacitated?Mathf.Max(0,AgeOfHit):float.PositiveInfinity;
        public byte Attacker {get;private set;}
        internal bool Recovering=>returnBy>0&&game&&game.inquiry&&game.inquiry.Clock<returnBy+Grace;
        internal float Collapse=>returned?0:Mathf.SmoothStep(0,1,(AgeOfHit-.42f)/.68f);
        internal float Blackout=>Mathf.SmoothStep(0,1,(AgeOfHit-.55f)/.31f)*
            Mathf.SmoothStep(0,1,(DownTime-AgeOfHit)/.63f);

        void JoinRecovery(){
            if(!IsSpawned)return;
            if(IsServer)startSlot.Value=game.ArrivalSlot(OwnerClientId);
            recovery.OnValueChanged+=OnRecovery;
            if(recovery.Value.end>0)ApplyCatch(recovery.Value,true);
        }
        internal bool Caught()=>RegisterCatch(game&&game.presence?game.presence.Current.variant:(byte)0);
        internal bool CaughtBelow(byte species)=>RegisterCatch(species);
        bool RegisterCatch(byte species){
            if(!ready||!game||!game.inquiry||game.inquiry.Ending||Protected||IsSpawned&&!IsServer)return false;
            var hit=new Catch{end=game.inquiry.Clock+DownTime,kind=species};
            if(IsSpawned)recovery.Value=hit;
            else OnRecovery(default,hit);
            return true;
        }
        void OnRecovery(Catch previous,Catch hit)=>ApplyCatch(hit,false);
        void ApplyCatch(Catch hit,bool snapshot){
            returnBy=hit.end;
            returnPanel=-1;
            Attacker=hit.kind;
            if(!Incapacitated){
                // An owner may resume after the whole fade has elapsed.
                // Restore position once without replaying an expired attack.
                if(!snapshot&&Local&&hit.end>0&&game&&game.inquiry){
                    returned=true;
                    ReturnToStart();
                }
                return;
            }
            Deaths++;
            returned=false;
            motion=Vector2.zero;up=effort=0;
            speaking=false;
            if(Local){
                voice.StopTalking();
                game.ShowMap(false);
                game.inquiry.Dismiss();
            }
        }
        void UpdateRecovery(){
            if((returned&&returnPanel<0)||AgeOfHit<ReturnAt)return;
            // A teammate can finish another repair between the blackout warp
            // and the first controllable frame. Follow progress only during
            // this recovery, never pull a living player down the gallery.
            var chapter=game.passage?game.passage.State:default;
            int next=chapter.phase==2?chapter.solved:-1;
            if(!returned||(next>=0&&next!=returnPanel)){
                returned=true;
                ReturnToStart();
            }
            returnPanel=Incapacitated?next:-1;
        }
        internal void ReturnToStart(){
            int slot=IsSpawned?startSlot.Value:0;
            if(game.ReturnBelow(this,slot))return;
            Vector3 start=game.StartPoint(slot);
            // Release the occupied seat even if both normal dismounts are obstructed.
            if(Seated){
                if(!IsSpawned||IsServer)SetRide(new Ride{exit=start});
                else {Car=null;Side=0;}
            }
            Place(start,AlderGame.StartYaw(slot));
            if(Local)game.Follow(this);
        }
    }
}
