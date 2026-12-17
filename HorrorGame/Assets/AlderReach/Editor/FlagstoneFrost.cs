using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class FlagstoneBuilder
    {
        static Vector3 On(Face f,Vector2 p,float h)=>f.At(p.x,p.y,h);

        void Spall(Face f,Vector2 center,float rx,float ry,Material m,bool pebble)
        {
            // Chips stay inside the edge, preserving the actual expansion gap.
            float baseH=R(.0007f,.00146f);
            float high=pebble?R(.0027f,.0076f):R(.0017f,.0024f);
            int count=rand.Next(5,9);
            float angle=R(0,1);
            var core=On(f,center,high);
            Vector3 prev=default,first=default;
            for(int k=0;k<=count;k++)
            {
                float a=angle+2*PI*k/count;
                float perturb=R(.573f,1.163f);
                var v=f.At(Clamp(center.x+Cos(a)*rx*perturb,.001f,f.width-.001f),
                           Clamp(center.y+Sin(a)*ry*perturb,.001f,f.length-.001f),baseH);
                if(k==0)first=v;
                else
                {
                    if(k==count)v=first;
                    if((v-prev).sqrMagnitude>.0000002f)Tri(core,prev,v,m);
                }
                prev=v;
            }
        }

        void BreakLine(Face f,Vector2 start,Vector2 end,float opening,bool branches)
        {
            // Progressively smaller deflections give each fracture a distinct profile.
            var path=new List<Vector2>{start};
            void Cut(Vector2 a,Vector2 b,int depth)
            {
                var v=b-a;
                if(v.magnitude<.044f||depth>5){path.Add(b);return;}
                var step=Vector2.Lerp(a,b,R(.399f,.601f))+new Vector2(-v.y,v.x)*R(-.231f,.231f);
                step.x=Clamp(step.x,.015f,f.width-.015f);
                step.y=Clamp(step.y,.015f,f.length-.015f);
                Cut(a,step,depth+1);Cut(step,b,depth+1);
            }
            Cut(start,end,0);
            var left=Vector3.zero;var right=Vector3.zero;var verge=Vector3.zero;
            int fork=branches?rand.Next(path.Count/4,Max(path.Count/4+1,path.Count*3/4)):-1;
            float lift=R(.00192f,.00231f);
            for(int i=0;i<path.Count;i++)
            {
                var d=(path[Min(i+1,path.Count-1)]-path[Max(i-1,0)]).normalized;
                var across=new Vector2(d.y,-d.x);
                float t=i/(path.Count-1f);
                float w=opening*R(.668f,1.23f)*Lerp(1,.114f,t*t);
                Vector3 Edge(float off,float delta)
                {
                    var p=path[i]+across*off;
                    return f.At(Clamp(p.x,.001f,f.width-.001f),Clamp(p.y,.001f,f.length-.001f),lift+delta);
                }
                var a=Edge(-w,0);
                var b=Edge(w,0);
                var edge=Edge(w*R(1.12f,2.84f),-.00037f);
                if(i>0)
                {
                    Quad(left,a,b,right,voids);
                    Quad(right,b,edge,verge,Chance(.61f)?aggregate:silt);
                }
                left=a;right=b;verge=edge;
                if(i==fork)
                {
                    var v=path[i]+(d+across*R(.49f,1.76f))*R(.095f,.353f);
                    v.x=Clamp(v.x,.009f,f.width-.009f);
                    v.y=Clamp(v.y,.009f,f.length-.009f);
                    if((v-path[i]).sqrMagnitude>.008f)BreakLine(f,path[i],v,opening*.617f,false);
                }
                if(branches&&i>0&&i<path.Count-1&&Chance(.111f))
                    Spall(f,path[i],R(.006f,.024f),R(.005f,.021f),Chance(.5f)?silt:aggregate,false);
            }
        }

        void ConcreteEdge(Face f)
        {
            bool terminal=f.center.z< -92||f.center.z>279;
            bool scar=Chance(terminal?.51f:.174f);
            // At the stock gate, frost has lifted part of the curb-side edge
            // into several interlocking fragments. Anchor fractures to the saw cuts.
            if(f.side<0&&f.center.z> -114&&f.center.z< -107)
            {
                scar=false;
                int n=f.center.z< -112?3:5;
                var p=new Vector2(.002f,R(.033f,.252f));
                for(int i=0;i<n;i++)
                {
                    var q=new Vector2(R(.078f,.244f),f.length*(i+1f)/(n+1));
                    BreakLine(f,p,q,R(.005f,.0091f),i%2==0);
                    var off=new Vector2(.002f,Clamp(q.y+R(-.249f,.215f),.01f,f.length-.01f));
                    BreakLine(f,q,off,R(.003f,.0079f),false);
                    Spall(f,q,R(.021f,.055f),R(.029f,.095f),silt,false);
                    p=q;
                }
                BreakLine(f,p,new Vector2(.148f,f.length-.001f),.0067f,true);
            }
            if(!f.occupied&&scar)
            {
                float depth=Chance(.87f)?0:f.width;
                float dir=depth==0?1:-1;
                var a=new Vector2(depth+dir*.002f,R(.177f,f.length-.168f));
                Vector2 b;
                if(Chance(.58f))
                    b=new Vector2(depth+dir*R(.174f,.855f),a.y>f.length*.5f?f.length-.001f:.001f);
                else b=new Vector2(depth+dir*R(.423f,1.792f),R(.113f,f.length-.113f));
                BreakLine(f,a,b,R(.0029f,.0071f),true);
                if(Chance(.381f))
                {
                    float z=Clamp(a.y+R(-.433f,.433f),.027f,f.length-.03f);
                    BreakLine(f,new Vector2(a.x,z),Vector2.Lerp(a,b,.39f),.0036f,false);
                }
            }
            // Chips are clustered near corners. Most of the center remains intact.
            int patches=terminal?rand.Next(2,6):rand.Next(0,4);
            for(int i=0;i<patches;i++)
            {
                bool street=Chance(.47f),low=Chance(.5f);
                float z=Chance(.413f)?R(.109f,f.length-.104f):low?.119f:f.length-.116f;
                float x=street?.029f:f.width-.032f;
                for(int k=rand.Next(3,10);k>0;k--)
                {
                    var p=new Vector2(Clamp(x+R(-.034f,.032f),.003f,f.width-.003f),
                        Clamp(z+R(-.105f,.103f),.003f,f.length-.003f));
                    bool pebble=Chance(.36f);
                    var m=pebble?aggregate:Chance(street?.24f:.59f)?lichen:silt;
                    float r=R(.006f,pebble?.025f:.046f);
                    Spall(f,p,r*.891f,r*R(.86f,2.21f),m,pebble);
                }
            }
        }

        void CurbEdge(Face f)
        {
            int count=rand.Next(0,4);
            for(int i=0;i<count;i++)
            {
                float t=R(.041f,f.length-.041f);
                bool outer=Chance(.75f);
                float x=outer?.013f:f.width-.015f;
                Spall(f,new Vector2(x,t),R(.018f,.048f),R(.031f,.123f),Chance(.61f)?silt:aggregate,false);
                if(outer)
                {
                    // Follow the poured vertical face into the gutter. Keep the tip
                    // above the road and clear of inlet lips on the lowest ramps.
                    float length=Min(R(.031f,.119f),f.At(0,t).y-.029f);
                    if(length<.017f)continue;
                    var p=f.At(-.0016f,t,-.001f);
                    var heel=p-f.normal*length+f.along*R(-.016f,.016f);
                    var span=f.along*R(.008f,.037f);
                    Quad(p-span,p+span,heel+span*.24f,heel-span*.27f,silt);
                }
            }
            if(Chance(.118f))
                BreakLine(f,new Vector2(.002f,f.length*.614f),
                    new Vector2(f.width-.002f,f.length*.614f+R(-.094f,.093f)),.0035f,false);
        }

        void Scars()
        {
            for(int side=-1;side<=1;side+=2)
            for(int z=-121;z<314;z+=22)
            {
                Group("Town • frost spalls "+side+" / "+z);
                foreach(var f in paving)
                    if(f.side==side && f.center.z>=z && f.center.z<z+22)ConcreteEdge(f);
                foreach(var f in borders)
                    if(f.side==side && f.center.z>=z && f.center.z<z+22)CurbEdge(f);
                Finish(.369f);
            }
        }
    }
}
