using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        void KitchenSet(int n)
        {
            var m=n==2?oak:walnut;
            Cabinet(V(0,.729f,0),V(1.206f,.052f,.786f),.012f,m,48);
            Cabinet(V(0,.699f,0),V(1.173f,.021f,.761f),.008f,m,40);
            foreach(int k in sides){
                Block(k*.533f,.652f,0,.045f,.107f,.631f,m);
                Block(0,.652f,k*.324f,1.093f,.093f,.035f,m);
                Block(0,.608f,k*.341f,1.048f,.012f,.011f,oak);
                foreach(int j in sides){
                    float x=.534f*k,z=.316f*j;
                    Turn(x,0,z,m,13,(0,.025f),(.024f,.03f),(.039f,.034f),(.051f,.032f),(.071f,.023f),
                        (.089f,.023f),(.107f,.032f),(.119f,.034f),(.13f,.028f),(.351f,.035f),(.391f,.039f),
                        (.425f,.036f),(.447f,.027f),(.463f,.028f),(.466f,.04f),(.481f,.042f),(.499f,.035f),
                        (.516f,.028f),(.535f,.032f),(.547f,.045f),(.584f,.047f),(.669f,.041f));
                    Ring(V(x,.467f,z),.039f,.003f,oak,13);
                    Block(x,.631f,z,.086f,.136f,.086f,m);
                }
                At(V(.802f*k,0,.017f*k),Y*(91*k));
                FarmChair(n+k+1);Back();
            }
        }
        void FarmChair(int seed)
        {
            var m=seed%4==0?oak:walnut;
            foreach(int j in sides)foreach(int k in sides){
                var foot=V(.196f*k,.001f,.182f*j);
                var knee=V(.17f*k,.374f,.159f*j);
                Rod(foot,knee,.017f,m,10,.024f);
                foreach(float t in new[]{.14f,.74f}){
                    var p=Vector3.Lerp(foot,knee,t);
                    Turn(p.x,p.y,p.z,m,10,(-.016f,.018f),(-.007f,.026f),(.002f,.027f),(.013f,.018f));
                }
            }
            foreach(int k in sides){
                Rod(V(-.188f,.17f,.175f*k),V(.188f,.17f,.175f*k),.011f,m,8);
                foreach(float h in new[]{.135f,.244f}){
                    float x=k*(.196f-h*.07f);
                    Rod(V(x,h,-.177f),V(x,h,.177f),.011f,m,8);
                }
                Block(0,.348f,.167f*k,.355f,.051f,.024f,m);
                Block(.169f*k,.348f,0,.023f,.051f,.346f,m);
                var a=V(.172f*k,.348f,.163f);
                var b=V(.208f*k,.913f,.231f);
                Rod(a,b,.019f,m,12,.018f);
                Ellipsoid(b,V(.022f,.024f,.022f),m,12,7);
            }
            Cabinet(V(0,.391f,0),V(.438f,.052f,.426f),.022f,m,44);
            for(int j=-2;j<=2;j++){
                float x=j*.066f;
                Vector3 Spindle(float t)=>V(x*(.889f+.147f*t),.411f+.448f*t,.162f+.063f*t-.014f*Sin(t*PI));
                Cord(Spindle,16,.0087f,m,8,t=>1+.387f*Bump((t-.16f)*13)+.319f*Bump((t-.76f)*9));
            }
            At(V(0,.865f,.221f),X*8);
            Cabinet(Vector3.zero,V(.429f,.085f,.029f),.013f,m,40);
            Block(0,.024f,-.015f,.369f,.003f,.002f,oak);
            Back();
            if(seed%3==2){
                var check=Cloth("dish","81765e");
                Pad(V(0,.437f,-.016f),V(.392f,.059f,.367f),check,Vector3.zero,seed,check,.28f,28);
            }
        }
        void FruitBowl(int n)
        {
            At(V(0,.769f,-.186f));
            Turn(0,0,0,walnut,25,(0,.051f),(.013f,.064f),(.024f,.089f),(.048f,.113f),(.09f,.131f),
                (.093f,.127f),(.088f,.123f),(.046f,.101f),(.032f,.074f),(.026f,0));
            for(int i=0;i<5;i++){
                var p=i==4?Y*.126f:Y*(.078f+.007f*Sin(i*5))+Arc(Tau*i*.25f)*.062f;
                At(p,V(i*6-8,i*33,4-i*7));
                var skin=i==1||i==4?clay:reed;
                Turn(0,0,0,skin,14,(-.041f,0),(-.042f,.022f),(-.025f,.037f),(-.003f,.043f),(.019f,.045f),
                    (.036f,.036f),(.043f,.019f),(.032f,.009f),(.026f,0));
                Rod(Y*.024f,V(.007f,.057f,0),.0019f,walnut,6);
                if(i==4)Leaf(Y*.043f,V(-.032f,.046f,.021f),.009f,.007f,.005f,LeafGreen);
                Back();
            }
            Back();
        }
        void DeepSink()
        {
            var levels=new (float y,float w,float d,float r)[]{
                (.923f,.612f,.365f,.022f),(.917f,.578f,.334f,.025f),(.907f,.566f,.326f,.028f),
                (.794f,.537f,.301f,.034f),(.777f,.519f,.289f,.037f),(.764f,.495f,.253f,.043f),(.761f,.462f,.224f,.045f)};
            Grid(steel,54,levels.Length-1,(u,v)=>{
                var r=levels[RoundToInt(v*(levels.Length-1))];
                return V(0,r.y,-.309f)+Loop(r.w,r.d,r.r,u);
            },1.906f,.246f,true);
            Cabinet(V(0,.749f,-.309f),V(.505f,.024f,.256f),.009f,steel,36);
            At(V(.128f,.761f,-.317f));
            Rod(Vector3.zero,Y*.003f,.036f,iron,17);
            Ring(Y*.003f,.029f,.0021f,steel);
            for(int j=0;j<5;j++){
                float u=(j-2)*.008f;
                Rod(V(u,.003f,-.022f),V(u,.003f,.022f),.0017f,steel,6);
            }
            Back();
            foreach(int k in sides){
                var p=V(-1.462f,k==1?1.371f:1.058f,-.692f);
                float h=k==1?.073f:.143f;
                At(p);
                foreach(int s in sides){
                    var center=Y*h*s;
                    Rod(center+Z*.017f,center-Z*.031f,.023f,steel,12);
                    Ellipsoid(center-Z*.032f,V(.018f,.017f,.019f),steel,12,6);
                }
                Cord(t=>V(0,-h*Cos(t*PI),-.032f-.049f*Pow(Max(0,Sin(PI*t)),.642f)),18,.013f,steel,10);
                Back();
            }
        }
    }
}
