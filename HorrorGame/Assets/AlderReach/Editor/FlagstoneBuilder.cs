using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace Alder
{
    // The render and collision meshes on Route 6 originally coincide. Only make
    // new UVs on a copy of the render mesh. The character and litter keep their
    // original receiving colliders, including the dropped crossings and ramps.
    public sealed partial class FlagstoneBuilder
    {
        readonly System.Random rand=new System.Random(817919);
        float R(float a,float b)=>Lerp(a,b,(float)rand.NextDouble());
        bool Chance(float t)=>rand.NextDouble()<t;
        static float T(float a,float b,float u)=>SmoothStep(0,1,InverseLerp(a,b,u));
        readonly List<Face> paving=new List<Face>();
        readonly List<Face> borders=new List<Face>();
        readonly List<Survey> copies=new List<Survey>();
        Material aggregate,silt,lichen,cast,bevel,voids,bronze,rim;
        const int Tile=64, Columns=17, Gutter=3, Size=Tile*Columns;

        sealed class Face
        {
            public Vector3 origin,across,along,normal,center;
            public float width,length;
            public int side;
            public bool occupied;
            public Vector3 At(float x,float z,float lift=0)=>origin+across*x+along*z+normal*lift;
            public Face(Vector3 a,Vector3 b,Vector3 d)
            {
                center=.5f*(b+d);
                side=center.x<0?-1:1;
                width=(b-a).magnitude;
                length=(d-a).magnitude;
                across=(b-a)/width;
                along=(d-a)/length;
                normal=Vector3.Cross(across,along).normalized;
                if(across.x*side<0)across=-across;
                if(along.z<0)along=-along;
                origin=center-(width*across+length*along)*.5f;
            }

            public Vector2 UV(int cell,Vector3 pt)
            {
                var d=pt-origin;
                float u=Clamp01(Vector3.Dot(d,across)/width);
                float v=Clamp01(Vector3.Dot(d,along)/length);
                return new Vector2((Tile*(cell%Columns)+Gutter+(Tile-2*Gutter)*u)/Size,
                                   (Tile*(cell/Columns)+Gutter+(Tile-2*Gutter)*v)/Size);
            }
        }
        sealed class Survey
        {
            public MeshRenderer source;
            public Mesh mesh;
            public Material[] palette;
        }

        static bool Slab(string id)=>id.StartsWith("concrete 80796e ") || id.StartsWith("concrete 72726a ") ||
            id.StartsWith("concrete 7b786c ") || id.StartsWith("concrete 625f4f ");
        static bool Curb(string id)=>id.StartsWith("concrete 827e76 ") || id.StartsWith("concrete 7b796e ");

        void Read(MeshRenderer obj)
        {
            var original=obj.GetComponent<MeshFilter>().sharedMesh;
            var mesh=Object.Instantiate(original);
            mesh.name=original.name+" • surveyed wearing faces";
            var xyz=mesh.vertices;
            var uv=mesh.uv;
            var top=new List<int>();
            var palette=obj.sharedMaterials;
            for(int i=0;i<mesh.subMeshCount;i++)
            {
                string id=palette[i].name;
                bool strip=Curb(id);
                if(!strip&&!Slab(id))continue;
                var tris=mesh.GetTriangles(i);
                var kept=new List<int>(tris.Length);
                for(int j=0;j<tris.Length;j+=6)
                {
                    // Kit.Panel emits a,b,c and a,c,d, with four unshared vertices.
                    var a=obj.transform.TransformPoint(xyz[tris[j]]);
                    var b=obj.transform.TransformPoint(xyz[tris[j+1]]);
                    var d=obj.transform.TransformPoint(xyz[tris[j+5]]);
                    bool up=Vector3.Cross(b-a,d-a).normalized.y>.94f;
                    if(up)
                    {
                        var f=new Face(a,b,d);
                        if(strip)borders.Add(f);
                        else
                        {
                            int slot=paving.Count;
                            paving.Add(f);
                            for(int k=0;k<6;k++)
                            {
                                int v=tris[j+k];
                                top.Add(v);
                                uv[v]=f.UV(slot,obj.transform.TransformPoint(xyz[v]));
                            }
                            continue;
                        }
                    }
                    for(int k=0;k<6;k++)kept.Add(tris[j+k]);
                }
                if(strip)palette[i]=rim;
                else mesh.SetTriangles(kept,i,false);
            }
            if(top.Count==0)throw new InvalidOperationException("Missing original walk slab faces in "+obj.name);
            int slotCount=mesh.subMeshCount;
            mesh.subMeshCount=slotCount+1;
            mesh.SetTriangles(top,slotCount,false);
            mesh.SetUVs(0,uv);
            mesh.RecalculateTangents();
            Array.Resize(ref palette,slotCount+1);
            copies.Add(new Survey{source=obj,mesh=mesh,palette=palette});
        }

        void Assemble(Transform parent)
        {
            rim=new Material(M("737063","concrete",.738f)){name="Kerb • rainwashed granite"};
            rim.SetFloat("_SmoothnessRemapMin",.573f);
            rim.SetFloat("_SmoothnessRemapMax",.918f);
            rim.SetFloat("_NormalScale",.502f);
            Save(rim);
            var sources=new List<MeshRenderer>();
            foreach(var r in Object.FindObjectsByType<MeshRenderer>())
                if(r.gameObject.scene==parent.gameObject.scene &&
                    (r.name=="Main street  /  apron, kerbs and gutter pans" ||
                     r.name.StartsWith("Route 6 • walk-out transition at ",StringComparison.Ordinal)))
                    sources.Add(r);
            sources.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));
            foreach(var r in sources)Read(r);
            if(paving.Count<200 || paving.Count>Columns*Columns || borders.Count!=paving.Count)
                throw new InvalidOperationException("Unexpected Route 6 slab and curb counts "+paving.Count+" / "+borders.Count);
            var concrete=Concrete();
            foreach(var piece in copies)
            {
                piece.palette[piece.palette.Length-1]=concrete;
                Save(piece.mesh);
                piece.source.GetComponent<MeshFilter>().sharedMesh=piece.mesh;
                piece.source.sharedMaterials=piece.palette;
            }
            aggregate=M("837866","gravel",.632f);
            silt=M("453d30","dirt",.62f);
            lichen=M("4b512f","grass",.627f);
            cast=M("40413b","metal",.683f,.422f);
            bevel=M("72736a","metal",.734f,.506f);
            voids=M("211f1a","plain",.463f);
            bronze=M("977048","metal",.679f,.47f);
            Covers();
            Scars();
            Builder.Status("Route 6 • "+paving.Count+" unique wet paving faces, "+borders.Count+
                " fitted curb lengths and "+paving.FindAll(f=>f.occupied).Count+" maintenance covers.");
        }

        void Finish(float cutoff)
        {
            var obj=Flush(false);
            if(!obj)return;
            var r=obj.GetComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;
            var lod=obj.AddComponent<LODGroup>();
            lod.fadeMode=LODFadeMode.CrossFade;
            lod.SetLODs(new[]{new LOD(cutoff,new Renderer[]{r}){fadeTransitionWidth=.126f}});
            lod.RecalculateBounds();
        }

        public static void Build(Transform parent)
        {
            var old=Kit.parent;
            var previous=local;
            Flush(false);
            var root=new GameObject("Route 6 • frost, rain and utility work").transform;
            root.SetParent(parent,false);
            root.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            try
            {
                Kit.parent=root;
                local=Matrix4x4.identity;
                new FlagstoneBuilder().Assemble(parent);
            }
            finally
            {
                Flush(false);
                Kit.parent=old;
                local=previous;
            }
        }
    }
}
