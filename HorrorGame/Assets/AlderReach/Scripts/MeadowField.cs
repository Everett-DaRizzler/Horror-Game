using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    /// <summary>
    /// Stable world-seeded swards. Any camera crossing a tile sees the same
    /// rooted vegetation, independent of the local walker's direction or speed.
    /// </summary>
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(1560)]
    public sealed class MeadowField : MonoBehaviour
    {
        public const int Families=9,Levels=3;
        [Serializable] public struct Edge
        {
            public Vector2 a,delta;
            public float width,inverse;
        }

        public Camera view;
        public WoodInventory wood;
        public Collider[] soil;
        public Edge[] edges;
        public Mesh[] cohorts;
        public Material foliage;
        [Range(.05f,1.45f)] public float height=1;
        [Range(0f,1.8f)] public float wind=1;
        public int Drawn{get;private set;}
        public int Rays{get;private set;}
        public int Plots{get;private set;}
        public int Batches{get;private set;}
        public float UpdateMilliseconds{get;private set;}

        const int Radius=7,Side=2*Radius+1,Tile=10,Roots=8,Capacity=448;
        const float Pitch=Tile/(float)Roots;
        struct Root
        {
            public Matrix4x4 matrix;
            public int model;
            public float flex,variation;
        }
        sealed class Plot
        {
            public int x=int.MinValue,z=int.MinValue;
            public int count;
            public readonly Root[] roots=new Root[Roots*Roots+10];
            public Bounds bounds;
        }

        Plot[] plots;
        HashSet<Collider> receivers;
        readonly RaycastHit[] hits=new RaycastHit[18];
        readonly Plane[] frustum=new Plane[6];
        readonly Dictionary<Vector2Int,List<Edge>> paths=new Dictionary<Vector2Int,List<Edge>>();
        Matrix4x4[][] batches;
        int[] counts;
        Bounds[] bounds;
        RenderParams render;
        bool ready;
        int previousX=int.MinValue,previousZ=int.MinValue;
        bool loaded;

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering+=BeforeCamera;
            ResetMeadow();
        }
        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering-=BeforeCamera;
            ready=false;
        }

        public void ResetMeadow()
        {
            ready=false;loaded=false;Plots=0;
            if(!view||!wood||!foliage||!foliage.enableInstancing||
                cohorts==null||cohorts.Length!=Families*Levels||soil==null||edges==null||
                !SystemInfo.supportsInstancing)return;
            plots=new Plot[Side*Side];
            for(int i=0;i<plots.Length;i++)plots[i]=new Plot();
            receivers=new HashSet<Collider>(soil);
            batches=new Matrix4x4[cohorts.Length][];
            counts=new int[batches.Length];
            bounds=new Bounds[cohorts.Length];
            for(int i=0;i<batches.Length;i++){
                batches[i]=new Matrix4x4[Capacity];
                bounds[i]=cohorts[i].bounds;
            }
            paths.Clear();
            foreach(var e in edges){
                var b=e.a+e.delta;float r=e.width+4.21f;
                int x0=FloorToInt((Min(e.a.x,b.x)-r)/Tile);
                int x1=FloorToInt((Max(e.a.x,b.x)+r)/Tile);
                int z0=FloorToInt((Min(e.a.y,b.y)-r)/Tile);
                int z1=FloorToInt((Max(e.a.y,b.y)+r)/Tile);
                for(int x=x0;x<=x1;x++)for(int z=z0;z<=z1;z++){
                    var key=new Vector2Int(x,z);
                    if(!paths.TryGetValue(key,out var a))paths[key]=a=new List<Edge>();
                    a.Add(e);
                }
            }
            ready=true;
        }

        static uint Hash(uint x)
        {
            unchecked{x^=x>>16;x*=0x7feb352du;x^=x>>15;x*=0x846ca68bu;x^=x>>16;return x;}
        }
        static float Unit(ref uint s)
        {
            unchecked{s+=0x9e3779b9u;return (Hash(s)>>8)*(1f/16777216f);}
        }

        static float Margin(Vector2 point,List<Edge> row,out float yaw)
        {
            float d=9;var along=Vector2.right;
            if(row!=null)for(int i=0;i<row.Count;i++){
                var e=row[i];var h=point-e.a;
                float fraction=Clamp01(Vector2.Dot(h,e.delta)*e.inverse);
                float near=(h-e.delta*fraction).magnitude-e.width;
                if(near<d){d=near;along=e.delta;}
            }
            // Raised walks and the four new tapered kerbs occupy a wider strip.
            if(point.y> -119.1f&&point.y<313.1f&&Abs(point.x)<12.68f){
                float sidewalk=Abs(point.x)-7.54f;
                if(sidewalk<d){d=sidewalk;along=Vector2.up;}
            }
            yaw=d<1.5f?-Atan2(along.y,along.x)*Rad2Deg:0;
            return d;
        }
        bool FindSoil(float x,float z,out Vector3 p,out Vector3 n)
        {
            p=default;n=Vector3.up;Rays++;
            int count=Physics.RaycastNonAlloc(new Vector3(x,980,z),Vector3.down,hits,1162,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            // Reject an ambiguous stack, rather than decorating the roof above it.
            if(count==0||count==hits.Length)return false;
            float highest=-500;bool valid=false;
            for(int i=0;i<count;i++){
                var hit=hits[i];if(hit.point.y<=highest)continue;
                var c=hit.collider;
                if(!c||c is CharacterController||c.attachedRigidbody||
                    (c is CapsuleCollider&&(c.gameObject.hideFlags&HideFlags.DontSave)!=0))continue;
                highest=hit.point.y;p=hit.point;n=hit.normal;
                valid=receivers.Contains(c);
            }
            return valid&&n.y>.312f&&p.y> -6.162f;
        }

        void Grow(Plot plot,int px,int pz)
        {
            plot.x=px;plot.z=pz;plot.count=0;
            paths.TryGetValue(new Vector2Int(px,pz),out var roadside);
            float lo=float.PositiveInfinity,hi=float.NegativeInfinity;
            // The same global integer lattice is used on either side of a tile edge.
            for(int iz=0;iz<Roots;iz++)for(int ix=0;ix<Roots;ix++){
                uint s=Hash(unchecked((uint)((px*Roots+ix)*45989311^(pz*Roots+iz)*73163839)^0xcc3ac9e7u));
                float x=px*Tile+(ix+.127f+.746f*Unit(ref s))*Pitch;
                float z=pz*Tile+(iz+.127f+.746f*Unit(ref s))*Pitch;
                if(wood.Reserved(x,z,false))continue;
                float verge=Margin(new Vector2(x,z),roadside,out float bearing);
                if(verge<.161f)continue;
                bool town=Abs(x)<80.13f&&z> -132.4f&&z<163;
                float moss=PerlinNoise(x*.077f+133.483f,z*.077f+418.7f);
                float patch=PerlinNoise(z*.253f+46.95f,x*.238f+3.869f);
                float shade=PerlinNoise(x*.03f+611.68f,z*.032f+703.27f);
                float growth=Clamp01(.94f*moss+.67f*patch+.32f*shade-.395f);
                float hollow=Clamp01((.37f-growth)*2.17f);
                bool edge=verge<4.52f;
                float cover=town?.981f:edge?.974f:.847f;
                if(Unit(ref s)>cover-.68f*hollow||!FindSoil(x,z,out var p,out var n))continue;
                bool waterside=p.y< -1.2f;
                float factor=Unit(ref s);
                int family;
                if(n.y<.653f){
                    family=factor<.66f?8:factor<.876f?7:5;
                }else if(waterside){
                    float moisture=Clamp01((-1.23f-p.y)*.26f);
                    if(Unit(ref s)<moisture*.38f)continue;
                    family=factor<.26f?3:factor<.733f?6:factor<.852f?4:5;
                }else if(town){
                    bool cut=Abs(x)<68&&verge>1.02f&&shade<.622f;
                    family=cut?(factor<.53f?0:factor<.776f?2:factor<.906f?1:7):
                        (factor<.25f?1:factor<.444f?2:factor<.62f?4:factor<.826f?5:3);
                }else if(edge){
                    family=moss<.314f?4:factor<.264f?3:factor<.49f?1:factor<.63f?6:factor<.79f?5:factor<.904f?0:7;
                }else{
                    family=shade<.352f?(factor<.61f?4:1):factor<.42f?7:factor<.7f?3:factor<.85f?5:0;
                }
                float scale=(.91f+.274f*Unit(ref s))*(.926f+.224f*growth);
                if(town)scale*=1.133f;
                float rise=(.493f+.89f*growth)*(.81f+.383f*Unit(ref s));
                if(town)rise*=.856f;
                if(verge<.69f)rise*=.59f+.40f*InverseLerp(.16f,.69f,verge);
                // Root planes are tangent to the actual contacted triangle, never
                // snapped to a coarse height grid. Tighten the radius on cut banks.
                float flatten=Clamp01((n.y-.366f)/.569f);
                scale*=.76f+.24f*flatten;
                float yaw=Unit(ref s)*360,depth=scale;
                if(verge<1.49f){
                    yaw=bearing+(Unit(ref s)<.5f?0:180)+(Unit(ref s)-.5f)*8;
                    depth=Min(scale,verge*.78f);
                    scale*=.91f;
                }
                var rot=Quaternion.FromToRotation(Vector3.up,n)*Quaternion.Euler(0,yaw,0);
                if(n.y<.68f){
                    // Follow rather than fight the cut-bank slope. The extra area
                    // represented by each planimetric sample stretches uphill.
                    var uphill=Vector3.ProjectOnPlane(Vector3.up,n).normalized;
                    rot=Quaternion.LookRotation(uphill,n)*Quaternion.Euler(0,Unit(ref s)*33-16.5f,0);
                    depth*=Min(1.73f,1/Max(.35f,n.y));
                    rise*=.832f;
                }
                var root=p-n*(.006f+.032f*(1-flatten));
                var matrix=Matrix4x4.TRS(root,rot,new Vector3(scale,rise,depth));
                plot.roots[plot.count++]=new Root{matrix=matrix,model=family*Levels,
                    flex=.066f+.069f*Unit(ref s),variation=.87f+.26f*Unit(ref s)};
                lo=Min(lo,p.y);hi=Max(hi,p.y);
            }
            // Roadside channels are long enough that random lawn coverage alone
            // can leave a dark bare strip along the back of a raised pavement.
            if((px==0||px==-1)&&pz>=-12&&pz<=31){
                int side=px==0?1:-1;
                for(int i=0;i<10;i++){
                    uint s=Hash(unchecked((uint)((pz*10+i)*39129991+side*14231)));
                    float z=pz*Tile+i+.12f+.76f*Unit(ref s);
                    if(z>165&&z<274||z< -118.5f||z>312.6f||Unit(ref s)<.13f)continue;
                    float d=.27f+.31f*Unit(ref s);
                    float x=(7.54f+d)*side;
                    if(wood.Reserved(x,z,false)||Margin(new Vector2(x,z),roadside,out _)<.205f)continue;
                    if(!FindSoil(x,z,out var p,out var n)||n.y<.86f)continue;
                    float choice=Unit(ref s);
                    int family=choice<.34f?7:choice<.61f?5:choice<.78f?3:choice<.89f?1:2;
                    var rot=Quaternion.FromToRotation(Vector3.up,n)*Quaternion.Euler(0,90*side+8*(Unit(ref s)-.5f),0);
                    var scale=new Vector3(.83f+.29f*Unit(ref s),.73f+.51f*Unit(ref s),d*.76f);
                    var matrix=Matrix4x4.TRS(p-n*.009f,rot,scale);
                    plot.roots[plot.count++]=new Root{matrix=matrix,model=family*Levels,flex=.074f,variation=.9f+.2f*Unit(ref s)};
                    lo=Min(lo,p.y);hi=Max(hi,p.y);
                }
            }
            if(plot.count>0){
                plot.bounds=new Bounds(new Vector3((px+.5f)*Tile,.5f*(lo+hi)+.41f,(pz+.5f)*Tile),
                    new Vector3(Tile+4.95f,hi-lo+4.16f,Tile+4.95f));
            }
        }

        void Fill(Vector3 centre)
        {
            Rays=0;
            int cx=FloorToInt(centre.x/Tile),cz=FloorToInt(centre.z/Tile);
            if(loaded&&cx==previousX&&cz==previousZ)return;
            previousX=cx;previousZ=cz;loaded=false;
            int budget=12;
            for(int ring=0;ring<=Radius;ring++){
                for(int i=-ring;i<=ring;i++)for(int j=-ring;j<=ring;j++){
                    if(Max(Abs(i),Abs(j))!=ring)continue;
                    int x=cx+i,z=cz+j;
                    int key=(x%Side+Side)%Side+Side*((z%Side+Side)%Side);
                    var plot=plots[key];
                    if(plot.x==x&&plot.z==z)continue;
                    if(plot.x==int.MinValue)Plots++;
                    Grow(plot,x,z);
                    if(--budget==0)return;
                }
            }
            loaded=true;
        }

        void Flush(int k)
        {
            int n=counts[k];if(n==0)return;
            Graphics.RenderMeshInstanced(render,cohorts[k],0,batches[k],n);
            counts[k]=0;Batches++;
        }

        bool Add(int k,Matrix4x4 m,float h,int mask)
        {
            if(h<.023f)return false;
            m.m01*=h;m.m11*=h;m.m21*=h;
            if(mask!=0&&!VegetationClip.Visible(frustum,mask,in bounds[k],in m,.45f))return false;
            batches[k][counts[k]++]=m;
            if(counts[k]>=Capacity)Flush(k);
            return true;
        }

        static float Fade(float square,float inner,float outer)
        {
            float t=Clamp01((square-inner)/(outer-inner));
            return 1-t*t*(3-2*t);
        }

        void Paint(Camera cam)
        {
            Drawn=0;Batches=0;
            GeometryUtility.CalculateFrustumPlanes(cam,frustum);
            Vector3 eye=cam.transform.position;
            bool playing=Application.isPlaying;
            bool blowing=playing&&wind>0;
            float time=playing?Time.time:0;
            render=new RenderParams(foliage){camera=cam,shadowCastingMode=ShadowCastingMode.Off,
                receiveShadows=true,lightProbeUsage=LightProbeUsage.Off,motionVectorMode=MotionVectorGenerationMode.Camera};
            for(int i=0;i<plots.Length;i++){
                var plot=plots[i];
                if(plot.count==0)continue;
                int mask=VegetationClip.Crossings(frustum,in plot.bounds);
                if(mask<0)continue;
                for(int j=0;j<plot.count;j++){
                    ref readonly var root=ref plot.roots[j];var m=root.matrix;
                    float a=m.m03-eye.x,b=m.m13-eye.y,c=m.m23-eye.z;
                    float d=a*a+b*b+c*c;
                    if(d>=4761)continue;
                    float sq=d*root.variation;
                    if(sq<1849&&blowing){
                        float squeeze=.64f+.34f*Sin(time*1.52f-m.m03*.382f-m.m23*.138f)
                            +.182f*Sin(time*3.882f+m.m23*.87f-m.m03*.243f);
                        float lean=wind*root.flex*Abs(m.m11)*squeeze*Fade(sq,961,1849);
                        m.m01+=lean;m.m21+=lean*.38f;
                    }
                    // These are additive cohorts, not swapping LOD meshes. The same
                    // distant fans stay present when approaching at a walking pace.
                    bool visible=Add(root.model+2,m,height*Fade(d,2652,4761),mask);
                    if(sq<1296)visible|=Add(root.model+1,m,height*Fade(sq,492,1296),mask);
                    if(sq<256)visible|=Add(root.model,m,height*Fade(sq,88,256),mask);
                    if(visible)Drawn++;
                }
            }
            for(int i=0;i<counts.Length;i++)Flush(i);
        }

        void BeforeCamera(ScriptableRenderContext context,Camera cam)
        {
            if(!ready||!cam||!isActiveAndEnabled)return;
            if(!Application.isPlaying&&(cam==view||cam.cameraType==CameraType.SceneView)){
                // Follow the editable scene when a level artist works off the main camera.
                Fill(cam.transform.position);Paint(cam);
            }
            else if(Application.isPlaying&&(cam==view||cam.cameraType==CameraType.SceneView)){
                if(CreationPassage.Below(cam)){Drawn=Batches=0;return;}
                double start=Time.realtimeSinceStartupAsDouble;
                Paint(cam);
                if(cam==view)UpdateMilliseconds+=(float)((Time.realtimeSinceStartupAsDouble-start)*1000);
            }
        }

        void LateUpdate()
        {
            if(!ready||!view||!Application.isPlaying)return;
            if(CreationPassage.Below(view)){Rays=0;UpdateMilliseconds=0;return;}
            double start=Time.realtimeSinceStartupAsDouble;
            // Per-camera instance draws belong to the frame being rendered.
            // LateUpdate only advances the streamed plant inventory.
            Fill(view.transform.position);
            UpdateMilliseconds=(float)((Time.realtimeSinceStartupAsDouble-start)*1000);
        }
    }
}
