using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using Frame=Alder.ReachPlayer.WagonFrame;

namespace Alder
{
    [DefaultExecutionOrder(80)]
    internal sealed partial class SpurWagon : MonoBehaviour
    {
        // Reserved outside the baked door/switch registry. The first two
        // places use the stock front cushion anchors, then left/centre/right.
        internal const int FirstSeat=1024;
        // Reserved operation on the existing seat request. Never a ride code.
        internal const int ClaimWheel=5;
        internal static readonly Vector3 Bay=new Vector3(-46.5637f,1.035f,406.5698f);
        // Tangent between the two adjacent stations of the graded logging spur.
        // The road is slightly west of world +Z as it leaves the mill.
        const float BayYaw=-1.865f;
        static readonly Vector3[] places={
            new Vector3(-.403f,-.477f,-.012f),new Vector3(.403f,-.477f,-.012f),
            new Vector3(-.477f,-.438f,-.908f),new Vector3(0,-.438f,-.908f),new Vector3(.477f,-.438f,-.908f)
        };
        static readonly string[] seatName={"Drive","Front passenger","Rear left","Rear centre","Rear right"};
        internal static int Door(int seat)=>seat==0||seat==2?-1:1;
        internal Vector3 Seat(int seat)=>car.transform.TransformPoint(places[seat]);
        // Lean in and forward over the wheel. Keep the road-aligned gaze,
        // original cushion anchors and steering grip for every occupant.
        internal Vector3 DriverEye(float bob)=>car.transform.TransformPoint(
            new Vector3(WheelHub.x+.15f,places[0].y+1.692f+bob,places[0].z+.264f));
        internal AccessPoint car;
        AlderGame game;
        int round=-1;
        ReachPlayer pilot;
        Frame pose;
        int throttle,turn;
        bool brake,park;
        float expires,sendDue,shareDue,blockedUntil,lookHold;
        int sentControl=-1;
        bool authoritative=>!game.Session||game.Session.IsServer;
        internal bool HasKey=>game.inquiry&&game.inquiry.Progress.WagonKey;
        internal float Speed=>pose.speed;
        internal float RimTurn=>-pose.steer*1.45f;

        internal void Install(AlderGame owner,AccessPoint van)
        {
            game=owner;car=van;
            PrepareBody();
            ResetBay();
        }

        void ResetBay()
        {
            pilot=null;round=game.inquiry.Round;
            pose=new Frame{valid=true,position=Bay,rotation=Quaternion.Euler(0,BayYaw,0)};
            if(Contact(Bay,BayYaw,out var origin,out var attitude)){
                pose.position=origin;pose.rotation=attitude;
            }
            course=BayYaw;fitted=pose.rotation;
            car.transform.SetPositionAndRotation(pose.position,pose.rotation);
            car.locked=!HasKey;
            Halt();shareDue=sendDue=blockedUntil=0;sentControl=-1;
        }

        internal void Halt()
        {
            expires=0;turn=throttle=0;brake=true;park=false;
            lookHold=0;
            pose.speed=pose.steer=0;pose.running=pose.braking=false;
        }

        internal ReachPlayer Occupant(int seat)
        {
            foreach(var p in ReachPlayer.Walkers)
                if(p&&p.InWorld(game)&&p.Car==car&&p.WagonSeat==seat)return p;
            return null;
        }

        internal string DoorHint(ReachPlayer actor,Vector3 hit,bool use)
        {
            blockedUntil=0;
            if(!HasKey){
                if(use)game.Click(car,true);
                return "Locked  ·  Find key 06 above the gauges in the mill tally office";
            }
            var p=car.transform.InverseTransformPoint(hit);
            if(Abs(p.x)<.57f||p.z< -1.53f||p.z>1.21f)return "Use a side door";
            if(Abs(pose.speed)>.35f)return "Wait for the wagon to stop";
            bool left=p.x<0;
            int seat=p.z>-.18f?(left?0:1):(left?2:4);
            // The middle passenger can slide across from either rear door.
            if(seat>=2&&Occupant(seat))seat=3;
            if(Occupant(seat))return "Seat occupied";
            if(!car.CanBoard(actor.transform.position+Vector3.up*1.59f,left?-1:1))return "Use a side door";
            if(use)actor.TakeWagon(seat);
            return seatName[seat]+"   ·   North Spur 06";
        }

        internal bool CanClaimWheel(ReachPlayer actor)=>actor&&actor.Car==car&&actor.WagonSeat>0&&
            HasKey&&pose.speed==0&&!Occupant(0);

        internal string RidingHint(ReachPlayer actor,bool use)
        {
            if(!actor.AboardWagon)return null;
            bool stopped=Abs(pose.speed)<=.35f;
            if(use){
                // A guest can give immediate feedback, but only the host moves the walker.
                if(!authoritative&&stopped&&!ExitPoint(actor,out _))blockedUntil=Time.unscaledTime+2.5f;
                actor.TakeWagon(actor.WagonSeat);
                if(!actor.AboardWagon)return null;
            }
            bool claim=CanClaimWheel(actor);
            if(!use&&claim&&Keyboard.current!=null&&Keyboard.current.rKey.wasPressedThisFrame)
                actor.TakeWagon(ClaimWheel);
            if(!stopped)blockedUntil=0;
            string exit=Time.unscaledTime<blockedUntil?"Exit blocked · Move wagon":"Exit";
            if(actor.WagonSeat!=0)return (stopped?exit:"Exit when stopped")+"  ·  "+seatName[actor.WagonSeat]+
                (claim?"  ·  R   Take wheel":"");
            var p=car.transform.position;
            string way=p.x< -605&&p.z>667&&p.z<705?"Relay ahead":
                p.x< -80?"North Spur":p.z>548?"Left at North Spur":p.z>439?"Route 6":
                p.x> -9?"Left onto Route 6":"Mill exit";
            return (stopped?exit:"Park")+"   ·   W/S Drive   A/D Steer   Space Brake   ·   "+
                RoundToInt(Abs(pose.speed)*3.6f)+" km/h   ·   "+way;
        }

        // Same path for solo and remote owners. A second request in the same
        // network tick sees the first successful seat claim immediately.
        internal void Request(ReachPlayer actor,int seat,bool leaving)
        {
            if(!authoritative||!actor||!actor.InWorld(game)||actor.Incapacitated||game.InCreation||
                seat<0||seat>ClaimWheel||leaving!=actor.Seated)return;
            // Only a deliberate R from a seated passenger may take a vacant wheel.
            // A concurrent or repeated request cannot eject the winner.
            if(seat==ClaimWheel){
                if(CanClaimWheel(actor)){Halt();actor.BoardWagon(0);}
                return;
            }
            if(leaving){
                if(actor.Car!=car||actor.WagonSeat!=seat)return;
                if(Abs(pose.speed)>.35f){if(seat==0)park=true;return;}
                if(!ExitPoint(actor,out var place)){
                    if(actor.Local)blockedUntil=Time.unscaledTime+2.5f;
                    return;
                }
                if(seat==0)Halt();
                actor.ExitWagon(place);return;
            }
            if(!HasKey||Abs(pose.speed)>.35f||Occupant(seat))return;
            var eye=actor.transform.position+Vector3.up*1.59f;
            int side=seat==3?(car.transform.InverseTransformPoint(eye).x<0?-1:1):Door(seat);
            if(!car.CanBoard(eye,side))return;
            actor.BoardWagon(seat);
        }

        internal void Control(ReachPlayer owner,int gas,int wheel,bool stop)
        {
            if(!authoritative||!HasKey||game.InCreation||!owner||owner.Car!=car||owner.WagonSeat!=0||
                owner.Incapacitated||!owner.InWorld(game)||gas< -1||gas>1||wheel< -1||wheel>1)return;
            pilot=owner;throttle=gas;turn=wheel;brake=stop;
            expires=Time.unscaledTime+.42f;
        }

        void Sample(ReachPlayer actor)
        {
            var k=Keyboard.current;
            bool active=k!=null&&Application.isFocused&&game.enabled&&!actor.Incapacitated&&
                !game.PausedForReading&&!game.Surveying;
            int gas=active?(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0):0;
            int wheel=active?(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0):0;
            bool stop=!active||k.spaceKey.isPressed;
            int tag=gas+1+3*(wheel+1)+(stop?9:0);
            if(tag==sentControl&&Time.unscaledTime<sendDue)return;
            actor.MoveWheel(gas,wheel,stop);
            sentControl=tag;sendDue=Time.unscaledTime+.066f;
        }

        // A glance changes the driver's head, never steering. Hold the glance
        // through a stop or a reverse manoeuvre. Only settle once rolling ahead.
        void SettleSight(ReachPlayer actor,float dt,bool looking)
        {
            if(!actor||!actor.Local||actor.Car!=car||actor.WagonSeat!=0||actor.Incapacitated)return;
            if(looking){lookHold=.85f;return;}
            if(pose.speed<=.5f||dt<=0)return;
            if(lookHold>0){lookHold=Max(0,lookHold-dt);return;}
            float heading=actor.Heading;
            float side=DeltaAngle(heading,actor.Yaw),tilt=actor.DriverRigPitch;
            if(side==0&&tilt==0)return;
            float amount=1-Exp(-5.6f*dt);
            float Ease(float angle,float rate)=>Abs(angle)<.05f?0:
                MoveTowards(angle,0,Min(Abs(angle)*amount,rate*dt));
            actor.SetAim(heading+Ease(side,106),DeltaAngle(0,car.transform.eulerAngles.x)+Ease(tilt,73));
        }

        void Update()
        {
            if(!game){Destroy(gameObject);return;}
            if(!car||!game.inquiry)return;
            if(round!=game.inquiry.Round)ResetBay();
            bool hide=game.InCreation;
            if(car.gameObject.activeSelf==hide)car.gameObject.SetActive(!hide);
            if(hide){Halt();return;}
            car.locked=!HasKey;
            float dt=Min(.12f,Time.deltaTime);
            var driver=Occupant(0);
            if(driver&&driver.Local&&game.enabled)Sample(driver);
            else sentControl=-1;
            var old=car.transform.position;
            var angles=car.transform.eulerAngles;
            float was=pose.speed;
            if(authoritative){
                bool allowed=driver&&!driver.Incapacitated&&HasKey;
                pose.running=allowed;
                bool stale=!allowed||pilot!=driver||Time.unscaledTime>expires;
                pose.braking=stale||brake||park||pose.speed*throttle<-.1f;
                if(stale){turn=throttle=0;}
                // Avoid tunnelling over kerbs on a low frame rate.
                if(allowed||pose.speed!=0||pose.steer!=0){
                    int n=Max(1,CeilToInt(dt/.023f));
                    for(int i=0;i<n;i++)Integrate(dt/n,park||stale||brake);
                }
                if(park&&Abs(pose.speed)<.12f){pose.speed=0;if(throttle==0)park=false;}
                if(game.hostBody&&(Time.unscaledTime>=shareDue||was!=0&&pose.speed==0)){
                    game.hostBody.ShareWagon(pose);
                    shareDue=Time.unscaledTime+.044f;
                }
            }else if(game.hostBody){
                var f=game.hostBody.WagonState;
                if(f.valid){
                    float t=(pose.position-f.position).sqrMagnitude>16?1:1-Exp(-22*dt);
                    pose.position=Vector3.Lerp(pose.position,f.position,t);
                    pose.rotation=Quaternion.Slerp(pose.rotation,f.rotation,t);
                    pose.speed=f.speed;pose.steer=f.steer;pose.running=f.running;pose.braking=f.braking;
                }
            }

            if((old-pose.position).sqrMagnitude>1e-10f||car.transform.rotation!=pose.rotation){
                car.transform.SetPositionAndRotation(pose.position,pose.rotation);
                var next=car.transform.eulerAngles;
                if(game.Local&&game.Local.Car==car)
                    game.Local.FollowWagon(DeltaAngle(angles.y,next.y),DeltaAngle(angles.x,next.x));
            }
            if(driver&&driver.Local&&!game.PausedForReading&&!game.Surveying){
                var mouse=Mouse.current;
                SettleSight(driver,dt,game.enabled&&mouse!=null&&mouse.delta.ReadValue().sqrMagnitude>0);
            }
            Present(dt,Vector3.Dot(pose.position-old,car.transform.forward),was);
        }
    }
}
