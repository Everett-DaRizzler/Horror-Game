using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace Alder
{
    /// <summary>
    /// Fit the occupied rooms of the equipped valley after CedarParlors and ShedStories.
    /// The original street and ridge LODs, hinges, physics and slots for clues are retained.
    /// Only the near mesh changes. Recipes share geometry between addresses and preserve
    /// each renderer’s existing palette for the parts of the furniture that are retained.
    /// </summary>
    public sealed partial class HouseWares
    {
        sealed class Pattern
        {
            public Mesh mesh;
            public Material[] materials;
            public int[] sourceSlots;
        }
        readonly Dictionary<(Mesh,int),Pattern> library=new Dictionary<(Mesh,int),Pattern>();
        readonly Dictionary<string,Material> swatches=new Dictionary<string,Material>();
        int instances;
        long vertices,faces;
        readonly Material oak=M("8b6746","wood",.31f), walnut=M("52372b","wood",.342f),
            iron=M("333737","metal",.42f,.41f), brass=M("b48954","metal",.483f,.62f),
            steel=M("a5a9a6","metal",.613f,.67f), bone=M("d3cdb9","plain",.474f),
            carbon=M("20211e","plain",.241f), chalk=M("d9c69f","plain",.183f),
            clay=M("90442f","paint",.385f), reed=M("727043","paint",.259f),
            spruce=M("385651","paint",.424f), slate=M("384652","plain",.31f);

        Material Swatch(string label,string hex)
        {
            if(swatches.TryGetValue(label,out var m))return m;
            m=new Material(M("cfbea3","plain",.251f)){name=label};
            m.SetColor("_BaseColor",C(hex));
            Save(m);swatches.Add(label,m);
            return m;
        }
        Material Cloth(string kind,string color)=>Swatch("House textile / "+kind+" / "+color,color);
        Material Print(int i)=>Swatch("House print / "+(1+i%6),"ffffff");
        Material Linen=>Cloth("linen","e1d6be");
        Material Towelling=>Cloth("wool","ded4ba");
        Material Duck(int n)=>Cloth("duck",new[]{"3e4d5a","6b3932","53604b","694d3c","3b5754","4a4140"}[n%6]);
        Material Quilt(int n)=>Cloth("quilt",new[]{"977e58","985a45","587573","776040","777951","656477"}[n%6]);
        Material Waffle(int n)=>Cloth("dish",new[]{"b98570","c2b395","7c9795","8b9483"}[n%4]);

        public static void Build(Transform root)
        {
            if(!root || Application.isPlaying)throw new InvalidOperationException("Fit an equipped valley in Edit mode.");
            var work=new HouseWares();
            var extras=Object.FindObjectsByType<LODGroup>()
                .Where(g=>g.gameObject.scene==root.gameObject.scene&&
                    (g.name.EndsWith(" / keepsakes / near",StringComparison.Ordinal)||
                     g.name.EndsWith(" / domestic details / near",StringComparison.Ordinal)||
                     g.name.EndsWith(" / workshop fittings / near",StringComparison.Ordinal)))
                .ToDictionary(g=>g.name);
            var sites=Object.FindObjectsByType<AccessPoint>()
                .Where(a=>a.gameObject.scene==root.gameObject.scene).OrderBy(a=>a.label,StringComparer.Ordinal);
            int homes=0,sheds=0;
            foreach(var point in sites){
                if(point.kind==AccessPoint.Kind.Lamp&&point.label.EndsWith(" sitting room",StringComparison.Ordinal)){
                    int n=(int.Parse(point.label.Split(' ')[0])-105)/2;
                    var home=point.transform.parent;
                    work.House(home,n,home.InverseTransformPoint(point.fixture.transform.position).y+.015f);
                    if(extras.TryGetValue(point.label+" / keepsakes / near",out var group)){
                        var sofa=home.Cast<Transform>().Single(t=>t.name=="Sitting room / sewn armrests and reading table");
                        work.Fit(group.transform,n,index=>work.Keepsakes(index,sofa));
                    }
                    string address=point.label.Substring(0,point.label.Length-" sitting room".Length);
                    if(extras.TryGetValue(address+" / domestic details / near",out var detail)){
                        int side=home.InverseTransformPoint(point.fixture.transform.position).x>0?1:-1;
                        work.Fit(detail.transform,n,index=>{
                            work.WallTowel(index,side);
                            work.SillPots(home,point,index,side);
                        });
                    }
                    homes++;
                }
                else if(point.kind==AccessPoint.Kind.Door&&point.label.EndsWith(" Cedar Avenue shed",StringComparison.Ordinal)){
                    if(extras.TryGetValue(point.label+" / workshop fittings / near",out var fittings))
                        work.Fit(fittings.transform,sheds%4,work.WorkshopFittings);
                    work.Fit(point.transform.parent.parent,sheds++%4,work.Bench);
                }
            }
            if(homes!=41||sheds!=16)throw new InvalidOperationException("Incomplete house register.");
            Builder.Status($"Domestic fittings • {homes} houses, {sheds} sheds, {work.instances} high LOD swaps, "+
                $"{work.library.Count} shared prototypes, {work.vertices} vertices and {work.faces} faces in bank.");
        }

        void House(Transform home,int n,float ceiling)
        {
            if(n<0||n>40)throw new InvalidOperationException("Unknown address on "+home.name);
            int count=0;
            foreach(Transform t in home){
                switch(t.name){
                    case "Bedroom / spindle bed and patchwork":Fit(t,(n+n/6)%6,Bed);break;
                    case "Bedroom / linen press":Fit(t,(n+n/5)%4,Dresser);break;
                    case "Sitting room / sewn armrests and reading table":Fit(t,n%6,Sofa);break;
                    case "Sitting room / fireside chair":Fit(t,(n+n/3)%3,Fireside);break;
                    case "Sitting room / walnut record console":Fit(t,(n/2+n)%4,Records);break;
                    case "Kitchen / sink, cooker and refrigerator":Fit(t,(n+n/4)%5,Cooker);break;
                    case "Breakfast / turned chairs and places":Fit(t,(n/3+n)%5,Breakfast);break;
                    case "Washroom / cast tub and riser":Fit(t,(n/5+n)%4,Bath);break;
                    case "Washroom / cistern and bowl":Fit(t,n%2,Toilet);break;
                    case "Washroom / porcelain and wall glass":Fit(t,(n/6+n)%4,Basin);break;
                    case "Laundry / enamel pair":
                        int key=RoundToInt(ceiling*100)*3+n%3;
                        Fit(t,key,k=>Washers(k%3,(k/3)*.01f));break;
                    case "Laundry / folded linen":Fit(t,(n+n/4)%3,LinenRack);break;
                    case "Study / correspondence and spindles":Fit(t,n%4,Study);break;
                    default:continue;
                }
                count++;
            }
            if(count!=(n<24?13:8))throw new InvalidOperationException("Missing furniture at "+(105+n*2)+" / "+count);
        }

        void Fit(Transform t,int n,Action<int> draw)
        {
            var group=t.GetComponent<LODGroup>();
            if(!group)throw new InvalidOperationException("Missing LOD group on "+t.name);
            var rd=group.GetLODs()[0].renderers.Single();
            var f=rd.GetComponent<MeshFilter>();
            var original=f.sharedMesh;
            var materials=rd.sharedMaterials;
            if(!original.isReadable||original.subMeshCount!=materials.Length||
               original.name.Contains(" • fitted "))throw new InvalidOperationException("Expected unmodified near mesh on "+t.name);
            var key=(original,n);
            if(!library.TryGetValue(key,out var recipe)){
                Begin(original,materials);
                draw(n);
                recipe=Finish(original.name+" • fitted "+(n+1));
                library.Add(key,recipe);
            }
            var slots=new Material[recipe.materials.Length];
            for(int i=0;i<slots.Length;i++){
                int index=recipe.sourceSlots[i];
                slots[i]=index<0?recipe.materials[i]:materials[index];
            }
            f.sharedMesh=recipe.mesh;rd.sharedMaterials=slots;
            group.RecalculateBounds();
            instances++;
        }

        // A room's existing detail can contain different materials in adjacent faces.
        // Remove only complete disused islands, then compact their vertices at the end.
        readonly List<Vector3> verts=new List<Vector3>();
        readonly List<Vector2> map=new List<Vector2>();
        readonly List<List<int>> indices=new List<List<int>>();
        readonly List<Material> slots=new List<Material>();
        readonly List<(int,int)> welds=new List<(int,int)>();
        readonly List<(int,int)> poles=new List<(int,int)>();
        readonly Stack<Matrix4x4> frames=new Stack<Matrix4x4>();
        Matrix4x4 frame;
        int sourceCount;
        void Begin(Mesh original,Material[] materials)
        {
            frame=Matrix4x4.identity;
            verts.Clear();map.Clear();indices.Clear();slots.Clear();welds.Clear();poles.Clear();
            original.GetVertices(verts);original.GetUVs(0,map);
            if(map.Count!=verts.Count)throw new InvalidOperationException("Missing UVs on "+original.name);
            slots.AddRange(materials);sourceCount=slots.Count;
            for(int i=0;i<sourceCount;i++)indices.Add(new List<int>(original.GetTriangles(i)));
        }
        void Remove(Func<string,Vector3,bool> take)
        {
            for(int j=0;j<sourceCount;j++){
                var triangles=indices[j];int dst=0;string key=slots[j].name;
                for(int i=0;i<triangles.Count;i+=3){
                    int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                    if(take(key,(verts[a]+verts[b]+verts[c])/3))continue;
                    triangles[dst++]=a;triangles[dst++]=b;triangles[dst++]=c;
                }
                triangles.RemoveRange(dst,triangles.Count-dst);
            }
        }
        Pattern Finish(string label)
        {
            if(frames.Count!=0)throw new InvalidOperationException("Unclosed detail transform for "+label);
            var remap=new int[verts.Count];
            foreach(var tri in indices)foreach(int index in tri)remap[index]=1;
            int count=0;
            for(int i=0;i<remap.Length;i++){
                if(remap[i]==0){remap[i]=-1;continue;}
                verts[count]=verts[i];map[count]=map[i];remap[i]=count++;
            }
            verts.RemoveRange(count,verts.Count-count);map.RemoveRange(count,map.Count-count);
            var mesh=new Mesh{name=label,indexFormat=count>65530?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.SetVertices(verts);mesh.SetUVs(0,map);
            var used=new List<Material>();var keys=new List<int>();
            mesh.subMeshCount=indices.Count(row=>row.Count>0);
            for(int j=0;j<indices.Count;j++){
                var tri=indices[j];if(tri.Count==0)continue;
                for(int i=0;i<tri.Count;i++)tri[i]=remap[tri[i]];
                mesh.SetTriangles(tri,used.Count,false);
                used.Add(slots[j]);keys.Add(j<sourceCount?j:-1);
                faces+=tri.Count/3;
            }
            vertices+=count;
            mesh.RecalculateBounds();mesh.RecalculateNormals();
            if(welds.Count>0||poles.Count>0){
                var normals=mesh.normals;
                foreach(var seam in welds){
                    int a=remap[seam.Item1],b=remap[seam.Item2];
                    if(a>=0&&b>=0)normals[a]=normals[b]=(normals[a]+normals[b]).normalized;
                }
                foreach(var (start,length) in poles){
                    var n=Vector3.zero;
                    for(int i=start;i<start+length;i++)if(remap[i]>=0)n+=normals[remap[i]];
                    if(n.sqrMagnitude<.00001f)continue;
                    n.Normalize();
                    for(int i=start;i<start+length;i++)if(remap[i]>=0)normals[remap[i]]=n;
                }
                mesh.normals=normals;
            }
            mesh.RecalculateTangents();Save(mesh);
            return new Pattern{mesh=mesh,materials=used.ToArray(),sourceSlots=keys.ToArray()};
        }
        List<int> Faces(Material m)
        {
            int j=slots.IndexOf(m);
            if(j<0){
                j=slots.Count;slots.Add(m);indices.Add(new List<int>());
            }
            return indices[j];
        }
        void At(Vector3 offset,Vector3 rotation=default)
        {
            frames.Push(frame);frame*=Matrix4x4.TRS(offset,Quaternion.Euler(rotation),Vector3.one);
        }
        void Back()=>frame=frames.Pop();
        int Point(Vector3 p,float u,float v)
        {
            if(float.IsNaN(p.sqrMagnitude)||float.IsInfinity(p.sqrMagnitude))
                throw new InvalidOperationException("Invalid fitted vertex at "+p);
            verts.Add(frame.MultiplyPoint3x4(p));map.Add(new Vector2(u,v));return verts.Count-1;
        }
        void Face(List<int> tri,int a,int b,int c)
        {
            var cross=Vector3.Cross(verts[b]-verts[a],verts[c]-verts[a]);
            if(cross.sqrMagnitude<1e-19f)return;
            tri.Add(a);tri.Add(b);tri.Add(c);
        }
        void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Material m,float w=0,float h=0)
        {
            if(w==0)w=Vector3.Distance(a,b);
            if(h==0)h=Vector3.Distance(a,d);
            int ia=Point(a,0,0),ib=Point(b,w,0),ic=Point(c,w,h),id=Point(d,0,h);
            var f=Faces(m);Face(f,ia,ib,ic);Face(f,ia,ic,id);
        }

        // Continuous UVs in metres and a shared normal between adjacent sample rows.
        void Grid(Material m,int nx,int ny,Func<float,float,Vector3> sample,float w,float h,
            bool wrap=false,Func<int,int,Material> stripe=null, bool reverse=false,
            Func<float,float,Vector3,Vector2> uv=null)
        {
            int s=verts.Count,step=nx+1;var set=Faces(m);
            for(int j=0;j<=ny;j++){
                for(int i=0;i<=nx;i++){
                    float u=(float)i/nx,v=(float)j/ny;
                    var p=sample(u,v);
                    var q=uv==null?new Vector2(w*u,h*v):uv(u,v,p);
                    Point(p,q.x,q.y);
                }
                if(wrap)welds.Add((s+step*j,s+step*j+nx));
            }
            for(int j=0;j<ny;j++)for(int i=0;i<nx;i++){
                int a=s+step*j+i,b=a+1,c=a+step+1,d=c-1;
                var tri=stripe==null?set:Faces(stripe(i,j));
                if(reverse){Face(tri,a,d,c);Face(tri,a,c,b);}
                else{Face(tri,a,b,c);Face(tri,a,c,d);}
            }
        }
    }
}
