using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HearthFinishPass
    {
        sealed partial class Dressing
        {
            void Cooker(int n,float top){
                // Bridge the old opening behind the sink, including a bronze rear upstand.
                B(.014f,.882f,.109f,1.765f,.068f,.225f,enamel);
                B(1.21f,.892f,.111f,.659f,.068f,.218f,stove);
                B(.324f,.969f,.192f,2.431f,.098f,.033f,zinc);
                B(1.213f,1.749f,.117f,.562f,.463f,.231f,stove);
                B(1.213f,1.941f,-.138f,.593f,.126f,.374f,stove);
                B(1.213f,1.546f,-.525f,.686f,.061f,.023f,stove);
                for(int j=-2;j<=2;j++)B(1.211f+j*.091f,1.552f,-.539f,.051f,.019f,.011f,j==1?ox:zinc);
                for(int j=0;j<5;j++)B(1.212f,1.797f+j*.029f,-.341f,.496f,.012f,.016f,stove);
                R(1.213f,1.979f,-.095f,1.213f,top,-.095f,.114f,zinc,15);
                for(int j=0;j<3;j++){
                    float y=Lerp(2.004f,top-.024f,.498f*j);
                    R(1.213f,y,-.095f,1.213f,y+.025f,-.095f,.12f,stove,15);
                }
                B(-1.211f,.103f,-.695f,.568f,.108f,.011f,stove);
                for(int j=0;j<4;j++)B(-1.211f,.069f+j*.022f,-.702f,.534f,.006f,.008f,zinc);
                if(n%2==1){
                    B(-1.203f,1.791f,-.264f,.52f,.041f,.329f,walnut);
                    foreach(int i in new[]{-1,1}){
                        float u=-1.201f+i*.135f;
                        R(u,1.809f,-.256f,u,1.941f,-.256f,.079f,i==1?enamel:navy,14);
                        R(u,1.941f,-.256f,u,1.961f,-.256f,.081f,gold,14);
                    }
                }
            }
            void WetRoom(int s,float x,float z,int n){
                float l=.956f,r=x-.141f,front=.185f,back=z-.146f;
                float w=r-l,d=back-front,m=(r+l)*.5f;
                B(-s*m,.003f,front+d*.5f,w,.005f,d,tile);
                int nx=RoundToInt(w/.26f),nz=RoundToInt(d/.26f);
                float cell=w/nx,row=d/nz;
                for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){
                    float u=-s*(l+(i+.5f)*cell),v=front+(j+.5f)*row;
                    bool inset=i==1||j==1||i==nx-2||j==nz-2;
                    var mat=inset?(n%2==0?slate:moss):((i+j)%2==0&&n%4==1?tile:enamel);
                    float a=(cell-.006f)*.5f,b=(row-.006f)*.5f;
                    Quad(V(u-a,.006f,v+b),V(u+a,.006f,v+b),V(u+a,.006f,v-b),V(u-a,.006f,v-b),mat);
                }
                // A towel rail on the long return rather than across the rear window.
                Push(V(-s*.956f,0,1.875f),V(0,s*90,0));
                foreach(int k in new[]{-1,1})R(.312f*k,1.423f,0,.312f*k,1.423f,-.119f,.017f,zinc);
                R(-.326f,1.423f,-.118f,.326f,1.423f,-.118f,.016f,zinc);
                for(int i=0;i<24;i++){
                    Vector3 P(int j,int down)=>V(-.231f+.019f*j,1.449f-down*(.563f+.013f*Sin(.37f*j)),
                        -.139f+.014f*Sin(.872f*j));
                    Quad(P(i,0),P(i+1,0),P(i+1,1),P(i,1),n%3==2?moss:iris);
                }
                foreach(int k in new[]{1,2})B(0,.928f+.033f*k,-.156f,.451f,.014f,.006f,page);
                Pop();
                // Curved porcelain seat cap masks the coarse silhouette below.
                float zz=x<6?.932f:1.267f;
                Push(V(-s*(x-.375f),0,zz),V(0,-s*90,0));
                for(int i=0;i<36;i++){
                    Vector3 Rim(int j,float scale,float y)=>V(.239f*scale*Cos(j*PI/18),y,-.486f+.299f*scale*Sin(j*PI/18));
                    Quad(Rim(i,1,.454f),Rim(i,1,.48f),Rim(i+1,1,.48f),Rim(i+1,1,.454f),enamel);
                    Quad(Rim(i,1,.48f),Rim(i,.933f,.496f),Rim(i+1,.933f,.496f),Rim(i+1,1,.48f),enamel);
                    Tri(Rim(i,.933f,.496f),V(0,.497f,-.486f),Rim(i+1,.933f,.496f),enamel);
                }
                Pop();
            }
            public void Tools(AccessPoint a,int n){
                var t=a.transform.parent.parent;
                Begin(t,a.label+" / workshop fittings");
                // Pegboard sockets, hanging cable, bench vice and brass fasteners.
                for(int j=0;j<20;j++)for(int i=0;i<6;i++){
                    float x=-1.323f+j*.113f,y=1.316f+i*.124f;
                    R(x,y,1.277f,x,y,1.271f,.006f,ink,4);
                }
                foreach(int k in new[]{-1,1})B(-.311f+.051f*k,1.26f,.921f,.064f,.114f,.196f,stove);
                B(-.31f,1.144f,.93f,.274f,.099f,.241f,stove);
                B(-.311f,1.191f,.931f,.19f,.088f,.172f,navy);
                R(-.481f,1.223f,.914f,-.202f,1.223f,.914f,.022f,zinc);
                R(-.457f,1.123f,.89f,-.457f,1.323f,.938f,.009f,zinc);
                for(int k=0;k<4;k++){
                    float r=.216f+.012f*k;
                    for(int j=0;j<23;j++){
                        Vector3 Cable(int i)=>V(.562f+r*Cos(i*PI*2/23),1.657f+r*Sin(i*PI*2/23),1.222f+.007f*Sin(k+i));
                        Rod(Cable(j),Cable(j+1),.009f,n%3==0?ox:ink,5);
                    }
                }
                B(.563f,1.861f,1.238f,.071f,.073f,.102f,gold);
                R(-1.19f,2.106f,1.221f,.84f,2.106f,1.221f,.051f,stove,9);
                R(-1.17f,2.086f,1.169f,.82f,2.086f,1.169f,.032f,n%3==0?page:golden,9);
                if(n%3!=0){Lamp(V(-.22f,1.965f,.957f),"ffcf96",237,2.033f);lightCount++;}
                B(-.22f,.226f,1.269f,2.359f,.148f,.154f,walnut);
                for(int i=0;i<2;i++){
                    float x=.584f-i*.543f;
                    B(x,.372f,1.011f,.477f,.388f,.455f,i==0?oak:walnut);
                    for(int j=0;j<3;j++)B(x,.235f+j*.139f,.769f,.492f,.119f,.042f,i==0?walnut:oak);
                    B(x,.558f,.762f,.154f,.034f,.047f,ink);
                }
                End(.126f);
            }
        }
    }
}
