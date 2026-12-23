using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    // A visual layer over the authored stem survey. No root positions, contact
    // radii, colliders, gameplay layers or shared subassets are rewritten.
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class TimberLine : MonoBehaviour
    {
        const int ProfileCount=20;
        readonly Dictionary<Material,Material> treated=new Dictionary<Material,Material>();
        readonly List<Specimen> fixedTrees=new List<Specimen>(256);
        readonly List<Original> changed=new List<Original>();
        readonly Group[] groups=new Group[ProfileCount];
        readonly Bounds[] detailBounds=new Bounds[12];
        WoodStand wood;
        Texture2D albedo,grain,mask,open,fan;
        Material brush,heart,maple;
        Mesh grove;
        int rendered;
        public int CreekTrees {get;private set;}
        public int SlopeTrees {get;private set;}
        public int TreatedSurfaces => treated.Count;
        public int LastDrawn {get;private set;}

        struct Specimen
        {
            public int species;
            public Matrix4x4 frame;
            public Bounds bounds;
        }

        struct Original
        {
            public MeshRenderer renderer;
            public MeshFilter filter;
            public Mesh mesh;
            public Material[] surfaces;
        }

        sealed class Group
        {
            public readonly Mesh mesh;
            readonly Matrix4x4[] instances=new Matrix4x4[256];
            int count;
            readonly Material spray;
            readonly Bounds local;
            readonly int surfaces;
            readonly ShadowCastingMode shadows;
            public Group(Mesh model,Material foliage,bool cast)
            {
                mesh=model;
                local=model.bounds;
                surfaces=model.subMeshCount;
                spray=foliage;
                shadows=cast?ShadowCastingMode.On:ShadowCastingMode.Off;
            }
            public bool Add(TimberLine forest,Camera cam,in Matrix4x4 m,Plane[] clip,int mask)
            {
                if(mask!=0&&shadows==ShadowCastingMode.Off&&
                   !VegetationClip.Visible(clip,mask,in local,in m,1f))return false;
                instances[count++]=m;
                if(count==instances.Length)Draw(forest,cam);
                return true;
            }
            public void Draw(TimberLine forest,Camera cam)
            {
                if(count==0)return;
                var lamps=forest.wood.lampPass;
                bool split=shadows==ShadowCastingMode.On && lamps && lamps.Partition(in local,instances,count);
                for(int k=0;k<surfaces;k++){
                    var draw=new RenderParams(k==0?spray:forest.heart){
                        camera=cam,shadowCastingMode=shadows,
                        receiveShadows=true,lightProbeUsage=LightProbeUsage.Off,motionVectorMode=MotionVectorGenerationMode.Camera
                    };
                    if(split)lamps.DrawPartition(draw,mesh,k,instances,count);
                    else Graphics.RenderMeshInstanced(draw,mesh,k,instances,count);
                }
                forest.rendered+=count;
                count=0;
            }
        }

        internal Material Surface(Material original) => treated.TryGetValue(original,out var m)?m:original;

        // The old crown atlas widened the tips to preserve them in mist.
        // More open fans and less opaque outer mips retain irregular sky holes.
        Material Cutout(Material source,Texture2D atlas,float threshold)
        {
            var m=new Material(source){
                name=source.name+" / rain tips",enableInstancing=true,hideFlags=HideFlags.HideAndDontSave
            };
            if(atlas)m.SetTexture("_BaseColorMap",atlas);
            m.SetFloat("_AlphaCutoff",threshold);
            m.SetFloat("_AlphaCutoffShadow",threshold);
            m.SetFloat("_Smoothness",.39f);
            return m;
        }

        Material Finish(Material original)
        {
            if(!original)return original;
            if(treated.TryGetValue(original,out var prior))return prior;
            string label=original.name;
            if(label.Contains("windward spray"))return treated[original]=Cutout(original,open,.428f);
            if(label.Contains("distant crown density"))return treated[original]=Cutout(original,null,.423f);
            if(label.StartsWith("twig ",StringComparison.Ordinal))return treated[original]=Cutout(original,fan,.411f);
            if(!label.StartsWith("bark ",StringComparison.Ordinal))return original;
            var next=new Material(original){
                name=original.name+" / soaked cambium",hideFlags=HideFlags.HideAndDontSave,enableInstancing=true
            };
            var tint=original.GetColor("_BaseColor");
            tint.r=Min(1,tint.r*1.21f);
            tint.g=Min(1,tint.g*1.38f);
            tint.b=Min(1,tint.b*1.51f);
            next.SetColor("_BaseColor",tint);
            next.SetTexture("_BaseColorMap",albedo);
            next.SetTexture("_NormalMap",grain);
            next.SetTexture("_MaskMap",mask);
            next.SetFloat("_SmoothnessRemapMin",.33f);
            next.SetFloat("_SmoothnessRemapMax",.87f);
            next.SetFloat("_NormalScale",.77f);
            next.SetFloat("_MetallicRemapMin",0);
            next.SetFloat("_MetallicRemapMax",0);
            next.EnableKeyword("_NORMALMAP");
            next.EnableKeyword("_MASKMAP");
            treated[original]=next;
            if(!heart)heart=next;
            return next;
        }

        void OnEnable()
        {
            if(!Application.isPlaying || !SystemInfo.supportsInstancing)return;
            var cameraView=GetComponent<Camera>();
            foreach(var w in FindObjectsByType<WoodStand>())
                if(w.view==cameraView){wood=w;break;}
            if(!wood||!wood.inventory||wood.timber)return;
            albedo=Resources.Load<Texture2D>("TimberLine/RainBark");
            grain=Resources.Load<Texture2D>("TimberLine/RainBarkN");
            mask=Resources.Load<Texture2D>("TimberLine/RainBarkM");
            var needles=Resources.Load<Texture2D>("TimberLine/NeedleFalls");
            open=Resources.Load<Texture2D>("TimberLine/Ruffles");
            fan=Resources.Load<Texture2D>("TimberLine/FirCombs");
            if(!albedo||!grain||!mask||!needles||!open||!fan)return;

            var library=wood.inventory;
            if(library.trees==null||library.trees.Length<detailBounds.Length)return;
            Material source=null;
            foreach(var form in library.models)
                foreach(var m in form.surfaces){
                    if(!m)continue;
                    if(m.name.Contains("windward spray"))source=m;
                    // "twig" is also used in small herb models at other UVs.
                    if(!m.name.StartsWith("twig ",StringComparison.Ordinal))Finish(m);
                }
            if(!source || !heart)return;
            for(int i=0;i<5;i++){
                foreach(var m in library.models[library.trees[i].mature].surfaces)Finish(m);
            }

            brush=Cutout(source,needles,.386f);
            brush.SetColor("_BaseColor",new Color(.74f,.76f,.63f));
            maple=Cutout(source,fan,.483f);
            maple.SetColor("_BaseColor",new Color(1.04f,1.06f,.87f));
            maple.SetFloat("_Smoothness",.535f);
            for(int i=0;i<groups.Length;i++){
                if(i==5)continue;
                bool creek=i>=12&&i<=15||i==18;
                var surface=i==19?maple:creek?Surface(source):brush;
                groups[i]=new Group(TimberShoots.Build(i),surface,creek||i==19);
            }

            // Include all live, mid-size and young forms, extra crown and
            // ground shoots in a single conservative bounds check per type.
            for(int i=0;i<detailBounds.Length;i++){
                var spec=library.trees[i];
                detailBounds[i]=library.models[spec.mature].mesh.bounds;
                detailBounds[i].Encapsulate(library.models[spec.young].mesh.bounds);
                if(groups[i]!=null)detailBounds[i].Encapsulate(groups[i].mesh.bounds);
                detailBounds[i].Encapsulate(groups[16].mesh.bounds);
                detailBounds[i].Encapsulate(groups[17].mesh.bounds);
                detailBounds[i].Expand(.39f);
            }

            var map=new Dictionary<Mesh,int>();
            for(int i=0;i<library.trees.Length && i<12;i++){
                var mesh=library.models[library.trees[i].mature].mesh;
                if(mesh)map[mesh]=i;
            }
            foreach(var lod in FindObjectsByType<LODGroup>()){
                if(lod.name!="Rainline • slope conifer")continue;
                var trunk=lod.transform.Find("Bole and shoots");
                if(!trunk||!trunk.TryGetComponent<MeshFilter>(out var filter))continue;
                var mesh=filter.sharedMesh;
                if(!mesh)continue;
                if(!map.TryGetValue(mesh,out int id)){
                    string label=mesh.name.Split('/')[0].Trim();
                    id=-1;
                    foreach(var entry in map){
                        if(!entry.Key.name.StartsWith(label,StringComparison.Ordinal))continue;
                        id=entry.Value;break;
                    }
                }
                if(id<0||id==5)continue;
                foreach(var rd in lod.GetComponentsInChildren<MeshRenderer>(true))Treat(rd);
                Register(trunk.localToWorldMatrix,id);
                SlopeTrees++;
            }
            var curb=GameObject.Find("Alder Valley/Market approach · crown silhouette");
            if(curb && curb.TryGetComponent<MeshRenderer>(out var approach))Treat(approach);
            var site=GameObject.Find("05   Fern Creek");
            if(site){
                foreach(var rd in site.GetComponentsInChildren<MeshRenderer>(true)){
                    if(rd.name=="05 · Douglas fir grove / near field")Creek(rd);
                    else if(rd.name=="05 · Marked old growth"){
                        Treat(rd);
                        Register(site.transform.localToWorldMatrix*Matrix4x4.Translate(new Vector3(1.75f,.28f,8)),18);
                    }else if(rd.name=="05 · Graded ravine / 52 m"){
                        // A measured vertex of the 160 x 160 grid. Follow any
                        // updated creek grade if its dedicated collider exists.
                        var root=site.transform.TransformPoint(new Vector3(-3.25f,.373f,6.5f));
                        if(rd.TryGetComponent<Collider>(out var ground) &&
                           ground.Raycast(new Ray(root+Vector3.up*3,Vector3.down),out var hit,5))root=hit.point;
                        Register(Matrix4x4.TRS(root,site.transform.rotation,Vector3.one),19);
                    }
                }
            }
            wood.timber=this;
        }

        void Treat(MeshRenderer rd,MeshFilter filter=null)
        {
            var original=rd.sharedMaterials;
            var copy=(Material[])original.Clone();
            bool touched=false;
            for(int i=0;i<copy.Length;i++){
                copy[i]=Finish(copy[i]);
                touched|=copy[i]!=original[i];
            }
            if(!filter && !touched)return;
            changed.Add(new Original{renderer=rd,filter=filter,mesh=filter?filter.sharedMesh:null,surfaces=original});
            if(touched)rd.sharedMaterials=copy;
        }

        void Register(Matrix4x4 frame,int id)
        {
            Bounds b=groups[id].mesh.bounds;
            var x=frame.MultiplyVector(Vector3.right*b.extents.x);
            var y=frame.MultiplyVector(Vector3.up*b.extents.y);
            var z=frame.MultiplyVector(Vector3.forward*b.extents.z);
            var span=new Vector3(Abs(x.x)+Abs(y.x)+Abs(z.x),Abs(x.y)+Abs(y.y)+Abs(z.y),Abs(x.z)+Abs(y.z)+Abs(z.z));
            fixedTrees.Add(new Specimen{species=id,frame=frame,
                bounds=new Bounds(frame.MultiplyPoint3x4(b.center),span*2+Vector3.one*.34f)});
        }

        // Every fir at Fern Creek was represented by two perpendicular
        // rectangles. Recover the exact foot and height from each pair,
        // keep the original solid wood, and draw folded whorls in its place.
        // If the authored topology has changed leave the whole grove intact.
        void Creek(MeshRenderer rd)
        {
            if(!rd.TryGetComponent<MeshFilter>(out var filter))return;
            var mesh=filter.sharedMesh;
            if(!mesh||!mesh.isReadable)return;
            var vertices=mesh.vertices;
            var surfaces=rd.sharedMaterials;
            var candidates=new List<Matrix4x4>();
            var remove=new List<int>();
            for(int k=0;k<surfaces.Length;k++){
                if(!surfaces[k])continue;
                var material=surfaces[k].name;
                if(!material.StartsWith("Fir0 ",StringComparison.Ordinal) &&
                   !material.StartsWith("Fir1 ",StringComparison.Ordinal))continue;
                var tris=mesh.GetTriangles(k);
                if(tris.Length%12!=0)return;
                remove.Add(k);
                for(int i=0;i<tris.Length;i+=12){
                    var a=vertices[tris[i]];
                    var b=vertices[tris[i+1]];
                    var foot=(a+b)*.5f;
                    var cross=(vertices[tris[i+6]]+vertices[tris[i+7]])*.5f;
                    var tip=(vertices[tris[i+2]]+vertices[tris[i+5]])*.5f;
                    float h=tip.y-foot.y;
                    if((foot-cross).sqrMagnitude>.0001f||h<8 || h>30)return;
                    var rotation=Quaternion.LookRotation((b-a).normalized);
                    var root=rd.transform.localToWorldMatrix*Matrix4x4.TRS(foot,rotation,Vector3.one*(h*.05f));
                    candidates.Add(root);
                }
            }
            if(candidates.Count<12||remove.Count!=2)return;
            grove=Instantiate(mesh);
            grove.name="Fern Creek / original branch wood";
            grove.hideFlags=HideFlags.HideAndDontSave;
            foreach(int sub in remove)grove.SetTriangles(Array.Empty<int>(),sub,false);
            Treat(rd,filter);
            filter.sharedMesh=grove;
            foreach(var frame in candidates)Register(frame,12+(CreekTrees++%4));
        }

        // Cells are 32 m wide and may include whole stands behind the
        // player. Cull the expensive branch levels inside edge cells only.
        // Keep overscan for moving shadows, fitted roots and gusts.
        internal bool InView(int id,in Matrix4x4 frame,float square,Plane[] clip)
        {
            if(square<91 || id>=detailBounds.Length)return true;
            var local=detailBounds[id];
            var size=local.extents;
            float pad=square<954?4.5f:2.35f;
            var r=new Vector3(
                Abs(frame.m00)*size.x+Abs(frame.m01)*size.y+Abs(frame.m02)*size.z+pad,
                frame.m11*size.y+pad,
                Abs(frame.m20)*size.x+Abs(frame.m21)*size.y+Abs(frame.m22)*size.z+pad);
            return GeometryUtility.TestPlanesAABB(clip,new Bounds(frame.MultiplyPoint3x4(local.center),r*2));
        }

        internal bool Crown(Camera cam,Matrix4x4 m,int species,float square,Plane[] clip,int mask)
        {
            if(species==5 || species>=12)return false;
            // Restrict extra coverage to the same two near crown levels.
            bool seen=groups[species].Add(this,cam,in m,clip,mask);
            if(square>2280 || m.m11<.52f)return seen;
            float x=m.m03,z=m.m23;
            if(Abs(x)<10.9f || Abs(x)>81 || z>165 || z< -132)return seen;
            int seed=FloorToInt(Abs(x*17+z*31));
            if(seed%5>2)return seen;
            float size=(.68f+.036f*(seed%12))*SmoothStep(1,0,InverseLerp(1440,2280,square));
            if(size<.06f)return seen;
            m.m00*=size;m.m02*=size;m.m20*=size;m.m22*=size;
            m.m11*=size;
            return groups[16+seed%2].Add(this,cam,in m,clip,mask)|seen;
        }

        internal void Submit(Camera cam,Vector3 eye,Plane[] clip)
        {
            rendered=0;
            foreach(var stem in fixedTrees){
                var area=stem.bounds;
                float d2=area.SqrDistance(eye);
                float range=stem.species<12?135:stem.species<16?218:stem.species==18?91:58;
                if(d2>range*range||!GeometryUtility.TestPlanesAABB(clip,area))continue;
                groups[stem.species].Add(this,cam,stem.frame,clip,0);
            }
            foreach(var g in groups)g?.Draw(this,cam);
            LastDrawn=rendered;
        }

        void OnDisable()
        {
            if(wood && wood.timber==this)wood.timber=null;
            wood=null;
            foreach(var saved in changed){
                if(saved.renderer)saved.renderer.sharedMaterials=saved.surfaces;
                if(saved.filter && saved.filter.sharedMesh==grove)saved.filter.sharedMesh=saved.mesh;
            }
            changed.Clear();
            fixedTrees.Clear();
            for(int i=0;i<groups.Length;i++){
                if(groups[i]!=null)Destroy(groups[i].mesh);
                groups[i]=null;
            }
            foreach(var material in treated.Values)if(material)Destroy(material);
            treated.Clear();
            if(brush)Destroy(brush);
            if(maple)Destroy(maple);
            if(grove)Destroy(grove);
            heart=brush=maple=null;grove=null;
            LastDrawn=CreekTrees=SlopeTrees=0;
        }
    }
}
