using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static Alder.Kit;
using static Alder.WoodInventory;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    // An additive planting pass on the existing watershed. Original positions,
    // composited structures and mesh banks are not rewritten. All roots share
    // WoodStand's existing instancing, distance selection and collision pool.
    public static class CanopyBuilder
    {
        public static void Build(Transform parent)
        {
            var stand=Object.FindAnyObjectByType<WoodStand>();
            if(!stand||!stand.inventory||stand.ground==null||stand.ground.Length<16)
                throw new InvalidOperationException("Canopy requires the graded, planted valley.");
            Landscape.Prepare();
            Physics.SyncTransforms();
            var bank=Object.Instantiate(stand.inventory);
            bank.name="Alder watershed • rain forest, windfall and edge succession";
            new WoodMeshes().Enrich(bank);
            var survey=new Habitat(stand,bank);
            survey.Recover();
            survey.SecondGrowth();
            survey.Edge();
            survey.Uplands();
            survey.Yards();
            survey.Pack();
            Save(bank);EditorUtility.SetDirty(bank);
            foreach(var field in Object.FindObjectsByType<MeadowField>()){
                if(field.wood!=stand.inventory)continue;
                field.wood=bank;EditorUtility.SetDirty(field);
            }
            stand.inventory=bank;stand.ResetForest();EditorUtility.SetDirty(stand);
            Builder.Status("Canopy • "+survey.changed+" existing stems diversified, "+survey.removed+
                " fixture conflicts cleared, "+survey.wild+" new clump stems, "+survey.edge+
                " edge stems, "+survey.riparian+" floodplain and "+survey.town+" garden trees.");
            Check(bank);
        }

        static void Check(WoodInventory bank)
        {
            if(bank.trees.Length!=12||bank.models.Length!=72||bank.data.Length%Stride!=0||
                bank.index.Length!=Cells*Cells+1||bank.index[Cells*Cells]!=bank.data.Length)
                throw new InvalidOperationException("Unexpected canopy layout.");
            var count=new int[bank.trees.Length];int conflicts=0;float least=100;
            foreach(var f in bank.models){
                if(!f.mesh||f.mesh.vertexCount==0||f.mesh.subMeshCount!=f.surfaces.Length||
                    f.surfaces.Any(m=>!m||!m.enableInstancing||!m.shader||!m.shader.isSupported))
                    throw new InvalidOperationException("Invalid canopy asset "+f.mesh);
            }
            var data=bank.data;
            for(int c=0;c<Cells*Cells;c++){
                int x0=(c%Cells)*CellSize-Half,z0=(c/Cells)*CellSize-Half;
                for(int i=bank.index[c];i<bank.index[c+1];i+=Stride){
                    int id=data[i+7];count[id]++;
                    float x=x0+Read(data,i)*(1/2048f),z=z0+Read(data,i+2)*(1/2048f);
                    float radius=bank.trees[id].radius*data[i+6]/120f*(.72f+data[i+9]*.62f/255);
                    float space=Landscape.RoadMargin(x,z,out _,out _)-Max(.074f,radius);
                    least=Min(space,least);
                    if(space<.45f||Fixtures(x,z,true)||!bank.bounds[c].Contains(V(x,Y(data,i+4),z)))conflicts++;
                }
            }
            Builder.Status("Crown clearance • "+bank.data.Length/Stride+" trees ["+string.Join(",",count)+
                "] "+least.ToString("F2")+" m minimum route margin; "+conflicts+" fixture or bounds failures.");
            if(conflicts!=0||count.Skip(6).Any(v=>v<1))
                throw new InvalidOperationException("Canopy survey failed to preserve passage or species diversity.");
        }

        struct Stem
        {
            public float x,y,z;
            public byte height,species,heading,width;
            public float H=>height/6f;
            public float W=>height/120f*(.72f+width*(.62f/255));
        }
        sealed class Habitat
        {
            readonly WoodInventory bank;
            readonly HashSet<Collider> dirt;
            readonly List<Stem>[] lists=new List<Stem>[Cells*Cells];
            readonly RaycastHit[] hits=new RaycastHit[48];
            readonly Collider[] block=new Collider[64];
            readonly System.Random rand=new System.Random(1405953);
            internal int removed,changed,wild,edge,riparian,town;
            float R(float a,float b)=>LerpUnclamped(a,b,(float)rand.NextDouble());
            static float Field(float x,float z)=>PerlinNoise(x+1412.9f,z+498.13f);
            public Habitat(WoodStand forest,WoodInventory b)
            {
                bank=b;dirt=new HashSet<Collider>(forest.ground);
            }
            void Store(Stem s)
            {
                int id=Address(Bin(s.x),Bin(s.z));
                if(lists[id]==null)lists[id]=new List<Stem>(16);
                lists[id].Add(s);
            }

            // These envelopes include service clearance beside the western stack
            // yard, the entire spillway, and the throat of the logging spur.
            bool Service(float x,float z)
            {
                if(x>-56&&x<25&&z>394&&z<441)return true;
                if(Abs(x+43)<95&&Abs(z-390)<96){
                    var p=bank.worldToSite[6]*(V(x,0,z)-bank.sites[6]);
                    if(p.x> -31&&p.x<34&&p.z> -22&&p.z<73)return true;
                }
                if(Abs(x-463)<48&&Abs(z-707)<48){
                    var p=bank.worldToSite[8]*(V(x,0,z)-bank.sites[8]);
                    if(p.x> -25&&p.x<11&&p.z> -27&&p.z<28)return true;
                }
                return false;
            }

            public void Recover()
            {
                byte[] src=bank.data;
                for(int cell=0;cell<lists.Length;cell++){
                    int x0=(cell%Cells)*CellSize-Half,z0=(cell/Cells)*CellSize-Half;
                    for(int j=bank.index[cell];j<bank.index[cell+1];j+=Stride){
                        float x=x0+Read(src,j)/2048f,z=z0+Read(src,j+2)/2048f;
                        if(Fixtures(x,z,true)){removed++;continue;}
                        var s=new Stem{x=x,y=Y(src,j+4),z=z,height=src[j+6],species=src[j+7],heading=src[j+8],width=src[j+9]};
                        // The reference placement remains fixed. Only compatible
                        // stands change species, with exposed high ridges carrying
                        // the most wind-pruned crowns and lower areas more alder.
                        float chance=R(0,1);
                        if(s.species!=5&&chance<.303f&&!Service(x,z)&&!bank.Reserved(x,z,true)&&
                            Landscape.RoadMargin(x,z,out _,out _)>4.92f){
                            float zone=Field(x*.017f,z*.017f);
                            if(s.H<9.4f)s.species=(byte)(zone>.641f?7:11);
                            else if(s.y<63&&s.H<21&&zone>.636f)s.species=(byte)(chance<.119f?8:6);
                            else s.species=(byte)(s.y>96||zone<.392f?10:9);
                            if(s.species==7)s.width=(byte)Min((int)s.width,151);
                            changed++;
                        }
                        Store(s);
                    }
                }
            }

            bool Space(float x,float z,float height)
            {
                for(int cz=Bin(z-5);cz<=Bin(z+5);cz++)for(int cx=Bin(x-5);cx<=Bin(x+5);cx++){
                    var rows=lists[Address(cx,cz)];if(rows==null)continue;
                    foreach(var s in rows){
                        float r=Clamp(.97f+.055f*(height+s.H)+.17f*s.W,1.43f,4.92f);
                        float a=x-s.x,b=z-s.z;
                        if(a*a+b*b<r*r)return false;
                    }
                }
                return true;
            }
            bool Soil(float x,float z,bool flood,float height,bool garden,out Vector3 p)
            {
                p=default;var ray=new Ray(V(x,970,z),Vector3.down);
                int n=Physics.RaycastNonAlloc(ray,hits,1190,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                int chosen=-1;float first=float.PositiveInfinity;
                for(int i=0;i<n;i++){
                    if(hits[i].distance>=first||!hits[i].collider||hits[i].collider is CharacterController)continue;
                    first=hits[i].distance;chosen=i;
                }
                if(chosen<0||n==hits.Length)return false;
                var hit=hits[chosen];
                if(!dirt.Contains(hit.collider)&&!(flood&&hit.collider.name.StartsWith("Flood terrace",StringComparison.Ordinal)))return false;
                if(hit.point.y< -5.33f||hit.point.y>798||hit.normal.y<(garden?.863f:.53f))return false;
                p=hit.point;
                if(!garden)return true;
                // Include roofs, driveways and secondary yard structures. Even
                // in an apparently bare yard a roof must never run through a fork.
                float radius=Clamp(.71f+height*.177f,1.16f,3.09f);
                int q=Physics.OverlapCapsuleNonAlloc(p+Vector3.up*.52f,p+Vector3.up*Min(height,8.2f),
                    radius,block,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                if(q==block.Length)return false;
                for(int k=0;k<q;k++)if(block[k]&&!dirt.Contains(block[k]))return false;
                return true;
            }
            bool Put(float x,float z,float height,int kind,bool flood=false,bool garden=false)
            {
                if(Abs(x)>Half-8||Abs(z)>Half-8||Fixtures(x,z,true)||Service(x,z))return false;
                if(!garden&&bank.Reserved(x,z,true))return false;
                float water=Abs(z-BanksBuilder.River(x));
                if(water<(flood?37.4f:46.8f))return false;
                float gap=Landscape.RoadMargin(x,z,out _,out var bed);
                float sh=R(.84f,1.28f);
                int b=RoundToInt((sh-.72f)*255/.62f);
                float root=bank.trees[kind].radius*height*.05f*sh;
                float canopy=height*sh*(kind==7?.51f:kind==11?.289f:.307f);
                float clear=bed==Landscape.Bed.Forest?1.54f:bed==Landscape.Bed.Gravel?2.12f:2.72f;
                if(gap<Max(clear+root,Min(canopy+.26f,5.19f)))return false;
                if(!Space(x,z,height)||!Soil(x,z,flood,height,garden,out var p))return false;
                var s=new Stem{x=x,y=p.y-.031f,z=z,height=(byte)Clamp(RoundToInt(height*6),1,255),species=(byte)kind,
                    heading=(byte)rand.Next(256),width=(byte)Clamp(b,0,255)};
                Store(s);return true;
            }

            public void SecondGrowth()
            {
                // Islands form in wet soil, divided by open corridors. A small
                // second cohort around each parent breaks rows on cut slopes.
                for(int zz=-Half+14;zz<Half-14;zz+=27)
                for(int xx=-Half+14;xx<Half-14;xx+=27){
                    float x=xx+R(-11,11),z=zz+R(-11,11);
                    bool core=Max(Abs(x),Abs(z))<1072;
                    float shade=Field(x*.022f,z*.022f);
                    if(R(0,1)>(core?.74f:.29f)*Lerp(.39f,1.12f,shade))continue;
                    bool alder=Field(x*.013f+162,z*.013f)>.632f;
                    int count=core?rand.Next(3,8):rand.Next(2,5);
                    for(int i=0;i<count;i++){
                        float angle=i*2.39996f+R(-.65f,.65f);
                        float d=R(.32f,9.21f);
                        int type=i==0?(alder?6:shade>.44f?9:10):alder?(i%3==0?8:7):i%4==0?9:11;
                        float h=type==6?R(9,19):type==8?R(7,17):type==7?R(2.56f,6.22f):type==11?R(2.6f,8.87f):R(14.4f,29.46f);
                        if(Put(x+Cos(angle)*d,z+Sin(angle)*d,h,type))wild++;
                    }
                }
            }
            public void Edge()
            {
                foreach(var way in Landscape.Ways){
                    if(way.bed==Landscape.Bed.Lane||way.bed==Landscape.Bed.Spine)continue;
                    var line=way.points;float station=R(.1f,7f);
                    for(int j=1;j<line.Count;j++){
                        var a=line[j-1];var dir=line[j]-a;float length=dir.magnitude;if(length<.001f)continue;
                        dir/=length;
                        var right=Vector3.Cross(Vector3.up,dir).normalized;
                        for(;station<length;station+=R(4.76f,11.19f)){
                            var p=a+dir*station;
                            bool wind=p.y>109,deciduous=!wind&&Field(p.x*.039f,p.z*.039f)>.496f;
                            for(int side=-1;side<=1;side+=2){
                                if(R(0,1)<.285f)continue;
                                float dist=way.width+R(3.28f,13.9f);
                                var center=p+right*(dist*side)+dir*R(-1.67f,1.67f);
                                int count=rand.Next(2,7);
                                for(int i=0;i<count;i++){
                                    var u=center+right*R(-3.74f,3.74f)+dir*R(-4.6f,4.6f);
                                    float roll=R(0,1);
                                    int kind=deciduous?(roll<.22f?6:roll<.38f?8:roll<.85f?7:11):
                                        roll<.26f?(wind?10:9):roll<.795f?11:7;
                                    float h=kind==6||kind==8?R(7.6f,15.7f):kind==7?R(2.18f,5.18f):
                                        kind==11?R(3.55f,8.61f):R(12,23.7f);
                                    if(Put(u.x,u.z,h,kind))edge++;
                                }
                            }
                        }
                        station-=length;
                    }
                }
            }
            public void Uplands()
            {
                // Leave the wet shingle and low water exits for the bank crew.
                for(int side=-1;side<=1;side+=2)
                for(float x=-1585;x<1585;x+=R(6.8f,16.77f)){
                    if(Abs(x)<13||Field(x*.041f,side*14.51f)<.348f)continue;
                    int count=rand.Next(3,8);
                    for(int i=0;i<count;i++){
                        float u=x+R(-3.9f,3.9f);
                        float dist=Max(38.1f,BanksBuilder.Edge(u,side)+6.72f)+R(0,19.12f);
                        float z=BanksBuilder.River(u)+side*dist;
                        if(Abs(u)<20&&Abs(z-220)<58)continue;
                        int kind=i==0?6:i==1?8:R(0,1)<.49f?7:R(0,1)<.68f?11:6;
                        float h=kind==6||kind==8?R(7.1f,16.1f):R(2.86f,6.51f);
                        if(Put(u,z,h,kind,true))riparian++;
                    }
                }
            }
            public void Yards()
            {
                bool Safe(float x,float z){
                    if(Abs(x)<11.8f||Abs(z+77)<5.55f||Abs(z+31)<5.51f)return false;
                    if(x>0&&z> -13.6f&&z<33.4f)return false;
                    if(x<0&&z> -18&&z<11.1f)return false;
                    if(Abs(x)>9&&Abs(x)<25&&z> -14)return false;
                    if(Abs(x)>42&&Abs(x)<62.5f)return false;
                    if(Abs(x)<80&&z>151)return false;
                    return true;
                }
                for(int side=-1;side<=1;side+=2){
                    // Small copses behind fences and isolated trees in gardens.
                    foreach(float strip in new[]{14f,22.8f,27.3f,39.65f,65.67f,79.5f})
                    for(float z=-126f;z<155;z+=R(10.48f,24.2f)){
                        float x=side*(strip+R(-2.51f,2.51f));
                        if(!Safe(x,z))continue;
                        int count=rand.Next(1,4);
                        for(int i=0;i<count;i++){
                            int kind=i!=0?7:rand.Next(5)==0?9:R(0,1)<.72f?6:8;
                            float h=i==0?(kind==9?R(14,19):R(7.1f,12.9f)):R(2.55f,5.23f);
                            float u=x+R(-1.62f,1.62f),v=z+R(-3.85f,3.85f);
                            if(Safe(u,v)&&Put(u,v,h,kind,false,true))town++;
                        }
                    }
                }
            }
            public void Pack()
            {
                bank.index=new int[lists.Length+1];
                for(int n=0;n<lists.Length;n++)bank.index[n+1]=bank.index[n]+(lists[n]?.Count??0)*Stride;
                bank.data=new byte[bank.index[lists.Length]];bank.bounds=new Bounds[lists.Length];
                for(int c=0;c<lists.Length;c++){
                    if(lists[c]==null)continue;
                    int x0=c%Cells*CellSize-Half,z0=c/Cells*CellSize-Half;
                    int k=bank.index[c];bool init=false;Bounds box=default;
                    void Write(float unscaled){
                        int i=Clamp(RoundToInt(unscaled),0,65535);
                        bank.data[k++]=(byte)(i&255);bank.data[k++]=(byte)(i>>8);
                    }
                    foreach(var s in lists[c]){
                        Write((s.x-x0)*2048);Write((s.z-z0)*2048);Write((s.y+160)*64);
                        bank.data[k++]=s.height;bank.data[k++]=s.species;bank.data[k++]=s.heading;bank.data[k++]=s.width;
                        float radius=s.W*(s.species==7?13.81f:s.species==6||s.species==8?11.6f:8.14f)+.34f;
                        float top=s.H*1.24f+1.2f;
                        var bounds=new Bounds(V(s.x,s.y+top*.5f-1.6f,s.z),V(2*radius,top+4.2f,2*radius));
                        if(init)box.Encapsulate(bounds);else {box=bounds;init=true;}
                    }
                    bank.bounds[c]=box;
                }
            }
        }
    }
}
