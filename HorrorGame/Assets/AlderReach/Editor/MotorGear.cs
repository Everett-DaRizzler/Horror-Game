using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
namespace Alder
{
    sealed partial class MotorCar
    {
        void RunningGear(){
            foreach(int s in signs)foreach(int e in signs)Wheel(s,e*axle);
            if(!near)return;
            float d=lift;
            // Longitudinal rails, lower arms, coil springs, rear axle, tank, shaft and exhaust.
            foreach(int s in signs){
                B(f.black,s*.471f,.245f+d,0,.119f,.119f,4.162f,.021f);
                B(f.charcoal,s*.353f,.222f+d,.149f,.026f,.026f,2.64f,.007f);
                foreach(int e in signs){
                    float z=e*axle;
                    Line(f.charcoal,V(.351f*s,.222f+d,z+.19f),V(.731f*s,tireR-.071f,z),.061f,.044f);
                    Line(f.charcoal,V(.351f*s,.222f+d,z-.19f),V(.731f*s,tireR-.071f,z),.061f,.044f);
                    Rod(f.metal,V(.588f*s,tireR-.082f,z),V(.54f*s,tireR+.186f,z),.024f,10);
                    Pipe(f.pin,t=>V(.595f*s+.051f*Cos(t*Tau*5),tireR-.077f+.288f*t,z+.051f*Sin(t*Tau*5)),.008f,53,5);
                    B(f.black,.793f*s,.235f+d,z-arch-.013f,.231f,.263f,.026f,.011f,-6);
                }
            }
            B(f.charcoal,0,.206f+d,-.889f,.828f,.133f,.465f,.044f);
            foreach(float x in new[]{-.254f,.254f})B(f.metal,x,.137f+d,-.889f,.045f,.015f,.456f,.006f);
            R(f.black,-.759f,tireR,-axle,.759f,tireR,-axle,.069f,14);
            Rod(f.charcoal,V(-.113f,tireR-.039f,-axle),V(.113f,tireR-.039f,-axle),.122f,18);
            Rod(f.pin,V(0,.222f+d,1.044f),V(0,tireR-.038f,-axle+.055f),.042f,12);
            B(f.charcoal,0,.228f+d,1.219f,.593f,.174f,.669f,.056f);
            Pipe(f.brake,t=>V(.323f+.242f*Ease(.25f,.55f,t),.184f+d+.166f*Bell((t-.724f)/.107f),1.019f-3.217f*t),.028f,35,9);
            B(f.metal,.579f,.202f+d,-1.91f,.23f,.139f,.496f,.06f);
            Rod(f.steel,V(.579f,.201f+d,-2.069f),V(.579f,.204f+d,-2.359f),.044f,20);
            Rod(f.black,V(.579f,.204f+d,-2.358f),V(.579f,.204f+d,-2.362f),.037f,20);
            Rim(f.metal,V(.579f,.204f+d,-2.362f),X,Y,.041f,.0035f,21);
        }
        void Wheel(int s,float z){
            float r=tireR,scale=r/.329f;
            Vector3 P(float x,float radius,float angle)=>V(x*s,Max(.0014f,r+radius*Cos(angle)),z+radius*Sin(angle));
            int n=near?56:22;
            float[] ends=near?new[]{.696f,.682f,.682f,.688f,.704f,.718f,.727f,.742f,.748f,.768f,.773f,.797f,.803f,.826f,.831f,.849f,.854f,.881f,.897f,.908f,.913f,.911f,.905f,.892f,.882f}
                :new[]{.7f,.692f,.721f,.877f,.908f,.898f,.875f};
            float[] section=near?new[]{.179f,.238f,.276f,.302f,.319f,.325f,.328f,.328f,.319f,.319f,.328f,.328f,.32f,.32f,.328f,.328f,.319f,.324f,.311f,.298f,.274f,.24f,.218f,.195f,.183f}
                :new[]{.18f,.283f,.329f,.329f,.283f,.225f,.18f};
            Grid(f.tyre,n,ends.Length-1,(u,v)=>{
                int j=RoundToInt(v*(section.Length-1));
                return P(ends[j],section[j]*scale,u*Tau);
            },s<0,true,6.1f,1.79f);
            Rod(f.metal,P(.692f,0,0),P(.882f,0,0),.201f*scale,near?40:17);
            Rod(f.black,P(.882f,0,0),P(.898f,0,0),.182f*scale,near?40:17);
            Rod(f.alloy,P(.898f,0,0),P(.921f,0,0),.171f*scale,near?40:17,.126f*scale);
            Rod(f.alloy,P(.919f,0,0),P(.931f,0,0),.078f*scale,near?30:12,.071f*scale);
            if(!near)return;
            // Raised diagonal blocks across a grooved, lightly flattened contact patch.
            for(int i=0;i<44;i++)for(int k=0;k<4;k++){
                float a=(i+.19f*(k%2))*Tau/44,x=.725f+.047f*k;
                float phase=(k>1?1:-1)*.014f;
                Vector3 T(float u,float v,float h){
                    float da=(v-.5f)*.114f+phase*(u-.5f)*1.7f;
                    return P(x+(u-.5f)*.041f,(.3275f+h-.0045f*Abs(k-1.5f))*scale,a+da);
                }
                Quad(f.tyre,T(0,0,.008f),T(1,0,.008f),T(1,1,.008f),T(0,1,.008f));
                foreach(float t in new[]{0f,1f}){
                    Quad(f.rubber,T(t,0,.001f),T(t,1,.001f),T(t,1,.008f),T(t,0,.008f));
                    Quad(f.tyre,T(0,t,.001f),T(0,t,.008f),T(1,t,.008f),T(1,t,.001f));
                }
            }
            foreach(float rad in new[]{.223f,.232f,.271f,.279f})
                Rim(f.rubber,P(.911f,0,0),Y,Z,rad*scale,.002f,50,4);
            Rim(f.alloy,P(.903f,0,0),Y,Z,.193f*scale,.009f,48);
            Rim(f.steel,P(.909f,0,0),Y,Z,.184f*scale,.0044f,48);
            Rim(f.alloy,P(.915f,0,0),Y,Z,.174f*scale,.0047f,48);
            Rim(f.steel,P(.925f,0,0),Y,Z,.112f*scale,.0058f,38);
            Rod(f.black,P(.931f,0,0),P(.934f,0,0),.053f*scale,21);
            Rod(f.metal,P(.934f,0,0),P(.939f,0,0),.032f*scale,18);
            for(int i=0;i<15;i++){
                float a=i*Tau/15;
                var q=P(.919f,.149f*scale,a);
                Rod(f.black,q-X*s*.009f,q,.0193f*scale,10);
                Rim(f.metal,q,Y,Z,.0196f*scale,.0025f,10,4);
                if(i%3!=0)continue;
                Rod(f.black,P(.918f,.095f*scale,a),P(.926f,.095f*scale,a),.0187f,10);
                Rod(f.steel,P(.926f,.095f*scale,a),P(.941f,.095f*scale,a),.0127f,6);
                Rod(f.pin,P(.941f,.095f*scale,a),P(.944f,.095f*scale,a),.0083f,6);
            }
            for(int q=0;q<2;q++){
                string letters=q==0?"NORTHLINE  M + S":"205 / 65  R 15";
                for(int i=0;i<letters.Length;i++){
                    float a=(i-.5f*(letters.Length-1))*.085f*(-s)+q*PI;
                    var up=Y*Cos(a)+Z*Sin(a);
                    var right=Y*Sin(a)-Z*Cos(a);
                    Label(f.darkLetters,letters[i].ToString(),P(.915f,.252f*scale,a),right*s,up,.021f*scale);
                }
            }
            Rod(f.black,P(.903f,.168f,.375f),P(.934f,.174f,.375f),.006f,8);
        }
    }
}
