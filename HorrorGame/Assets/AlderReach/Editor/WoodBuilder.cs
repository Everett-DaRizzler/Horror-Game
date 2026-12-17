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
    public static class WoodBuilder
    {
        public static void Build(Transform parent)
        {
            if(Object.FindAnyObjectByType<WoodStand>())
                throw new InvalidOperationException("The loaded valley already contains a wood inventory.");
            var floor=Object.FindObjectsByType<MeshCollider>()
                .Where(c=>c.name.StartsWith("Watershed ",StringComparison.Ordinal)).Cast<Collider>().ToArray();
            if(floor.Length<16)throw new InvalidOperationException("Grade the watershed before planting it.");
            Landscape.Prepare();
            Physics.SyncTransforms();

            var bank=ScriptableObject.CreateInstance<WoodInventory>();
            bank.name="Alder watershed • timber survey";
            bank.sites=(Vector3[])Builder.origins.Clone();
            bank.worldToSite=Array.ConvertAll(Builder.headings,a=>Quaternion.Euler(0,-a,0));
            new WoodMeshes().Make(bank);
            var survey=new Survey(bank,floor);
            var valley=GameObject.Find("Alder Valley").transform;
            foreach(var f in valley.GetComponentsInChildren<MeshFilter>())survey.Adopt(f);
            survey.Seed();
            survey.Pack();
            Save(bank);
            EditorUtility.SetDirty(bank);
            var root=new GameObject("Cedar understory • old growth and secondary forest");
            root.transform.SetParent(parent,false);
            var stand=root.AddComponent<WoodStand>();
            stand.inventory=bank;
            stand.ground=floor;
            stand.view=Object.FindAnyObjectByType<AlderWeather>().GetComponent<Camera>();
            stand.ResetForest();
            Builder.Status("Forest • "+stand.Trees+" rooted trees including "+survey.preserved+
                " reused placements, "+survey.trimmed+" original batches retired or remeshed, "+floor.Length+" terrain contacts.");
        }

        sealed class Survey
        {
            public int preserved,trimmed;
            readonly WoodInventory bank;
            readonly Collider[,] substrate=new Collider[16,16];
            readonly List<byte>[] cells=new List<byte>[Cells*Cells];
            readonly Dictionary<int,List<Vector2>> spacing=new Dictionary<int,List<Vector2>>();
            readonly System.Random rng=new System.Random(198837);
            readonly Vector3[] terminals={V(47,0,-534),V(-41,0,715),V(833,0,-657)};
            float Rand(float a,float b)=>LerpUnclamped(a,b,(float)rng.NextDouble());
            const int Hash=2048;
            public Survey(WoodInventory asset,Collider[] ground)
            {
                bank=asset;
                bank.bounds=new Bounds[Cells*Cells];
                foreach(var c in ground){
                    var b=c.bounds;
                    int x=FloorToInt((b.min.x+Half+.1f)/256),z=FloorToInt((b.min.z+Half+.1f)/256);
                    for(int a=x;a<x+RoundToInt(b.size.x/256);a++)
                    for(int j=z;j<z+RoundToInt(b.size.z/256);j++)substrate[a,j]=c;
                }
                for(int x=0;x<16;x++)for(int z=0;z<16;z++)if(!substrate[x,z])
                    throw new InvalidOperationException("Gap in height sampling at "+x+","+z);
            }

            static bool Canopy(Material m)=>m&&(m.name.StartsWith("Fir0 ")||m.name.StartsWith("Fir1 "));
            public void Adopt(MeshFilter filter)
            {
                var render=filter.GetComponent<MeshRenderer>();
                if(!render||!render.enabled||!filter.sharedMesh)return;
                var mats=render.sharedMaterials;
                if(!mats.Any(Canopy))return;
                string label=filter.name;
                bool pure=label.StartsWith("Fir stand ")||label.StartsWith("Understory ")||label.StartsWith("Valley margins ")
                    ||label.StartsWith("Receding hills")||label.StartsWith("Hall slope")||label=="Boundary evergreens"||label=="Mill windbreak";
                bool local=label.StartsWith("Rear property")||label=="Boundary evergreens"||label.StartsWith("Verge · cedar");
                bool mixed=local||label.StartsWith("Relay · ridge")||label.StartsWith("Riparian forest")||label=="Ranger bend"
                    ||label=="Pump cut • riprap"||label=="Civic grounds"||label=="Lookout bluff";
                if(!pure&&!mixed)return;
                var source=filter.sharedMesh;
                var v=source.vertices;
                var keep=new List<Vector3>();
                int count=0;
                for(int t=0;t<mats.Length;t++){
                    if(!Canopy(mats[t]))continue;
                    int[] tri=source.GetTriangles(t);
                    Vector3 previous=V(-9901,0,-9901);
                    for(int j=0;j+5<tri.Length;j+=6){
                        Vector3 a=v[tri[j]],b=v[tri[j+1]],c=v[tri[j+2]];
                        float h=c.y-b.y;
                        if(h<1.52f||Abs(a.y-b.y)>.031f)continue;
                        var p=filter.transform.TransformPoint((a+b)*.5f);
                        if((p-previous).sqrMagnitude<.001f)continue;
                        previous=p;count++;
                        if(mixed)keep.Add(p);
                        if(Put(p.x,p.z,Clamp(h*(pure&&h<6?1.37f:.975f),3.78f,36),local))preserved++;
                    }
                }
                if(count==0)return;
                trimmed++;
                // Bespoke structures use shared batches. Preserve their rails,
                // stonework, fern clumps, utility poles and original collision.
                if(pure){filter.gameObject.SetActive(false);return;}
                var clone=Object.Instantiate(source);
                clone.name=label+" • retained ground and fittings";
                for(int t=0;t<mats.Length;t++){
                    var m=mats[t];if(!m)continue;
                    if(Canopy(m)||m.name.StartsWith("twig "))clone.SetTriangles(Array.Empty<int>(),t,false);
                    else if(m.name.StartsWith("bark 594839")){
                        if(label!="Ranger bend")clone.SetTriangles(Array.Empty<int>(),t,false);
                        else{
                            var original=source.GetTriangles(t);
                            var pole=new List<int>();
                            for(int j=0;j+2<original.Length;j+=3){
                                var p=filter.transform.TransformPoint(v[original[j]]);
                                bool tree=false;
                                foreach(var root in keep)
                                    if(Abs(p.x-root.x)<.61f&&Abs(p.z-root.z)<.61f){tree=true;break;}
                                if(!tree){pole.Add(original[j]);pole.Add(original[j+1]);pole.Add(original[j+2]);}
                            }
                            clone.SetTriangles(pole,t,false);
                        }
                    }
                }
                if(Enumerable.Range(0,clone.subMeshCount).All(i=>clone.GetIndexCount(i)==0)){
                    Object.DestroyImmediate(clone);filter.gameObject.SetActive(false);return;
                }
                clone.RecalculateBounds();
                Save(clone);filter.sharedMesh=clone;
                if(filter.TryGetComponent<MeshCollider>(out var mc)&&mc.sharedMesh==source)mc.sharedMesh=clone;
            }

            static float S(float a,float b,float x)=>SmoothStep(0,1,InverseLerp(a,b,x));
            static float Channel(float x)=>220+Sin(x*.009f)*68*S(30,245,Abs(x))+Sin(x*.026f)*13*S(150,450,Abs(x));
            bool Put(float x,float z,float height,bool site)
            {
                if(Max(Abs(x),Abs(z))>=Half-.25f||!site&&bank.Reserved(x,z,true))return false;
                if(Abs(z-Channel(x))<48.5f)return false;
                foreach(var q in terminals)if(Abs(q.x-x)<12&&Abs(q.z-z)<12)return false;
                float gap=Landscape.RoadMargin(x,z,out _,out var road);
                // A full-grown canopy can extend 4 m from a trunk. Set high,
                // clear stems beside roads and avoid short low-hanging specimens.
                float clearance=road==Landscape.Bed.Forest?1.61f:road==Landscape.Bed.Lane||road==Landscape.Bed.Spine?1.48f:2.75f;
                if(gap<clearance||height<11&&gap<2.87f)return false;
                int gx=FloorToInt((x+Half)/4),gz=FloorToInt((z+Half)/4);
                float min=site?1.76f:height>18?3.24f:2.48f;
                var anchor=new Vector2(x,z);
                for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){
                    if(!spacing.TryGetValue((gz+dz)*Hash+gx+dx,out var neighbours))continue;
                    foreach(var q in neighbours)if((q-anchor).sqrMagnitude<min*min)return false;
                }
                var collider=substrate[gx/64,gz/64];
                if(!collider.Raycast(new Ray(V(x,970,z),Vector3.down),out var hit,1190)
                    ||hit.normal.y<.486f||hit.point.y< -5.5f)return false;
                if(!spacing.TryGetValue(gz*Hash+gx,out var list))spacing[gz*Hash+gx]=list=new List<Vector2>(2);
                list.Add(anchor);
                int cx=Bin(x),cz=Bin(z),slot=Address(cx,cz);
                float y=hit.point.y-.04f;
                float climate=PerlinNoise(x*.012f+460,z*.012f+261),chance=Rand(0,1);
                int type=chance<.038f?5:chance<.16f?4:chance<.33f?3:chance<.54f?2:chance<.75f?1:0;
                if(climate>.62f&&chance>.6f)type=0;
                if(climate<.38f&&chance>.47f)type=2;
                if(gap<4&&height>14)type=1;
                int h=Clamp(RoundToInt(height*6),1,255),yaw=rng.Next(256),w=rng.Next(51,215);
                if(gap<5)w=Min(w,126);
                var b=new Bounds(V(x,y+height*.5f,z),V(height*.62f+3,height+4,height*.62f+3));
                if(cells[slot]==null){cells[slot]=new List<byte>(160);bank.bounds[slot]=b;}
                else bank.bounds[slot].Encapsulate(b);
                var values=cells[slot];
                void U16(float f){int n=Clamp(RoundToInt(f),0,65535);values.Add((byte)(n&255));values.Add((byte)(n>>8));}
                U16((x+Half-cx*CellSize)*2048);
                U16((z+Half-cz*CellSize)*2048);
                U16((y+160)*64);
                values.Add((byte)h);values.Add((byte)type);values.Add((byte)yaw);values.Add((byte)w);
                return true;
            }

            public void Seed()
            {
                // The short, variable thicket on cutover land opens into stands
                // of tall second growth. No visibility or player position influences it.
                for(int z=-Half;z<Half;z+=16)for(int x=-Half;x<Half;x+=16){
                    bool core=Max(Abs(x),Abs(z))<1100;
                    int n=core?8:3;
                    for(int i=0;i<n;i++){
                        float u=x+Rand(.02f,15.98f),v=z+Rand(.02f,15.98f);
                        float shade=PerlinNoise(638+u*.021f,736+v*.021f);
                        float grove=PerlinNoise(802+u*.006f,59+v*.006f);
                        float pressure=Lerp(.21f,.91f,S(.22f,.7f,shade))*(.79f+.42f*grove);
                        float clearing=S(0,62,Max(Abs(u)-78,Abs(v-8)-150));
                        if(Rand(0,1)>pressure*Lerp(.66f,1,clearing))continue;
                        float h=Lerp(10,33,grove)*Rand(.67f,1.49f)*Lerp(.72f,1,clearing);
                        if(Rand(0,1)<.137f)h*=.47f;
                        Put(u,v,Clamp(h,4.9f,37.2f),false);
                    }
                }
            }
            public void Pack()
            {
                bank.index=new int[cells.Length+1];
                for(int n=0;n<cells.Length;n++)bank.index[n+1]=bank.index[n]+(cells[n]?.Count??0);
                bank.data=new byte[bank.index[cells.Length]];
                for(int n=0;n<cells.Length;n++)cells[n]?.CopyTo(bank.data,bank.index[n]);
                if(bank.data.Length<Stride*15000)throw new InvalidOperationException("Unexpectedly sparse plantings.");
            }
        }
    }
}