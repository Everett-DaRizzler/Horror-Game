using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            void Bed(int lod)
            {
                foreach(int k in new[]{-1,1})foreach(int j in new[]{-1,1}){
                    float u=k*.791f,v=-1.068f+j*1.006f;
                    float h=j>0?1.152f:.647f;
                    R(u,0,v,u,h,v,.047f,frame);
                    Ball(V(u,h,v),Vector3.one*.125f,cedar);
                    if(lod==0)R(u,h-.102f,v,u,h-.067f,v,.064f,cedar);
                }
                B(0,.283f,-1.068f,1.618f,.192f,2.043f,frame);
                B(0,.749f,-.076f,1.531f,.706f,.092f,wood);
                B(0,1.104f,-.076f,1.607f,.093f,.12f,frame);
                B(0,.438f,-2.067f,1.551f,.271f,.091f,frame);
                LowTable(-1.116f,-.342f,.513f,.593f,.499f,wood,lod==0);
                if(lod>0){
                    B(0,.491f,-1.077f,1.551f,.25f,1.932f,linen);
                    B(0,.592f,-1.354f,1.598f,.134f,1.291f,blanket);
                    return;
                }
                for(int k=0;k<11;k++)B((k-5)*.136f,.768f,-.128f,.056f,.621f,.031f,frame);
                RoundBlock(0,.471f,-1.086f,1.554f,.225f,1.923f,.079f,linen);
                for(int i=-1;i<=1;i+=2)
                    RoundBlock(i*.353f,.669f,-.392f,.678f,.196f,.439f,.094f,linen,V(-14,3*i,2*i));
                // A draped quilt. Height and turn-under change across each channel of the stitching.
                Vector3 Fold(int i,int j){
                    float u=(i-16)*.055f,v=j/24f;
                    float x=Clamp(u,-.787f,.787f);
                    float edge=Max(0,Abs(u)-.749f);
                    float y=.652f+.021f*Sin(j*1.31f+i*.41f)+.01f*Cos(i*.52f+j*.77f)-edge*1.81f;
                    return V(x+.007f*Sin(j*.91f),y,-.641f-v*1.332f+.032f*Sin(i*.334f));
                }
                for(int i=0;i<32;i++)for(int j=0;j<24;j++){
                    Material patch=(j<2||j>20||i==3||i==28)?linen:
                        ((i/4+j/4)%2==0?blanket:wool);
                    Panel(Fold(i,j),Fold(i+1,j),Fold(i+1,j+1),Fold(i,j+1),patch,i/32f,j/24f,1/32f,1/24f);
                }
                for(int i=0;i<32;i++)for(int j=0;j<=24;j+=24){
                    var a=Fold(i,j);var b=Fold(i+1,j);
                    Quad(a,b,b-Vector3.up*.092f,a-Vector3.up*.092f,linen);
                }
                BedsideLamp(-1.143f,.594f,-.323f);
                B(-1.116f,.414f,-.342f,.473f,.229f,.463f,frame);
                B(-1.116f,.404f,-.587f,.411f,.154f,.032f,wood);
                R(-1.116f,.415f,-.591f,-1.116f,.415f,-.634f,.019f,copper);
                Journal(-1.114f,.158f,-.344f,-6,book);
                B(-1.116f,.126f,-.342f,.475f,.062f,.461f,frame);
                Mat(0,-2.566f,1.941f,.694f);
            }
            void Press(int lod)
            {
                for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2)
                    R(j*.591f,.006f,-.27f+k*.187f,j*.591f,.152f,-.27f+k*.187f,.051f,frame);
                B(0,.549f,-.268f,1.338f,.908f,.493f,frame);
                B(0,1.004f,-.278f,1.408f,.077f,.567f,wood);
                if(lod>0)return;
                for(int j=0;j<4;j++){
                    float y=.226f+.211f*j,delta=j==2?.109f:0;
                    B(0,y,-.527f-delta*.5f,1.248f,.187f,.046f+delta,wood);
                    B(0,y,-.562f-delta,1.171f,.122f,.027f,frame);
                    foreach(int k in new[]{-1,1}){
                        R(k*.319f,y,-.565f-delta,k*.319f,y,-.608f-delta,.013f,copper);
                        R(k*.319f,y,-.604f-delta,k*.319f,y,-.617f-delta,.027f,copper);
                    }
                }
                Journal(.332f,1.046f,-.223f,9,glaze);
                Journal(.32f,1.082f,-.223f,3,book);
                R(-.332f,1.044f,-.242f,-.332f,1.178f,-.242f,.042f,glassBack,13);
                R(-.332f,1.177f,-.242f,-.332f,1.196f,-.242f,.044f,copper,13);
                B(-.199f,1.069f,-.222f,.149f,.049f,.113f,ceramic,V(0,17,0));
            }
            void Study(int lod)
            {
                LowTable(0,-.361f,1.403f,.747f,.627f,frame,lod==0);
                Push(V(.056f,0,-.942f),V(0,173,0));Chair(lod);Pop();
                if(lod>0)return;
                BedsideLamp(-.522f,.748f,-.223f);
                Journal(.454f,.748f,-.355f,-11,book);
                for(int i=0;i<3;i++){
                    Push(V(-.091f+i*.049f,.75f+i*.003f,-.365f+i*.029f),V(0,-11+i*9,0));
                    B(0,0,0,.214f,.003f,.299f,paper);
                    for(int j=0;j<14;j++)B(-.011f,.003f,.096f-j*.012f,.114f+Sin(j)*.023f,.001f,.0019f,iron);
                    Pop();
                }
                R(.154f,.754f,-.54f,.282f,.754f,-.383f,.006f,glaze,6);
                R(.543f,.748f,-.143f,.543f,.869f,-.143f,.052f,copper,12);
                for(int i=0;i<7;i++)R(.543f,.847f,-.143f,.543f+.049f*Cos(i),.948f+.014f*Sin(i*3),-.143f+.055f*Sin(i),.006f,i%2==0?book:frame,5);
            }
            void Print(int lod,int variant)
            {
                B(0,1.435f,0,1.281f,.88f,.047f,ebony);
                B(0,1.435f,-.029f,1.201f,.794f,.022f,copper);
                B(0,1.435f,-.043f,1.163f,.761f,.021f,paper);
                B(0,1.435f,-.055f,1.025f,.629f,.019f,glaze);
                if(lod>0)return;
                R(-.335f+.149f*variant,1.592f,-.068f,-.335f+.149f*variant,1.592f,-.071f,.08f,cloth,21);
                for(int k=0;k<3;k++)for(int i=0;i<43;i++){
                    float y=-.073f-k*.002f;
                    Vector3 Hill(int j)=>V((j-21.5f)*.02361f,1.336f-.071f*k+.243f*PerlinNoise(j*.122f+variant,31+k*1.84f),y);
                    var a=Hill(i);var b=Hill(i+1);
                    Quad(V(a.x,1.124f,y),V(b.x,1.124f,y),b,a,k==0?soft:k==1?leafCold:ebony);
                }
                for(int j=0;j<11;j++){
                    float x=Rand(j,variant)*.868f-.432f;
                    float height=.099f+Rand(71+j,variant)*.233f;
                    Tri(V(x-.036f,1.19f,-.081f),V(x,1.19f+height,-.081f),V(x+.036f,1.19f,-.081f),dark);
                }
            }
            void ClockFace(int lod)
            {
                R(0,1.622f,0,0,1.622f,-.069f,.218f,frame,24);
                R(0,1.622f,-.07f,0,1.622f,-.077f,.192f,ceramic,24);
                if(lod>0)return;
                for(int j=0;j<12;j++){
                    float a=PI*j/6;
                    B(.16f*Sin(a),1.622f+.16f*Cos(a),-.082f,.011f,.028f,.008f,iron,V(0,0,-j*30));
                }
                R(0,1.622f,-.09f,.08f,1.654f,-.09f,.009f,ebony);
                R(0,1.622f,-.09f,-.137f,1.597f,-.09f,.006f,ebony);
                R(0,1.622f,-.087f,0,1.622f,-.106f,.017f,copper);
            }
        }
    }
}
