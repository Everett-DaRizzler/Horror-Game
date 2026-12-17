using Unity.Netcode;
using UnityEngine;

namespace Alder
{
    public sealed partial class ReachPlayer
    {
        // The server timestamps each catch on this avatar. Leave the host's
        // inventory, locks, encounter clock and the other avatar untouched.
        const float DownTime=2.35f, ReturnAt=1.34f, Grace=9f;
        readonly NetworkVariable<float> recovery=new NetworkVariable<float>();
        // The server assigns a stable starting place, including when a
        // new guest takes the slot of someone who has left the session.
        readonly NetworkVariable<byte> startSlot=new NetworkVariable<byte>();
        float returnBy;
        bool returned=true;
        public int Deaths {get;private set;}
        float AgeOfHit=>game.inquiry.Clock-returnBy+DownTime;
        public bool Incapacitated=>returnBy>0&&game&&game.inquiry&&game.inquiry.Clock<returnBy;
        internal bool Recovering=>returnBy>0&&game&&game.inquiry&&game.inquiry.Clock<returnBy+Grace;
        internal float Collapse=>returned?0:Mathf.SmoothStep(0,1,AgeOfHit/.63f);
        internal float Blackout=>Mathf.SmoothStep(0,1,(AgeOfHit-.07f)/.55f)*
            Mathf.SmoothStep(0,1,(DownTime-AgeOfHit)/.63f);

        void JoinRecovery(){
            if(!IsSpawned)return;
            if(IsServer)startSlot.Value=game.ArrivalSlot(OwnerClientId);
            recovery.OnValueChanged+=OnRecovery;
            if(recovery.Value>0)OnRecovery(0,recovery.Value);
        }
        internal bool Caught(){
            if(!ready||!game||!game.inquiry||game.inquiry.Ending||Protected||IsSpawned&&!IsServer)return false;
            float end=game.inquiry.Clock+DownTime;
            if(IsSpawned)recovery.Value=end;
            else OnRecovery(0,end);
            return true;
        }
        void OnRecovery(float previous,float end){
            returnBy=end;
            if(!Incapacitated)return;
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
            if(returned||AgeOfHit<ReturnAt)return;
            returned=true;
            ReturnToStart();
        }
        internal void ReturnToStart(){
            int slot=IsSpawned?startSlot.Value:0;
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
