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
            void EquipWorkshop(Transform t,int n)
            {
                var previous=Kit.parent;
                Kit.parent=t;
                AccessBuilder.Door((103+2*n)+" Cedar Avenue shed",V(-.21f,.171f,-1.45f),1.185f,2.013f,0,false,n%2==1?0:1);
                Pad(t,0,.016f,0,3.908f,.311f,3.114f);
                Pad(t,0,1.193f,1.428f,3.742f,2.181f,.106f);
                Pad(t,0,2.358f,0,3.712f,.131f,2.916f);
                Pad(t,-1.341f,1.177f,-1.414f,1.046f,2.09f,.136f);
                Pad(t,1.132f,1.177f,-1.414f,1.465f,2.09f,.136f);
                Pad(t,-.21f,2.256f,-1.414f,1.23f,.148f,.136f);
                foreach(int s in new[]{-1,1})Pad(t,s*1.821f,1.211f,0,.108f,2.225f,2.932f);
                Pad(t,-.213f,.632f,1.019f,2.548f,.922f,.607f);
                Pad(t,1.445f,.812f,-.242f,.518f,1.283f,1.26f);
                Kit.parent=previous;
            }
            void Workshop(int kind,int lod)
            {
                Push(V(0,.171f,0));
                LowTable(-.213f,1.019f,2.548f,.921f,.607f,wood,lod==0);
                B(-.227f,1.449f,1.305f,2.413f,.824f,.058f,frame);
                Push(V(1.673f,0,-.242f),V(0,90,0));Rack(lod);Pop();
                if(lod==0){
                    for(int k=0;k<5;k++){
                        float x=-1.111f+k*.296f;
                        B(x,1.433f,1.258f,.034f,.39f,.037f,k%2==0?cedar:book,V(0,0,4*Sin(k)));
                        if(k%2==0)B(x,1.619f,1.248f,.159f,.056f,.073f,iron);
                        else Cone(V(x,1.604f,1.251f),V(x,1.744f,1.251f),.048f,.012f,zinc,7);
                    }
                    for(int k=0;k<3;k++){
                        float x=.236f+k*.26f;
                        R(x,.921f,1.045f,x,1.169f,1.045f,.112f,k==kind?rust:zinc,18);
                        R(x,1.164f,1.045f,x,1.182f,1.045f,.116f,iron,18);
                        R(x,.966f,1.045f,x,1.116f,1.045f,.114f,k==kind?glaze:paper,18);
                    }
                    B(-1.012f,1.021f,.891f,.431f,.184f,.263f,book);
                    B(-1.012f,1.122f,.891f,.446f,.043f,.281f,iron);
                    R(-1.122f,1.194f,.891f,-.904f,1.194f,.891f,.016f,ebony);
                    foreach(int j in new[]{-1,1})R(-1.012f+j*.108f,1.129f,.891f,-1.012f+j*.108f,1.192f,.891f,.011f,zinc);
                    for(int k=0;k<3;k++){
                        float z=-.953f+k*.36f;
                        R(-1.631f,.033f,z,-1.715f,1.747f,z,.023f,cedar);
                        if(k==2)B(-1.649f,.117f,z,.041f,.232f,.204f,zinc);
                        else{
                            B(-1.631f,.131f,z,.051f,.079f,.301f,iron);
                            for(int j=-3;j<=3;j++)R(-1.631f,.134f,z+.044f*j,-1.626f,.013f,z+.044f*j,.007f,iron,5);
                        }
                    }
                }
                Pop();
            }
        }
    }
}
