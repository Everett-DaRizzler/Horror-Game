using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        const int BroodMask=Physics.DefaultRaycastLayers;
        readonly RaycastHit[] patrolHits=new RaycastHit[12];

        // Each refuge is between two stations on one side of the broken
        // walk. No route to a target ever crosses a gate or a jumping gap.
        bool InReach(Resident r,ReachPlayer p,bool approach=false)
        {
            if(!p||!p.InWorld(game)||p.Protected||p.Seated||recordUntil>Now+8.5f)return false;
            var pos=p.transform.position;
            if(pos.x<Origin.x-60||cave.Zone(pos)!=r.zone||cave.NeedsRescue(pos))return false;
            float m=Karst.Length*cave.Progress(pos);
            // Listen before the traveller rounds the bend, but do not
            // chase on a platform, a jump, or a control-panel approach.
            if(approach){
                if(r.metre<80?m<20||m>66:m<103||m>147)return false;
            }else if(r.metre<80?m<31||m>61:m<113||m>142)return false;
            return (pos-r.home).sqrMagnitude<28*28;
        }
        bool CanSee(Resident r,ReachPlayer p)
        {
            float h=r.kind==0?1.67f:r.kind==1?2.21f:Lerp(.69f,1.83f,r.state.grip);
            var a=r.state.feet+Vector3.up*h;
            var b=p.transform.position+Vector3.up*1.28f;
            var delta=b-a;
            float length=delta.magnitude;
            if(length<.0001f)return true;
            int hits=Physics.RaycastNonAlloc(a,delta/length,patrolHits,length,BroodMask,QueryTriggerInteraction.Ignore);
            return PassageClear(hits);
        }
        ReachPlayer Notice(Resident r,bool behindScreen)
        {
            ReachPlayer best=null;
            float distance=float.PositiveInfinity;
            foreach(var p in ReachPlayer.Walkers){
                if(!InReach(r,p,behindScreen))continue;
                var delta=p.transform.position-r.state.feet;
                float d=delta.sqrMagnitude;
                bool bait=Provoked(r.kind,p);
                // Footfalls carry around a baffle. A silent traveller in
                // complete cover is invisible, even with a lit torch.
                float ear=p.Speed>3.28f?20:p.MovingBelow?12:0;
                bool hears=behindScreen&&d<ear*ear;
                if(!hears&&(d>(bait?21*21:11*11)||!CanSee(r,p)))continue;
                float rating=d+(bait?0:600);
                if(rating<distance){distance=rating;best=p;}
            }
            return best;
        }
        static void Behaviour(Resident r,byte next,float now,ReachPlayer target=null)
        {
            r.state.mode=next;r.state.since=now;
            r.state.victim=target?Tag(target):0;
            r.scan=now;r.sighted=now;
        }
        static void Face(Resident r,Vector3 at,float dt)
        {
            var v=at-r.state.feet;
            if(v.x*v.x+v.z*v.z>.003f)
                r.state.yaw=MoveTowardsAngle(r.state.yaw,Atan2(v.x,v.z)*Rad2Deg,dt*241);
        }
        bool ClearStep(Vector3 from,Vector3 to,float high)
        {
            var delta=to-from;
            float length=delta.magnitude;
            if(length<.0001f)return true;
            // Ignore character controllers. They cannot make one client’s
            // path differ from another's. Solid machinery and walls do block.
            int hits=Physics.CapsuleCastNonAlloc(from+Vector3.up*.59f,from+Vector3.up*high,.255f,
                delta/length,patrolHits,length+.017f,BroodMask,QueryTriggerInteraction.Ignore);
            return PassageClear(hits);
        }
        // A teammate, including the owner copy of an avatar during same-world
        // testing, is never hard cover. Keep every non-player obstruction.
        bool PassageClear(int hits)
        {
            for(int i=0;i<hits;i++){
                var wall=patrolHits[i].collider;
                if(!wall.GetComponentInParent<ReachPlayer>())return false;
            }
            return hits<patrolHits.Length;
        }
        // Advance along the curved gallery. Never interpolate from the
        // original hiding place to a player coordinate across a wall.
        void StepTo(Resident r,Vector3 goal,float pace,float dt,bool aisle)
        {
            Vector3 here=r.state.feet;
            float z=cave.Progress(here)*Karst.Length;
            float end=cave.Progress(goal)*Karst.Length;
            float f=MoveTowards(z,end,1.54f)/Karst.Length;
            Vector3 centre=cave.At(r.zone,f);
            if(aisle){
                float shoulder=1-Ease(.25f,2.6f,Abs(z-end));
                goal=Vector3.Lerp(centre,goal,shoulder);
            }
            float floor=cave.At(r.zone,cave.Progress(goal)).y;
            goal.y=floor;
            var to=Vector3.MoveTowards(here,goal,pace*dt);
            float high=r.kind==2&&r.state.grip<.05f?1.02f:2.18f;
            if(!ClearStep(here,to,high)){
                // Retreat out of a side pocket first, then follow the centre.
                if(!aisle)return;
                to=Vector3.MoveTowards(here,cave.At(r.zone,z/Karst.Length),pace*dt);
                if(!ClearStep(here,to,high))return;
            }
            if((to-here).sqrMagnitude<.0000001f)return;
            Face(r,here+(to-here)*40,dt);
            r.state.feet=to;
        }
        void AdvanceHunt(Resident r,float now,float dt)
        {
            ref var h=ref r.state;
            float age=now-h.since;
            if(h.mode==Rest){
                if(now<r.cooldown||now<r.scan)return;
                r.scan=now+.137f;
                var witness=Notice(r,true);
                if(witness)Behaviour(r,Listen,now);
                return;
            }
            if(h.mode==Listen){
                // Movement starts at the shelter. First a shoulder and a
                // hand slip past the partition, then the head turns.
                if(age>.29f)StepTo(r,r.door,r.kind==2?1.71f:1.41f,dt,false);
                if((h.feet-r.door).sqrMagnitude<.004f)Behaviour(r,Watch,now);
                else if(age>4.5f)Behaviour(r,Return,now);
                return;
            }
            if(h.mode==Watch){
                var suspect=Notice(r,false);
                if(suspect){
                    Face(r,suspect.transform.position,dt);
                    if(Provoked(r.kind,suspect)){
                        Behaviour(r,Warn,now,suspect);return;
                    }
                }
                if(age>(suspect?4.6f:3.31f))Behaviour(r,Search,now);
                return;
            }
            if(h.mode==Warn||h.mode==Chase){
                ReachPlayer target=null;
                foreach(var p in ReachPlayer.Walkers){
                    if(p&&p.InWorld(game)&&Tag(p)==h.victim){target=p;break;}
                }
                if(!InReach(r,target)||!Provoked(r.kind,target)||age>16){
                    Behaviour(r,Search,now);return;
                }
                bool seen=CanSee(r,target);
                if(seen)r.sighted=now;
                if(now-r.sighted>.93f){Behaviour(r,Search,now);return;}
                var goal=target.transform.position;
                Face(r,goal,dt);
                if(h.mode==Warn){
                    if(r.kind==2&&h.grip>0)h.grip=Min(h.grip,1-Ease(.71f,1.68f,age));
                    if(seen&&h.grip==0&&(goal-h.feet).sqrMagnitude>2.96f*2.96f)
                        StepTo(r,goal,r.kind==0?1.86f:1.47f,dt,true);
                    if(age>=2.13f&&seen)Behaviour(r,Chase,now,target);
                    return;
                }
                if(!seen)return;
                var toward=goal-h.feet;toward.y=0;
                float reach=r.kind==2?1.31f:1.08f;
                if(toward.sqrMagnitude>reach*reach)
                    StepTo(r,goal,r.kind==0?8.45f:r.kind==1?6.53f:7.1f,dt,true);
                // A visible, physical strike. No event can deliver a catch
                // through cover or after the victim has followed the warning.
                if(age<.34f||(goal-h.feet).sqrMagnitude>(reach+.14f)*(reach+.14f))return;
                if(!ClearStep(h.feet,goal,1.27f)||!CanSee(r,target)||target.Protected)return;
                if(target.CaughtBelow((byte)r.kind)){
                    r.cooldown=now+19;Behaviour(r,Search,now);
                }
                return;
            }
            if(h.mode==Search){
                if(r.kind==2&&h.grip>0&&h.grip<1)h.grip=MoveTowards(h.grip,1,dt);
                if(age<1.8f)return;
                // A different traveller can draw the same body away. Every
                // change of victim gets a fresh warning and reaction time.
                var next=Notice(r,false);
                if(next&&Provoked(r.kind,next)){
                    Behaviour(r,Warn,now,next);return;
                }
                Behaviour(r,Return,now);
            }
            if(h.mode==Return){
                if((h.feet-r.door).sqrMagnitude>.0025f){
                    StepTo(r,r.door,2.22f,dt,true);return;
                }
                Behaviour(r,Climb,now);return;
            }
            if(h.mode==Climb){
                if(r.kind==2&&h.grip<1){
                    h.grip=MoveTowards(h.grip,1,dt*.88f);
                    return;
                }
                StepTo(r,r.home,1.31f,dt,false);
                if((h.feet-r.home).sqrMagnitude<.00001f){
                    Face(r,r.door,dt);
                    if(Abs(DeltaAngle(h.yaw,-90*r.side))>1)return;
                    Behaviour(r,Rest,now);r.cooldown=Max(r.cooldown,now+9);
                }
            }
        }
    }
}
