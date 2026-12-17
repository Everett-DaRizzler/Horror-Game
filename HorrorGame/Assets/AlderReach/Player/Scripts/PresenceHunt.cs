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
        void Tick(float dt)
        {
            if(!pose.Visible){Select();return;}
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
                float score=p==focus?distance*.71f:distance;
                if(score<best){best=score;found=p;}
            }
            if(visible&&!seen){Reveals++;seen=true;}
            obscure=visible?0:obscure+dt;
            if(visible)peep+=dt;
            if(direct||beam)beaten+=dt;else beaten=Max(0,beaten-dt*.8f);
            if(found){
                focus=found;stale=clock;scent=found.transform.position;notice=true;
            }
            if(!Ready(focus)){ExitIfSafe();return;}
            float span=Horizontal(focus.transform.position-pose.feet).magnitude;
            bool afraid=span<(Stage==0?16:7)||beaten>(Stage==0?.16f:.68f);
            bool hunting=committed&&notice&&clock>=beforeContact&&!focus.Sheltered;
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
                    if(clock>retreatAt||focus.Sheltered){Flee();break;}
                    if(clock-stale>lostAfter||stuck>1.1f){
                        bool obstruction=stuck>1.1f;
                        if(obstruction&&retries>0){Flee();break;}
                        Enter(Search);
                        goal=obstruction?pose.feet:scent;break;
                    }
                    if(notice&&span<=reachDistance&&Abs(scent.y-pose.feet.y)<1.08f&&
                        StalkerPath.Clear(pose.feet+up*1.41f,Eyes(focus))){
                        Enter(Reach);Cue(Echo.Clutch,pose.feet+up*1.54f);
                        break;
                    }
                    goal=scent;
                    pace=run*Lerp(.68f,1,Clamp01(Age/.78f));
                    bend=.19f;look=Aim(goal-pose.feet);
                    break;
                case Search:
                    if(hunting&&clock<retreatAt&&Age>1.08f&&retries==0&&
                       StalkerPath.Clear(pose.feet+up*.51f,scent+up*.51f)){
                        retries++;Enter(Rush);goal=scent;break;
                    }
                    if(Age>searchLimit||clock>retreatAt||focus.Sheltered){Flee();break;}
                    if(stuck>.94f){Flee();break;}
                    if((pose.feet-goal).sqrMagnitude<.74f){
                        var near=scent+Radial(Pick(0,360))*Pick(2.3f,4.8f);
                        if(StalkerPath.Floor(near,out var around)&&SameSideOfRail(scent,around))goal=around;
                        path.Reset();stuck=0;
                    }
                    pace=1.27f;look=Aim(scent-pose.feet)+65*Sin(2.57f*Age);bend=.43f;break;
                case Reach:
                    angle=Aim(scent-pose.feet);look=angle;bend=.23f;
                    if(Age>.98f||span<1.23f)Flee();
                    break;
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
                if(pose.move==Rush)budget=Min(budget,Max(0,span-1.61f));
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
                if(travel<dt*.19f)stuck+=dt;else stuck=0;
            }
            pose.pace=MoveTowards(pose.pace,travel/dt,(travel>0?24:16)*dt);
            float next=MoveTowardsAngle(pose.heading,angle,(pose.move==Withdraw?510:272)*dt);
            pose.lean=Lerp(pose.lean,DeltaAngle(pose.heading,next)/dt,1-Exp(-14*dt));
            pose.heading=Repeat(next,360);
            pose.attention=MoveTowards(pose.attention,Clamp(DeltaAngle(next,look),-112,112),209*dt);
            pose.bend=MoveTowards(pose.bend,bend,.98f*dt);
        }
        void Charge(){
            retries=0;Pursuits++;goal=scent;retreatAt=clock+rushLimit+Pick(0,3.87f);
            Enter(Rush);Cue(Echo.Rush,pose.feet+up*1.87f);
        }
        void Flee(){
            committed=false;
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
            Enter(Away);focus=null;
            float cooldown=Stage==0?Pick(41,69):Stage==1?Pick(31,51):Stage==2?Pick(21,39):Pick(13.5f,26);
            waitFor=clock+(seen?cooldown:Min(cooldown,8.9f));
            quietUntil=clock+Max(shelterGrace,cooldown*.27f);
            if(!seen)quietUntil=clock+shelterGrace;
        }
    }
}
