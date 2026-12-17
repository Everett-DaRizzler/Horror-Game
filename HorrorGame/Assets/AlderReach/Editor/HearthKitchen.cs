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
            void Kitchen(int lod)
            {
                bool hi=lod==0;
                B(.316f,.083f,-.31f,2.442f,.163f,.519f,frame);
                B(.316f,.489f,-.321f,2.443f,.739f,.592f,trim);
                if(hi)RoundBlock(-1.218f,.887f,-.352f,.682f,1.774f,.676f,.064f,ceramic);
                else B(-1.218f,.887f,-.352f,.682f,1.774f,.676f,ceramic);
                B(-1.218f,1.253f,-.667f,.64f,.027f,.062f,iron);
                B(-1.462f,1.058f,-.714f,.033f,.288f,.051f,zinc);
                B(-1.462f,1.371f,-.714f,.033f,.147f,.051f,zinc);
                // Open counter cutout with a stainless basin and a raised rolled edge.
                B(.006f,.881f,-.573f,1.766f,.069f,.171f,ceramic);
                B(.006f,.881f,-.067f,1.766f,.069f,.134f,ceramic);
                foreach(int s in new[]{-1,1})B(s*.596f,.881f,-.311f,.577f,.069f,.362f,ceramic);
                B(0,.859f,-.309f,.635f,.014f,.372f,zinc);
                foreach(int s in new[]{-1,1}){
                    B(s*.302f,.897f,-.309f,.024f,.054f,.384f,zinc);
                    B(0,.897f,-.309f+s*.183f,.609f,.054f,.021f,zinc);
                }
                B(1.212f,.515f,-.346f,.649f,.823f,.635f,ceramic);
                B(1.212f,.446f,-.669f,.568f,.419f,.023f,iron);
                B(1.212f,.447f,-.688f,.495f,.331f,.019f,glassBack);
                B(1.212f,.69f,-.714f,.535f,.045f,.057f,zinc);
                B(1.212f,1.776f,-.169f,.573f,.441f,.322f,glaze);
                B(1.212f,1.535f,-.255f,.692f,.074f,.52f,glaze);
                if(!hi)return;
                for(int k=0;k<4;k++){
                    float u=(k-1.5f)*.43f;
                    B(u,.501f,-.623f,.409f,.688f,.035f,glaze);
                    B(u,.494f,-.649f,.334f,.589f,.021f,glaze);
                    B(u,.692f,-.668f,.328f,.147f,.025f,glaze);
                    R(u-.067f,.694f,-.706f,u+.067f,.694f,-.706f,.011f,copper);
                    foreach(int j in new[]{-1,1})R(u+.055f*j,.694f,-.703f,u+.055f*j,.694f,-.669f,.012f,copper);
                    float v=1.212f+(k%2==0?-.145f:.145f),z=-.352f+(k<2?-.151f:.151f);
                    R(v,.924f,z,v,.936f,z,.114f,iron,14);
                    R(v,.936f,z,v,.938f,z,.091f,zinc,14);
                    R(v,.938f,z,v,.942f,z,.079f,dark,14);
                    R(.979f+k*.146f,.82f,-.665f,.979f+k*.146f,.82f,-.711f,.042f,iron,12);
                    B(.979f+k*.146f,.841f,-.719f,.006f,.029f,.009f,china);
                }
                // Handwritten reminders and ceramic magnet pins, intentionally illegible at a distance.
                for(int k=0;k<3;k++){
                    Push(V(-1.183f+(k-1)*.121f,1.053f+.373f*(k%2),-.695f),V(0,0,Sin(k+1)*13));
                    B(0,0,0,.127f,.183f,.004f,k==2?cloth:paper);
                    for(int j=0;j<4;j++)B(.001f,.029f-j*.023f,-.003f,.068f+Sin(j+k)*.021f,.003f,.002f,frame);
                    R(0,.072f,-.004f,0,.072f,-.019f,.017f,k==1?glaze:book);
                    Pop();
                }
                for(int j=0;j<6;j++)B(-1.218f,.089f+j*.013f,-.692f,.563f,.005f,.011f,iron);
                R(.128f,.867f,-.317f,.128f,.872f,-.317f,.04f,iron,11);
                R(0,.918f,-.106f,0,1.093f,-.106f,.019f,zinc);
                for(int i=0;i<7;i++){
                    Vector3 Spout(int k)=>V(0,1.093f+.091f*Sin(k*PI/7),-.195f+.09f*Cos(k*PI/7));
                    Rod(Spout(i),Spout(i+1),.017f,zinc);
                }
                foreach(int s in new[]{-1,1}){
                    R(s*.137f,.913f,-.092f,s*.137f,.979f,-.092f,.023f,zinc);
                    R(s*.084f,.974f,-.092f,s*.19f,.974f,-.092f,.011f,zinc);
                }
                for(int k=0;k<5;k++){
                    float h=.918f+k*.018f;
                    Cone(V(-.58f,h,-.371f),V(-.58f,h+.024f,-.371f),.092f,.122f,ceramic,18);
                }
                Cup(-.4f,.918f,-.488f,book);
                for(int k=0;k<3;k++){
                    float u=.419f+k*.159f;
                    R(u,.916f,-.157f,u,1.049f-k*.019f,-.157f,.067f,k==1?china:glaze,13);
                    R(u,1.047f-k*.019f,-.157f,u,1.067f-k*.019f,-.157f,.069f,frame,13);
                }
                // Curved enamel kettle and a raised wire handle over the back burner.
                Ball(V(1.057f,1.013f,-.197f),V(.221f,.189f,.227f),book);
                R(1.057f,1.079f,-.197f,1.057f,1.104f,-.197f,.083f,iron,14);
                R(1.057f,1.104f,-.197f,1.057f,1.128f,-.197f,.026f,ebony);
                Cone(V(1.12f,1.019f,-.201f),V(1.232f,1.142f,-.203f),.046f,.023f,zinc,10);
                for(int k=0;k<9;k++){
                    Vector3 Arch(int j)=>V(1.055f,1.051f+.17f*Sin(j*PI/9),-.201f+.117f*Cos(j*PI/9));
                    Rod(Arch(k),Arch(k+1),.011f,k>=2&&k<=6?ebony:zinc,7);
                }
            }
            void Breakfast(int lod)
            {
                LowTable(0,0,1.206f,.755f,.786f,cedar,lod==0);
                foreach(int q in new[]{-1,1}){
                    Push(V(.802f*q,0,.017f*q),V(0,q*91,0));
                    Chair(lod);Pop();
                    if(lod>0)continue;
                    float x=.381f*q;
                    B(x,.76f,0,.366f,.008f,.436f,linen);
                    Cone(V(x,.767f,0),V(x,.789f,0),.083f,.13f,ceramic,20);
                    R(x,.789f,0,x,.791f,0,.106f,china,20);
                    R(x,.792f,0,x,.794f,0,.094f,ceramic,20);
                    Cup(x-.116f*q,.757f,-.237f*q,q==1?book:glaze,q);
                    B(x,.771f,.167f*q,.183f,.009f,.012f,zinc);
                    B(x+.071f*q,.771f,.167f*q,.071f,.008f,.021f,iron);
                    B(x,.771f,-.165f*q,.169f,.011f,.012f,zinc);
                    for(int j=-1;j<=1;j++)B(x-.082f*q,.771f,-.165f*q+.008f*j,.032f,.009f,.004f,zinc);
                }
                if(lod>0)return;
                B(0,.763f,0,.283f,.011f,.792f,blanket);
                Ball(V(0,.871f,.111f),V(.161f,.222f,.161f),glaze);
                R(0,.938f,.111f,0,1.009f,.111f,.036f,glaze,11);
                for(int k=0;k<7;k++){
                    Vector3 p=V(Sin(k*2.4f)*.11f,1.11f+Rand(k,38)*.163f,.111f+Cos(k*2.4f)*.083f);
                    Rod(V(0,.989f,.111f),p,.003f,green,5);
                    Leaf(p,p+V(.07f*Cos(k),.042f,.086f*Sin(k)),.026f,olive);
                    for(int j=0;j<4;j++)Leaf(p,p+V(.038f*Cos(j*1.57f),.011f,.038f*Sin(j*1.57f)),.023f,k%3==0?flower:paper);
                }
                Journal(.026f,.771f,-.193f,-7,wood);
            }
        }
    }
}
