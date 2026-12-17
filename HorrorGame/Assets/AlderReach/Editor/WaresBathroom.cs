using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        void Bath(int n)
        {
            Remove((m,p)=>true);
            var enamel=Ivory;
            // The return from the rolled rim to the floor of the tub is one smooth casting.
            At(Z*-.465f);
            var stations=new (float y,float w,float d,float r)[]{
                (.055f,1.666f,.691f,.082f),(.071f,1.702f,.702f,.082f),
                (.098f,1.702f,.702f,.08f),(.122f,1.751f,.743f,.09f),
                (.156f,1.767f,.749f,.083f),(.483f,1.786f,.762f,.073f),
                (.51f,1.786f,.762f,.078f),(.513f,1.835f,.804f,.081f),
                (.531f,1.858f,.825f,.085f),(.551f,1.851f,.821f,.083f),
                (.562f,1.829f,.801f,.081f),(.565f,1.639f,.619f,.101f),
                (.552f,1.58f,.572f,.115f),(.524f,1.564f,.547f,.118f),
                (.298f,1.456f,.503f,.148f),(.212f,1.373f,.46f,.151f),
                (.176f,1.269f,.412f,.131f),(.162f,1.17f,.31f,.112f),(.159f,1.102f,.291f,.1f)};
            Vector3 Shell(float u,float v){
                var t=stations[RoundToInt(v*(stations.Length-1))];
                return Y*t.y+Loop(t.w,t.d,t.r,u);
            }
            Grid(enamel,72,stations.Length-1,Shell,4.912f,1.24f,true);
            Cabinet(V(0,.134f,0),V(1.32f,.05f,.407f),.014f,enamel,48);
            Cord(t=>Loop(1.761f,.75f,.084f,t)+Y*.127f,72,.006f,steel);
            foreach(int k in sides)foreach(int s in sides)
                Turn(k*.724f,0,s*.254f,iron,11,(0,.051f),(.021f,.053f),(.044f,.031f),(.103f,.049f),(.114f,.051f));
            Rod(V(-.497f,.16f,0),V(-.497f,.168f,0),.034f,steel,17);
            Rod(V(-.497f,.168f,0),V(-.497f,.17f,0),.024f,iron,14);
            Back();
            foreach(int k in sides){
                var p=V(.927f*k,.091f,-.875f);
                Rod(p,p+Y*1.947f,.014f,steel,12);
                Turn(.927f*k,.071f,-.875f,steel,12,(0,.032f),(.028f,.031f),(.041f,.021f),(.072f,.018f));
                Ellipsoid(p+Y*1.947f,V(.03f,.028f,.029f),brass,12,7);
            }
            Rod(V(-.929f,2.038f,-.875f),V(.929f,2.038f,-.875f),.013f,steel,14);
            // Slide the curtain towards the foot, with the centre of each hem bagging
            // under its own weight. The holes, hooks and header follow the same folds.
            float width=.528f+n*.048f;
            Vector3 Sheet(float u,float v){
                float y=1.991f-1.565f*v;
                float phase=Tau*8*u+.44f*Sin(v*4+n)+v*1.37f*Sin(u*6);
                float x=.883f-width*(1-u)+v*.041f*Sin(u*5+1)+.006f*Sin(v*8+u*37);
                float z=-.916f+.033f*Sin(phase)+.009f*Sin(phase*2.14f)+.022f*Sin(v*6+u*3+n);
                y-=.018f*Sq(Sin(8*PI*u))+.012f*Sin(u*28+v*6)*v;
                return V(x,y,z);
            }
            var stripe=Waffle(n+1);
            Grid(Linen,72,30,Sheet,.872f,1.564f,stripe:(i,j)=>j==25||j==27?stripe:Linen);
            Cord(t=>Sheet(t,1),72,.003f,Linen);
            Cord(t=>Sheet(t,0),72,.002f,Linen);
            for(int j=0;j<=8;j++){
                var a=Sheet(j/8f,0);
                var b=V(a.x,2.038f,-.875f);
                var axis=(b-a)*.5f;
                Cord(t=>(a+b)*.5f+axis*(1.61f*Cos(Tau*t))+V(0,-axis.z,axis.y)*(.793f*Sin(Tau*t)),14,.0031f,steel);
                Rod(a-Z*.006f,a+Z*.006f,.006f,brass);
            }
            // Gooseneck riser, perforated brass rose, diverter and hand taps.
            var start=V(-.836f,.513f,-.451f);
            Rod(start,start+Y*1.354f,.015f,steel,13);
            Cord(t=>Cubic(start+Y*1.351f,V(-.836f,2.025f,-.451f),V(-.622f,1.974f,-.451f),
                V(-.601f,1.907f,-.451f),t),14,.015f,steel,9);
            At(V(-.595f,1.89f,-.451f),Z*17);
            Turn(0,0,0,steel,22,(-.043f,.076f),(-.033f,.078f),(-.026f,.07f),(-.017f,.046f),(-.002f,.021f),(.024f,.018f));
            Rod(Y*-.042f,Y*-.047f,.069f,iron,17);
            for(int i=0;i<29;i++){
                var p=Y*-.048f+Arc(i*2.39f)*(.012f* Sqrt(i));
                Rod(p,p-Y*.001f,.003f,steel,5);
            }
            Back();
            foreach(int k in sides){
                float z=-.451f+.118f*k;
                Turn(-.833f,.56f,z,steel,12,(0,.036f),(.019f,.033f),(.023f,.021f),(.145f,.015f));
                Rod(V(-.836f,.692f,z),V(-.757f,.692f,z),.019f,steel);
                Rod(V(-.763f,.692f,z-.035f),V(-.763f,.692f,z+.035f),.011f,enamel);
                Rod(V(-.763f,.658f,z),V(-.763f,.726f,z),.011f,enamel);
            }
            Rod(V(-.833f,.692f,-.572f),V(-.833f,.692f,-.333f),.019f,steel);
            Cord(t=>Cubic(V(-.833f,.692f,-.45f),V(-.731f,.692f,-.45f),V(-.656f,.688f,-.45f),V(-.656f,.639f,-.45f),t),
                12,.018f,steel,9);
            Bottle(V(-.713f,.565f,-.125f),.037f,.168f,n%2==0?spruce:bone,true);
            Bottle(V(-.597f,.565f,-.124f),.041f,.106f,clay,false);
            At(V(-.145f,.551f,-.876f));
            Rag(.299f,.14f,.217f,n+2,Towelling,Trim,.21f);Back();
            Cabinet(V(-.01f,.017f,-1.321f),V(1.132f,.022f,.564f),.009f,Cloth("wool",n%2==0?"654538":"485351"),46);
            Cord(t=>V(-.01f,.029f,-1.321f)+Loop(1.043f,.46f,.041f,t),60,.0039f,Trim);
        }

        void Toilet(int n)
        {
            // The original finish pass already supplies the hinged lid above y .454.
            Remove((m,p)=>true);
            var m=Ivory;
            Cabinet(V(0,.573f,-.156f),V(.455f,.436f,.236f),.034f,m,44);
            Cabinet(V(0,.794f,-.156f),V(.483f,.059f,.259f),.022f,m,42);
            Cord(t=>V(0,.764f,-.156f)+Loop(.459f,.243f,.027f,t),42,.003f,steel);
            Rod(V(.136f,.703f,-.269f),V(.136f,.703f,-.306f),.024f,steel,12);
            Rod(V(.136f,.703f,-.301f),V(.206f,.694f,-.301f),.012f,steel,9,.015f);
            var sections=new (float y,float x,float z,float at)[]{
                (.004f,.163f,.223f,.365f),(.021f,.169f,.228f,.365f),(.031f,.17f,.226f,.365f),
                (.043f,.161f,.209f,.37f),(.046f,.15f,.194f,.37f),(.071f,.143f,.185f,.376f),
                (.153f,.128f,.162f,.387f),(.197f,.128f,.153f,.403f),(.222f,.147f,.173f,.424f),
                (.244f,.181f,.216f,.446f),(.278f,.202f,.251f,.461f),(.318f,.218f,.278f,.465f),
                (.346f,.226f,.287f,.465f),(.391f,.231f,.289f,.467f),(.399f,.235f,.291f,.467f),
                (.411f,.234f,.289f,.467f),(.419f,.226f,.286f,.467f),(.418f,.187f,.245f,.467f)};
            Grid(m,36,sections.Length-1,(u,v)=>{
                var a=sections[RoundToInt(v*(sections.Length-1))];
                return V(a.x*Cos(u*Tau),a.y,-a.at-a.z*Sin(u*Tau));
            },1.33f,.57f,true);
            Cabinet(V(0,.367f,-.236f),V(.331f,.107f,.244f),.046f,m,36);
            Ellipsoid(V(0,.439f,-.482f),V(.222f,.028f,.277f),n%2==0?m:walnut,34,11,.56f);
            foreach(int k in sides){
                var p=V(.119f*k,.423f,-.281f);
                Rod(p-X*.037f,p+X*.037f,.017f,steel,11);
            }
            Cord(t=>Cubic(V(-.163f,.376f,-.123f),V(-.241f,.262f,-.126f),V(-.227f,.146f,-.103f),V(-.21f,.006f,-.113f),t),
                15,.009f,steel,7);
        }
        void Basin(int n)
        {
            // Leave mirror, medicine cabinet light and original plinth intact.
            Remove((m,p)=>p.y<1.112f&&!m.StartsWith("wood ",StringComparison.Ordinal)&&!m.Contains("29343a"));
            var baseCoat=M(n==1?"6a796d":"a4a18d","paint",.412f);
            Cabinet(V(0,.441f,-.301f),V(.792f,.734f,.533f),.015f,baseCoat,40);
            foreach(int k in sides){
                float x=k*.19f;
                Cabinet(V(x,.452f,-.574f),V(.371f,.668f,.038f),.01f,baseCoat,28);
                foreach(int j in sides){
                    Block(x+.162f*j,.452f,-.596f,.029f,.654f,.011f,baseCoat);
                    Block(x,.452f+.304f*j,-.596f,.306f,.046f,.011f,baseCoat);
                    Block(.371f*k,.452f+.226f*j,-.597f,.019f,.063f,.022f,iron);
                }
                var p=V(.063f*k,.702f,-.596f);
                Rod(p,p-Z*.026f,.009f,brass);
                Ellipsoid(p-Z*.033f,V(.018f,.018f,.015f),brass,12,7);
            }
            var section=new (float w,float d,float r,float y)[]{
                (.82f,.594f,.041f,.803f),(.851f,.615f,.043f,.814f),(.854f,.619f,.044f,.857f),
                (.847f,.616f,.042f,.874f),(.829f,.6f,.041f,.881f),(.62f,.398f,.085f,.884f),
                (.594f,.373f,.093f,.88f),(.566f,.351f,.098f,.865f),(.553f,.34f,.097f,.847f),
                (.532f,.318f,.097f,.823f),(.467f,.251f,.093f,.812f),(.346f,.208f,.086f,.809f)};
            Grid(Ivory,56,section.Length-1,(u,v)=>{
                var q=section[RoundToInt(v*(section.Length-1))];
                return V(0,q.y,-.32f-.025f*Ease(.12f,.5f,v))+Loop(q.w,q.d,q.r,u);
            },2.211f,.458f,true);
            Cabinet(V(0,.7975f,-.342f),V(.412f,.023f,.239f),.009f,Ivory,36);
            Rod(V(0,.808f,-.326f),V(0,.812f,-.326f),.029f,steel,16);
            Rod(V(0,.812f,-.326f),V(0,.813f,-.326f),.017f,iron,13);
            foreach(int k in sides){
                float x=.131f*k;
                Turn(x,.883f,-.096f,steel,14,(0,.032f),(.012f,.034f),(.016f,.026f),(.023f,.021f),(.046f,.015f));
                Rod(V(x-.038f,.926f,-.096f),V(x+.038f,.926f,-.096f),.009f,Ivory,9);
                Rod(V(x,.926f,-.06f),V(x,.926f,-.132f),.009f,Ivory,9);
                Rod(V(x,.928f,-.096f),V(x,.941f,-.096f),.012f,k==1?spruce:clay,9);
            }
            Turn(0,.883f,-.091f,steel,15,(0,.033f),(.016f,.029f),(.019f,.022f),(.046f,.019f));
            Cord(t=>Cubic(V(0,.927f,-.091f),V(0,1.079f,-.091f),V(0,1.065f,-.271f),V(0,.978f,-.271f),t),
                18,.015f,steel,10);
            Rod(V(0,.991f,-.271f),V(0,.966f,-.271f),.018f,steel,13);
            At(V(-.342f,.882f,-.239f));
            Turn(0,0,0,spruce,14,(0,.033f),(.008f,.039f),(.096f,.044f),(.101f,.044f),(.101f,.04f),(.02f,.035f),(.02f,0));
            for(int k=-1;k<=1;k++){
                var q=V(k*.041f,.196f+.015f*Sin(k+n),-.013f*k);
                Rod(Y*.036f,q,.006f,k==0?clay:bone,7);
                Block(q.x,q.y,q.z,.012f,.031f,.01f,bone);
                Block(q.x,q.y,q.z-.006f,.014f,.021f,.008f,chalk);
            }
            Back();
            Bottle(V(.345f,.882f,-.178f),.038f,.163f,clay,true);
            if(n%2==0)Bottle(V(.357f,.882f,-.269f),.032f,.189f,bone,true);
            Cabinet(V(.349f,.893f,-.379f),V(.105f,.025f,.136f),.011f,Ivory,20);
            Ellipsoid(V(.349f,.911f,-.379f),V(.037f,.018f,.057f),chalk,14,8,.56f);
        }
    }
}
