using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        void Bed(int n)
        {
            Remove((name,p)=>Abs(p.x)<.9f&&p.y>.30f&&p.z> -2.1f&&name.StartsWith("Inside",StringComparison.Ordinal));
            var creme=Cloth("quilt","d7bd91");
            var main=Cloth("quilt",new[]{"713637","583a34","35474c","733630","4a533b","5f4a52"}[n]);
            var middle=Quilt(n);
            var accent=Cloth("quilt",n%2==0?"b08049":"965435");
            // The top sheet gathers around both the pillows and the fallen quilt.
            Cabinet(V(0,.471f,-1.086f),V(1.554f,.225f,1.923f),.071f,Linen,72);
            Cord(u=>V(0,.53f,-1.086f)+Loop(1.545f,1.915f,.079f,u),88,.0043f,Towelling);
            foreach(int k in sides){
                Pad(V(k*.361f,.688f,-.404f),V(.688f,.205f,.451f),Linen,
                    V(-13+n%3,-k*(n%3+1),k*1.52f),n+7*k,Towelling,.794f,64);
            }
            // Parameterise the cover in unrolled metres. Its edges turn through a radius,
            // then fall under gravity. Both seams and patchwork follow the folds.
            const int columns=96,rows=60;
            Vector3 Cover(float u,float v){
                float p=(u-.5f)*2.182f;
                float distance=Abs(p);
                float t=Clamp01((distance-.75f)/.113f);
                float a=t*PI*.5f;
                float hang=Max(distance-.863f,0);
                float x=Sign(p)*(.75f+.072f*Sin(a)-Max(.75f-distance,0));
                float y=.636f+.072f*(Cos(a)-1)-hang;
                float z=-.603f-1.392f*v;
                float swale=Noise(p*2+n,v*3)*.059f;
                float rucking=Noise(p*9,v*12+n)*.016f+.007f*Sin(43*p+v*6+n+Sin(v*16));
                float stitch=.009f*(Sq(Sin(PI*u*16))*Sq(Sin(PI*v*10))-.4f);
                float remnant=Sin(PI*v)*Cos(a);
                float ridge=.104f*Bump((p-.302f+.211f*Sin(v*5+n))/.134f)*remnant;
                float woof=Sin(u*29+n+Sin(v*7))*Bump((v-.14f)*11);
                float upper=(.012f+woof*.019f)*Bump(v*6);
                float sideRuck=.025f*Sin(v*19+n+p*14)+.009f*Sin(v*44+p*16);
                float pliant=swale+rucking+stitch+upper;
                y+=pliant*Cos(a)+ridge+.013f*Sin(v*9+n)*Sin(a);
                y=Lerp(y,Max(y,.629f),Ease(.859f,.99f,v)*(1-Ease(.743f,.824f,distance)));
                x+=Sign(p)*Sin(a)*(.211f*pliant+sideRuck+hang*.038f);
                z+=.028f*Sin(p*5+n+.5f)+.018f*Sin(v*6+u*7+n)+.011f*Sin(p*14+n);
                return V(x,y,z);
            }
            Material Patch(int i,int j){
                if(j<3||j>=57||i<3||i>=93)return creme;
                int a=i/6,b=j/6;
                int x=Abs((a+1)%8-4),y=Abs((b+3)%8-4);
                if(((a+b)&1)==0)return x+y<=3?accent:creme;
                if(x+y==3||x+y==5)return main;
                return middle;
            }
            Grid(main,columns,rows,Cover,2.182f,1.392f,stripe:Patch);
            foreach(int k in sides){
                float side=k>0?1:0;
                Vector3 Edge(float u,float v){
                    var p=Cover(u,side);
                    p.z-=k*.009f*Sin(PI*v);
                    p.y-=(k==1?.035f:.052f)*v;
                    return p;
                }
                Grid(creme,columns,3,Edge,2.182f,.068f,reverse:k<0);
                Cord(t=>Cover(t,side),columns,.0042f,creme);
                Cord(t=>Cover(side,t),rows,.0052f,creme);
            }
            // A corner of the reverse has turned back at the foot. Match its underside
            // to the disturbed top, so it rests on it even across the high ridges.
            Vector3 Fold(float u,float v){
                float s=.137f+.518f*u;
                float along=.984f-v*(.153f+.03f*Sin(u*6+n));
                var p=Cover(s,along);
                float f=Sin(PI*v);
                p.y+=.011f+.032f*f+.018f*f*Sin(u*16+n+Sin(v*5));
                p.z-=.016f*Sin(u*9+v*4)*f;
                return p;
            }
            Grid(creme,48,12,Fold,1.13f,.225f,reverse:true);
            Cord(t=>Fold(t,1),48,.0042f,middle);
            foreach(int k in sides){
                float s=k>0?1:0;
                Grid(creme,12,2,(t,v)=>{
                    float q=.137f+.518f*s;
                    float along=.984f-t*(.153f+.03f*Sin(s*6+n));
                    return Vector3.Lerp(Fold(s,t),Cover(q,along),v);
                },.231f,.042f,reverse:k<0);
            }
            // Nightstand and a second turned ring over the footboard rail.
            foreach(int s in sides){
                Ring(V(.791f*s,.615f,-2.074f),.047f,.005f,brass,18);
                Ring(V(.791f*s,1.12f,-.062f),.047f,.005f,brass,18);
            }
            if(n%3==0)Mug(V(-1.291f,.595f,-.462f),44,spruce);
            else Bottle(V(-1.278f,.594f,-.493f),.036f,.108f,n%2==0?iron:clay,true);
            if(n%2==0){
                Turn(-.973f,.594f,-.492f,bone,18,(0,.039f),(.011f,.056f),(.019f,.057f),(.018f,.051f),(.006f,.036f),(.006f,0));
                Ring(V(-.965f,.602f,-.491f),.011f,.002f,brass,12);
            }
        }
        void Dresser(int n)
        {
            const float y=1.044f;
            if(n!=1)Runner(n);
            if(n==1||n==2)FramedPrint(V(.54f,y,-.168f),29,n+1);
            else Volume(.32f,1.118f,-.224f,.178f,.216f,.027f,-8,n==0?slate:clay);
            Bottle(V(-.469f,y,-.263f),.042f,.169f,clay,true);
            Bottle(V(-.575f,y,-.21f),.052f,.202f,n==1?spruce:iron,n!=1);
            if(n%2==1)Bottle(V(-.563f,y,-.331f),.028f,.081f,brass,false);
            else{
                At(V(-.422f,y,-.43f),Y*11);
                Block(0,.006f,0,.143f,.008f,.014f,carbon);
                for(int i=0;i<23;i++)Block(-.063f+i*.0057f,.006f,-.016f,.0028f,.005f,.026f,carbon);
                Back();
            }
            if(n!=1)FramedPrint(V(.005f,y,-.119f),-5,n+2);
            else{
                Turn(-.019f,y,-.178f,brass,12,(0,.048f),(.01f,.059f),(.045f,.061f),(.045f,0));
                Ring(V(-.019f,y+.037f,-.178f),.06f,.002f,walnut,12);
            }
        }
        void Bottle(Vector3 p,float r,float h,Material m,bool label)
        {
            At(p);
            Turn(0,0,0,m,18,(0,r*.88f),(.056f*h,r),(.61f*h,r),(.69f*h,r*.91f),(.763f*h,r*.5f),
                (.797f*h,r*.44f),(.853f*h,r*.44f),(.869f*h,r*.58f),(.904f*h,r*.58f),(.921f*h,r*.45f));
            Turn(0,0,0,brass,12,(h*.883f,r*.59f),(h*.982f,r*.59f),(h,r*.55f),(h,0));
            if(label){
                Vector3 Wrap(float u,float v)=>Arc(.37f+u*2.38f)*(r+.00072f)+Y*h*(.157f+.33f*v);
                Grid(chalk,10,2,Wrap,r*2.38f,.33f*h);
                foreach(int k in sides){
                    float b=k==1?.449f:.179f;
                    Grid(clay,11,1,(u,v)=>Arc(.464f+u*2.19f)*(r+.0017f)+Y*h*(b+.013f*v),2.19f*r,h*.013f);
                }
                Grid(m==clay?clay:spruce,14,1,(u,v)=>{
                    float x=1.56f+.517f*Cos(Tau*u)*v;
                    float y=.348f+.071f*Sin(Tau*u)*v;
                    return Arc(x)*(r+.0031f)+Y*(h*y);
                },r,h*.17f,true,reverse:true);
                for(int j=0;j<3;j++){
                    float x=1.144f+j*.314f;
                    Grid(bone,2,1,(u,v)=>Arc(x+u*.183f)*(r+.004f)+Y*h*(.327f+.045f*v),r*.156f,h*.032f);
                }
                Grid(walnut,9,1,(u,v)=>Arc(.879f+u*1.274f)*(r+.0014f)+Y*h*(.234f+.012f*v),r,h*.011f);
            }
            Back();
        }
    }
}
