using System;
using System.Linq;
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
            void Tangle(Geo g,Random rng,Probe probe,Vector3 p,float length,float angle)
            {
                Vector3 dir=Dir(angle)*length;
                Vector3 pt=p+dir*.48f+Dir(angle+1.57f)*R(rng,-.05f,.065f);
                Vector3 tip=p+dir;
                var mid=probe(pt.x,pt.z,out var n);
                tip=probe(tip.x,tip.z,out var up);
                if((tip-p).sqrMagnitude>length*length*1.4f||Abs(mid.y-p.y)>.5f*length)return;
                float radius=R(rng,.007f,.025f)*Min(1,length*1.8f);
                mid+=n*(radius+R(rng,.002f,.038f));
                Stem(g,willow,null,radius,.003f,4,p,mid,tip);
                if(rng.Next(3)==0)
                {
                    var fork=mid+length*(Dir(angle+R(rng,-1.26f,1.33f))*.31f+Vector3.up*.075f);
                    Stem(g,willow,null,radius*.43f,.002f,3,mid,fork);
                }
                twigs++;
            }

            void Scatter(Geo g,Random rng,Probe probe,float x,float z,int count,float width,float angle)
            {
                var a=Dir(angle);var b=Dir(angle+PI*.5f);
                for(int i=0;i<count;i++)
                {
                    float along=R(rng,-.8f,1),cross=R(rng,-.54f,.54f)*(1.19f-along*.46f);
                    var anchor=V(x,0,z)+(a*along+b*cross)*width;
                    var p=probe(anchor.x,anchor.z,out var n);
                    if(n.y<.22f)continue;
                    float scale=R(rng,.06f,.998f);
                    float radius=.021f+scale*scale*(.139f-.039f*along);
                    if(i==0&&count>7)radius=R(rng,.128f,.268f);
                    Skipper(g,rng,p-n*.011f,n,radius,R(rng,-58,53)-angle*Rad2Deg);
                }
            }

            public void Beach(Cell cell,Strip strip,int x0,int length,Random rng)
            {
                int side=strip.side;
                bool inner=Abs(x0+length*.5f)<141;
                bool near=inner||Abs(x0+length*.5f)<342||Abs(x0)>1980;
                int sections=inner?3:near?2:1;
                for(int s=0;s<sections;s++)
                {
                    float from=x0+length*s/(float)sections;
                    float span=length/(float)sections;
                    var detail=sections==1?cell:new Cell(cell.parent,"Erosion lip • "+s);
                    var g=new Geo();
                    int bars=Max(2,CeilToInt(span*(inner?.66f:near?.37f:.188f)));
                    for(int j=0;j<bars;j++)
                    {
                        float x=from+(j+R(rng,.07f,.93f))*span/bars;
                        float d=R(rng,-.38f,1.45f)+2.3f*Pow(R(rng,0,1),3);
                        float z=strip.Margin(x)+side*d;
                        float angle=Atan2(strip.Margin(x+1)-strip.Margin(x-1),2);
                        Scatter(g,rng,strip.At,x,z,rng.Next(inner?10:6,inner?21:12),R(rng,.38f,1.46f),angle);
                    }
                    int groups=Max(2,CeilToInt(span*(inner?.98f:near?.53f:.295f)));
                    for(int j=0;j<groups;j++)
                    {
                        float x=from+R(rng,.02f,span-.02f);
                        float d=R(rng,.75f,2.86f)+R(rng,0,1)*R(rng,0,4.67f);
                        if(j%4==0)d=R(rng,.37f,1.58f);
                        var p=strip.AtMargin(x,d,out var n);
                        if(n.y<.32f||p.y<Water-.057f)continue;
                        float height=R(rng,.25f,.79f);
                        Rush(g,rng,p,n,height,rng.Next(inner?16:10,inner?33:18),near||j%3==0);
                        if(inner&&j%2==1)
                        {
                            float xx=x+R(rng,-.45f,.45f);
                            var t=strip.AtMargin(xx,d+.27f,out var m);
                            Rush(g,rng,t,m,height*.68f,15,true);
                        }
                        if(j%5==1)
                        {
                            float z=strip.Margin(x);
                            float yaw=Atan2(strip.Margin(x+1)-strip.Margin(x-1),2);
                            var q=strip.At(x,z+side*R(rng,.12f,2.72f),out _);
                            Tangle(g,rng,strip.At,q,R(rng,.42f,1.46f),yaw+R(rng,-.39f,.41f));
                        }
                    }
                    int roots=inner?3:near?2:1;
                    for(int j=0;j<roots;j++)
                    {
                        float x=from+R(rng,.08f,span-.08f);
                        var p=strip.AtMargin(x,R(rng,1.46f,5.9f),out var n);
                        if(n.y<.35f||p.y<Water+.13f||Abs(x)>2045)continue;
                        float size=R(rng,.61f,1.73f);
                        FanRoots(g,rng,strip.At,p,side,size,inner);
                        if(inner||near&&j==0)
                            Sword(g,rng,p,n,R(rng,.59f,1.42f));
                    }
                    for(int i=0;i<(inner?40:near?23:16);i++)
                    {
                        float x=from+R(rng,.14f,span-.14f);
                        var p=strip.AtMargin(x,R(rng,.27f,3.62f),out var n);
                        if(n.y<.62f||p.y<Water)continue;
                        var q=Quaternion.FromToRotation(Vector3.up,n);
                        var dir=q*Dir(R(rng,-.88f,1.8f))*R(rng,.075f,.217f);
                        Leaf(g,i%3==0?blade:dying,p+n*.01f,dir,R(rng,.027f,.063f),R(rng,.009f,.034f));
                        if(inner&&i%6==0)
                            Tangle(g,rng,strip.At,p,R(rng,.26f,1.22f),R(rng,-PI,PI));
                    }
                    Place(g,detail,"Storm deposits • willow stems, individual shingle and slough sedge");
                    if(detail!=cell)detail.Complete();
                }
            }

            public void SideChannels(Transform root)
            {
                var floor=Object.FindObjectsByType<MeshFilter>().FirstOrDefault(f=>f.name.StartsWith("05 · Graded ravine",StringComparison.Ordinal));
                if(!floor||!floor.sharedMesh||floor.sharedMesh.vertexCount!=161*161)
                    throw new InvalidOperationException("The Fern Creek ravine must be graded first.");
                var rd=floor.GetComponent<MeshRenderer>();
                rd.sharedMaterial=bar;
                if(!floor.TryGetComponent<MeshCollider>(out var floorCollider))
                    floor.gameObject.AddComponent<MeshCollider>().sharedMesh=floor.sharedMesh;
                var basePoint=Child(root,"Fern Creek • washed margins and slumping roots");
                basePoint.SetPositionAndRotation(floor.transform.position,floor.transform.rotation);
                var mesh=floor.sharedMesh.vertices;
                Vector3 Ground(float x,float z,out Vector3 normal)
                {
                    const float spacing=52f/160f;
                    float u=Clamp((x+26)/spacing,0,160);
                    float v=Clamp((z+26)/spacing,0,160);
                    int a=Min(159,(int)u),b=Min(159,(int)v);
                    int i=b*161+a;
                    Vector3 p=mesh[i],q=mesh[i+161],r=mesh[i+162],s=mesh[i+1];
                    normal=v-b>u-a?Vector3.Cross(q-p,r-p):Vector3.Cross(r-p,s-p);
                    normal.Normalize();
                    return V(x,p.y-((x-p.x)*normal.x+(z-p.z)*normal.z)/Max(.0001f,normal.y),z);
                }
                var rng=new Random(571663);
                foreach(int side in new[]{-1,1})
                {
                    var cell=new Cell(basePoint,"Undercut edge "+side);
                    var g=new Geo();
                    for(int i=0;i<76;i++)
                    {
                        float x=R(rng,-19.6f,21.7f),z=CreekCenter(x)+side*R(rng,2.38f,4.38f);
                        if(Abs(z)>22.2f||Abs(x-Trail(z))<1.61f)continue;
                        var p=Ground(x,z,out var n);
                        if(p.y<CreekLevel(x)-.235f)continue;
                        if(i%2==0)Scatter(g,rng,Ground,x,z,14,R(rng,.43f,.91f),R(rng,-.82f,.39f));
                        Rush(g,rng,p,n,R(rng,.24f,.69f),R(rng,0,1)<.3f?26:17,true);
                        if(i%5==0&&Abs(x)>3.5f)
                        {
                            FanRoots(g,rng,Ground,p,side,R(rng,.54f,1.12f),true);
                            Sword(g,rng,p,n,R(rng,.66f,1.46f));
                        }
                    }
                    for(int j=0;j<101;j++)
                    {
                        float z=R(rng,-22,23),x=Trail(z)+side*R(rng,1.38f,6.84f);
                        var p=Ground(x,z,out var n);
                        if(p.y<CreekLevel(x)+.09f||n.y<.57f)continue;
                        if(j%7==1)Sword(g,rng,p,n,R(rng,.69f,1.57f));
                        else if(j%4==0)Tangle(g,rng,Ground,p,R(rng,.64f,1.71f),R(rng,-PI,PI));
                        else Rush(g,rng,p,n,R(rng,.19f,.55f),12,false);
                        for(int i=0;i<8;i++)
                        {
                            var q=Ground(x+R(rng,-.56f,.56f),z+R(rng,-.47f,.47f),out var up);
                            if(up.y<.68f)continue;
                            var d=Quaternion.FromToRotation(Vector3.up,up)*Dir(R(rng,-PI,PI))*R(rng,.082f,.19f);
                            Leaf(g,i%3==0?blade:dying,q+up*.011f,d,R(rng,.02f,.049f),.021f);
                        }
                    }
                    Place(g,cell,"Fern Creek • rootlets, alder leaves and wet sword fern");
                    cell.Complete();
                }
                PumpEdges(root);
                Moss(root);
            }
        }
    }
}
