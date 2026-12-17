using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        Material LeafGreen=>M("425531","plain",.37f);
        Material LeafShade=>M("29392a","plain",.343f);
        void Leaf(Vector3 basePoint,Vector3 tip,float span,float lift,float twist,Material m)
        {
            Vector3 side=Vector3.Cross(Y,tip-basePoint).normalized;
            Vector3 n=Vector3.Cross(tip-basePoint,side).normalized;
            Vector3 Blade(float u,float t){
                float a=u*2-1,open=Pow(Max(0,Sin(PI*t)),.792f);
                var mid=Vector3.Lerp(basePoint,tip,t)+Y*(lift*open);
                float camber=Abs(a)*span*.254f+a*twist*Sin(t*4);
                return mid+open*(side*(a*span)+n*camber);
            }
            Grid(m,2,5,Blade,span*2,(tip-basePoint).magnitude);
        }
        void Plant(int n)
        {
            // Upper whorls, bent by the clear side of the window.
            var a=V(.022f,.412f,0);var b=V(-.047f,.81f,.042f);
            var c=V(.163f,1.223f,-.061f);var d=V(-.047f,1.558f,0);
            Vector3 Stem(float t)=>Cubic(a,b,c,d,t);
            Cord(Stem,12,.021f,walnut,8,t=>1-.837f*t);
            for(int i=0;i<13;i++){
                float angle=i*2.39f+n;
                var start=Stem(.349f+i*.046f);
                var tangent=Arc(angle);var side=Arc(angle+PI*.5f);
                var end=start+tangent*(.262f-.009f*i)+Y*(.19f+.062f*Sin(angle*5));
                Vector3 Twig(float t)=>Vector3.Lerp(start,end,t)+Y*.031f*Sin(t*PI);
                Cord(Twig,5,.006f,LeafShade,5,t=>1-.65f*t);
                for(int j=0;j<6;j++){
                    var q=Twig(.34f+j*.132f);
                    float s=(j%2==0?1:-1);
                    var dest=q+tangent*(.105f+j*.007f)+side*(.092f*s)+Y*(.056f*Sin(i+j)-.047f);
                    Leaf(q,dest,.049f,.038f+.011f*Sin(j),s*.018f,(j+i)%3==0?LeafShade:LeafGreen);
                }
            }
            Ring(Y*.406f,.221f,.005f,clay,32);
            for(int j=0;j<25;j++){
                var p=Y*.418f+Arc(j*2.389f)*(.019f+j*.007f);
                Ellipsoid(p,V(.017f,.004f,.011f),j%3==0?iron:walnut,6,4);
            }
        }
        void Keepsakes(int n,Transform couch)
        {
            if(n%3!=1){
                At(couch.localPosition,couch.localEulerAngles);
                At(V(1.456f,0,-.566f));Plant(n);Back();Back();
            }
            if(n>=24||n%4==3)return;
            float s=Sign(couch.localPosition.x);
            At(V(s*2.808f,.39f,-4.612f),Y*180);
            if(n%4==0||n%4==1){
                float z=n%4==0?-.978f:-.972f;
                float w=n%4==0?.826f:.551f;
                var mat=Cloth("duck",n%3==2?"5d4e3c":"783d36");
                Pad(V(0,.485f,z),V(w,.098f,.396f),mat,Vector3.zero,n+61,mat,.229f,36);
                int count=n%4==0?32:22;
                for(int j=0;j<count;j++){
                    var tip=V((j/(float)(count-1)-.5f)*(w-.058f),.431f,z-.181f);
                    Rod(tip,tip-Z*.004f,.0038f,brass,5);
                }
                if(n%4==0)Upright(n);
                else Typewriter(n);
            }
            else{
                Volume(.544f,.562f,-.303f,.226f,.282f,.032f,-7,slate);
                FramedPrint(V(-.524f,.563f,-.22f),-17,n);
                for(int j=0;j<2;j++)for(int k=0;k<10;k++){
                    var p=V(.331f,.948f+j*.108f,-.61f)+Quaternion.Euler(0,0,k*27-30)*Y*.051f;
                    Rod(p+Z*.024f,p,.0027f,bone,5);
                }
            }
            Back();
        }
        void Upright(int n)
        {
            Volume(-.504f,1.241f,-.164f,.212f,.232f,.029f,-11,walnut);
            Volume(-.514f,1.27f,-.157f,.158f,.212f,.021f,1,slate);
            Volume(.259f,1.241f,-.173f,.191f,.226f,.026f,13,clay);
            foreach(int k in sides){
                float x=k*.677f;
                for(int j=0;j<3;j++){
                    float y=.19f+.182f*j;
                    Turn(x,y,-.529f,walnut,12,(0,.028f),(.012f,.041f),(.027f,.041f),
                        (.034f,.037f),(.039f,.033f),(.066f,.026f));
                }
                Block(.623f*k,.994f,-.354f,.011f,.373f,.018f,oak);
                Block(.598f*k,.994f,-.356f,.003f,.351f,.01f,brass);
                Cord(t=>V(.678f*k,.837f+.11f*Sq(t),-.579f+t*.245f),12,.023f,walnut,9);
                Rod(V(.104f*k,.808f,-.413f),V(.104f*k,.827f,-.413f),.008f,brass,9);
                Block(.104f*k,.821f,-.413f,.174f,.009f,.018f,brass);
            }
            Block(0,.641f,-.605f,1.377f,.008f,.012f,walnut);
            Block(0,.659f,-.608f,1.362f,.002f,.002f,brass);
            At(V(.526f,1.24f,-.181f),V(0,11,0));
            foreach(int k in sides)foreach(int j in sides)Rod(V(k*.061f,0,j*.055f),V(k*.061f,.02f,j*.055f),.009f,iron);
            Cabinet(V(0,.021f,0),V(.16f,.026f,.156f),.007f,walnut,24);
            for(int i=0;i<4;i++){
                At(Vector3.zero,Y*(90*i));
                Panel(V(.076f,.03f,-.076f),V(-.076f,.03f,-.076f),V(-.028f,.271f,-.028f),V(.028f,.271f,-.028f),walnut);
                Rod(V(.076f,.031f,-.076f),V(.028f,.271f,-.028f),.004f,oak,6);
                Back();
            }
            Block(0,.27f,0,.058f,.009f,.058f,walnut);
            At(V(0,.036f,-.077f),X*11);
            Panel(V(.046f,.04f,0),V(-.046f,.04f,0),V(-.013f,.222f,0),V(.013f,.222f,0),carbon);
            for(int i=0;i<21;i++){
                float y=.065f+i*.0072f;
                Block(0,y,-.002f,i%4==0?.031f:.019f,.0016f,.001f,brass);
            }
            Rod(V(0,.047f,-.004f),V(0,.218f,-.004f),.0025f,brass,7);
            Block(0,.132f,-.009f,.018f,.024f,.011f,brass);
            Rod(V(0,.018f,0),V(0,.018f,-.007f),.008f,brass,10);
            Back();Back();
        }
        void Typewriter(int n)
        {
            At(V(0,.773f,-.344f),Y*-3);
            foreach(int k in sides){
                float x=.123f*k;
                Turn(x,.18f,.025f,iron,15,(0,.044f),(.009f,.044f),(.011f,.039f),(.019f,.039f),(.02f,.044f),(.024f,.044f),(.024f,0));
                Ring(V(x,.205f,.025f),.032f,.0017f,brass,16);
                Rod(V(x,.203f,.025f),V(x,.211f,.025f),.006f,steel,9);
                var p=V(k*.249f,.218f,.106f);
                Rod(p,p+X*.018f*k,.024f,carbon,12);
                Rod(V(.177f*k,.055f,-.156f),V(.177f*k,.129f,-.008f),.007f,iron,7);
                Rod(V(.168f*k,.19f,.106f),V(.172f*k,.231f,.043f),.006f,steel);
            }
            Rod(V(-.182f,.216f,.052f),V(.184f,.216f,.052f),.004f,steel);
            Rod(V(-.191f,.228f,.111f),V(-.289f,.254f,.028f),.005f,steel);
            Rod(V(-.29f,.254f,.028f),V(-.29f,.254f,-.027f),.009f,carbon);
            Block(0,.144f,-.012f,.151f,.024f,.004f,brass);
            Block(0,.144f,-.015f,.146f,.019f,.003f,carbon);
            for(int j=0;j<9;j++)Block(.011f*(j-4),.142f,-.017f,.005f,.01f+.004f*Cos(j*1.4f),.001f,brass);
            for(int j=0;j<4;j++)for(int k=-6;k<=6;k++){
                var p=V(.0257f*k,.076f+.014f*j,-.137f+.032f*j);
                if(j!=3)Block(p.x,p.y+.0006f,p.z,.0026f,.001f,.006f,carbon,Y*((j+k)%6*13));
                Ring(p,.0108f,.0012f,brass,9);
            }
            Back();
            Volume(-.45f,.773f,-.393f,.159f,.196f,.021f,5,n%2==0?clay:slate);
            At(V(.489f,.912f,-.292f),Y*5);
            foreach(int k in sides)Block(.039f*k,0,0,.002f,.003f,.268f,Trim);
            Block(0,.001f,0,.214f,.003f,.003f,Trim);
            Back();
        }
    }
}
