using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.WoodInventory;
using Object=UnityEngine.Object;

namespace Alder
{
    // One final visual pass on the measured stand. All root positions, grade
    // indices, model slots, cell draws and gameplay contacts stay immutable.
    public static class CanopyFinish
    {
        public static void Build(Transform parent)
        {
            var stand=Object.FindAnyObjectByType<WoodStand>();
            if(!stand||!stand.inventory||stand.inventory.trees.Length!=12||stand.inventory.herbs.Length!=12)
                throw new InvalidOperationException("CanopyFinish needs the mixed forest.");
            var original=stand.inventory;
            if(original.footings==null||original.footings.Length!=stand.Trees||original.name.EndsWith("rain combed"))
                throw new InvalidOperationException("Run CanopyFinish once, after the slope and catchment passes.");
            var bank=Object.Instantiate(original);
            bank.name="Alder watershed • rain combed";
            var meshes=new WoodMeshes();
            meshes.StormFringe(bank);
            if(original.models.Length!=bank.models.Length||!bank.footings.SequenceEqual(original.footings)||
                !bank.data.SequenceEqual(original.data)||!bank.index.SequenceEqual(original.index)||
                !bank.bounds.SequenceEqual(original.bounds))
                throw new InvalidOperationException("The timber survey changed during the silhouette pass.");
            foreach(var f in bank.models){
                if(!f.mesh||f.mesh.vertexCount==0||f.surfaces.Length!=f.mesh.subMeshCount||
                   f.surfaces.Any(m=>!m||!m.shader||!m.shader.isSupported||!m.enableInstancing))
                    throw new InvalidOperationException("A canopy surface failed validation.");
            }
            Save(bank);EditorUtility.SetDirty(bank);
            foreach(var m in Object.FindObjectsByType<MeadowField>()){
                if(m.wood!=original)continue;
                m.wood=bank;EditorUtility.SetDirty(m);
            }
            stand.inventory=bank;stand.ResetForest();EditorUtility.SetDirty(stand);
            Builder.Status("Rain combed • "+stand.Trees+" unchanged stems and "+bank.models.Length+
                " shared models, "+meshes.fringes+" pendulous needle fans, "+meshes.fitted+
                " stem meshes with untouched feet, "+meshes.stumpForms+" hollow stump levels.");
        }
    }

    internal sealed partial class WoodMeshes
    {
        internal int fringes,fitted,stumpForms;

        static Vector3 SpineAt(int id,float y)
        {
            float h=Clamp01(y/20);
            if(id<5)return V(Cos(id*2.3f),0,Sin(id*2.3f))*(id==4?1.32f:.42f)*(h*h)+
                V(Cos(9*h+id),0,Sin(9*h+id))*(.08f*h);
            int k=id-6;
            return V(Cos(k*1.742f),0,Sin(k*1.742f))*(k==4?2.169f:k==5?1.123f:.734f)*(h*h)+
                V(Cos(8*h+k),0,Sin(8*h+k))*(.146f*h);
        }

        // Displace bark, twig and needle vertices in one continuous field:
        // the sprays follow the wood rather than sliding off the branch.
        static Vector3 StormSag(int id,Vector3 point)
        {
            if(point.y<=1.955f)return point;
            var axis=SpineAt(id,point.y);
            float x=point.x-axis.x,z=point.z-axis.z,r=Sqrt(x*x+z*z);
            if(r<=.44f)return point;
            float angle=Atan2(z,x);
            float t=SmoothStep(0,1,InverseLerp(1.96f,4.68f,point.y))*SmoothStep(0,1,InverseLerp(.44f,1.64f,r));
            float low=1-Clamp01(point.y*.043f);
            float phase=angle*3+point.y*.719f+id*2.397f;
            float leeward=Cos(phase)*.5f+.5f;
            float rag=Sin(angle*5+point.y*.536f+id)*.56f+Cos(phase-.8f)*.44f;
            float skirt=id==9||id==2?.113f:id==4||id==11?.077f:.045f;
            float fall=(r-.38f)*(.082f+skirt+.134f*leeward+.132f*low);
            float side=(.041f*Sin(phase*1.377f)+.041f*Cos(4*angle+id))*t;
            float taper=(.1f-.072f*rag)*t;
            float trim=t*(rag*.119f+.046f*Cos(x*3+z*2+point.y));
            point.x-=x*taper-z*side;
            point.z-=z*taper+x*side;
            point.y-=Min(Max(0,point.y-1.942f)*.673f,t*fall+trim);
            return point;
        }
        void BeginExisting(Form source)
        {
            if(pos.Count!=0||faces.Count!=0||tex.Count!=0)throw new InvalidOperationException("Unclosed canopy patch.");
            pos.AddRange(source.mesh.vertices);tex.AddRange(source.mesh.uv);
            if(tex.Count!=pos.Count)throw new InvalidOperationException("Canopy requires the original branch UVs.");
            for(int j=0;j<source.surfaces.Length;j++)
                faces.Add(source.surfaces[j],new List<int>(source.mesh.GetTriangles(j)));
        }
        void ReplaceExisting(int id,string name)
        {
            int replacement=Finish(name,models[id].shadows);
            models[id]=models[replacement];models.RemoveAt(replacement);
        }
        // Follow the folded UV rows of the actual parent spray. This also
        // works on narrow or twisted stems, where an approximate world-space
        // branch length would leave unsupported leaves in the player's view.
        void Tassels(int species,bool near)
        {
            if(!faces.TryGetValue(spray,out var atlas))throw new InvalidOperationException("Missing rain fringe.");
            int count=atlas.Count,total=pos.Count,prior=-1;
            int branch=0;
            for(int i=0;i<count;i+=3){
                int a=atlas[i];
                if(a==prior||a+3>=total||tex[a].x>.005f||tex[a].y>.005f)continue;
                prior=a;
                int row=tex[a+1].x<.38f?3:2;
                int end=a;
                while(end+2*row<=total&&tex[end].y<.49f&&end-a<15)end+=row;
                if(end-a<row||end+row>total||tex[end].y<.49f)continue;
                var start=(pos[a]+pos[a+row-1])*.5f;
                var tip=(pos[end]+pos[end+row-1])*.5f;
                var delta=tip-start;
                float length=delta.magnitude;
                if(length<1.28f||Max(tip.y,start.y)<2.61f||Abs(delta.y)>length*.847f)continue;
                var forward=delta/length;
                var flank=Vector3.Cross(up,forward).normalized;
                dice=new System.Random(20269+species*12347+branch*919);
                branch++;
                if(R(0,1)<.141f)continue;
                int n=near?(length>2.16f?4:2):1;
                float initial=R(.33f,.49f);
                for(int j=0;j<n;j++){
                    float u=n==1?R(.51f,.84f):Lerp(initial,.891f,j/(float)(n-1));
                    u+=R(-.053f,.044f);
                    float part=(end-a)/row*u;
                    int low=a+FloorToInt(part)*row;
                    float k=part-FloorToInt(part);
                    var l=Vector3.Lerp(pos[low],pos[low+row],k);
                    var r=Vector3.Lerp(pos[low+row-1],pos[low+2*row-1],k);
                    int sign=(branch+j)%2==0?1:-1;
                    var foot=Vector3.Lerp(l,r,.5f+sign*R(.021f,.154f));
                    float len=Min(1.15f,length*R(.166f,.364f))*(near?1:1.26f);
                    var tangent=forward*R(.25f,.61f)+flank*(sign*R(.25f,.56f))-up*R(.68f,1.164f);
                    var endPoint=foot+tangent*len;
                    if(endPoint.y<1.951f)continue;
                    var leafSide=(flank+forward*R(-.3f,.35f)+up*R(-.31f,.31f)).normalized;
                    float w=Min(.444f,len*R(.174f,.361f)*(near?1:1.31f));
                    var bend=forward*(len*R(.027f,.19f))+flank*(len*R(-.113f,.111f));
                    Leaf(foot,endPoint,leafSide*w,bend,spray,near?2:1,LeafUV(0),false);
                    fringes++;
                }
            }
        }
        void Sweep(int species,int index,bool near,Vector3[] reference)
        {
            var source=models[index];
            BeginExisting(source);
            if(pos.Count!=reference.Length)
                throw new InvalidOperationException("The foot and crown do not share the surveyed stem topology.");
            int start=fringes;
            for(int i=0;i<reference.Length;i++){
                var p=reference[i];var next=StormSag(species,p);
                if(p.y<=1.955f)continue;
                pos[i]+=next-p;
            }
            if(near)BranchScars(species,reference);
            Tassels(species,near);
            if(fringes==start)throw new InvalidOperationException("No hanging growth detected for "+source.mesh.name);
            ReplaceExisting(index,source.mesh.name+" • pendulous");
            fitted++;
        }
        internal void StormFringe(WoodInventory bank)
        {
            models.AddRange(bank.models);
            var trees=new List<Specimen>(bank.trees);
            spray=models[trees[0].young].surfaces.First(m=>m.name.Contains("windward spray"));
            alderBark=models[trees[6].young].surfaces.FirstOrDefault(m=>m.name.StartsWith("bark 81796d",StringComparison.Ordinal));
            sprayBytes=new CanopyLeaves().Raster();
            var variants=new SortedSet<int>[trees.Count];
            for(int i=0;i<variants.Length;i++)variants[i]=new SortedSet<int>();
            for(int i=0;i<bank.footings.Length;i++){
                int id=bank.footings[i];if(id==0)continue;
                variants[bank.data[i*Stride+7]].Add(id);
            }
            for(int id=0;id<trees.Count;id++){
                if(id>=5&&id<=8)continue;
                var set=trees[id];
                var reference=models[set.mature].mesh.vertices;
                Sweep(id,set.mature,true,reference);
                Sweep(id,set.young,false,models[set.young].mesh.vertices);
                foreach(int variant in variants[id])Sweep(id,variant,true,reference);
            }
            var stump=bank.herbs[7];
            BrokenBole(stump.mature,0);BrokenBole(stump.young,1);BrokenBole(stump.distant,2);
            Backdrop(trees);
            bank.models=models.ToArray();
        }
    }
}
