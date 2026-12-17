using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        Material Trim=>Cloth("linen","a58662");
        Material Pillow(int n)=>Cloth("duck",new[]{"a47947","976237","874e36","988464","976044","9b7240"}[n%6]);

        void Sofa(int n)
        {
            // Keep the rug, side lamp, coffee table and their existing props.
            Remove((name,p)=>Abs(p.x)<1.129f&&p.z> -1.077f&&p.y>.021f
                ||Abs(p.x)<.654f&&p.z< -1.365f&&(p.y>.0195f||name.StartsWith("wood ",StringComparison.Ordinal)));
            var m=Duck(n);
            SeatFrame(true,m);
            foreach(int k in sides){
                Pad(V(.439f*k,.414f,-.572f),V(.895f,.213f,.732f),m,V(1.8f,.4f*k,.54f*k),n+9*k,Trim);
                Pad(V(.447f*k,.707f,-.199f),V(.917f,.239f,.637f),m,
                    V(-78.5f,.82f*k,.42f*k),n+12*k,Trim,.45f);
            }
            Pad(V(.66f,.681f,-.452f),V(.43f,.205f,.381f),Pillow(n),V(-69,9,6-n*2),n+1,Trim,.91f);
            SofaThrow(n);
            if(n==3||n==5)Pad(V(.214f,.621f,-.517f),V(.367f,.141f,.266f),Waffle(n),V(-43,5,12),n+6,Trim,.87f,36);
            var cover=n%2==0?spruce:clay;
            Volume(-1.49f,.653f,-.679f,.172f,.147f,.033f,5,cover);
            Volume(-1.483f,.686f,-.681f,.119f,.149f,.021f,-8,walnut);
            if(n%3==1)FramedPrint(V(-1.274f,.654f,-.381f),25,n);
            ReadingTable(n);
            Teaspoon(V(.364f,.456f,-1.876f),12+n*11);
            if(n%3==0){
                Turn(-.383f,.455f,-1.936f,steel,20,(0,.045f),(.007f,.051f),(.025f,.051f),(.025f,.045f),(.009f,.042f),(.009f,0));
                Ellipsoid(V(-.383f,.464f,-1.936f),V(.038f,.003f,.036f),carbon,13,5);
            }
        }
        void ReadingTable(int n)
        {
            At(V(0,0,-1.764f));
            var wood=n%3==1?oak:walnut;
            Cabinet(V(0,.431f,0),V(1.207f,.044f,.623f),.009f,wood,48);
            Cabinet(V(0,.404f,0),V(1.175f,.016f,.593f),.006f,wood,48);
            Cabinet(V(0,.148f,0),V(1.087f,.041f,.537f),.007f,wood,40);
            foreach(int k in sides){
                Block(.523f*k,.366f,0,.041f,.073f,.506f,wood);
                Block(0,.366f,.246f*k,1.054f,.074f,.043f,wood);
                Block(0,.338f,.267f*k,.997f,.007f,.004f,oak);
                foreach(int j in sides){
                    float x=.523f*k,z=.244f*j;
                    Turn(x,.014f,z,wood,13,(0,.031f),(.012f,.034f),(.026f,.026f),(.044f,.028f),(.057f,.039f),
                        (.068f,.042f),(.085f,.032f),(.114f,.038f),(.151f,.038f),(.16f,.043f),(.177f,.042f),
                        (.194f,.027f),(.224f,.022f),(.263f,.026f),(.275f,.031f),(.287f,.041f),(.302f,.041f),(.319f,.036f));
                    Block(x,.357f,z,.08f,.086f,.08f,wood);
                    Ring(V(x,.321f,z),.04f,.0034f,brass,13);
                }
            }
            At(V(-.291f,.455f,.019f),Y*(8-n*3));
            Grid(Waffle(n),12,6,(u,v)=>V((u-.5f)*.329f,.0015f*Sin(v*15+u*6),(.5f-v)*.302f),.329f,.302f);
            foreach(int k in sides)for(int j=0;j<14;j++){
                var b=V(k*.164f,0,j*.021f-.137f);
                Rod(b,b+V(k*.023f,0,.004f*Sin(j)),.0022f,Trim,4);
            }
            Volume(0,.002f,0,.194f,.241f,.031f,4,clay);
            Volume(.007f,.033f,-.005f,.167f,.214f,.032f,-6,n%2==0?spruce:walnut);
            Back();
            Volume(.014f,.169f,.018f,.209f,.289f,.029f,18,slate);
            Plate(V(.321f,.454f,.019f),.093f,brass);
            Mug(V(.326f,.467f,.019f),-12,n%2==0?bone:spruce);
            Back();
        }
        void Fireside(int n)
        {
            Remove((name,p)=>true);
            var m=Duck(n);
            SeatFrame(false,m);
            Pad(V(0,.421f,-.093f),V(.621f,.216f,.65f),m,V(1.8f,0,-.2f),n+13,Trim);
            Pad(V(0,.696f,.254f),V(.801f,.222f,.686f),m,V(-80,0,0),n+44,Trim,.44f);
            Pad(V(.029f*n,.681f,-.017f),V(.437f,.192f,.362f),Pillow(n+1),V(-67,4,-7+n*5),n+5,Trim,.82f);
        }
        void SeatFrame(bool couch,Material m)
        {
            float w=couch?2.129f:.826f,d=couch?.857f:.761f,zc=couch?-.485f:0;
            At(Z*zc);
            foreach(int k in sides){
                foreach(int j in sides){
                    float x=k*(w*.5f-.082f),z=j*(d*.5f-.05f);
                    Turn(x,.012f,z,walnut,12,(0,.036f),(.018f,.037f),(.033f,.032f),(.088f,.045f),
                        (.114f,.045f),(.126f,.053f),(.149f,.053f),(.17f,.049f));
                    Ring(V(x,.042f,z),.035f,.0042f,brass,12);
                }
                float xa=k*(w*.5f-.069f);
                Cabinet(V(xa,.392f,0),V(.161f,.492f,d+.012f),.052f,m);
                var center=V(xa,.635f,-d*.5f-.012f);
                At(center,X*90);
                float r=couch?.11f:.089f;
                Turn(0,0,0,m,20,(-.023f,0),(-.02f,.052f),(-.022f,.069f),(-.008f,.087f),(.025f,r),
                    (.098f,r*.987f),(.235f,r),(.44f,r*.959f),(d-.046f,r),(d,.063f),(d,.001f));
                Ring(Y*-.019f,.069f,.0035f,Trim);
                Cord(t=>Arc(PI*(.56f+t*2))*Lerp(.009f,.063f,t)-Y*.023f,29,.0027f,m);
                Back();
                float zf=-d*.5f-.007f;
                Cord(t=>V(xa+.068f*k,.196f+t*.443f,zf+(1-Sin(PI*t))*.002f),8,.0034f,Trim);
                for(int i=0;i<8;i++){
                    var p=V(xa+k*.016f,.202f+.043f*i,zf);
                    Ellipsoid(p,V(.006f,.006f,.004f),brass,8,4);
                }
            }
            Cabinet(V(0,.235f,0),V(w-.115f,.184f,d),.033f,m);
            Cabinet(V(0,.313f,-.012f),V(w-.143f,.019f,d-.021f),.007f,walnut);
            Cabinet(V(0,.525f,d*.5f-.047f),V(w-.091f,.741f,.141f),.053f,m);
            Cord(t=>V((t-.5f)*(w-.284f),.164f,-d*.5f+.002f),12,.0036f,Trim);
            Back();
        }

        void Records(int n)
        {
            // A record half drawn from its paper sleeve beside the deck.
            At(V(.141f,.78f,-.249f),Y*(4-3*n));
            Block(0,.003f,0,.314f,.006f,.317f,n%2==0?slate:clay);
            Panel(V(-.141f,.0067f,.127f),V(.141f,.0067f,.127f),V(.141f,.0067f,-.066f),V(-.141f,.0067f,-.066f),Print(n+2),1,1);
            for(int i=0;i<4;i++)Block(-.046f,.007f,-.101f-i*.011f,.171f-i*.017f,.001f,.004f,chalk);
            if(n%2!=0){
                Rod(V(.037f,.007f,-.034f),V(.037f,.011f,-.034f),.151f,carbon,28);
                Rod(V(.037f,.011f,-.034f),V(.037f,.012f,-.034f),.049f,clay,17);
            }
            Back();
            var spindle=V(-.361f,.899f,-.265f);
            Rod(spindle,spindle+Y*.009f,.0036f,steel);
            for(int j=0;j<4;j++)Ring(spindle-Y*.0013f,.065f+j*.021f,.00059f,iron,40);
            for(int j=-2;j<=2;j++){
                var p=V(j*.114f,.421f,-.571f);
                Rod(p,p-Z*.004f,.026f,iron,14);
                Rod(p-Z*.005f,p-Z*.006f,.021f,brass,14);
                Block(p.x+j*.005f,p.y+.012f,p.z-.007f,.003f,.01f,.002f,carbon,Z*(-21*j));
            }
            if(n!=2)FramedPrint(V(.685f,.78f,-.17f),24,n+2);
        }
        void Teaspoon(Vector3 p,float angle)
        {
            At(p,Y*angle);
            Ellipsoid(-X*.046f+Y*.003f,V(.022f,.005f,.014f),steel,12,6);
            Rod(V(-.032f,.006f,0),V(.054f,.002f,0),.0027f,steel,6,.0039f);
            Ellipsoid(X*.054f+Y*.003f,V(.014f,.003f,.006f),steel,9,5);
            Back();
        }
    }
}
