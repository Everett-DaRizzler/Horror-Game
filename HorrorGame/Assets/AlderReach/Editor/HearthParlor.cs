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
            void Cup(float x,float y,float z,Material enamel,int dir=1)
            {
                R(x,y,z,x,y+.086f,z,.043f,enamel,14);
                R(x,y+.086f,z,x,y+.088f,z,.038f,dark,14);
                for(int k=0;k<6;k++){
                    Vector3 P(int j)=>V(x+dir*(.038f+.028f*Sin(j*PI/6)),y+.047f+.027f*Cos(j*PI/6),z);
                    Rod(P(k),P(k+1),.0059f,enamel,6);
                }
            }
            void Journal(float x,float y,float z,float yaw,Material m)
            {
                Push(V(x,y,z),V(0,yaw,0));
                B(0,.015f,0,.167f,.026f,.222f,paper);
                B(-.082f,.016f,0,.016f,.032f,.232f,m);
                foreach(int k in new[]{0,1})B(0,.002f+.028f*k,0,.177f,.005f,.232f,m);
                B(0,.033f,.027f,.097f,.002f,.041f,copper);
                B(0,.034f,.027f,.088f,.002f,.034f,m);
                for(int j=0;j<3;j++)B(.004f,.036f,.033f-j*.009f,.066f-j*.015f,.002f,.003f,paper);
                Pop();
            }
            void BedsideLamp(float x,float y,float z)
            {
                Push(V(x,y,z));
                R(0,0,0,0,.036f,0,.106f,copper,14);
                R(0,.032f,0,0,.311f,0,.028f,copper);
                Ball(V(0,.122f,0),V(.137f,.189f,.137f),glaze);
                R(0,.243f,0,0,.278f,0,.051f,iron);
                Cone(V(0,.283f,0),V(0,.467f,0),.16f,.103f,linen,24);
                for(int j=0;j<24;j++){
                    float a=j*PI/12;
                    R(.16f*Cos(a),.281f,.16f*Sin(a),.103f*Cos(a),.466f,.103f*Sin(a),.0025f,cloth,4);
                }
                R(0,.273f,0,0,.283f,0,.161f,frame,24);
                R(0,.467f,0,0,.474f,0,.105f,frame,24);
                R(0,.474f,0,0,.504f,0,.026f,copper);
                Pop();
            }
            void LowTable(float x,float z,float w,float h,float d,Material m,bool detailed)
            {
                B(x,h-.032f,z,w,.064f,d,m);
                B(x,h-.091f,z,w-.07f,.091f,d-.066f,frame);
                foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
                    float u=x+i*(w*.5f-.069f),v=z+j*(d*.5f-.068f);
                    Cone(V(u,0,v),V(u,h-.099f,v),.026f,.043f,frame,7);
                    if(detailed){
                        R(u,.023f,v,u,.06f,v,.033f,copper,7);
                        R(u,h-.173f,v,u,h-.146f,v,.051f,m,8);
                        R(u,h-.15f,v,u,h-.131f,v,.043f,ebony,8);
                    }
                }
                if(detailed){
                    B(x,h-.067f,z,w-.016f,.016f,d-.016f,ebony);
                    B(x,h-.086f,z,w-.034f,.011f,d-.034f,m);
                }
            }
            void Mat(float x,float z,float w,float d){
                B(x,.009f,z,w,.016f,d,wool);
                Panel(V(x-w*.5f,.019f,z+d*.5f),V(x+w*.5f,.019f,z+d*.5f),
                    V(x+w*.5f,.019f,z-d*.5f),V(x-w*.5f,.019f,z-d*.5f),floorRug,0,0,1,1);
                for(int s=-1;s<=1;s+=2)for(int j=0;j<68;j++){
                    float v=z+(j-33.5f)*d/68;
                    B(x+s*(w*.5f+.023f),.009f,v,.051f+Rand(j,4)*.022f,.007f,.012f,cloth,V(0,7*Sin(j),0));
                }
            }
            void Lounge(int lod)
            {
                bool hi=lod==0;
                LowTable(0,-1.764f,1.207f,.453f,.623f,wood,hi);
                LowTable(-1.406f,-.523f,.493f,.652f,.493f,cedar,hi);
                B(0,.146f,-.478f,2.04f,.128f,.771f,frame);
                B(0,.242f,-.486f,2.149f,.178f,.824f,wool);
                if(!hi){
                    B(0,.409f,-.541f,1.896f,.197f,.718f,wool);
                    B(0,.622f,-.172f,2.09f,.642f,.245f,wool);
                    foreach(int s in new[]{-1,1})B(s*.988f,.442f,-.488f,.193f,.414f,.817f,wool);
                    return;
                }
                Mat(0,-1.531f,2.643f,1.85f);
                for(int s=-1;s<=1;s+=2){
                    foreach(int k in new[]{-1,1})
                        Cone(V(s*.95f,.006f,-.462f+k*.327f),V(s*.93f,.162f,-.462f+k*.31f),.037f,.06f,ebony,8);
                    RoundBlock(s*.985f,.466f,-.478f,.207f,.479f,.887f,.097f,wool);
                    RoundBlock(s*.979f,.661f,-.512f,.225f,.131f,.869f,.065f,wool);
                    for(int k=0;k<7;k++)R(s*.985f,.277f+k*.052f,-.927f,s*.985f,.277f+k*.052f,-.923f,.0085f,copper,6);
                    RoundBlock(s*.44f,.41f,-.579f,.879f,.213f,.709f,.092f,wool);
                    RoundBlock(s*.448f,.708f,-.186f,.902f,.621f,.247f,.119f,wool,V(12,0,0));
                    R(s*.44f-.369f,.449f,-.934f,s*.44f+.369f,.449f,-.934f,.006f,cloth,5);
                    for(int i=-1;i<=1;i+=2)R(s*.441f+i*.183f,.783f,-.308f,s*.441f+i*.183f,.783f,-.295f,.022f,flat,8);
                    RoundBlock(s*.652f,.687f,-.511f,.416f,.422f,.182f,.093f,s==1?blanket:linen,V(15,s*13,s*18));
                }
                B(0,.634f,-.072f,2.111f,.534f,.118f,wool);
                BedsideLamp(-1.411f,.655f,-.506f);
                B(0,.147f,-1.765f,1.085f,.043f,.533f,frame);
                Journal(-.279f,.456f,-1.746f,16,book);
                Journal(-.284f,.491f,-1.749f,6,glaze);
                R(.32f,.454f,-1.749f,.32f,.466f,-1.749f,.091f,ceramic,16);
                Cup(.326f,.467f,-1.745f,glaze);
                B(.056f,.459f,-1.898f,.058f,.011f,.156f,iron,V(0,-25,0));
                for(int k=0;k<4;k++)B(.039f+.011f*k,.467f,-1.861f-.023f*k,.039f,.007f,.011f,k==0?book:zinc,V(0,-25,0));
                Journal(.029f,.172f,-1.768f,19,blanket);
            }
            void EasyChair(int lod)
            {
                B(0,.25f,0,.773f,.213f,.759f,frame);
                if(lod>0){
                    B(0,.425f,-.14f,.775f,.191f,.582f,wool);
                    B(0,.653f,.264f,.795f,.614f,.226f,wool);return;
                }
                for(int s=-1;s<=1;s+=2){
                    for(int k=-1;k<=1;k+=2)R(s*.357f,0,k*.34f,s*.322f,.303f,k*.307f,.037f,ebony);
                    RoundBlock(.359f*s,.451f,0,.163f,.435f,.842f,.061f,wool);
                    B(.362f*s,.667f,0,.124f,.044f,.784f,frame);
                }
                RoundBlock(0,.421f,-.092f,.594f,.211f,.647f,.083f,wool);
                RoundBlock(0,.688f,.268f,.754f,.684f,.206f,.097f,wool,V(11,0,0));
                RoundBlock(0,.658f,-.022f,.441f,.36f,.138f,.057f,blanket,V(15,-3,9));
            }

            void Stereo(int lod)
            {
                LowTable(0,-.262f,1.692f,.779f,.506f,wood,lod==0);
                B(0,.462f,-.262f,1.652f,.452f,.479f,frame);
                B(0,.457f,-.508f,1.58f,.386f,.018f,ebony);
                for(int s=-1;s<=1;s+=2){
                    B(.552f*s,.466f,-.521f,.437f,.372f,.027f,cloth);
                    if(lod==0)for(int j=-4;j<=4;j++)B(.552f*s+j*.047f,.468f,-.541f,.014f,.369f,.02f,wood);
                }
                B(0,.574f,-.526f,.569f,.094f,.018f,glaze);
                if(lod>0)return;
                for(int j=0;j<28;j++)B((j-13.5f)*.018f,.591f,-.537f,.003f,j%5==0?.033f:.018f,.005f,china);
                for(int j=-2;j<=2;j++)R(j*.114f,.421f,-.523f,j*.114f,.421f,-.572f,.039f,copper,10);
                B(-.325f,.831f,-.258f,.487f,.093f,.371f,flat);
                R(-.361f,.879f,-.265f,-.361f,.897f,-.265f,.152f,dark,24);
                R(-.361f,.898f,-.265f,-.361f,.899f,-.265f,.045f,book,12);
                R(-.151f,.88f,-.111f,-.151f,.928f,-.111f,.02f,zinc);
                R(-.151f,.928f,-.111f,-.259f,.918f,-.338f,.008f,zinc);
                B(-.26f,.911f,-.338f,.029f,.026f,.044f,iron,V(0,27,0));
                BedsideLamp(.497f,.78f,-.242f);
            }
        }
    }
}
