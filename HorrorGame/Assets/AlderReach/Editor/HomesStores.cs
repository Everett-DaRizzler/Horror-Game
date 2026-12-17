using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            void Shed(int kind,int lod)
            {
                bool detailed=lod==0;
                Material wall=kind==0?rust:kind==1?faded:body;
                float x=1.863f,z=1.466f;
                B(0,.015f,0,2*x+.18f,.311f,2*z+.18f,concrete);
                B(0,1.204f,z-.052f,x*2,2.212f,.104f,wall);
                B(0,2.248f,-z+.052f,2*x,.129f,.104f,wall);
                B(-1.341f,1.177f,-z+.052f,1.046f,2.09f,.104f,wall);
                B(1.132f,1.177f,-z+.052f,1.465f,2.09f,.104f,wall);
                B(0,2.319f,0,2*x-.073f,.067f,2*z-.107f,wood);
                B(-.212f,2.234f,-z,1.46f,.096f,.167f,wood);
                if(lod==2)B(-.212f,1.168f,-z,1.207f,2.067f,.123f,accent);
                if(lod<2)Workshop(kind,lod);
                foreach(int s in new[]{-1,1}){
                    B(s*(x-.045f),1.207f,0,.09f,2.218f,2*z,wall);
                    B(-.21f+s*.648f,1.167f,-z,.106f,2.125f,.174f,wood);
                    Tri(V(-x,2.28f,s*z),V(0,2.988f,s*z),V(x,2.28f,s*z),wall);
                    B(s*.974f,2.617f,0,2.13f,.109f,3.344f,kind==1?tar:roofB,V(0,0,-s*20));
                    B(s*1.971f,2.263f,0,.113f,.213f,3.344f,wood);
                    B(s*.981f,2.606f,-1.673f,2.17f,.147f,.092f,wood,V(0,0,-s*20));
                    B(s*x,1.211f,-z,.129f,2.251f,.133f,wood);
                    B(s*x,1.211f,z,.129f,2.251f,.133f,wood);
                    if(lod<2){
                        B(s*(x+.023f),1.502f,-.207f,.09f,.874f,1.172f,trim);
                        B(s*(x+.088f),1.504f,-.207f,.044f,.749f,1.062f,glassBack);
                        B(s*(x+.119f),1.506f,-.206f,.058f,.742f,.043f,wood);
                        B(s*(x+.119f),1.536f,-.206f,.058f,.047f,1.084f,wood);
                    }
                    if(!detailed)continue;
                    for(int j=0;j<21;j++){
                        float dx=-1.748f+j*.1739f;
                        float h=2.821f-.349f*Abs(dx);
                        if(s<0&&Abs(dx+.21f)<.68f){
                            B(dx,2.215f+(h-2.06f)*.5f,s*(z+.026f),.029f,h-2.06f,.033f,j%4==3?wood:wall);
                            continue;
                        }
                        B(dx,.155f+h*.5f,s*(z+.026f),.029f,h,.033f,j%4==3?wood:wall);
                    }
                    for(int j=0;j<19;j++){
                        float dz=-1.671f+j*.178f;
                        Beam(V(0,3.055f,dz),V(1.98f*s,2.341f,dz),.037f,.029f,j%5==1?rust:zinc);
                        if(Abs(dz)<1.41f)B(s*(x+.027f),1.191f,dz,.036f,2.139f,.031f,wall);
                    }
                    R(s*1.983f,2.259f,1.309f,s*1.979f,.141f,1.316f,.036f,zinc);
                }
                B(0,3.027f,0,.186f,.111f,3.409f,zinc);
                if(detailed){
                    B(0,2.56f,-1.534f,.619f,.256f,.057f,iron);
                    for(int k=0;k<4;k++)B(0,2.466f+k*.063f,-1.59f,.56f,.034f,.051f,wood,V(20,0,0));
                    B(-.236f,.028f,-1.951f,2.02f,.137f,.781f,wood);
                }
            }
            void CutLogs(int lod)
            {
                foreach(int q in new[]{-1,1}){
                    B(q*1.18f,.835f,.399f,.109f,1.842f,.114f,wood);
                    B(q*1.18f,.769f,-.407f,.108f,1.731f,.115f,wood);
                    B(q*1.181f,.285f,0,.135f,.142f,1.069f,wood);
                    if(lod==0){
                        for(int i=0;i<4;i++)B(q*1.192f,.284f+i*.379f,0,.056f,.079f,.889f,cedar);
                    }
                }
                B(0,.221f,0,2.459f,.144f,1.019f,faded);
                B(0,1.703f,0,2.79f,.105f,1.306f,roofB,V(-11,0,0));
                B(0,1.558f,-.596f,2.824f,.146f,.102f,wood);
                if(lod==2){B(0,.819f,0,2.332f,1.133f,.881f,cedar);return;}
                for(int row=0;row<6;row++)for(int j=0;j<10;j++){
                    if(row==5&&j>6||row==4&&j==7)continue;
                    int k=j*71+31*row;
                    float x=-.99f+j*.212f+(row%2)*.051f;
                    float h=.388f+row*.196f+.019f*Sin(k);
                    float z=-.429f-.105f*Rand(67,k);
                    float r=.086f+Rand(k,312)*.029f;
                    int sides=lod==0?8:5;
                    R(x,h,z,x+.012f,h+.034f,.336f,r,stem,sides);
                    R(x,h,z+.001f,x,h,z-.008f,r*.849f,j%4==0?faded:cedar,sides);
                    if(lod==0){
                        R(x+.004f,h,z-.009f,x+.004f,h,z-.012f,r*.369f,wood,6);
                        float a=Rand(k,304)*6.283f;
                        var axis=V(Cos(a),Sin(a),0);
                        var side=V(-axis.y,axis.x,0);
                        var top=V(x,h,z-.013f);
                        Tri(top+axis*r*.819f,top+side*.004f-axis*.023f,top-side*.004f-axis*.014f,dark);
                    }
                }
            }
            void Tank(int lod)
            {
                B(0,.033f,0,2.09f,.23f,1.039f,concrete);
                Material enamel=iron;
                var sides=lod==0?20:9;
                R(-.813f,.856f,0,.813f,.856f,0,.432f,enamel,sides);
                for(int j=-1;j<=1;j+=2){
                    Cone(V(.807f*j,.856f,0),V(.926f*j,.856f,0),.433f,.348f,enamel,sides);
                    Cone(V(.921f*j,.856f,0),V(.972f*j,.856f,0),.346f,.142f,enamel,sides);
                    R(.496f*j,.856f,0,.547f*j,.856f,0,.449f,rust,sides);
                    for(int s=-1;s<=1;s+=2)B(j*.524f,.354f,s*.223f,.074f,.463f,.079f,iron,V(-8*s,0,0));
                    R(.471f*j,1.246f,0,.471f*j,1.408f,0,.056f,zinc);
                    R(.471f*j,1.376f,0,.471f*j,1.432f,0,.077f,rust);
                }
                if(lod>0)return;
                R(.934f,.856f,0,1.098f,.856f,0,.039f,copper);
                R(1.098f,.856f,0,1.099f,.219f,0,.027f,iron);
                R(1.099f,.219f,0,1.099f,.219f,.881f,.027f,iron);
                B(1.096f,.739f,0,.167f,.032f,.041f,rust);
                for(int i=0;i<17;i++){
                    float a=.491f+Rand(i,92)*1.215f;
                    var p=V(-.816f+Rand(i,158)*1.612f,.857f+.432f*Cos(a),-.432f*Sin(a));
                    var b=p+V(0,-.014f-.124f*Rand(149,i),-.004f);
                    Tri(p+V(.012f,.013f,0),b,p-V(.011f,.003f,0),rust);
                }
            }
            void Chair(int lod)
            {
                foreach(int j in new[]{-1,1})foreach(int s in new[]{-1,1})
                    R(.211f*j,.017f,s*.201f,.177f*j,s>0?.808f:.611f,.183f*s,.0241f,wood,6);
                B(0,.364f,0,.446f,.078f,.411f,cedar);
                B(0,.418f,-.009f,.414f,.047f,.398f,soft);
                B(0,.652f,.189f,.438f,.401f,.034f,wood,V(8,0,0));
                for(int j=-1;j<=1;j+=2)
                    R(.182f*j,.596f,-.201f,.19f*j,.632f,.186f,.028f,cedar,7);
                if(lod==0){
                    for(int k=0;k<11;k++){
                        float x=-.19f+.038f*k;
                        R(x,.441f,.129f,x,.852f,.192f,.008f,cedar,4);
                        R(x,.29f,-.199f,x,.401f,-.212f,.006f,faded,4);
                    }
                    for(int k=0;k<17;k++){
                        float z=.132f+k*.0037f;
                        R(-.202f,.463f+k*.022f,z,.201f,.463f+k*.022f,z,.005f,faded,4);
                    }
                }
            }
            void Trellis(int lod)
            {
                for(int i=0;i<=5;i++)B(-.614f+.2456f*i,.927f,0,.036f,2.201f,.041f,wood);
                for(int i=0;i<=8;i++)B(0,.122f+.233f*i,-.033f,1.338f,.041f,.032f,cedar);
                if(lod>0)return;
                for(int k=0;k<6;k++){
                    Vector3 p=V(-.59f+.236f*k,-.043f,-.056f);
                    for(int i=1;i<21;i++){
                        var q=p+V(Sin(i*.679f+k)*.054f,.093f,-.012f*Cos(i*.511f));
                        Rod(p,q,.008f,stem,4);p=q;
                        if((i+k)%4!=0)Leaf(q,q+V(i%2==0?.117f:-.118f,.043f+.063f*Cos(i*k),-.074f),.039f,i%5==0?dormant:olive);
                    }
                }
            }
        }
    }
}
