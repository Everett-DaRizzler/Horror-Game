using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static Alder.Builder;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    public static partial class Landscape
    {
        public enum Bed { Forest, Gravel, Paved, Highway, Lane, Spine }
        public sealed class Way
        {
            public string name;
            public List<Vector3> points;
            public float width;
            public Bed bed;
            public bool RemoveOld;
        }

        struct Edge
        {
            public Vector3 p, d;
            public float inverse, width;
            public Bed bed;
        }

        public static List<Way> Ways {get; private set;}
        static Dictionary<Vector2Int,List<Edge>> grades;
        static void Register(string name, List<Vector3> points, float width, Bed bed, bool remove=true)
        {
            Ways.Add(new Way {name=name, points=points, width=width,bed=bed, RemoveOld=remove});
            for(int i=1;i<points.Count;i++) {
                Vector3 p=points[i-1],d=points[i]-p;
                float length=d.x*d.x+d.z*d.z;
                if(length<.0001f) continue;
                var edge=new Edge{p=p,d=d,inverse=1/length,width=width,bed=bed};
                // A full-cell overlap includes the soft outer cut, even at acute corners.
                float spread=width+32;
                var min=Cell(Min(p.x,p.x+d.x)-spread,Min(p.z,p.z+d.z)-spread);
                var max=Cell(Max(p.x,p.x+d.x)+spread,Max(p.z,p.z+d.z)+spread);
                for(int x=min.x;x<=max.x;x++) for(int z=min.y;z<=max.y;z++){
                    var id=new Vector2Int(x,z);
                    if(!grades.TryGetValue(id,out var list)) grades[id]=list=new List<Edge>();
                    list.Add(edge);
                }
            }
        }

        public static void Prepare(Transform unused=null)
        {
            inv=Array.ConvertAll(headings,a=>Quaternion.Euler(0,-a,0));
            Ways=new List<Way>();grades=new Dictionary<Vector2Int,List<Edge>>();
            // Preserve the authored centreline, including every bend and the exact deck landings.
            var valley=GameObject.Find("Alder Valley");
            if(!valley)throw new InvalidOperationException("Load the equipped valley before grading.");
            var mf=valley.GetComponentsInChildren<MeshFilter>(true);
            void Read(string name,float half,Bed bed)
            {
                var m=mf.First(f=>f.name==name);
                var v=m.sharedMesh.vertices;
                if(v.Length%12!=0)throw new InvalidOperationException("Unrecognised trace "+name);
                var path=new List<Vector3>{(v[0]+v[3])*.5f};
                for(int n=0;n<v.Length;n+=12)path.Add((v[n+1]+v[n+2])*.5f);
                if(name=="Hall drive"){
                    // The first 42 metres coincide with the existing residential block.
                    path.RemoveAll(p=>p.x> -73);
                    path.Insert(0,V(-72,.025f,-77));
                    for(int n=1;n<path.Count&&path[n].x> -82;n++){
                        var p=path[n];p.z=Lerp(-77,p.z,S(-73,-82,p.x));p.y=Max(p.y,.023f);path[n]=p;
                    }
                    path.RemoveAll(p=>p.x< -166);
                    path.Add(V(-166.30f,10.979f,-130.66f));
                    for(int n=path.Count-1;n>=0&&path[n].x< -151;n--){
                        var p=path[n];p.y=Lerp(p.y,10.979f,S(-151,-165.23f,p.x));path[n]=p;
                    }
                }
                if(name=="Hemlock trail"){
                    // Meet the centre of the two timber treads instead of catching the outside post.
                    for(int n=path.Count-1;n>=0;n--){
                        var q=Loc(5,path[n].x,path[n].z);
                        if(q.z< -16)break;
                        q.x=Lerp(q.x,1.859f,S(-16,-7,q.z));q.y=-.302f;
                        if(q.z> -4.5f)path.RemoveAt(n);else path[n]=World(5,q);
                    }
                    path.Add(World(5,V(1.859f,-.298f,-4.254f)));
                }
                FairProfile(name,path);
                Register(name,path,half,bed);
            }
            Read("Hall drive",2.8f,Bed.Gravel);
            Read("Fern Creek approach",1.18f,Bed.Forest);
            Read("Hemlock trail",1.05f,Bed.Forest);
            Read("Logging spur",3.2f,Bed.Gravel);
            Read("North Spur access",2.16f,Bed.Gravel);
            Read("Pump service trail",1.42f,Bed.Gravel);
            Read("Forest service road",3.85f,Bed.Paved);
            Read("South approach",3.85f,Bed.Paved);

            // Flow into the bridge abutments, never carve a road through the river bed.
            foreach(var span in new[]{(-534,170),(270,715)}) {
                var path=new List<Vector3>();
                for(int z=span.Item1;z<=span.Item2;z++)
                    path.Add(V(MainX(z),MainY(z),z));
                Register(span.Item1<0?"Route 6 south":"Route 6 north",path,4.5f,Bed.Highway,false);
            }
            for(int side=-1;side<=1;side+=2){
                for(int j=-3;j<=3;j++){
                    float z=46*j+15;
                    float x=j==-2||j==-1?4.5f:29.5f;
                    Register("Cedar "+side+" cross "+j,new List<Vector3>{V(x*side,.025f,z),V(74.5f*side,.025f,z)},2.5f,Bed.Lane,false);
                }
                foreach (int xx in new[]{32,72}) Register("Cedar "+side+" return "+xx,
                    new List<Vector3>{V(xx*side,.021f,-125.5f),V(xx*side,.021f,155.5f)},2.5f,Bed.Spine,false);
            }

            var ranger=new List<Vector3>();
            for (int i=-22;i<=50;i++)ranger.Add(World(9,V(RangerX(i),0,i)));
            Register("Ranger bend",ranger,3.72f,Bed.Paved,false);
        }

        public static float MainX(float z) => 20*S(310,430,z)-98*S(430,618,z)+76*S(-115,-290,z)
            +37*S(615,715,z)-29*S(-425,-535,z);
        public static float MainY(float z)=> 8.6f*S(-393,-552,z) + 9.5f*S(620,730,z);

        // Signed metres from the nearest road edge. Grade and mesh use the same curves.
        public static float RoadMargin(float x,float z,out float level,out Bed kind)
        {
            if(grades==null)Prepare();
            level=0;kind=Bed.Forest;float best=50;
            if(!grades.TryGetValue(Cell(x,z),out var list))return best;
            foreach(var e in list){
                float dx=x-e.p.x,dz=z-e.p.z;
                float t=Clamp01((e.d.x*dx+e.d.z*dz)*e.inverse);
                dx-=t*e.d.x;dz-=t*e.d.z;
                float rad=best+e.width,d2=dx*dx+dz*dz;
                if(rad<=0||d2>=rad*rad)continue;
                best=Sqrt(d2)-e.width;
                level=e.p.y+t*e.d.y;kind=e.bed;
            }
            return best;
        }
        public static float Ground(float x,float z)
        {
            float d=RoadMargin(x,z,out var y,out var bed);
            return Graded(x,z,d,y,bed);
        }
        static float Graded(float x,float z,float d,float y,Bed bed)
        {
            float h=Natural(x,z);
            if(d>=32)return SeatSites(x,z,h);
            float delta=h-y;
            float falloff=Clamp(8+Abs(delta)*1.08f,8,30);
            float near=bed==Bed.Lane||bed==Bed.Spine?.078f:.094f;
            float noise=N(x*.24f+17,z*.23f);
            float depth=near+.018f*(noise-.5f);
            // Soft, slightly scalloped shoulders and a shallow drainage channel beyond.
            float cut=S(1.3f,falloff,d+S(.95f,6,d)*(noise-.5f)*1.7f);
            float ditch=bed==Bed.Highway||bed==Bed.Paved?.20f*S(1.3f,2.9f,d)*S(5.4f,3.1f,d):0;
            if(bed==Bed.Highway&&Abs(z-220)<61)cut=Max(cut,S(48,43,Abs(z-220)));
            float graded=Lerp(y-depth,h,cut)-ditch;
            return SeatSites(x,z,BlendJunction(x,z,graded,d,bed,h));
        }

        public static void Grade(Transform destination)
        {
            Prepare(); Kit.parent=destination;
            foreach(var old in GameObject.Find("Alder Valley").GetComponentsInChildren<MeshFilter>()){
                string key=old.name;
                if(key.StartsWith("Valley floor ")||key=="Approaches"||key.StartsWith("Side street ")||key=="Cedar Avenue · return"||Ways.Exists(r=>r.RemoveOld&&key==r.name))
                    old.gameObject.SetActive(false);
            }
            var land=BanksBuilder.Layered("Slope • needle beds, loam, aggregate and shale",
                M("404b34","grass",.39f),M("625141","dirt",.52f),M("6c6559","gravel",.59f),M("555956","rock",.51f));
            var detail=new Dictionary<Vector2Int,int>();
            int Subdiv(int x,int z){
                var cell=new Vector2Int(x,z);
                if(detail.TryGetValue(cell,out int n))return n;
                float cx=x+4,cz=z+4;
                float margin=RoadMargin(cx,cz,out _,out _);
                n=Max(Abs(cx),Abs(cz))>1024?1:2;
                if(margin<6.7f)n=8;
                else if(margin<14||Abs(Abs(cz-River(cx))-45)<15)n=4;
                for(int i=3;i<10;i++) {
                    float d=Max(Abs(cx-origins[i].x),Abs(cz-origins[i].z));
                    if(d<42)n=Max(n,8);else if(d<68)n=Max(n,4);
                }
                detail[cell]=n;
                return n;
            }

            // 8 m blocks stitched to all neighbouring subdivisions. Collinear border
            // samples are shared; no separate high-resolution overlays to fight the ground.
            int total=0,faces=0;
            void Block(int x0,int z0,int span){
                var pts=new List<Vector3>();var tc=new List<Vector2>();var mix=new List<Color32>();
                var indices=new List<int>();var lookup=new Dictionary<Vector2Int,int>();
                int Point(int x2,int z2){
                    var id=new Vector2Int(x2,z2);if(lookup.TryGetValue(id,out int index))return index;
                    float x=x2*.5f,z=z2*.5f;
                    float d=RoadMargin(x,z,out var road,out var bed);
                    float h=Graded(x,z,d,road,bed);
                    float small=N(x*.163f+43,z*.161f),macro=N(x*.033f,z*.033f);
                    float mud=Clamp01(.08f+1.8f*(macro-.44f)+.86f*(small-.47f));
                    float edge=S(4.4f+small*1.6f,.1f,d);
                    float rubble=bed==Bed.Forest?.16f*edge:edge*(.55f+.34f*small);
                    float rock=Clamp01(S(6,16,d)*S(40,73,h)*S(.4f,.8f,macro)*.65f
                        +.47f*S(7,2,Abs(Abs(z-River(x))-45))+.4f*S(2,7,d)*S(9,4,d)*small);
                    mud=Lerp(mud,1,edge);
                    index=pts.Count;lookup[id]=index;
                    pts.Add(V(x,h,z));
                    tc.Add(new Vector2(.289f*x+.063f*z+.09f*small,.289f*z-.063f*x+.13f*macro));
                    mix.Add((Color32)new Color(mud*(1-rubble)*(1-rock),rubble*(1-rock),rock,1));
                    return index;
                }
                void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
                for(int z=z0;z<z0+span;z+=8) for(int x=x0;x<x0+span;x+=8){
                    int n=Subdiv(x,z),step=16/n;
                    int left=Subdiv(x-8,z),right=Subdiv(x+8,z),back=Subdiv(x,z-8),front=Subdiv(x,z+8);
                    for(int j=0;j<n;j++) for(int i=0;i<n;i++) {
                        int u=2*x+i*step,v=2*z+j*step;
                        int a=Point(u,v),b=Point(u,v+step),c=Point(u+step,v+step),e=Point(u+step,v);
                        int l=i==0?left:n,f=j==n-1?front:n,r=i==n-1?right:n,k=j==0?back:n;
                        if(Max(Max(l,f),Max(r,k))<=n){
                            if(Abs(pts[a].y-pts[c].y)<Abs(pts[b].y-pts[e].y)){Tri(a,b,c);Tri(a,c,e);}
                            else{Tri(a,b,e);Tri(e,b,c);}
                            continue;
                        }
                        int center=Point(u+step/2,v+step/2);
                        void Side(int start,int end,int count,int xo,int zo,int dx,int dz){
                            for(int t=1;t<count;t++){
                                int next=Point(xo+t*dx/count,zo+t*dz/count);Tri(center,start,next);start=next;
                            }
                            Tri(center,start,end);
                        }
                        Side(a,b,l/n,u,v,0,step);Side(b,c,f/n,u,v+step,step,0);
                        Side(c,e,r/n,u+step,v+step,0,-step);Side(e,a,k/n,u+step,v,-step,0);
                    }
                }
                var mesh=new Mesh{name="Watershed "+x0+" / "+z0,indexFormat=pts.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.SetVertices(pts);mesh.SetUVs(0,tc);mesh.SetColors(mix);mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();Save(mesh);
                var go=new GameObject(mesh.name);
                go.transform.SetParent(destination,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=land;
                go.AddComponent<MeshCollider>().sharedMesh=mesh;
                total+=pts.Count;faces+=indices.Count/3;
            }
            for(int z=-2048;z<2048;z+=512)for(int x=-2048;x<2048;x+=512){
                if(x>=-1024&&x<1024&&z>=-1024&&z<1024){
                    for(int i=0;i<2;i++)for(int j=0;j<2;j++)Block(x+i*256,z+j*256,256);
                }else Block(x,z,512);
            }
            Status("Watershed: "+total+" vertices / "+faces+" triangles in 112 joined tiles.");
        }
    }
}