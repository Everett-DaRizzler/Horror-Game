using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.WoodInventory;

namespace Alder
{
    // An instanced draw is culled by Unity as one group. For cells straddling
    // a frustum plane, test non-casting instances against only those planes.
    // The full oriented mesh box includes the current wind shear and fade.
    // Shadow casters keep their original admission rules, even behind the eye.
    internal static class VegetationClip
    {
        internal static int Crossings(Plane[] planes,in Bounds cell)
        {
            var c=cell.center;
            var e=cell.extents;
            int mask=0;
            for(int i=0;i<6;i++){
                var p=planes[i];
                var n=p.normal;
                float r=Abs(n.x)*e.x+Abs(n.y)*e.y+Abs(n.z)*e.z;
                float d=n.x*c.x+n.y*c.y+n.z*c.z+p.distance;
                if(d < -r-.01f)return -1;
                if(d<r)mask|=1<<i;
            }
            return mask;
        }

        internal static bool Visible(Plane[] planes,int mask,in Bounds box,in Matrix4x4 m,float pad=.32f)
        {
            if(mask<=0)return mask==0;
            var c=m.MultiplyPoint3x4(box.center);
            var e=box.extents;
            for(int i=0;mask!=0;i++,mask>>=1){
                if((mask&1)==0)continue;
                var p=planes[i];
                var n=p.normal;
                float d=n.x*c.x+n.y*c.y+n.z*c.z+p.distance+pad;
                if(d>=0)continue;
                // Project the three transformed box axes on this plane.
                float r=Abs(n.x*m.m00+n.y*m.m10+n.z*m.m20)*e.x
                       +Abs(n.x*m.m01+n.y*m.m11+n.z*m.m21)*e.y
                       +Abs(n.x*m.m02+n.y*m.m12+n.z*m.m22)*e.z;
                if(d < -r)return false;
            }
            return true;
        }
    }

    // The walker owns its collisions. Each peer reproduces the same stand from
    // baked coordinates; no camera-relative randomisation or network traffic.
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(725)]
    public sealed class WoodStand : MonoBehaviour
    {
        public Camera view;
        public WoodInventory inventory;
        public Collider[] ground;
        public int Trees => inventory && inventory.data!=null ? inventory.data.Length/Stride : 0;
        public int DrawnTrees {get;private set;}
        public int DrawnPlants {get;private set;}
        public int ContactCount {get;private set;}
        public int PlantedPatches {get;private set;}

        internal TimberLine timber;
        internal PracticalShadows lampPass;

        const int Side=11, Distance=Side/2, Tile=10;
        // The survey stores headings in one byte. Keep the XZ coefficients
        // of the original Unity rotations, shared by all stems in this stand.
        readonly Vector2[] headings=new Vector2[256];
        sealed class Batch
        {
            readonly Matrix4x4[] transforms=new Matrix4x4[484];
            readonly Form part;
            readonly Bounds local;
            int n;
            readonly WoodStand owner;
            readonly ShadowCastingMode shadows;
            public Batch(Form model,WoodStand owner,bool cast=true)
            {
                part=model;
                local=model.mesh.bounds;
                this.owner=owner;
                shadows=cast&&part.shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
            }
            public bool Add(Camera camera,in Matrix4x4 m,int mask,float pad=.32f)
            {
                if(mask!=0 && shadows==ShadowCastingMode.Off &&
                   !VegetationClip.Visible(owner.clip,mask,in local,in m,pad))return false;
                transforms[n++]=m;
                if(n==transforms.Length)Draw(camera);
                return true;
            }
            public void Draw(Camera camera)
            {
                if(n==0)return;
                var lamps=owner.lampPass;
                bool split=shadows==ShadowCastingMode.On && lamps && lamps.Partition(in local,transforms,n);
                for(int i=0;i<part.surfaces.Length;i++){
                    var surface=part.surfaces[i];
                    if(owner.timber)surface=owner.timber.Surface(surface);
                    var rp=new RenderParams(surface){
                        camera=camera,shadowCastingMode=shadows,
                        receiveShadows=true,lightProbeUsage=LightProbeUsage.Off,motionVectorMode=MotionVectorGenerationMode.Camera
                    };
                    if(split)lamps.DrawPartition(rp,part.mesh,i,transforms,n);
                    else Graphics.RenderMeshInstanced(rp,part.mesh,i,transforms,n);
                }
                n=0;
            }
        }

        struct Plant {public Matrix4x4 frame; public int kind; public float drift;}
        sealed class Plot
        {
            public int x=int.MinValue,z=int.MinValue;
            public readonly List<Plant> plants=new List<Plant>(110);
            public Bounds bounds;
        }

        Batch[] batches, outerCrowns;
        Plot[] plots;
        HashSet<Collider> earth;
        readonly Plane[] clip=new Plane[6];
        readonly RaycastHit[] hits=new RaycastHit[16];
        readonly List<CapsuleCollider> stems=new List<CapsuleCollider>();
        Vector3 lastCentre;
        GameObject collisionPool;
        bool ready,filled;
        int filledX,filledZ;

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering+=PrepareView;
            ResetForest();
        }

        public void ResetForest()
        {
            ready=filled=false;
            if(!inventory||inventory.models==null||inventory.models.Length==0||ground==null)return;
            if(!SystemInfo.supportsInstancing){
                Debug.LogWarning("The watershed requires hardware instancing.",this);return;
            }
            batches=new Batch[inventory.models.Length];
            for(int i=0;i<batches.Length;i++)batches[i]=new Batch(inventory.models[i],this);
            outerCrowns=new Batch[inventory.trees.Length];
            for(int i=0;i<outerCrowns.Length;i++){
                int young=inventory.trees[i].young;
                if(young>=0 && inventory.models[young].shadows)
                    outerCrowns[i]=new Batch(inventory.models[young],this,false);
            }
            for(int i=0;i<headings.Length;i++){
                var turn=Matrix4x4.TRS(Vector3.zero,Quaternion.Euler(0,i*(360f/256f),0),Vector3.one);
                headings[i]=new Vector2(turn.m00,turn.m02);
            }
            plots=new Plot[Side*Side];for(int i=0;i<plots.Length;i++)plots[i]=new Plot();
            earth=new HashSet<Collider>(ground);
            lastCentre=new Vector3(99999,99999,99999);ready=true;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering-=PrepareView;
            if(collisionPool){
                if(Application.isPlaying)Destroy(collisionPool);else DestroyImmediate(collisionPool);
            }
            collisionPool=null;stems.Clear();ready=false;
        }

        static uint Mix(uint n)
        {
            unchecked {n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;n^=n>>16;return n;}
        }
        static float Unit(ref uint state){state=Mix(state+0x9e3779b9u);return (state>>8)*(1f/16777216f);}

        // Only surfaces belonging to the graded floor accept brush. Ignore both
        // players, triggers and our own colliders when deciding where roots grow.
        bool Soil(float x,float z,out Vector3 point,out Vector3 normal)
        {
            point=default;normal=Vector3.up;
            int n=Physics.RaycastNonAlloc(new Vector3(x,970,z),Vector3.down,hits,1190,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float highest=-2000;bool suitable=false;
            for(int i=0;i<n;i++){
                var hit=hits[i];
                if(hit.point.y<=highest)continue;
                var col=hit.collider;
                if(!col||col is CharacterController||col.gameObject==collisionPool||col.attachedRigidbody)continue;
                highest=hit.point.y;
                suitable=earth.Contains(col);
                point=hit.point;normal=hit.normal;
            }
            return suitable&&normal.y>.42f&&point.y>-5.85f;
        }

        void Scatter(Plot plot,int px,int pz)
        {
            plot.x=px;plot.z=pz;plot.plants.Clear();
            float lo=float.MaxValue,hi=float.MinValue;
            for(int j=0;j<11;j++)for(int i=0;i<11;i++){
                uint state=Mix(unchecked((uint)((px*11+i)*23276171^(pz*11+j)*38908103)));
                float x=px*Tile+(i+Unit(ref state))*(Tile/11f),z=pz*Tile+(j+Unit(ref state))*(Tile/11f);
                if(inventory.Reserved(x,z,false))continue;
                float shade=PerlinNoise(322+x*.073f,601+z*.073f);
                float tuft=PerlinNoise(451+x*.38f,291+z*.38f);
                float growth=Clamp01(shade*.76f+tuft*.56f-.145f);
                bool town=Abs(x)<77&&z>-134&&z<162;
                if(Unit(ref state)>(town?.22f:.38f)+growth*(town?.39f:.95f))continue;
                if(!Soil(x,z,out var p,out var normal))continue;
                float coin=Unit(ref state),yaw=Unit(ref state)*360;
                float scale=Lerp(.56f,1.29f,Unit(ref state))*Lerp(.66f,1.18f,growth);
                int h;
                // Sedge, sword fern, deer fern, salal, cane, berry bush, windthrow,
                // snapped stump, scree, moss, hemlock recruit and tussock.
                if(town){
                    bool border=Abs(x)>68||Abs(x)>27&&Abs(x)<30||Abs(x)<9.4f;
                    h=border&&coin<.24f?1:coin>.77f?11:0;
                    scale*=border?.85f:.46f;
                }
                else if(normal.y<.62f)h=coin<.51f?8:coin<.81f?9:1;
                else if(coin<.016f&&normal.y>.8f)h=6;
                else if(coin<.029f&&normal.y>.69f)h=7;
                else if(coin<.104f)h=8;
                else if(coin<.23f)h=9;
                else if(coin<.252f)h=10;
                else if(growth<.32f)h=coin<.47f?2:coin<.66f?9:0;
                else if(coin<.41f)h=growth>.56f?5:3;
                else if(coin<.56f)h=tuft>.5f?4:3;
                else if(coin<.83f)h=shade>.42f?1:2;
                else h=tuft>.46f?11:0;

                var up=Vector3.Lerp(Vector3.up,normal,h==6||h==8||h==9?1f:h==10?.17f:h==7?.1f:.61f).normalized;
                var rot=Quaternion.FromToRotation(Vector3.up,up)*Quaternion.Euler(0,yaw,0);
                if(h==6){
                    Vector3 tip=p+rot*Vector3.forward*(2.96f*scale);
                    if(!Soil(tip.x,tip.z,out var end,out _)||Abs(end.y-tip.y)>.27f||inventory.Reserved(tip.x,tip.z,false))h=9;
                }
                p.y-=scale*(h==8?.09f:.024f);
                var m=Matrix4x4.TRS(p,rot,new Vector3(scale,scale*Lerp(.85f,1.22f,Unit(ref state)),scale));
                plot.plants.Add(new Plant{frame=m,kind=h,drift=(h==6||h==7||h==8||h==9)?0:.018f+.035f*Unit(ref state)});
                lo=Min(lo,p.y);hi=Max(hi,p.y);
            }
            if(plot.plants.Count>0)plot.bounds=new Bounds(new Vector3(px*Tile+Tile*.5f,(lo+hi)*.5f+1,pz*Tile+Tile*.5f),new Vector3(18,hi-lo+7,18));
        }

        void Fill(Vector3 eye,int budget)
        {
            int a=FloorToInt(eye.x/Tile),b=FloorToInt(eye.z/Tile);
            if(filled&&a==filledX&&b==filledZ)return;
            filled=false;
            for(int r=0;r<=Distance;r++){
                for(int u=-r;u<=r;u++)for(int v=-r;v<=r;v++){
                    if(Max(Abs(u),Abs(v))!=r)continue;
                    int x=a+u,z=b+v;
                    var plot=plots[((x%Side+Side)%Side)+Side*((z%Side+Side)%Side)];
                    if(plot.x==x&&plot.z==z)continue;
                    Scatter(plot,x,z);PlantedPatches++;
                    if(--budget<=0)return;
                }
            }
            filledX=a;filledZ=b;filled=true;
        }

        void PatchDraw(Camera cam,Vector3 eye)
        {
            float gust=Application.isPlaying?Time.time*.92f:0;
            foreach(var patch in plots){
                if(patch.plants.Count==0)continue;
                int mask=VegetationClip.Crossings(clip,in patch.bounds);
                if(mask<0)continue;
                foreach(var plant in patch.plants){
                    var m=plant.frame;
                    float x=m.m03-eye.x,z=m.m23-eye.z,d=x*x+z*z;
                    if(d>2601)continue;
                    var type=inventory.herbs[plant.kind];
                    int form=d<236?type.mature:d<1040?type.young:type.distant;
                    if(form<0)continue;
                    if(d>1600){
                        float f=SmoothStep(1,0,(d-1600f)/1001f);
                        m.m00*=f;m.m10*=f;m.m20*=f;m.m01*=f;m.m11*=f;m.m21*=f;m.m02*=f;m.m12*=f;m.m22*=f;
                    }
                    if(plant.drift>0&&d<675)
                        m.m01+=plant.drift*m.m11*(.66f*Sin(1.47f*gust+m.m23*.34f)+.34f*Sin(gust*3.1f+m.m03*.79f));
                    if(batches[form].Add(cam,in m,mask))DrawnPlants++;
                }
            }
        }

        void Contact(Vector3 p,float radius,float height)
        {
            if(!collisionPool){
                collisionPool=new GameObject("Forest • near trunk contacts"){hideFlags=HideFlags.DontSave};
                collisionPool.transform.SetParent(transform,false);
            }
            if(stems.Count==ContactCount)stems.Add(collisionPool.AddComponent<CapsuleCollider>());
            var c=stems[ContactCount++];
            c.radius=radius;
            c.height=Min(9,height*.82f)+.82f;
            c.center=p+Vector3.up*(c.height*.5f-.69f);
            c.enabled=true;
        }

        void Forest(Camera cam,Vector3 eye,bool contacts)
        {
            float range=contacts?23:Mathf.Lerp(333,717,InverseLerp(42,155,eye.y));
            int xmin=Bin(eye.x-range),xmax=Bin(eye.x+range),zmin=Bin(eye.z-range),zmax=Bin(eye.z+range);
            var bank=inventory;
            byte[] src=bank.data;
            float season=Application.isPlaying?Time.time*.93f:0;
            if(contacts){ContactCount=0;lastCentre=eye;}
            bool detailed=timber;
            bool footings=bank.footings!=null && bank.footings.Length==src.Length/Stride;
            for(int z=zmin;z<=zmax;z++)for(int x=xmin;x<=xmax;x++){
                int cell=Address(x,z);
                int start=bank.index[cell],end=bank.index[cell+1];
                if(start==end)continue;
                int mask=contacts?0:VegetationClip.Crossings(clip,in bank.bounds[cell]);
                if(mask<0)continue;
                int x0=x*CellSize-Half,z0=z*CellSize-Half;
                for(int j=start;j<end;j+=Stride){
                    float tx=x0+Read(src,j)*(1f/2048f),tz=z0+Read(src,j+2)*(1f/2048f);
                    float dx=eye.x-tx,dz=eye.z-tz;
                    float d=dx*dx+dz*dz;
                    if(d>range*range)continue;
                    var p=new Vector3(tx,Y(src,j+4),tz);
                    float height=src[j+6]/6f,scale=height*.05f;
                    float width=scale*(.72f+src[j+9]*(.62f/255f));
                    var form=bank.trees[src[j+7]];
                    if(contacts){Contact(p,Max(.074f,form.radius*width),height);continue;}
                    // LOD follows projected crown size, including cliffs below
                    // the lookout. Smaller recruits do not consume mature-tree
                    // detail at distances where only the upper silhouette reads.
                    float dy=Max(0,Abs(eye.y-p.y-height*.5f)-height*.5f);
                    d+=dy*dy;
                    float radiusFactor=Clamp(.398f+scale*.59f,.48f,1.22f);
                    float adjust=.814f+.395f*(src[j+8]/255f);
                    float effective=d*adjust/(radiusFactor*radiusFactor);
                    if(height<10&&effective>117000)continue;
                    // The canopies of the small street alders are silhouetted
                    // against the brightest band of fog. Keep their open,
                    // three-dimensional forks visible across the whole block.
                    int species=src[j+7];
                    bool street=species>=6 && species<=8 && Abs(tx)<76 && tz> -114 && tz<171;
                    bool threeD=effective<9447 || street && effective<24500 && detailed;
                    int kind=effective<954?form.mature:threeD?form.young:form.distant;
                    if(kind==form.mature&&footings){
                        int rooted=bank.footings[j/Stride];
                        if(rooted>0)kind=rooted;
                    }
                    if(kind<0)continue;
                    var turn=headings[src[j+8]];
                    Matrix4x4 m=default;
                    m.m00=m.m22=turn.x*width;
                    m.m02=turn.y*width;m.m20=-m.m02;
                    m.m11=scale;m.m33=1;
                    m.m03=p.x;m.m13=p.y;m.m23=p.z;
                    // Coherent, slow wind with a fixed stem and shared contact.
                    // Tilt never changes the vertical collision footprint.
                    if(d<34969&&src[j+7]!=5){
                        float phase=season+tx*.071f+tz*.026f;
                        float gust=Sin(phase)*.0059f+Sin(phase*1.79f+src[j+8]*.0105f)*.0029f;
                        float amount=scale*Clamp01((34969-d)/21100)*gust;
                        m.m01+=amount;m.m21+=amount*.38f;
                    }
                    if(threeD && detailed && !timber.InView(species,in m,effective,clip))continue;
                    // Keep the same silhouettes and received light in the outer
                    // band. Stagger the shadow cutoff across neighbouring stems.
                    var batch=batches[kind];
                    if(kind==form.young && outerCrowns[species]!=null){
                        float limit=51f+src[j+8]*(8f/255f);
                        if(d>limit*limit)batch=outerCrowns[species];
                    }
                    // A branch group can reach beyond its base mesh. Admit it
                    // independently and leave a margin for subpixel jitter.
                    bool visible=batch.Add(cam,in m,mask,threeD?1f:4f);
                    if(threeD && detailed)visible|=timber.Crown(cam,m,species,effective,clip,mask);
                    if(visible)DrawnTrees++;
                }
            }
            if(contacts)for(int n=ContactCount;n<stems.Count;n++)stems[n].enabled=false;
        }

        void Paint(Camera camera)
        {
            DrawnTrees=DrawnPlants=0;
            lampPass=null;
            if(CreationPassage.Below(camera))return;
            Vector3 eye=camera.transform.position;
            GeometryUtility.CalculateFrustumPlanes(camera,clip);
            if(Application.isPlaying && camera==view &&
                camera.TryGetComponent<PracticalShadows>(out var lights) &&
                lights.isActiveAndEnabled && lights.BeginVegetationPass())lampPass=lights;
            Forest(camera,eye,false);
            PatchDraw(camera,eye);
            foreach(var instance in batches)instance.Draw(camera);
            foreach(var outer in outerCrowns)outer?.Draw(camera);
            if(timber)timber.Submit(camera,eye,clip);
        }

        void PrepareView(ScriptableRenderContext context,Camera cam)
        {
            if(!ready||!cam||!isActiveAndEnabled)return;
            // Camera-filtered instancing is only valid for this render.
            // This also handles manual renders, as used for the landmark survey.
            if(cam==view||cam.cameraType==CameraType.SceneView)Paint(cam);
        }

        void LateUpdate()
        {
            if(!ready||!view)return;
            // Retain the surface collider pool and seeded plots through the chapter.
            if(CreationPassage.Below(view))return;
            var eye=view.transform.position;
            if(Application.isPlaying){
                if((eye-lastCentre).sqrMagnitude>16)Forest(view,eye,true);
                Fill(eye,10);
            }
            else Fill(eye,12);
        }
    }
}
