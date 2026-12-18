using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Bearing;

namespace Alder
{
    public sealed partial class NightPresence
    {
        // Author the opportunity and direction of the crossing. A walker still
        // has to be looking along the route, and a partner can veto the entrance.
        [System.Serializable]
        public struct CrossingSite{
            public string name;
            public Vector3 vantage,step,leave;
            public float radius;
        }
        public CrossingSite[] crossings;
        static bool Line(Vector3 eye,Vector3 feet,float high=2.48f)
            =>StalkerPath.Clear(eye,feet+up*high)||StalkerPath.Clear(eye,feet+up*.92f);
        bool Watching(ReachPlayer p,Vector3 feet,float degrees,float high){
            var eye=Eyes(p);var dir=feet+up*(high*.66f)-eye;
            if(dir.sqrMagnitude<3.61f)return true;
            if(Vector3.Dot(Sight(p),dir.normalized)<Cos(degrees*Deg2Rad))return false;
            return Line(eye,feet,high);
        }
        bool Exposed(Vector3 point,float minRange){
            foreach(var p in ReachPlayer.Walkers){
                if(!Ready(p))continue;
                if((point-p.transform.position).sqrMagnitude<minRange*minRange)return true;
                if(Watching(p,point,67,2.67f))return true;
            }
            return false;
        }
        bool Overlooked(Vector3 point){
            foreach(var p in ReachPlayer.Walkers){
                if(!Ready(p))continue;
                if((point-p.transform.position).sqrMagnitude<16)return false;
                if(Watching(p,point,76,Height)||Watching(p,point,76,2.74f)||Watching(p,point,76,1.16f))return false;
            }
            return true;
        }
        bool OpenAir(ReachPlayer p){
            var eye=Eyes(p);
            if(!StalkerPath.Clear(eye,eye+up*4.15f))return false;
            return StalkerPath.Floor(p.transform.position,out var foot)&&(foot-p.transform.position).sqrMagnitude<.53f;
        }

        bool Perceive(ReachPlayer p,out float range,out bool lit){
            range=999;lit=false;
            if(!CanHunt(p))return false;
            var target=Eyes(p);
            var pos=pose.feet+up*Height;
            var away=target-pos;
            range=away.magnitude;
            bool tracking=committed&&(pose.move==Rush||pose.move==Search||pose.move==Reach);
            if(range>(tracking?68:alertRange+14))return false;
            bool casting=p.BeamOn&&Vector3.Dot(Sight(p),-away.normalized)>.898f;
            float hearing=(p.Speaking?14:p.Speed>3.45f?sideHearing:p.Speed>.6f?6.3f:1.9f);
            float vision=casting?alertRange+14:p.BeamOn?alertRange+3:alertRange;
            bool facing=Abs(DeltaAngle(pose.heading+pose.attention,Aim(away)))<73;
            // The reed-eared one is nearly blind. Sprinting, a radio or
            // rattling a latch can draw it from much farther than a quiet walk.
            if(tracking&&p==focus){
                // Running and radio calls carry past trees and around corners.
                // A motionless, dark player behind cover leaves no fresh trail.
                float hearingRange=p.Speaking?64:p.Speed>3.45f?55:p.Speed>.6f?19:0;
                bool latch=clock<rattleUntil&&range<32&&(target-rattle).sqrMagnitude<32;
                if(range<hearingRange||latch)return true;
                if(pose.variant!=3)vision=Max(vision,52);
            }
            if(pose.variant==3){
                float audible=p.Speaking?36:p.Speed>3.45f?29:p.Speed>.5f?13:4.8f;
                bool latch=clock<rattleUntil&&range<21&&(target-rattle).sqrMagnitude<22;
                if(!latch&&range>=audible&&!(casting&&range<10))return false;
            }else if(!(range<hearing||casting||facing&&range<vision))return false;
            if((Stage==3||tracking)&&p.Seated&&range<6)return true;
            if(!StalkerPath.Clear(pos,target)&&!StalkerPath.Clear(pos,target-up*.51f))return false;
            lit=casting;
            return true;
        }
        void Listen(){
            // Quiet environmental sounds can happen independently of the actor.
            if(clock<quietShot||pose.Visible||clock<quietUntil)return;
            quietShot=clock+Pick(48,89)*Lerp(1,.39f,Pressure);
            var p=PickObserver(false);
            if(!p)return;
            var a=Eyes(p);
            var d=Radial(p.Yaw+(roll.Next(2)==0?1:-1)*Pick(82,159));
            Vector3 where=a+d*Pick(3.8f,9.3f);
            bool indoor=Physics.Raycast(a,up,3.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(Physics.Raycast(a,d,out var wall,7,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                where=wall.point-d*.1f;
            Echo e=indoor?Echo.Glass:roll.Next(3)==0?Echo.Reeds:Echo.Bracken;
            if(clock>63&&roll.NextDouble()<(.15f+.43f*Pressure))e=indoor?Echo.Glass:Echo.Bough;
            if(Stage>=2&&roll.Next(4)==0){e=Echo.Exhale;where=a+d*1.51f;}
            Cue(e,where);quietUntil=clock+5.2f;
        }
        ReachPlayer PickObserver(bool outdoors){
            ReachPlayer result=null;
            int j=0;
            foreach(var p in ReachPlayer.Walkers){
                if(!Ready(p)||p.Protected||!p.Grounded)continue;
                if(p.Seated||p.InHouse){if(Stage<3)continue;}
                else if(outdoors&&!OpenAir(p))continue;
                if(roll.Next(++j)==0)result=p;
            }
            return result;
        }
        bool Authored(ReachPlayer p){
            if(crossings==null||Stage>1)return false;
            for(int i=0;i<crossings.Length;i++){
                var c=crossings[i];int bit=1<<i;
                var atrium=p.transform.position;
                if((doors&bit)!=0||(atrium-c.vantage).sqrMagnitude>c.radius*c.radius)continue;
                var across=(c.step+c.leave)*.5f;
                if((across-atrium).sqrMagnitude<354||Vector3.Dot(Sight(p),(across-atrium).normalized)<.52f)continue;
                if(!StalkerPath.Floor(c.step,out var start)||Exposed(start,13))continue;
                if(!StalkerPath.Floor(c.leave,out var end)||!Line(Eyes(p),across))continue;
                doors|=bit;Begin(p,start,end,true,false);return true;
            }
            return false;
        }
        static bool SameSideOfRail(Vector3 observer,Vector3 point){
            // The bank and the through road overlap in plan. A gap between
            // trusses gives a line of sight but no route up onto the deck.
            if(observer.z<85||observer.z>345||Abs(observer.x)>11||observer.y<-.21f)return true;
            if(point.z<150||point.z>282)return true;
            return Abs(point.x)<3.92f&&point.y>-.13f&&point.y<.29f;
        }
        bool Cast(ReachPlayer p){
            bool threat=Stage>=2&&clock>=panicAfter&&Appearances>0&&
                        (Pursuits==0||roll.NextDouble()<(Stage==3?.84:.64));
            int side=roll.Next(2)==0?-1:1;
            Vector3 here=p.transform.position,eye=Eyes(p);
            bool early=Stage==0||Appearances==0;
            float low=early?peripheralMin:threat?12:18;
            float high=early?peripheralMax:threat?22:34;
            // On the open span the nearest cover is often below the roadway.
            // Enter along the deck outside the view of both walkers instead.
            if(Abs(here.x)<7.9f&&here.z>163&&here.z<274&&here.y>-.16f){
                for(int j=0;j<2;j++){
                    float z=(j==0?side:-side);
                    float x=Pick(-3.25f,3.25f);
                    var a=new Vector3(x,0,here.z+z*Pick(low,high));
                    var b=new Vector3(-x*.79f,0,a.z-z*(threat?5.7f:9.2f));
                    if(!StalkerPath.Floor(a,out a)||!StalkerPath.Floor(b,out b)||Exposed(a,low-.1f))continue;
                    if(!StalkerPath.Clear(a+up,b+up))continue;
                    Begin(p,a,b,false,threat);return true;
                }
                return false;
            }
            // Pairs of probes straddle the frustum. Never put a new body in
            // either person's view. The second point is where it may be glimpsed.
            for(int test=0;test<12;test++){
                float bearing=p.Yaw+(test%2==0?side:-side)*Pick(27,55);
                float radius=Pick(low,high);
                var near=here+Radial(bearing)*radius;
                // Include road-aligned appearances when the player faces a long street.
                if(test>=8){
                    bearing=p.Yaw+(test%2==0?side:-side)*Pick(0,14);
                    near=here+Radial(bearing)*radius;
                }
                if(!StalkerPath.Floor(near,out near)||!SameSideOfRail(here,near)||!Line(eye,near))continue;
                var away=Horizontal(near-here).normalized;
                Vector3 normal=Vector3.Cross(up,away)*(test%2==0?side:-side);
                if(StalkerPath.TreeCover(eye,near,5,out var behind)&&SameSideOfRail(here,behind)&&!Exposed(behind,threat?9:14)){
                    Begin(p,behind,near,false,threat);return true;
                }
                for(int delta=0;delta<4;delta++){
                    Vector3 approach=near+normal*(delta==0?2.35f:delta==1?5.2f:delta==2?8.2f:14.8f);
                    if(!StalkerPath.Floor(approach,out var start)||!SameSideOfRail(here,start)||Exposed(start,threat?9:14))continue;
                    if(!StalkerPath.Clear(start+up*.94f,near+up*.94f))continue;
                    Begin(p,start,near,false,threat);return true;
                }
            }
            return false;
        }
        // Each group of four sightings visits every shape once. The first
        // solitary crossing remains the runner. No repeats at bag boundaries.
        readonly byte[] order={0,1,2,3};
        int choice,lastChoice;
        byte DrawShape(){
            if(choice==0){
                for(int i=0;i<order.Length;i++)order[i]=(byte)i;
                int first=lastChoice<0?1:0;
                for(int i=3;i>first;i--){
                    int j=roll.Next(first,i+1);
                    (order[i],order[j])=(order[j],order[i]);
                }
                if(order[0]==lastChoice)(order[0],order[1])=(order[1],order[0]);
            }
            byte next=order[choice];
            choice=(choice+1)%order.Length;lastChoice=next;
            return next;
        }
        void Begin(ReachPlayer p,Vector3 start,Vector3 edge,bool fixedEvent,bool aggressive){
            focus=p;committed=aggressive;crossing=fixedEvent;seen=false;
            ResetRoute();pose.frozen=false;pose.confined=false;strikePaid=false;
            pose.serial=++Appearances;pose.variant=DrawShape();
            pose.heading=Aim(edge-start);pose.feet=start;pose.bend=fixedEvent?.18f:Pick(.38f,.74f);
            pose.attention=pose.pace=pose.distance=pose.lean=0;
            goal=edge;scent=p.transform.position;
            stale=clock;obscure=beaten=peep=0;
            arrival=Pick(1.42f,3.48f);beforeContact=clock+1.22f;
            Enter(Cross);
        }
        void Select(){
            Listen();
            if(clock<quietUntil||clock<due)return;
            due=clock+.84f;
            var p=PickObserver(true);if(!p)return;
            if(p.Seated||p.InHouse){
                if(Stage>=3&&clock>=waitFor&&clock>=panicAfter&&!AtShelter(p))due=clock+2;
                return;
            }
            if(clock>=firstShape*60*.58f&&clock>=waitFor-9&&Authored(p))return;
            if(clock>=waitFor&&!Cast(p))due=clock+Pick(1.6f,2.8f);
        }
    }
}
