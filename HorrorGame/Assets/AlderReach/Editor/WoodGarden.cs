using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
namespace Alder
{
    internal sealed partial class WoodMeshes
    {
        void Roots(float radius,Material m)
        {
            for(int i=0;i<9;i++){
                var d=Dir(i*2.4f+R(-.13f,.11f));
                var n=Vector3.Cross(d,up);float h=R(2.6f,5.6f)*radius;
                float x=R(.3f,.51f)*radius;
                var p0=d*radius*.71f+up*R(.78f,1.61f);
                var p1=d*radius*1.24f+up*(radius*1.09f)+n*.037f;
                var p2=d*Lerp(radius,h,.58f)+up*R(.056f,.21f)-n*.044f;
                var p3=d*h+n*R(-.23f,.21f)-up*R(.11f,.39f);
                Tube(new[]{p0,p1,p2,p3},new[]{x*.46f,x*1.29f,x*.78f,.044f},m,9,.17f,false,groove);
                Tube(new[]{p1,p2,p3},new[]{x*.47f,x*.48f,.024f},groove,5,.21f);
                var reach=Vector3.Lerp(p1,p2,.82f);
                var end=p3+n*R(-.49f,.43f);
                Tube(new[]{reach,reach+n*R(-.29f,.3f)-up*.04f,end},new[]{x*.55f,x*.41f,.028f},groove,6);
                if(i%3!=1)Tube(new[]{p0*.89f+d*.08f,p1+up*x*.76f+d*x*.55f,p2+up*x*.67f,p3},
                    new[]{.026f,x*.77f,x*.54f,.034f},lichen,7,.21f);
                if(i%2==0){
                    var root=p1+up*(x*1.28f);
                    for(int j=0;j<7;j++){
                        var tip=root+Dir(j*2.4f)*R(.1f,.28f)+up*R(.11f,.28f);
                        Leaf(root,tip,n*R(.036f,.066f),up*.109f,fern,3,Deer);
                    }
                }
            }
        }

        void Splinters(Vector3 p,Vector3 axis,float rad,float length,int count)
        {
            var x=Vector3.Cross(axis,Abs(axis.y)>.84f?Vector3.right:up).normalized;
            var z=Vector3.Cross(axis,x);
            for(int i=0;i<count;i++){
                float a=PI*2*i/count;
                var outward=Cos(a)*x+Sin(a)*z;
                var start=p+outward*rad*R(.57f,1.06f)-axis*.07f;
                var tip=start+axis*length*R(.13f,.86f)+Jitter(rad*.44f);
                Shoot(start,tip,rad*R(.11f,.29f),.004f,i%3==0?burl:heart,4);
            }
        }

        void Rock(Vector3 p,Vector3 size,int sides,Material m,bool cap)
        {
            int row=0;float t=R(.21f,5.6f);
            foreach(float a in new[]{-.37f,.19f,.77f,1.28f}){
                for(int i=0;i<=sides;i++){
                    float phi=2*PI*i/sides;
                    var d=Dir(phi);
                    var dir=d*(Cos(a)*(1+.093f*Sin(phi*3+t)+.067f*Sin(phi*5)))+
                        up*(Sin(a)+.111f*Sin(3*phi+1.1f*row+t));
                    var v=p+Vector3.Scale(size,dir);
                    var k=Add(v,v.x*.79f+v.y*.38f,v.z*.76f+v.y*.59f);
                    if(i!=0&&row>0)Panel(k-1,k,k-sides-1,k-sides-2,cap&&row>1?lichen:m);
                }
                row++;
            }
            int last=pos.Count-sides-1;
            int core=Add(p+up*size.y,p.x*.79f+size.y*.38f,p.z*.76f+size.y*.59f);
            for(int i=0;i<sides;i++)Tri(last+i,core,last+i+1,cap?lichen:m);
        }

        void Garden(int kind,int lod)
        {
            bool close=lod==0,far=lod==2;
            switch(kind)
            {
                case 0:case 11:
                {
                    bool rush=kind==11;
                    int n=close?48:far?9:21;
                    for(int i=0;i<n;i++){
                        var dir=Dir(i*2.4f+R(-.156f,.162f));var side=Vector3.Cross(dir,up);
                        var p=dir*R(0,.19f)-up*.038f;
                        float h=R(.12f,.41f)*(rush?1.43f:.86f);
                        var q=p+up*h+dir*R(.09f,.43f);
                        var bend=p+dir*R(.044f,.127f)+up*h*R(.62f,1.24f);
                        var w=side*R(.006f,.016f)*(far?2.5f:1);
                        var use=i%4==0?tuft:rush?olive:green;
                        if(far){Tri(Add(p-w,0,0),Add(p+w,.049f,0),Add(q,.021f,.33f),use);continue;}
                        Card(p-w,p+w,bend+w*.71f,bend-w*.71f,use,.12f,.1f,.04f,.21f);
                        Tri(Add(bend-w*.71f,.12f,.31f),Add(bend+w*.71f,.16f,.31f),Add(q,.144f,.41f),use);
                        if(close&&rush&&i%8==0)Shoot(q,q+up*.065f,.006f,.002f,tuft,4);
                    }
                    return;
                }
                case 1:case 2:
                {
                    bool sword=kind==1;
                    int n=close?23:far?8:14;
                    for(int i=0;i<n;i++){
                        float angle=i*2.39996f+R(-.21f,.21f);
                        var dir=Dir(angle);var side=Vector3.Cross(dir,up);
                        float open=R(.14f,1);
                        var p=dir*R(.012f,.082f)-up*.027f;
                        var q=dir*Lerp(.219f,.944f,open)+side*R(-.103f,.111f)+up*(Lerp(.77f,.12f,open)+R(-.094f,.086f));
                        var bend=up*Lerp(.14f,.44f,open)+side*R(-.063f,.061f);
                        float scale=sword?1:.65f;
                        q*=scale;bend*=scale;
                        var w=(side+up*R(-.42f,.42f))*(scale*R(.071f,.147f))*(far?1.37f:1);
                        Leaf(p,q,w,bend,fern,close?6:far?2:3,sword?Frond:Deer,close);
                        if(close&&i%3==0){
                            var shaft=Vector3.Lerp(p,q,.45f)+.98f*bend;
                            Tube(new[]{p,Vector3.Lerp(p,q,.225f)+.6975f*bend,shaft},new[]{.005f,.004f,.002f},olive,4);
                        }
                    }
                    return;
                }
                case 3:case 4:case 5:
                {
                    bool cane=kind==4,bush=kind==5;
                    int n=close?13:far?6:9;
                    for(int i=0;i<n;i++){
                        var dir=Dir(i*2.4f);var side=Vector3.Cross(dir,up);
                        var p=dir*R(.022f,.107f)-up*.06f;
                        float height=R(.27f,.73f)*(bush?1.63f:cane?1.37f:.79f);
                        float width=R(.25f,.79f)*(bush?1.16f:cane?1.29f:.85f);
                        var elbow=p+dir*width*.41f+up*(height*.82f);
                        var tip=dir*width+up*(height*(cane?.56f:1))+side*R(-.145f,.162f);
                        if(!far)Tube(new[]{p,elbow,tip},new[]{.015f,.01f,.003f},cane?burl:groove,close?5:3);
                        if(cane&&close)Shoot(elbow,elbow+up*.31f+side*.23f,.007f,.002f,burl,4);
                        int leaves=close?11:far?4:6;
                        for(int k=0;k<leaves;k++){
                            float t=Lerp(.215f,1,k/(leaves-1f)),sign=(k%2==0?1f:-1f);
                            var basePt=t<.5f?Vector3.Lerp(p,elbow,t*2):Vector3.Lerp(elbow,tip,t*2-1);
                            var branch=(side*sign+dir*R(.23f,1.2f)+up*R(-.34f,.82f)).normalized;
                            float size=R(.103f,.202f)*(far?1.93f:close?1:1.42f)*(bush?.87f:1);
                            var mid=basePt+branch*size*.469f+up*size*.14f;
                            var finish=basePt+branch*size-up*size*.032f;
                            var w=(Vector3.Cross(branch,up)+up*R(-.33f,.33f))*size*.361f;
                            var leaf=k%4==0?olive:green;
                            int a=Add(basePt,0,.1f),b=Add(mid+w,.035f,.2f),c=Add(finish,.056f,.37f),d=Add(mid-w,.078f,.21f);
                            if(close){
                                int center=Add(mid+up*size*.081f,.057f,.18f);
                                Tri(a,b,center,leaf);Tri(b,c,center,leaf);Tri(c,d,center,leaf);Tri(d,a,center,leaf);
                            }else Panel(a,b,c,d,leaf);
                            if(close&&k%4==0&&bush)Rock(basePt-up*.011f,Vector3.one*.014f,4,seed,false);
                        }
                    }
                    return;
                }
                case 6:
                {
                    var a=V(0,.133f,0);var b=V(.056f,.19f,1.21f);var c=V(-.05f,.142f,2.93f);
                    Tube(new[]{a,b,c},new[]{.231f,.197f,.151f},groove,close?14:7,.135f,true,far?null:burl);
                    Tube(new[]{a+up*.175f,b+up*.16f,c+up*.107f},new[]{.117f,.095f,.039f},lichen,close?8:4,.22f);
                    if(close){
                        Splinters(c,Vector3.forward,.144f,.56f,11);
                        Splinters(a,-Vector3.forward,.183f,.41f,9);
                    }
                    for(int i=0;i<(close?9:3);i++){
                        var p=Vector3.Lerp(a,c,R(.12f,.89f))+up*.045f;
                        var tip=p+V(R(-.68f,.83f),R(.16f,.54f),R(-.22f,.38f));
                        Shoot(p,tip,R(.027f,.053f),.013f,burl,5);
                        if(close){
                            Shoot(Vector3.Lerp(p,tip,.72f),tip+Jitter(.22f),.018f,.004f,groove,4);
                            Rock(p+V(i%2==0?.163f:-.168f,.041f,0),V(.107f,.026f,.084f),6,heart,false);
                        }
                    }
                    return;
                }
                case 7:
                {
                    var top=V(.053f,.87f,.03f);
                    Tube(new[]{-up*.22f,up*.184f,top},new[]{.433f,.319f,.241f},groove,close?16:7,.16f,true,bark);
                    if(close){Splinters(top,up,.22f,.44f,14);Roots(.237f,bark);}
                    return;
                }
                case 8:case 9:
                {
                    bool moss=kind==9;
                    Rock(V(0,.012f,0),moss?V(.47f,.159f,.327f):V(.481f,.422f,.403f),close?11:6,moss?lichen:shale,true);
                    if(!far)Rock(V(.34f,.011f,.041f),V(.258f,.178f,.229f),close?8:4,moss?lichen:shale,moss);
                    if(close&&moss)Rock(V(-.11f,.029f,-.231f),V(.34f,.103f,.182f),9,lichen,true);
                    return;
                }
                case 10:
                {
                    Shoot(-up*.143f,up*2.36f,.049f,.011f,bark,6);
                    int n=close?39:far?15:25;
                    for(int i=0;i<n;i++){
                        float t=i/(float)n;
                        var dir=Dir(i*2.39996f);var side=Vector3.Cross(dir,up);
                        float len=Lerp(.96f,.25f,t)*R(.65f,1.08f);
                        var p=up*Lerp(.51f,2.35f,t);
                        var tip=p+dir*len+up*Lerp(-.21f,.11f,t);
                        Leaf(p,tip,side*len*.4f,-up*.094f,twig,close?3:1,Needle,close);
                        if(close)Leaf(p,tip-up*.1f,(side+up)*len*.26f,-up*.035f,twig,2,Fan);
                    }
                    return;
                }
            }
        }
    }
}