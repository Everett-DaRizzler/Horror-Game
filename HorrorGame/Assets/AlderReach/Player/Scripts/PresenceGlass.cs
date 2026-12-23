using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class NightPresence
    {
        // Two bits per vehicle in the stable access registry. The host's
        // snapshot also restores the correct openings for a late joiner.
        sealed class PaneSet
        {
            public AccessPoint car;
            public MeshFilter filter;
            public Mesh original,copy;
            public int offset;
            public void Clear(){
                if(!copy)return;
                if(filter)filter.sharedMesh=original;
                Object.Destroy(copy);copy=null;
            }
            public void Break(uint sides){
                Clear();
                if(sides==0||!filter||!original||!original.isReadable)return;
                var verts=original.vertices;
                copy=Object.Instantiate(original);
                copy.name="Safety glass / split edge";
                var kept=new List<int>(original.vertexCount*2);
                for(int j=0;j<original.subMeshCount;j++){
                    var faces=original.GetTriangles(j);
                    kept.Clear();
                    for(int i=0;i<faces.Length;i+=3){
                        var p=(verts[faces[i]]+verts[faces[i+1]]+verts[faces[i+2]])/3;
                        // Cut only the front side pane, leaving an uneven
                        // strip of safety glass in its rubber gasket.
                        if((sides&(p.x<0?1u:2u))!=0&&Abs(p.x)>.72f){
                            float y=p.y-car.seatHeight;
                            float nick=Repeat(i*.31781f,1)*.051f;
                            if(y>-.257f+nick&&y<.194f+nick&&p.z>-.131f+nick&&p.z<.72f+nick)continue;
                        }
                        kept.Add(faces[i]);kept.Add(faces[i+1]);kept.Add(faces[i+2]);
                    }
                    copy.SetTriangles(kept,j,false);
                }
                filter.sharedMesh=copy;
            }
        }
        uint applied;
        readonly List<PaneSet> glass=new List<PaneSet>(16);
        void ReadCars(){
            int ordinal=0;
            foreach(var a in game.access){
                if(!a||a.kind!=AccessPoint.Kind.Car)continue;
                foreach(var part in a.GetComponentsInChildren<MeshFilter>(true)){
                    var m=part.sharedMesh;
                    if(!m||(!m.name.EndsWith("window glass")&&!m.name.EndsWith("distant glass")))continue;
                    glass.Add(new PaneSet{car=a,filter=part,original=m,offset=ordinal*2});
                }
                ordinal++;
            }
        }
        uint Pane(AccessPoint car,int side){
            foreach(var set in glass)if(set.car==car)return (side<0?1u:2u)<<set.offset;
            return 0;
        }
        internal bool SideOpen(AccessPoint car,int side)=>(pose.broken&Pane(car,side))!=0;
        void Glazing(uint mask){
            if(mask==applied)return;
            foreach(var set in glass){
                if((((mask^applied)>>set.offset)&3)==0)continue;
                set.Break((mask>>set.offset)&3);
            }
            applied=mask;
        }
        void ReleaseGlass(){
            foreach(var set in glass)set.Clear();
        }
    }
}
