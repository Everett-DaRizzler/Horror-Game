using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
namespace Alder
{
    sealed partial class MotorFinish
    {
        public Material rust,oldRust,dust,chip;
        void Rain(){
            rust=M("985033","plain",.341f,.08f);oldRust=M("623728","plain",.253f,.046f);
            dust=M("806a50","plain",.297f,.12f);chip=M("999387","plain",.428f,.35f);
            // Surface tension gives large beads an asymmetric vertical tail. Different cell sizes
            // keep the film fine between the coalesced drops. The height derivative wraps at seams.
            const int N=512;
            var h=new float[N*N];
            for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                float H(int cell,float amount,int seed){
                    int i=x/cell,j=y/cell;
                    float fill=Noise(i,j,seed);
                    if(fill<.41f)return 0;
                    float radius=cell*(.053f+.14f*Noise(i,j,seed+3));
                    float dx=(x%cell-cell*(.237f+.506f*Noise(i,j,seed+1)))/radius;
                    float dy=(y%cell-cell*(.3f+.372f*Noise(i,j,seed+2)))/radius;
                    float v=1-dx*dx-dy*dy*(dy>0?.54f:.92f);
                    return amount*Max(0,v)*(.41f+.59f*fill);
                }
                float u=(float)x/N,v=(float)y/N;
                float px=u*48+.156f*Sin(2*PI*v*3+u*PI*16)+.083f*Sin(2*PI*(v*5+u*16));
                float streak=Pow(Abs(Cos(px*PI)),22)*Pow(Noise(RoundToInt(px)%48,5,661),3);
                h[x+y*N]=H(8,.31f,157)+H(16,.72f,193)+H(32,1.09f,231)+.202f*streak;
            }
            Texture2D drops=Map("droplets and runnels",N,true,(x,y)=>{
                float dx=h[((x+N-1)%N)+y*N]-h[((x+1)%N)+y*N];
                float dy=h[x+((y+N-1)%N)*N]-h[x+((y+1)%N)*N];
                var v=V(dx,dy,.501f).normalized;
                return new Color32(Byte(.5f+.5f*v.x),Byte(.5f+.5f*v.y),Byte(.5f+.5f*v.z),255);
            });
            void Wet(Material m,float scale){
                m.SetTexture("_NormalMap",drops);m.SetFloat("_NormalScale",scale);HDMaterial.ValidateMaterial(m);
            }
            Wet(glass,.98f);Wet(body,.28f);Wet(lens,.24f);Wet(mirror,.58f);
        }
    }
    sealed partial class MotorCar
    {
        void Oxidation(){
            var random=new System.Random(6357+1107*type);
            float Rng(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
            foreach(int s in signs){
                void Patch(float z,float h,float w,float dy,float scale,Material tone,int seg){
                    float phase=Rng(-4,7);
                    Grid(tone,seg,1,(u,v)=>{
                        float a=(u-.5f)*2;
                        float rough=.63f+.177f*Sin(phase+17*u)+.136f*Sin(31*u-phase)+.137f*Sin(u*42);
                        float y=h+dy*((v-.5f)*rough*SqrtSafe(1-a*a)+.058f*Sin(phase+7*u));
                        return SidePanel(s,z+w*a,y,scale);
                    },s>0);
                }
                // A failing rocker seam, oxide blooms and isolated chips at arch returns.
                for(int i=0;i<(sedan?13:33);i++){
                    float z=Rng(-.93f,.93f),y=sill+Rng(.043f,.082f),w=Rng(.024f,.11f);
                    Patch(z,y,w,Rng(.043f,.091f),.0032f,f.oldRust,12);
                    Patch(z+.002f,y+.009f,.78f*w,Rng(.026f,.053f),.0041f,f.rust,9);
                    for(int k=0;k<4;k++)Patch(z+Rng(-w,w),y+Rng(.007f,.058f),Rng(.0016f,.007f),Rng(.004f,.014f),.005f,k==3?f.chip:f.oldRust,4);
                }
                foreach(int e in signs)for(int i=0;i<10;i++){
                    float z=e*Rng(1.89f,2.128f);
                    Patch(z,sill+.069f,Rng(.013f,.061f),Rng(.011f,.104f),.0042f,i%3==0?f.rust:f.oldRust,8);
                    Patch(z+.002f,sill+.124f,.0038f,Rng(.045f,.138f),.0052f,i%2==0?f.rust:f.dust,5);
                }
                foreach(int e in signs){
                    for(int j=0;j<14;j++){
                        float a=Rng(.045f,PI-.045f);
                        float z=e*axle+(arch+.049f)*Cos(a),y=tireR+(arch+.049f)*Sin(a);
                        Patch(z,y,Rng(.003f,.016f),Rng(.005f,.021f),.004f,j%3==0?f.rust:f.oldRust,6);
                    }
                }
                for(int i=0;i<149;i++){
                    float z=Rng(-2.163f,2.163f);
                    float h=Rng(Low(z)+.05f,Waist(z)-.038f);
                    Patch(z,h,Rng(.0014f,.0043f),Rng(.003f,.009f),.0028f,i%3==0?f.chip:i%3==1?f.dust:f.oldRust,4);
                    if(i%5==0&&h>Low(z)+.123f){
                        float drop=Rng(.025f,.108f);
                        Patch(z,h-drop*.5f,.0029f,drop,.0021f,f.rust,5);
                    }
                }
            }
        }
    }
}
