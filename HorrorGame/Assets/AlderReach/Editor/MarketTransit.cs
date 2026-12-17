using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        public void Transit()
        {
            // All geometry is visual only. Route 6's original collider remains the first
            // raycast hit from inside and outside the shelter, including through the notices.
            Push(V(-6.6f,.14f,0),V(0,-90,0));
            Group("Route 6 | rain on the back and end lights");
            foreach(float x in new[]{-1.021f,0,1.021f})
                Pane(x,1.15f,.596f,.98f,2.001f,0,F(.01f,.86f));
            foreach(int sign in Both)
                Pane(sign*1.539f,1.15f,0,1.104f,2.004f,90,F(0,1));
            End(50);

            Group("Route 6 | timetables, double-sided enamel flags and glass clips");
            foreach(int face in Both){
                // The old reverse was a featureless black rectangle.
                Push(V(face==1?1.546f:1.473f,1.458f,.04f),V(0,face==1?-90:90,0));
                B(0,0,.001f,.36f,.609f,.014f,enamel);
                Card(face==1?28:29,0,0,-.008f,.333f,.578f);
                foreach(int sign in Both){
                    B(sign*.174f,0,-.009f,.012f,.601f,.012f,nickel);
                    B(0,sign*.294f,-.009f,.348f,.014f,.012f,galvanized);
                    foreach(int k in Both)Stud(sign*.168f,k*.286f,-.016f,iron,.005f);
                }
                Pop();
            }
            Push(V(1.554f,2.044f,-.765f),V(0,-90,0));
            B(0,0,0,.274f,.481f,.009f,yellow);
            B(0,0,-.006f,.255f,.464f,.005f,iron);
            B(0,0,-.01f,.245f,.45f,.005f,yellow);
            B(0,.104f,-.014f,.146f,.12f,.005f,black);
            B(0,.124f,-.017f,.123f,.052f,.004f,yellow);
            B(0,.123f,-.021f,.008f,.056f,.004f,black);
            foreach(int s in Both){
                B(.048f*s,.042f,-.014f,.022f,.032f,.006f,black);
                Stud(.048f*s,.071f,-.019f,yellow,.008f);
                foreach(int u in Both)Stud(s*.108f,u*.207f,-.015f,galvanized,.006f);
            }
            Text("6",V(0,-.097f,-.015f),.165f,black);
            Pop();
            // Retained shims, seals and iron shoe blocks around each pane.
            foreach(int sign in Both){
                float x=1.53f*sign;
                foreach(float y in new[]{.147f,2.161f}){
                    B(x,y,0,.041f,.021f,1.126f,iron);
                    B(x-sign*.018f,y+.004f,0,.009f,.013f,1.132f,rubber);
                    B(0,y,.588f,3.021f,.021f,.049f,iron);
                }
                foreach(int end in Both){
                    B(x,1.151f,end*.544f,.042f,2.03f,.027f,rubber);
                    foreach(float y in new[]{.24f,1.083f,2.038f}){
                        B(x,y,end*.533f,.051f,.061f,.068f,enamel);
                        R(x-.032f,y,end*.526f,x+.032f,y,end*.526f,.008f,nickel,6);
                    }
                    var post=V(x,2.184f,end*.588f);
                    Beam(post-V(0,.314f,0),post-V(sign*.33f,0,0),.034f,.047f,enamel);
                    Beam(post-V(0,.248f,0),post-V(0,0,end*.286f),.031f,.043f,enamel);
                }
            }
            foreach(float x in new[]{-.501f,.501f}){
                B(x,1.15f,.566f,.057f,2.009f,.01f,rubber);
                B(x,1.15f,.559f,.034f,2.011f,.013f,enamel);
                foreach(float y in new[]{.227f,.95f,1.849f,2.012f})Stud(x,y,.549f,galvanized);
            }
            End(55);

            Group("Route 6 | rolled gutter, rain shoe and worn seat");
            B(0,2.238f,.818f,3.578f,.064f,.021f,enamel);
            B(0,2.206f,.77f,3.589f,.018f,.118f,iron);
            R(-1.792f,2.274f,.824f,1.792f,2.274f,.824f,.008f,nickel);
            foreach(int sign in Both) B(sign*1.782f,2.235f,.765f,.014f,.071f,.114f,enamel);
            for(int i=0;i<7;i++){
                float x=-1.653f+i*.55f;
                B(x,2.193f,.764f,.025f,.019f,.164f,galvanized);
                B(x,2.227f,.836f,.025f,.074f,.012f,galvanized);
            }
            Tube(.029f,enamel,V(-1.552f,2.21f,.783f),V(-1.552f,2.103f,.783f),V(-1.554f,1.998f,.679f),
                 V(-1.554f,.167f,.679f),V(-1.555f,.093f,.765f));
            foreach(float y in new[]{.241f,1.641f,1.947f}){
                R(-1.554f,y-.024f,.679f,-1.554f,y+.024f,.679f,.034f,galvanized);
                B(-1.549f,y,.632f,.07f,.025f,.062f,enamel);
            }
            // Worn end grain and rounded steel supports for the existing slatted bench.
            for(int n=0;n<5;n++){
                float z=-.057f+.094f*n;
                foreach(int sign in Both)
                    B(-.085f+sign*1.273f,.455f,z,.0026f,.041f,.084f,timber);
                for(int k=0;k<27;k++){
                    float x=F(-1.314f,1.016f),z1=z+F(-.038f,.034f),len=F(.022f,.139f);
                    Tri(V(x,.4766f,z1),V(x+len,.4766f,z1+F(-.004f,.004f)),V(x+len*.8f,.4766f,z1+.0033f),k%4==1?faded:umber);
                }
            }
            foreach(float x in new[]{-1.151f,-.085f,.981f}){
                foreach(float z in new[]{-.045f,.334f}){
                    R(x,.035f,z,x,.043f,z,.019f,galvanized,12);
                    R(x,.042f,z,x,.056f,z,.011f,iron,6);
                }
                R(x,.122f,.151f,x,.364f,-.049f,.012f,enamel);
                R(x,.326f,.344f,x,.404f,.31f,.012f,enamel);
                R(x-.064f,.395f,.141f,x+.064f,.395f,.141f,.014f,nickel,6);
            }
            // Matching edge wear: lower primer exposed on each of the four post shoes.
            foreach(int a in Both)foreach(int b in Both){
                for(int i=0;i<27;i++){
                    float x=1.53f*a+F(-.032f,.032f),y=.127f+F(.002f,.338f),z=b*.588f-.037f;
                    Tri(V(x,y,z),V(x+F(.003f,.012f),y,z),V(x+.002f,y+F(.004f,.037f),z),i%4==0?galvanized:patina);
                }
            }
            End(40);
            Pop();
        }
    }
}
