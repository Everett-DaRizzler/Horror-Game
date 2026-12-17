using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;
using Object = UnityEngine.Object;

namespace Alder
{
    public static partial class BanksBuilder
    {
        sealed partial class Fringe
        {
            // The pump yard already has a service path and a submerged floor.
            // Set the foliage on the real terrain, above the animated channel
            // and outside both the gantry and the building footprint.
            void PumpEdges(Transform root)
            {
                var t=Child(root,"Pump channel • seep and exposed gravel");
                t.SetPositionAndRotation(Builder.origins[8],Quaternion.Euler(0,Builder.headings[8],0));
                var terrain=Object.FindObjectsByType<MeshCollider>()
                    .Where(c=>(c.name.StartsWith("Watershed",StringComparison.Ordinal)||
                           c.name=="Pump cut • bedded basalt"||c.name.StartsWith("09 / Tailrace",StringComparison.Ordinal))&&
                        c.bounds.SqrDistance(t.position)<2500).ToArray();
                Vector3 Read(float x,float z,out Vector3 normal)
                {
                    var ray=new Ray(t.TransformPoint(V(x,38,z)),Vector3.down);
                    float nearest=87;
                    normal=Vector3.zero;
                    var contact=V(x,-22,z);
                    foreach(var c in terrain)
                    {
                        if(!c.Raycast(ray,out var hit,nearest))continue;
                        nearest=hit.distance;
                        normal=t.InverseTransformDirection(hit.normal);
                        contact=t.InverseTransformPoint(hit.point);
                    }
                    return contact;
                }
                var cell=new Cell(t,"Sediment shelf");var g=new Geo();
                var rng=new Random(730902);
                for(int k=0;k<976;k++)
                {
                    float x=R(rng,-18.3f,5.41f),z=R(rng,-19.66f,14.7f);
                    if(k<440){x=R(rng,-9.68f,-1.14f);z=R(rng,-4.52f,2.17f);}
                    if(Abs(x)<1.34f||x>-9.7f&&x<3.4f&&z>4.54f&&z<11.64f)continue;
                    var p=Read(x,z,out var n);
                    if(n.y<.29f||p.y< -1.18f||p.y>2.22f)continue;
                    var world=t.TransformPoint(p);
                    float gap=Landscape.RoadMargin(world.x,world.z,out _,out _);
                    if(gap<.08f)continue;
                    if(k%6==0)Scatter(g,rng,Read,x,z,9,R(rng,.32f,.86f),R(rng,-PI,PI));
                    else if(k%13==0&&gap>.64f)Sword(g,rng,p,n,R(rng,.42f,.96f));
                    else if(k%4==1)Tangle(g,rng,Read,p,R(rng,.25f,.82f),R(rng,-PI,PI));
                    else if(k%2==0)Rush(g,rng,p,n,R(rng,.25f,.59f),17,true);
                    else Leaf(g,dying,p+n*.01f,Quaternion.FromToRotation(Vector3.up,n)*Dir(R(rng,0,Tau))*.16f,.048f,.022f);
                }
                // Vegetation belongs in clusters in the damp space between
                // ledges, not as a matching tuft centred on top of every block.
                for(int k=0;k<57;k++)
                {
                    float x=R(rng,-24.3f,-16.2f),z=R(rng,-18.9f,14.92f);
                    var p=Read(x,z,out var n);
                    if(n.y<.38f||p.y< -1.01f||p.y>10.4f)continue;
                    for(int j=0;j<5;j++){
                        var b=Read(x+R(rng,-.82f,.81f),z+R(rng,-.66f,.81f),out var up);
                        if(up.y<.49f||b.y< -1.05f||Abs(b.y-p.y)>1.12f)continue;
                        if(j==0)Sword(g,rng,b,up,R(rng,.38f,1.02f));
                        else if(j==1)FanRoots(g,rng,Read,b,1,R(rng,.29f,.54f),false);
                        else Rush(g,rng,b,up,R(rng,.27f,.58f),13,true);
                    }
                }
                Place(g,cell,"Pump channel • gravel spill and wiry rushes");cell.Complete();
                YardEdges(root);
            }

            // The gravel toe and turf are separate triangulations. Sample both,
            // including the repair pass's clipped roadside corner, before seating
            // fine aggregate, grasses or wood waste on the higher one.
            void YardEdges(Transform root)
            {
                var apron=GameObject.Find("Alder Valley").transform.Find("Mill apron");
                if(!apron||apron.GetComponent<MeshFilter>().sharedMesh.vertexCount<1000)return;
                var t=Child(root,"Mill / alder litter and runoff at the crib");
                t.SetPositionAndRotation(Builder.origins[6],Quaternion.Euler(0,Builder.headings[6],0));
                var soil=Object.FindObjectsByType<MeshCollider>()
                    .Where(c=>(c.transform==apron||c.name.StartsWith("Watershed ",StringComparison.Ordinal))&&
                        c.bounds.SqrDistance(t.position)<10000).ToArray();
                Vector3 Read(float x,float z,out Vector3 normal)
                {
                    var ray=new Ray(t.TransformPoint(V(x,8,z)),Vector3.down);
                    float nearest=18;
                    normal=Vector3.zero;
                    var p=V(x,-22,z);
                    foreach(var c in soil){
                        if(!c.Raycast(ray,out var hit,nearest))continue;
                        nearest=hit.distance;
                        normal=t.InverseTransformDirection(hit.normal);
                        p=t.InverseTransformPoint(hit.point);
                    }
                    return p;
                }
                var rng=new Random(928460);
                for(int side=0;side<4;side++)
                {
                    var cell=new Cell(t,"Receiving / weathered margin "+side);
                    var batch=new Geo();
                    for(int j=0;j<(side<2?286:182);j++){
                        float x=side<2?(side==0?-23.62f:29.54f)+R(rng,-1.24f,1.21f):R(rng,-22.9f,29);
                        float z=side>=2?(side==2?-17.41f:69.25f)+R(rng,-1.51f,1.76f):R(rng,-17.2f,69.5f);
                        var p=Read(x,z,out var n);
                        if(n.y<.54f)continue;
                        var w=t.TransformPoint(p);
                        float road=Landscape.RoadMargin(w.x,w.z,out _,out _);
                        if(road<.48f)continue;
                        if(j%5==0&&road>1.05f)Scatter(batch,rng,Read,x,z,9,R(rng,.26f,.93f),side<2?1.57f:0);
                        else if(j%9==0)Tangle(batch,rng,Read,p,R(rng,.23f,.69f),R(rng,-PI,PI));
                        else if(j%13==0&&p.y<-.043f)Sword(batch,rng,p,n,R(rng,.34f,.82f));
                        else if(p.y<-.024f&&j%2==0)Rush(batch,rng,p,n,R(rng,.13f,.51f),13,true);
                        else Skipper(batch,rng,p-n*.009f,n,R(rng,.025f,.129f),R(rng,-68,71));
                    }
                    Place(batch,cell,"Receiving / silt, broken aggregate and ryegrass");cell.Complete();
                }
            }

            // Project a scalloped mat onto the lit, emergent crown of an actual
            // boulder. Each sample uses the same collider seen by the walker.
            void Moss(Transform root)
            {
                var live=M("73834a","grass",.625f);
                var rim=M("50482e","dirt",.72f);
                var pool=new Dictionary<int,Geo>();
                var rng=new Random(553601);
                var rocks=Object.FindObjectsByType<MeshCollider>()
                    .Where(c=>c.name.StartsWith("River erratic •",StringComparison.Ordinal)||
                             c.name.StartsWith("Basalt seam •",StringComparison.Ordinal))
                    .OrderBy(c=>c.transform.position.x).ThenBy(c=>c.transform.position.z);
                int count=0;
                foreach(var rock in rocks)
                {
                    var b=rock.bounds;
                    var area=b.extents;
                    var center=b.center;
                    bool close=Abs(center.x)<144 || Abs(center.x+329)<30&&Abs(center.z+148)<35;
                    if(area.x<.62f||area.z<.53f||b.max.y<Water+.16f||!close&&rng.Next(6)!=0)continue;
                    int key=FloorToInt(center.x/34)*100+FloorToInt(center.z/36);
                    if(!pool.TryGetValue(key,out var g)){g=new Geo();pool.Add(key,g);}
                    int islands=close?6:2;
                    for(int j=0;j<islands;j++)
                    {
                        var a=center+V(R(rng,-.61f,.61f)*area.x,area.y+.26f,R(rng,-.55f,.55f)*area.z);
                        if(!rock.Raycast(new Ray(a,Vector3.down),out var hit,area.y*2+.5f)||hit.normal.y<.53f)continue;
                        var p=hit.point;var n=hit.normal;
                        if(p.y<Water+.136f)continue;
                        float rad=Min(area.x,area.z)*R(rng,.11f,.29f);
                        rad=Clamp(rad,.071f,.44f);
                        float phase=R(rng,-PI,PI);
                        var basis=Quaternion.FromToRotation(Vector3.up,n);
                        int start=g.points.Count;
                        int lobes=close?13:8;
                        var front=p+n*(.012f+rad*.15f);
                        int pos=g.P(front,1.2f*p.x,1.2f*p.z);
                        for(int k=0;k<lobes;k++)
                        {
                            float angle=phase+k*Tau/lobes;
                            var rayPoint=p+basis*Dir(angle)*(rad*R(rng,.72f,1.25f));
                            if(!rock.Raycast(new Ray(rayPoint+n*.63f,-n),out var edge,1.55f)||
                                Abs(Vector3.Dot(edge.point-p,n))>.23f*rad+.045f)
                            {
                                rayPoint=Vector3.Lerp(p,rayPoint,.21f)-n*.028f;
                            }
                            else rayPoint=edge.point;
                            var inner=Vector3.Lerp(p,rayPoint,.727f)+n*(.012f+R(rng,.014f,.067f)*rad);
                            g.P(inner,inner.x*1.2f,inner.z*1.2f);
                            g.P(rayPoint-n*.012f,rayPoint.x*1.2f,rayPoint.z*1.2f);
                        }
                        for(int k=0;k<lobes;k++)
                        {
                            int l=start+1+2*k,r=start+1+2*((k+1)%lobes);
                            g.T(pos,r,l,live);g.Q(l,r,r+1,l+1,k%4==1?rim:live);
                        }
                        if(close&&j%3==0&&rad>.18f)Rush(g,rng,p,n,R(rng,.117f,.21f),9,false);
                        count++;
                    }
                }
                foreach(var pair in pool)
                {
                    if(pair.Value.points.Count==0)continue;
                    var c=new Cell(root,"Damp rock • "+pair.Key);
                    Place(pair.Value,c,"Moss islands • basalt contact");c.Complete();
                }
                Builder.Status("Moss • "+count+" wet patches fitted directly to exposed stones.");
            }
        }
    }
}
