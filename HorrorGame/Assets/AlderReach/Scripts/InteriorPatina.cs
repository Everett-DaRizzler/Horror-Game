using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    /// <summary>
    /// A near-field finish on the existing room kits. No network objects, scene-file edits,
    /// colliders, interactions or extra lights. The original renderers own all LOD transitions.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteriorPatina : MonoBehaviour
    {
        const string Sofa = "Sitting room / sewn armrests and reading table / near";
        const string Fireside = "Sitting room / fireside chair / near";
        const string Checkout = "Alder Market | checkout, till and stock";
        const string Fabric = "Valley interiors / ";
        const StringComparison Ord = StringComparison.Ordinal;
        public int Parlors { get; private set; }
        public int Chairs { get; private set; }
        public int Counters { get; private set; }
        public int Walls { get; private set; }
        public int Refitted { get; private set; }
        public int Finishes => finishes.Count;
        public int Changed => originals.Count;

        // These swatches arrive as imported GPU textures. Read/Write is off. Every instance
        // of a given chair or sofa can share both the finished material and the deformed mesh.
        enum Kind { None, Nap, Cable, Board, Sizing, Paper, Curtain, Resin, Piping, Rail, Pillow, Canvas, Linoleum, Wainscot }
        readonly Dictionary<(Material,Kind),Material> finishes = new();
        readonly Dictionary<string,(Texture2D face,Texture2D relief,Texture2D mask)> maps = new();
        readonly Dictionary<MeshRenderer,Material[]> originals = new();
        readonly Dictionary<Mesh,Mesh> shapes = new();
        readonly Dictionary<MeshFilter,Mesh> oldSeats = new();
        readonly Dictionary<int,Mesh> fittings = new();
        readonly List<GameObject> objects = new();
        readonly HashSet<Material> owned = new();
        Material supply;

        void Awake()
        {
            if (!Application.isPlaying) return;
            // A second local view or test station shares the same furniture.
            // Only the owner should rebind materials and restore them on exit.
            foreach (var other in FindObjectsByType<InteriorPatina>())
                if (other != this && other.gameObject.scene == gameObject.scene && other.Changed > 0) return;
            var slots = new List<Material>(48);
            foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
            {
                if (r.gameObject.scene != gameObject.scene) continue;
                string label = r.name;
                bool sofa = label == Sofa, chair = label == Fireside, market = label == Checkout;
                bool near = label.EndsWith(" / near",Ord);
                bool shell = label.StartsWith("Shaped trim and window linen ",Ord)
                    || label.StartsWith("Dwelling ",Ord) && (near || label.EndsWith(" / street",Ord));
                bool home = near && (label.StartsWith("Bedroom /",Ord) || label.StartsWith("Sitting room /",Ord)
                    || label.StartsWith("Breakfast /",Ord) || label.StartsWith("Study /",Ord)
                    || label.StartsWith("Laundry /",Ord) || label.StartsWith("Kitchen /",Ord)
                    || label.Contains(" / domestic details") || label.Contains(" / keepsakes")
                    || label.Contains(" / workshop fittings"));
                if (!home && !shell && !market) continue;
                r.GetSharedMaterials(slots);
                if (sofa || chair)
                {
                    int number = AddressIndex(r.transform);
                    int variant = sofa ? number%6 : (number+number/3)%3;
                    if (sofa) Parlors++;
                    else Chairs++;
                    Repack(r,slots,sofa,variant);
                    if (sofa) Detail(r,variant,slots);
                }
                else if (market) { Counters++; Detail(r,-1,slots); }
                Material[] before = null;
                for (int j=0; j<slots.Count; j++)
                {
                    var source = slots[j];
                    if (!source || source.shader.name!="HDRP/Lit") continue;
                    string id = source.name;
                    var kind = market ? ShopFinish(id) : HouseFinish(id,sofa||chair,shell);
                    if (kind == Kind.None) continue;
                    if (!finishes.TryGetValue((source,kind),out var tuned))
                    {
                        tuned = Dress(source,kind);
                        finishes.Add((source,kind),tuned);
                    }
                    if (kind==Kind.Sizing || kind==Kind.Paper) Walls++;
                    before ??= slots.ToArray();
                    slots[j] = tuned;
                }
                if (before==null) continue;
                originals.Add(r,before);
                r.SetSharedMaterials(slots);
            }
        }

        static Kind HouseFinish(string id,bool seat,bool shell)
        {
            if (!id.StartsWith(Fabric,Ord)) return Kind.None;
            if (id.StartsWith(Fabric+"Limewash ",Ord)) return Kind.Sizing;
            if (id.StartsWith(Fabric+"Sprig ",Ord) || id.StartsWith(Fabric+"Bramble ",Ord)) return Kind.Paper;
            if (id.StartsWith(Fabric+"Damask ",Ord)) return Kind.Curtain;
            if (id.StartsWith(Fabric+"Reed ",Ord)) return Kind.Wainscot;
            if (shell) return Kind.None;
            if (id==Fabric+"Ash 52372B" || id==Fabric+"Ash 8B6746") return Kind.Board;
            if (id==Fabric+"wool DED4BA" || seat && id.StartsWith(Fabric+"dish ",Ord)) return Kind.Cable;
            if (id==Fabric+"linen A58662") return Kind.Piping;
            if (id.StartsWith(Fabric+"duck ",Ord))
            {
                if (!seat) return Kind.Canvas;
                return id.EndsWith("A47947",Ord) || id.EndsWith("976237",Ord) ||
                    id.EndsWith("874E36",Ord) || id.EndsWith("988464",Ord) ||
                    id.EndsWith("976044",Ord) || id.EndsWith("9B7240",Ord) ? Kind.Pillow : Kind.Nap;
            }
            return Kind.None;
        }

        static Kind ShopFinish(string id)
        {
            if (id.StartsWith("plain c0ad85 ",Ord) || id.StartsWith("paint d8c9aa ",Ord)
                || id.StartsWith("paint aa9b7f ",Ord)) return Kind.Resin;
            if (id.StartsWith("wood b7956e ",Ord) || id.StartsWith("wood 9d8165 ",Ord)
                || id.StartsWith("wood d4bb92 ",Ord)) return Kind.Board;
            if (id.StartsWith("metal a48b6c ",Ord) || id.StartsWith("metal c19956 ",Ord)) return Kind.Rail;
            if (id.StartsWith("concrete c5baa2 ",Ord) || id.StartsWith("concrete 53695f ",Ord)) return Kind.Linoleum;
            return Kind.None;
        }

        Material Own(Material m)
        {
            owned.Add(m);
            m.hideFlags=HideFlags.HideAndDontSave;
            return m;
        }
        void Swatch(Material m,string id,float scale,float relief,bool maskOnly=false)
        {
            if (!maps.TryGetValue(id,out var t))
            {
                string p="Patina/"+id;
                t=(Resources.Load<Texture2D>(p),Resources.Load<Texture2D>(p+"N"),Resources.Load<Texture2D>(p+"M"));
                maps.Add(id,t);
            }
            if (!t.face || !t.relief || !t.mask) return;
            if (!maskOnly)
            {
                m.SetTexture("_BaseColorMap",t.face);
                m.SetTextureScale("_BaseColorMap",Vector2.one*scale);
                m.SetTexture("_NormalMap",t.relief);
            }
            m.SetTexture("_MaskMap",t.mask);
            m.SetFloat("_NormalScale",relief);
            m.SetFloat("_SmoothnessRemapMin",0);
            m.SetFloat("_SmoothnessRemapMax",1);
            m.SetFloat("_AORemapMin",0);
            m.SetFloat("_AORemapMax",1);
        }
        Material Dress(Material source,Kind kind)
        {
            // Preserve the source name. The house and weather passes also identify their
            // slots by material name. Individual material references, never the assets, change.
            var m=Own(new Material(source){name=source.name});
            Color tint=source.GetColor("_BaseColor");
            float tone=1;
            switch (kind)
            {
                case Kind.Nap:    Swatch(m,"Chenille",1.25f,.84f); tone=.918f; break;
                case Kind.Pillow: Swatch(m,"Chenille",1.62f,.68f); tone=1.013f; break;
                case Kind.Canvas: Swatch(m,"Chenille",2.31f,.68f); break;
                case Kind.Cable:  Swatch(m,"Knit",2.56f,.81f); tone=.937f; break;
                case Kind.Sizing: Swatch(m,"Sizing",1,.94f); tone=.95f; break;
                case Kind.Paper:  Swatch(m,"Sizing",1,1.17f,true); tone=.81f; break;
                case Kind.Board:
                    bool laminate=source.name.StartsWith("wood ",Ord);
                    Swatch(m,"Wax",laminate ? 1.36f : 1.06f,.88f);
                    tone=laminate ? .684f : .887f;
                    break;
                case Kind.Resin:  Swatch(m,"Ivory",1.12f,1.08f); tone=.989f; break;
                case Kind.Linoleum: Swatch(m,"Ivory",1.13f,.79f); tone=.91f; break;
                case Kind.Rail:   Swatch(m,"Ivory",1.64f,.94f); tone=.918f; break;
                case Kind.Piping: m.SetFloat("_NormalScale",1.32f); tone=.68f; break;
                case Kind.Wainscot:m.SetFloat("_NormalScale",1.57f); tone=.84f; break;
                case Kind.Curtain:m.SetFloat("_NormalScale",1.22f); tone=.834f; break;
            }
            if (kind==Kind.Rail)
            {
                m.SetFloat("_MetallicRemapMin",.53f);
                m.SetFloat("_MetallicRemapMax",.71f);
                m.SetFloat("_SmoothnessRemapMax",1.3f);
            }
            m.SetColor("_BaseColor",new Color(tint.r*tone,tint.g*tone,tint.b*tone,tint.a));
            HDMaterial.ValidateMaterial(m);
            return m;
        }

        static int AddressIndex(Transform t)
        {
            // Same address scheme as HouseWares. The diary is on the 167 table.
            if (t.parent && t.parent.parent)
            {
                string address=t.parent.parent.name;
                int slash=address.LastIndexOf('/');
                if (slash>=0 && int.TryParse(address.Substring(slash+1),out int number) && number>=105)
                    return (number-105)/2;
            }
            return 0;
        }

        // Repack the soft parts only. The generated trim and the cushion receive the
        // same continuous field so that the piping follows the new silhouette.
        void Repack(MeshRenderer r,List<Material> slots,bool sofa,int variant)
        {
            if (r.isPartOfStaticBatch || !r.TryGetComponent<MeshFilter>(out var f)) return;
            Mesh src=f.sharedMesh;
            if (!src || !src.isReadable || slots.Count!=src.subMeshCount) return;
            if (!shapes.TryGetValue(src,out Mesh copy))
            {
                var vertices=src.vertices;
                var normals=src.normals;
                if (normals.Length!=vertices.Length) return;
                var ids=new List<int>();
                bool[] used=new bool[vertices.Length];
                int count=0;
                Vector3 pillowOrigin=sofa ? new Vector3(.66f,.681f,-.452f) :
                    new Vector3(.029f*variant,.681f,-.017f);
                var toPillow=Quaternion.Inverse(sofa ? Quaternion.Euler(-69,9,6-variant*2) :
                    Quaternion.Euler(-67,4,-7+variant*5));
                for (int i=0;i<slots.Count;i++)
                {
                    if (!slots[i]) continue;
                    var kind=HouseFinish(slots[i].name,true,false);
                    if (kind!=Kind.Nap && kind!=Kind.Pillow && kind!=Kind.Piping && kind!=Kind.Cable) continue;
                    src.GetTriangles(ids,i);
                    foreach (int k in ids)
                    {
                        if (used[k]) continue;
                        used[k]=true;
                        Vector3 q=vertices[k];
                        if (q.y<.32f || Abs(q.x)>(sofa?1.12f:.52f) || q.z<(sofa?-1.064f:-.45f)) continue;
                        Vector3 n=normals[k];
                        Vector3 a=Vector3.Cross(n,Abs(n.y)<.86f?Vector3.up:Vector3.right).normalized;
                        Vector3 b=Vector3.Cross(n,a);
                        const float e=.0025f;
                        bool pillow=kind==Kind.Pillow;
                        if (kind==Kind.Piping)
                        {
                            Vector3 local=toPillow*(q-pillowOrigin);
                            pillow=Abs(local.x)<.231f && Abs(local.y)<.059f && Abs(local.z)<.205f;
                        }
                        Vector3 p=Pad(q,sofa,variant,pillow);
                        Vector3 dir=Vector3.Cross(Pad(q+a*e,sofa,variant,pillow)-p,Pad(q+b*e,sofa,variant,pillow)-p);
                        float len=dir.magnitude;
                        if (len>1e-9f) normals[k]=dir/len;
                        vertices[k]=p;
                        count++;
                    }
                }
                if (count==0) return;
                copy=Instantiate(src);
                copy.name=src.name+" / settled fill";
                copy.hideFlags=HideFlags.HideAndDontSave;
                copy.vertices=vertices;
                copy.normals=normals;
                copy.RecalculateTangents();
                copy.RecalculateBounds();
                shapes.Add(src,copy);
            }
            oldSeats.Add(f,src);
            f.sharedMesh=copy;
            Refitted++;
        }

        static float G(float t) => Exp(-t*t);
        static float Ease(float a,float b,float v) => SmoothStep(0,1,InverseLerp(a,b,v));
        static Vector3 Pad(Vector3 q,bool sofa,int variant,bool pillow)
        {
            float phase=variant*.73f;
            float x=q.x, y=q.y, z=q.z+(sofa?.485f:0);
            float side=sofa?Sign(x):1;
            float u=x-(sofa?.443f*side:0);
            float bias=Sin(side*1.09f+phase)*.043f;
            float back=G((z-.121f)/.182f)*Ease(.412f,.645f,y);
            float slump=G((u-bias)/.296f)*G((y-.741f)/.285f);
            float seat=G((y-.511f)/.129f)*G((z+.13f)/.294f);
            float dent=G((u+.064f*side-bias)/.271f);
            float twist=Sin(u*11+phase+y*6+side);
            float pleat=Sin(z*33+x*15+.67f*twist)*G((Abs(u)-.297f)/.126f);
            float crease=Sin(u*31+twist*.94f+phase)*G((z+.077f)/.28f);
            float drop=.027f*seat*dent+.015f*back*slump;
            q.y-=drop+seat*(.0052f*pleat+.0041f*crease);
            q.z+=back*(.052f*slump+.011f*twist+.0064f*Sin(y*36+.84f*twist));
            q.x+=back*(.017f*side+twist*.008f)*slump;
            if (pillow)
            {
                // Relax the two upper corners and draw diagonal folds toward the
                // lower tucked edge. Apply precisely the same movement to the welt.
                Vector3 relaxed=q;
                float a=(x-(sofa?.66f:.029f*variant))/.215f;
                float b=(y-.681f)/.183f;
                float bottom=Ease(.08f,-.82f,b);
                float outer=Ease(.43f,.96f,Abs(a));
                q.x+=.024f*b-.026f*a*bottom+.012f*outer*Sin(9*b+phase);
                q.y+=-.014f*a-.031f*G((a+.12f)/.63f)*Ease(.33f,.88f,b)+.006f*Cos(a*9+phase);
                float valley=G((b-.72f*a+.11f)/.164f);
                float sideFold=G((b+.36f*a-.56f)/.14f);
                q.z+=.035f*valley+.023f*sideFold-.031f*G(a/1.13f)*G(b/.84f)
                    +.016f*outer*Sin(b*12+phase)-.016f*bottom;
                q=Vector3.Lerp(relaxed,q,.60f);
            }
            return q;
        }

        void Detail(MeshRenderer r,int variant,List<Material> slots)
        {
            if (!supply)
            {
                var lit=Shader.Find("HDRP/Lit");
                if (!lit) return;
                supply=Own(new Material(lit){name="Alder Reach / sundries",enableInstancing=true});
                supply.SetColor("_BaseColor",Color.white);
                supply.SetFloat("_DoubleSidedEnable",1);
                supply.SetFloat("_DoubleSidedNormalMode",1);
                supply.SetFloat("_MetallicRemapMin",0);
                supply.SetFloat("_MetallicRemapMax",1);
                Swatch(supply,"Supply",1,.82f);
                HDMaterial.ValidateMaterial(supply);
            }
            if (!fittings.TryGetValue(variant,out Mesh mesh))
            {
                var kit=new Sundries();
                if (variant<0) kit.Till(); else kit.Parlor(variant,r.GetComponent<MeshFilter>()?.sharedMesh,slots);
                mesh=kit.Bake();
                fittings.Add(variant,mesh);
            }
            var obj=new GameObject(variant<0 ? "Market / till roll and writing pot" : "Reading table / sundries")
            {layer=r.gameObject.layer,hideFlags=HideFlags.DontSave};
            objects.Add(obj);
            obj.transform.SetParent(r.transform,false);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rd=obj.AddComponent<MeshRenderer>();
            rd.renderingLayerMask=r.renderingLayerMask;
            rd.sharedMaterial=supply;
            // These accents fade from use at about the room boundary. Use a separate group
            // because the parent LOD arrays and scene bounds also participate in the story.
            var lod=obj.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.127f,new Renderer[]{rd})});
            lod.RecalculateBounds();
        }

        void OnDestroy()
        {
            foreach (var (r,before) in originals)
            {
                if (!r) continue;
                var current=r.sharedMaterials;
                bool changed=false;
                for (int i=0;i<Min(current.Length,before.Length);i++)
                {
                    if (!owned.Contains(current[i])) continue;
                    current[i]=before[i];
                    changed=true;
                }
                if (changed) r.sharedMaterials=current;
            }
            foreach (var (filter,src) in oldSeats)
                if (filter && src && shapes.TryGetValue(src,out var copy) && filter.sharedMesh==copy)
                    filter.sharedMesh=src;
            foreach (var go in objects) if (go) Destroy(go);
            foreach (var m in owned) if (m) Destroy(m);
            foreach (var m in shapes.Values) if (m) Destroy(m);
            foreach (var m in fittings.Values) if (m) Destroy(m);
        }

        // One atlas and one draw per furnished room. All coordinates are local to the
        // near mesh, in metres. No GameObjects for the individual parts of a pen or seam.
        sealed class Sundries
        {
            static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
            readonly List<Vector3> points=new(4096);
            readonly List<Vector2> uv=new(4096);
            readonly List<int> faces=new(6144);
            System.Random sequence;
            float Next(float a,float b) => Lerp(a,b,(float)sequence.NextDouble());
            static Vector3 V(float x,float y,float z) => new(x,y,z);

            public Mesh Bake()
            {
                var mesh=new Mesh {name="Alder Reach / fittings",hideFlags=HideFlags.HideAndDontSave};
                mesh.SetVertices(points);
                mesh.SetUVs(0,uv);
                mesh.SetTriangles(faces,0);
                mesh.RecalculateNormals();
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                mesh.UploadMeshData(true);
                return mesh;
            }
            void Point(Vector3 p,int swatch,float u,float v)
            {
                points.Add(p);
                uv.Add(swatch<0
                    ? new Vector2(.509f+u*.482f,.014f+v*.972f)
                    : new Vector2(((swatch%8)+.18f+u*.64f)/16f,((swatch/8)+.18f+v*.64f)/8f));
            }
            void Face(int a,int b,int c,int d)
            {
                faces.Add(a); faces.Add(b); faces.Add(c);
                faces.Add(a); faces.Add(c); faces.Add(d);
            }
            void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col)
            {
                int start=points.Count;
                Point(a,col,0,0); Point(b,col,1,0); Point(c,col,1,1); Point(d,col,0,1);
                Face(start,start+1,start+2,start+3);
            }
            void Tile(Vector3 p,Vector3 a,Vector3 b,int col)
                => Quad(p-a-b,p+a-b,p+a+b,p-a+b,col);

            void Box(Vector3 p,Vector3 half,Quaternion q,int col)
            {
                var a=q*X*half.x;
                var b=q*Y*half.y;
                var c=q*Z*half.z;
                Tile(p+c,a,b,col); Tile(p-c,b,a,col);
                Tile(p+b,c,a,col); Tile(p-b,a,c,col);
                Tile(p+a,b,c,col); Tile(p-a,c,b,col);
            }

            void Turn(Vector3 p,Vector3 axis,int sides,int col,float y0,float r0,float y1,float r1)
            {
                var u=Vector3.Cross(axis,Abs(axis.y)<.6f?Y:Z).normalized;
                var v=Vector3.Cross(axis,u);
                int first=points.Count;
                for (int i=0;i<=sides;i++)
                {
                    float f=i/(float)sides;
                    Vector3 a=u*Cos(f*2*PI)+v*Sin(f*2*PI);
                    Point(p+axis*y0+a*r0,col,f,0);
                    Point(p+axis*y1+a*r1,col,f,1);
                    if (i==0) continue;
                    int k=first+2*i;
                    Face(k-2,k,k+1,k-1);
                }
            }
            void Rod(Vector3 a,Vector3 b,float r,int col,int sides=6)
            {
                Vector3 v=b-a;
                float d=v.magnitude;
                if (d<.0001f) return;
                Turn(a,v/d,sides,col,0,r,d,r);
            }
            void Bend(Vector3 a,Vector3 m,Vector3 b,float r,int col,int steps=9)
            {
                var v=a;
                for (int i=1;i<=steps;i++)
                {
                    float t=(float)i/steps;
                    var p=a*((1-t)*(1-t))+m*(2*t*(1-t))+b*(t*t);
                    Rod(v,p,r,col);
                    v=p;
                }
            }

            // Broken rings and radial beads at the old contact edge of a cup.
            void Spot(Vector3 p,float radius,float phase)
            {
                const int n=52;
                for (int i=0;i<n;i++)
                {
                    float a=(i+phase)*2*PI/n;
                    if (Sin(a*3+phase)+Next(-.5f,.5f)<-.915f || Next(0,1)<.079f) continue;
                    var u=V(Cos(a),0,Sin(a));
                    var v=V(Cos(a+.121f),0,Sin(a+.121f));
                    float w=Next(.00071f,.00194f);
                    int light=Next(0,1)>.19f ? 6 : 5;
                    Quad(p+u*(radius-.0004f),p+v*(radius-.0004f),
                        p+v*(radius+w),p+u*(radius+w),light);
                    if (Next(0,1)<.54f)
                        Quad(p+u*(radius-w),p+v*(radius-w*.93f),
                            p+v*(radius-.0004f),p+u*(radius-.0004f),2);
                }
                for (int i=0;i<12;i++)
                {
                    float t=Next(-.3f,.8f)+phase;
                    var p1=p+V(Cos(t),0,Sin(t))*Next(radius+.003f,radius+.022f);
                    float a=Next(.00057f,.00195f);
                    Tile(p1,Z*a,X*a*.72f,3);
                }
            }

            void Pencil(Vector3 p,Vector3 axis,float length,int color,bool up)
            {
                axis.Normalize();
                if (up) { p+=axis*length; axis=-axis; }
                const float r=.0043f;
                Turn(p,axis,6,0,0,.00031f,.0038f,.00128f);
                Turn(p,axis,6,7,.0038f,.00128f,.014f,r);
                Turn(p,axis,6,color,.014f,r,length-.017f,r);
                Turn(p,axis,10,45,length-.017f,r,length-.006f,r+.0001f);
                for (int i=0;i<3;i++)
                {
                    float y=length-.015f+i*.0028f;
                    Turn(p,axis,10,43,y,r+.00029f,y+.00123f,r+.00029f);
                }
                Turn(p,axis,10,28,length-.006f,.0039f,length-.0005f,.0039f);
                Turn(p,axis,10,28,length-.0005f,.0039f,length,.0031f);
                Turn(p,axis,10,29,length,.0031f,length,.0001f);
            }
            void Pen(Vector3 p,Vector3 axis,float length,int col)
            {
                axis.Normalize();
                float b=length-.047f;
                Turn(p,axis,10,col,0,.0047f,b,.0051f);
                Turn(p,axis,10,36,b,.0056f,b+.0036f,.0056f);
                Turn(p,axis,10,col,b+.0036f,.00545f,length-.005f,.00545f);
                Turn(p,axis,10,35,length-.005f,.0056f,length-.003f,.0056f);
                Turn(p,axis,10,col,length-.003f,.00545f,length,.0037f);
                Turn(p,axis,10,35,length,.0037f,length,.0001f);
                var a=p+axis*(length-.004f);
                var v=Vector3.Cross(axis,X).normalized;
                Bend(a,a+v*.011f,a+v*.0066f-axis*.033f,.00124f,36,5);
            }

            // A matte stoneware pot. The exposed ochre clay foot and the stepped
            // rim read separately from the slip. The pen tips all terminate inside it.
            void InkPot(Vector3 p)
            {
                void Side(float y,float r,float t,float s,int c) => Turn(p,Y,32,c,y,r,t,s);
                Side(.0002f,.036f,.002f,.041f,4);
                Side(.002f,.041f,.006f,.044f,6);
                Side(.006f,.044f,.014f,.049f,10);
                Side(.014f,.049f,.062f,.052f,8);
                Side(.062f,.052f,.065f,.0522f,17);
                Side(.065f,.0522f,.067f,.0523f,36);
                Side(.067f,.0523f,.071f,.0526f,18);
                Side(.071f,.0526f,.075f,.0527f,17);
                Side(.075f,.0527f,.093f,.053f,8);
                Side(.093f,.053f,.099f,.0534f,5);
                Side(.099f,.0534f,.101f,.0517f,4);
                Side(.101f,.0517f,.099f,.048f,3);
                Side(.099f,.048f,.012f,.041f,4);
                Side(.012f,.041f,.012f,.0001f,2);
                // The handle projects to the camera's right, away from the keyboard.
                var d=V(-.987f,0,.161f);
                var handle=p+d*.05f;
                Bend(handle+Y*.082f,handle+d*.046f+Y*.098f,handle+d*.034f+Y*.053f,.0069f,8);
                Bend(handle+d*.034f+Y*.053f,handle+d*.027f+Y*.012f,handle-d*.004f+Y*.025f,.0069f,8);
                for (int i=0;i<55;i++)
                {
                    float a=Next(-.8f,2.85f);
                    float y=Next(.016f,.091f);
                    float r=y<.062f?Lerp(.049f,.052f,(y-.014f)/.048f):Lerp(.052f,.053f,(y-.062f)/.031f);
                    float w=Next(.00032f,.00147f);
                    Tile(p+V(Cos(a),0,Sin(a))*(r+.00024f)+Y*y,V(-Sin(a),0,Cos(a))*w,Y*w*.81f,4);
                }
                Pencil(p+V(-.015f,.013f,-.003f),V(-.31f,1,.103f),.174f,25,true);
                Pencil(p+V(.004f,.013f,.013f),V(.283f,1,-.021f),.186f,24,false);
                Pen(p+V(-.008f,.013f,.022f),V(-.069f,1,.216f),.152f,31);
                Pen(p+V(.018f,.013f,-.015f),V(.204f,1,-.152f),.171f,16);
                Pen(p+V(.003f,.013f,-.008f),V(-.091f,1,-.19f),.137f,14);
                Pencil(p+V(.007f,.013f,.027f),V(.097f,1,.103f),.121f,26,true);
            }
            // Continue the existing strip emerging at the back of the register.
            // The upper edge naturally rolls back from the platen.
            void Receipt(Vector3 p,Quaternion q)
            {
                Vector3 A(float t)
                {
                    float over=Max(0,(t-.7f)/.3f);
                    float a=Min(1,t/.7f)*PI-.25f;
                    return p+q*V(-.145f,.4244f+.035f*(Sin(a)+Sin(.25f))-.062f*over,
                         -.1804f-.035f*(Cos(a)-Cos(.25f))+.014f*over);
                }
                int start=points.Count;
                const int rows=29, cols=8;
                for (int j=0;j<=rows;j++)
                {
                    float t=j/(float)rows;
                    Vector3 a=A(t);
                    for (int i=0;i<=cols;i++)
                    {
                        float u=i/(float)cols;
                        float corner=t*t*Pow(Abs(2*u-1),3);
                        var p1=a+q*V((.5f-u)*.078f,.0026f*corner+.001f*t*Sin(u*8),-.002f*corner);
                        Point(p1,-1,u,1-.005f*t-.995f*Clamp01((t-.426f)/.574f));
                        if (i==0 || j==0) continue;
                        int k=start+j*(cols+1)+i;
                        Face(k-cols-2,k-1,k,k-cols-1);
                    }
                }
            }
            void TillBody(Vector3 p,Quaternion q)
            {
                Vector3 At(float x,float y,float z) => p+q*V(x,y,z);
                // The original hood starts above the drawer. Seat a worn escutcheon
                // against the sloped fascia and pick out both screws and the coin slot.
                var badge=At(.018f,.172f,.1798f);
                Box(badge,V(.041f,.0091f,.00072f),q,43);
                Box(badge+q*Z*.001f,V(.032f,.0061f,.00056f),q,33);
                for (int s=-1;s<=1;s+=2)
                    Rod(badge+q*X*(s*.036f),badge+q*V(s*.036f,0,.00191f),.00205f,46,9);
                for (int i=0;i<5;i++)
                    Tile(badge+q*V((i-2)*.008f,0,.00164f),q*X*.00285f,Y*.00228f,37);
                // Localised enamel loss along the lip, below the most-used keys.
                for (int i=0;i<148;i++)
                {
                    float x=Next(-.198f,.198f);
                    float h=Next(.147f,.201f);
                    if (Abs(x-.018f)<.048f && Abs(h-.172f)<.013f) continue;
                    if (i%4==0) h=Next(.193f,.198f);
                    float z=(h<.197f?Lerp(.194f,.19f,(h-.141f)/.056f):Lerp(.19f,.187f,(h-.197f)/.013f))-.01252f;
                    float a=Next(.0008f,.0037f), b=Next(.00031f,.00144f);
                    Vector3 v=At(x,h,z);
                    Quad(v-q*X*a,v+Y*b,v+q*X*(a*.76f),v-Y*(b*1.27f),i%6==1 ? 6 : 2);
                }
                // Register side service tag secured by a simple metal clip. No writing or game state.
                var tag=At(.2274f,.073f,.059f);
                var f=q*Z; var n=q*X;
                Quad(tag-f*.051f-Y*.068f,tag-f*.051f+Y*.069f,tag+f*.051f+Y*.066f,tag+f*.051f-Y*.064f,8);
                for (int i=0;i<6;i++)
                {
                    var c=tag+n*.00057f+Y*(.041f-i*.014f);
                    Tile(c,Y*.00061f,f*.043f,11);
                    Tile(c-Y*.0038f-f*.027f,Y*.0012f,f*Next(.006f,.015f),4);
                }
                Box(tag+Y*.063f,V(.0029f,.009f,.024f),q,42);
                Rod(tag+Y*.062f-f*.021f+n*.003f,tag+Y*.062f+f*.021f+n*.003f,.0024f,46,8);
            }
            // A few dog-eared carbon copies, well away from the market file and service bell.
            void Copies(Vector3 at,float angle)
            {
                for (int n=0;n<5;n++)
                {
                    float size=.85f+.031f*n;
                    Quaternion q=Quaternion.Euler(0,angle+Next(-8,8),0);
                    Vector3 p=at+V(Next(-.005f,.006f),.0004f+n*.00171f,Next(-.005f,.005f));
                    const int cols=8,rows=13;
                    int first=points.Count;
                    for (int j=0;j<=rows;j++)
                    {
                        float v=(float)j/rows;
                        for (int i=0;i<=cols;i++)
                        {
                            float u=(float)i/cols;
                            float curl=Pow(v,6)*(.0028f+.0022f*n)*Pow(u,3)+.0018f*(1-u)*Pow(1-v,4);
                            Point(p+q*V((.5f-u)*.087f*size,curl,(.5f-v)*.161f*size),n==4?-1:10-n%3,u,v);
                            int k=first+j*(cols+1)+i;
                            if (i>0 && j>0) Face(k-cols-2,k-1,k,k-cols-1);
                        }
                    }
                }
            }

            public void Till()
            {
                sequence=new System.Random(4937);
                var register=V(11.822f,1.072f,5.621f);
                var q=Quaternion.Euler(0,27,0);
                Receipt(register,q);
                TillBody(register,q);
                InkPot(V(11.221f,1.0721f,5.647f));
                Copies(V(12.209f,1.0723f,5.788f),16);
                Copies(V(11.074f,1.0723f,5.51f),-27);
                Spot(V(11.392f,1.0731f,5.684f),.043f,.72f);
                Spot(V(11.435f,1.0731f,5.678f),.039f,.42f);
                Spot(V(12.056f,1.0731f,5.892f),.038f,.93f);
                var bell=V(11.049f,1.071f,5.80f);
                Turn(bell,Y,40,34,.013f,.064f,.024f,.064f);
                Turn(bell,Y,40,35,.024f,.064f,.0265f,.061f);
                Turn(bell,Y,40,36,.0265f,.061f,.036f,.056f);
                Turn(bell,Y,40,34,.036f,.056f,.041f,.055f);
                Turn(bell,Y,40,35,.041f,.055f,.051f,.0523f);
                Turn(bell,Y,40,36,.051f,.0523f,.058f,.048f);
                Turn(bell,Y,40,37,.058f,.048f,.064f,.041f);
                Turn(bell,Y,40,36,.064f,.041f,.069f,.031f);
                Turn(bell,Y,40,35,.069f,.031f,.072f,.012f);
                Turn(bell,Y,24,34,.072f,.012f,.072f,.009f);
                Pencil(V(11.34f,1.07645f,5.564f),V(.166f,0,.976f),.143f,25,false);
                // Chipped varnish and polished spots around drawer corners.
                for (int i=0;i<353;i++)
                {
                    float x=Next(10.573f,12.89f), y=Next(1.0392f,1.066f);
                    if (i%2==0) y=Next(1.062f,1.066f);
                    float z=y>1.048f ? 6.0094f : 6.0179f;
                    float a=Next(.0012f,.014f);
                    float b=Next(.00031f,.0025f);
                    Vector3 p=V(x,y,z);
                    Quad(p-X*a,p+Y*b,p+X*.8f*a,p-Y*b, i%4==0 ? 2 : 5+i%3);
                }
            }

            // Project short running repairs onto the actual settled pad, preserving each of
            // the six sewn patterns. A changed mesh with no backing simply gets no stitch.
            void Darn(Mesh src,List<Material> slots,int variant)
            {
                if (!src || !src.isReadable || src.subMeshCount!=slots.Count) return;
                int cloth=slots.FindIndex(m=>m && m.name.StartsWith(Fabric+"duck ",Ord)
                    && (m.name.EndsWith("3E4D5A",Ord) || m.name.EndsWith("6B3932",Ord) ||
                        m.name.EndsWith("53604B",Ord) || m.name.EndsWith("694D3C",Ord) ||
                        m.name.EndsWith("3B5754",Ord) || m.name.EndsWith("4A4140",Ord)));
                if (cloth<0) return;
                var v=src.vertices;
                var tri=src.GetTriangles(cloth);
                bool Project(float x,float y,float z,out Vector3 point)
                {
                    float best=.146f;
                    point=default;
                    for (int i=0;i<tri.Length;i+=3)
                    {
                        Vector3 a=v[tri[i]], b=v[tri[i+1]], c=v[tri[i+2]];
                        if ((x<a.x && x<b.x && x<c.x) || (x>a.x && x>b.x && x>c.x)
                            || (y<a.y && y<b.y && y<c.y) || (y>a.y && y>b.y && y>c.y)) continue;
                        b-=a; c-=a;
                        float d=b.x*c.y-b.y*c.x;
                        if (Abs(d)<1e-10f) continue;
                        float u=((x-a.x)*c.y-(y-a.y)*c.x)/d;
                        float t=(b.x*(y-a.y)-b.y*(x-a.x))/d;
                        if (u<0 || t<0 || u+t>1) continue;
                        float surface=a.z+b.z*u+c.z*t;
                        float test=Abs(surface-z);
                        if (test>=best) continue;
                        best=test;
                        point=V(x,y,surface-.00067f);
                    }
                    return best<.146f;
                }
                void Mend(float x,float y,float z,int rows)
                {
                    Vector3 last=default;
                    for (int i=0;i<rows;i++)
                    {
                        float xx=x+.0034f*Sin(i*1.63f)+i*.00171f;
                        float yy=y+i*.0086f;
                        float w=Next(.0057f,.0119f);
                        if (!Project(xx,yy,z,out var c) || !Project(xx-w,yy+.0016f,z,out var a)
                            || !Project(xx+w,yy+Next(-.0026f,.0037f),z,out var b)) continue;
                        if (i>0 && (c-last).sqrMagnitude<.000625f) Rod(last,c,.00146f,0,4);
                        last=c;
                        if (Abs(a.z-b.z)>.024f) continue;
                        var knot=c-Z*.0017f;
                        Rod(a,knot,.00109f,7,5);
                        Rod(knot,b,.00103f,6,5);
                        if (i==1)
                            Bend(knot,knot+V(.0021f,-.01f,-.0031f),knot+V(-.008f,-.016f,-.007f),.00067f,10,4);
                    }
                }
                if (variant%2==1) Mend(-.269f-.039f*variant,.816f,-.357f,5);
                if (variant!=2) Mend(variant==4?.384f:-.404f,.371f,-.981f,7);
            }

            void Lamp()
            {
                var p=V(-1.411f,.655f,-.506f);
                for (int i=0;i<12;i++)
                {
                    float a=i*PI/6;
                    var dir=V(Cos(a),0,Sin(a));
                    Rod(p+dir*.162f+Y*.282f,p+dir*.1053f+Y*.468f,.00198f,34,5);
                }
                Turn(p,Y,24,35,.282f,.162f,.287f,.162f);
                Turn(p,Y,24,34,.462f,.106f,.467f,.106f);
                // Turned foot, thrown ceramic body and brass shade collar. The original
                // eight-sided base stays inside the shell and still owns the light source.
                void Side(float y,float r,float t,float s,int color)
                    => Turn(p,Y,36,color,y,r,t,s);
                Side(.0005f,.108f,.004f,.11f,33);
                Side(.004f,.11f,.009f,.11f,34);
                Side(.009f,.11f,.012f,.107f,36);
                Side(.012f,.107f,.026f,.107f,33);
                Side(.026f,.107f,.0365f,.107f,35);
                Side(.0365f,.107f,.038f,.101f,36);
                Side(.038f,.101f,.039f,.067f,33);
                Side(.039f,.067f,.046f,.064f,34);
                Side(.046f,.064f,.051f,.063f,36);
                Side(.051f,.063f,.056f,.061f,18);
                for (int i=0;i<22;i++)
                {
                    float Radius(float u) => .061f+.023f*Sin(u*PI)-.026f*u*u;
                    float a=i/22f,b=(i+1)/22f;
                    Side(.056f+.166f*a,Radius(a),.056f+.166f*b,Radius(b),i==2 || i==17?18:17);
                }
                Side(.222f,.035f,.231f,.035f,18);
                Side(.231f,.035f,.237f,.041f,36);
                Side(.237f,.041f,.243f,.054f,34);
                Side(.243f,.054f,.255f,.054f,35);
                Side(.255f,.054f,.258f,.051f,34);
                Side(.474f,.029f,.478f,.033f,34);
                Side(.478f,.033f,.488f,.028f,35);
                Side(.488f,.028f,.504f,.027f,33);
                Side(.504f,.027f,.509f,.019f,36);
                Side(.509f,.019f,.512f,.001f,33);
                // Brass bead-chain under the back edge of the shade.
                var anchor=p+V(.081f,.274f,-.049f);
                Rod(anchor,anchor-Y*.102f,.00072f,34);
                for (int i=0;i<11;i++)
                {
                    var a=anchor-Y*(i*.009f);
                    Turn(a,Y,6,37,-.0023f,.0014f,.0003f,.0025f);
                    Turn(a,Y,6,34,.0003f,.0025f,.0025f,.0014f);
                }
                Turn(anchor,Y,9,35,-.114f,.005f,-.1f,.003f);
                Turn(anchor,Y,9,34,-.116f,.002f,-.114f,.005f);
            }

            void Readers(Vector3 p,float angle)
            {
                var q=Quaternion.Euler(0,angle,0);
                Vector3 x=q*X,z=q*Z;
                for (int s=-1;s<=1;s+=2)
                {
                    Vector3 c=p+x*(.0327f*s);
                    Vector3 Edge(float f)
                    {
                        float a=f*2*PI;
                        return c+x*Cos(a)*.0253f+z*Sin(a)*.0193f;
                    }
                    for (int i=0;i<26;i++) Rod(Edge(i/26f),Edge((i+1)/26f),.00149f,35,5);
                    Vector3 hinge=c+x*s*.027f;
                    var fold=hinge-x*s*.081f+Y*(s<0?.004f:.008f);
                    Rod(hinge,hinge+Y*.0074f,.0021f,37);
                    Rod(hinge+Y*.0074f,fold,.00137f,35);
                    Bend(fold,fold-x*s*.031f,fold-x*s*.042f+z*s*.013f,.00234f,2,5);
                }
                Bend(p-x*.008f,p+Y*.009f-z*.008f,p+x*.008f,.00139f,37,5);
            }


            // The rear lining is 339 mm from the sofa origin, including 137 mm
            // of plaster and an optional 2 mm paper return. Both side strips
            // below are outside the curtain and inside the smallest front room.
            void PaperLoss(float x,float y,float height,float width,int hand)
            {
                const int rows=31;
                const float depth=.1989f;
                Vector3 corner=V(x,y,depth), edge=corner, last=corner, lastC=corner;
                for (int i=1;i<=rows;i++)
                {
                    float t=(float)i/rows;
                    float w=width*Pow(Max(.00001f,Sin(t*PI)),.73f)*(.83f+.14f*Sin(17*t)+Next(-.056f,.059f));
                    float dx=hand*(.049f*Sin(2.8f*t)+.012f*Sin(12*t)+Next(-.006f,.006f));
                    var c=V(x+dx,y+t*height,depth);
                    var raw=c+X*(hand*w*.59f);
                    var hinge=c-X*(hand*w*.41f);
                    Quad(lastC,hinge,raw,last,12);
                    Vector3 Curl(float u,Vector3 p,float span)
                    {
                        float wave=.87f+.13f*Sin((p.y-y)*53);
                        return p+V(hand*span*(.79f*u-.42f*u*u*u),-span*u*u*.21f,
                            -.00067f-span*(.155f*u+.39f*u*u)*wave);
                    }
                    float prev=Abs(lastC.x-last.x);
                    for (int j=0;j<5;j++)
                    {
                        float a=j/5f, b=(j+1)/5f;
                        Quad(Curl(a,lastC,prev),Curl(b,lastC,prev),
                            Curl(b,hinge,w),Curl(a,hinge,w),j==4?8:11);
                    }
                    if (i>1 && i<rows && Next(0,1)<.28f)
                    {
                        Vector3 p=Curl(1,hinge,w);
                        Rod(p,p+V(Next(-.003f,.004f),Next(-.019f,-.004f),-.002f),.00063f,10,4);
                    }
                    if (i>1) Rod(edge,raw,.00076f,5,4);
                    edge=raw;
                    lastC=hinge;
                    last=raw;
                }
            }

            void FadedFrame(float x,float y)
            {
                var p=V(x,y,.1988f);
                Vector3 a=X*.183f, b=Y*.117f;
                for (int s=-1;s<=1;s+=2)
                {
                    for (int i=0;i<23;i++)
                    {
                        float t=-1+(i+.5f)*2f/23f;
                        if (Next(0,1)<.83f)
                            Tile(p+a*s+b*t,X*Next(.0014f,.0049f),b*.0433f,Next(0,1)<.3f?10:11);
                        if (Next(0,1)<.71f)
                            Tile(p+b*s+a*t,a*.0433f,Y*Next(.0014f,.0051f),Next(0,1)<.3f?10:11);
                    }
                }
                var nail=p+Y*.082f;
                Rod(nail+Z*.005f,nail-Z*.012f+Y*.004f,.0022f,41,7);
                Rod(nail-Z*.012f+Y*.004f,nail-Z*.015f+Y*.005f,.0047f,43,8);
            }

            void Lining(int n)
            {
                if (n==1 || n==2 || n==5) FadedFrame(-1.427f,1.457f+.022f*n);
                if (n==4 || n==1) PaperLoss(-1.677f,1.115f+.073f*n,.426f,.067f,1);
                if (n==0 || n==3) PaperLoss(1.396f,1.615f-.136f*n,.351f,.073f,-1);
                int sign=n==3 || n==4 ? 1 : -1;
                for (int i=0;i<124;i++)
                {
                    float a=Next(0,PI*2);
                    float distance=Next(.005f,.127f);
                    float x=sign*(1.668f+Sin(a)*distance*.481f);
                    float y=1.129f+.144f*n+Cos(a)*distance*1.296f;
                    float r=Next(.00063f,.0056f)*(1.2f-distance*3);
                    var d=V(Cos(a),Sin(a),0)*r;
                    var w=V(-Sin(a),Cos(a),0)*r;
                    var p=V(x,y,.1981f);
                    Quad(p-d,p+w,p+d*.91f,p-w*.54f,i%5==2 ? 2 : 12);
                }
            }

            public void Parlor(int n,Mesh src,List<Material> slots)
            {
                sequence=new System.Random(14301+127*n);
                Lamp();
                Lining(n);
                Darn(src,slots,n);
                // Leave the central .257 x .312 m inspection footprint and its sightline clear.
                Spot(V(.508f,.45368f,-1.722f+.006f*n),.0385f,.48f+n);
                if (n!=4) Spot(V(.219f,.45372f,-1.554f),.041f,.79f+n);
                if (n%2==0) Spot(V(.231f,.45383f,-1.564f),.042f,.56f+n);
                // The small accessories vary by household. Nothing occupies the clue surface.
                if (n==1 || n==4) Readers(V(-.285f,.4546f,-1.546f),-12+3*n);
                if (n==0 || n==4 || n==3)
                    Pencil(V(.332f,.4574f,-1.535f),V(1,0,-.29f),.162f,25,false);
                else
                    Pen(V(.363f,.45863f,-1.584f),V(1,0,.166f),.145f,n==1?31:14);
                // Varnish scars run with the grain. Exclude the mug, journal and book stack.
                for (int i=0;i<113;i++)
                {
                    float x=Next(-.559f,.551f);
                    float z=Next(-2.051f,-1.476f);
                    if (Abs(x-.047f)<.158f && Abs(z+1.758f)<.187f) continue;
                    if (Abs(x+.286f)<.206f && Abs(z+1.748f)<.189f) continue;
                    if (Abs(x-.328f)<.109f && Abs(z+1.746f)<.101f) continue;
                    float w=Next(.002f,.019f), h=Next(.00033f,.0016f);
                    Vector3 p=V(x,.45353f,z);
                    var dir=V(1,0,Next(-.082f,.073f));
                    Quad(p-dir*w,p+Z*h,p+dir*(w*.73f),p-Z*h, i%4==0 ? 5 : 3);
                }
                for (int i=0;i<32;i++)
                {
                    float x=Next(.411f,.476f),z=Next(-1.733f,-1.609f);
                    float r=Next(.00051f,.00243f);
                    Tile(V(x,.45364f,z),Z*r,X*r*.87f,i%5==0?1:5+i%3);
                }
            }
        }
    }
}
