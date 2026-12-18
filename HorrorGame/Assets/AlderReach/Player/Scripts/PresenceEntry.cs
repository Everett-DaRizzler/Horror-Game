using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class NightPresence
    {
        // Public buildings are single spaces. Extents follow the built footprints
        // in the door's axes, so scene rotations and shifts remain authoritative.
        sealed class Entry
        {
            public AccessPoint door;
            public Transform anchor;
            public Vector3 mid,forward,right;
            public float left,edge,depth;
            public bool Contains(Vector3 point){
                Vector3 v=point-mid;
                float z=Vector3.Dot(v,forward),x=Vector3.Dot(v,right);
                return v.y>-.48f&&v.y<2.3f&&x>left&&x<edge&&z>.02f&&z<depth;
            }
        }
        readonly List<Entry> entries=new List<Entry>();
        Entry publicEntry;
        int crossingSign;
        void ReadEntries(){
            foreach(var a in game.access){
                if(!a||a.kind!=AccessPoint.Kind.Door)continue;
                var e=new Entry{door=a,anchor=a.transform.parent,mid=Threshold(a),
                    forward=a.transform.parent.forward,right=a.transform.parent.right};
                if(a.label.EndsWith(" shed",System.StringComparison.Ordinal))
                    (e.left,e.edge,e.depth)=(-1.66f,2.03f,2.9f);
                else switch(a.label){
                    case "Community Hall":
                        if(a.swing>0)continue;
                        (e.left,e.edge,e.depth)=(-1.77f,14.22f,14.02f);break;
                    case "Hemlock Lookout":(e.left,e.edge,e.depth)=(-1.93f,3.83f,4.91f);break;
                    case "Ranger Office":(e.left,e.edge,e.depth)=(-3.96f,.93f,4.68f);break;
                    case "Pump House":(e.left,e.edge,e.depth)=(-9.02f,2.5f,6.16f);break;
                    case "North Spur Relay":(e.left,e.edge,e.depth)=(-2.18f,4.31f,6.01f);break;
                    case "Mill tally office":(e.left,e.edge,e.depth)=(-1.02f,3.71f,3.92f);break;
                    default:continue;
                }
                entries.Add(e);
            }
            if(game.marketDoor)entries.Add(new Entry{anchor=game.marketDoor,
                mid=game.marketDoor.position-Vector3.forward*.515f,
                forward=Vector3.right,right=Vector3.back,left=-17.96f,edge=6.03f,depth=11.5f});
        }
        Entry EntryAt(Vector3 p){
            foreach(var entry in entries)if(entry.Contains(p))return entry;
            return null;
        }
        Vector3 EntryGoal(Vector3 target){
            var here=HouseAt(pose.feet);
            var there=HouseAt(target);
            var from=here==null?EntryAt(pose.feet):null;
            var to=there==null?EntryAt(target):null;
            if(publicEntry!=null){
                var f=publicEntry.forward*crossingSign;
                if(Vector3.Dot(pose.feet-publicEntry.mid,f)>.84f||
                    !pushing&&from==to||lostRoute>5f){
                    publicEntry=null;threshold=null;pushing=false;path.Reset();
                }
            }
            if(publicEntry==null){
                if(here!=null||from==null&&there!=null||approachPane!=null||threshold&&pushing)
                    return HomeGoal(here,there,target);
                if(from==to)return target;
                publicEntry=from??to;
                crossingSign=from==null?1:-1;
                pushing=false;threshold=null;
            }
            var entry=publicEntry;
            path.RouteThrough(entry.anchor,true);
            if(entry.door)return Through(entry.door,crossingSign);
            // Alder Market predates the per-door table. Its hinge and shared
            // state live on the scene camera and host avatar, respectively.
            var forward=entry.forward*crossingSign;
            var mid=entry.mid;
            float stand=crossingSign==1?.79f:1.31f;
            if(!pushing&&((pose.feet-mid+forward*stand).sqrMagnitude>.19f))
                return mid-forward*stand;
            if(!game.DoorOpen){
                game.SetDoor(true);Cue(Echo.Lock,mid+up);pushAfter=clock+.78f;
            }
            pushing=true;
            return clock>=pushAfter?mid+forward*1.05f:pose.feet;
        }
    }
}
