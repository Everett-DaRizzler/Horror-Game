using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class NightPresence
    {
        // A fixed entry pane per dwelling. Its bit is assigned by the stable
        // front-door index, never the order returned by FindObjectsByType.
        internal sealed class Sash
        {
            public Home home;
            public BoxCollider wall;
            public float x,z,half;
            public ulong bit;
            public Vector3 At(float height,float depth)=>home.root.TransformPoint(x,height,z+depth);
            public readonly List<BoxCollider> frame=new List<BoxCollider>(4);
            public readonly List<(MeshFilter part,Mesh before,Mesh after)> cuts=new List<(MeshFilter,Mesh,Mesh)>();
            public GameObject fragments;
            public Mesh shards;
            public Vector3[] vertices;
            public float impact;
        }
        Sash FindSash(Home h,int index){
            var local=h.root.InverseTransformPoint(Threshold(h.front));
            bool cottage=Abs(local.z)<4.6f;
            // Clear of the front steps and the refrigerator. Favour the window
            // opposite the breakfast table when the door is on the centre line.
            int side=h.left.label.EndsWith(" bedroom",System.StringComparison.Ordinal)?-1:1;
            float x=Abs(local.x)>1?0:side*(cottage?2.47f:2.45f);
            foreach(var c in h.root.GetComponents<BoxCollider>()){
                if(c.size.y<2||c.size.z>.21f||Abs(c.center.z-local.z)>.12f||
                    Abs(c.center.x-x)>.5f*c.size.x-.7f)continue;
                return new Sash{home=h,wall=c,x=x,z=local.z-.024f,half=cottage?.82f:x==0?.85f:.695f,bit=1UL<<index};
            }
            return null;
        }

        Sash approachPane,vault;
        ulong appliedSashes;
        bool forcedPane;
        float entryBlock,vaultTime;
        Vector3 vaultStart,vaultEnd;
        bool WantsSash(Home h,AccessPoint entrance,Vector3 local){
            var s=h.sash;
            if(forcedPane||entrance!=h.front||local.z>s.z+.05f)return false;
            float closer=Abs(local.x-h.front.transform.parent.localPosition.x)-Abs(local.x-s.x);
            if(!entrance.locked&&closer<.78f&&lostRoute<1.4f&&!pushing&&
               (pose.panes&s.bit)==0&&!(Stage==3&&pose.variant==2))return false;
            if(!StalkerPath.IndoorFooting(h.root,s.At(.42f,.72f),out vaultEnd))return false;
            return StalkerPath.VaultClear(s.At(1.115f,-.85f),s.At(1.115f,.72f),s.wall);
        }
        Vector3 ApproachSash(Home h){
            var s=approachPane;
            var local=h.root.InverseTransformPoint(pose.feet);
            if(lostRoute>2.3f||local.z>s.z+.12f){
                approachPane=null;forcedPane=true;lostRoute=0;path.Reset();
                return Through(h.front,1);
            }
            if(Abs(local.x-s.x)>.185f||local.z<s.z-1.01f)return s.At(.1f,-.81f);
            // No vault over a parked vehicle, a projecting wall or a table.
            var from=pose.feet;from.y=s.At(1.115f,0).y;
            if(!StalkerPath.VaultClear(from,s.At(1.115f,.72f),s.wall)||
               !StalkerPath.IndoorFooting(h.root,s.At(.42f,.72f),out vaultEnd)){
                approachPane=null;forcedPane=true;path.Reset();return Through(h.front,1);
            }
            vault=s;vaultStart=pose.feet;vaultTime=0;
            pose.pace=pose.lean=pose.attention=0;pose.confined=true;
            pose.heading=Aim(h.root.forward);
            path.Reset();stuck=lostRoute=0;
            return pose.feet;
        }

        void CrossSash(float dt){
            // Plant outside, hammer the pane, curl through the real aperture,
            // then lower the trailing leg onto a verified interior landing.
            var s=vault;
            vaultTime+=dt;
            if(vaultTime>=.34f&&(pose.panes&s.bit)==0){
                pose.panes|=s.bit;
                Cue(Echo.Window,s.At(1.69f,0));
            }
            float progress=SmoothStep(0,1,InverseLerp(.68f,1.35f,vaultTime));
            float lift=SmoothStep(0,1,InverseLerp(.37f,.67f,vaultTime))*
                (1-SmoothStep(0,1,InverseLerp(1.33f,1.69f,vaultTime)));
            pose.bend=Lerp(.38f,1,lift);
            var p=Vector3.Lerp(vaultStart,vaultEnd,progress);
            p.y=Lerp(p.y,s.At(1.114f,0).y,lift);
            pose.distance+=Vector3.Distance(pose.feet,p);
            pose.feet=p;
            pose.pace=1.62f*lift;
            pose.lean=-13*Sin(progress*2*PI);
            if(vaultTime<1.7f)return;
            approachPane=vault=null;
            pose.pace=0;pose.lean=0;
            if(Ready(focus)){stale=clock;scent=focus.transform.position;}
            beforeContact=clock+.21f;
            path.Reset();
        }

        void UpdateSashes(ulong mask){
            if(houses==null)return;
            if(mask!=appliedSashes){
                foreach(var h in houses){
                    var s=h.sash;
                    if(s==null||((mask^appliedSashes)&s.bit)==0)continue;
                    if((mask&s.bit)==0)RestoreSash(s);
                    else OpenSash(s);
                }
                appliedSashes=mask;
            }
            if(flying!=null){
                float age=clock-flying.impact;
                if(age<0||age>1.58f){AnimateShards(flying,1.58f);flying=null;}
                else AnimateShards(flying,age);
            }
        }
        void ReleaseSashes(){
            if(houses!=null&&appliedSashes!=0)
                foreach(var h in houses)if(h.sash!=null&&(appliedSashes&h.sash.bit)!=0)RestoreSash(h.sash);
            appliedSashes=0;flying=null;
        }
        void RestoreSash(Sash s){
            if(s.wall)s.wall.enabled=true;
            foreach(var c in s.frame)if(c){c.enabled=false;Destroy(c);}
            s.frame.Clear();
            foreach(var pair in s.cuts){
                if(pair.part&&pair.part.sharedMesh==pair.after)pair.part.sharedMesh=pair.before;
                if(pair.after)Destroy(pair.after);
            }
            s.cuts.Clear();
            if(s.fragments)Destroy(s.fragments);
            if(s.shards)Destroy(s.shards);
            if(flying==s)flying=null;
            s.shards=null;s.fragments=null;s.vertices=null;
        }
        void OpenSash(Sash s){
            if(!s.wall||s.frame.Count>0)return;
            // The house shell uses a solid proxy for each side of the entry.
            // Preserve both jambs, lintel and sill. Never change the prefab.
            var c=s.wall;
            Vector3 lo=c.center-c.size*.5f,hi=c.center+c.size*.5f;
            float left=s.x-s.half+.083f,right=s.x+s.half-.083f;
            void Strip(float a,float b,float y,float end){
                if(b-a<.005f||end-y<.005f)return;
                var slice=c.gameObject.AddComponent<BoxCollider>();
                slice.size=new Vector3(b-a,end-y,c.size.z);
                slice.center=new Vector3((a+b)*.5f,(y+end)*.5f,c.center.z);
                s.frame.Add(slice);
            }
            Strip(lo.x,left,lo.y,hi.y);Strip(right,hi.x,lo.y,hi.y);
            Strip(left,right,lo.y,1.064f);Strip(left,right,2.438f,hi.y);
            c.enabled=false;
            Material glass=null,trim=null;
            // Only the two detailed dwelling LODs contain real room openings.
            // Remove the selected pane and muntins on private copies of both.
            var lod=s.home.root.GetComponent<LODGroup>();
            if(lod){
                var levels=lod.GetLODs();
                for(int i=0;i<Min(2,levels.Length);i++)
                    foreach(var renderer in levels[i].renderers)if(renderer)
                        CutSash(s,renderer,ref glass,ref trim);
            }
            MakeShards(s,glass,trim);
        }
        static void CutSash(Sash s,Renderer r,ref Material glass,ref Material trim){
            var filter=r.GetComponent<MeshFilter>();
            if(!filter||!filter.sharedMesh||!filter.sharedMesh.isReadable)return;
            var original=filter.sharedMesh;
            var verts=original.vertices;
            var slots=r.sharedMaterials;
            var map=s.home.root.worldToLocalMatrix*filter.transform.localToWorldMatrix;
            var copy=Object.Instantiate(original);
            copy.name=original.name+" • burst sash";
            var kept=new List<int>();
            for(int j=0;j<original.subMeshCount;j++){
                var tris=original.GetTriangles(j);kept.Clear();
                for(int k=0;k<tris.Length;k+=3){
                    var a=map.MultiplyPoint3x4(verts[tris[k]]);
                    var b=map.MultiplyPoint3x4(verts[tris[k+1]]);
                    var c=map.MultiplyPoint3x4(verts[tris[k+2]]);
                    var p=(a+b+c)/3;
                    if(Abs(p.x-s.x)<s.half-.112f&&p.y>1.072f&&p.y<2.455f&&
                        p.z>s.z-.166f&&p.z<s.z+.272f){
                        if(j<slots.Length){
                            if(Abs(p.z-s.z+.031f)<.004f&&Abs(b.x-a.x)+Abs(c.x-a.x)>1.04f)
                                glass=slots[j];
                            else if(p.z<s.z-.07f&&Abs(p.x-s.x)<.035f)trim=slots[j];
                        }
                        continue;
                    }
                    kept.Add(tris[k]);kept.Add(tris[k+1]);kept.Add(tris[k+2]);
                }
                if(kept.Count!=tris.Length)copy.SetTriangles(kept,j,false);
            }
            s.cuts.Add((filter,original,copy));
            filter.sharedMesh=copy;
        }
    }
}
