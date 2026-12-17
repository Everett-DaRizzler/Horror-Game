using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class CivicFinish
    {
        void Relay()
        {
            Push(V(6.714f,.26f,9));
            // Head rails and expansion strips tie the panel returns to the existing floor datum.
            for(int i=0;i<3;i++){
                int side=i==0?0:i==1?-1:1;
                bool back=side==0;
                Push(V(side*3.054f,0,back?2.813f:0),V(0,side*90,0));
                float width=back?6.071f:5.56f;
                int n=back?16:17;
                for(int j=0;j<n;j++){
                    float x=width*((j+.5f)/n-.5f);
                    B(x,1.409f,-.001f,width/n-.005f,2.463f,.017f,plaster);
                    if(back)B(x-width/n/2,1.389f,-.012f,.013f,2.481f,.014f,steel);
                    Rivet(x-.027f,.237f,-.012f,.006f);
                    Rivet(x+.027f,2.51f,-.012f,.006f);
                    if(j%2==1)Face(x,1.036f,-.017f,width/n,1.594f,streak);
                }
                if(back)B(0,.103f,-.018f,width,.206f,.051f,carbon);
                B(0,.202f,-.043f,width,.023f,.037f,carbon);
                B(0,2.652f,-.054f,width,.075f,.106f,carbon);
                Mark(0,.005f,-.203f,width,.395f,edge);
                Face(0,.434f,-.022f,width,.433f,edge);
                Pop();
            }
            // Narrow floor fasteners set just inside the four corners of raised access panels.
            for(int i=0;i<10;i++)for(int j=0;j<10;j++){
                float x=-2.754f+i*.612f,z=-2.538f+j*.564f;
                for(int k=-1;k<=1;k+=2)Y(x+k*.279f,.0006f,z+k*.259f,.0016f,.008f,carbon,6);
                if((i*3+j)%11==1)Mark(x,.004f,z,.052f,.212f,skid,32);
            }
            for(int i=0;i<4;i++){
                float x=-1.269f+i*.816f;
                Mark(x,.005f,2.219f,1.188f,1.02f,contact);
                for(int h=-1;h<=1;h+=2){
                    float a=x+.308f*h;
                    B(a,.021f,1.874f,.104f,.042f,.158f,steel);
                    Y(a,.042f,1.838f,.031f,.023f,carbon,6);
                    B(a,1.046f,1.871f,.013f,1.887f,.023f,chrome);
                    for(int j=0;j<15;j++)Rivet(a,.219f+j*.116f,1.857f,.006f);
                    B(a,.384f,1.814f,.036f,.027f,.109f,steel);
                    B(a,1.655f,1.814f,.036f,.027f,.109f,steel);
                    Y(a,.373f,1.753f,1.296f,.013f,steel,9);
                }
                for(int j=0;j<3;j++){
                    float b=x-.207f+.207f*j;
                    Y(b,2.036f,2.203f,.037f,.038f,steel);
                    Curve(V(b,2.058f,2.203f),V(b,2.441f,2.193f),V(b-.128f,2.519f,2.211f),V(b-.381f,2.515f,2.213f),.014f,j==1?ochre:rubber);
                }
                B(x,.104f,1.884f,.421f,.069f,.036f,carbon);
                Text("RELAY  0"+(i+1),V(x,.102f,1.863f),.029f,paper);
            }
            // Ladder-style tray, colour-coded cable bundles and ceiling anchors.
            for(int h=-1;h<=1;h+=2)B(0,2.454f,2.308f+.142f*h,6.101f,.113f,.014f,steel);
            for(int i=0;i<5;i++)
                X(-3.021f,2.47f+i*.022f,2.26f+i*.022f,6.041f,.017f,i%2==0?rubber:i==1?red:ochre);
            for(int j=0;j<27;j++)
                B(-2.983f+j*.229f,2.462f,2.309f,.022f,.117f,.327f,carbon);
            for(int i=-2;i<=2;i++){
                B(i*1.224f,2.741f,2.313f,.133f,.042f,.189f,steel);
                for(int j=-1;j<=1;j+=2){
                    Y(i*1.224f,2.421f,2.312f+.157f*j,.328f,.01f,chrome);
                    Y(i*1.224f,2.414f,2.312f+.157f*j,.024f,.016f,carbon,6);
                }
            }
            Push(V(-2.789f,0,.124f),V(0,-90,0));
            for(int j=-1;j<=1;j+=2)Cabinet(.461f*j,0);
            for(int j=0;j<6;j++)Y(-.78f+.277f*j,2.613f,0,.089f,.035f,carbon);
            B(0,2.267f,.017f,1.759f,.047f,.054f,steel);
            Pop();
            Change("North Spur / dispatch desk and cable feed",.081f);
            Push(V(2.612f,0,-.52f),V(0,90,0));
            Mark(0,.005f,-.043f,3.121f,1.142f,contact);
            Mark(-.051f,.006f,-.914f,.937f,.933f,soft);
            Mark(-.384f,.797f,0,.969f,.716f,contact);
            Mark(.295f,.797f,-.123f,.417f,.347f,contact);
            Mark(.923f,.797f,-.127f,.363f,.327f,stain);
            // Monitor feet, graticule calibration labels, vents and probe on the bench.
            for(int s=-1;s<=1;s+=2){
                B(-.384f+.328f*s,.801f,.077f,.057f,.021f,.491f,rubber);
                for(int j=0;j<15;j++)B(-.384f+.393f*s,1.116f,-.103f+.025f*j,.008f,.117f,.012f,rubber);
                B(-.455f+.247f*s,1.024f,-.224f,.016f,.36f,.034f,carbon);
                B(-.455f,1.024f+.169f*s,-.224f,.508f,.025f,.032f,carbon);
            }
            B(-.536f,1.251f,.015f,.209f,.009f,.031f,steel);
            for(int i=0;i<4;i++){
                float y=.893f+i*.085f;
                Z(-.145f,y,-.265f,.012f,.027f,carbon,16);
                Text(new[]{"GAIN","SYNC","FOCUS","CH"}[i],V(-.083f,y,-.219f),.016f,paper);
                Rod(V(-.145f,y,-.279f),V(-.145f+.018f*Cos(i),y+.018f*Sin(i),-.279f),.002f,paper,5);
            }
            for(int j=0;j<13;j++)
                B(-.392f,1.247f,.121f+j*.013f,.462f,.008f,.007f,rubber);
            Z(-.686f,.862f,-.219f,.069f,.015f,brass);
            Curve(V(-.686f,.862f,-.275f),V(-.693f,.809f,-.408f),V(-.934f,.801f,-.347f),V(-.997f,.804f,-.217f),.005f,rubber);
            Rod(V(-.997f,.804f,-.217f),V(-1.116f,.804f,-.156f),.008f,carbon);
            Rod(V(-1.116f,.804f,-.156f),V(-1.169f,.804f,-.129f),.003f,chrome);
            // Small wired headset laid on the left, padded ear cups and telescoping bands.
            Push(V(-1.005f,.844f,.087f),V(89,12,0));
            Arc(Vector3.zero,.125f,.009f,carbon,-15,195,25);
            Arc(Vector3.zero,.138f,.014f,rubber,43,138,16);
            for(int s=-1;s<=1;s+=2){
                X(s<0?-.143f:.094f,-.043f,0,.049f,.045f,carbon,18);
                X(s<0?-.104f:.084f,-.043f,0,.02f,.048f,rubber,18);
            }
            Pop();
            for(int k=0;k<3;k++){
                float x=-1.839f+.095f*k;
                Y(x,.408f,.385f,2.268f,.017f,steel);
                for(int j=0;j<4;j++)Y(x,.661f+.59f*j,.385f,.031f,.025f,carbon);
            }
            Junction(-1.747f,.479f,.379f,.291f);
            Junction(-1.468f,.741f,.38f,.171f);
            Curve(V(-1.745f,.456f,.327f),V(-1.517f,.018f,.297f),V(-1.234f,.067f,.279f),V(-1.095f,.778f,.347f),.017f,rubber);
            Curve(V(-1.468f,.702f,.333f),V(-1.376f,.093f,.319f),V(-1.113f,.381f,.239f),V(-.528f,.813f,.233f),.011f,carbon);
            Pop();Pop();
        }

        void Cabinet(float x,float z)
        {
            Push(V(x,0,z));
            Mark(0,.005f,-.03f,1.063f,.677f,contact);
            for(int s=-1;s<=1;s+=2){
                float a=.4f*s;
                B(a,.834f,-.268f,.015f,1.483f,.008f,steel);
                Rivet(a,1.538f,-.276f,.009f);
                Rivet(a,.132f,-.276f,.009f);
                B(.309f*s,1.697f,-.252f,.173f,.028f,.022f,carbon);
                Face(.273f*s,.56f,-.273f,.229f,.822f,streak);
                B(.387f*s,.041f,-.236f,.106f,.041f,.108f,steel);
                Y(.387f*s,.061f,-.267f,.019f,.017f,carbon,6);
            }
            B(-.286f,.697f,-.275f,.138f,.091f,.028f,carbon);
            Text("LINE",V(-.286f,.697f,-.292f),.024f,paper);
            for(int i=-1;i<=1;i++){
                float a=i*.244f;
                B(a,.441f,-.27f,.186f,.021f,.014f,brass);
                for(int j=-1;j<=1;j+=2)Rivet(a+.066f*j,1.113f,-.27f,.006f);
                Arc(V(a,1.29f,-.317f),.096f,.003f,chrome,0,360,21);
            }
            Pop();
        }

        void Pump()
        {
            // Concrete masonry returns with irregular patched blocks and low splash staining.
            void Wall(float w){
                for(int j=0;j<19;j++){
                    float y=.117f+j*.227f;
                    B(0,y+.111f,-.006f,w,.006f,.007f,concrete);
                    int n=CeilToInt(w/.459f);
                    for(int i=0;i<n;i++){
                        float x=-w*.5f+.459f*i+.229f*(j%2);
                        if(Abs(x)>w*.5f-.012f)continue;
                        B(x,y,-.005f,.006f,.223f,.008f,concrete);
                        if(R(0,1)<.07f&&x<w*.5f-.46f)
                            Face(x+.229f,y,-.008f,.481f,.239f,stain,R(-3,3));
                    }
                }
                B(0,.139f,-.049f,w,.276f,.098f,carbon);
                B(0,.269f,-.061f,w,.027f,.101f,concrete);
                Mark(0,.004f,-.258f,w,.433f,edge);
                Face(0,.723f,-.011f,w,.909f,edge);
                for(int k=0;k<FloorToInt(w/.88f);k++){
                    float x=-w*.5f+.44f+.88f*k;
                    Face(x,.871f,-.012f,.827f,1.627f,streak);
                    Face(x,3.405f,-.012f,.812f,1.787f,streak,180);
                }
            }
            Push(V(-3.223f,0,10.939f));Wall(10.914f);Pop();
            Push(V(-8.688f,0,8.179f),V(0,-90,0));Wall(5.439f);Pop();
            Push(V(2.242f,0,8.179f),V(0,90,0));Wall(5.439f);Pop();
            Push(V(-4.62f,0,5.444f),V(0,180,0));Wall(8.113f);Pop();
            Push(V(1.391f,0,5.444f),V(0,180,0));Wall(1.636f);Pop();
            // Return services from the overhead bus to the original cabinets.
            for(int j=0;j<3;j++){
                float x=-1.033f+.95f*j;
                Cabinet(x,10.606f);
                for(int k=0;k<3;k++){
                    float at=x-.319f+.248f*k;
                    Y(at,1.739f,10.606f,.124f,.042f,steel,16);
                    Y(at,1.816f,10.606f,.04f,.056f,carbon,6);
                    Y(at,2.111f,10.606f,.06f,.039f,chrome,14);
                    Y(at,2.319f+.132f*k,10.844f,.788f-.132f*k,.026f,steel,14);
                    Z(at,2.362f+.132f*k,10.863f,.091f,.039f,carbon,12);
                }
                B(x,2.145f,10.642f,.811f,.044f,.047f,steel);
                for(int k=-1;k<=1;k+=2)Z(x+.354f*k,2.145f,10.912f,.291f,.026f,carbon,10);
            }
            for(int h=0;h<4;h++){
                float y=3.097f+h*.171f;
                for(int j=0;j<7;j++){
                    float x=-8.358f+1.703f*j;
                    X(x-.041f,y,10.672f,.08f,.073f,steel,14);
                    Rivet(x,y,10.574f,.011f);
                }
            }
            for(int j=0;j<2;j++){
                Change("Intake / compressor and valve "+(j+1),.076f);
                Motor(-3.804f-j*2.616f,j);
            }
            Change("Intake / service bench and inspection tools");
            Push(V(1.81f,0,7.953f),V(0,90,0));
            Mark(0,.005f,-.017f,2.839f,1.071f,contact);
            Mark(.786f,.926f,.007f,.899f,.543f,contact);
            Mark(-.617f,.926f,-.027f,.604f,.419f,contact);
            for(int s=-1;s<=1;s+=2){
                B(0,1.662f+.538f*s,.338f,2.363f,.041f,.031f,carbon);
                B(1.154f*s,1.662f,.339f,.041f,1.122f,.032f,carbon);
                B(.786f+.115f*s,1.265f,.007f,.021f,.06f,.037f,steel);
                Rivet(.786f+.168f*s,1.166f,-.194f,.009f);
                B(.786f+.168f*s,1.202f,-.199f,.036f,.033f,.016f,carbon);
                for(int i=-1;i<=1;i+=2)Rivet(1.152f*s,1.662f+.533f*i,.318f,.01f);
            }
            X(.664f,1.295f,.007f,.239f,.019f,carbon);
            X(.693f,1.295f,.007f,.184f,.022f,rubber);
            for(int j=0;j<6;j++){
                float x=-.829f+.272f*j,y=1.912f-.04f*j;
                Text((12+j*2)+" MM",V(x,y+.088f,.347f),.026f,paper);
                B(x,y-.101f-j*.018f,.291f,.014f,.081f+j*.03f,.009f,chrome);
            }
            for(int i=0;i<3;i++){
                float x=-.226f+i*.143f;
                Y(x,.925f,.15f,.152f,.061f,i==1?red:enamel,18);
                Y(x,1.072f,.15f,.015f,.063f,steel,18);
                B(x,1.011f,.089f,.083f,.046f,.004f,paper);
                Text(i==1?"OIL":"GREASE",V(x,1.01f,.086f),.014f,ink);
            }
            // Shop rag gathered across the edge of the table.
            Vector3 Fold(int i,int j){
                float u=i/22f,v=j/30f,t=Max(0,v-.64f);
                return V(.037f+.328f*u+.024f*Sin(v*7),.942f-.493f*t+.016f*Sin(u*19+v*2f),-.081f-.465f*Min(.65f,v)-.023f*Sin(PI*t/.36f));
            }
            for(int i=0;i<22;i++)for(int j=0;j<30;j++)
                Quad(Fold(i,j),Fold(i+1,j),Fold(i+1,j+1),Fold(i,j+1),burlap);
            Pop();
        }
        void Motor(float x,int id)
        {
            Push(V(x,0,0));
            Mark(0,.004f,8.21f,2.624f,3.181f,contact);
            Mark(0,.005f,8.21f,2.284f,2.873f,contact);
            Mark(0,.607f,8.387f,1.794f,2.001f,contact);
            Face(0,.301f,6.966f,1.863f,.589f,streak);
            Face(0,.301f,6.965f,1.851f,.583f,edge);
            // Drips from the coupling darken the slab in isolated, broken patches.
            var damp=M("45473e","concrete",.868f);
            var aggregate=M("726854","concrete",.332f);
            for(int j=0;j<3;j++){
                float a=id==0?.74f:-.78f;
                var centre=V(a-j*.273f,.0034f,6.443f+j*.208f);
                Vector3 Rim(int k){
                    float t=Circle*k/28f;
                    float r=(.173f+.045f*Sin(4*t+j)+.023f*Cos(t*8f))*(1-.24f*j);
                    return V(r*Cos(t),0,r*Sin(t)*.632f);
                }
                for(int k=0;k<28;k++)Tri(centre,centre+Rim(k),centre+Rim(k+1),damp);
            }
            for(int j=0;j<45;j++){
                float px=R(-.91f,.91f),h=R(.015f,.595f);
                var p=V(px,h,6.967f);
                Tri(p,p+V(R(.005f,.026f),R(-.013f,.012f),0),p+V(.003f,.015f,0),j%5==0?leather:aggregate);
            }
            for(int i=-1;i<=1;i+=2){
                float rimX=i*.791f;
                Face(rimX,.421f,6.963f,.21f,.363f,streak);
                Face(rimX,.217f,6.961f,.233f,.397f,stain,16*i);
                for(int j=0;j<4;j++){
                    float z=7.282f+.651f*j;
                    Push(V(.947f*i,0,z),V(0,-90*i,0));
                    Face(0,.364f,0,.189f,.477f,streak);
                    Face(0,.524f,-.001f,.197f,.143f,stain);
                    Pop();
                }
                B(.907f*i,.547f,7.003f,.046f,.118f,.027f,aggregate);
                Mark(.878f*i,.607f,7.689f,.108f,.949f,stain);
            }
            for(int s=-1;s<=1;s+=2){
                Push(V(.939f*s,0,8.21f),V(0,-90*s,0));
                Face(0,.298f,0,2.472f,.593f,streak);
                Face(0,.297f,-.001f,2.471f,.584f,edge);
                Pop();
                Mark(.946f*s,.005f,8.518f,.643f,1.794f,stain);
                for(int j=0;j<4;j++){
                    float z=7.282f+.651f*j;
                    Y(.769f*s,.685f,z,.024f,.031f,carbon,6);
                    Y(.769f*s,.66f,z,.013f,.043f,brass,6);
                    Mark(.769f*s,.608f,z,.228f,.234f,stain);
                }
            }
            // Bolted gasket and two coupling flanges around the original suction pipe.
            for(int p=0;p<2;p++){
                float z=p==0?6.102f:7.668f;
                Z(0,1.226f,z+.038f,.076f,.532f,carbon,36);
                Z(0,1.226f,z+.089f,.059f,.54f,patina,36);
                Z(0,1.226f,z-.029f,.059f,.537f,steel,36);
                for(int i=0;i<16;i++){
                    float a=i*Circle/16,dx=.49f*Cos(a),y=1.226f+.49f*Sin(a);
                    Z(dx,y,z+.124f,.247f,.019f,carbon,8);
                    Z(dx,y,z-.086f,.029f,.032f,chrome,6);
                    Z(dx,y,z+.118f,.033f,.031f,steel,6);
                }
            }
            // Motor ribbing follows the long axis. Retain the visible machined end collars.
            for(int j=0;j<28;j++){
                float a=j*Circle/28;
                Box(V(.628f*Cos(a),1.214f+.628f*Sin(a),8.506f),V(.039f,.021f,.872f),j%6==0?carbon:patina,V(0,0,a*Rad2Deg));
            }
            for(int k=0;k<2;k++){
                float z=k==0?8.083f:9.021f;
                Z(0,1.214f,z,.091f,.643f,carbon,34);
                Z(0,1.214f,z+.009f,.017f,.646f,steel,34);
                for(int j=0;j<12;j++){
                    float a=j*Circle/12;
                    Z(.604f*Cos(a),1.214f+.604f*Sin(a),z+.042f,.162f,.018f,steel,6);
                }
            }
            for(int j=0;j<3;j++){
                float h=1.681f+1.072f*j;
                Y(0,h+.037f,9.623f,.019f,.325f,steel,26);
                for(int k=0;k<10;k++){
                    float a=Circle*k/10f;
                    Y(.278f*Cos(a),h+.095f,9.623f+.278f*Sin(a),.026f,.027f,chrome,6);
                }
            }
            // Clamped valve stem, bonnet and handwheel hardware.
            Y(0,1.584f,6.62f,.163f,.193f,patina,24);
            Y(0,1.719f,6.62f,.041f,.216f,steel,24);
            Y(0,1.761f,6.62f,.081f,.168f,carbon,18);
            for(int i=0;i<8;i++){
                float a=i*Circle/8f;
                Y(.19f*Cos(a),1.711f,6.62f+.19f*Sin(a),.068f,.018f,steel,6);
            }
            // Fractured red paint reveals a few flashes of steel around the wheel.
            for(int i=0;i<11;i++){
                float a=id*.716f+i*.571f;
                var p=V(.26f*Cos(a),2.282f,6.62f+.26f*Sin(a));
                var d=V(-Sin(a),0,Cos(a));
                Rod(p-.009f*d,p+.012f*d,.0245f,i%5==2?steel:rust,9);
            }
            Y(0,2.269f,6.62f,.042f,.105f,rust,16);
            Y(0,2.311f,6.62f,.039f,.04f,steel,6);
            for(int i=0;i<3;i++)Y(0,1.889f+i*.121f,6.62f,.029f,.11f,carbon,16);
            // Conduit leaves the original terminal box and runs behind the discharge.
            for(int s=-1;s<=1;s+=2){
                Y(.614f,1.648f,8.72f+.142f*s,.026f,.019f,carbon,6);
                Y(.381f,1.648f,8.72f+.142f*s,.026f,.019f,carbon,6);
            }
            Z(.621f,1.502f,8.976f,.071f,.051f,carbon);
            Curve(V(.621f,1.502f,8.959f),V(.924f,1.133f,9.45f),V(.783f,.519f,10.098f),V(.872f,.503f,10.879f),.026f,rubber);
            Junction(.872f,.502f,10.88f,.199f);
            Y(.872f,.551f,10.878f,2.531f,.021f,steel);
            for(int i=0;i<5;i++)Y(.872f,.764f+.521f*i,10.878f,.039f,.03f,carbon);
            Pop();
        }
    }
}