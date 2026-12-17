using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HearthFinishPass
    {
        sealed partial class Dressing
        {
            void Runner(int n,float x,float z,float w,float d){
                var ground=n%3==0?navy:n%3==1?ox:moss;
                var line=n%2==0?iris:page;
                Push(V(x,.007f,z),V(0,0,0));
                B(0,0,0,w,.014f,d,ground);
                void Diamond(float u,float y,float v,float a,float b,Material mat){
                    Panel(V(u-a,y,v),V(u,y,v+b),V(u+a,y,v),V(u,y,v-b),mat,0,0,1,1);
                }
                foreach(int s in new[]{-1,1}){
                    for(int i=0;i<5;i++){
                        float offset=.044f+i*.033f;
                        B(0,.01f,s*(d*.5f-offset),w-offset*2,.005f,i==2?.026f:.012f,i%2==0?line:ink);
                        B(s*(w*.5f-offset),.01f,0,i==2?.026f:.012f,.005f,d-offset*2,i%2==0?line:ink);
                    }
                    for(int j=-12;j<=12;j++)Diamond(.13f*j,.012f,s*.59f,.035f,.041f,line);
                    for(int j=-32;j<=32;j++)B(s*(w*.5f+.025f),-.001f,.024f*j,.081f+.021f*Cos(j*2),.008f,.013f,page);
                }
                for(int j=-3;j<=3;j++){
                    var m=(j+n)%2==0?navy:ox;
                    Diamond(.468f*j,.011f,0,.229f,.438f,line);
                    Diamond(.468f*j,.013f,0,.203f,.398f,ink);
                    Diamond(.468f*j,.015f,0,.18f,.362f,m);
                    Diamond(.468f*j,.017f,0,.149f,.248f,line);
                    Diamond(.468f*j,.019f,0,.104f,.196f,ground);
                    Diamond(.468f*j,.021f,0,.047f,.071f,line);
                }
                Pop();
            }
            void BookRow(float y,float z,int n){
                float start=-.585f;
                for(int k=0;k<29&&start<.514f;k++){
                    float w=.033f+.021f*(1+Sin(k*73+n)),h=.206f+.042f*Cos(37*k+n);
                    float u=start+w*.5f,v=z+.021f*Sin(k*12+n);
                    var mat=spines[(k*7+n*3+k/3)%spines.Length];
                    B(u,y+h*.5f,v,w,.99f*h,.193f,mat);
                    B(u,y+h-.004f,v+.015f,w*.82f,.011f,.157f,page);
                    B(u,y+.053f,v-.1f,w-.007f,.007f,.006f,gold);
                    B(u,y+h-.027f,v-.1f,w-.007f,.004f,.006f,gold);
                    if(k%3==0)B(u,y+.117f,v-.101f,.012f,.056f,.005f,page);
                    start+=w+.004f;
                }
            }
            void Cupboard(int n){
                Material side=n%2==0?oak:walnut;
                B(0,.882f,-.026f,1.347f,1.703f,.041f,side);
                foreach(int s in new[]{-1,1}){
                    B(s*.654f,.873f,-.173f,.065f,1.739f,.338f,side);
                    B(s*.303f,.338f,-.289f,.597f,.534f,.068f,side);
                    B(s*.303f,.338f,-.327f,.521f,.451f,.023f,oak);
                    R(s*.077f,.428f,-.338f,s*.077f,.428f,-.378f,.019f,gold);
                }
                for(int i=0;i<4;i++){
                    float y=.632f+i*.357f;
                    B(0,y,-.176f,1.342f,.047f,.351f,side);
                    if(i==3)break;
                    if(i==(n%3))BookRow(y+.026f,-.207f,n);
                    else for(int k=-2;k<=2;k++){
                        float h=.132f+.065f*Cos(k*13+i+n);
                        float radius=(k+n)%2==0?.082f:.09f;
                        float u=k*.245f;
                        R(u,y+.024f,-.193f,u,y+h+.048f,-.193f,radius,spines[(k+3+n+i*2)%8],13);
                        R(u,y+h+.048f,-.193f,u,y+h+.068f,-.193f,radius+.002f,(i+n)%2==0?gold:enamel,13);
                        B(u,y+h*.5f+.046f,-.193f-radius,.101f,.061f,.011f,page);
                        for(int j=0;j<2;j++)B(u,y+h*.5f+.055f-.017f*j,-.199f-radius,.049f-j*.011f,.005f,.004f,ink);
                    }
                }
                B(0,1.738f,-.186f,1.447f,.068f,.397f,walnut);
                B(0,1.773f,-.18f,1.488f,.021f,.403f,oak);
                foreach(int s in new[]{-1,1})for(int i=0;i<4;i++)
                    Cone(V(s*.455f,1.785f+i*.028f,-.208f),V(s*.455f,1.817f+i*.028f,-.208f),.092f,.134f,enamel,18);
                Block(0,.898f,-.174f,1.372f,1.775f,.353f);
            }
            void Coats(int n){
                B(0,1.679f,-.034f,1.243f,.121f,.067f,walnut);
                for(int k=-2;k<=2;k++){
                    float x=k*.25f;
                    R(x,1.668f,-.06f,x,1.69f,-.133f,.014f,gold);
                    R(x,1.69f,-.127f,x,1.717f,-.138f,.017f,gold);
                }
                Material fabric=spines[(n*3)%7];
                // Hanging waxed coat, folded sleeves and a loose belt. Keep the central lane wide.
                Push(V(n%2==0?.25f:-.25f,0,0));
                Vector3 F(int k,int i){
                    float a=k/24f*PI*2,u=i/9f;
                    float width=i==0?.083f:i==1?.251f:.183f+.067f*u;
                    return V(width*Cos(a)+.032f*u,1.713f-1.069f*u+u*.018f*Sin(a*6),
                        -.111f+.073f*Sin(a)+.016f*Sin(a*6+u));
                }
                for(int j=0;j<24;j++)for(int i=0;i<9;i++)Quad(F(j,i),F(j+1,i),F(j+1,i+1),F(j,i+1),fabric);
                foreach(int s in new[]{-1,1}){
                    Cone(V(.203f*s,1.57f,-.114f),V(.278f*s,.94f,-.127f),.079f,.058f,fabric,10);
                    Cone(V(.274f*s,.982f,-.126f),V(.281f*s,.923f,-.128f),.061f,.059f,ink,10);
                    Beam(V(0,1.479f,-.188f),V(.109f*s,1.682f,-.159f),.045f,.023f,walnut);
                    B(.132f*s,.954f,-.183f,.13f,.033f,.024f,ink,V(0,0,9*s));
                }
                for(int j=0;j<5;j++)R(0,1.444f-.137f*j,-.19f,0,1.444f-.137f*j,-.204f,.012f,gold);
                Pop();
                float u=n%2==0?-.49f:.49f;
                B(u,1.445f,-.122f,.105f,.502f,.069f,ox);
                B(u+.021f,1.333f,-.172f,.092f,.737f,.042f,iris,V(0,0,5));
                for(int i=0;i<4;i++)B(u+.046f,1.007f+i*.034f,-.198f,.086f,.013f,.012f,ox,V(0,0,5));
            }
            void Snapshots(int n){
                for(int k=0;k<3;k++){
                    float x=(k-1)*.397f,y=1.492f+.087f*Sin(n+k);
                    Push(V(x,y,-.029f),V(0,0,1.91f*Sin(n*17+k)));
                    B(0,0,0,.362f,.432f,.051f,walnut);
                    B(0,0,-.029f,.333f,.406f,.016f,gold);
                    B(0,0,-.042f,.318f,.391f,.014f,page);
                    B(0,0,-.05f,.262f,.324f,.011f,(n+k)%2==0?iris:sage);
                    R(-.071f,.082f,-.056f,-.071f,.082f,-.059f,.036f,enamel,16);
                    for(int j=0;j<2;j++){
                        float u=Sin(j+n+k)*.043f;
                        Tri(V(-.129f,-.098f,-.061f),V(u,.081f,-.061f),V(.129f,-.098f,-.061f),navy);
                    }
                    B(0,-.121f,-.063f,.258f,.081f,.005f,moss);
                    for(int j=0;j<4;j++){
                        float u=Sin(n+k*5+j*2)*.089f;
                        Tri(V(u-.016f,-.136f,-.068f),V(u,.046f*Cos(j+k),-.068f),V(u+.016f,-.136f,-.068f),ink);
                    }
                    Pop();
                }
            }
        }
    }
}
