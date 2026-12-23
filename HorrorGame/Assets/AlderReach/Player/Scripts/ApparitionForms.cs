using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class Apparition
    {
        // Both authored skeletons and their PBR sets live in the valley scene. Duplicate
        // the rigs first so each new body can pose and cast shadows independently.
        public static Apparition[] Expand(Apparition[] original)
        {
            if (original == null || original.Length != 2 || !original[0] || !original[1])
                return original;
            var actors = new Apparition[4] { original[0],original[1],
                Instantiate(original[0],original[0].transform.parent,false),
                Instantiate(original[1],original[1].transform.parent,false) };
            // The veil owns this small plate map shared by all four scene-bound rigs.
            var nails=actors[1].nailMap=Keratin();
            var wash=new Wash();
            Patina(actors[0].GetComponent<SkinnedMeshRenderer>(),0,wash,nails);
            bool shown=actors[0].gameObject.activeSelf;
            if(!shown)actors[0].gameObject.SetActive(true);
            new Growth(actors[0]).Build(wash);
            if(!shown)actors[0].gameObject.SetActive(false);
            for (int i=1;i<actors.Length;i++)
            {
                var figure=actors[i];
                figure.variant=i;
                figure.name = i==1 ? "Sighting  /  the veil" :
                    i==2 ? "Sighting  /  low water" : "Sighting  /  the listener";
                // Prime in Awake, before the first render or encounter. Activation
                // also ensures Unity sends OnDestroy even if no one sees this form.
                figure.gameObject.SetActive(true);
                Patina(figure.GetComponent<SkinnedMeshRenderer>(),i,wash,nails);
                new Growth(figure).Build(wash);
                figure.gameObject.SetActive(false);
            }
            return actors;
        }

        // Close to the windscreen the dorsal plates subtend several dozen pixels.
        // Keep a dark cuticle and taper each ridge into the worn, translucent edge.
        Texture2D nailMap;
        static Texture2D Keratin()
        {
            const int width=64,height=128;
            var pixels=new Color32[width*height];
            var grain=new System.Random(94853);
            for(int y=0;y<height;y++)
            for(int x=0;x<width;x++)
            {
                float v=(y+.5f)/height;
                float u=(x+.5f)*2/width-1+.043f*Sin(5*v)+.016f*Sin(13*v);
                float line=Abs(u)+.32f*Pow(v,5)+.38f*Pow(1-v,7);
                float baseArc=v-.19f*u*u;
                float bed=Ease((.97f-line)*4.2f)*Ease((baseArc-.01f)*10);
                float edge=Ease((v+.11f*u*u-.86f)*10);
                float flute=Sin(39*u+2*v)+.64f*Sin(66*u-v)+.35f*Sin(110*u+3*v);
                float scratch=Bell(u-.34f+.11f*v,.041f)*Ease((v-.49f)*3);
                float depth=24+bed*(38+23*v+8*flute+11*edge-35*scratch);
                float value=depth+9*((float)grain.NextDouble()-.5f);
                pixels[x+width*y]=new Color32((byte)(value+5),(byte)(value*.91f),
                    (byte)(value*.75f),255);
            }
            var tex=new Texture2D(width,height,TextureFormat.RGBA32,true,false){
                name="Rain  /  keratin striae",wrapMode=TextureWrapMode.Clamp,
                filterMode=FilterMode.Trilinear
            };
            tex.SetPixels32(pixels);
            tex.Apply(true,true);
            return tex;
        }

        // The flashlight has a broad near beam. Preserve narrow wet highlights
        // while keeping the forms legible through the centre of that spot.
        // Borrow the authored wax shader variant for keratin and soft tissue.
        // Per-slot overrides keep trims distinct without editing a shared asset
        // or depending on new shader variants at build time.
        sealed class Wash
        {
            internal sealed class Relief
            {
                readonly Texture2D albedo,normal,mask;
                public Relief(string name)
                {
                    albedo=Resources.Load<Texture2D>("Reed/"+name);
                    normal=Resources.Load<Texture2D>("Reed/"+name+"N");
                    mask=Resources.Load<Texture2D>("Reed/"+name+"M");
                }
                public bool Set(MaterialPropertyBlock block,Color tint,float height,float scale)
                {
                    if(!albedo||!normal||!mask)return false;
                    block.SetTexture("_BaseColorMap",albedo);
                    block.SetTexture("_NormalMap",normal);
                    block.SetTexture("_MaskMap",mask);
                    block.SetVector("_BaseColorMap_ST",new Vector4(scale,scale,0,0));
                    block.SetColor("_BaseColor",tint);
                    block.SetFloat("_NormalScale",height);
                    block.SetFloat("_SmoothnessRemapMax",.935f);
                    return true;
                }
            }
            internal readonly Relief husk=new Relief("Husk"),tendon=new Relief("Sinew"),spur=new Relief("Spur");
        }

        static void Patina(SkinnedMeshRenderer skin,int kind,Wash wash,Texture2D nails=null)
        {
            var prop=new MaterialPropertyBlock();
            var palette=skin.sharedMaterials;
            var relief=Array.Find(palette,m=>m&&m.name.EndsWith("wax",StringComparison.Ordinal));
            bool replace=false;
            for(int i=0;i<palette.Length;i++)
            {
                var m=palette[i];
                if(!m)continue;
                prop.Clear();
                if(m.name.EndsWith("patched oilskin",StringComparison.Ordinal))
                {
                    prop.SetColor("_BaseColor",kind==1 ? new Color(.76f,.81f,.88f) :
                        kind==2 ? new Color(.67f,.59f,.51f) : kind==3 ?
                        new Color(.87f,.85f,.72f) : Color.white);
                    prop.SetFloat("_SmoothnessRemapMax",.74f);
                }
                else if(m.name.EndsWith("wax",StringComparison.Ordinal))
                {
                    prop.SetColor("_BaseColor",new Color(.79f,.81f,.80f));
                    prop.SetFloat("_SmoothnessRemapMax",.78f);
                    var tint=kind==2?new Color(.835f,.86f,.78f):new Color(.88f,.89f,.874f);
                    if(wash.husk.Set(prop,tint,1.24f,kind==0?1.01f:.96f))
                        prop.SetFloat("_SmoothnessRemapMax",.876f);
                }
                else if(nails && m.name.EndsWith("horn",StringComparison.Ordinal))
                {
                    // Match the authored nail UV extent. Teeth and head armour
                    // share this material but use their own renderer and UVs.
                    prop.SetColor("_BaseColor",Color.white);
                    prop.SetTexture("_BaseColorMap",nails);
                    prop.SetVector("_BaseColorMap_ST",new Vector4(1/.084f,1/.146f,0,0));
                    prop.SetFloat("_Smoothness",.511f);
                }
                else if(!nails&&relief&&(m.name.EndsWith("oiled uppers",StringComparison.Ordinal)||
                    m.name.EndsWith("horn",StringComparison.Ordinal)||m.name.EndsWith("folds",StringComparison.Ordinal)||
                    m.name.EndsWith("copper lining",StringComparison.Ordinal)))
                {
                    bool tooth=m.name.EndsWith("horn",StringComparison.Ordinal);
                    bool dark=m.name.EndsWith("oiled uppers",StringComparison.Ordinal);
                    bool lining=m.name.EndsWith("copper lining",StringComparison.Ordinal);
                    Color tint=tooth?new Color(.96f,.964f,.958f):
                        dark?new Color(.71f,.708f,.667f):lining?new Color(1,.964f,.93f):
                        new Color(1,.993f,.961f);
                    if((tooth?wash.spur:wash.tendon).Set(prop,tint,tooth?1.2f:1.66f,tooth?1.32f:1.45f)){
                        palette[i]=relief;
                        replace=true;
                    }
                }
                else if(m.name.EndsWith("recesses",StringComparison.Ordinal))
                {
                    prop.SetFloat("_Smoothness",.245f);
                    prop.SetColor("_BaseColor",new Color(.031f,.026f,.022f));
                }
                else if(!m.name.EndsWith("horn",StringComparison.Ordinal)
                     && !m.name.EndsWith("folds",StringComparison.Ordinal)
                     && !m.name.EndsWith("oiled uppers",StringComparison.Ordinal))continue;
                // A low reflected-sky floor on the wet ridges. Preserve the
                // negative space of sockets and deep folds, even in silhouette.
                if(!m.name.EndsWith("recesses",StringComparison.Ordinal)){
                    float level=m.name.EndsWith("wax",StringComparison.Ordinal)?1.62f:
                        m.name.EndsWith("horn",StringComparison.Ordinal)?1.24f:
                        m.name.EndsWith("patched oilskin",StringComparison.Ordinal)?.48f:.31f;
                    if(m.HasProperty("_EmissiveColor"))
                        prop.SetVector("_EmissiveColor",new Vector4(.64f,.83f,1,0)*level);
                }
                skin.SetPropertyBlock(prop,i);
            }
            if(replace)skin.sharedMaterials=palette;
        }
        Mesh growth;
        void OnEnable()
        {
            started = frozen = confined = false;
        }
        void OnDestroy()
        {
            if (growth) Destroy(growth);
            if (nailMap) Destroy(nailMap);
        }

        // One additional skinned draw set per form. Every section is built directly
        // in its driving joint's local coordinates, so identity is the bind matrix.
        sealed partial class Growth
        {
            readonly Apparition a;
            readonly List<Vector3> vertices = new List<Vector3>(32768);
            readonly List<Vector2> uv = new List<Vector2>(32768);
            readonly List<BoneWeight> skin = new List<BoneWeight>(32768);
            readonly List<Transform> joints = new List<Transform>();
            readonly List<Vector2Int> seams = new List<Vector2Int>();
            readonly List<List<int>> indices = new List<List<int>>();
            readonly List<Material> mats = new List<Material>();
            readonly Material wax, fold, recess, horn, wet, coat, lining, bark;
            readonly System.Random random;
            float Rand(float min,float max) => Lerp(min,max,(float)random.NextDouble());
            static float Square(float x) => x*x;
            static float Sine(float v) => Max(.001f,Sin(PI*v));
            static Vector3 Curve(Vector3 p,Vector3 q,Vector3 r,float v) =>
                p*Square(1-v)+q*(2*v*(1-v))+r*Square(v);

            public Growth(Apparition a)
            {
                this.a=a;
                random=new System.Random(9641+189*a.variant);
                var body=a.GetComponent<SkinnedMeshRenderer>();
                var palette=body.sharedMaterials;
                Material Find(string suffix)
                {
                    foreach(var m in palette)
                        if(m && m.name.EndsWith(suffix,StringComparison.Ordinal)) return m;
                    return palette[0];
                }
                wax=Find("wax"); fold=Find("folds"); recess=Find("recesses"); horn=Find("horn");
                wet=Find("lens"); coat=Find("patched oilskin"); lining=Find("copper lining");
                bark=Find("oiled uppers");
            }

            public void Build(Wash wash)
            {
                if (a.variant==0) Hinge();
                else if (a.variant==1) Veil();
                else if (a.variant==2) Teeth();
                else Shells();
                var mesh = a.growth = new Mesh {
                    name = a.name+"  /  growth",
                    indexFormat = vertices.Count>65530 ? IndexFormat.UInt32 : IndexFormat.UInt16
                };
                mesh.SetVertices(vertices);
                mesh.SetUVs(0,uv);
                mesh.subMeshCount=mats.Count;
                for(int i=0;i<mats.Count;i++) mesh.SetTriangles(indices[i],i,false);
                mesh.boneWeights=skin.ToArray();
                var bind=new Matrix4x4[joints.Count];
                for(int i=0;i<bind.Length;i++) bind[i]=Matrix4x4.identity;
                // The first form's new membrane is in skull coordinates. Both
                // sides share this space, even as its lower edge follows the jaw.
                if(a.variant==0)bind[joints.IndexOf(a.jaw)]=Matrix4x4.Translate(-a.jaw.localPosition);
                mesh.bindposes=bind;
                mesh.RecalculateNormals();
                var normals=mesh.normals;
                foreach(var pair in seams)
                    normals[pair.x]=normals[pair.y]=(normals[pair.x]+normals[pair.y]).normalized;
                mesh.normals=normals;
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                var root=Child(a.transform,"Wet cuticle",Vector3.zero);
                var renderer=root.gameObject.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh=mesh;
                renderer.bones=joints.ToArray();
                renderer.rootBone=a.transform;
                renderer.sharedMaterials=mats.ToArray();
                renderer.quality=a.variant==0?SkinQuality.Bone2:SkinQuality.Bone1;
                Patina(renderer,a.variant,wash);
                renderer.localBounds = new Bounds(P(0,1.55f,.24f),P(4.24f,4.21f,5.1f));
            }

            static Transform Child(Transform parent,string name,Vector3 at)
            {
                var child=new GameObject(name).transform;
                child.SetParent(parent,false);
                child.localPosition=at;
                return child;
            }

            void Sheet(Transform joint,Material material,int around,int along,
                Func<float,float,Vector3> shape,float uScale,float vScale,bool wrap=false,bool reverse=false)
            {
                int bone=joints.IndexOf(joint);
                if(bone<0){bone=joints.Count;joints.Add(joint);}
                int slot=mats.IndexOf(material);
                if(slot<0){slot=mats.Count;mats.Add(material);indices.Add(new List<int>());}
                var tri=indices[slot];
                var weight=new BoneWeight { boneIndex0=bone,weight0=1 };
                for(int i=0;i<=along;i++)
                {
                    float v=(float)i/along;
                    int start=vertices.Count;
                    for(int j=0;j<=around;j++)
                    {
                        float u=(float)j/around;
                        int x=vertices.Count;
                        vertices.Add(shape(wrap&&j==around?0:u,v));
                        uv.Add(new Vector2(u*uScale,v*vScale));
                        skin.Add(weight);
                        if(i==0||j==0)continue;
                        int w=x-around-2, p=reverse ? x-1 : w+1, q=reverse ? w+1 : x-1;
                        tri.Add(w);tri.Add(p);tri.Add(x);
                        tri.Add(x);tri.Add(q);tri.Add(w);
                    }
                    if(wrap)seams.Add(new Vector2Int(start,start+around));
                }
            }

            void Knot(Transform joint,Material m,Vector3 at,Vector3 extent,int sides=13,int rows=9,
                float angle=0)
            {
                var tilt=Quaternion.Euler(0,0,angle);
                Sheet(joint,m,sides,rows,(u,v)=>{
                    float e=(v-.5f)*(PI-.005f);
                    return at+tilt*P(Sin(Tau*u)*Cos(e)*extent.x,Sin(e)*extent.y,Cos(Tau*u)*Cos(e)*extent.z);
                },Max(.04f,extent.x*12),Max(.04f,extent.y*6),true);
            }

            // Transport the radial frame along a curved centreline. Slight ellipticity
            // lets a thin splinter or wet strand catch the lamp along a broken edge.
            void Cord(Transform bone,Material m,Func<float,Vector3> path,float radius,int steps=10,
                int sides=6,float tip=.055f,float flat=.83f)
            {
                var stations=new Vector3[steps+1];
                var x=new Vector3[steps+1];
                var z=new Vector3[steps+1];
                float length=0;
                for(int i=0;i<=steps;i++)
                {
                    stations[i]=path((float)i/steps);
                    if(i>0)length+=(stations[i]-stations[i-1]).magnitude;
                }
                for(int i=0;i<=steps;i++)
                {
                    var d=(stations[Min(steps,i+1)]-stations[Max(0,i-1)]).normalized;
                    var start=Abs(d.x)<.86f?Vector3.right:Vector3.up;
                    x[i]=Vector3.ProjectOnPlane(i==0?start:x[i-1],d).normalized;
                    if(x[i].sqrMagnitude<.01f)x[i]=Vector3.ProjectOnPlane(start,d).normalized;
                    z[i]=Vector3.Cross(x[i],d);
                }
                Sheet(bone,m,sides,steps,(u,v)=>{
                    int i=RoundToInt(v*steps);
                    // Correlated, fluted cross-sections interrupt the perfectly
                    // cylindrical outline, keeping the attachment and tip intact.
                    float phi=Tau*u, phase=length*152.5f+radius*390;
                    float relief=Sin(3*phi+v*4.1f+phase)+.52f*Sin(4*phi-v*11.1f);
                    float shape=1+.071f*relief+.064f*Sin(21*v+phase)+.029f*Sin(34*v+phase*.74f);
                    float r=radius*Lerp(1,tip,v)*shape;
                    return stations[i]+r*(x[i]*Sin(phi)+z[i]*Cos(phi)*flat);
                },radius*17,Max(.08f,length*3),true);
            }

            void Thorn(Transform joint,Material m,Vector3 from,Vector3 control,Vector3 end,float width,
                int steps=10,int sides=7,float flat=.83f) =>
                Cord(joint,m,t=>Curve(from,control,end,t),width,steps,sides,.032f,flat);
        }
    }
}
