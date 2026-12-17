using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class MotorCar
    {
        float lift=>pickup?.095f:0;
        void Salon(){
            float dy=lift;
            float floor=.347f+dy;
            // Toe board, carpet, transmission tunnel, rubber mats.
            B(f.charcoal,0,floor-.012f,(rearBase+1.25f)*.5f,1.711f,.059f,1.25f-rearBase,.02f);
            B(f.black,0,.541f+dy,1.161f,1.728f,.526f,.114f,.037f,-12);
            B(f.vinyl,0,.392f+dy,.041f,.311f,.185f,2.012f,.078f);
            foreach(int s in signs){
                B(f.black,.436f*s,.38f+dy,.698f,.47f,.024f,.58f,.009f);
                for(int j=-6;j<=6;j++)B(f.rubber,.436f*s+j*.032f,.393f+dy,.718f,.019f,.006f,.465f);
                Seat(s);
                Doors(s);
            }
            if(!pickup)Bench();
            Console();
            Dashboard();
            // Day/night lever, ball stem, rear vision mirror, visors and ceiling fittings.
            var anchor=Screen(1,.5f,.852f,-.034f);
            Rod(f.black,anchor,anchor+V(0,-.076f,-.141f),.013f,9);
            Box(f.black,anchor+V(0,-.084f,-.176f),V(.308f,.096f,.052f),.023f,V(0,-8,0));
            Box(f.rearMirror,anchor+V(.003f,-.082f,-.201f),V(.283f,.074f,.005f),.002f,V(0,-8,0));
            Box(f.charcoal,anchor+V(0,-.139f,-.166f),V(.037f,.027f,.035f),.009f);
            foreach(int side in signs){
                B(f.lining,.412f*side,roof-.048f,frontTop-.138f,.436f,.041f,.176f,.016f,8);
                R(f.pin,.21f*side,roof-.052f,frontTop-.054f,.659f*side,roof-.052f,frontTop-.054f,.007f);
                B(f.vinyl,.404f*side,roof-.066f,frontTop-.111f,.129f,.008f,.084f,.003f,8);
                foreach(float z in pickup?new[]{.26f}:new[]{.26f,-.553f}){
                    B(f.lining,.681f*side,roof-.068f,z,.033f,.027f,.222f,.011f);
                    foreach(int end in signs)B(f.lining,.681f*side,roof-.043f,z+end*.093f,.041f,.064f,.045f,.013f);
                }
            }
            B(f.pin,0,roof-.019f,-.25f,.226f,.042f,.137f,.015f);
            B(f.clear,0,roof-.042f,-.25f,.189f,.015f,.103f,.006f);
            B(f.black,.097f,roof-.047f,-.25f,.014f,.009f,.041f);
        }

        void Cushion(Material m,Vector3 p,Vector3 dims,float pitch,float curve,float hollow=0){
            var q=Quaternion.Euler(pitch,0,0);
            Grid(m,42,24,(u,v)=>{
                float a=Tau*u,b=(v-.5f)*PI;
                float h=Pow(Max(0,Cos(b)),curve);
                float x=Round(Cos(a),curve)*h,y=Round(Sin(b),curve),z=Round(Sin(a),curve)*h;
                float pinch=hollow*Max(0,z)*Bell(x*2.1f);
                return p+q*V(x*dims.x*.5f,y*dims.y*.5f,z*dims.z*.5f-pinch);
            },true,true,2.741f,1.34f);
        }
        void Seat(int side){
            float x=.403f*side,d=lift;
            foreach(int s in signs){
                B(f.black,x+.194f*s,.402f+d,.121f,.043f,.069f,.536f,.016f);
                R(f.metal,x+.194f*s,.43f+d,-.089f,x+.194f*s,.43f+d,.389f,.011f);
            }
            B(f.vinyl,x,.486f+d,.116f,.567f,.132f,.56f,.061f);
            Cushion(f.cloth,V(x,.536f+d,.112f),V(.515f,.112f,.561f),-4,.44f);
            Cushion(f.vinyl,V(x,.805f+d,-.186f),V(.551f,.604f,.175f),-12,.393f);
            Cushion(f.cloth,V(x,.831f+d,-.124f),V(.483f,.51f,.163f),-12,.451f);
            // Padded channels, centre seam and curved bolster piping.
            Vector3 Cover(float u,float v){
                float a=(u-.5f)*2;
                return V(x+.18f*a,.591f+d+.446f*v,-.001f-.093f*v+.013f*(1-a*a)+.0039f*Cos(12*PI*u)+.014f*Bell((v-.24f)/.14f));
            }
            Grid(f.cloth,54,24,Cover,false,false,2.6f,2.9f);
            Grid(f.cloth,46,17,(u,v)=>V(x+.359f*(u-.5f),.583f+d+.026f*v+.006f*Cos(12*PI*u)+.012f*Sin(v*PI),-.05f+.417f*v),true,false,2.7f,3.5f);
            foreach(int s in signs){
                Cushion(f.cloth,V(x+.214f*s,.811f+d,-.105f),V(.121f,.541f,.201f),-13,.563f);
                Cushion(f.cloth,V(x+.222f*s,.55f+d,.106f),V(.125f,.14f,.573f),-3,.536f);
                Pipe(f.stitch,t=>V(x+s*(.248f+.006f*Sin(t*PI)),.578f+d+t*.473f,.018f-.112f*t),.0027f,21);
                Pipe(f.vinyl,t=>V(x+s*.181f,.609f+d+.437f*t,-.004f-.09f*t),.0031f,18);
                Pipe(f.stitch,t=>V(x+s*.243f,.602f+d+.03f*t,-.104f+.466f*t),.0022f,21);
                R(f.metal,x+.072f*s,1.052f+d,-.228f,x+.072f*s,1.188f+d,-.254f,.009f,9);
            }
            Pipe(f.vinyl,t=>Cover(t,.719f)+Z*.002f,.0028f,30);
            Cushion(f.cloth,V(x,1.188f+d,-.264f),V(.293f,.197f,.164f),-8,.562f,.009f);
            foreach(int s in signs)Pipe(f.vinyl,t=>{
                float a=Tau*t;
                return V(x+s*.117f,1.188f+d+.088f*Round(Sin(a),.62f),-.264f+.072f*Round(Cos(a),.62f)-.011f*Sin(a));
            },.0025f,30,5,true);
            // Seat adjuster, belt webbing and push-button buckle.
            Rod(f.charcoal,V(x+side*.247f,.557f+d,-.099f),V(x+side*.301f,.557f+d,-.099f),.047f,16);
            Rim(f.pin,V(x+side*.304f,.557f+d,-.099f),Y,Z,.034f,.004f,18);
            float b=pickup?-.375f:-.148f;
            B(f.vinyl,.751f*side,roof-.166f,b,.084f,.084f,.103f,.026f);
            Line(f.black,V(.724f*side,roof-.178f,b),V(.716f*side,.474f+d,b-.073f),.043f,.007f);
            B(f.steel,.715f*side,.86f+d,b-.043f,.014f,.067f,.044f,.005f);
            R(f.black,.162f*side,.435f+d,.025f,.142f*side,.596f+d,.063f,.018f);
            B(f.black,.142f*side,.613f+d,.063f,.058f,.083f,.063f,.012f,12);
            B(f.red,.142f*side,.655f+d,.069f,.039f,.015f,.037f,.005f,12);
        }

        void Bench(){
            B(f.charcoal,0,.458f,-.791f,1.522f,.201f,.562f,.071f);
            B(f.cloth,0,.552f,-.811f,1.486f,.164f,.55f,.069f,-4);
            B(f.vinyl,0,.795f,-1.135f,1.527f,.579f,.195f,.071f,-13);
            B(f.cloth,0,.831f,-1.069f,1.461f,.51f,.168f,.072f,-13);
            Grid(f.cloth,114,15,(u,v)=>V((u-.5f)*1.333f,.608f+.39f*v,-.916f-.095f*v+.005f*Sin(u*PI*48)),false,false,8,2.7f);
            foreach(int s in signs){
                Cushion(f.cloth,V(s*.414f,1.126f,-1.187f),V(.303f,.162f,.166f),-11,.61f,.007f);
                R(f.metal,s*.468f,1.035f,-1.161f,s*.468f,1.136f,-1.181f,.009f);
                B(f.black,s*.205f,.65f,-.862f,.059f,.034f,.096f,.011f);
                B(f.red,s*.205f,.663f,-.85f,.04f,.022f,.043f,.006f);
                Line(f.black,V(s*.695f,1.249f,-1.137f),V(s*.647f,.596f,-.802f),.054f,.011f);
            }
            if(wagon){
                B(f.vinyl,0,.635f,-1.702f,1.597f,.144f,.901f,.043f);
                B(f.black,0,.724f,-1.707f,1.421f,.029f,.751f,.012f);
                foreach(int s in signs){
                    B(f.charcoal,s*.681f,.709f,-1.533f,.292f,.328f,.812f,.095f);
                    B(f.metal,s*.559f,.754f,-1.941f,.055f,.02f,.119f,.008f);
                }
                B(f.vinyl,0,.758f,-2.144f,1.644f,.249f,.076f,.032f);
                // Weather-worn folded road atlas in the load bay.
                B(f.stitch,.241f,.754f,-1.716f,.292f,.033f,.34f,.008f,0,12);
                B(f.blue,.241f,.774f,-1.716f,.295f,.007f,.344f,.002f,0,12);
                B(f.white,.248f,.779f,-1.662f,.198f,.003f,.076f,0,0,12);
            }
        }
        void Doors(int s){
            float dy=lift;
            float end=pickup?-.401f:rearBase+.046f;
            B(f.charcoal,.824f*s,(sill+belt)*.5f,(end+1.19f)*.5f,.089f,belt-sill-.016f,1.19f-end,.03f);
            B(f.vinyl,.812f*s,belt-.035f,(end+1.186f)*.5f,.119f,.086f,1.182f-end,.031f);
            int count=pickup?1:2;
            for(int k=0;k<count;k++){
                float z=k==0?.403f:-.632f;
                B(f.cloth,.767f*s,belt-.2f,z,.046f,.242f,.962f,.021f);
                B(f.steel,.742f*s,belt-.084f,z,.012f,.011f,.956f,.004f);
                B(f.black,.744f*s,belt-.142f,z+.271f,.02f,.079f,.176f,.009f);
                B(f.steel,.729f*s,belt-.149f,z+.275f,.026f,.027f,.121f,.01f);
                B(f.vinyl,.703f*s,belt-.262f,z,.128f,.091f,.484f,.04f);
                B(f.black,.692f*s,belt-.218f,z+.132f,.078f,.012f,.144f,.005f);
                for(int j=-1;j<=1;j+=2)B(f.pin,.692f*s,belt-.209f,z+.132f+j*.03f,.051f,.016f,.042f,.006f);
                B(f.black,.747f*s,.461f+dy,z,.062f,.103f,.493f,.021f);
                B(f.pin,.722f*s,.467f+dy,z,.009f,.08f,.459f,.004f);
                R(f.charcoal,.793f*s,belt-.031f,z-.39f,.793f*s,belt+.037f,z-.39f,.007f);
                R(f.black,.793f*s,belt+.026f,z-.39f,.793f*s,belt+.042f,z-.39f,.012f);
                if(k==0){
                    Rod(f.black,V(.76f*s,.496f+dy,z+.411f),V(.729f*s,.496f+dy,z+.411f),.067f,22);
                    for(int j=-4;j<=4;j++)B(f.pin,.726f*s,.496f+dy+.012f*j,z+.411f,.004f,.004f,.078f);
                }
            }
        }

        void Console(){
            float d=lift;
            B(f.charcoal,0,.498f+d,.392f,.248f,.173f,.862f,.041f);
            B(f.vinyl,0,.601f+d,.034f,.225f,.095f,.341f,.038f);
            B(f.metal,0,.579f+d,.482f,.207f,.021f,.259f,.009f);
            B(f.black,0,.595f+d,.482f,.174f,.016f,.229f,.007f);
            for(int i=0;i<6;i++){
                float rad=.076f-.0084f*i;
                Rod(f.rubber,V(0,.594f+d+i*.011f,.497f),V(0,.613f+d+i*.011f,.497f),rad,18,rad-.014f);
            }
            Rod(f.steel,V(0,.642f+d,.497f),V(-.013f,.758f+d,.438f),.012f,12);
            B(f.vinyl,-.013f,.765f+d,.435f,.075f,.079f,.087f,.035f,-12);
            B(f.pin,-.013f,.803f+d,.435f,.046f,.006f,.057f,.002f);
            for(int i=-1;i<=1;i++)B(f.white,-.013f+.013f*i,.8063f+d,.435f,.0015f,.001f,.028f);
            B(f.white,-.013f,.8063f+d,.435f,.029f,.001f,.0015f);
            R(f.black,-.082f,.557f+d,.152f,-.085f,.673f+d,.371f,.019f,9);
            R(f.vinyl,-.085f,.639f+d,.29f,-.085f,.684f+d,.385f,.024f,12);
            R(f.metal,-.085f,.684f+d,.385f,-.085f,.692f+d,.398f,.011f,8);
            foreach(int s in signs)Rim(f.black,V(.062f*s,.586f+d,.264f),X,Z,.046f,.007f,20);
        }
        void Dashboard(){
            float d=lift;
            B(f.vinyl,0,.786f+d,1.043f,1.672f,.34f,.456f,.067f);
            B(f.charcoal,0,.937f+d,1.074f,1.666f,.095f,.493f,.041f);
            B(f.black,0,.937f+d,.828f,1.583f,.015f,.039f,.006f);
            B(f.wood,.371f,.822f+d,.812f,.824f,.044f,.024f,.007f);
            B(f.black,.411f,.716f+d,.811f,.523f,.147f,.023f,.01f);
            B(f.vinyl,.411f,.715f+d,.797f,.505f,.132f,.015f,.007f);
            B(f.pin,.411f,.743f+d,.784f,.101f,.024f,.013f,.005f);
            foreach(float x in new[]{-.694f,-.049f,.088f,.683f}){
                B(f.pin,x,.894f+d,.804f,.127f,.101f,.026f,.01f);
                B(f.black,x,.894f+d,.788f,.113f,.085f,.015f,.006f);
                for(int j=-2;j<=2;j++)B(f.charcoal,x,.894f+d+j*.014f,.779f,.11f,.006f,.009f);
                B(f.metal,x+.014f,.89f+d,.773f,.028f,.011f,.012f,.004f);
            }
            // Recessed instrument hood, analogue dials and an independent odometer strip.
            B(f.charcoal,-.388f,.967f+d,.877f,.491f,.213f,.298f,.051f);
            B(f.black,-.388f,.964f+d,.724f,.446f,.163f,.025f,.012f);
            void Gauge(float x,float y,float radius,string unit,int limit,float needle){
                var p=V(x,y+d,.704f);
                Rod(f.pin,p+Z*.01f,p,radius,36);
                Rod(f.black,p,p-Z*.006f,radius*.94f,36);
                Rim(f.metal,p-Z*.006f,X,Y,radius*.93f,.00153f,34);
                int intervals=limit==120?12:limit==8?8:5;
                for(int k=0;k<=intervals*4;k++){
                    float a=Lerp(-2.24f,2.24f,(float)k/(intervals*4));
                    var dir=X*Sin(a)+Y*Cos(a);
                    var pt=p-Z*.007f;
                    Rod(k>intervals*3.5f&&limit==8?f.red:f.white,pt+dir*radius*(k%4==0?.719f:.803f),pt+dir*radius*.879f,k%4==0?.00112f:.00059f,4,-1,false);
                    if(k%4==0&&radius>.05f)Label(f.letters,(limit*k/(intervals*4)).ToString(),pt+dir*(radius*.552f)-Z*.0009f,X,Y,.0094f);
                }
                Label(f.letters,unit,p-Y*.017f-Z*.008f,X,Y,radius*.099f);
                Rod(f.amber,p-Z*.009f,p+(X*Sin(needle)+Y*Cos(needle))*(radius*.741f)-Z*.009f,.0016f,6,.00057f);
                Rod(f.metal,p-Z*.01f,p-Z*.014f,.0053f,10);
            }
            Gauge(-.474f,.964f,.074f,"RPM x1000",8,-2.03f);
            Gauge(-.304f,.964f,.074f,"MPH",120,-2.211f);
            Gauge(-.572f,.956f,.023f,"C   H",1,-.96f);
            Gauge(-.206f,.956f,.023f,"E   F",1,.39f);
            B(f.charcoal,-.304f,.928f+d,.696f,.066f,.013f,.006f);
            Label(f.letters,"128694",V(-.304f,.928f+d,.692f),X,Y,.0101f);
            foreach(float x in new[]{-.437f,-.336f})B(f.amber,x,.895f+d,.698f,.016f,.006f,.005f);
            // Cassette tuner, presets, switches and separate temperature slider.
            B(f.charcoal,.014f,.718f+d,.806f,.296f,.244f,.083f,.027f);
            B(f.black,.014f,.775f+d,.754f,.274f,.108f,.029f,.011f);
            B(f.pin,.014f,.789f+d,.738f,.148f,.039f,.009f,.003f);
            B(f.black,.014f,.789f+d,.732f,.136f,.029f,.006f);
            Label(f.letters,"FM  94.1",V(.014f,.789f+d,.727f),X,Y,.015f);
            foreach(float x in new[]{-.094f,.123f}){
                R(f.metal,x,.778f+d,.746f,x,.778f+d,.718f,.026f,19);
                R(f.charcoal,x,.778f+d,.718f,x,.778f+d,.706f,.021f,19);
                B(f.white,x,.792f+d,.704f,.0028f,.006f,.005f);
            }
            for(int j=0;j<6;j++){
                float x=-.048f+.025f*j;
                B(f.pin,x,.749f+d,.731f,.021f,.017f,.018f,.004f);
                Label(f.letters,(j+1).ToString(),V(x,.749f+d,.721f),X,Y,.007f);
            }
            B(f.black,.014f,.677f+d,.751f,.228f,.054f,.023f,.01f);
            B(f.blue,-.037f,.681f+d,.736f,.092f,.009f,.005f);
            B(f.red,.064f,.681f+d,.736f,.092f,.009f,.005f);
            B(f.metal,.033f,.677f+d,.729f,.018f,.033f,.023f,.004f);
            // Three pedals on distinct arms and textured heel pads.
            for(int j=0;j<3;j++){
                float x=-.566f+.145f*j;
                R(f.metal,x,.687f+d,1.023f,x,.509f+d,.92f,.012f);
                float w=j==2?.046f:.084f;
                B(f.black,x,.505f+d,.914f,w,.111f,.027f,.011f,21);
                for(int k=-3;k<=3;k++)B(f.pin,x,.505f+d+.012f*k,.898f+.0045f*k,w-.009f,.0043f,.008f,0,21);
            }
            // Dished four-spoke steering wheel. The instrument face remains visible over the hub.
            var center=V(-.395f,.809f+d,.566f);
            Vector3 up=V(0,.943f,.333f),axis=V(0,-.333f,.943f);
            Rod(f.charcoal,center+axis*.031f,center+axis*.287f,.041f,18,.066f);
            Rim(f.black,center,X,up,.184f,.0173f,64,10);
            Rim(f.vinyl,center-axis*.014f,X,up,.185f,.0038f,64);
            foreach(int s in signs){
                Line(f.charcoal,center+s*X*.065f+up*.014f,center+s*X*.177f+up*.038f,.029f,.034f);
                Line(f.charcoal,center+s*X*.041f-up*.024f,center+s*X*.098f-up*.157f,.039f,.031f);
                var origin=center+axis*.105f;
                Rod(f.black,origin,origin+s*X*.221f+up*.061f,.009f,8);
                Rod(f.charcoal,origin+s*X*.158f+up*.044f,origin+s*X*.242f+up*.067f,.018f,11,.021f);
                for(int j=0;j<3;j++)Rim(f.pin,origin+s*X*(.179f+.011f*j)+up*(.051f+.003f*j),up,axis,.019f,.0016f,13);
            }
            Box(f.charcoal,center-axis*.011f,V(.187f,.119f,.065f),.027f,V(19.47f,0,0));
            Box(f.vinyl,center-axis*.046f,V(.167f,.096f,.021f),.009f,V(19.47f,0,0));
            Label(f.letters,"ALDER",center-axis*.059f,X,up,.015f);
        }
    }
}
