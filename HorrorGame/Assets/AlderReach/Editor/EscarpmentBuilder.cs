using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Random = System.Random;
using Object = UnityEngine.Object;

namespace Alder
{
    public static class EscarpmentBuilder
    {
        public static void Build(Transform root)
        {
            if(Application.isPlaying||root.localToWorldMatrix!=Matrix4x4.identity)
                throw new InvalidOperationException("Build the escarpment on the unscaled valley datum.");
            var river=Object.FindObjectsByType<RiverFlow>().Single(f=>f.name.StartsWith("Alder River",StringComparison.Ordinal));
            if(river.tiles.Length!=128)throw new InvalidOperationException("Extend the main channel first.");
            Landscape.Prepare();
            BanksBuilder.Escarpments(root);
        }
    }

    public static partial class BanksBuilder
    {
        // Reconstruct the original channel profile, then invert it to recover
        // contour lines. The shoulder and the bed stay on their surveyed grade.
        // Only sharply rising sides receive an outcrop. A gently graded bend
        // keeps the original wet terrace, scenery and collision.
        sealed class Cut
        {
            const int Samples=42;
            readonly float[] ground = new float[Samples];
            readonly float span;
            public readonly float x,z,height,pressure;
            public readonly int side;

            public Cut(Strip strip,float x)
            {
                this.x=x;side=strip.side;
                z=strip.Margin(x);
                float width=Abs(z-River(x));
                span=Max(21,59.75f-width);
                float hold=Water;
                for(int k=0;k<Samples;k++)
                {
                    float d=span*k/(Samples-1f);
                    var p=strip.AtMargin(x,d,out _);
                    var terrain=Landscape.Ground(x,p.z);
                    hold=Max(hold,Max(terrain,p.y));ground[k]=hold-Water;
                }
                height=Max(1,ground[Samples-1]);
                pressure=Ease(15,69,height)*(1-Ease(0,.86f,Abs(x)<256?1:0));
            }

            public float Shelf(float h)
            {
                if(h<ground[0])return 0;
                for(int j=1;j<Samples;j++)
                {
                    if(ground[j]<h)continue;
                    var t=InverseLerp(ground[j-1],ground[j],h);
                    return (j-1+t)*span/(Samples-1);
                }
                return span;
            }

            public Vector3 Outcrop(float t)
            {
                float profile=.67f*Pow(t,2.25f)+.33f*Pow(t,1.46f);
                float y=profile*height;
                float shelf=Shelf(y);
                float split=N(x*.061f+side*3.14f+y*.0031f,side*19.7f+y*.0102f);
                float tilt=N(.136f*x+side*5,.049f*y+side*1.6f);
                float bands=N(.026f*x,.274f*y+.023f*x);
                float folds=N(.384f*x+.053f*y,.121f*y);
                float ridges=1-Abs(split*.69f+tilt*.31f);
                float push=1.52f+4.99f*ridges+1.61f*tilt+.82f*bands+.47f*folds;
                float cap=Ease(0,.082f,t)*Ease(1,.70f,t);
                float inset=Min(Max(0,shelf-2.1f),push*pressure*cap);
                float bury=2.88f*(1-pressure)+2.47f*(1-cap);
                float along=x+.51f*cap*pressure*folds;
                float w=shelf-inset+bury;
                return V(along,Water+y+(t<=0?-1.8f:t>=1?-2f:0),z+side*w);
            }
        }

        sealed partial class Cliff
        {
            readonly Material crag,under;
            readonly Transform root;
            readonly MeshFilter[] trees,shrubs,herbs;
            readonly List<MeshCollider> brows=new List<MeshCollider>();
            int faces,stacks,sprigs,rootCount,stoneCount;
            readonly Random leaves=new Random(591776);

            public Cliff(Transform parent)
            {
                root=Child(parent,"Escarpment • rain-cut ledges and remote peaks");
                var all=Object.FindObjectsByType<MeshFilter>();
                MeshFilter[] Reference(string prefix)=>all.Where(m=>m.name.StartsWith(prefix,StringComparison.Ordinal))
                    .GroupBy(m=>m.name).OrderBy(g=>g.Key).Select(g=>g.First()).ToArray();
                trees=Reference("Douglas fir • storm-bent");
                shrubs=Reference("Red alder •");
                herbs=Reference("Sword fern, sedge and salal •");
                under=M("42372b","grass",.73f);
                crag=Layered("Gorge • slate, fresh fracture face and lichen",
                    M("465058","rock",.684f),M("6c6960","rock",.609f),M("465032","grass",.64f));
                for(int i=0;i<3;i++)
                {
                    crag.SetFloat("_UVBase"+i,5);
                    crag.SetFloat("_TexWorldScale"+i,i==0?.163f:i==1?.475f:.718f);
                }
                HDMaterial.ValidateMaterial(crag);
                EditorUtility.SetDirty(crag);
                DampPads(all);
            }

            void Place(Geo g,string label,bool solid=true)
            {
                if(g.points.Count==0)return;
                var shape=g.Make(label);
                var r=shape.Place(root,Vector3.zero,Quaternion.identity,Vector3.one,solid,true);
                if(solid)brows.Add(r.GetComponent<MeshCollider>());
                faces+=(int)(shape.mesh.GetIndexCount(0)/3);
            }

            public void Walls(int side)
            {
                var strip=new Strip(side,CanyonLimit);
                SettleWeatheredRoots(strip,side);
                foreach(int end in new[]{-1,1})
                {
                    for(int m=384;m<2048;m+=64)
                    {
                        int left=end>0?m:-m-64;
                        var cuts=new Cut[33];
                        float peak=0;
                        for(int i=0;i<cuts.Length;i++)
                        {
                            cuts[i]=new Cut(strip,left+2*i);
                            peak=Max(peak,cuts[i].height);
                        }
                        if(peak<17)continue;
                        var rng=new Random(61581+left*61+side*1177);
                        var main=new Geo();
                        const int steps=35;
                        for(int i=0;i<cuts.Length;i++)
                        {
                            var profile=cuts[i];
                            for(int j=0;j<=steps;j++)
                            {
                                float t=j/(float)steps;
                                var p=profile.Outcrop(t);
                                float wash=.63f*N(p.x*.072f,p.y*.061f+side*3)+.37f*N(p.x*.28f,p.y*.55f);
                                float moss=Ease(.53f,.95f,wash)*.78f;
                                float stratum=Clamp01(.37f+.39f*N(p.y*.149f-.063f*p.x,side*9.49f)+.19f*wash);
                                int k=main.P(p,new Vector2(p.x*.245f,p.y*.211f),stratum*(1-moss),moss);
                                if(i==0||j==0)continue;
                                int ll=k-steps-2;
                                if(side>0)main.Q(ll,ll+1,k,k-1,crag);
                                else main.Q(ll,k-1,k,ll+1,crag);
                            }
                        }
                        Place(main,"Rain-cut schist • "+side+" / "+left);
                        var spurs=new Geo();
                        for(int k=0;k<14;k++)
                        {
                            var c=cuts[rng.Next(1,32)];
                            if(c.height<21||c.pressure<.14f)continue;
                            float h=k<8?R(rng,4.1f,15.6f):R(rng,.17f,.64f)*c.height;
                            float shelf=c.Shelf(h);
                            float w=Min(R(rng,3.24f,9.89f),shelf-2.56f);
                            if(w<2.42f)continue;
                            float a=R(rng,.69f,1.33f)*w;
                            float tall=Min(c.height*.42f,R(rng,.82f,2.84f)*w);
                            var p=V(c.x,Water+h,c.z+side*(shelf-.85f));
                            float tilt=R(rng,-.38f,.26f);
                            int start=spurs.points.Count;
                            Boulder(spurs,rng,crag,p,V(a,tall,w),tilt,16,8);
                            stacks++;
                            // Small offsets expose the lower bedding planes and
                            // break a repeated silhouette without a tiled decal.
                            if(k%2==0)
                            {
                                var q=p+V(a*.54f,-tall*.22f,-side*w*.28f);
                                Boulder(spurs,rng,crag,q,V(a*.82f,tall*.38f,w*.59f),tilt*.66f,10,4);
                            }
                            // At river level reserve a ribbon of shingle between
                            // the cut bank and the underside of a projecting slab.
                            // Move whole lobes inland so their faces stay intact.
                            float reach=0;
                            float clearance=2.48f+.66f*N(.17f*p.x,.27f*p.z);
                            for(int j=start;j<spurs.points.Count;j++)
                            {
                                var b=spurs.points[j];
                                float margin=strip.Margin(b.x);
                                float low=clearance-Max(0,b.y-Water-2.31f)*.78f;
                                reach=Max(reach,low-(b.z-margin)*side);
                            }
                            for(int j=start;j<spurs.points.Count;j++)
                            {
                                var b=spurs.points[j];
                                float rift=.33f*N(b.x*.49f,b.y*.63f)+.12f*N(b.x*1.31f,b.z*.94f);
                                b.z+=side*(reach+rift);
                                b.y+=.18f*N(b.z*.75f,b.x*.41f);
                                spurs.points[j]=b;
                            }
                        }
                        Place(spurs,"Washed buttresses • "+side+" / "+left);
                    }
                }
            }

            // Continue the skyline behind the actual solid narrows. The massif
            // rises from below the hidden channel, turns away from the river and
            // overlaps the distant valley shoulders on both sides.
            public void Divide(int end)
            {
                float mid=River(CanyonLimit*end);
                var far=new Geo();
                var rng=new Random(38663+end*812);
                const int across=104,along=46;
                for(int i=0;i<=along;i++)
                for(int j=0;j<=across;j++)
                {
                    float d=i/(float)along;
                    float z=mid+(j-across*.5f)*4.38f;
                    float leftEdge=N(.045f*z,end*79.6f);
                    float x=2044.5f+3.4f*i+leftEdge*(3.7f+7.31f*d);
                    float peak=1-Abs(N(.007f*z+end*4,x*.0043f));
                    float detail=.46f*N(.091f*z,.059f*x)+.54f*N(.024f*z,.021f*x);
                    float ridge=61+peak*114+63*detail+Abs(z-mid)*.44f;
                    float y=Water-6+Ease(0,.68f,d)*ridge+21*Ease(0,.2f,d)*detail+6*N(z*.18f,x*.09f);
                    float moss=Ease(.12f,.9f,detail);
                    int id=far.P(V(end*x,y,z),new Vector2(x*.17f,z*.17f),.4f*(1-moss),moss);
                    if(i==0||j==0)continue;
                    int a=id-across-2;
                    if(end>0)far.Q(a,a+1,id,id-1,crag);else far.Q(a,id-1,id,a+1,crag);
                }
                Place(far,"Ridge beyond the narrows • "+end,false);
                var fringe=new Geo();
                for(int j=-14;j<=14;j++)
                {
                    float z=mid+j*5.3f;
                    float height=R(rng,6.83f,10.42f)+Abs(j)*.91f+6*N(z*.043f,end*7.88f);
                    float x=R(rng,2039.61f,2048.4f);
                    var p=V(end*x,Water+height,z);
                    float tilt=R(rng,-.46f,.27f);
                    Boulder(fringe,rng,crag,p,V(R(rng,5.84f,10.57f),Max(5,height*.77f),R(rng,6.24f,11.17f)),tilt,15,8);
                    if(j%3!=0)
                    {
                        var overhang=p+V(-end*5.2f,-2.7f,R(rng,-1.34f,2.54f));
                        Boulder(fringe,rng,crag,overhang,V(5.2f,4.19f,6.22f),tilt,11,5);
                    }
                }
                Place(fringe,"Shoulder of the divide • "+end);
            }

            void Attach(MeshFilter[] forms,Vector3 point,Vector3 normal,float extent)
            {
                if(forms.Length==0)return;
                var src=Pick(leaves,forms);
                var n=Child(root,"Outcrop • "+src.name);
                var tilt=Quaternion.FromToRotation(Vector3.up,Vector3.Lerp(Vector3.up,normal,.18f));
                n.SetPositionAndRotation(point-Vector3.up*(.055f*extent),tilt*Quaternion.Euler(0,R(leaves,0,360),0));
                n.localScale=Vector3.one*extent;
                n.gameObject.AddComponent<MeshFilter>().sharedMesh=src.sharedMesh;
                var rd=n.gameObject.AddComponent<MeshRenderer>();
                rd.sharedMaterials=src.GetComponent<MeshRenderer>().sharedMaterials;
                rd.shadowCastingMode=ShadowCastingMode.Off;
                sprigs++;
            }

            public void Crown()
            {
                Physics.SyncTransforms();
                foreach(var b in Object.FindObjectsByType<MeshCollider>())
                    if(b.name=="Wet basalt • interlocked cleft")brows.Add(b);
                foreach(var m in brows)
                {
                    var bounds=m.bounds;
                    bool cap=m.name.StartsWith("Wet basalt")||m.name.StartsWith("Shoulder of");
                    if(!cap&&m.name.StartsWith("Rain-cut"))continue;
                    int attempts=cap?125:12;
                    for(int i=0;i<attempts;i++)
                    {
                        float x=R(leaves,bounds.min.x,bounds.max.x);
                        float z=R(leaves,bounds.min.z,bounds.max.z);
                        if(cap&&m.name.StartsWith("Wet basalt")&&Abs(x)>2032)continue;
                        var r=new Ray(V(x,bounds.max.y+2,z),Vector3.down);
                        if(!m.Raycast(r,out var hit,bounds.size.y+5)||hit.normal.y<.43f||hit.point.y<Water+2.36f)continue;
                        if(!cap&&hit.point.y>Water+115)continue;
                        if(i%7==0&&hit.normal.y>.62f)
                            Attach(trees,hit.point,hit.normal,R(leaves,.46f,1.09f));
                        else if(i%3==0)
                            Attach(shrubs,hit.point,hit.normal,R(leaves,.75f,1.39f));
                        else if(cap||rngCover(x,z))
                            Attach(herbs,hit.point,hit.normal,R(leaves,.66f,1.85f));
                    }
                }
                Builder.Status("Escarpment • "+faces+" faces, "+stacks+" buttresses, "+sprigs+" shelf plants, "+
                    stoneCount+" weathered moss batches, "+rootCount+" seated root batches.");
            }
            static bool rngCover(float x,float z)=>N(x*.24f,z*.28f)>.08f;
        }

        internal static void Escarpments(Transform root)
        {
            var field=new Cliff(root);
            field.Walls(-1);field.Walls(1);
            field.Divide(-1);field.Divide(1);field.Crown();
        }
    }
}
