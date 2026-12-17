using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            void Roof(Plan p,int lod)
            {
                bool near=lod==0;
                float half=p.cross?p.x:p.z,along=p.cross?p.z:p.x;
                float peak=half*p.slope,span=half+.463f,depth=along+.457f;
                bool hip=!p.cross&&(p.kind==2||p.kind==5);
                float ridge=hip?depth-Min(span*.684f,depth*.691f):depth;
                float eave=-(span-half)*p.slope;
                Push(V(0,p.rise,0),V(0,p.cross?0:90,0));
                var roofing=p.kind==3?roofB:tar;
                for(int s=-1;s<=1;s+=2){
                    float a=s*span;
                    var u=V(a,eave,-depth);var v=V(a,eave,depth);
                    var w=V(0,peak,ridge);var q=V(0,peak,-ridge);
                    Panel(u,v,w,q,roofing,.18f,.2f,depth*.62f,span*.41f);
                    B(a,eave-.071f,0,.118f,.191f,depth*2+.046f,trim);
                    B(s*(half+.219f),eave-.107f,0,.485f,.062f,depth*2-.142f,trim);
                    if(hip){
                        Tri(V(-span,eave,s*depth),V(0,peak,s*ridge),V(span,eave,s*depth),roofing);
                        for(int f=-1;f<=1;f+=2)Beam(V(span*f,eave,s*depth),V(0,peak,s*ridge),.087f,.177f,roofing);
                        B(0,eave-.069f,s*depth,span*2+.08f,.198f,.122f,trim);
                        B(0,eave-.126f,s*(along+.235f),2*span,.061f,.457f,trim);
                        // Sealed inside the hip where the wall top meets the cantilever.
                        B(0,eave-.068f,0,2*half,.16f,2*along-.02f,body);
                    }else{
                        float z=s*along;
                        Tri(V(-half,-.081f,z),V(0,peak,z),V(half,-.081f,z),body);
                        for(int j=-1;j<=1;j+=2){
                            Beam(V(j*span,eave-.045f,s*depth),V(0,peak-.021f,s*depth),.176f,.111f,trim);
                            Beam(V(j*span,eave-.072f,s*(depth-.219f)),V(0,peak-.057f,s*(depth-.219f)),.054f,.437f,wood);
                        }
                        if(lod<2){
                            for(float y=.018f;y<peak-.138f;y+=.186f){
                                float l=(peak-y)/p.slope;
                                float b=(peak-y-.163f)/p.slope;
                                Panel(V(-l,y,z+.038f*s),V(l,y,z+.038f*s),V(b,y+.174f,z+.016f*s),V(-b,y+.174f,z+.016f*s),
                                    body,.64f+y*.31f,Repeat(FloorToInt(y*5.4f)*.25f,1),l*.617f,.24f);
                            }
                            B(0,.689f,z+s*.065f,.964f,.591f,.074f,trim);
                            B(0,.688f,z+s*.109f,.809f,.449f,.039f,dark);
                            for(int i=0;i<6;i++)B(0,.492f+i*.076f,z+s*.147f,.832f,.041f,.078f,trim,V(-18*s,0,0));
                        }
                    }
                    if(lod==2)continue;
                    float gutterX=a+s*.132f;
                    B(gutterX,eave-.128f,0,.174f,.089f,2*depth+.069f,zinc);
                    B(gutterX+s*.073f,eave-.071f,0,.031f,.134f,2*depth+.073f,zinc);
                    float end=s*(along-.218f);
                    float wallX=s*(half+.127f);
                    Rod(V(gutterX,eave-.121f,end),V(gutterX,eave-.311f,end),.066f,zinc,8);
                    Rod(V(gutterX,eave-.307f,end),V(wallX,eave-.519f,end),.055f,zinc,8);
                    Rod(V(wallX,eave-.519f,end),V(wallX,.202f-p.rise,end),.056f,zinc,8);
                    Rod(V(wallX,.204f-p.rise,end),V(wallX+s*.369f,.099f-p.rise,end),.057f,zinc,8);
                    if(near){
                        for(int i=0;i<3;i++){
                            float y=i*1.02f+.591f-p.rise;
                            B(wallX,y,end,.146f,.044f,.156f,iron);
                            Rod(V(wallX,y-.019f,end),V(wallX,y+.044f,end),.069f,zinc,10);
                        }
                        for(float dz=-depth+.17f;dz<depth-.01f;dz+=.846f)
                            B(gutterX,eave-.091f,dz,.191f,.135f,.028f,iron);
                        if(p.kind==3)for(float dz=-depth+.144f;dz<depth;dz+=.49f)
                            Beam(V(a,eave+.018f,dz),V(0,peak+.018f,dz),.049f,.022f,zinc);
                        else for(float d=.287f;d<span;d+=.292f){
                            float y=peak-d*p.slope;
                            float run=Lerp(ridge,depth,d/span);
                            B(s*d,y+.013f,0,.068f,.025f,run*2,tar,V(0,0,-s*Atan(p.slope)*Rad2Deg));
                        }
                        for(float dz=-along+.128f;dz<along;dz+=.584f)
                            B(s*(half+.208f),eave-.149f,dz,.477f,.081f,.094f,wood);
                    }
                }
                B(0,peak+.023f,0,.274f,.106f,2*ridge+.092f,tar);
                float ux=half*.281f*(p.kind%2==0?-1:1),uz=ridge*.474f*(p.kind%3==1?1:-1);
                float baseY=peak-Abs(ux)*p.slope;
                B(ux,baseY+.664f,uz,.574f,2.067f,.81f,brick);
                B(ux,baseY+.014f,uz,.811f,.131f,.973f,iron,V(0,0,-Sign(ux)*Atan(p.slope)*Rad2Deg));
                B(ux,baseY+1.733f,uz,.754f,.132f,.951f,concrete);
                if(lod<2){
                    R(ux,baseY+1.79f,uz,ux,baseY+2.099f,uz,.163f,iron,10);
                    R(ux,baseY+2.076f,uz,ux,baseY+2.126f,uz,.199f,zinc,10);
                    if(near)for(int i=-1;i<=1;i+=2){
                        R(ux+.155f*i,baseY+2.063f,uz,ux+.143f*i,baseY+2.228f,uz,.015f,zinc,5);
                        Cone(V(ux,baseY+2.213f,uz),V(ux,baseY+2.297f,uz),.232f,.057f,iron,9);
                        if(i==1)break;
                    }
                }
                if(!p.cross&&!hip&&(p.kind==0||p.kind==4)){
                    // This shallow shed dormer faces the road even when the parcel is mirrored.
                    float z=p.Door*.624f+1.058f;
                    float x=half*.607f;
                    float lower=peak-x*p.slope;
                    B(x-.64f,lower+.341f,z,1.529f,1.076f,2.461f,body);
                    B(x-1.103f,lower+1.02f,z,2.998f,.115f,2.81f,tar,V(0,0,-6.3f));
                    B(x+.401f,lower+.823f,z,.085f,.176f,2.837f,trim);
                    B(x+.145f,lower+.441f,z,.096f,.678f,1.961f,trim);
                    B(x+.201f,lower+.444f,z,.044f,.549f,1.827f,glassBack);
                    for(int j=-1;j<=1;j++)B(x+.244f,lower+.447f,z+j*.459f,.028f,.565f,.044f,trim);
                }
                Pop();
            }
            void Porch(Plan p,int lod)
            {
                Push(V(p.Door,0,-p.z));
                B(0,.093f,-.758f,2.513f,.469f,1.516f,concrete);
                B(0,.341f,-.788f,2.573f,.068f,1.576f,wood);
                B(0,.071f,-1.696f,1.76f,.301f,.389f,concrete);
                B(0,.012f,-2.084f,1.78f,.158f,.396f,concrete);
                B(0,.023f,-1.704f,1.839f,.408f,.423f,concrete);
                B(0,.239f,-1.701f,1.878f,.039f,.415f,wood);
                B(0,.099f,-2.085f,1.873f,.051f,.405f,wood);
                if(lod<2){
                    B(0,.39f,-.585f,.942f,.035f,.488f,flat);
                    for(int n=0;n<13;n++)B(-1.214f+.202f*n,.382f,-.784f,.191f,.021f,1.590f,faded);
                }
                bool gable=p.kind==0||p.kind==2||p.kind==5;
                for(int s=-1;s<=1;s+=2){
                    B(s*1.115f,1.581f,-1.369f,.136f,2.495f,.145f,trim);
                    B(s*1.115f,.668f,-1.369f,.21f,.599f,.215f,accent);
                    if(gable){
                        B(s*.745f,3.045f,-.859f,1.62f,.143f,1.997f,tar,V(0,0,-s*21));
                        Beam(V(0,3.318f,-1.859f),V(s*1.49f,2.738f,-1.859f),.164f,.099f,trim);
                    }
                    if(lod==2)continue;
                    B(s*1.115f,.949f,-1.369f,.25f,.077f,.244f,trim);
                    B(s*1.115f,2.663f,-1.369f,.237f,.104f,.235f,trim);
                    B(s*1.115f,1.251f,-.733f,.097f,.084f,1.365f,trim);
                    B(s*1.115f,.552f,-.733f,.076f,.081f,1.347f,trim);
                    if(lod==0){
                        for(int i=0;i<7;i++)B(s*1.115f,.901f,-.218f-.154f*i,.042f,.714f,.046f,trim);
                        Beam(V(s*1.115f,2.258f,-1.369f),V(s*1.115f,2.751f,-.824f),.086f,.098f,wood);
                        Beam(V(s*1.115f,2.331f,-1.369f),V(s*.694f,2.739f,-1.369f),.098f,.092f,wood);
                        Beam(V(s*.861f,1.166f,-1.49f),V(s*.861f,.86f,-2.171f),.061f,.077f,trim);
                        B(s*.861f,.502f,-2.128f,.062f,.796f,.068f,trim);
                        B(s*.861f,.76f,-1.506f,.069f,.832f,.068f,trim);
                    }
                }
                if(!gable){
                    B(0,2.978f,-.871f,3.104f,.162f,2.044f,tar,V(-12,0,0));
                    B(0,2.762f,-1.855f,3.139f,.172f,.109f,trim);
                }else Tri(V(-1.44f,2.754f,-1.77f),V(0,3.292f,-1.77f),V(1.44f,2.754f,-1.77f),body);
                B(0,2.739f,-1.362f,2.544f,.144f,.151f,trim);
                B(-.863f,2.069f,-.098f,.141f,.27f,.089f,iron);
                B(-.863f,2.12f,-.183f,.117f,.184f,.122f,hot);
                if(lod==0){
                    B(-.863f,2.011f,-.192f,.157f,.039f,.166f,iron);
                    Cone(V(-.863f,2.219f,-.182f),V(-.863f,2.293f,-.182f),.147f,.048f,iron,6);
                    for(int k=-1;k<=1;k+=2)B(-.863f+.061f*k,2.117f,-.25f,.012f,.194f,.012f,iron);
                    B(.733f,1.476f,-.098f,.081f,.149f,.053f,iron);
                    R(.733f,1.49f,-.126f,.733f,1.49f,-.145f,.023f,china,8);
                }
                Pop();
                Push(V(0,0,p.z),V(0,180,0));
                B(0,.029f,-.677f,1.624f,.47f,1.357f,concrete);
                B(0,.021f,-1.489f,1.667f,.202f,.317f,concrete);
                B(0,2.74f,-.521f,1.894f,.115f,1.207f,roofB,V(-11,0,0));
                for(int s=-1;s<=1;s+=2)Beam(V(s*.78f,2.106f,-.085f),V(s*.78f,2.622f,-.852f),.058f,.062f,wood);
                Pop();
            }
            void Services(Plan p,int lod)
            {
                Push(V(0,0,p.z),V(0,180,0));
                float x=p.small?1.361f:1.188f;
                B(x,1.572f,-.16f,.338f,.519f,.209f,iron);
                B(x,1.59f,-.277f,.278f,.429f,.039f,zinc);
                R(x,1.681f,-.294f,x,1.681f,-.41f,.106f,iron,12);
                R(x,1.681f,-.409f,x,1.681f,-.427f,.087f,china,12);
                R(x,1.681f,-.429f,x,1.681f,-.446f,.078f,glass,12);
                R(x,1.335f,-.172f,x,.022f,-.172f,.034f,zinc);
                R(x,1.806f,-.172f,x,p.rise-.389f,-.172f,.027f,zinc);
                R(x,p.rise-.389f,-.172f,x+.191f,p.rise-.217f,-.214f,.027f,zinc);
                if(lod==0){
                    for(int i=0;i<4;i++)B(x-.077f+.049f*i,1.679f,-.439f,.014f,.022f,.008f,dark);
                    B(x,1.445f,-.301f,.161f,.037f,.025f,copper);
                    B(x,.488f,-.142f,.11f,.045f,.142f,iron);
                    B(x,2.471f,-.142f,.11f,.045f,.142f,iron);
                }
                Pop();
            }
        }
    }
}