using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class Karst
    {
        internal enum FinishType
        {
            Shale,Flowstone,Scree,Scour,Concrete,Rust,Steel,Copper,Oak,Red,Ochre,
            Salt,Glass,Mica,Wax,Coal,Amber,Guide,Algae,Warning,Tarn,Bedrock,OchreMud,Slip,Pitch,Calcite,Wash,Ironstone,Count
        }
        readonly Material[] finishes=new Material[(int)FinishType.Count];

        // Reuse the loaded valley's Poly Haven textures, including their tangent
        // normals and packed HDRP masks. Never change a source material.
        void Palette()
        {
            var maps=new Dictionary<string,Material>(System.StringComparer.OrdinalIgnoreCase);
            foreach(var m in Resources.FindObjectsOfTypeAll<Material>()){
                if(!m||!m.HasProperty("_BaseColorMap"))continue;
                var map=m.GetTexture("_BaseColorMap");
                if(!map||maps.ContainsKey(map.name)||!m.HasProperty("_NormalMap"))continue;
                maps.Add(map.name,m);
            }
            var shader=Shader.Find("HDRP/Lit");
            void Stone(FinishType slot,string map,Color tint,float low,float high,float metal=0,
                       Color glow=default,float relief=1)
            {
                var m=new Material(shader){name="Subsurface / "+slot,hideFlags=HideFlags.DontSave};
                finishes[(int)slot]=m;owned.Add(m);
                if(map!=null&&maps.TryGetValue(map,out var source)){
                    m.SetTexture("_BaseColorMap",source.GetTexture("_BaseColorMap"));
                    m.SetTexture("_NormalMap",source.GetTexture("_NormalMap"));
                    if(source.HasProperty("_MaskMap"))m.SetTexture("_MaskMap",source.GetTexture("_MaskMap"));
                }
                // The three surveys have different reflectances. Convert
                // the display-space tints to linear for albedo correction,
                // and retain the loaded valley material if a scan is absent.
                string family=slot switch{
                    FinishType.Shale or FinishType.Flowstone=>"Ledge",
                    FinishType.Bedrock or FinishType.Scour or FinishType.Calcite or FinishType.Mica=>"Face",
                    FinishType.Scree or FinishType.Ironstone or FinishType.Slip=>"Grit",
                    _=>null
                };
                if(family!=null){
                    var old=m.GetTexture("_BaseColorMap");
                    FaultSurface.Bind(m,family);
                    if(m.GetTexture("_BaseColorMap")!=old){
                        var scale=family=="Ledge"?new Color(3.34f,4.83f,6.24f):
                            family=="Face"?new Color(3.06f,3.13f,2.96f):new Color(2.49f,3.78f,5.49f);
                        tint=(tint.linear*scale).gamma;
                    }
                }
                m.SetColor("_BaseColor",tint);
                m.SetFloat("_NormalScale",relief);
                m.SetFloat("_AORemapMin",family!=null?.13f:.18f);m.SetFloat("_AORemapMax",1f);
                m.SetFloat("_Smoothness",.5f*(low+high));
                m.SetFloat("_SmoothnessRemapMin",low);m.SetFloat("_SmoothnessRemapMax",high);
                m.SetFloat("_Metallic",metal);m.SetFloat("_MetallicRemapMin",metal);
                m.SetFloat("_MetallicRemapMax",Min(1,metal+.14f));
                if(glow.maxColorComponent>0)m.SetColor("_EmissiveColor",glow);
                HDMaterial.ValidateMaterial(m);
            }
            // The shell is dark, iron-rich stone. Only fresh fracture planes
            // expose the lighter calcite underneath the black manganese film.
            Stone(FinishType.Shale,"rock",new Color(.342f,.417f,.501f),.251f,.716f,relief:1.07f);
            Stone(FinishType.Flowstone,"rock",new Color(.428f,.498f,.546f),.36f,.793f,relief:1.17f);
            Stone(FinishType.Bedrock,"rock",new Color(.308f,.367f,.428f),.25f,.706f,relief:1.157f);
            Stone(FinishType.Calcite,"rock",new Color(.617f,.684f,.717f),.48f,.847f,relief:.79f);
            Stone(FinishType.Scree,"gravel",new Color(.502f,.511f,.49f),.32f,.816f,relief:1.18f);
            Stone(FinishType.Scour,"rock",new Color(.171f,.227f,.258f),.39f,.801f,relief:1.16f);
            Stone(FinishType.Ironstone,"rock",new Color(.423f,.318f,.233f),.23f,.673f,relief:1.09f);
            Stone(FinishType.OchreMud,"dirt",new Color(.311f,.273f,.224f),.31f,.84f,relief:1.15f);
            Stone(FinishType.Slip,"gravel",new Color(.316f,.35f,.38f),.74f,.91f,relief:.42f);
            Stone(FinishType.Concrete,"rock",new Color(.476f,.446f,.389f),.36f,.71f,relief:.34f);
            Stone(FinishType.Rust,"rock",new Color(.365f,.186f,.119f),.29f,.74f,.28f,relief:.36f);
            Stone(FinishType.Steel,"metal",new Color(.244f,.253f,.256f),.38f,.69f,.62f);
            Stone(FinishType.Pitch,"rock",new Color(.145f,.151f,.18f),.38f,.79f,.4f,relief:.21f);
            Stone(FinishType.Wash,"rock",new Color(.27f,.2f,.095f),.51f,.73f,relief:.53f);
            Stone(FinishType.Copper,"metal",new Color(.54f,.36f,.211f),.36f,.74f,.67f);
            Stone(FinishType.Oak,"wood",new Color(.298f,.238f,.165f),.41f,.804f,relief:1.77f);
            Stone(FinishType.Red,"rock",new Color(.49f,.1f,.054f),.37f,.72f,.22f,relief:.24f);
            Stone(FinishType.Ochre,"rock",new Color(.95f,.69f,.161f),.43f,.68f,.12f,new Color(.14f,.066f,.006f),.27f);
            Stone(FinishType.Salt,"concrete",new Color(.55f,.51f,.42f),.36f,.64f);
            Stone(FinishType.Glass,"concrete",new Color(.116f,.208f,.211f),.78f,.92f,.19f,new Color(.02f,.045f,.041f),.19f);
            Stone(FinishType.Mica,"rock",new Color(.432f,.461f,.497f),.532f,.85f,.34f,relief:.315f);
            Stone(FinishType.Wax,"concrete",new Color(.655f,.63f,.604f),.49f,.752f,0,new Color(.037f,.038f,.042f),.213f);
            Stone(FinishType.Coal,"concrete",new Color(.116f,.103f,.1f),.38f,.61f);
            Stone(FinishType.Amber,null,Color.white,.42f,.55f,0,new Color(326,115,28));
            Stone(FinishType.Guide,null,Color.white,.32f,.53f,0,new Color(33,108,117));
            Stone(FinishType.Algae,"rock",new Color(.6f,.72f,.65f),.52f,.81f,0,new Color(.13f,.36f,.31f));
            Stone(FinishType.Warning,null,Color.white,.42f,.55f,0,new Color(94,11,3));
            Stone(FinishType.Tarn,null,new Color(.027f,.083f,.095f),.936f,.961f,.18f,new Color(.004f,.019f,.025f));
        }

        // Batches keep a single vertex buffer per segment and draw only its used
        // surfaces. Tubes share tangent normals except at caps and texture seams.
        sealed class Cut
        {
            public readonly List<Vector3> points;
            public readonly List<Vector2> uv;
            readonly bool fixtures;
            public Cut(int capacity=256,bool fixtures=false){
                points=new List<Vector3>(capacity);
                uv=new List<Vector2>(capacity);
                this.fixtures=fixtures;
            }
            public readonly List<int>[] groups=new List<int>[(int)FinishType.Count];
            // Compact the actual faces of each substantial shape into a single
            // static hull per batch. Ignore gravel, loose wires and tiny fittings.
            public readonly List<Vector3> barriers=new List<Vector3>();
            public readonly List<int> faces=new List<int>();
            public void Block(int start,FinishType material=FinishType.Count)
            {
                // Called immediately after a complete, self-contained shape.
                // Its indices are the tail of each material's triangle list.
                int shift=barriers.Count-start;
                for(int i=start;i<points.Count;i++)barriers.Add(points[i]);
                void Copy(List<int> indices){
                    if(indices==null)return;
                    int first=indices.Count;
                    while(first>=3&&indices[first-3]>=start)first-=3;
                    for(int i=first;i<indices.Count;i++)faces.Add(indices[i]+shift);
                }
                if(material==FinishType.Count)foreach(var group in groups)Copy(group);
                else Copy(groups[(int)material]);
            }
            // Cast uploads static geometry immediately. Recycle its staging
            // lists instead of allocating a fresh index buffer for every bed.
            public void Clear(){
                points.Clear();uv.Clear();barriers.Clear();faces.Clear();
                foreach(var indices in groups)indices?.Clear();
            }
            public int Add(Vector3 p,float u,float v)
            {
                int index=points.Count;
                points.Add(p);uv.Add(new Vector2(u,v));return index;
            }
            public void Tri(FinishType k,int a,int b,int c)
            {
                var t=groups[(int)k]??=new List<int>();
                t.Add(a);t.Add(b);t.Add(c);
            }
            public void Quad(FinishType k,int a,int b,int c,int d)
            {
                Tri(k,a,b,c);Tri(k,c,d,a);
            }
            public void Face(FinishType k,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float density=.68f)
            {
                float u=(b-a).magnitude*density,v=(d-a).magnitude*density;
                int i=Add(a,0,0);Add(b,u,0);Add(c,u,v);Add(d,0,v);
                Quad(k,i,i+1,i+2,i+3);
            }
            public void Box(FinishType k,Vector3 p,Vector3 span,Quaternion q=default)
            {
                int start=points.Count;
                if(q.Equals(default(Quaternion)))q=Quaternion.identity;
                var x=q*X*span.x*.5f;var y=q*Y*span.y*.5f;var z=q*Z*span.z*.5f;
                void Slab(Vector3 n,Vector3 a,Vector3 b)
                {
                    var f=p+n;
                    if(k==FinishType.Oak){
                        // Grain along each cut timber. Rotate the corner order
                        // without mirroring its tangent frame or changing winding.
                        if(a.sqrMagnitude<b.sqrMagnitude)(a,b)=(b,-a);
                        float u=Repeat(f.z*.391f+f.y*.778f,1f);
                        float v=Repeat(f.x*.236f-f.y*.307f+f.z*.267f,1f);
                        float end=u+a.magnitude*.86f,edge=v+b.magnitude*2.13f;
                        int t=Add(f-a-b,u,v);Add(f+a-b,end,v);Add(f+a+b,end,edge);Add(f-a+b,u,edge);
                        Quad(k,t,t+1,t+2,t+3);
                    }else Face(k,f-a-b,f+a-b,f+a+b,f-a+b);
                }
                Slab(x,y,z);Slab(-x,z,y);Slab(y,z,x);Slab(-y,x,z);Slab(z,x,y);Slab(-z,y,x);
                // Include the curved outfall ribs. Leave low sleepers and
                // narrow gauge rails on the smooth surveyed walking surface.
                if(fixtures&&(span.y>=.15f||span.z>=.35f&&(
                    span.x>=.1f&&span.y>=.1f||span.x>=.35f&&span.y>=.08f)))Block(start,k);
            }
            public void Beam(FinishType k,Vector3 p,Vector3 end,float w,float h)
            {
                var v=end-p;
                if(v.sqrMagnitude<.000001f)return;
                Box(k,(p+end)*.5f,V(w,h,v.magnitude),
                    Quaternion.LookRotation(v,Abs(v.normalized.y)>.98f?X:Y));
            }
            public void Pipe(FinishType k,Vector3 p,Vector3 end,float r,int sides=9,
                             float r2=-1,bool caps=true)
            {
                var axis=end-p;
                float d=axis.magnitude;if(d<.00001f)return;
                if(r2<0)r2=r;
                int start=points.Count;
                var n=axis/d;
                var u=Vector3.Cross(n,Abs(n.y)>.87f?X:Y).normalized;
                var v=Vector3.Cross(n,u);
                for(int j=0;j<=sides;j++){
                    float a=2*PI*j/sides;
                    var dir=u*Cos(a)+v*Sin(a);
                    int b=Add(p+r*dir,a*r,0);
                    Add(end+r2*dir,a*r,.8f*d);
                    if(j>0)Quad(k,b-2,b,b+1,b-1);
                }
                void Cap(Vector3 c,Vector3 second,float radius)
                {
                    int center=Add(c,.5f,.5f);
                    for(int j=0;j<=sides;j++){
                        float a=2*PI*j/sides;
                        int i=Add(c+(Cos(a)*u+Sin(a)*second)*radius,
                            .5f+.48f*Cos(a),.5f+.48f*Sin(a));
                        if(j>0)Tri(k,center,i-1,i);
                    }
                }
                if(caps){Cap(p,-v,r);Cap(end,v,r2);}
                if(fixtures&&Max(r,r2)>=.045f)Block(start,k);
            }
            public void Ring(FinishType k,Vector3 p,Vector3 axis,float r,float thickness,int sides=18)
            {
                var u=Vector3.Cross(axis,Abs(axis.y)>.9f?X:Y).normalized;
                var v=Vector3.Cross(axis.normalized,u);
                var prev=p+r*u;
                for(int j=1;j<=sides;j++){
                    float a=2*PI*j/sides;
                    var next=p+r*(u*Cos(a)+v*Sin(a));
                    Pipe(k,prev,next,thickness,6,-1,false);prev=next;
                }
            }
            // A split slab with a chipped crest and slanted sides. Short chips
            // share one fan; the larger shoulders have a second bevel ring.
            public void Chip(FinishType k,Vector3 p,Vector3 half,float seed,int n=5,float dip=0,bool bevel=false)
            {
                int count=points.Count;
                float a0=seed*4.91f;
                for(int j=0;j<n;j++){
                    float a=a0+j*(2*PI/n)+.117f*Sin(j*17+seed);
                    float qi=.89f+.18f*Sin(31.14f*j+a0*5.22f);
                    float x=half.x*qi*Cos(a);
                    float z=-half.z*qi*Sin(a);
                    float h=z*dip+.18f*half.y*Cos(a0*2+j*47.13f);
                    var pos=p+V(x,h-half.y*.72f,z);
                    Add(pos,pos.x*.49f+seed,pos.z*.49f);
                    if(!bevel)continue;
                    float r=.75f+.16f*Sin(51*j+a0);
                    var lip=p+V(x*r,h+half.y*(.68f+.18f*Cos(5*a)),z*r);
                    Add(lip,lip.x*.61f+seed+.43f*half.y,lip.z*.49f-.27f*half.y);
                }
                // Separate the upper plane from the vertical fracture. A
                // ground-plane unwrap on both produces long streaks on tall
                // mica shards, especially when grazing them with the torch.
                int d=bevel?2:1;
                int top=Add(p+Y*half.y,p.x*.49f+seed,p.z*.49f);
                int seam=points.Count;
                float distance=0;
                for(int i=0;i<n;i++){
                    int b=count+i*d,b2=i+1<n?b+d:count;
                    if(bevel){
                        var lip=points[b+1];
                        var foot=points[b];
                        uv[b]=new Vector2(distance+seed,foot.y*.45f);
                        uv[b+1]=new Vector2(distance+seed,lip.y*.45f);
                        int next=i+1<n?b2:seam+n;
                        Quad(k,b,next,next+1,b+1);
                        distance+=(points[b2]-foot).magnitude*.472f;
                        int crest=Add(lip,lip.x*.49f+seed,lip.z*.49f);
                        Tri(k,crest,i+1<n?crest+1:seam,top);
                    }else Tri(k,b,b2,top);
                    if(i>0&&i<n-1)Tri(k,count,b2,b);
                }
                if(bevel){
                    Add(points[count],distance+seed,points[count].y*.45f);
                    Add(points[count+1],distance+seed,points[count+1].y*.45f);
                }
                if(fixtures&&half.y>=.13f)Block(count,k);
            }

            // Soft forms reserved for organic tissues and rounded concretions.
            public void Nodule(FinishType k,Vector3 p,Vector3 extent,float seed,int n=7,
                              float roughness=.21f,int courses=5)
            {
                int start=points.Count;
                float lean=roughness*Sin(seed*4.19f);
                for(int j=0;j<=courses;j++){
                    float h=j/(float)courses;
                    float r=Sin(PI*h);
                    float y=-Cos(PI*h);
                    for(int i=0;i<=n;i++){
                        float a=i*2*PI/n;
                        float wobble=1+roughness*(Sin(seed+a*3+h)+.51f*Sin(seed*1.3f-a*5+j*3.24f));
                        float q=Max(.018f,r)*wobble;
                        var local=V(q*Cos(a)+lean*y,y+.37f*lean*q*Sin(a*4+seed),-q*Sin(a));
                        int b=Add(p+Vector3.Scale(local,extent),a*extent.x*.52f,h*extent.y*1.24f);
                        if(i>0&&j>0)Quad(k,b-n-2,b-n-1,b,b-1);
                    }
                }
                int top=start+courses*(n+1);
                for(int i=2;i<n;i++){
                    Tri(k,start,start+i,start+i-1);
                    Tri(k,top,top+i-1,top+i);
                }
                if(fixtures&&extent.y>=.12f)Block(start,k);
            }
        }

        Mesh Upload(Cut cut,string name,bool dynamic,out Material[] materials)
        {
            var geo=new Mesh{name=name,hideFlags=HideFlags.DontSave};
            owned.Add(geo);
            if(dynamic)geo.MarkDynamic();
            if(cut.points.Count>65534)geo.indexFormat=IndexFormat.UInt32;
            geo.SetVertices(cut.points);geo.SetUVs(0,cut.uv);
            var mats=new List<Material>();
            for(int i=0;i<cut.groups.Length;i++)if(cut.groups[i]?.Count>0)mats.Add(finishes[i]);
            geo.subMeshCount=mats.Count;
            int sub=0;
            foreach(var tri in cut.groups)if(tri?.Count>0)geo.SetTriangles(tri,sub++,false);
            materials=mats.ToArray();
            geo.RecalculateBounds();
            return geo;
        }

        // Surfaces that carry gameplay collision still build immediately.
        MeshRenderer Cast(Transform group,Cut cut,string name,bool solid=false,
                          bool shadow=true,bool dynamic=false)
        {
            var geo=Upload(cut,name,dynamic,out var materials);
            geo.RecalculateNormals();
            geo.RecalculateTangents();
            return Attach(group,geo,materials,solid,shadow,dynamic);
        }

        // Keep the mesh offscreen until all native upload steps are done.
        System.Collections.IEnumerable Bake(Transform group,Cut cut,string name,float band=float.NaN)
        {
            if(cut.faces.Count>0){
                // A host's art may be culled while a distant guest is still
                // walking here. Keep collision independent of draw distance.
                var mesh=new Mesh{name=name+" / collision",hideFlags=HideFlags.DontSave};
                owned.Add(mesh);
                if(cut.barriers.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(cut.barriers);
                mesh.SetTriangles(cut.faces,0);
                yield return null;
                physical[group].gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
            }
            yield return null;
            var geo=Upload(cut,name,false,out var materials);
            yield return null;
            geo.RecalculateNormals();
            yield return null;
            geo.RecalculateTangents();
            yield return null;
            var draw=Attach(group,geo,materials,false,true,false);
            if(!float.IsNaN(band))beds.Add((draw,band));
        }

        MeshRenderer Attach(Transform group,Mesh geo,Material[] materials,bool solid,bool shadow,bool dynamic)
        {
            var obj=Child(group,geo.name).gameObject;
            obj.AddComponent<MeshFilter>().sharedMesh=geo;
            var rd=obj.AddComponent<MeshRenderer>();rd.sharedMaterials=materials;
            rd.shadowCastingMode=shadow?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;
            rd.motionVectorGenerationMode=MotionVectorGenerationMode.Camera;
            rd.lightProbeUsage=LightProbeUsage.Off;
            if(solid)obj.AddComponent<MeshCollider>().sharedMesh=geo;
            if(!dynamic&&!solid)geo.UploadMeshData(true);
            return rd;
        }
        void Stop(Transform root,Vector3 centre,Vector3 span)
        {
            if(physical.TryGetValue(root,out var persistent))root=persistent;
            var box=root.gameObject.AddComponent<BoxCollider>();box.center=centre;box.size=span;
        }
    }
}
