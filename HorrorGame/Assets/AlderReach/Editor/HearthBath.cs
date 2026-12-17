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
            void Bath(int lod)
            {
                if(lod>0){
                    B(0,.256f,-.47f,1.811f,.511f,.747f,ceramic);
                    B(.464f,1.239f,-.877f,.819f,1.621f,.041f,linen);
                    return;
                }
                foreach(int q in new[]{-1,1}){
                    foreach(int j in new[]{-1,1})R(q*.722f,0,-.474f+j*.271f,q*.722f,.137f,-.474f+j*.271f,.042f,iron);
                    R(q*.927f,.139f,-.875f,q*.927f,2.044f,-.875f,.019f,zinc);
                }
                RoundBlock(0,.129f,-.471f,1.719f,.118f,.718f,.051f,ceramic);
                RoundBlock(0,.237f,-.471f,1.587f,.153f,.553f,.071f,china);
                for(int j=-1;j<=1;j+=2){
                    RoundBlock(0,.32f,-.471f+j*.334f,1.787f,.431f,.119f,.057f,ceramic);
                    RoundBlock(.832f*j,.32f,-.471f,.133f,.431f,.771f,.064f,ceramic);
                    RoundBlock(0,.516f,-.471f+j*.342f,1.849f,.087f,.131f,.042f,ceramic);
                    RoundBlock(.845f*j,.516f,-.471f,.154f,.087f,.793f,.042f,ceramic);
                }
                R(-.562f,.311f,-.46f,-.562f,.322f,-.46f,.036f,zinc,14);
                R(-.929f,2.038f,-.875f,.929f,2.038f,-.875f,.016f,zinc);
                R(-.818f,.532f,-.47f,-.818f,1.946f,-.47f,.018f,zinc);
                R(-.818f,1.941f,-.47f,-.572f,1.941f,-.47f,.017f,zinc);
                Cone(V(-.576f,1.938f,-.47f),V(-.56f,1.88f,-.47f),.021f,.077f,zinc,16);
                R(-.809f,.721f,-.59f,-.809f,.721f,-.35f,.026f,zinc);
                foreach(int s in new[]{-1,1})R(-.83f,.721f,-.47f+.115f*s,-.76f,.721f,-.47f+.115f*s,.026f,ceramic);
                R(-.813f,.688f,-.47f,-.646f,.688f,-.47f,.023f,zinc);
                Vector3 Pleat(int i,int j){
                    float u=i/52f,v=j/17f;
                    return V(.045f+.852f*u+.02f*v*Cos(i*.74f),1.996f-v*(1.63f+.018f*Cos(i*.841f)),
                        -.88f+Sin(u*PI*19)*(.04f+v*.023f)+.037f*Sin(4*v+i*.18f));
                }
                for(int i=0;i<52;i++)for(int j=0;j<17;j++){
                    var m=j==12||j==14?glaze:linen;
                    Panel(Pleat(i,j),Pleat(i+1,j),Pleat(i+1,j+1),Pleat(i,j+1),m,i/52f,j/17f,1/52f,1/17f);
                }
                for(int k=0;k<=52;k+=4)Rod(Pleat(k,0),V(Pleat(k,0).x,2.043f,-.875f),.009f,zinc);
                B(0,.012f,-1.307f,1.136f,.022f,.577f,wool);
                for(int j=0;j<3;j++)B(.401f+j*.044f,.026f,-1.307f,.018f,.008f,.577f,linen);
            }
            void Toilet(int lod)
            {
                if(lod>0){
                    B(0,.578f,-.137f,.469f,.392f,.219f,ceramic);
                    Ball(V(0,.32f,-.449f),V(.456f,.379f,.579f),ceramic);return;
                }
                RoundBlock(0,.574f,-.156f,.459f,.431f,.242f,.061f,ceramic);
                RoundBlock(0,.792f,-.156f,.477f,.052f,.248f,.026f,ceramic);
                B(.173f,.707f,-.283f,.101f,.027f,.028f,zinc);
                Ball(V(0,.204f,-.365f),V(.312f,.381f,.412f),ceramic);
                Ball(V(0,.339f,-.479f),V(.451f,.23f,.565f),ceramic);
                RoundBlock(0,.063f,-.342f,.304f,.124f,.447f,.056f,ceramic);
                Ball(V(0,.434f,-.482f),V(.458f,.065f,.553f),frame);
                Ball(V(0,.458f,-.482f),V(.457f,.067f,.555f),china);
            }
            void Vanity(int lod)
            {
                B(0,.454f,-.307f,.793f,.733f,.533f,glaze);
                B(0,.104f,-.28f,.729f,.2f,.462f,frame);
                B(0,.833f,-.32f,.852f,.086f,.619f,ceramic);
                B(0,1.44f,-.062f,.743f,.883f,.11f,frame);
                B(0,1.44f,-.128f,.678f,.806f,.026f,glassBack);
                if(lod>0)return;
                foreach(int k in new[]{-1,1}){
                    B(k*.197f,.454f,-.586f,.374f,.662f,.023f,trim);
                    B(k*.197f,.454f,-.602f,.309f,.584f,.018f,glaze);
                    R(k*.053f,.687f,-.608f,k*.053f,.687f,-.648f,.021f,copper);
                }
                R(0,.875f,-.325f,0,.884f,-.325f,.205f,china,22);
                R(0,.884f,-.325f,0,.89f,-.325f,.179f,ceramic,22);
                R(0,.891f,-.325f,0,.894f,-.325f,.029f,zinc,11);
                R(0,.869f,-.106f,0,1.031f,-.106f,.019f,zinc);
                R(0,1.031f,-.106f,0,1.012f,-.269f,.017f,zinc);
                R(-.33f,.877f,-.217f,-.33f,.973f,-.217f,.046f,glaze,12);
                for(int i=0;i<3;i++){
                    float x=-.361f+.029f*i;
                    R(-.337f,.957f,-.207f,x,1.034f,-.229f,.006f,i==1?book:paper,6);
                    B(x,1.041f,-.229f,.013f,.034f,.012f,china);
                }
                R(.312f,.877f,-.178f,.312f,1.007f,-.178f,.041f,book,12);
                R(.312f,1.007f,-.178f,.312f,1.038f,-.178f,.023f,iron);
                B(0,1.902f,-.103f,.802f,.073f,.167f,zinc);
                B(0,1.901f,-.188f,.732f,.057f,.047f,ceramic);
            }
            void Laundry(int lod)
            {
                foreach(int s in new[]{-1,1}){
                    float u=s*.339f;
                    B(u,.444f,-.338f,.667f,.886f,.671f,ceramic);
                    B(u,.789f,-.68f,.638f,.133f,.041f,glaze);
                    R(u,.424f,-.657f,u,.424f,-.708f,.243f,zinc,24);
                    R(u,.424f,-.711f,u,.424f,-.729f,.197f,glassBack,21);
                    if(lod>0)continue;
                    for(int k=0;k<3;k++)R(u+.021f+k*.107f,.789f,-.701f,u+.021f+k*.107f,.789f,-.734f,.044f,china,11);
                    B(u-.182f,.799f,-.707f,.202f,.058f,.011f,iron);
                    B(u-.173f,.802f,-.715f,.158f,.014f,.018f,china);
                    B(u+.222f,.426f,-.736f,.039f,.109f,.038f,china);
                }
                for(int k=0;k<4;k++)RoundBlock(.351f,.924f+k*.067f,-.339f,.457f,.074f,.338f,.034f,k==1?blanket:linen,V(0,3*k,0));
                if(lod==0)for(int j=0;j<3;j++){
                    float x=-.516f+j*.194f;
                    RoundBlock(x,1.014f,-.263f,.143f,.254f,.114f,.049f,j==0?book:glaze);
                    R(x,1.136f,-.263f,x,1.19f,-.263f,.046f,china);
                    B(x,1.023f,-.325f,.119f,.083f,.014f,paper);
                }
            }
            void Rack(int lod)
            {
                foreach(int s in new[]{-1,1})B(s*.537f,.96f,-.208f,.061f,1.915f,.412f,frame);
                for(int j=0;j<5;j++){
                    float y=.153f+.433f*j;
                    B(0,y,-.206f,1.109f,.057f,.405f,wood);
                    for(int i=0;i<2&&j<4;i++){
                        float x=-.24f+i*.471f;
                        if(lod>0||j==0||j==2&&i==1){
                            B(x,y+.168f,-.203f,.423f,.267f,.337f,cloth);
                            B(x,y+.193f,-.377f,.116f,.057f,.018f,iron);
                        }else for(int k=0;k<3+j%2;k++)
                            RoundBlock(x,y+.069f+k*.072f,-.2f,.411f,.081f,.308f,.036f,k%3==0?blanket:linen,V(0,5*Sin(k*i),0));
                    }
                }
            }
        }
    }
}
