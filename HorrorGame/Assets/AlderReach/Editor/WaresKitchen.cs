using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        Material Ivory=>M("d8cdb7","plain",.641f);
        void Mug(Vector3 p,float angle,Material m)
        {
            At(p,Y*angle);
            Turn(0,0,0,m,19,(0,.032f),(.004f,.034f),(.007f,.033f),(.012f,.039f),
                (.021f,.042f),(.079f,.043f),(.089f,.044f),(.091f,.041f),(.086f,.039f),
                (.021f,.036f),(.015f,.031f),(.015f,0));
            Cord(t=>V(.039f+.031f*Sin(PI*t),.048f-.028f*Cos(PI*t),0),14,.006f,m,7);
            Ring(Y*.083f,.043f,.0016f,brass,19);
            Rod(Y*.071f,Y*.072f,.038f,walnut,19);
            Back();
        }
        void Plate(Vector3 p,float r,Material decorative)
        {
            At(p);
            Turn(0,0,0,Ivory,28,(0,.506f*r),(.005f,.521f*r),(.007f,.656f*r),(.02f,.96f*r),
                (.023f,r),(.027f,r),(.028f,.91f*r),(.014f,.634f*r),(.012f,0));
            Ring(Y*.028f,.952f*r,.0017f,decorative,28);
            Ring(Y*.023f,.801f*r,.0014f,decorative,28);
            Back();
        }
        void Cooker(int n)
        {
            // Rebuild the old enamel kettle, exposed heating coils and stacked plates.
            Remove((m,p)=>p.x>.914f&&p.y>.9266f&&p.y<1.32f
                ||Abs(p.y-.8585f)<.0001f&&p.x>-.916f
                ||p.y>.849f&&p.y<.873f&&Abs(p.x)<.327f&&p.z>-.524f&&p.z<-.102f
                ||p.x< -1.437f&&p.x> -1.489f&&p.y>.897f&&p.y<1.458f&&m.Contains("95978e")
                ||p.x<-.927f&&p.x> -1.397f&&p.y>.928f&&p.y<1.563f&&(p.y<1.19f||p.y>1.30f)&&p.z<-.691f
                ||Abs(p.x)<.024f&&p.z>-.312f&&p.z<-.078f&&p.y>.917f&&p.y<1.232f&&m.Contains("95978e")
                ||p.x<-.454f&&p.x>-.744f&&p.z<-.221f&&p.z>-.518f&&p.y>.917f&&p.y<1.039f);
            Postcards(n);
            Block(1.212f,.931f,-.345f,.646f,.01f,.632f,Ivory);
            for(int k=0;k<4;k++){
                var p=V(1.212f+(k%2==0?-.145f:.145f),.936f,-.352f+(k<2?-.151f:.151f));
                At(p);
                Turn(0,0,0,iron,24,(0,.118f),(.007f,.121f),(.01f,.117f),(.009f,.108f),(.004f,.098f),(.004f,0));
                Ring(Y*.008f,.118f,.0022f,steel,24);
                Cord(t=>Arc(t*Tau*4.4f)*(.021f+.077f*t)+Y*.01f,69,.0052f,carbon,5);
                Back();
                var knob=V(.979f+k*.146f,.82f,-.711f);
                for(int j=-3;j<=3;j++){
                    var a=Quaternion.Euler(0,0,j*34)*Y*.049f+knob;
                    Rod(a+Z*.048f,a+Z*.043f,j==0?.004f:.002f,iron,6);
                }
            }
            At(V(1.067f,.951f,-.201f),Y*(11+n*11));
            var enamel=n==2||n==3?spruce:M("78352a","paint",.65f);
            Turn(0,0,0,enamel,30,(0,.079f),(.006f,.099f),(.016f,.109f),(.041f,.116f),(.087f,.115f),
                (.116f,.105f),(.136f,.087f),(.144f,.076f),(.15f,.072f),(.152f,.068f),(.147f,.065f));
            Ring(Y*.015f,.11f,.003f,steel,28);
            Ring(Y*.149f,.069f,.003f,steel,24);
            Turn(0,.149f,0,enamel,24,(0,.069f),(.005f,.066f),(.011f,.051f),(.017f,.025f),(.017f,0));
            Turn(0,.166f,0,carbon,16,(0,.012f),(.009f,.014f),(.019f,.024f),(.027f,.022f),(.029f,0));
            Cord(t=>Cubic(V(.084f,.072f,0),V(.141f,.084f,0),V(.145f,.141f,0),V(.175f,.177f,0),t),
                9,.034f,enamel,12,t=>1-.39f*t);
            Rod(V(.17f,.171f,0),V(.183f,.188f,0),.023f,steel,16);
            Rod(V(.18f,.184f,0),V(.184f,.19f,0),.018f,carbon,14);
            Vector3 Arch(float t)=>V(0,.117f+.153f*Sin(t*PI),.112f*Cos(t*PI));
            Cord(Arch,19,.0076f,steel,7);
            Cord(t=>Arch(.269f+t*.462f),14,.0137f,carbon,9);
            foreach(int k in sides){
                var a=V(0,.112f,.091f*k);
                Rod(a,a+Z*.027f*k,.016f,steel);
            }
            Back();
            At(V(1.206f,.707f,-.744f));
            Rag(.352f,.055f,.202f,n,Cloth("dish","bcae94"),Waffle(n),.028f);
            Back();
            Block(1.212f,.182f,-.671f,.583f,.073f,.016f,Ivory);
            Rod(V(1.031f,.193f,-.695f),V(1.393f,.193f,-.695f),.009f,steel);
            foreach(int k in sides){
                float x=1.212f+k*.179f;
                Rod(V(x,.193f,-.695f),V(x,.193f,-.672f),.009f,steel);
            }
            // Touched edges and used-up dishwashing supplies at the drainer.
            At(V(0,.925f,-.309f));
            Cord(t=>Loop(.617f,.376f,.038f,t),52,.004f,steel,6);
            Back();
            DeepSink();
            foreach(int k in sides){
                float x=.137f*k;
                Turn(x,.915f,-.092f,steel,16,(0,.036f),(.009f,.033f),(.016f,.031f),(.027f,.019f));
                Rod(V(x,.98f,-.092f),V(x,.99f,-.092f),.015f,k>0?slate:clay,12);
            }
            Turn(0,.916f,-.106f,steel,19,(0,.036f),(.012f,.034f),(.017f,.028f),(.042f,.019f),(.181f,.017f));
            Cord(t=>V(0,1.097f+.092f*Sin(t*PI),-.196f+.09f*Cos(t*PI)),22,.017f,steel,12);
            Rod(V(0,1.098f,-.286f),V(0,1.063f,-.286f),.02f,steel,17);
            for(int k=0;k<4;k++)Plate(V(-.584f,.916f+k*.017f,-.374f),.118f,spruce);
            Bottle(V(-.394f,.916f,-.128f),.037f,.189f,bone,true);
            Bottle(V(.416f,.916f,-.319f),.033f,.141f,spruce,true);
            for(int k=0;k<3;k++){
                float x=.419f+.159f*k;
                Ring(V(x,1.043f-.019f*k,-.157f),.067f,.0028f,brass);
                Rod(V(x,1.062f-.019f*k,-.157f),V(x,1.084f-.019f*k,-.157f),.018f,walnut);
                Grid(chalk,12,1,(u,v)=>V(x,.952f+.031f*v,-.157f)+Arc(1.032f+u*1.068f)*.068f,.074f,.031f);
                Grid(clay,8,1,(u,v)=>V(x,.958f+.003f*v,-.157f)+Arc(1.133f+u*.866f)*.069f,.057f,.003f);
                Grid(walnut,7,1,(u,v)=>V(x,.965f+.009f*v,-.157f)+Arc(1.294f+u*.551f)*.069f,.037f,.009f);
            }
            Utensils(V(-.711f,.916f,-.107f),n);
            if(n%2==0){
                At(V(.642f,.916f,-.659f));
                Rag(.216f,.318f,.132f,n,Waffle(n),Linen,.159f);
                Back();
            }
            else{
                Cabinet(V(.674f,.929f,-.439f),V(.322f,.024f,.246f),.011f,oak,28);
                Teaspoon(V(.703f,.947f,-.483f),17);
                Ellipsoid(V(.598f,.99f,-.408f),V(.044f,.052f,.041f),reed,15,8);
                Rod(V(.598f,1.033f,-.408f),V(.593f,1.048f,-.418f),.0028f,walnut,5);
            }
        }
        void Utensils(Vector3 p,int n)
        {
            At(p);
            Turn(0,0,0,n%2==0?walnut:spruce,18,(0,.062f),(.012f,.071f),(.14f,.073f),
                (.148f,.07f),(.148f,.065f),(.133f,.063f),(.014f,.06f),(.014f,0));
            Ring(Y*.135f,.073f,.0024f,brass);
            for(int i=0;i<7;i++){
                var a=Arc(i*2.39f+n*.1f);
                At(a*.023f+Y*.046f,V(a.z*13,11*i,-a.x*12));
                float h=.251f+.037f*Sin(i*2.13f);
                Rod(Vector3.zero,Y*h,.007f,i%3==2?iron:oak,8);
                if(i%3==1)Block(0,h,0,.038f,.064f,.006f,oak);
                else Ellipsoid(Y*h,V(.023f,.034f,.008f),i%3==2?steel:oak,11,7);
                Back();
            }
            Back();
        }

        void Breakfast(int n)
        {
            // Keep both original place settings on the new table.
            Remove((m,p)=>p.y<.7556f||p.y>.7556f&&Abs(p.x)>.583f||p.y>.7688f&&Abs(p.x)<.194f
                ||p.y>.766f&&p.y<.801f&&Abs(p.x)<.537f&&Abs(p.x)>.241f&&Abs(p.z)<.138f);
            KitchenSet(n);
            foreach(int k in sides){
                float x=k*.381f;
                Plate(V(x,.765f,0),.131f,n%2==1?brass:spruce);
                Ring(V(x-.116f*k,.843f,-.237f*k),.041f,.002f,brass,18);
                At(V(.018f,.767f,.002f*k+.111f));
                for(int i=0;i<3;i++){
                    float a=n+.756f*i+k*2.389f;
                    var t=Arc(a);
                    var p=t*(.127f+.034f*Sin(a)) + Y*(.506f+.076f*Cos(a));
                    var q=Y*.218f+t*.013f;
                    var slant=Arc(a+PI*.5f);
                    Vector3 Stem(float v)=>Vector3.Lerp(q,p,v)+slant*.019f*Sin(PI*v);
                    Cord(Stem,8,.0027f,LeafGreen,5,t0=>1-.57f*t0);
                    for(int j=0;j<5;j++){
                        float u=.272f+j*.143f;
                        var b=Stem(u);
                        var tip=b+slant*(j%2==0?.037f:-.037f)+Y*.042f+t*.016f;
                        Rod(b,tip,.0018f,reed,5,.0009f);
                        if(j==0)Leaf(b,tip+t*.063f,.014f,.019f,.007f,LeafGreen);
                        else Ellipsoid(tip,V(.006f,.01f,.006f),n%2==1&&i==2?clay:bone,6,4);
                    }
                }
                Back();
            }
            At(V(.018f,.769f,.111f));
            Turn(0,0,0,n==2?spruce:oak,23,(0,.044f),(.011f,.059f),(.051f,.073f),(.081f,.079f),
                (.117f,.073f),(.168f,.043f),(.199f,.031f),(.236f,.034f),(.242f,.039f),
                (.249f,.039f),(.25f,.034f),(.226f,.028f),(.15f,.028f));
            Ring(Y*.242f,.038f,.0021f,brass);
            Ring(Y*.043f,.073f,.003f,brass);
            Back();
            if(n==1||n==0)FruitBowl(n);
            else if(n==4)Volume(.008f,.769f,-.201f,.161f,.222f,.023f,-14,walnut);
            else{
                foreach(int k in sides){
                    At(V(-.018f+.046f*k,.769f,-.058f+.015f*k));
                    Turn(0,0,0,k>0?bone:iron,14,(0,.031f),(.049f,.029f),(.087f,.021f),(.092f,.024f),(.094f,0));
                    Ring(Y*.089f,.024f,.0024f,brass);
                    for(int j=-1;j<=1;j++)Rod(V(j*.009f,.094f,0),V(j*.009f,.095f,0),.0018f,carbon,5);
                    Back();
                }
                Plate(V(.003f,.769f,-.25f),.091f,brass);
                Mug(V(.003f,.782f,-.25f),8,n==2?clay:bone);
            }
        }
    }
}
