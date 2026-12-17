using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        // Tools hang around the same two pegs. Drill the noses into the board,
        // leaving a clear space behind the blade instead of painting silhouettes.
        enum HandTool { Claw, Club, Trowel, Plier, Fork, Chisel, Saw, Rule }
        void HangingTool(float x,float y,HandTool kind,float tilt)
        {
            At(V(x,y,1.214f),Z*tilt);
            foreach(int k in sides){
                var a=V(.031f*k,0,.067f);
                Cord(t=>Cubic(a,a-Z*.08f,a-Z*.118f,a-Z*.122f+Y*.033f,t),7,.005f,steel);
            }
            switch(kind){
                case HandTool.Claw:
                case HandTool.Club:
                    bool claw=kind==HandTool.Claw;
                    Turn(0,-.338f,0,claw?oak:walnut,13,(0,.018f),(.004f,.021f),(.023f,.021f),(.09f,.019f),
                        (.158f,.017f),(.203f,.014f),(.259f,.016f),(.321f,.018f),(.392f,.017f),(.392f,0));
                    Ring(-Y*.303f,.019f,.0018f,iron,13);
                    Cabinet(V(0,.032f,0),V(claw?.081f:.182f,.068f,.054f),.009f,iron,24);
                    if(claw){
                        Rod(V(-.034f,.032f,0),V(-.078f,.032f,0),.021f,iron,10,.015f);
                        Rod(V(-.071f,.032f,0),V(-.109f,.032f,0),.015f,iron,10,.027f);
                        Rod(V(-.11f,.032f,0),V(-.114f,.032f,0),.027f,steel);
                        foreach(int k in sides){
                            var a=V(.019f,.042f,.01f*k);
                            var b=V(.12f,.002f,.017f*k);
                            Cord(t=>Cubic(a,V(.08f,.052f,.012f*k),V(.086f,.032f,.012f*k),b,t),
                                9,.014f,iron,6,t=>1-.7f*t);
                        }
                    }else foreach(int k in sides)Block(.09f*k,.031f,0,.005f,.052f,.042f,steel);
                    Rod(V(0,.032f,-.029f),V(0,.032f,-.033f),.01f,steel,8);
                    break;
                case HandTool.Trowel:
                case HandTool.Fork:
                    bool spade=kind==HandTool.Trowel;
                    Turn(0,-.29f,0,spade?clay:oak,14,(0,.001f),(.006f,.016f),(.019f,.021f),
                        (.068f,.019f),(.123f,.016f),(.172f,.021f),(.215f,.017f),(.216f,0));
                    Rod(-Y*.092f,-Y*.06f,.018f,steel);
                    Rod(-Y*.081f,Y*.052f,.009f,iron,9);
                    if(spade){
                        Vector3 Blade(float u,float v){
                            float a=u*2-1;
                            float w=.061f*(.481f+.549f*Sin(v*PI))*(1-Ease(.619f,1,v)*.92f);
                            return V(a*w,.006f+.172f*v+.023f*Abs(a)*(1-v),-.013f+.022f*a*a);
                        }
                        Grid(steel,10,12,Blade,.126f,.182f,reverse:true);
                        Cord(t=>Blade(.5f,t),11,.004f,iron,5,t=>1-.71f*t);
                        foreach(int s in sides)Cord(t=>Blade(s==1?1:0,t),12,.002f,steel);
                    }
                    else{
                        Block(0,.017f,0,.112f,.031f,.019f,iron);
                        for(int j=-1;j<=1;j++)
                            Cord(t=>V(.048f*j,.02f+.124f*t,-.032f*t*t),6,.007f,iron,6,t=>1-.72f*t);
                    }
                    break;
                case HandTool.Plier:
                    foreach(int k in sides){
                        Vector3 Limb(float t)=>Cubic(V(k*.061f,-.236f,-.009f*k),V(k*.059f,-.097f,-.009f*k),
                            V(k*.011f,-.051f,-.009f*k),V(0,.011f,-.009f*k),t);
                        Cord(Limb,11,.012f,iron,6);
                        Cord(t=>Limb(t*.676f),8,.016f,clay,7);
                        Rod(V(0,.01f,-.009f*k),V(-.029f*k,.041f,0),.018f,iron,7);
                        Rod(V(-.029f*k,.041f,0),V(-.009f*k,.109f,0),.017f,steel,7,.008f);
                    }
                    Rod(V(0,.011f,-.031f),V(0,.011f,.028f),.022f,iron,13);
                    Rod(V(0,.011f,-.033f),V(0,.011f,-.031f),.01f,brass,11);
                    break;
                case HandTool.Chisel:
                    Turn(0,-.294f,0,walnut,12,(0,0),(.004f,.016f),(.007f,.019f),(.046f,.018f),(.12f,.016f),(.146f,.014f));
                    Rod(-Y*.161f,-Y*.138f,.017f,brass);
                    Rod(-Y*.144f,Y*.021f,.009f,steel,8);
                    Block(0,.055f,0,.055f,.112f,.016f,steel);
                    Block(0,.113f,-.002f,.055f,.009f,.012f,bone,X*34);
                    break;
                case HandTool.Rule:
                    Block(0,-.121f,0,.047f,.461f,.009f,steel);
                    Block(.094f,.081f,0,.214f,.038f,.021f,oak);
                    for(int j=0;j<32;j++)
                        Block(-.014f,-.332f+j*.012f,-.005f,j%5==0?.021f:.012f,.002f,.002f,iron);
                    break;
                case HandTool.Saw:
                    // The saw hangs from the opening in its beech handle.
                    At(V(0,.033f,0),Z*-17);
                    Panel(V(-.06f,-.011f,0),V(.083f,-.005f,0),V(.027f,-.439f,0),V(-.019f,-.438f,0),steel);
                    for(int j=0;j<26;j++){
                        float v=(j+.5f)/26;
                        Block(Lerp(-.06f,-.019f,v),Lerp(-.011f,-.438f,v),0,.009f,.011f,.004f,iron,Z*39);
                    }
                    Block(.015f,-.013f,0,.179f,.045f,.036f,oak,Z*3);
                    Block(.002f,.108f,0,.144f,.035f,.036f,oak,Z*-6);
                    foreach(int s in sides){
                        Block(.006f+.063f*s,.047f,0,.033f,.148f,.039f,oak,Z*9);
                        var p=V(.013f+.053f*s,-.015f,-.024f);
                        Rod(p,p+Z*.048f,.008f,brass,8);
                    }
                    Back();break;
            }
            Back();
        }
    }
}
