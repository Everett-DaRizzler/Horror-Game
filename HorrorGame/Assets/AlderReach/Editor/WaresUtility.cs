using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        void Study(int n)
        {
            Remove((m,p)=>p.z<-.686f);
            At(V(.056f,0,-.942f),Y*173);FarmChair(n);Back();
            // Correspondence remains readable as a group in the centre.
            if(n%2==0)FramedPrint(V(.271f,.749f,-.169f),14,n+1);
            else{
                Volume(.281f,.749f,-.167f,.157f,.181f,.029f,-4,walnut);
                Volume(.283f,.778f,-.167f,.14f,.182f,.024f,8,spruce);
            }
            if(n!=1)Mug(V(-.45f,.75f,-.499f),21,n%2==1?clay:bone);
            else Bottle(V(-.398f,.75f,-.413f),.039f,.091f,iron,true);
            // Folded wire readers over the blotter.
            At(V(.461f,.75f,-.543f),Y*(n*11-3));
            foreach(int k in sides){
                Ring(V(.032f*k,.007f,0),.027f,.002f,brass,18);
                Cord(t=>Cubic(V(.061f*k,.007f,0),V(.092f*k,.008f,.026f),V(-.019f*k,.016f,.02f),
                    V(-.058f*k,.015f,.026f),t),10,.0021f,brass);
            }
            Cord(t=>V(.014f*(t-.5f),.007f+.005f*Sin(PI*t),0),6,.0022f,brass);
            Back();
        }
        void Washers(int n,float ceiling)
        {
            Remove((m,p)=>p.y>.8875f);
            // Hot and cold feeds, an old cast stack and elbows against the wall.
            float h=ceiling-.171f;
            var metal=M("666662","metal",.462f,.62f);
            var basePoint=V(-.574f,.891f,.029f);
            Rod(V(-.574f,0,.029f),V(-.574f,h-.148f,.029f),.046f,metal,17);
            Cord(t=>V(-.425f-.149f*Cos(PI*.5f*t),h-.149f+.149f*Sin(PI*.5f*t),.029f),
                11,.046f,metal,13);
            Rod(V(-.426f,h,.029f),V(1.068f,h,.029f),.046f,metal,17);
            Cord(t=>V(1.067f+.137f*Sin(PI*.5f*t),h,.166f-.137f*Cos(PI*.5f*t)),10,.046f,metal,13);
            Rod(V(1.204f,h,.164f),V(1.204f,h,.21f),.046f,metal,13);
            foreach(float y in new[]{1.134f,h-.209f,h-.547f}){
                var p=V(-.574f,y,.029f);
                Rod(p-Y*.026f,p+Y*.026f,.056f,iron,13);
                Ring(p,.058f,.004f,metal,15);
                Rod(p+Z*.014f,p+Z*.133f,.014f,iron);
            }
            foreach(float x in new[]{-.379f,.315f,1.009f}){
                var p=V(x,h,.029f);
                Rod(p-X*.021f,p+X*.021f,.055f,iron,15);
                Rod(p+Z*.03f,p+Z*.14f,.016f,iron);
            }
            Cord(t=>Cubic(basePoint+Y*.182f,V(-.574f,1.117f,-.119f),V(-.616f,1.077f,-.151f),
                V(-.616f,.885f,-.151f),t),10,.023f,metal,9);
            foreach(int k in sides){
                float x=.339f*k;
                var p=V(x,.424f,-.723f);
                At(p,X*-90);
                Ring(Y*.009f,.207f,.009f,carbon,35);
                Ring(Y*.013f,.225f,.007f,steel,35);
                Turn(0,0,0,M("263032","plain",.871f,.229f),36,(.006f,.192f),(.013f,.179f),
                    (.017f,.162f),(.024f,.116f),(.029f,.064f),(.03f,0));
                Ring(Y*.014f,.177f,.004f,iron,32);
                Back();
                for(int j=0;j<3;j++){
                    float u=x+.021f+.107f*j;
                    Block(u,.815f,-.737f,.004f,.017f,.003f,iron,Z*(j*9));
                    Rod(V(u,.789f,-.733f),V(u,.789f,-.736f),.024f,bone,11);
                    for(int i=-2;i<=2;i++){
                        var tick=V(u,.789f,-.702f)+Quaternion.Euler(0,0,i*37)*Y*.054f;
                        Rod(tick,tick-Z*.003f,.0019f,iron,6);
                    }
                }
                var hot=V(-.284f+.093f*k,1.027f,.046f);
                Rod(hot+Z*.109f,hot,.021f,brass,11);
                Rod(hot-Y*.139f,hot,.013f,steel);
                Rod(hot,hot-Z*.064f,.01f,brass);
                At(hot-Z*.056f,X*90);
                Ring(Vector3.zero,.036f,.006f,k>0?spruce:clay,14);
                Rod(-X*.031f,X*.031f,.004f,iron,6);
                Back();
            }
            foreach(int k in sides){
                float x=.339f*k;
                Block(x,.072f,-.675f,.624f,.007f,.004f,iron);
                Cabinet(V(x+.236f,.103f,-.678f),V(.102f,.092f,.009f),.004f,Ivory,20);
                Block(x+.237f,.139f,-.684f,.039f,.004f,.002f,iron);
            }
            Towels(V(.341f,.889f,-.344f),n,4,.509f);
            WashJug(V(-.489f,.889f,-.349f),9,bone,spruce);
            Bottle(V(-.312f,.889f,-.387f),.036f,.122f,spruce,true);
            WashJug(V(-.186f,.889f,-.327f),-11,n==1?slate:spruce,clay);
            if(n!=0)Bottle(V(-.314f,.889f,-.221f),.037f,.161f,iron,true);
        }
        void Towels(Vector3 basePoint,int n,int count,float width=.407f)
        {
            for(int j=0;j<count;j++){
                var m=(j+n)%4==0?Cloth("wool",n%2==0?"753b30":"405345"):j%2==0?Towelling:Linen;
                var shift=V(.018f*Sin(j+n),.034f+.07f*j,.019f*Cos(j*4+n));
                At(basePoint+shift,Y*(4*Sin(j*2+n)));
                Pad(Vector3.zero,V(width,.087f,.304f),m,Vector3.zero,n*7+j,m,.23f,28);
                Back();
            }
        }
        void LinenRack(int n)
        {
            Remove((m,p)=>m.StartsWith("Inside",StringComparison.Ordinal));
            Stock(n,false);
        }
        void Stock(int n,bool workshop)
        {
            for(int j=0;j<4;j++){
                float y=.1815f+.433f*j;
                for(int i=0;i<2;i++){
                    float x=-.24f+i*.471f;
                    if(j==0||j==2&&i==1){
                        // Add an inset lip and an actual folded handhold around the old bin.
                        At(V(x,y,-.203f));
                        Cord(t=>Loop(.425f,.339f,.012f,t)+Y*.266f,40,.006f,workshop?iron:oak);
                        Block(0,.164f,-.185f,.105f,.043f,.011f,carbon);
                        Block(0,.188f,-.189f,.123f,.009f,.018f,brass);
                        if(!workshop){
                            for(int k=0;k<16;k++){
                                float h=.013f+.0156f*k;
                                if(k>7&&k<13)continue;
                                Cord(t=>V(.417f*(t-.5f),h,-.169f+.004f*Sin(t*Tau*8+k*PI)),32,.0041f,k%3==1?walnut:oak,4);
                            }
                        }
                        else for(int k=0;k<5;k++)Block(.073f*(k-2),.139f,-.171f,.007f,.235f,.009f,steel);
                        Back();
                    }
                    else if(workshop&&j==3&&i==0){
                        for(int k=0;k<3;k++)Bottle(V(x+(k-1)*.137f,y,-.225f+.037f*Cos(k+n)),.056f,
                            .218f+.041f*Sin(k+n),k==2?walnut:k==0?iron:spruce,k%2==0);
                    }
                    else Towels(V(x,y,-.201f),n+3*j+i,3+j%2);
                }
            }
        }
    }
}
