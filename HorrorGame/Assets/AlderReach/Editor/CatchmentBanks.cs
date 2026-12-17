using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;
using Object = UnityEngine.Object;

namespace Alder
{
    public static partial class BanksBuilder
    {
        const int CanyonLimit = 2048;

        internal static List<Vector4> OuterReaches(Transform root)
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();
            var terraces=Object.FindObjectsByType<MeshFilter>()
                .Where(f=>f.name=="Flood terrace • wet shingle and cut bank" && f.sharedMesh).ToList();
            if(terraces.Count!=2*(2*HalfSpan/Patch))
                throw new InvalidOperationException("Expected the 160 existing flood terraces. Found "+terraces.Count);
            var materials=new Library();
            var bar=Alluvium();
            var gallery=Child(root,"High water • canyon, gravel beds and living margins");
            var ecology=new Fringe(materials,bar);
            foreach(var filter in terraces)filter.GetComponent<MeshRenderer>().sharedMaterial=bar;
            var wet=new List<Vector4>();
            // Obstacles on either side of the existing joins also influence the new flow.
            // Recover just the boulders in range of the new wake calculations.
            foreach(var m in Object.FindObjectsByType<MeshFilter>())
            {
                if(!m.name.StartsWith("River erratic •",StringComparison.Ordinal))continue;
                var pos=m.transform.position;
                if(Abs(pos.x)<HalfSpan-31 ||Abs(pos.y-Water)>1.35f)continue;
                wet.Add(new Vector4(pos.x,Water,pos.z,m.transform.lossyScale.x*.887f));
            }
            var saved=Obstacles.ToArray();
            try
            {
                Obstacles.Clear();
                foreach(int side in new[]{-1,1})
                {
                    var strip=new Strip(side,CanyonLimit);
                    var parent=Child(gallery,side<0?"South fork • storm margin":"North fork • storm margin");
                    // The old end normals are one-sided. Reuse them at the new joints.
                    void Add(int x,int len)
                    {
                        var cell=new Cell(parent,"Channel "+x+" to "+(x+len));
                        var rng=new Random(721790+side*30119+7*x);
                        bool outer=x>=HalfSpan||x< -HalfSpan;
                        if(outer)
                        {
                            strip.Surface(cell,bar,x,len);
                            var bank=cell.parent.GetComponentInChildren<MeshFilter>();
                            if(x==HalfSpan||x+len==-HalfSpan)
                            {
                                bool east=x>0;
                                var source=terraces.Single(f=>Abs(f.sharedMesh.bounds.center.x-
                                    (east?HalfSpan-Patch*.5f:-HalfSpan+Patch*.5f))<.05f &&
                                    Sign(f.sharedMesh.bounds.center.z-River(east?HalfSpan:-HalfSpan))==side);
                                JoinBank(source.sharedMesh,bank.sharedMesh,east);
                            }
                            if(len==Patch)
                            {
                                Stonework(cell,materials,strip,x,rng);
                                Dress(cell,materials,strip,x,rng);
                            }
                        }
                        ecology.Beach(cell,strip,x,len,new Random(7119+side*4339+x*577));
                        cell.Complete();
                    }
                    int extra=(CanyonLimit-HalfSpan)%Patch;
                    if(extra>0) Add(-CanyonLimit,extra);
                    for(int x=-CanyonLimit+extra;x<CanyonLimit-extra;x+=Patch)Add(x,Patch);
                    if(extra>0) Add(CanyonLimit-extra,extra);
                }
                foreach(int end in new[]{-1,1}) Canyon(gallery,materials,end);
                wet.AddRange(Obstacles);
            }
            finally
            {
                Obstacles.Clear();
                Obstacles.AddRange(saved);
            }
            ecology.SideChannels(gallery);
            ecology.Report();
            Builder.Status("Canyon • 92 new bank cells, four surveyed joints and two bedrock throats in "+
                watch.Elapsed.TotalSeconds.ToString("F2")+" seconds.");
            return wet;
        }

        static void JoinBank(Mesh old,Mesh fresh,bool east)
        {
            const int row=23;
            var v=fresh.vertices;var n=fresh.normals;var t=fresh.tangents;var uv=fresh.uv;
            var a=old.vertices;var b=old.normals;var c=old.tangents;var d=old.uv;
            for(int j=0;j<row;j++)
            {
                int from=(east?a.Length-row:0)+j;
                int to=(east?0:v.Length-row)+j;
                if((a[from]-v[to]).sqrMagnitude>.0002f || (d[from]-uv[to]).sqrMagnitude>.0002f)
                    throw new InvalidOperationException("Bank geometry or grain changed at join "+v[to]+" / "+a[from]);
                n[to]=b[from];t[to]=c[from];
            }
            fresh.normals=n;fresh.tangents=t;EditorUtility.SetDirty(fresh);
        }

        // The river disappears into an offset fracture between two ribs of basalt.
        // The first has a low rain-swollen opening; the backstop is a solid fan.
        // Geometry carries the collision, with the actual animated river beneath.
        static void Canyon(Transform parent,Library lib,int end)
        {
            var cell=new Cell(parent,end<0?"Upper narrows • basalt ledges":"Lower narrows • boulder choke");
            var rng=new Random(72915+end*993);
            float mid=River(end*2027),side=end<0?-1:1;
            var mass=new Geo();
            for(int wall=0;wall<2;wall++)
            {
                float slot=side*(wall==0?5:-4);
                for(int j=-8;j<=8;j++)
                {
                    float z=j*5.65f;
                    float crest=Abs(z)*.195f+R(rng,4.5f,9.5f)+(wall==1?6:0);
                    float x=2029+wall*8.5f+R(rng,-1.26f,.58f)+Cos(j*.72f)*.84f;
                    var size=V(R(rng,5.52f,7.46f),crest*.68f,R(rng,5.92f,8.77f));
                    var p=V(x*end,Water+crest*.23f,mid+z+slot);
                    float pitch=R(rng,-.29f,.25f);
                    if(wall==0&&j==0)
                    {
                        p.y+=4.08f;
                        size.y*=.75f;
                    }
                    Boulder(mass,rng,lib.stone,p,size,pitch,16,9);
                    for(int k=0;k<3;k++)
                    {
                        var offset=V(-end*R(rng,1.5f,4.8f),R(rng,.05f,.79f)*size.y,R(rng,-4.6f,4.2f));
                        var scale=V(R(rng,1.93f,4.81f),R(rng,1.11f,2.77f),R(rng,2.35f,5.58f));
                        Boulder(mass,rng,lib.stone,p+offset,scale,pitch*.86f,12,5);
                    }
                    if(wall==0)Obstacles.Add(new Vector4((x-3.81f)*end,Water,p.z,3.2f));
                }
            }
            cell.Plant(mass.Make("Wet basalt • interlocked cleft"),Vector3.zero,Quaternion.identity,Vector3.one,true);
            for(int n=0;n<38;n++)
            {
                float x=end*R(rng,2010.8f,2024.8f);
                float z=River(x)+R(rng,-24,24);
                if(Abs(z-(mid+side*5))<3.5f && Abs(x)<2017)continue;
                ChannelStone(cell,lib,rng,V(x,Water,z),R(rng,.43f,2.71f),false);
            }
            // Floodwood jams between the boulders at the toe of the narrows.
            for(int j=0;j<8;j++)
            {
                float x=R(rng,2019.1f,2022.5f);
                var p=V(x*end,Water+R(rng,.10f,.91f),mid+side*R(rng,3.9f,12.5f));
                cell.Plant(Pick(rng,lib.woodfall),p,Quaternion.Euler(R(rng,-6,6),R(rng,46,109),R(rng,-4,8)),
                    V(R(rng,.92f,1.85f),1.24f,1.18f),true);
            }
            cell.Complete();
        }
    }
}
