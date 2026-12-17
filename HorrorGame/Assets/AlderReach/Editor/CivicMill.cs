using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class CivicFinish
    {
        void Junction(float x,float y,float z,float width=.18f)
        {
            B(x,y,z,width,width,.073f,steel);
            B(x,y,z-.043f,width*.91f,width*.91f,.018f,carbon);
            B(x,y,z-.055f,width*.854f,width*.854f,.01f,steel);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                Rivet(x+i*.36f*width,y+j*.36f*width,z-.061f,.006f);
        }
        void Mill()
        {
            Push(V(13.94f,.138f,9.335f));
            // Worn fir sheets with countersunk screw heads and darkened narrow butt seams.
            for(int i=0;i<2;i++){
                bool isRight=i==1;
                Push(isRight?V(2.228f,0,1.956f):V(0,0,3.833f),V(0,isRight?90:0,0));
                float width=isRight?3.707f:4.43f,w=width/4;
                for(int j=0;j<4;j++){
                    float x=(j-1.5f)*w;
                    Upright(x,1.369f,-.002f,w-.004f,2.326f,.013f,edgegrain);
                    B(x-w*.5f,1.366f,-.006f,.004f,2.32f,.006f,oak);
                    for(int k=0;k<=10;k++)
                        for(int s=-1;s<=1;s+=2)
                            Rivet(x+s*(w*.5f-.021f),.258f+k*.221f,-.009f,.005f);
                    Face(x,.82f,-.011f,w,1.461f,streak);
                }
                B(0,2.532f,-.011f,width,.069f,.048f,oak);
                B(0,2.473f,-.047f,width,.021f,.029f,mahogany);
                X(-width/2,.412f,-.039f,width,.015f,steel);
                for(int k=0;k<7;k++){
                    float x=(k-3)*(width-.189f)/6;
                    B(x,.412f,-.041f,.027f,.062f,.036f,carbon);
                    Rivet(x,.439f,-.059f,.004f);
                }
                Y(width/2-.13f,.418f,-.035f,2.083f,.015f,steel);
                Junction(width/2-.13f,.412f,-.044f,.148f);
                Mark(0,.052f,-.183f,width,.334f,edge);
                Face(0,.395f,-.012f,width,.342f,edge);
                Pop();
            }
            // The window faces and the switch remain clear on both the approach and office side.
            for(int i=0;i<2;i++){
                bool front=i==0;
                Push(front?V(.766f,0,.067f):V(-2.239f,0,1.959f),V(0,front?180:-90,0));
                float width=front?2.586f:3.685f;
                int n=front?15:21;
                for(int j=0;j<n;j++){
                    float x=width*((j+.5f)/n-.5f);
                    B(x,.512f,-.011f,width/n-.004f,.909f,.019f,j%5==2?enamel:patina);
                    B(x,2.365f,-.008f,width/n-.006f,.407f,.016f,j%5==2?enamel:patina);
                    Rivet(x,.937f,-.022f,.004f);
                    Rivet(x,2.226f,-.017f,.004f);
                }
                for(int j=0;j<=(front?3:4);j++){
                    float x=(front?2.62f:3.935f)*(j/(front?3f:4f)-.5f);
                    if(!front&&(j==0||j==4))continue;
                    B(x,1.601f,-.019f,.047f,1.073f,.022f,porcelain);
                    Rivet(x,1.121f,-.033f,.006f);
                    Rivet(x,2.004f,-.033f,.006f);
                    B(x,1.071f,-.049f,.094f,.028f,.059f,steel);
                }
                B(0,.087f,-.023f,width,.082f,.043f,carbon);
                B(0,.99f,-.043f,width,.042f,.045f,mahogany);
                X(-width/2,1.037f,-.057f,width,.009f,pine);
                B(0,2.071f,-.026f,width,.034f,.038f,porcelain);
                Mark(0,.052f,-.201f,width,.397f,edge);
                Face(0,.264f,-.024f,width,.358f,edge);
                Pop();
            }
            // Dry trough, worn chalk, corners and drawing clips around the existing board.
            Push(V(-.676f,1.703f,3.812f));
            B(.446f,-.391f,-.075f,1.264f,.027f,.129f,mahogany);
            B(.446f,-.375f,-.133f,1.264f,.041f,.011f,oak);
            X(.121f,-.371f,-.093f,.079f,.007f,cream,8);
            X(.281f,-.368f,-.106f,.059f,.009f,ochre,8);
            B(.743f,-.363f,-.089f,.163f,.029f,.071f,tweed);
            B(.743f,-.341f,-.089f,.163f,.014f,.072f,oak);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Rivet(1.117f*i,.449f*j,-.033f);
            for(int i=0;i<3;i++)Clipped(-.874f+i*.226f,-.238f+i*.011f,-.116f-i*.011f,.16f,.219f,i==1?"FIRST AID":"SHIFT",i*5-7,i==2?paper:older);
            Pop();
            Y(.669f,1.288f,3.787f,1.185f,.012f,steel);
            Junction(.669f,1.325f,3.785f,.153f);
            Curve(V(.669f,1.265f,3.763f),V(.662f,.971f,3.761f),V(.964f,1.159f,3.733f),V(.975f,.957f,3.615f),.009f,rubber);
            Mark(-.204f,.052f,3.292f,3.846f,1.041f,contact);
            Mark(-.02f,.052f,2.461f,.919f,.822f,soft);
            for(int i=0;i<23;i++){
                float x=R(-2.023f,2.038f),z=.12f+R(0,24)*.141f;
                Mark(x,.052f,z,R(.013f,.051f),R(.049f,.182f),skid,R(-78,74));
            }
            for(int i=0;i<25;i++){
                float x=-1.97f+.983f*(i%5);
                B(x+R(-.165f,.169f),.051f,.12f+.141f*i,.003f,.001f,.137f,mahogany);
            }
            Change("Mill / table hardware, punch cards and time clock",.083f);
            Push(V(-.206f,.05f,3.357f));
            Mark(-1.116f,.775f,-.161f,.376f,.35f,stain);
            Mark(.025f,.775f,.024f,.436f,.507f,contact);
            Mark(.951f,.775f,.017f,1.181f,.704f,contact);
            Ream(-.389f,.774f,.205f,-7,.255f,.209f,9,"TALLY");
            PencilCup(-1.487f,.774f,-.147f);
            Push(V(.043f,.775f,.023f),V(0,-11,0));
            for(int i=0;i<6;i++)for(int j=0;j<4;j++){
                string[] labels={"7","8","9","T","4","5","6","+","1","2","3","-","0","00",".","C","M","D","S","*","X","%","F","R"};
                Push(V(-.122f+.048f*i,.093f,-.149f+.044f*j),V(90,0,0));
                Text(labels[i*4+j],Vector3.zero,.015f,i>3?paper:ink);
                Pop();
            }
            X(.161f,.123f,.109f,.023f,.022f,brass);
            X(.184f,.123f,.109f,.027f,.033f,carbon);
            Pop();
            for(int s=-1;s<=1;s+=2){
                float x=.955f+s*.449f;
                B(x,.914f,-.012f,.016f,.264f,.014f,steel);
                for(int d=-1;d<=1;d+=2)Rivet(x,.914f+d*.093f,-.021f);
            }
            Pop();
            Push(V(2.22f,0,1.81f),V(0,90,0));
            for(int j=0;j<6;j++)for(int i=0;i<5;i++){
                float x=(i-2)*.206f,y=.859f+.192f*j;
                B(x,y+.046f,-.13f,.198f,.009f,.027f,chrome);
                Rivet(x-.076f,y,-.141f,.005f);
                Rivet(x+.076f,y,-.141f,.005f);
                if((i+3*j)%5!=2){
                    for(int k=0;k<6;k++)B(x-.054f+.021f*k,y+.132f,-.11f,.009f,.014f,.003f,(i+3*k+j)%4==1?older:ink);
                }
            }
            Arc(V(-.961f,1.546f,-.238f),.211f,.009f,brass,0,360,36);
            for(int i=0;i<60;i++){
                float a=i*Circle/60;
                var dir=V(Cos(a),Sin(a),0);
                var p=V(-.961f,1.546f,-.239f);
                Rod(p+dir*.184f,p+dir*.196f,.0016f,carbon,5);
            }
            Z(-.961f,1.546f,-.245f,.01f,.014f,brass);
            B(-.959f,1.279f,-.207f,.312f,.047f,.013f,brass);
            Text("TIME RECORDER",V(-.959f,1.28f,-.215f),.023f,ink);
            Curve(V(-.691f,1.195f,-.202f),V(-.518f,.476f,-.254f),V(-.534f,.545f,-.292f),V(-.354f,.638f,-.275f),.003f,rubber);
            Rod(V(-.354f,.638f,-.275f),V(-.373f,.469f,-.262f),.007f,ochre,6);
            Pop();
            Change("Mill / weathered return panels",.078f);
            // Continue the office lining on the previously bare return, without widening the box.
            Push(V(2.375f,0,1.934f),V(0,-90,0));
            for(int i=0;i<4;i++){
                float x=(i-1.5f)*.962f;
                Upright(x,1.292f,-.004f,.958f,2.56f,.016f,i%3==0?edgegrain:oak);
                for(int k=0;k<=10;k++)for(int d=-1;d<=1;d+=2)Rivet(x+.449f*d,.089f+.239f*k,-.013f,.006f);
                Face(x,.801f,-.016f,.934f,1.564f,streak);
                Face(x,.227f,-.017f,.959f,.445f,edge);
            }
            B(0,.067f,-.034f,3.863f,.134f,.039f,carbon);
            B(0,2.584f,-.034f,3.874f,.053f,.067f,carbon);
            B(-1.909f,1.276f,-.03f,.063f,2.539f,.035f,carbon);
            B(1.909f,1.276f,-.03f,.063f,2.539f,.035f,carbon);
            Pop();
            Push(V(0,0,3.983f),V(0,180,0));
            for(int j=0;j<4;j++){
                float x=(j-1.5f)*1.169f;
                Upright(x,1.297f,-.005f,1.166f,2.576f,.014f,j==1?edgegrain:oak);
                for(int k=0;k<10;k++)for(int s=-1;s<=1;s+=2)
                    Rivet(x+s*.555f,.101f+k*.256f,-.014f,.005f);
                Face(x,.729f,-.019f,1.145f,1.504f,streak);
                Face(x,.198f,-.017f,1.165f,.41f,edge);
            }
            B(0,.075f,-.026f,4.716f,.146f,.045f,carbon);
            B(0,2.58f,-.021f,4.718f,.061f,.051f,carbon);
            for(int i=-1;i<=1;i+=2)B(i*2.314f,1.313f,-.025f,.059f,2.614f,.036f,carbon);
            Pop();Pop();
        }
    }
}