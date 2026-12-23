using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    // World-space trajectories, batched into two dynamic meshes and one spray system.
    // A single ray at birth clips the *whole* falling trajectory against the scene.
    // No per-frame ray for every drop; neither the roof nor camera motion moves the rain.
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed partial class DownpourField : MonoBehaviour
    {
        [Serializable] public struct Eave { public Vector3 a,b; public float rate; }
        public Eave[] eaves;
        public Material fall, droplets, rings;
        public bool Ready=>enabled&&fall&&droplets&&rings&&eaves!=null;
        public int Streaks {get;private set;}
        public int VisibleRings {get;private set;}
        public int Spray=>spray?spray.particleCount:0;
        public int Runoff {get;private set;}
        public int Impacts {get;private set;}
        public int Sampling {get;private set;}
        public bool Sheltered {get;private set;}
        public float FollowError=>root?Vector3.Distance(last,transform.position):0;
        public float UpdateMilliseconds {get; private set;}

        // Near rain is thickest by volume. Mid and far lanes subtend less than one
        // degree even at their closest and carry storm depth into the tree line.
        const int Near=4944, Middle=7680, Distant=3488, Total=Near+Middle+Distant;
        const int EaveDrops=414, RingSlots=188, Segments=16;
        struct Drop
        {
            public Vector3 start, velocity, point, normal;
            public float age, end, width, shutter;
            public int grade;
            public bool hit, glazable;
        }
        // Keep birth order (including the extra RNG draw for a fresh field).
        // Resolve the duration only once the entire batch has hit the scene.
        struct Birth
        {
            public int index;
            public float speed;
            public bool first;
        }
        struct Ring
        {
            public Vector3 center, tangent, bitangent, normal;
            public float age,span,radius;
        }
        sealed class Batch
        {
            public readonly Mesh mesh;
            public readonly MeshRenderer renderer;
            public readonly Vector3[] pos,norm;
            public readonly Vector4[] tangents;
            public readonly Vector2[] uv;
            public readonly int[] indices;
            int capacity;
            readonly bool ring;
            public Batch(string label,Transform root,Material material,int count,bool loop)
            {
                var go=new GameObject(label);
                go.transform.SetParent(root,false);
                go.layer=root.gameObject.layer;
                mesh=new Mesh{name=label,hideFlags=HideFlags.DontSave};
                mesh.MarkDynamic();
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                renderer=go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=material;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                renderer.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;

                renderer.lightProbeUsage=LightProbeUsage.Off;
                renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
                renderer.enabled=false;
                ring=loop;
                int verts=loop?count*Segments*2:count*4;
                pos=new Vector3[verts];norm=new Vector3[verts];
                uv=new Vector2[verts];tangents=new Vector4[verts];
                indices=new int[loop?count*6*Segments:count*6];
                for(int n=0;n<indices.Length/6;n++)
                {
                    int a=loop?n*2:n*4;
                    int b=loop?a+((n+1)%Segments==0?2-2*Segments:2):a+2;
                    int j=n*6;
                    indices[j]=a;indices[j+1]=a+1;indices[j+2]=loop?b+1:b;
                    indices[j+3]=a;indices[j+4]=loop?b+1:b;indices[j+5]=loop?b:a+3;
                }
            }

            // The topology never changes. Grow by whole groups of quads/rings
            // and upload only the populated prefix of the two dynamic streams.
            void Reserve(int size)
            {
                if(capacity>=size)return;
                int step=ring?512:2048;
                capacity=Min(pos.Length,((size+step-1)/step)*step);
                if(capacity>65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertexBufferParams(capacity,
                    new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3,0),
                    new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2,1));
                mesh.SetIndices(indices,0,ring?capacity*3:capacity*3/2,MeshTopology.Triangles,0,false);
            }
            public void Draw(int size,int faces,bool geometry)
            {
                if(size==0){renderer.enabled=false;return;}
                if(geometry)
                {
                    // Lit material fallback when the custom shader is unsupported.
                    capacity=0;
                    if(size>65535)mesh.indexFormat=IndexFormat.UInt32;
                    mesh.Clear(false);
                    mesh.SetVertices(pos,0,size);
                    mesh.SetNormals(norm,0,size);
                    mesh.SetTangents(tangents,0,size);
                    mesh.SetUVs(0,uv,0,size);
                    mesh.SetIndices(indices,0,faces,MeshTopology.Triangles,0,true);
                }
                else
                {
                    Reserve(size);
                    const MeshUpdateFlags upload=MeshUpdateFlags.DontRecalculateBounds|MeshUpdateFlags.DontNotifyMeshUsers;
                    mesh.SetVertexBufferData(pos,0,0,size,0,upload);
                    mesh.SetVertexBufferData(uv,0,0,size,1,upload);
                    // Refit to the live vertices only. Unused buffer capacity
                    // must not shift the sorting center of translucent geometry.
                    mesh.SetSubMesh(0,new SubMeshDescriptor(0,faces){firstVertex=0,vertexCount=size});
                    mesh.bounds=mesh.GetSubMesh(0).bounds;
                }
                renderer.enabled=true;
            }
        }

        uint seed=0x661ea8ad;
        float Rand()
        {
            seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
            return (seed&0x00ffffff)/16777216f;
        }
        float Range(float lo,float hi)=>lo+(hi-lo)*Rand();
        Vector3 planar(float angle)=>new Vector3(Cos(angle),0,Sin(angle));
        readonly Vector2[] arcs=new Vector2[Segments];
        GameObject root;
        Drop[] shower,drips;
        Birth[] births;
        NativeArray<RaycastCommand> rays;
        NativeArray<RaycastHit> contacts;
        QueryParameters rainQuery;
        PhysicsScene rainScene;
        int birthCount;
        Ring[] ripples;
        float[] edgeBudget;
        Batch sheets,waves;
        ParticleSystem spray;
        int dropHead,ringHead;
        float shelterTimer,impactBudget,stormClock;
        Vector3 eye,forward,right,sky,wind,last;
        float tanX,tanY,strength;
        LayerMask mask;
        bool reset=true;
        Camera observer;
        DarkHours hours;
        AlderGame session;
        Material rainLight,waveLight;
        readonly Vector4[] street=new Vector4[4];
        readonly float[] cost=new float[4];

        // A fixed-size light list shared by both meshes. All lookup and
        // intensity work is per frame, never per drop on the main thread.
        void LightWater()
        {
            if(!rainLight)return;
            Array.Clear(street,0,street.Length);
            for(int i=0;i<cost.Length;i++)cost[i]=80*80;
            if(hours)foreach(var circuit in hours.circuits){
                if(!circuit.street||circuit.failed)continue;
                var light=circuit.source;
                if(!light||!light.isActiveAndEnabled)continue;
                float intensity=light.intensity;
                if(intensity<1)continue;
                var p=light.transform.position;
                float d=(p-eye).sqrMagnitude;
                int j=street.Length-1;
                if(d>=cost[j])continue;
                while(j>0&&d<cost[j-1]){
                    street[j]=street[j-1];cost[j]=cost[j-1];j--;
                }
                cost[j]=d;
                street[j]=new Vector4(p.x,p.y,p.z,intensity/16000);
            }
            LocalLamps();
            Vector4 bezel=Vector4.zero,cone=new Vector4(0,0,0,.7f);
            var torch=session&&session.Local?session.Local.beam:null;
            if(torch&&torch.isActiveAndEnabled){
                bezel=torch.transform.position;
                bezel.w=Clamp01(Sqrt(torch.intensity/12000f));
                cone=torch.transform.forward;cone.w=Cos(torch.spotAngle*Deg2Rad*.5f);
            }
            SetWater(rainLight,bezel,cone);
            SetWater(waveLight,bezel,cone);
        }

        void SetWater(Material surface,Vector4 bezel,Vector4 cone)
        {
            surface.SetVectorArray("_Street",street);
            surface.SetVector("_Bezel",bezel);
            surface.SetVector("_Beam",cone);
            surface.SetFloat("_Night",hours?hours.Darkness:0);
        }

        void Init()
        {
            observer=GetComponent<Camera>();
            hours=GetComponent<DarkHours>();
            session=GetComponent<AlderGame>();
            var shader=Resources.Load<Shader>("Downpour/Glints");
            if(shader&&shader.isSupported){
                rainLight=new Material(shader){name="Rain / backlit",hideFlags=HideFlags.HideAndDontSave};
                waveLight=new Material(shader){name="Rain / wave fronts",hideFlags=HideFlags.HideAndDontSave};
                waveLight.SetFloat("_Wave",1);
            }
            root=new GameObject("Air and surface water • local weather"){hideFlags=HideFlags.DontSave,layer=gameObject.layer};
            shower=new Drop[Total];drips=new Drop[EaveDrops];ripples=new Ring[RingSlots];
            births=new Birth[Total];
            if(!rays.IsCreated)
                rays=new NativeArray<RaycastCommand>(Total,Allocator.Persistent,NativeArrayOptions.UninitializedMemory);
            if(!contacts.IsCreated)
                contacts=new NativeArray<RaycastHit>(Total,Allocator.Persistent,NativeArrayOptions.UninitializedMemory);
            PrepareRoofs();
            eaves=RainSkin.WithRailCaps(eaves);
            edgeBudget=new float[eaves.Length];
            sheets=new Batch("Wind-driven rain and gutter runoff",root.transform,rainLight?rainLight:fall,Total+EaveDrops+LipLimit,false);
            waves=new Batch("Pavement • raindrop wave fronts",root.transform,waveLight?waveLight:rings,RingSlots,true);
            for(int j=0;j<Segments;j++)
            {
                // Positive Y normal for the outward-facing annulus.
                float a=-2*PI*j/Segments;
                arcs[j]=new Vector2(Cos(a),Sin(a));
            }
            var go=new GameObject("Alder Rain Impacts");
            go.layer=gameObject.layer;
            go.transform.SetParent(root.transform,false);
            spray=go.AddComponent<ParticleSystem>();
            spray.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=spray.main;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.startLifetime=.14f;
            main.startSpeed=0;
            main.startSize=.012f;
            main.maxParticles=720;
            main.gravityModifier=1.25f;
            main.playOnAwake=false;
            main.loop=true;
            main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
            var shape=spray.shape;shape.enabled=false;
            var emission=spray.emission;emission.enabled=false;
            var rd=go.GetComponent<ParticleSystemRenderer>();
            rd.sharedMaterial=droplets;
            rd.renderMode=ParticleSystemRenderMode.Stretch;
            rd.velocityScale=.009f;rd.lengthScale=1.08f;
            rd.maxParticleSize=.011f;
            rd.shadowCastingMode=ShadowCastingMode.Off;
            rd.receiveShadows=false;
            rd.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            spray.Play(false);
            reset=true;
        }

        public void ResetAfterTravel()=>reset=true;
        public void Clear()
        {
            if(rays.IsCreated)rays.Dispose();
            if(contacts.IsCreated)contacts.Dispose();
            births=null;
            if(!root)return;
            RestoreRoofs();
            if(rainLight)Destroy(rainLight);
            if(waveLight)Destroy(waveLight);
            rainLight=waveLight=null;
            if(sheets!=null)Destroy(sheets.mesh);
            if(waves!=null)Destroy(waves.mesh);
            root.SetActive(false);
            Destroy(root);
            root=null;sheets=waves=null;spray=null;
            shower=drips=null;ripples=null;edgeBudget=null;
            Streaks=VisibleRings=Runoff=Impacts=0;
            reset=true;
        }
        void OnDisable()=>Clear();
        bool Frustum(Vector3 p,float radius)
        {
            var delta=p-eye;
            float z=Vector3.Dot(delta,forward);
            return z>-.04f&&Abs(Vector3.Dot(delta,right))<=radius+z*tanX
                &&Abs(Vector3.Dot(delta,sky))<=radius+z*tanY;
        }
        bool Probe(Vector3 source,Vector3 direction,float len,out RaycastHit contact)
        {
            Sampling++;
            return Physics.Raycast(source,direction,out contact,len,mask,QueryTriggerInteraction.Ignore);
        }

        void Spawn(ref Drop d,int index,int tier,bool first,float carry)
        {
            float inner=tier==0?.46f:tier==1?9:26;
            float outer=tier==0?11.8f:tier==1?33:68;
            var offset=planar(2*PI*Rand())*Sqrt(Lerp(inner*inner,outer*outer,Rand()));
            float ceiling=tier==0?13:tier==1?20:34;
            float speed=Range(11.8f,17.5f);
            d.velocity=Vector3.down*speed+wind*Range(.79f,1.24f)
                +new Vector3(Range(-.29f,.29f),0,Range(-.44f,.44f));
            d.start=eye+offset-d.velocity*(ceiling/speed);
            float length=d.velocity.magnitude;
            d.end=(ceiling+(tier==0?7:tier==1?16:31))/speed;
            // A roof, rock, vehicle or tree terminates this trajectory before
            // anything below can receive an impact; back walls catch slanted rain.
            // Physics.Raycast normalizes the supplied direction. Keep the same
            // two normalization steps so grazing roof contacts agree.
            var direction=d.velocity/length;
            rays[birthCount]=new RaycastCommand(rainScene,d.start,direction.normalized,rainQuery,d.end*length);
            births[birthCount++]=new Birth{index=index,speed=length,first=first};
            d.age=first?Rand():carry;
            d.width=Range(.72f,1.19f)*(tier==0?.009f:tier==1?.023f:.047f);
            d.shutter=Range(.0078f,.018f)*(tier==0?1:tier==1?1.28f:1.64f);
            d.grade=tier==0?(int)Range(2,8):tier==1?(int)Range(1,7):(int)Range(0,5);
        }

        // Recover the subpixel highlight that temporal history tends to lose
        // on fast moving rain. The exact same clipped world-space mesh supplies
        // both the soft exposure and the glint. Neither can cross a roof.
        static readonly int Shutter=Shader.PropertyToID("_ARShutter");
        internal void Highlights(CommandBuffer cmd)
        {
            if(!rainLight||!isActiveAndEnabled||!root||sheets==null||!sheets.renderer.enabled||Streaks<=0)return;
            cmd.SetGlobalFloat(Shutter,1);
            cmd.DrawRenderer(sheets.renderer,rainLight,0,0);
            cmd.SetGlobalFloat(Shutter,0);
        }

        bool useGlints;
        void Strand(Vector3 p,Vector3 tail,float width,int grade,bool visible=false)
        {
            var delta=p-eye;
            if(delta.sqrMagnitude<.23f||(!visible&&!Frustum(p,.63f)))return;
            Vector3 cross=Vector3.Cross(delta,tail);
            if(cross.sqrMagnitude<.000003f*delta.sqrMagnitude)return;
            Vector3 across=cross.normalized;
            Vector3 half=across*(width*.5f);
            int n=Streaks++*4;
            sheets.pos[n]=p-half;
            sheets.pos[n+1]=p+half;
            sheets.pos[n+2]=p+tail+half;
            sheets.pos[n+3]=p+tail-half;
            float u=(grade+.045f)/8f,v=(grade+.955f)/8f;
            float baseV=!visible&&useGlints?2:0;
            sheets.uv[n]=new Vector2(u,baseV);sheets.uv[n+1]=new Vector2(v,baseV);
            sheets.uv[n+2]=new Vector2(v,baseV+1);sheets.uv[n+3]=new Vector2(u,baseV+1);
            if(useGlints)return;
            var view=-delta.normalized;
            var tangent=new Vector4(across.x,across.y,across.z,1);
            var normal=(view+Vector3.up*.28f).normalized;
            for(int j=n;j<n+4;j++){sheets.norm[j]=normal;sheets.tangents[j]=tangent;}
        }

        void Advance(int start,int count,int tier,float dt)
        {
            for(int i=start;i<start+count;i++)
            {
                ref Drop d=ref shower[i];
                if(reset||d.end<=0){Spawn(ref d,i,tier,true,0);continue;}
                d.age+=dt;
                if(d.age<d.end)continue;
                if(d.hit&&tier==0)Impact(d.point,d.normal,d.glazable,false);
                Spawn(ref d,i,tier,false,d.age-d.end);
            }
        }

        void ClipRain()
        {
            if(birthCount==0){LightWater();return;}
            Sampling+=birthCount;
            var job=RaycastCommand.ScheduleBatch(rays.GetSubArray(0,birthCount),
                contacts.GetSubArray(0,birthCount),32,1,default);
            try{LightWater();}
            finally{job.Complete();}
            // No frame of latency. Resolve before emitting any geometry, even
            // after a teleport, when every trajectory may have changed.
            for(int i=0;i<birthCount;i++)
            {
                var birth=births[i];
                ref Drop d=ref shower[birth.index];
                var hit=contacts[i];
                d.hit=hit.colliderEntityId!=EntityId.None;
                if(d.hit)
                {
                    d.end=Max(.017f,hit.distance/birth.speed);
                    d.point=hit.point;d.normal=hit.normal;
                    d.glazable=hit.normal.y>.908f;
                }
                d.age=birth.first?d.age*d.end:Min(d.age,d.end*.95f);
            }
        }

        void SendDrop(ref Drop d)
        {
            // Reject hidden trajectories before constructing a camera-facing quad.
            // Keep the full collision path even for drops behind the camera.
            float x=d.start.x+d.velocity.x*d.age-eye.x;
            float y=d.start.y+d.velocity.y*d.age-eye.y;
            float z=d.start.z+d.velocity.z*d.age-eye.z;
            float depth=forward.x*x+forward.y*y+forward.z*z;
            if(depth<=-.04f||Abs(x*right.x+y*right.y+z*right.z)>.63f+depth*tanX||
                Abs(x*sky.x+y*sky.y+z*sky.z)>.63f+depth*tanY)return;
            float shutter=Min(d.end-d.age,d.shutter);
            if(shutter<=.001f)return;
            if(x*x+y*y+z*z<1.3f)d.grade=Min(d.grade,2);
            Strand(eye+new Vector3(x,y,z),d.velocity*shutter,d.width,d.grade,true);
        }

        void Impact(Vector3 p,Vector3 normal,bool flat,bool gutter)
        {
            if(normal.y<.43f||!Frustum(p,.29f))return;
            float d=(p-eye).sqrMagnitude;
            if(d>175||d<.55f)return;
            Impacts++;
            if(flat && d>1.64f && d<139 && (gutter||Rand()<.59f))
            {
                ref Ring ring=ref ripples[ringHead++%RingSlots];
                ring.center=p+normal*(.0047f+d*.000035f);
                ring.normal=normal;
                ring.tangent=Vector3.Cross(normal,Vector3.forward).normalized;
                ring.bitangent=Vector3.Cross(ring.tangent,normal);
                ring.radius=Range(.035f,.104f)*(gutter?1.31f:1);
                ring.span=Range(.33f,.54f);ring.age=0;
            }
            if(d>103||(!gutter&&Rand()>.47f))return;
            int count=gutter?4:2;
            float angle=Rand()*PI*2;
            for(int k=0;k<count;k++)
            {
                angle+=2.41f;
                float height=Range(.31f,1.19f)*(gutter?1.28f:1);
                var particle=new ParticleSystem.EmitParams{
                    position=p+normal*.012f,velocity=planar(angle)*Range(.12f,.64f)+normal*height+wind*.037f,
                    startSize=Range(.0075f,.016f),startLifetime=height*.152f};
                spray.Emit(particle,1);
            }
        }

        void RunEaves(float dt)
        {
            for(int j=0;j<eaves.Length;j++)
            {
                var edge=eaves[j];
                var mid=(edge.a+edge.b)*.5f;
                if((mid-eye).sqrMagnitude>1190)continue;
                edgeBudget[j]+=dt*edge.rate*strength*(.91f+.19f*Sin(stormClock*1.59f+j));
                int amount=Min(20,FloorToInt(edgeBudget[j]));
                edgeBudget[j]-=amount;
                if(amount<=0)continue;
                var along=edge.b-edge.a;
                float length=along.magnitude;
                bool overflow=edge.rate>=30&&length<7;
                int beads=Max(3,RoundToInt(length*(overflow?4.2f:1.66f)));
                for(int k=0;k<amount;k++)
                {
                    float seam=(Floor(Rand()*beads)+.5f+Range(-.053f,.053f))/beads;
                    var a=edge.a+along*seam;
                    float drift=Range(.035f,.114f)*(overflow?.49f:1);
                    Vector3 dir=Vector3.down+wind*drift*.47f;
                    if(!Probe(a,dir.normalized,8,out var hit)||hit.distance<.265f)continue;
                    ref Drop drip=ref drips[dropHead++%EaveDrops];
                    drip.start=a;drip.point=hit.point;drip.normal=hit.normal;
                    drip.grade=(int)Range(4,8);
                    drip.width=Range(.009f,.018f)*(overflow?1.16f:1);
                    drip.end=Sqrt(2*hit.distance/9.81f);
                    drip.age=Rand()*dt;
                }
            }
            Runoff=0;
            foreach(ref Drop d in drips.AsSpan())
            {
                if(d.end<=0)continue;
                d.age+=dt;
                if(d.age>=d.end){Impact(d.point,d.normal,d.normal.y>.908f,true);d.end=0;continue;}
                float a=d.age/d.end,b=Min((d.age+.034f)/d.end,1);
                var delta=d.point-d.start;
                Strand(d.start+delta*a*a,delta*(b*b-a*a),d.width,d.grade);
                Runoff++;
            }
        }

        void CircularWaves(float dt)
        {
            int count=0;
            for(int r=0;r<RingSlots;r++)
            {
                ref Ring ring=ref ripples[r];
                if(ring.span<=0)continue;
                ring.age+=dt;
                if(ring.age>=ring.span){ring.span=0;continue;}
                if(!Frustum(ring.center,.28f))continue;
                float t=ring.age/ring.span;
                float radius=ring.radius*(.11f+.89f*t*(1.73f-.73f*t));
                float width=Min(radius*.54f,.010f+.009f*t);
                for(int i=0;i<Segments;i++)
                {
                    Vector2 uv=arcs[i];
                    Vector3 direction=ring.tangent*uv.x+ring.bitangent*uv.y;
                    var edge=ring.center+direction*radius;
                    waves.pos[count]=edge-direction*width;
                    waves.pos[count+1]=edge+direction*width;
                    waves.uv[count]=new Vector2(0,t);
                    waves.uv[count+1]=new Vector2(1,t);
                    if(!useGlints)
                    {
                        waves.norm[count]=(ring.normal-direction*.093f).normalized;
                        waves.norm[count+1]=(ring.normal+direction*.087f).normalized;
                        var tangent=new Vector4(direction.x,direction.y,direction.z,1);
                        waves.tangents[count]=waves.tangents[count+1]=tangent;
                    }
                    count+=2;
                }
            }
            VisibleRings=count/(Segments*2);
            waves.Draw(count,count*3,!useGlints);
        }

        void Foreground(float dt)
        {
            // Foreground samples are concentrated where the player can resolve
            // millimetre-scale water, without placing drops on a screen plane.
            impactBudget+=242f*dt*strength;
            int count=Min(40,FloorToInt(impactBudget));
            impactBudget-=count;
            if(count<=0)return;
            var ahead=Vector3.ProjectOnPlane(forward,Vector3.up).normalized;
            var lateral=Vector3.Cross(Vector3.up,ahead);
            var dir=Vector3.down*14+wind;
            var direction=dir.normalized;
            for(int i=0;i<count;i++)
            {
                float depth=1.21f+Rand()*8.7f;
                var target=eye+ahead*depth+lateral*(Range(-1,1)*depth*tanX);
                if(!Probe(target-dir,direction,25,out var hit))continue;
                if(hit.point.y>eye.y+.1f||hit.normal.y<.73f)continue;
                Impact(hit.point,hit.normal,hit.normal.y>.935f,false);
            }
        }

        public void Step(float amount,Vector3 windVelocity,LayerMask layers)
        {
            if(!Ready||!Application.isPlaying)return;
            long begin=System.Diagnostics.Stopwatch.GetTimestamp();
            if(!root)Init();
            eye=transform.position;forward=transform.forward;right=transform.right;sky=transform.up;
            tanY=Tan(.5f*observer.fieldOfView*Deg2Rad)*1.08f;
            tanX=tanY*Max(1.86f,observer.aspect);
            mask=layers;wind=windVelocity;strength=Clamp01(amount);
            float dt=Min(.133f,Time.deltaTime);
            useGlints=rainLight;
            stormClock+=dt;
            Sampling=0;Streaks=0;
            if(reset||(eye-last).sqrMagnitude>64)
            {
                reset=true;
                Array.Clear(drips,0,drips.Length);Array.Clear(ripples,0,ripples.Length);
                Array.Clear(edgeBudget,0,edgeBudget.Length);
                spray.Clear(false);
                Impacts=0;dropHead=ringHead=0;impactBudget=0;shelterTimer=0;
            }
            last=eye;
            if(strength<.006f){
                sheets.renderer.enabled=waves.renderer.enabled=false;
                spray.Clear(false);VisibleRings=Runoff=0;reset=true;return;
            }
            if((shelterTimer-=dt)<=0)
            {
                shelterTimer=.28f;
                Sheltered=Probe(eye+Vector3.up*14,Vector3.down,13.91f,out _);
            }
            // Partitioned sampling keeps all three depth layers at lighter rain rates too.
            int n=RoundToInt(Near*strength),m=RoundToInt(Middle*strength),f=RoundToInt(Distant*strength);
            birthCount=0;
            rainScene=Physics.defaultPhysicsScene;
            rainQuery=new QueryParameters(mask,false,QueryTriggerInteraction.Ignore,Physics.queriesHitBackfaces);
            Advance(0,n,0,dt);
            Advance(Near,m,1,dt);
            Advance(Near+Middle,f,2,dt);
            ClipRain();
            for(int i=0;i<n;i++)SendDrop(ref shower[i]);
            for(int i=Near;i<Near+m;i++)SendDrop(ref shower[i]);
            for(int i=Near+Middle;i<Near+Middle+f;i++)SendDrop(ref shower[i]);
            RunEaves(dt);
            Overflowing();
            Foreground(dt);
            CircularWaves(dt);
            sheets.Draw(4*Streaks,6*Streaks,!useGlints);
            UpdateMilliseconds=(float)((System.Diagnostics.Stopwatch.GetTimestamp()-begin)*1000.0/System.Diagnostics.Stopwatch.Frequency);
            reset=false;
        }
    }
}
