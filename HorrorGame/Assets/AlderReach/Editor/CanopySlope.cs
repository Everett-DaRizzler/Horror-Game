using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.WoodInventory;
using Object=UnityEngine.Object;

namespace Alder
{
    internal sealed partial class WoodMeshes
    {
        // Fill the gaps between the outer branchlets and their supporting
        // forks. The same distribution is retained in the long-distance bake.
        void Interior(int species,int lod)
        {
            bool maple=species==1,leaning=species==2,near=lod==0;
            int forks=maple?6:leaning?3:4;
            var drift=Dir(1.49f*species+2.61f)*(leaning?2.78f:maple?1.61f:.921f);
            var stem=up*(maple?2.32f:leaning?6.68f:4.38f)+drift*.069f;
            for(int i=0;i<forks;i++){
                dice=new System.Random(27469+9373*species+251*i);
                float a=i*2.39996f+R(-.41f,.34f);
                var d=Dir(a);var side=Vector3.Cross(d,up);
                float reach=i==0?1.45f:R(2.45f,maple?6.93f:4.85f);
                var tip=d*reach+up*(i==0?19.8f:R(maple?10.9f:13.1f,19.22f))+drift;
                var elbow=stem+(tip-stem)*.49f+d*(reach*.361f)+side*R(-1.58f,1.58f);
                Vector3 Main(float t)=>Curve(stem,elbow,tip,t)+side*(Sin(t*9)*.089f);
                int count=leaning?14:maple?10:12;
                for(int j=0;j<count;j++){
                    dice=new System.Random(1729+7319*species+1369*i+97*j);
                    float t=Lerp(.106f,.989f,(j+R(.23f,.94f))/count);
                    float angle=a+j*2.3999f+R(-.47f,.47f);
                    var dir=Dir(angle);var cross=Vector3.Cross(dir,up);
                    var socket=Main(t);
                    float width=R(1.18f,maple?4.22f:3.47f)*(1.21f-t*.64f);
                    var branch=dir*width+up*width*R(-.21f,.96f)+drift*.27f;
                    var to=socket+branch;
                    var bend=socket+branch*.59f-up*R(.18f,.57f)+cross*R(-.38f,.38f);
                    var fork=Curve(socket,bend,to,.48f);
                    dice=new System.Random(1121+species*911+i*177+j*2);
                    float density=R(0,1);
                    int tile=leaning&&density<.72f?3:maple?2:1;
                    float size=R(1.11f,1.97f)*(maple?1.33f:1.16f);
                    // Mirror the shape of the crack in the canopy on alternate
                    // limbs; the silhouetted leaves overlap the main stem.
                    int sign=(i+j)%2==0?1:-1;
                    for(int n=0;n<(near?4:3);n++){
                        var p=n==0?socket:n==1?fork:Vector3.Lerp(socket,fork,n==2?.36f:.78f);
                        float turn=n==0?.03f:n==1?.71f:n==2?-.56f:.23f;
                        var growth=dir*(n==0?.36f:.41f)+cross*(sign*turn)+up*R(.42f,1.11f);
                        var target=p+growth*size;
                        float w=R(.31f,.52f)*size;
                        var wing=Vector3.Cross(growth,up).normalized*w+up*R(-.281f,.282f)*w;
                        var droop=-up*size*.146f+dir*R(-.16f,.18f);
                        if(near||n==1)Shoot(p,target,R(.019f,.043f),.004f,wetWood,3);
                        Leaf(p,target,wing,droop,spray,near?3:2,LeafUV(tile),near&&n%2==0);
                        if(near&&n<2){
                            var start=Vector3.Lerp(p,target,.46f);
                            Leaf(start,target+wing*.82f-up*.17f,wing*.69f,droop*.37f,spray,2,LeafUV(tile));
                        }
                    }
                    if(j%3==0||leaning){
                        int r=leaning?3:tile;
                        var end=to+dir*.86f+up*R(-.36f,1.28f);
                        var twig=Vector3.Lerp(fork,to,.35f);
                        Leaf(twig,end,cross*.69f+up*.31f,-up*.178f,spray,2,LeafUV(r));
                        if(near)Shoot(twig,end,.024f,.006f,wetWood,3);
                    }
                }
            }
        }

        internal void Retouch(WoodInventory bank)
        {
            models.AddRange(bank.models);
            var species=new List<Specimen>(bank.trees);
            spray=models[species[6].young].surfaces.First(m=>m.name.Contains("windward spray"));
            sprayBytes=new CanopyLeaves().Raster();
            bark=M("584a3d","bark",.523f);groove=M("3b3932","bark",.626f);
            burl=M("634e3d","bark",.574f);lichen=M("565c35","grass",.51f);
            heart=M("967b4b","wood",.47f);fern=M("adbd95","fern",.487f);
            alderBark=M("81796d","bark",.59f);wetWood=M("57483b","bark",.68f);
            scar=M("897462","wood",.386f);lichenGrey=M("76775c","rock",.55f);
            for(int k=0;k<3;k++){
                var s=species[k+6];
                for(int lod=0;lod<2;lod++){
                    dice=new System.Random(891341+2413*k);
                    Forked(k,lod,s.radius);
                    Interior(k,lod);
                    int id=lod==0?s.mature:s.young;
                    int created=Finish(models[id].mesh.name+" • nested crown",true);
                    models[id]=models[created];models.RemoveAt(created);
                }
            }
            Backdrop(species);
            bank.models=models.ToArray();
        }
    }

    public static class CanopySlope
    {
        // A sampled local fall line is encoded by the stem's existing azimuth.
        // Root shapes share a small set of graded meshes. The trunk is straight
        // and remains at the same surveyed point, so the contact pool is intact.
        static readonly float[] Slopes={.316f,.604f,.963f,1.548f};
        static float Bearing(int species,int grade)=>species*2.399963f+.284f+grade*1.176f;
        static Form Rooted(Form source,int id,int variant)
        {
            var mesh=Object.Instantiate(source.mesh);
            mesh.name=source.mesh.name+" • foot on slope "+variant;
            var p=mesh.vertices;
            float angle=Bearing(id,variant);
            float x=Cos(angle),z=Sin(angle),grade=Slopes[variant];
            for(int i=0;i<p.Length;i++){
                var v=p[i];
                if(v.y>=1.944f)continue;
                float radial=Sqrt(v.x*v.x+v.z*v.z);
                float weight=SmoothStep(1,0,InverseLerp(.09f,1.944f,v.y));
                float drop=grade*(v.x*x+v.z*z);
                // Bury the severed tip and lower the downslope fan more than
                // the upslope one to allow for curvature between sample sites.
                float tuck=SmoothStep(1,0,InverseLerp(-.05f,.66f,v.y))*
                    (.058f+radial*(grade>.92f?.188f:.145f));
                p[i].y=v.y-weight*drop-tuck;
            }
            mesh.vertices=p;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            Save(mesh);
            return new Form{mesh=mesh,surfaces=source.surfaces,shadows=true};
        }

        public static void Build(Transform parent)
        {
            var stand=Object.FindAnyObjectByType<WoodStand>();
            if(!stand||!stand.inventory||stand.inventory.trees.Length!=12||stand.inventory.models.Length!=72)
                throw new InvalidOperationException("Run the supplemental slope survey exactly once, after CanopyBuilder.");
            var bank=Object.Instantiate(stand.inventory);
            bank.name="Alder watershed • contour-rooted mixed forest";
            new WoodMeshes().Retouch(bank);
            var list=new List<Form>(bank.models);
            var grades=new byte[bank.trees.Length,Slopes.Length];
            var ground=new HashSet<Collider>(stand.ground);var hits=new RaycastHit[16];
            Physics.SyncTransforms();
            int[] distribution=new int[Slopes.Length];int unchanged=0;
            var src=bank.data;
            bank.footings=new byte[src.Length/Stride];
            for(int c=0;c<Cells*Cells;c++){
                float x0=c%Cells*CellSize-Half,z0=c/Cells*CellSize-Half;
                for(int i=bank.index[c];i<bank.index[c+1];i+=Stride){
                    float x=x0+Read(src,i)/2048f,z=z0+Read(src,i+2)/2048f,y=Y(src,i+4);
                    int n=Physics.RaycastNonAlloc(V(x,y+.86f,z),Vector3.down,hits,1.84f,
                        Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                    int best=-1;
                    for(int j=0;j<n;j++){
                        var collider=hits[j].collider;
                        if(!ground.Contains(collider)&&!(collider&&collider.name.StartsWith("Flood terrace",StringComparison.Ordinal)))continue;
                        if(Abs(hits[j].point.y-y)>.29f)continue;
                        best=j;break;
                    }
                    if(best<0){unchanged++;continue;}
                    var normal=hits[best].normal;
                    float ratio=.72f+src[i+9]*(.62f/255);
                    float slope=ratio*Sqrt(normal.x*normal.x+normal.z*normal.z)/Max(.42f,normal.y);
                    if(slope<.152f)continue;
                    int variant=slope<.448f?0:slope<.748f?1:slope<1.216f?2:3;
                    int id=src[i+7];
                    if(grades[id,variant]==0){
                        if(list.Count>=255)throw new InvalidOperationException("Root bank overflow.");
                        grades[id,variant]=(byte)list.Count;
                        list.Add(Rooted(bank.models[bank.trees[id].mature],id,variant));
                    }
                    // Different rake groups use different local fall lines,
                    // so neighbouring stems need not all face the same way.
                    float variation=(src[i+8]/255f-.5f)*(.108f+.084f/(slope+.07f));
                    float yaw=Bearing(id,variant)-Atan2(normal.z,normal.x)+variation;
                    src[i+8]=(byte)(RoundToInt(yaw*256f/(2*PI))&255);
                    bank.footings[i/Stride]=grades[id,variant];
                    distribution[variant]++;
                }
            }
            bank.models=list.ToArray();
            if(bank.footings.Length!=stand.Trees||bank.footings.Any(h=>h>=bank.models.Length)||
                bank.models.Any(m=>!m.mesh||m.mesh.subMeshCount!=m.surfaces.Length))
                throw new InvalidOperationException("The slope pass produced an invalid stand.");
            Save(bank);EditorUtility.SetDirty(bank);
            foreach(var meadow in Object.FindObjectsByType<MeadowField>()){
                if(meadow.wood!=stand.inventory)continue;
                meadow.wood=bank;EditorUtility.SetDirty(meadow);
            }
            stand.inventory=bank;stand.ResetForest();EditorUtility.SetDirty(stand);
            Builder.Status("Root survey • "+distribution.Sum()+" graded trees ["+string.Join(",",distribution)+
                "], "+(bank.models.Length-72)+" shared near variants, "+unchanged+" unsampled stems kept intact.");
        }
    }
}
