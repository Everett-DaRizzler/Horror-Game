using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        void Bench(int n)
        {
            Remove((name,p)=>
                // Shelf linens and old machine-cut peg tools.
                p.x>1.21f&&p.x<1.709f&&p.z>-.887f&&p.z<.378f&&name.StartsWith("Inside",StringComparison.Ordinal)
                ||p.x> -1.282f&&p.x<.216f&&p.y>1.363f&&p.y<1.944f&&p.z>1.195f&&p.z<1.281f&&!name.StartsWith("wood 5d4332",StringComparison.Ordinal)
                // Paint tins and box, above the worktop and below the pegboard.
                ||p.x>.095f&&p.x<.916f&&p.z>.902f&&p.z<1.184f&&p.y>1.0921f&&p.y<1.366f
                ||p.x> -1.263f&&p.x<-.753f&&p.z>.728f&&p.z<1.056f&&p.y>1.0921f&&p.y<1.409f);
            At(Y*.171f);
            At(V(1.673f,0,-.242f),Y*90);
            Stock(n,true);Back();
            HangingTool(-1.142f,1.59f,HandTool.Claw,1);
            HangingTool(-.873f,1.579f,n==3?HandTool.Fork:HandTool.Trowel,-2);
            HangingTool(-.574f,1.633f,n==1?HandTool.Plier:HandTool.Club,n==3?3:-2);
            HangingTool(-.303f,1.557f,new[]{HandTool.Fork,HandTool.Fork,HandTool.Plier,HandTool.Chisel}[n],3);
            if(n==3){
                HangingTool(-.112f,1.637f,HandTool.Rule,0);
                HangingTool(.168f,1.593f,HandTool.Saw,-2);
            }
            else HangingTool(.021f,1.604f,n==1?HandTool.Club:HandTool.Chisel,-1);
            var pigment=n%2==0?slate:spruce;
            PaintTin(V(.236f,.921f,1.053f),.103f,.196f,pigment,n);
            PaintTin(V(.484f,.921f,1.014f),.119f,.247f,bone,n+2);
            PaintTin(V(.751f,.921f,1.046f),.114f,.224f,n%2==1?clay:slate,n+3);
            ToolBox(n);
            float ragX=n==1?-.942f:n==3?-.52f:.491f;
            At(V(ragX,.922f,.716f));
            Rag(.288f,.129f,.186f,n+7,Cloth("dish",n%2==0?"a79a83":"94826a"),Trim,.43f,true);
            Back();
            if(n!=1)OilCan(V(-.612f,.921f,n==3?1.143f:.939f),n);
            UnderBench(n);
            if(n==1){
                Seedling(V(-.969f,1.171f,.934f),4,.074f);
                Seedling(V(.162f,.921f,.819f),n,.073f);
                Seedling(V(.862f,.921f,.792f),n+11,.076f);
            }
            if(n==0||n==2){
                Bottle(V(-.384f,.921f,1.117f),.034f,.212f,iron,true);
                Bottle(V(-.267f,.921f,1.134f),.036f,.159f,clay,true);
            }
            // The bench was assembled with bolts and has since shed splinters and sawdust.
            for(int j=0;j<9;j++){
                float x=-1.439f+j*.306f;
                var p=V(x,.889f,.716f);
                Rod(p,p-Z*.006f,.008f,iron,6);
                Block(x,.889f,.709f,.009f,.002f,.002f,steel,Z*(22*j));
            }
            BenchDebris(n);
            Back();
        }
        void PaintTin(Vector3 p,float r,float h,Material paper,int seed)
        {
            At(p,Y*(13*seed-51));
            Turn(0,0,0,steel,21,(0,r*.947f),(.005f,r),(.012f,r),(.016f,r*.975f),
                (h-.018f,r*.975f),(h-.013f,r),(h-.006f,r),(h-.003f,r*.98f),(h-.003f,r*.901f),
                (h-.016f,r*.898f),(h-.016f,0));
            Turn(0,0,0,paper,23,(.032f,r*.992f),(h-.026f,r*.992f));
            Ring(Y*(h-.011f),r*.979f,.0047f,iron,24);
            Ring(Y*(h-.012f),r*.802f,.0039f,steel,23);
            Rod(Y*(h-.016f),Y*(h-.014f),r*.757f,paper,24);
            foreach(int k in sides){
                var a=V(k*r,h-.074f,0);
                Rod(a-X*.008f*k,a+X*.01f*k,.015f,iron,9);
            }
            Cord(t=>V((r+.01f)*Cos(PI*t),h-.074f-r*.701f*Sin(t*PI),-(r+.009f)*Sin(PI*t)),24,.0023f,steel);
            var drip=paper==bone?(seed%2==1?spruce:slate):chalk;
            for(int j=0;j<13;j++){
                float u=.203f+j*.216f+.071f*Sin(seed*5.13f+j*6.7f);
                float run=(.034f+.122f*Sq(Sin(j*8.54f+seed)))*(j%3==0?1:.445f);
                float width=.024f+.048f*Sq(Cos(j+seed));
                Grid(drip,2,6,(a,t)=>{
                    float radius=r+.0007f+.001f*Sin(PI*a);
                    float ang=u+(a-.5f)*width*(.52f+.3f*Sin(t*6)+.52f*Sq(t))+.021f*Sin(t*6+seed);
                    return Arc(ang)*radius+Y*(h-.009f-run*t);
                },width*r,run,reverse:true);
            }
            Back();
        }
        void ToolBox(int n)
        {
            At(V(-1.017f,.922f,.936f),Y*(2*n-4));
            var body=M(n==3?"853e2b":"82352c","paint",.423f,.225f);
            Cabinet(V(0,.091f,0),V(.509f,.182f,.301f),.013f,body,40);
            Cabinet(V(0,.217f,0),V(.516f,.064f,.307f),.024f,iron,40);
            Cord(t=>Loop(.522f,.31f,.016f,t)+Y*.182f,42,.005f,brass);
            Cord(t=>Loop(.514f,.307f,.016f,t)+Y*.021f,42,.006f,iron);
            if(n!=1){
                Cord(t=>Cubic(V(-.098f,.24f,0),V(-.116f,.333f,0),V(.116f,.333f,0),V(.098f,.24f,0),t),13,.011f,steel);
                Rod(V(-.057f,.305f,0),V(.057f,.305f,0),.016f,carbon);
            }
            foreach(int k in sides){
                float x=.164f*k;
                Block(x,.172f,-.156f,.046f,.083f,.009f,iron);
                Block(x,.17f,-.164f,.028f,.043f,.009f,brass);
                Rod(V(x-.021f,.198f,-.169f),V(x+.021f,.198f,-.169f),.007f,steel,8);
                for(int j=0;j<3;j++){
                    var p=V(.229f*k,.043f+j*.054f,-.152f);
                    Rod(p,p-Z*.004f,.005f,steel,6);
                }
            }
            for(int i=0;i<24;i++){
                float u=.23f*Sin(i*4.1f+n);
                Block(u,.024f+.032f*Sq(Cos(i*17f+n)),-.151f,.016f+.009f*Sin(i),.003f,.001f,i%3==0?steel:iron,Z*(i%2==0?8:-3));
            }
            Back();
        }
        void OilCan(Vector3 p,int n)
        {
            At(p,Y*(9+n*26));
            Turn(0,0,0,brass,14,(0,.058f),(.006f,.066f),(.011f,.066f),(.016f,.06f),(.093f,.049f),
                (.102f,.039f),(.106f,.022f),(.116f,.022f),(.118f,0));
            Ring(Y*.022f,.06f,.003f,iron,15);
            Cord(t=>Cubic(Y*.117f,V(-.061f,.199f,0),V(-.086f,.173f,0),V(-.115f,.171f,0),t),
                8,.007f,steel,6,t=>1-.65f*t);
            Cord(t=>V(.04f+.054f*Sin(t*PI),.058f+.036f*Cos(t*PI),0),10,.006f,brass);
            Back();
        }

        void Seedling(Vector3 p,int seed,float r)
        {
            At(p);
            Turn(0,0,0,clay,18,(0,r*.689f),(.007f,r*.694f),(.091f,r*.896f),
                (.093f,r*1.074f),(.119f,r*1.074f),(.12f,r),(.118f,r*.931f),(.097f,r*.887f));
            Rod(Y*.095f,Y*.11f,r*.908f,walnut,19);
            for(int k=0;k<4;k++){
                var dir=Arc(k*2.399f+seed);
                var root=Y*.107f+dir*.011f;
                var top=root+dir*.073f+Y*(.141f+.043f*Cos(seed*5+k*4));
                Rod(root,top,.003f,LeafGreen,5,.001f);
                for(int j=0;j<6;j++){
                    float t=.338f+j*.129f;
                    var a=Vector3.Lerp(root,top,t);
                    var target=a+Arc(j*2.39f+seed+k)*.056f+Y*.018f;
                    Leaf(a,target,.017f,.019f,.009f,j%2==0?LeafGreen:reed);
                }
            }
            Back();
        }
        void UnderBench(int n)
        {
            // The crate bodies are part of the existing finish mesh. Their lids, corner
            // hardware, buckles and the hand-forged wire grip continue here.
            foreach(float x in new[]{.584f,.041f}){
                At(V(x,.394f,1.011f));
                for(int j=-1;j<=1;j++)Block(j*.156f,.014f,0,.153f,.027f,.457f,oak);
                foreach(int s in sides){
                    Block(.199f*s,-.163f,-.267f,.024f,.318f,.008f,iron);
                    Block(.198f*s,.031f,0,.029f,.006f,.456f,iron);
                    for(int j=0;j<3;j++){
                        var p=V(.198f*s,-.045f-.125f*j,-.272f);
                        Rod(p,p-Z*.004f,.0048f,brass,6);
                    }
                }
                Block(0,-.039f,-.276f,.048f,.062f,.008f,iron);
                Cord(t=>V(.061f*Cos(t*PI),-.026f-.054f*Sin(t*PI),-.279f-.01f*Sin(t*PI)),11,.006f,steel);
                Back();
            }
        }
        void BenchDebris(int n)
        {
            var rng=new System.Random(n+67734);
            float Between(float lo,float hi)=>Lerp(lo,hi,(float)rng.NextDouble());
            int count=n==1?125:n==3?284:54;
            for(int i=0;i<count;i++){
                bool onTable=i%4==0;
                float spread=n==3?.862f:.537f;
                var center=V(n==1?.236f:-.62f,.0013f,.454f);
                float angle=Between(0,Tau);
                float scatter=Sq(Between(.09f,1));
                var p=onTable?V(Between(-1.42f,.96f),.9216f,Between(.735f,1.195f)):
                    center+V(spread*Cos(angle),0,.46f*Sin(angle))*scatter;
                var dir=Arc(i*2.39f);
                float r=Between(.004f,.012f);
                var side=Vector3.Cross(dir,Y);
                var m=n==3?i%3==0?oak:chalk:i%2==0?walnut:iron;
                Panel(p-dir*r-side*r*.244f,p+dir*r-side*r*.342f,p+dir*r*.89f+side*r*.438f+Y*.002f,p-dir*r+side*r*.239f,m);
            }
            for(int j=0;j<9;j++){
                var p=V(Between(-.135f,.253f),.924f,Between(.751f,.796f));
                var dir=Arc(j*1.552f);
                Rod(p,p+dir*.046f,.0015f,steel,5,.0007f);
                Rod(p,p+dir*.003f,.004f,iron,6);
            }
        }
    }
}
