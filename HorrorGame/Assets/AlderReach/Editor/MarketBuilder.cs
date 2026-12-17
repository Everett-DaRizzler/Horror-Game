using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    /// <summary>Restock the existing, furnished shop in place. Preserve the hinged door and map target.</summary>
    public static class MarketBuilder
    {
        public static void Build(Transform parent)
        {
            if (!parent) throw new ArgumentNullException(nameof(parent));
            var scene = parent.gameObject.scene;
            var source = scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<MeshFilter>(true))
                .FirstOrDefault(m=>m.name=="Alder Market | shelf stock and tins");
            var old=Kit.parent;
            try
            {
                Kit.parent=parent;
                var shop=new Market(parent);
                shop.Interior();
                shop.Frontage();
                shop.Yard();
                shop.Transit();
                shop.Wear();
                Flush(false);
                // The previous generation combined a handful of empty boxes, the old shelving
                // and its mesh collider. Keep that complete source for the original day scene.
                if(source) source.gameObject.SetActive(false);
            }
            finally { Kit.parent=old; }
        }
    }

    sealed partial class Market
    {
        readonly Transform root;
        readonly System.Random dice=new System.Random(610842);
        float F(float a,float b)=>Mathf.LerpUnclamped(a,b,(float)dice.NextDouble());
        int Pick(int n)=>dice.Next(n);
        static float Sat(float x)=>Clamp01(x);
        static readonly int[] Both={-1,1};
        readonly Material iron=M("414541","metal",.49f,.47f),nickel=M("b8b8a8","metal",.68f,.71f),
            galvanized=M("808781","metal",.58f,.53f),enamel=M("204c42","metal",.58f,.34f),
            burgundy=M("743327","metal",.49f,.27f),stripe=M("e2cfa6","paint",.42f),
            faded=M("a99270","wood",.51f),umber=M("584434","wood",.61f),
            timber=M("866242","wood",.57f),moulding=M("483d32","wood",.41f),
            paper=M("eaddbb","plain",.29f),kraft=M("9e8055","plain",.33f),
            wet=M("4a453b","concrete",.75f),concrete=M("7b776c","concrete",.58f),
            putty=M("aca895","paint",.32f),black=M("151919","plain",.33f),
            rubber=M("1c2221","rubber",.41f),patina=M("774523","metal",.28f,.18f),
            brass=M("be9458","metal",.57f,.56f),yellow=M("bc8739","metal",.51f,.25f),
            fir=M("294438","paint",.39f),glow=Glow("ffcf8a",1150),
            frosted=Glow("efedcf",465),bottle=M("263e2d","plain",.88f),
            brown=M("50351f","plain",.91f);
        readonly Material press,runoff,whitewash,shelfFace,limestone,slateTile,concourse,parking;
        readonly Material[] packaging;
        public Market(Transform parent)
        {
            root=parent;
            const string file="Assets/AlderReach/Art/MarketPrint.png";
            var importer=AssetImporter.GetAtPath(file) as TextureImporter;
            if(!importer)throw new InvalidOperationException("Alder Market requires the letterpress atlas at "+file);
            if(importer.maxTextureSize<4096||importer.wrapMode!=TextureWrapMode.Clamp||importer.anisoLevel<4){
                importer.maxTextureSize=4096;
                importer.textureCompression=TextureImporterCompression.CompressedHQ;
                importer.mipmapEnabled=true;
                importer.anisoLevel=8;
                importer.wrapMode=TextureWrapMode.Clamp;
                importer.filterMode=FilterMode.Trilinear;
                importer.SaveAndReimport();
            }
            press=new Material(M("ffffff","plain",.31f)){name="Alder • letterpress, uncoated and varnished stock"};
            press.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(file));
            press.SetColor("_BaseColor",C("eee8df"));
            HDMaterial.ValidateMaterial(press);
            Save(press);
            packaging=new[]{M("963e2b","plain",.33f),M("bb8c42","plain",.32f),M("334c46","plain",.33f),
                M("345363","plain",.34f),M("cfb87e","plain",.31f),M("ede2c4","plain",.31f),M("634531","plain",.33f)};
            runoff=RainGlass();
            whitewash=Siding();
            shelfFace=M("633d2c","metal",.57f,.31f);
            var tracked=WearMap();
            limestone=Polish("a39881",tracked,.39f,.876f,.17f);
            slateTile=Polish("485852",tracked,.39f,.867f,.15f);
            concourse=Polish("857e6e",tracked,.52f,.97f,.225f);
            parking=Polish("625f53",tracked,.51f,.989f,.207f);
        }

        static void B(float x,float y,float z,float w,float h,float d,Material m,float pitch=0,float yaw=0,float roll=0)
            => Box(V(x,y,z),V(w,h,d),m,V(pitch,yaw,roll));
        static void R(float x,float y,float z,float xx,float yy,float zz,float radius,Material m,int sides=8)
            => Rod(V(x,y,z),V(xx,yy,zz),radius,m,sides);
        static void Stud(float x,float y,float z,Material m,float radius=.008f)
            => R(x,y,z,x,y,z-.006f,radius,m,6);

        // All fitted modules face local -Z. This convention keeps labels readable from each
        // customer aisle, including faces on the opposite side of a shelf.
        void Card(int id,float x,float y,float z,float w,float h,int sub=-1)
        {
            float u=id%8*.125f,v=(3-id/8)*.25f,du=.125f,dv=.25f;
            if(sub>=0){ du/=4;dv/=8;u+=sub%4*du;v+=(7-sub/4)*dv; }
            Slice(V(x-w*.5f,y-h*.5f,z),V(x+w*.5f,y-h*.5f,z),V(x+w*.5f,y+h*.5f,z),V(x-w*.5f,y+h*.5f,z),u,v,du,dv);
        }
        void Slice(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float u,float v,float du,float dv)
        {
            const float xPad=3f/4096,yPad=3f/2048;
            Panel(a,b,c,d,press,u+xPad,v+yPad,du-2*xPad,dv-2*yPad);
        }
        void Solid(string name,Vector3 p,Vector3 size)
        {
            var ob=new GameObject(name);
            ob.transform.SetParent(root,false);
            ob.transform.localPosition=local.MultiplyPoint3x4(p);
            ob.transform.localRotation=local.rotation;
            ob.AddComponent<BoxCollider>().size=size;
        }
        void Layer(string name)=>Group("Alder Market | "+name);
        // Bake near-field fittings separately. Only close inspection needs the fine print,
        // wire guards, little steel fasteners and bicycle spokes.
        static void End(float distance=0)
        {
            var go=Flush(false);
            if(!go||distance<=0)return;
            var renderer=go.GetComponent<MeshRenderer>();
            var box=renderer.localBounds;
            var group=go.AddComponent<LODGroup>();
            float size=Max(box.size.x,Max(box.size.y,box.size.z));
            group.SetLODs(new[]{new LOD(Clamp(size/(1.55f*distance),.003f,.45f),new Renderer[]{renderer})});
            group.localReferencePoint=box.center;
            group.size=size;
        }
        static void Tube(float radius,Material m,params Vector3[] points)
        {
            for(int i=1;i<points.Length;i++)Rod(points[i-1],points[i],radius,m,8);
        }
    }
}
