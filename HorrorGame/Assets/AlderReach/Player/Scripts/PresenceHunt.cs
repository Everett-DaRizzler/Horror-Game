using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Bearing;

namespace Alder
{
    public sealed partial class NightPresence
    {
        // Keep the owner capsule outside the displayed body. Constrain only the
        // inward component of a step so a walker can always back away or strafe.
        internal Vector3 SlidePast(Vector3 feet,Vector3 shift){
            if(!pose.Visible||!active||Abs(feet.y-shown.y)>1.72f)return shift;
            var axis=Horizontal(feet-shown);
            float distance=axis.magnitude;
            if(distance<.001f||distance>1.72f)return shift;
            axis/=distance;
            float penetration=-Vector3.Dot(axis,shift)-Max(0,distance-.88f);
            if(penetration>0)shift+=axis*penetration;
            return shift;
        }
        bool strikePaid;
        float rattleUntil;
        Vector3 rattle;
        internal void Knock(Vector3 at){rattle=at;rattleUntil=clock+2.3f;}

        bool HeldInView(){
            foreach(var p in ReachPlayer.Walkers){
                if(!Ready(p)||p.Protected)continue;
                var eye=Eyes(p);
                var local=Quaternion.Inverse(Quaternion.Euler(p.Pitch,p.Yaw,0))*
                    (pose.feet+up*(Height*.76f)-eye);
                if(local.z<.01f||Abs(local.x)>local.z*1.12f||Abs(local.y)>local.z*.68f)continue;
                if(p.Seated){
                    if(Cabin&&p.Car==focus.Car&&Horizontal(eye-pose.feet).sqrMagnitude<6)return true;
                    // Start beyond the car's simplified window collision hull.
                    var delta=pose.feet+up*Height-eye;
                    eye+=delta.normalized*Min(2.6f,delta.magnitude*.85f);
                }
                if(Line(eye,pose.feet,Height))return true;
            }
            return false;
        }
        bool CommitGrab(float span){
            if(!WithinReach())return false;
            // Catch someone backing against the sill there, but plant a foot
            // inside before winding up against anyone deeper in the room.
            if(pushing&&threshold){
                var mid=Threshold(threshold);
                var forward=threshold.transform.parent.forward*approach;
                if(Vector3.Dot(focus.transform.position-mid,forward)>1.17f&&
                    Vector3.Dot(pose.feet-mid,forward)<.08f)return false;
            }
            // Don't plant the feet at maximum arm extension while following
            // someone. Close enough to catch a steady walk, leaving a sprint
            // or a turn behind cover as a way to beat the wind-up.
            var direction=Horizontal(focus.transform.position-pose.feet).normalized;
            var walk=focus.transform.TransformDirection(new Vector3(focus.Travel.x,0,focus.Travel.y));
            float escaping=Clamp(Vector3.Dot(walk,direction),0,ReachPlayer.WalkSpeed);
            return span<=Max(.89f,reachDistance-.46f*escaping);
        }
        bool WithinReach(){
            if(!CanHunt(focus))return false;
            if(focus.Seated)return WindowClose()&&pose.breach>=1;
            var target=focus.transform.position;
            return Abs(target.y-pose.feet.y)<1.08f&&
                Horizontal(target-pose.feet).magnitude<=reachDistance&&
                StalkerPath.Clear(pose.feet+up*Min(Height,1.41f),Eyes(focus));
        }
        // Contact buys the others a short head start. The impact cues a single
        // new bearing, then normal sight, footfall and trail memory take over.
        bool PassHunt(ReachPlayer exclude){
            ReachPlayer next=null;
            float best=float.PositiveInfinity;
            foreach(var p in ReachPlayer.Walkers){
                if(p==exclude||!CanHunt(p))continue;
                float value=(p.transform.position-pose.feet).sqrMagnitude;
                if(Perceive(p,out _,out _))value*=.12f;
                if(value<best){next=p;best=value;}
            }
            if(!next)return false;
            ResetRoute();focus=next;committed=true;strikePaid=false;
            pose.pace=pose.attention=0;
            scent=next.transform.position;stale=clock;
            beforeContact=clock+.64f;Charge();
            return true;
        }
        bool Pursuing=>pose.move==Rush||pose.move==Search||pose.move==Reach;
        float missUntil,courseStart,lostRoute;
        void PursueAgain(){
            pose.breach=0;stuck=0;
            goal=scent;Enter(Rush);missUntil=clock+.72f;
        }
        void Tick(float dt)
        {
            if(!pose.Visible){Select();return;}
            if(strikePaid){
                if(Age>1.22f&&!PassHunt(focus))Finish();
                return;
            }
            // A stare from either participant stops the whole shared rig.
            // Pause its timers too, so looking away resumes the same action.
            pose.frozen=pose.variant==1&&HeldInView();
            if(pose.frozen){
                pose.began+=dt;stale+=dt;retreatAt+=dt;beforeContact+=dt;
                courseStart+=dt;missUntil+=dt;entryBlock+=dt;
                if(!seen){seen=true;Reveals++;}
                return;
            }
            if(vault!=null){CrossSash(dt);return;}
            if(Pursuing&&!CanHunt(focus)){
                if(PassHunt(focus))return;
                // Opening a map must not erase a pursuit. Prevent a strike
                // while the reader is protected, then resume at their last mark.
                if(Ready(focus)&&!focus.Incapacitated&&!focus.Recovering&&clock-stale<trailMemory){
                    if(pose.move!=Search){Enter(Search);goal=scent;}
                    pose.pace=0;return;
                }
                if(!Ready(focus))ExitIfSafe();else Flee();
                return;
            }
            if(pose.move==Reach){
                // A short swept lunge prevents an endless sequence of misses at
                // normal running speed. Sidestepping still beats the wind-up.
                if(!Cabin&&Age<.39f&&Age>.055f){
                    float left=Horizontal(focus.transform.position-pose.feet).magnitude;
                    if(left>1.12f){
                        var previous=pose.feet;
                        path.Advance(ref pose.feet,pose.feet+Radial(pose.heading)*1.35f,Min(4.06f*dt,left-1.1f),out _);
                        pose.distance+=Vector3.Distance(previous,pose.feet);
                    }
                }
                if(Age>=.39f){
                    if(WithinReach()&&focus.Caught()){
                        strikePaid=true;
                        // Leave room for quieter sightings after a catch. A door
                        // ambush remains possible once the walker has recovered.
                        panicAfter=clock+(Stage==3?Pick(39,57):Pick(72,96));
                        Cue(Echo.Death,Eyes(focus));return;
                    }
                    if(Age>.68f&&Ready(focus))PursueAgain();
                    else if(!Ready(focus))Finish();
                }
                return;
            }
            bool visible=false,direct=false,notice=false,beam=false;
            float best=float.PositiveInfinity;
            ReachPlayer found=null;
            foreach(var p in ReachPlayer.Walkers){
                if(!Ready(p))continue;
                if(Watching(p,pose.feet,65,Height)){
                    visible=true;
                    if(!p.Sheltered&&Vector3.Dot(Sight(p),(pose.feet+up*Height-Eyes(p)).normalized)>.939f)direct=true;
                }
                if(!Perceive(p,out float distance,out bool lamp))continue;
                if(lamp)beam=true;
                float score=p==focus?distance*(Pursuing?.43f:.71f):distance;
                if(pose.variant==3&&(p.Speaking||p.Speed>3.45f))score*=.27f;
                if(score<best){best=score;found=p;}
            }
            if(visible&&!seen){Reveals++;seen=true;}
            obscure=visible?0:obscure+dt;
            if(visible)peep+=dt;
            if(direct||beam)beaten+=dt;else beaten=Max(0,beaten-dt*.8f);
            if(found&&((pose.breach>0||pushing||approachPane!=null)&&CanHunt(focus))&&found!=focus)found=null;
            if(found){
                if(found!=focus){ResetRoute();lostRoute=0;}
                focus=found;stale=clock;scent=found.transform.position;notice=true;
            }
            if(!Ready(focus)){ExitIfSafe();return;}
            DirectHunt();
            if(committed&&CanHunt(focus)&&(Cabin||insideHunt)&&
               (pose.feet-focus.transform.position).sqrMagnitude<48f*48f&&
               (clock-stale<1.85f||focus.Speed>.5f||focus.Speaking||Cabin)){

                // Doors and the car body occlude the eye test. Continue along
                // the physical route to the occupied shelter during a chase.
                notice=true;scent=focus.transform.position;
                if(focus.Speed>.5f||focus.Speaking||Cabin)stale=clock;
            }
            if(Cabin==false||!WindowClose())pose.breach=0;
            float span=Horizontal(focus.transform.position-pose.feet).magnitude;
            bool afraid=span<(Stage==0?16:7)||beaten>(Stage==0?.16f:.68f);
            bool hunting=committed&&notice&&clock>=beforeContact&&CanHunt(focus);
            float pace=0,bend=0,angle=pose.heading,look=0;
            switch(pose.move){
                case Cross:
                    if(!committed&&afraid){Flee();break;}
                    if(hunting&&span<alertRange){Charge();break;}
                    if(crossing&&seen&&peep>.76f){
                        Cue(Echo.Bracken,pose.feet);Flee();break;
                    }
                    bend=Max(.05f,pose.bend-.32f*dt);
                    pace=crossing?3.87f:committed?3.2f:1.95f;
                    if(visible||notice)look=Aim((notice?scent:focus.transform.position)-pose.feet);
                    else look=pose.heading;
                    if((goal-pose.feet).sqrMagnitude<.39f||stuck>.67f||Age>6){
                        Enter(Still);
                        if(!seen&&obscure>3&&Overlooked(pose.feet)){Finish();return;}
                    }
                    break;
                case Still:
                    angle=notice?Aim(scent-pose.feet):pose.heading;
                    look=angle+16*Sin(1.37f*Age+pose.serial);
                    bend=.04f+.44f*(1-SmoothStep(0,1,Age/1.87f));
                    if(hunting&&Age>.43f){Charge();break;}
                    if(!committed&&afraid){Flee();break;}
                    if(Age>arrival){
                        if(Stage>=1&&notice&&!focus.Sheltered&&span>8){
                            Enter(Shadow);goal=scent;
                        }else Flee();
                    }
                    break;
                case Shadow:
                    if(hunting){Charge();break;}
                    if(afraid||Age>5.31f||stuck>.76f||clock-stale>lostAfter){Flee();break;}
                    if(notice)goal=scent;
                    pace=1.71f;look=Aim(goal-pose.feet);
                    bend=.41f;break;
                case Rush:
                    if(notice)retreatAt=Max(retreatAt,clock+trailMemory);
                    if(clock>retreatAt||!CanHunt(focus)){Flee();break;}
                    if(Cabin&&CarAttack(dt))return;
                    if(clock-stale>trailMemory||lostRoute>8f||
                        (!notice&&clock-stale>lostAfter&&(scent-pose.feet).sqrMagnitude<.82f)){
                        Enter(Search);goal=scent;lostRoute=0;break;
                    }
                    if(stuck>.82f){
                        // Retry a locally obstructed route without ending the chase.
                        path.Reset();stuck=0;retries++;
                        if(insideHunt&&!pushing)threshold=null;
                    }
                    if(clock>=missUntil&&clock>=beforeContact&&!Cabin&&CommitGrab(span)){
                        pose.heading=Aim(focus.transform.position-pose.feet);
                        Enter(Reach);Cue(Echo.Clutch,pose.feet+up*1.54f);
                        break;
                    }
                    goal=Cabin?WindowFoot():scent;
                    if(insideHunt)goal=EntryGoal(goal);
                    if(vault!=null)return;
                    // The crawler stays low, then sprints the last few metres.
                    // Match an uninterrupted sprint on the long leg. Taking a
                    // bad turn, stopping or circling tightly lets it close in.
                    float baseSpeed=Max(ReachPlayer.RunSpeed+.08f,run-.28f);
                    float push=SmoothStep(0,1,InverseLerp(44,68,clock-courseStart));
                    float speed=pose.variant switch{
                        1=>baseSpeed+1.1f,
                        2=>span<7?run*1.48f:baseSpeed-.09f,
                        3=>focus.Speaking?run*1.34f:baseSpeed+.13f,_=>baseSpeed};
                    if(span>24)speed=Max(speed,ReachPlayer.RunSpeed+1.18f);
                    pace=(speed+push*1.4f)*Lerp(.68f,1,Clamp01(Age/.78f));
                    if(insideHunt&&(pose.confined||threshold))pace=Min(pace,4.84f);
                    if(pushing&&(goal-pose.feet).sqrMagnitude<.01f){stuck=0;pace=0;}
                    bend=.19f;look=Aim(goal-pose.feet);
                    break;
                case Search:
                    if(hunting&&Age>.44f){
                        retries++;Enter(Rush);goal=scent;retreatAt=Max(retreatAt,clock+trailMemory);break;
                    }
                    if(Age>Max(8,searchLimit)||clock>retreatAt+searchLimit||!CanHunt(focus)){
                        if(!PassHunt(focus))Flee();break;
                    }
                    if(stuck>.94f){stuck=0;path.Reset();goal=pose.feet;}
                    if((pose.feet-goal).sqrMagnitude<.74f){
                        var near=scent+Radial(Pick(0,360))*Pick(2.3f,4.8f);
                        if(StalkerPath.Floor(near,out var around)&&SameSideOfRail(scent,around))goal=around;
                        path.Reset();stuck=0;
                    }
                    pace=1.27f;look=Aim(scent-pose.feet)+65*Sin(2.57f*Age);bend=.43f;break;
                case Withdraw:
                    if(obscure>.69f&&Age>.69f&&Overlooked(pose.feet)){Finish();return;}
                    if(span>92){Finish();return;}
                    if((pose.feet-goal).sqrMagnitude<1.44f||stuck>.53f){
                        if(!visible&&Overlooked(pose.feet)){Enter(Fold);break;}
                        // When a wall blocks the way out, follow its face to a free corner.
                        if(stuck>.53f&&Sidestep())break;
                        EscapeGoal();
                    }
                    pace=flee;
                    look=pose.heading+(Age<.61f?110:0);bend=.22f;
                    break;
                case Fold:
                    bend=1;look=pose.heading;
                    if(visible)Flee();
                    else if(Age>.79f&&Overlooked(pose.feet)){Finish();return;}
                    break;
            }
            if(!pose.Visible)return;
            if(look==0&&pace==0)look=angle;
            float travel=0;
            if(pace>0){
                float speed=MoveTowards(pose.pace,pace,(pose.move==Withdraw?18:12)*dt);
                float budget=speed*dt;
                if(pose.move==Rush&&!insideHunt&&!Cabin)budget=Min(budget,Max(0,span-Min(1.31f,reachDistance*.5f)));
                var previous=pose.feet;
                if(path.Advance(ref pose.feet,goal,budget,out var heading)){
                    // Someone other than the target can cross the return path.
                    foreach(var p in ReachPlayer.Walkers){
                        if(!Ready(p)||Abs(p.transform.position.y-pose.feet.y)>1.72f)continue;
                        var offset=Horizontal(pose.feet-p.transform.position);
                        if(offset.sqrMagnitude<.76f*.76f&&Vector3.Dot(offset,pose.feet-previous)<0){
                            pose.feet=previous;path.Reset();break;
                        }
                    }
                    travel=Vector3.Distance(pose.feet,previous);
                    if(travel>.0007f)angle=Aim(heading);
                    pose.distance+=travel;
                }
                if(travel<dt*.19f&&!path.Planning)stuck+=dt;else stuck=0;
                if(pose.move==Rush){
                    if(travel>dt*.19f)lostRoute=0;
                    else if(!pushing)lostRoute+=dt;
                }
            }
            pose.pace=MoveTowards(pose.pace,travel/dt,(travel>0?24:16)*dt);
            float next=MoveTowardsAngle(pose.heading,angle,(pose.move==Withdraw?510:272)*dt);
            pose.lean=Lerp(pose.lean,DeltaAngle(pose.heading,next)/dt,1-Exp(-14*dt));
            pose.heading=Repeat(next,360);
            pose.attention=MoveTowards(pose.attention,Clamp(DeltaAngle(next,look),-112,112),209*dt);
            pose.bend=MoveTowards(pose.bend,bend,.98f*dt);
        }
        void Charge(){
            retries=0;Pursuits++;scent=goal=focus.transform.position;stale=courseStart=clock;
            missUntil=lostRoute=0;
            retreatAt=clock+Max(pursuitSeconds,rushLimit)+Pick(0,3.87f)+(Stage==3?18:0);
            Enter(Rush);Cue(Echo.Rush,pose.feet+up*1.87f);
        }
        void Flee(){
            committed=false;ResetRoute();
            Enter(Withdraw);EscapeGoal();
        }
        bool Sidestep(){
            float heading=Aim(pose.feet-Eyes(focus));
            int side=roll.Next(2)==0?1:-1;
            float best=-1;
            for(int j=0;j<16;j++){
                var dir=Radial(heading+22.5f*((j+1)/2)*(j%2==1?side:-side));
                if(!StalkerPath.CanDepart(pose.feet,dir))continue;
                for(int k=3;k>0;k--){
                    if(!StalkerPath.Floor(pose.feet+dir*(2.5f*k),out var g))continue;
                    float score=k*2.5f+Vector3.Dot(dir,Radial(heading))*2+Pick(0,.9f);
                    if(score>best&&StalkerPath.Clear(pose.feet+up*.76f,g+up*.76f)&&StalkerPath.Clear(pose.feet+up*2,g+up*2)){
                        goal=g;best=score;break;
                    }
                    if(score<=best)break;
                }
            }
            path.Reset();stuck=0;return best>=0;
        }
        void EscapeGoal(){
            path.Reset();stuck=0;
            var eye=Eyes(focus);float heading=Aim(pose.feet-eye);
            // The far bank is visible through the truss. A straight line toward
            // cover there would run straight into a rail. Follow the deck first.
            var point=pose.feet;
            if(Abs(point.x)<7.9f&&point.z>151&&point.z<284&&point.y>-.16f){
                float side=point.z<eye.z?-1:1;
                var along=new Vector3(Clamp(point.x*.5f,-2.85f,2.85f),point.y,point.z+side*14.3f);
                if(StalkerPath.Floor(along,out var deck)){goal=deck;return;}
            }
            // Favour actual cover, then a long diagonal route away from the observer.
            float best=float.NegativeInfinity;
            Vector3 pick=pose.feet+Radial(heading)*13;
            if(StalkerPath.TreeCover(eye,pose.feet+Radial(heading)*6,6.5f,out var shelter)&&
                (shelter-pose.feet).sqrMagnitude>7){goal=shelter;return;}
            for(int j=0;j<15;j++){
                var dst=pose.feet+Radial(heading+Pick(-91,91))*Pick(6.5f,17);
                if(!StalkerPath.Floor(dst,out var g))continue;
                float score=(g-eye).magnitude-Abs(DeltaAngle(heading,Aim(g-pose.feet)))*.041f;
                if(!Line(eye,g))score+=15;
                if(StalkerPath.Clear(pose.feet+up,g+up))score+=8;
                if(score>best){best=score;pick=g;}
            }
            goal=pick;
        }
        void ExitIfSafe(){
            if(Overlooked(pose.feet))Finish();
            else foreach(var p in ReachPlayer.Walkers)if(Ready(p)){focus=p;Flee();break;}
        }
        void Finish(){
            ResetRoute();strikePaid=false;pose.confined=pose.frozen=false;
            Enter(Away);focus=null;
            float cooldown=Stage==0?Pick(41,69):Stage==1?Pick(31,51):Stage==2?Pick(21,39):Pick(13.5f,26);
            waitFor=clock+(seen?cooldown:Min(cooldown,8.9f));
            quietUntil=clock+Max(shelterGrace,cooldown*.27f);
            if(!seen)quietUntil=clock+shelterGrace;
        }
    }
}
