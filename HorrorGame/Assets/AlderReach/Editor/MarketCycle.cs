using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        // Cross-section swept around an axle. Keeping the tyre, bead, rim and mudguard
        // separate avoids a flat black disc or spokes terminating in empty space.
        static void Hoop(float x,float y,float z,float radius,float thickness,float halfWidth,
                         Material finish,int sides,int profile,float start=0,float arc=2*PI)
        {
            Vector3 P(int k,int j){
                float a=start+arc*k/sides;
                float b=2*PI*j/profile;
                float r=radius+thickness*Cos(b);
                return V(x+r*Cos(a),y+r*Sin(a),z+halfWidth*Sin(b));
            }
            for(int k=0;k<sides;k++)for(int j=0;j<profile;j++)
                Quad(P(k,j),P(k+1,j),P(k+1,j+1),P(k,j+1),finish);
        }
        void Wheel(float x,bool front)
        {
            const float h=.333f;
            Hoop(x,h,0,.314f,.019f,.0195f,rubber,52,8);
            Hoop(x,h,0,.291f,.008f,.013f,nickel,52,6);
            Hoop(x,h,0,.353f,.005f,.022f,galvanized,36,6,front?.31f:.116f,front?2.71f:3.19f);
            R(x,h,-.064f,x,h,.064f,.015f,galvanized,14);
            foreach(int sign in Both){
                R(x,h,sign*.031f,x,h,sign*.038f,.029f,nickel,14);
                R(x,h,sign*.062f,x,h,sign*.072f,.011f,iron,6);
                Hoop(x,h,.018f*sign,.309f,.0017f,.0015f,faded,48,4);
                for(int j=0;j<16;j++){
                    float a=2*PI*(j+sign*.25f)/16;
                    float b=a+(j%2==0?.83f:-.83f);
                    R(x+.025f*Cos(b),h+.025f*Sin(b),.036f*sign,
                      x+.286f*Cos(a),h+.286f*Sin(a),.006f*sign,.00096f,nickel,4);
                }
                float dx=front?.311f:-.315f;
                R(x,h,.048f*sign,x+dx,h+.148f,.018f*sign,.0035f,iron,6);
            }
            R(x+.277f,h,0,x+.255f,h,0,.0039f,iron,6);
            B(x+.191f,h-.007f,.003f,.012f,.067f,.014f,yellow,0,0,-14);
        }
        void Cycle()
        {
            Layer("leaning roadster • anchor plates and wheel guides");
            Push(V(13.492f,.107f,.982f));
            for(int k=0;k<8;k++){
                float x=(k-3.5f)*.248f;
                // Bent semicircular tubes with two splayed feet, each welded to the rails.
                foreach(int sign in Both)
                    R(x,.035f,sign*.279f,x,.376f,sign*.175f,.0135f,galvanized);
                for(int j=0;j<12;j++){
                    float a=PI*j/12,b=PI*(j+1)/12;
                    R(x,.376f+.174f*Sin(a),.175f*Cos(a),x,.376f+.174f*Sin(b),.175f*Cos(b),.0135f,galvanized);
                }
            }
            foreach(int sign in Both){
                B(0,.027f,sign*.279f,1.995f,.047f,.045f,iron);
                foreach(int k in Both){
                    B(.944f*k,.009f,.279f*sign,.133f,.016f,.138f,galvanized);
                    R(.944f*k,.015f,.329f*sign,.944f*k,.034f,.329f*sign,.012f,iron,6);
                }
            }
            Solid("Steel cycle stand",V(0,.254f,0),V(1.985f,.51f,.551f));
            Pop();End();
            Layer("leaning roadster • brazed frame, stays, spokes, chain and cables");
            Push(V(13.234f,.109f,.45f),V(5.2f,-90,0));
            var frame=M("793f31","metal",.59f,.38f);
            Wheel(-.539f,false);Wheel(.539f,true);
            Vector3 seat=V(-.189f,.768f,0),crank=V(-.092f,.302f,0),head=V(.358f,.755f,0),
                lower=V(.418f,.611f,0),hub=V(-.539f,.333f,0);
            Rod(crank,seat,.017f,frame,12);Rod(seat,head,.0145f,frame,12);
            Rod(crank,lower,.018f,frame,12);Rod(head,lower,.023f,frame,12);
            foreach(int sign in Both){
                Rod(hub+V(0,0,.048f*sign),seat,.0085f,frame);
                Rod(hub+V(0,0,.048f*sign),crank+V(0,0,.029f*sign),.009f,frame);
                Tube(.0115f,frame,lower,V(.436f,.564f,.039f*sign),V(.496f,.378f,.05f*sign),V(.539f,.333f,.05f*sign));
                Rod(hub+V(0,0,.045f*sign),V(-.637f,.729f,.064f*sign),.0054f,galvanized);
                R(-.752f,.733f,sign*.063f,-.279f,.733f,sign*.063f,.006f,nickel);
                R(-.279f,.733f,sign*.063f,-.186f,.708f,sign*.014f,.005f,galvanized);
            }
            for(int n=0;n<8;n++)R(-.747f+n*.064f,.735f,-.067f,-.747f+n*.064f,.735f,.067f,.004f,nickel);
            B(-.751f,.705f,0,.023f,.047f,.084f,burgundy);
            R(-.193f,.765f,0,-.22f,.882f,0,.012f,nickel);
            R(-.258f,.87f,0,-.153f,.87f,0,.009f,iron);
            Ball(V(-.238f,.9f,0),V(.216f,.064f,.159f),umber,V(0,0,-4));
            Ball(V(-.131f,.889f,0),V(.177f,.041f,.071f),umber,V(0,0,-4));
            // Crankset, chainring, return line and two pedals.
            R(-.092f,.302f,-.083f,-.092f,.302f,.083f,.023f,iron,12);
            Hoop(-.092f,.302f,-.059f,.097f,.006f,.007f,nickel,32,4);
            R(-.539f,.333f,-.039f,-.539f,.333f,-.055f,.046f,iron,20);
            R(-.539f,.38f,-.056f,-.092f,.401f,-.059f,.0046f,rubber,6);
            R(-.539f,.288f,-.056f,-.092f,.204f,-.059f,.0046f,rubber,6);
            for(int j=0;j<5;j++){
                float a=j*2*PI/5;
                R(-.092f,.302f,-.059f,-.092f+.094f*Cos(a),.302f+.094f*Sin(a),-.059f,.0069f,nickel);
            }
            foreach(int sign in Both){
                float x=-.092f+.107f*sign,y=.302f+.119f*sign;
                R(-.092f,.302f,.076f*sign,x,y,.076f*sign,.0095f,galvanized);
                R(x,y,.074f*sign,x,y,.157f*sign,.006f,nickel);
                B(x,y,.121f*sign,.066f,.02f,.083f,rubber,0,0,-10);
                B(x,y,.164f*sign,.043f,.01f,.004f,yellow,0,0,-10);
            }
            Tube(.011f,nickel,head,V(.314f,.902f,0),V(.406f,.916f,0));
            R(.406f,.916f,-.119f,.406f,.916f,.119f,.011f,nickel);
            foreach(int sign in Both){
                Tube(.011f,nickel,V(.406f,.916f,.117f*sign),V(.385f,.93f,.152f*sign),
                    V(.319f,.957f,.19f*sign),V(.17f,.962f,.262f*sign));
                R(.295f,.96f,.202f*sign,.168f,.961f,.266f*sign,.016f,rubber,10);
                R(.321f,.955f,.186f*sign,.244f,.917f,.256f*sign,.005f,galvanized);
                Tube(.0028f,rubber,V(.315f,.939f,.188f*sign),V(.417f,.866f,.127f*sign),
                    V(.478f,.797f,.086f*sign),V(.465f,.734f,.054f*sign),V(.409f,.663f,.022f*sign));
            }
            R(.427f,.738f,0,.466f,.738f,0,.039f,iron,14);
            R(.466f,.738f,0,.474f,.738f,0,.035f,nickel,14);
            R(.436f,.732f,0,.409f,.657f,0,.006f,galvanized);
            Solid("Parked roadster",V(0,.426f,0),V(1.664f,.853f,.224f));
            Pop();End(63);
        }
    }
}
