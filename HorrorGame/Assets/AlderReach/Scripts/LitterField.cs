using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    [DisallowMultipleComponent, DefaultExecutionOrder(1500)]
    public sealed class LitterField : MonoBehaviour
    {
        public enum Cover { Soil, Highway, Road, Trail, Gravel, Kerb, Terrace, Court, Span }
        [Serializable]
        public sealed class ReceivingSurface
        {
            public Collider surface;
            public Cover cover;
            public Vector2[] route;
            public float halfWidth;
            public float Margin(float x,float z)
            {
                if(route==null||route.Length<2)return 100;
                float best=99999;
                Vector2 query=new Vector2(x,z);
                for(int i=1;i<route.Length;i++){
                    var d=route[i]-route[i-1];
                    var rel=query-route[i-1];
                    float f=Clamp01(Vector2.Dot(rel,d)/Max(.000001f,d.sqrMagnitude));
                    best=Min(best,(rel-d*f).sqrMagnitude);
                }
                return Sqrt(best)-halfWidth;
            }
        }

        public Camera eye;
        public Mesh[] pieces;
        public Material finish;
        public ReceivingSurface[] surfaces;
        [Range(.2f,1.7f)] public float abundance=1;
        [Range(0,1)] public float wind=1;
        public int Drawn {get;private set;}
        public int Airborne {get;private set;}
        public int Batches {get;private set;}
        public int Plots=>resident.Count;
        public int Probes {get;private set;}

        const float CellSize=4,Radius=21;
        const int Batch=480;
        struct Seed
        {
            uint state;
            public Seed(int x,int z,int i)
            {
                unchecked{
                    state=2190187u+19349663u*(uint)x+73856093u*(uint)z+83492791u*(uint)i;
                    state=(state^(state>>16))*0x7feb352du;
                    state=(state^(state>>15))*0x846ca68bu;
                    state=(state^(state>>16))|1;
                }
            }
            public float Unit(){
                uint s=state;s^=s<<13;s^=s>>17;s^=s<<5;state=s;
                return (s>>8)*(1f/16777216f);
            }
            public float Range(float a,float b)=>a+(b-a)*Unit();
            public int Choice(int count)=>(int)(Unit()*count);
        }
        struct Piece
        {
            public Matrix4x4 matrix;
            public Vector3 point;
            public int mesh;
            public float reach;
        }
        sealed class Plot
        {
            public readonly List<Piece> items=new List<Piece>(108);
            public Bounds bounds;
            public bool fall;
            public Vector3 anchor,windLine,normal;
            public float drift,cycle;
            public int leaf;
        }

        readonly Dictionary<Collider,ReceivingSurface> receiver=new Dictionary<Collider,ReceivingSurface>();
        readonly Dictionary<Vector2Int,Plot> resident=new Dictionary<Vector2Int,Plot>(180);
        readonly List<Vector2Int> remove=new List<Vector2Int>(192);
        readonly List<Vector2Int> pending=new List<Vector2Int>(192);
        readonly Stack<Plot> free=new Stack<Plot>(192);
        readonly Plane[] planes=new Plane[6];
        readonly Vector3 breeze=new Vector3(.935f,0,.354f);
        Vector2Int centre;
        int next;
        bool started;
        Matrix4x4[][] matrices;
        int[] sizes;
        Bounds[] bounds;
        RenderParams parameters;
        AlderGame game;

        void OnEnable()
        {
            if(!Application.isPlaying)return;
            if(!eye||!finish||pieces==null||pieces.Length!=17||surfaces==null||!SystemInfo.supportsInstancing)
            {
                Debug.LogWarning("Windfall requires a camera, the full botanical set and GPU instancing.",this);
                enabled=false;
                return;
            }
            receiver.Clear();
            foreach(var r in surfaces)if(r!=null&&r.surface)receiver[r.surface]=r;
            matrices=new Matrix4x4[pieces.Length][];
            sizes=new int[pieces.Length];
            bounds=new Bounds[pieces.Length];
            for(int i=0;i<pieces.Length;i++){
                matrices[i]=new Matrix4x4[Batch];
                bounds[i]=pieces[i].bounds;
            }
            game=eye.GetComponent<AlderGame>();
            parameters=new RenderParams(finish){
                camera=eye,layer=gameObject.layer,shadowCastingMode=ShadowCastingMode.Off,
                receiveShadows=true,lightProbeUsage=LightProbeUsage.Off,
                motionVectorMode=MotionVectorGenerationMode.Camera
            };
            started=false;
            RenderPipelineManager.beginCameraRendering+=Paint;
        }
        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering-=Paint;
            receiver.Clear();resident.Clear();pending.Clear();free.Clear();remove.Clear();
            matrices=null;sizes=null;started=false;Drawn=Airborne=Batches=0;
        }
        bool Sample(float x,float z,out RaycastHit hit,out ReceivingSurface receiverType)
        {
            Probes++;receiverType=null;
            if(!Physics.Raycast(new Vector3(x,880,z),Vector3.down,out hit,905,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                return false;
            if(hit.normal.y<.682f||!receiver.TryGetValue(hit.collider,out receiverType))return false;
            float y=hit.point.y;
            if(y< -6.34f)return false;
            if(Abs(x-463)<25&&Abs(z-707)<25&&y<7.96f)return false;
            if(receiverType.cover==Cover.Span&&Abs(y)>.23f)return false;
            if(receiverType.cover==Cover.Court&&Abs(x+189)<32&&Abs(z+130)<32&&Abs(y-11)>.17f)return false;
            return true;
        }
        static float Fringe(ReceivingSurface ground,float x,float z)
        {
            if(ground.cover==Cover.Kerb)return 1-Clamp01(Min(Abs(Abs(x)-4.5f),Abs(Abs(x)-7.45f))/.71f);
            if(ground.cover==Cover.Span)return Clamp01((Abs(x)-3.45f)*.63f);
            if(ground.cover==Cover.Soil||ground.cover==Cover.Terrace)return 1;
            if(ground.cover==Cover.Court)return .25f;
            float margin=ground.Margin(x,z);
            return SmoothStep(0,1,InverseLerp(-1.28f,-.1f,margin));
        }
        static float Density(Cover cover,float edge,float patch)
        {
            switch(cover)
            {
                case Cover.Soil: return .29f+.77f*patch;
                case Cover.Terrace:return .35f+.45f*patch;
                case Cover.Kerb:return (.3f+.67f*edge)*(.56f+.82f*patch);
                case Cover.Gravel:return (.31f+.51f*edge)*(.51f+patch);
                case Cover.Trail:return (.39f+.68f*edge)*(.55f+patch);
                case Cover.Court:return (.10f+.52f*patch);
                default:return (.07f+.76f*edge)*(.53f+1.18f*patch);
            }
        }

        static int Pick(ref Seed random,Cover type,float edge,bool drift)
        {
            bool woods=type==Cover.Soil||type==Cover.Trail||type==Cover.Gravel;
            float odds=random.Unit();
            if(type==Cover.Terrace&&odds<.375f)return 15+random.Choice(2);
            if(odds<(drift?.819f:woods?.505f:.707f)){
                int family=random.Unit()<(woods?.436f:.565f)?0:4;
                return family+random.Choice(4);
            }
            if(odds<.648f&&woods)return random.Unit()<.49f?12:random.Unit()<.63f?13:14;
            if(odds<.81f)return 8+random.Choice(2);
            if(odds<.85f&&edge>.38f)return random.Unit()<.52f?10:11;
            if(odds<.898f)return random.Unit()<.72f?8:12;
            if(odds<.943f)return woods?11:14;
            return random.Unit()<.74f?15:16;
        }

        bool Contact(Vector3 target,float tolerance)
        {
            if(!Sample(target.x,target.z,out var foot,out _))return false;
            return Abs(foot.point.y-target.y)<=tolerance;
        }

        void Place(Plot plot,ReceivingSurface s,RaycastHit hit,ref Seed random,float edge,bool drift)
        {
            int n=Pick(ref random,s.cover,edge,drift);
            float scale=random.Range(.67f,1.29f);
            if(n<8)scale*=1.115f;
            if(n==10)scale*=random.Range(.76f,1.28f);
            float angle=random.Range(0,360);
            if(drift&&random.Unit()<.58f)angle=random.Range(32,105);
            var normal=hit.normal;
            var q=Quaternion.FromToRotation(Vector3.up,normal)*Quaternion.AngleAxis(angle,Vector3.up);
            Vector3 p=hit.point;
            if(n==10||n==9||n==8||n==11||n==12){
                float half=(n==10?.423f:n==9?.189f:.13f)*scale;
                var offset=q*Vector3.forward*half;
                float error=n==10?.041f:.019f;
                if(!Contact(p-offset,error)||!Contact(p+offset,error))return;
            }else if(n<8&&((s.cover==Cover.Kerb&&edge>.69f)||normal.y<.94f)){
                Vector3 offset=q*Vector3.forward*((n<4?.086f:.065f)*scale);
                if(!Contact(p+offset,.014f)||!Contact(p-offset,.014f))return;
            }
            float baseLift=n<8?random.Range(.0006f,.0022f):.0007f;
            if(drift&&n<8)baseLift+=random.Range(0,.0018f);
            p+=normal*baseLift;
            float range=n==10?21:n<4?18:n==9||n==11||n==12?17:n<8?15:12;
            range*=random.Range(.82f,1.035f);
            var size=new Vector3(scale*random.Range(.82f,1.12f),scale*random.Range(.83f,1.19f),scale);
            plot.items.Add(new Piece{point=p,matrix=Matrix4x4.TRS(p,q,size),mesh=n,reach=range});
            plot.bounds.Encapsulate(p);

            if(!plot.fall&&n<8&&!drift&&normal.y>.96f&&random.Unit()<.215f){
                Vector3 tangent=Vector3.ProjectOnPlane(breeze,normal).normalized;
                Vector3 peak=p-tangent*2.2f+Vector3.up*4.5f;
                if(!Contact(p-tangent*.19f,.012f)||Physics.Linecast(peak,p+Vector3.up*.07f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                    return;
                plot.fall=true;plot.anchor=p;plot.windLine=tangent;plot.normal=normal;
                plot.leaf=random.Choice(8);plot.cycle=random.Range(17f,31f);
                plot.drift=random.Range(0,plot.cycle);
                plot.bounds.Encapsulate(peak);
            }
        }

        void Populate(Vector2Int id,Plot plot)
        {
            plot.fall=false;plot.items.Clear();
            int samples=RoundToInt(41*abundance);
            float x0=id.x*CellSize,z0=id.y*CellSize;
            plot.bounds=new Bounds(new Vector3(x0+CellSize*.5f,eye.transform.position.y-1.6f,z0+CellSize*.5f),new Vector3(4,.4f,4));
            for(int i=0;i<samples;i++){
                var rng=new Seed(id.x,id.y,i+7);
                float x=x0+rng.Unit()*CellSize,z=z0+rng.Unit()*CellSize;
                if(!Sample(x,z,out var hit,out var s))continue;
                float edge=Fringe(s,x,z);
                float flow=.61f*PerlinNoise(x*.33f+313,z*.254f+293)+.39f*PerlinNoise(x*.091f+123,z*.137f+681);
                float patch=SmoothStep(0,1,InverseLerp(.34f,.654f,flow));
                if(rng.Unit()>Density(s.cover,edge,patch))continue;
                Place(plot,s,hit,ref rng,edge,false);
                if(rng.Unit()>.057f+patch*.27f+edge*.077f)continue;
                int extra=1+rng.Choice(5);
                for(int a=0;a<extra;a++){
                    float along=rng.Range(-.38f,.38f);
                    float xx=x+along*.935f+rng.Range(-.116f,.116f),zz=z+along*.354f+rng.Range(-.114f,.114f);
                    if(!Sample(xx,zz,out var near,out var surface)||Abs(near.point.y-hit.point.y)>.25f)continue;
                    Place(plot,surface,near,ref rng,edge,true);
                }
            }

            // Inlets trap maple leaves in a narrow, intermittent strip that the
            // broad forest distribution would almost never sample by chance.
            if(id.x==1||id.x==-2){
                int side=id.x==1?1:-1;
                for(int clump=0;clump<4;clump++){
                    var rng=new Seed(id.x,id.y,225+clump);
                    float z=z0+clump+rng.Range(.09f,.91f);
                    if(z< -115||z>309||(z>170&&z<270)||Abs(z+31)<3.2f||Abs(z+77)<3.2f)continue;
                    float wet=PerlinNoise(53.14f+z*.316f,171.9f+side*.46f);
                    int count=RoundToInt(13*abundance*SmoothStep(0,1,InverseLerp(.34f,.682f,wet)));
                    for(int j=0;j<count;j++){
                        float x=side*rng.Range(4.208f,4.484f);
                        if(!Sample(x,z+rng.Range(-.376f,.376f),out var h,out var cover))continue;
                        Place(plot,cover,h,ref rng,1,true);
                    }
                }
            }
            plot.bounds.Expand(1.4f);
        }

        void Shift(Vector2Int cell)
        {
            centre=cell;pending.Clear();remove.Clear();next=0;
            foreach(var pair in resident)if((pair.Key-cell).sqrMagnitude>40)remove.Add(pair.Key);
            foreach(var id in remove){free.Push(resident[id]);resident.Remove(id);}
            for(int j=-6;j<=6;j++)for(int i=-6;i<=6;i++){
                if(i*i+j*j>40)continue;
                var id=cell+new Vector2Int(i,j);
                if(!resident.ContainsKey(id))pending.Add(id);
            }
            pending.Sort(Order);
        }
        int Order(Vector2Int a,Vector2Int b)=>(a-centre).sqrMagnitude.CompareTo((b-centre).sqrMagnitude);
        void Flush(int n)
        {
            if(sizes[n]==0)return;
            Graphics.RenderMeshInstanced(parameters,pieces[n],0,matrices[n],sizes[n]);
            sizes[n]=0;Batches++;
        }
        void Add(int n,Matrix4x4 matrix)
        {
            if(sizes[n]==Batch)Flush(n);
            matrices[n][sizes[n]++]=matrix;Drawn++;
        }
        static void Shrink(ref Matrix4x4 m,float amount)
        {
            m.m00*=amount;m.m10*=amount;m.m20*=amount;
            m.m01*=amount;m.m11*=amount;m.m21*=amount;
            m.m02*=amount;m.m12*=amount;m.m22*=amount;
        }
        void Fall(Plot plot,Vector3 eyePos,float time)
        {
            float t=Repeat(time+plot.drift,plot.cycle);
            if(t>7.8f||(plot.anchor-eyePos).sqrMagnitude>Radius*Radius)return;
            float f=Clamp01(t/3.3f),k=1-f;
            float flutter=Sin(f*PI);
            var tangent=plot.windLine;
            var side=Vector3.Cross(plot.normal,tangent);
            Vector3 position=plot.anchor+tangent*(-2.04f*k-.158f*Pow(Clamp01(1-(t-3.3f)/.64f),2))
                +Vector3.up*(4.5f*k+.117f*flutter*Sin(9*t+plot.drift))
                +side*(.288f*flutter*Sin(4.3f*t+plot.drift));
            if(t>3.3f&&t<3.94f)position+=plot.normal*(.014f*Abs(Sin((t-3.3f)*PI/.64f)));
            float size=.86f*wind*SmoothStep(0,1,Clamp01(t*2.6f))*SmoothStep(0,1,Clamp01((7.8f-t)*.58f));
            if(size<.03f)return;
            float stumble=SmoothStep(0,1,Clamp01(k*3.5f));
            var rotation=Quaternion.FromToRotation(Vector3.up,plot.normal)*Quaternion.Euler(
                stumble*Sin(t*8.3f)*64,plot.drift*120-266*k,stumble*Sin(t*6.87f+plot.drift)*97);
            Add(plot.leaf,Matrix4x4.TRS(position,rotation,Vector3.one*size));
            if(k>.04f)Airborne++;
        }

        void LateUpdate()
        {
            if(!eye||!eye.isActiveAndEnabled||matrices==null)return;
            if(CreationPassage.Below(eye)){Probes=0;return;}
            Vector3 at=eye.transform.position;
            var cell=new Vector2Int(FloorToInt(at.x/CellSize),FloorToInt(at.z/CellSize));
            bool moved=!started||(cell-centre).sqrMagnitude>9;
            if(!started||centre!=cell)Shift(cell);
            started=true;Probes=0;
            int jobs=moved?13:4;
            while(next<pending.Count&&jobs-->0){
                var id=pending[next++];
                var plot=free.Count==0?new Plot():free.Pop();
                Populate(id,plot);resident.Add(id,plot);
            }
        }
        void Paint(ScriptableRenderContext context,Camera camera)
        {
            if(camera!=eye||!started||matrices==null||!isActiveAndEnabled)return;
            Drawn=Airborne=Batches=0;
            if(CreationPassage.Below(camera))return;
            var at=eye.transform.position;
            GeometryUtility.CalculateFrustumPlanes(eye,planes);
            float now=game&&game.Session&&game.Session.IsListening?(float)game.Session.ServerTime.Time:Time.time;
            foreach(var pair in resident){
                var plot=pair.Value;
                int mask=VegetationClip.Crossings(planes,in plot.bounds);
                if(mask<0)continue;
                if(plot.fall&&wind>.001f)Fall(plot,at,now);
                foreach(var item in plot.items){
                    var d=item.point-at;
                    float distance=d.sqrMagnitude,reach=item.reach;
                    if(distance>=reach*reach)continue;
                    var matrix=item.matrix;
                    float taper=Clamp01((reach-Sqrt(distance))*.33f);
                    if(taper<1)Shrink(ref matrix,taper);
                    if(mask!=0&&!VegetationClip.Visible(planes,mask,in bounds[item.mesh],in matrix,.14f))continue;
                    Add(item.mesh,matrix);
                }
            }
            for(int i=0;i<sizes.Length;i++)Flush(i);
        }
    }
}
