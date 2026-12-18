using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Bearing;

namespace Alder
{
    public sealed partial class NightPresence
    {
        // Read the actual foundations, jambs and hinges rather than maintaining
        // a second world map or relying on the discovery order of the houses.
        internal sealed class Home
        {
            public Transform root;
            public Bounds footprint;
            public AccessPoint front,back,left,right;
            public Sash sash;
            public int Room(Vector3 feet){
                var v=root.InverseTransformPoint(feet);
                if(v.z<.112f||Abs(v.x)<.89f)return 0;
                return v.x<0?-1:1;
            }
            public AccessPoint RoomDoor(int side)=>side<0?left:right;
        }
        Home[] houses;
        readonly Dictionary<AccessPoint,Home> jambs=new Dictionary<AccessPoint,Home>();
        void ReadHomes(){
            var list=new List<Home>(41);
            foreach(var d in game.access){
                if(!d||d.kind!=AccessPoint.Kind.Door||!d.label.EndsWith(" bedroom",System.StringComparison.Ordinal))continue;
                var t=d.transform.parent.parent;
                foreach(var pad in t.GetComponents<BoxCollider>()){
                    if(pad.size.x<5||pad.size.z<5||pad.center.y>.3f)continue;
                    var b=pad.bounds;
                    b.center=t.position+up*1.4f;
                    b.size=new Vector3(b.size.x-.08f,3f,b.size.z-.08f);
                    var h=new Home{root=t,footprint=b};
                    foreach(var door in game.access){
                        if(!door||door.kind!=AccessPoint.Kind.Door||door.transform.parent.parent!=t)continue;
                        var local=t.InverseTransformPoint(Threshold(door));
                        if(local.z< -1)h.front=door;
                        else if(local.z>1)h.back=door;
                        else if(local.x<0)h.left=door;else h.right=door;
                    }
                    if(h.front&&h.back&&h.left&&h.right){
                        list.Add(h);jambs[h.left]=jambs[h.right]=h;
                    }
                    break;
                }
            }
            list.Sort((a,b)=>a.front.index.CompareTo(b.front.index));
            houses=list.ToArray();
            for(int i=0;i<houses.Length&&i<64;i++)houses[i].sash=FindSash(houses[i],i);
        }
        internal Home HouseAt(Vector3 feet){
            if(houses!=null)foreach(var h in houses)if(h.footprint.Contains(feet))return h;
            return null;
        }
        static Vector3 Threshold(AccessPoint door)=>door.transform.parent.TransformPoint(
            -Sign(door.swing)*door.width*.5f,0,0);
        float nextTrap;
        int traps;
        AccessPoint threshold;
        bool pushing;
        int approach;
        float pushAfter;
        bool insideHunt;
        // Accept is run by the server after proximity, lock and seat checks.
        // The back of a closed room can conceal a figure from both players.
        bool HiddenInRoom(Vector3 start){
            // At arm's length the usual outdoor proximity rule is too broad.
            // Require cover at eye and chest level, including from a partner
            // already in the room. A half-open door cannot hide a visible rig.
            foreach(var p in ReachPlayer.Walkers){
                if(!Ready(p))continue;
                if((start-p.transform.position).sqrMagnitude<1.23f*1.23f||
                    Line(Eyes(p),start,1.65f))return false;
            }
            return true;
        }
        internal void Opened(ReachPlayer actor,AccessPoint door){
            if(!Host||Stage<3||story.Ending||!Ready(actor)||actor.Protected||pose.Visible||
               clock<nextTrap||!jambs.TryGetValue(door,out var h))return;
            var frame=door.transform.parent;
            var mid=Threshold(door);
            if(Vector3.Dot(actor.transform.position-mid,frame.forward)>-.07f)return;
            if(traps>0&&roll.NextDouble()>.58)return;
            for(int i=0;i<12;i++){
                float side=i<4?0:i<8?.18f:-.18f;
                var seed=mid+frame.forward*(1.02f+i%4*.31f)+frame.right*side;
                if(!StalkerPath.IndoorFooting(h.root,seed,out var start)||!HiddenInRoom(start))continue;
                StartIntrusion(actor,start,mid);
                traps++;nextTrap=clock+Pick(37,68);
                return;
            }
        }
        void StartIntrusion(ReachPlayer actor,Vector3 start,Vector3 end){
            Begin(actor,start,end,false,true);
            pose.confined=true;pose.bend=.73f;
            beforeContact=clock+.82f;arrival=2.6f;
            Enter(Still);Cue(Echo.DoorShock,start+up*1.16f);
        }
        static readonly Vector2[] verge={
            new Vector2(1.63f,-5.15f),new Vector2(3.75f,-3.98f),new Vector2(5.85f,-.94f),
            new Vector2(6.9f,1.64f),new Vector2(5.54f,-3.29f),new Vector2(7.1f,-4.33f)
        };
        // Camping in a locked room or a parked vehicle can draw a new
        // pursuer in the late phase. It enters from a concealed approach.
        bool AtShelter(ReachPlayer p){
            if(p.Seated){
                var car=p.Car.transform;
                // Several driveways face the road with a wall just behind
                // the boot. Test the side lane and pavement there as well.
                for(int j=0;j<6+2*verge.Length;j++){
                    var offset=j<6?new Vector2(1.55f+j*.33f,(j%2==0?-1:1)*(7.7f+j)):verge[(j-6)%verge.Length];
                    float side=j<6+verge.Length?p.Side:-p.Side;
                    var seed=car.TransformPoint(side*offset.x,0,offset.y);
                    if(!StalkerPath.Floor(seed,out var start)||Exposed(start,5f))continue;
                    Begin(p,start,p.transform.position,false,true);Charge();return true;
                }
                return false;
            }
            var h=HouseAt(p.transform.position);
            if(h==null)return false;
            // Walk in from the street, including when the target is reading
            // at the far side of a room and puts a page down.
            for(int j=0;j<4;j++){
                var entry=j%2==0?h.front:h.back;
                var seed=Threshold(entry)-entry.transform.parent.forward*(3.2f+j*.9f);
                if(entry.locked||!StalkerPath.Floor(seed,out var start)||Exposed(start,2.65f))continue;
                Begin(p,start,Threshold(entry),false,true);Charge();return true;
            }
            return false;
        }
        void ResetRoute(){
            threshold=null;insideHunt=pushing=false;pose.breach=0;pose.seatEye=default;
            publicEntry=null;vault=approachPane=null;forcedPane=false;entryBlock=0;
            path.RouteThrough(null);path.Reset();
        }
        // Waypoints line up the body on either side of the narrow door before
        // switching to the next destination. Actual movement is still swept
        // against the current door angle, walls, furniture and other walkers.
        Vector3 Through(AccessPoint door,int from){
            var mid=Threshold(door);
            var forward=door.transform.parent.forward*from;
            float z=Vector3.Dot(pose.feet-mid,forward);
            float sideways=Abs(Vector3.Dot(pose.feet-mid,door.transform.parent.right));
            if(threshold!=door||approach!=from){
                threshold=door;approach=from;pushing=false;path.Reset();
            }
            if(!pushing){
                float depth=from>0?.91f:1.26f;
                // A projecting washroom trim can stop the capsule a handspan
                // short of centre. A door may be pushed from that distance,
                // but the subsequent stride is still swept through the jamb.
                if(z< -depth-.26f||sideways>.225f)return mid-forward*depth;
                pushing=true;pushAfter=clock+.36f;entryBlock=clock+2.36f;path.Reset();
            }
            if(!door.On){
                if(!door.locked&&clock>=pushAfter){
                    focus.ToggleAccess(door);
                    Cue(Echo.Lock,mid+up);
                    pushAfter=clock+.97f;
                }
                return pose.feet;
            }
            if(door.enabled&&clock<entryBlock)return pose.feet;
            return mid+forward*1.16f;
        }
        // Retain the departure house's steps until the last foot is back
        // on the pavement, even when the target already entered a new home.
        bool LeavingHome=>pushing&&threshold&&approach<0&&publicEntry==null&&!jambs.ContainsKey(threshold);
        Vector3 HomeGoal(Home here,Home there,Vector3 target){
            if(threshold&&pushing&&there!=null&&here==null&&threshold==there.front&&
               clock>entryBlock&&(stuck>.32f||!threshold.On||threshold.enabled)&&there.sash!=null&&!forcedPane){
                if(WantsSash(there,threshold,there.root.InverseTransformPoint(pose.feet))){
                    threshold=null;pushing=false;path.Reset();approachPane=there.sash;
                    return ApproachSash(there);
                }
            }
            if(threshold&&pushing){
                var f=threshold.transform.parent.forward*approach;
                var mid=Threshold(threshold);
                float across=Vector3.Dot(pose.feet-mid,f);
                if(across<.94f)return Through(threshold,approach);
                if(LeavingHome&&across<2.64f)return mid+f*2.86f;
                threshold=null;pushing=false;path.Reset();
            }
            var h=here??there;
            if(h==null)return target;
            var local=h.root.InverseTransformPoint(pose.feet);
            int room=here==null?0:h.Room(pose.feet);
            int destination=there!=h?0:h.Room(target);
            if(room!=0&&room!=destination)return Through(h.RoomDoor(room),-1);
            if(here==null){
                var entrance=local.z<0?h.front:h.back;
                if(h.sash!=null&&(!entrance.On||approachPane!=null)){
                    if(approachPane==null&&WantsSash(h,entrance,local)){
                        threshold=null;pushing=false;approachPane=h.sash;path.Reset();
                    }
                    if(approachPane==h.sash)return ApproachSash(h);
                }
                return Through(entrance,1);
            }
            var to=h.root.InverseTransformPoint(target);
            if(there==null||there!=here){
                var exit=to.z<0?h.front:h.back;
                if(exit==h.back&&Abs(local.x)>.58f)return h.root.TransformPoint(0,.4f,-.96f);
                return Through(exit,-1);
            }
            if(room==destination){
                if(room==0&&((local.z>.12f&&Abs(to.x)>.68f)||(to.z>.12f&&Abs(local.x)>.68f)))
                    return h.root.TransformPoint(0,.4f,-.96f);
                return target;
            }
            if(local.z>-.62f&&Abs(local.x)<.88f)return h.root.TransformPoint(0,.4f,-.98f);
            return Through(h.RoomDoor(destination),1);
        }

        bool CanHunt(ReachPlayer p)=>Ready(p)&&!p.Protected&&(Stage>=3||committed&&Stage>=2||(!p.Seated&&!p.InHouse));
        bool Cabin=>focus&&focus.Seated&&(Stage==3||committed&&Stage>=2);
        Vector3 WindowFoot()=>focus.Car.transform.TransformPoint(focus.Side*1.34f,0,.06f);
        bool WindowClose()=>Cabin&&Horizontal(WindowFoot()-pose.feet).sqrMagnitude<.095f;
        bool CarAttack(float dt){
            if(!WindowClose()){pose.breach=0;return false;}
            pose.confined=true;pose.seatEye=Eyes(focus);
            pose.heading=Aim(pose.seatEye-pose.feet);pose.pace=pose.attention=pose.lean=0;
            if(pose.breach==0){
                var bit=Pane(focus.Car,focus.Side);
                Cue((pose.broken&bit)==0?Echo.Window:Echo.DoorShock,pose.seatEye+focus.Car.transform.right*focus.Side*.51f);
                pose.broken|=bit;
            }
            pose.breach=MoveTowards(pose.breach,1,dt/1.1f);
            if(pose.breach>=1){Enter(Reach);Cue(Echo.Clutch,pose.seatEye);}
            return true;
        }
        void DirectHunt(){
            var here=HouseAt(pose.feet);
            var there=HouseAt(focus.transform.position);
            if(approachPane!=null&&there!=approachPane.home){
                approachPane=null;path.Reset();
            }
            var first=here==null?EntryAt(pose.feet):null;
            var last=there==null?EntryAt(focus.transform.position):null;
            insideHunt=committed&&Stage>=2&&(here!=null||there!=null||first!=null||last!=null||
                threshold&&pushing||publicEntry!=null||approachPane!=null);
            if(!insideHunt){threshold=null;pushing=false;}
            var h=here??there;
            var opening=first??last;
            if((LeavingHome||h==null)&&threshold)
                h=HouseAt(Threshold(threshold)+threshold.transform.parent.forward*.6f);
            bool civic=!LeavingHome&&(first!=null||here==null&&there==null&&opening!=null);
            path.RouteThrough(!insideHunt?null:civic?opening.anchor:h?.root,civic&&insideHunt);
            pose.confined=here!=null||first!=null||WindowClose()||
                insideHunt&&(opening!=null?(opening.mid-pose.feet).sqrMagnitude<16:
                h!=null&&h.footprint.SqrDistance(pose.feet)<8);
        }
    }
}
