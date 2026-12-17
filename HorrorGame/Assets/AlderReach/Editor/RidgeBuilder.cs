using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.RidgeCourse;
using static Alder.Kit;
using Object = UnityEngine.Object;

namespace Alder
{
    // Editor bake, called after grading the watershed. The outer chain is
    // independent of turn order for trees, wet weather or player equipment.
    public sealed partial class RidgeBuilder
    {
        const int Segment = 120;
        Transform root;
        RidgeCourse course;
        int samplesFromGrade, vertices, faces, boulders, pines, falls;
        Material near, far, fir, spruce, fern, runoff;
        readonly MeshCollider[,] tiles = new MeshCollider[8,8];

        public static void Build(Transform parent)
        {
            var ridge = new RidgeBuilder();
            ridge.Assemble(parent);
        }

        static Transform GroupAt(Transform parent,string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            return t;
        }

        float Terrain(float x,float z)
        {
            // Only the surveyed floor is used. A tree or rock above a sample
            // must not lift a whole section of cliff away from its footing.
            int i=FloorToInt(x/512f)+4,j=FloorToInt(z/512f)+4;
            var tile = tiles[i,j];
            if(tile&&tile.Raycast(new Ray(V(x,1110,z),Vector3.down),out var hit,1600))return hit.point.y;
            samplesFromGrade++;
            return Landscape.Ground(x,z);
        }

        void Assemble(Transform parent)
        {
            var timer=System.Diagnostics.Stopwatch.StartNew();
            Physics.SyncTransforms();
            foreach(var t in Object.FindObjectsByType<MeshCollider>()){
                if(!t.name.StartsWith("Watershed ",StringComparison.Ordinal))continue;
                Vector3 p=t.bounds.center;
                int i=FloorToInt(p.x/512)+4,j=FloorToInt(p.z/512)+4;
                if(i>=0&&i<8&&j>=0&&j<8)tiles[i,j]=t;
            }
            for(int i=0;i<8;i++)for(int j=0;j<8;j++)
                if((i==0||i==7||j==0||j==7)&&!tiles[i,j])
                    throw new InvalidOperationException("The graded valley is missing outer surface "+i+" / "+j);
            if(Landscape.Ways==null)Landscape.Prepare();
            course=new RidgeCourse(Terrain,BanksBuilder.River);
            root=GroupAt(parent,"Wildlands  /  basalt scarps and rain forest");
            near=BanksBuilder.Layered("Forewall • iron colonnade, wet runs, moss and talus",
                M("404745","rock",.66f),M("222b2c","rock",.88f),M("536233","grass",.57f),M("5b5549","gravel",.56f));
            far=BanksBuilder.Layered("Ridge • gorges, slates, heather and drift",
                M("625f58","rock",.514f),M("424b4d","rock",.674f),M("505b3b","grass",.47f),M("59574c","gravel",.533f));
            fir=M("b0c6cd","Fir0",.314f);
            spruce=M("aec1ba","Fir1",.37f);
            fern=M("a2b381","fern",.42f);
            FindShrubs();
            var currents=Object.FindObjectsByType<RiverFlow>();
            foreach(var water in currents)if(water.sprayMaterial){runoff=water.sprayMaterial;break;}
            Transform[] quadrants=new Transform[4];
            string[] bearing={"North • hanging benches","East • headwater divide","South • column basalt","West • river gorge"};
            for(int q=0;q<4;q++)quadrants[q]=GroupAt(root,bearing[q]);
            for(int first=0;first<Count;first+=Segment){
                int last=first+Segment;
                var cell=GroupAt(quadrants[first/Side],"Shoulder "+(first/Segment+1).ToString("00"));
                var toe=new Geometry();
                var distance=new Geometry();
                var joints=new Geometry();
                var evergreen=new Geometry();
                var spray=new Geometry();
                Front(toe,first,last);
                Back(distance,first,last);
                Outcrops(joints,spray,first,last);
                CrownBreaks(joints,spray,first,last);
                Treeline(evergreen,first,last);
                Install(toe,cell,"Ridge • basalt footing",near,true,true);
                Install(distance,cell,"Ridge • stepped headwaters",far,false,false);
                Install(joints,cell,"Ridge • split wet pillars",near,true,true);
                Install(evergreen,cell,"Ridge • tree line",fir,false,false,spruce);
                Install(spray,cell,"Ridge • sheltered fronds",fern,false,false,brush);
                if(runoff)Cascades(cell,first,last);
            }
            Grove();
            Builder.Status("Ridgelines • "+(course.Samples-samplesFromGrade)+" measured, "+samplesFromGrade+
                " grade samples, "+Count+" joined sections, minimum stop "+course.MinStop.ToString("F2")+
                " m / "+course.MinSteep.ToString("F1")+"°; "+boulders+" weathered blocks, "+pines+
                " tree silhouettes, "+falls+" runoff shelves, "+vertices+" vertices, "+faces+" triangles, "+timer.ElapsedMilliseconds+" ms.");
        }

        sealed class Geometry
        {
            public readonly List<Vector3> pos=new List<Vector3>();
            public readonly List<Vector2> uv=new List<Vector2>();
            public readonly List<Color32> colors=new List<Color32>();
            public readonly List<int> idx=new List<int>();
            public readonly List<int> second=new List<int>();
            public int Put(Vector3 p,float u,float v,Color32 shade)
            {
                int i=pos.Count;
                pos.Add(p);uv.Add(new Vector2(u,v));colors.Add(shade);
                return i;
            }
            public void Tri(int i,int j,int k)
            {
                idx.Add(i);idx.Add(j);idx.Add(k);
            }
            public void Card(Vector3 a,Vector3 b,Vector3 c,Vector3 d,bool alt=false)
            {
                int n=pos.Count;var w=new Color32(255,255,255,255);
                Put(a,0,0,w);Put(b,1,0,w);Put(c,1,1,w);Put(d,0,1,w);
                var t=alt?second:idx;
                t.Add(n);t.Add(n+2);t.Add(n+1);t.Add(n);t.Add(n+3);t.Add(n+2);
            }
        }
        void Install(Geometry g, Transform cell,string label,Material mat,bool solid,bool shadow,Material alt=null)
        {
            if(g.pos.Count==0)return;
            vertices+=g.pos.Count;faces+=(g.idx.Count+g.second.Count)/3;
            var mesh=new Mesh{name=label};
            if(g.pos.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(g.pos);mesh.SetUVs(0,g.uv);
            if(solid||mat==far)mesh.SetColors(g.colors);
            bool two=g.second.Count>0;
            mesh.subMeshCount=two?2:1;
            mesh.SetTriangles(g.idx,0);
            if(two)mesh.SetTriangles(g.second,1);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            Save(mesh);
            var obj=GroupAt(cell,label).gameObject;
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rend=obj.AddComponent<MeshRenderer>();
            if(two)rend.sharedMaterials=new[]{mat,alt};else rend.sharedMaterial=mat;
            rend.shadowCastingMode=shadow?ShadowCastingMode.On:ShadowCastingMode.Off;
            rend.lightProbeUsage=LightProbeUsage.Off;
            rend.motionVectorGenerationMode=MotionVectorGenerationMode.Camera;
            if(solid)obj.AddComponent<MeshCollider>().sharedMesh=mesh;
        }

        static Color32 Rock(float brine,float cover,float debris)
        {
            float grit=Clamp01(debris),green=Clamp01(cover)*(1-grit);
            float wet=Clamp01(brine)*(1-grit-green);
            return (Color32)new Color(wet,green,grit,1);
        }

        void Front(Geometry g,int from,int to)
        {
            for(int i=from;i<=to;i++){
                var s=course.sections[Wrap(i)];
                float trickle=Band(i,704,203);
                float cut=Band(i,392,101);
                float vee=.24f*Band(i,477,586);
                for(int j=0;j<Rows;j++){
                    var p=course.rim[Wrap(i)*Rows+j];
                    float grain=Hash(Wrap(i),80+j);
                    float shingle=j==0?.82f:j==1?.32f*grain:j==2?.063f:0;
                    float shelf=j<=1?.68f:j==2?.41f:j>7?.89f:(j==4||j==7)?.42f:.18f;
                    float moss=Clamp01((.21f+.95f*cut+.34f*grain)*shelf);
                    float wet=.12f+.82f*Pow(trickle,2)+.26f*grain;
                    var shade=Rock(wet,moss,shingle);
                    float u=i*.59375f+.062f*grain+.074f*s.fault;
                    float v=p.y*.273f+vee+(j<=2?.41f*j:.81f)+(j>7?.395f*(j-7):0);
                    int k=g.Put(p,u,v,shade);
                    if(i==from||j==0)continue;
                    int a=k-Rows-1,b=k-Rows,c=k-1;
                    // Along x goes clockwise. The collidable side faces the player.
                    if((g.pos[a]-p).sqrMagnitude<(g.pos[b]-g.pos[c]).sqrMagnitude){
                        g.Tri(a,b,k);g.Tri(a,k,c);
                    }
                    else {g.Tri(a,b,c);g.Tri(c,b,k);}
                }
            }
        }

        static Color32 Summit(int i,int j)
        {
            float grass=j==6||j==10||j==14||j==19?.04f:.33f+.4f*Band(i,172,181);
            return Rock(.18f+.63f*Band(i,289,j/3),grass,.14f*Hash(Wrap(i),j));
        }

        void Back(Geometry g,int from,int to)
        {
            // Share all fine crest positions and fan every fourth vertex into
            // a coarser section. This also closes the rounded corner sectors.
            for(int i=from;i<=to;i++){
                var p=course.rim[Wrap(i)*Rows+Rows-1];
                g.Put(p,i*.250f,.1f*p.y,Summit(i,0));
            }
            int depth=Ranges-1;
            for(int i=from;i<=to;i+=FarStep){
                for(int j=1;j<Ranges;j++){
                    var p=course.Outer(i,j);
                    int k=g.Put(p,i*.25f,p.y*.112f+j*1.623f,Summit(i,j));
                    if(i==from)continue;
                    if(j==1){
                        int baseIndex=i-from;
                        for(int q=baseIndex-FarStep;q<baseIndex;q++)g.Tri(q,k-depth,q+1);
                        g.Tri(baseIndex,k-depth,k);
                    }else{
                        int a=k-depth-1,b=k-depth,c=k-1;
                        if((g.pos[a]-p).sqrMagnitude<(g.pos[b]-g.pos[c]).sqrMagnitude){
                            g.Tri(a,b,k);g.Tri(a,k,c);
                        }else{
                            g.Tri(a,b,c);g.Tri(c,b,k);
                        }
                    }
                }
            }
        }
    }
}
