using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    // Compact ground survey. Each plant was snapped to the actual watershed
    // collider in the authoring scene, rejecting roads, structures and water.
    [DefaultExecutionOrder(818), DisallowMultipleComponent]
    public sealed class Roadside : MonoBehaviour
    {
        const int Tile=12, Sides=3, Levels=3, Vertices=2*Sides*Levels;
        const float Range=57;
        sealed class Bed
        {
            public readonly List<Root> roots=new List<Root>(72);
            public Vector3 center;
            public int slot=-1;
        }
        struct Root
        {
            public Vector3 soil;
            public float height,angle;
            public int tile;
        }
        sealed class Plot
        {
            public Mesh mesh;
            public MeshRenderer renderer;
            public Bed bed;
            public Vector3[] rest, vertices, pressure;
            public int vertexCount;
            public bool bending, sunlit;
        }
        public int Planted { get; private set; }
        public int Active { get; private set; }
        public int Bent { get; private set; }
        readonly Dictionary<Vector2Int,Bed> grid=new Dictionary<Vector2Int,Bed>();
        readonly List<Plot> plots=new List<Plot>(104);
        readonly Vector3[] step=new Vector3[AlderGame.PlayerLimit];
        readonly Plane[] clip=new Plane[6];
        // Grow is synchronous. Reuse the build scratch between beds and keep
        // just the rest pose, bend state and active prefix on each live plot.
        Vector3[] normals;
        Vector2[] tex;
        int[] index;
        int walkers;
        AlderGame game;
        Camera view;
        Material leaf;
        GameObject container;
        Vector3 focus;

        void Start()
        {
            view=GetComponent<Camera>();game=GetComponent<AlderGame>();
            var packed=Resources.Load<TextAsset>("Breakwater/Roots");
            leaf=Resources.Load<Material>("Breakwater/Blackberry");
            if(!game||!view||!leaf||!packed){enabled=false;return;}
            using var bytes=new MemoryStream(packed.bytes,false);
            using var stream=new BinaryReader(bytes);
            int n=stream.ReadInt32();
            if(n<1||bytes.Length!=4L+14L*n){enabled=false;return;}
            var seed=new System.Random(6701);
            for(int j=0;j<n;j++){
                Vector3 p=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
                float h=stream.ReadByte()/180f;
                int type=stream.ReadByte();
                var key=new Vector2Int(FloorToInt(p.x/Tile),FloorToInt(p.z/Tile));
                if(!grid.TryGetValue(key,out var bed)){
                    bed=new Bed{center=new Vector3((key.x+.5f)*Tile,0,(key.y+.5f)*Tile)};
                    grid.Add(key,bed);
                }
                bed.roots.Add(new Root{soil=p,height=h,tile=type,angle=(float)seed.NextDouble()*2*PI});
            }
            Planted=n;
            container=new GameObject("Roadside   /   blackberry, sedge and curled dock"){hideFlags=HideFlags.DontSave};
            focus=new Vector3(1e4f,1e4f,1e4f);
        }
        void OnEnable(){if(container)container.SetActive(true);}
        void OnDisable(){if(container)container.SetActive(false);}
        void OnDestroy(){
            if(container)Destroy(container);
            foreach(var plot in plots)if(plot.mesh)Destroy(plot.mesh);
        }

        Plot Reserve()
        {
            for(int i=0;i<plots.Count;i++)if(plots[i].bed==null)return plots[i];
            var entity=new GameObject("Rain verge");
            entity.transform.SetParent(container.transform,false);
            var mesh=new Mesh{name="Hollow stems and toothed leaflets",hideFlags=HideFlags.DontSave};
            mesh.MarkDynamic();
            entity.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rd=entity.AddComponent<MeshRenderer>();
            rd.sharedMaterial=leaf;rd.lightProbeUsage=LightProbeUsage.Off;
            rd.motionVectorGenerationMode=MotionVectorGenerationMode.Camera;
            rd.reflectionProbeUsage=ReflectionProbeUsage.Off;
            var plot=new Plot{mesh=mesh,renderer=rd};
            plots.Add(plot);
            return plot;
        }

        // The base stays planted. The curved sheets form a hollow rosette
        // with upward-biased leaf normals, including at grazing angles.
        void Grow(Bed bed)
        {
            var plot=Reserve();
            plot.bed=bed;
            bed.slot=plots.IndexOf(plot);
            int n=bed.roots.Count;
            int capacity=Mathf.NextPowerOfTwo(n);
            int count=plot.vertexCount=n*Vertices;
            if(plot.pressure==null||plot.pressure.Length<n){
                plot.pressure=new Vector3[capacity];
                plot.rest=new Vector3[capacity*Vertices];
                plot.vertices=new Vector3[capacity*Vertices];
            }else System.Array.Clear(plot.pressure,0,n);
            if(normals==null||normals.Length<count){
                normals=new Vector3[capacity*Vertices];
                tex=new Vector2[capacity*Vertices];
                index=new int[capacity*Sides*(Levels-1)*6];
            }
            var rest=plot.rest;
            int u=0,b=0;
            foreach(var root in bed.roots){
                float h=root.height;
                Vector3 p=root.soil-Vector3.up*(.022f+h*.06f);
                for(int i=0;i<Sides;i++){
                    float angle=root.angle+i*2.095f;
                    var baseDir=new Vector3(Cos(angle),0,Sin(angle));
                    var axis=Vector3.Cross(Vector3.up,baseDir);
                    float height=h*(1+.14f*Sin(3.7f*angle));
                    float width=h*(.96f+.17f*Cos(7*angle));
                    int id=(i==2&&root.tile>=6&&root.tile<=13)?(root.tile%2==0?1:3):root.tile;
                    var normal=(baseDir*.49f+Vector3.up*.87f).normalized;
                    var left=(normal-axis*.22f).normalized;
                    var right=(normal+axis*.22f).normalized;
                    for(int j=0;j<Levels;j++){
                        float t=(float)j/(Levels-1);
                        var center=p+Vector3.up*height*t+baseDir*(h*(.042f-.191f*t*t));
                        var span=axis*(width*(.43f+.11f*t));
                        for(int k=0;k<2;k++){
                            rest[u]=center+span*(k==0?-1:1);
                            normals[u]=k==0?left:right;
                            tex[u++]=new Vector2((id%4+k*.99f+.005f)*.25f,(id/4+t*.99f+.005f)*.25f);
                        }
                        if(j==0)continue;
                        index[b++]=u-4;index[b++]=u-3;index[b++]=u-1;
                        index[b++]=u-4;index[b++]=u-1;index[b++]=u-2;
                    }
                }
            }
            var mesh=plot.mesh;
            mesh.Clear();
            var format=count>=65535?IndexFormat.UInt32:IndexFormat.UInt16;
            if(mesh.indexFormat!=format)mesh.indexFormat=format;
            mesh.SetVertices(rest,0,count);
            mesh.SetNormals(normals,0,count);
            mesh.SetUVs(0,tex,0,count);
            mesh.SetTriangles(index,0,b,0);
            mesh.RecalculateTangents();
            var box=mesh.bounds;box.Expand(1.8f);mesh.bounds=box;
            System.Array.Copy(rest,plot.vertices,count);
            plot.renderer.shadowCastingMode=ShadowCastingMode.Off;
            plot.renderer.enabled=true;plot.bending=plot.sunlit=false;
        }

        void Populate(Vector3 eye)
        {
            focus=eye;
            const float hide=(Range+12)*(Range+12);
            foreach(var plot in plots){
                if(plot.bed==null)continue;
                var delta=plot.bed.center-eye;
                if(delta.x*delta.x+delta.z*delta.z<hide)continue;
                plot.renderer.enabled=false;
                plot.bed.slot=-1;
                plot.bed=null;
            }
            int x=FloorToInt(eye.x/Tile),z=FloorToInt(eye.z/Tile);
            const int cells=6;
            for(int i=-cells;i<=cells;i++)for(int j=-cells;j<=cells;j++){
                if(!grid.TryGetValue(new Vector2Int(x+i,z+j),out var bed)||bed.slot>=0)continue;
                var d=bed.center-eye;
                if(d.x*d.x+d.z*d.z<Range*Range)Grow(bed);
            }
        }

        void Track(ReachPlayer walker)
        {
            if(walkers==step.Length||!walker||walker.Seated||walker.InHouse||walker.Incapacitated)return;
            step[walkers++]=walker.transform.position;
        }
        void LateUpdate()
        {
            if(!container||!view||!view.enabled)return;
            Vector3 eye=transform.position;
            if((eye-focus).sqrMagnitude>7)Populate(eye);
            walkers=0;Track(game.Local);
            var session=game.Session;
            if(session&&session.IsListening&&session.SpawnManager!=null)
                foreach(var obj in session.SpawnManager.SpawnedObjectsList)
                    if(obj&&obj.TryGetComponent<ReachPlayer>(out var p)&&p!=game.Local)Track(p);
            float time=game.inquiry?game.inquiry.Clock:Time.time;
            GeometryUtility.CalculateFrustumPlanes(view,clip);
            Active=Bent=0;
            foreach(var plot in plots){
                if(plot.bed==null)continue;
                var bounds=plot.mesh.bounds;
                float d=bounds.SqrDistance(eye);
                Active+=plot.bed.roots.Count;
                // Let nearby leaves break up torch and porch shadows without
                // feeding distant grass into every light's shadow atlas.
                bool shadows=d<(plot.sunlit?19*19:15*15);
                if(shadows!=plot.sunlit){
                    plot.renderer.shadowCastingMode=shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
                    plot.sunlit=shadows;
                }
                if(d>21*21){
                    if(plot.bending){
                        plot.mesh.SetVertices(plot.rest,0,plot.vertexCount,MeshUpdateFlags.DontRecalculateBounds);
                        plot.bending=false;
                    }
                    continue;
                }
                if(!GeometryUtility.TestPlanesAABB(clip,bounds))continue;
                if(d>64&&(Time.frameCount+plot.bed.slot)%(d>196?3:2)!=0)continue;
                Bend(plot,time);
            }
        }

        void Bend(Plot plot,float time)
        {
            // Spring back more slowly than the stem is brushed aside. Only
            // manipulate nearby foliage. Roots, navigation and aim never move.
            var roots=plot.bed.roots;
            float touch=1-Exp(-Time.deltaTime*23);
            float lift=1-Exp(-Time.deltaTime*5.3f);
            for(int j=0;j<roots.Count;j++){
                var stalk=roots[j];
                var p=stalk.soil;
                float phase=time*1.83f-p.x*.64f-p.z*.33f;
                float sway=.079f+.039f*Sin(phase)+.026f*Sin(phase*1.78f+stalk.angle);
                var wind=new Vector3(sway,0,sway*.38f)*stalk.height;
                Vector3 force=Vector3.zero;
                for(int k=0;k<walkers;k++){
                    var delta=p-step[k];
                    if(Abs(delta.y)>.41f)continue;
                    delta.y=0;
                    float r=delta.sqrMagnitude;
                    if(r>.42f)continue;
                    float strength=1-SmoothStep(0,1,InverseLerp(.04f,.42f,r));
                    force+=(delta.normalized*.64f-Vector3.up*.56f)*(strength*stalk.height);
                    Bent++;
                }
                float response=force.sqrMagnitude>.0001f?touch:lift;
                var pressure=plot.pressure[j]=Vector3.Lerp(plot.pressure[j],force,response);
                int start=j*Vertices;
                var pull=wind+pressure;
                var bend=pull*.31f;
                for(int side=0;side<Sides;side++){
                    int b=start+side*6;
                    plot.vertices[b+2]=plot.rest[b+2]+bend;
                    plot.vertices[b+3]=plot.rest[b+3]+bend;
                    plot.vertices[b+4]=plot.rest[b+4]+pull;
                    plot.vertices[b+5]=plot.rest[b+5]+pull;
                }
            }
            plot.mesh.SetVertices(plot.vertices,0,plot.vertexCount,MeshUpdateFlags.DontRecalculateBounds);
            plot.bending=true;
        }
    }
}
