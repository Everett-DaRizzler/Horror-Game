using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        static Texture2D Map(string name,int n,Color32[] pixels,bool linear=false)
        {
            var map=new Texture2D(n,n,TextureFormat.RGBA32,true,linear){
                name="Alder Market • "+name,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=6
            };
            map.SetPixels32(pixels);
            map.Apply(true,false);
            Save(map);
            return map;
        }
        static byte Byte(float f)=>(byte)Clamp(RoundToInt(255*f),0,255);
        // Height field, trails and the darker meniscus at the base of each drop all share
        // one random seed. Periodic addressing lets tracks cross a UV boundary cleanly.
        Material RainGlass()
        {
            const int n=1024;
            var height=new float[n*n];
            var film=new float[n*n];
            var rng=new System.Random(198243);
            float Rand()=>(float)rng.NextDouble();
            int Ix(int x,int y)=>(x&(n-1))+n*(y&(n-1));
            void Dot(float x,float y,float rx,float ry,float a)
            {
                for(int v=FloorToInt(y-ry);v<=CeilToInt(y+ry);v++)
                for(int u=FloorToInt(x-rx);u<=CeilToInt(x+rx);u++){
                    float b=(v-y)/ry,c=(u-x)/rx;
                    float f=1-c*c*(1+b*.44f)-b*b;
                    if(f<=0)continue;
                    int idx=Ix(u,v);
                    height[idx]=Max(height[idx],Sqrt(f)*a);
                    film[idx]=Max(film[idx],a*(.38f+.47f*Abs(b)+.16f*(1-f)));
                }
            }
            for(int k=0;k<5900;k++){
                float x=Rand()*n,y=Rand()*n;
                float radius=Pow(Rand(),4)*3.04f+.68f;
                bool running=k<139;
                if(running){
                    int steps=10+(int)(Rand()*126);
                    float bend=Rand()*6;
                    for(int a=1;a<steps;a++){
                        float t=a/(float)steps;
                        float xx=x+Sin(a*.063f+bend)*2-Sin(bend)*2+.73f*Sin(.213f*a);
                        if(Rand()<.032f)Dot(xx,y+a,1.65f,2.8f,.57f);
                        Dot(xx,y+a,(1.55f-t*.75f)*(.87f+Rand()*.33f),1.41f,.34f-.14f*t);
                    }
                    radius=2.5f+Rand()*1.7f;
                }
                Dot(x,y,radius,radius*(1+Rand()*(running?1.4f:.65f)),.59f+Rand()*.41f);
            }
            var tint=new Color32[n*n];
            var normals=new Color32[n*n];
            for(int y=0;y<n;y++) for(int x=0;x<n;x++){
                int k=Ix(x,y);
                float dx=(height[Ix(x-1,y)]-height[Ix(x+1,y)])*.62f;
                float dy=(height[Ix(x,y-1)]-height[Ix(x,y+1)])*.67f;
                float v=.55f+dy*.62f+dx*.23f-.13f*film[k];
                tint[k]=new Color32(Byte(v*.88f),Byte(v*.955f),Byte(v),Byte(.004f+film[k]*.68f));
                normals[k]=new Color32(Byte(.5f+.5f*dx),Byte(.5f+.5f*dy),Byte(.5f+.5f*Sqrt(Max(.001f,1-dx*dx-dy*dy))),255);
            }
            var m=new Material(Glass("ffffff",.67f)){name="Shop glass • wind driven tracks and beads"};
            m.SetTexture("_BaseColorMap",Map("rain beads",n,tint));
            m.SetTexture("_NormalMap",Map("rain lens normals",n,normals,true));
            m.SetFloat("_NormalScale",1.2f);
            m.SetFloat("_Smoothness",.935f);
            m.SetFloat("_EnableBlendModePreserveSpecularLighting",0);
            m.SetFloat("_TransparentSortPriority",2);
            HDMaterial.ValidateMaterial(m);
            Save(m);
            return m;
        }
        void Pane(float x,float y,float z,float w,float h,float yaw,float offset)
        {
            Push(V(x,y,z),V(0,yaw,0));
            Panel(V(-w/2,-h/2,0),V(w/2,-h/2,0),V(w/2,h/2,0),V(-w/2,h/2,0),
                runoff,offset,.58f*offset,w*.627f,h*.627f);
            Pop();
        }
        Material Siding()
        {
            // A 2.9 m length of reclaimed pine. Boards are sampled independently to avoid
            // repeating dirt and repairs. The existing scanned wood supplies relief and gloss.
            const int n=1024;
            var albedo=new Color32[n*n];
            var rng=new System.Random(75017);
            float Noise(float a,float b)=>Mathf.PerlinNoise(a+35.303f,b+2.43f);
            for(int x=0;x<n;x++){
                float s=x/(float)n;
                float streak=Noise(123*s,8.6f), variation=Noise(16*s,.2f),grain=Noise(234*s,7.31f);
                int bottom=28+(int)(42*streak);
                for(int y=0;y<n;y++){
                    float t=y/(float)n;
                    float rain=Noise(164*s,2.3f*t);
                    float spot=Noise(78*s,66*t);
                    float soft=Noise(8*s,9*t);
                    float high=Noise(340*s+Sin(19*t)*.4f,12*t);
                    float drip=Sat((streak+.29f*rain-.81f)*4)*Sat((t+.3f*variation-.54f)*3.6f);
                    float wear=Sat((spot*.7f+soft*.3f-.688f)*8);
                    float edge=Sat((y-bottom)/143f);
                    float dirt=1-(1-edge)*(.137f+.26f*rain+.178f*spot);
                    float intensity=(.83f+.2f*grain+.17f*(high-.5f)+.105f*(soft-.5f)+.065f*variation
                        -.19f*drip-.23f*wear+.085f*((float)rng.NextDouble()-.5f))*dirt;
                    float chip=Sat((.172f-high*.44f-rain*.10f+wear*.036f)*10);
                    albedo[x+y*n]=new Color32(Byte(intensity*(.716f-chip*.31f)),Byte(intensity*(.673f-chip*.36f)),Byte(intensity*(.573f-chip*.37f)),255);
                }
            }
            var m=new Material(M("f7efdc","wood",.49f)){name="Whitewash • exposed timber, runnels and wet lower boards"};
            m.SetTexture("_BaseColorMap",Map("washed closeboards",n,albedo));
            m.SetColor("_BaseColor",Color.white);
            m.SetFloat("_NormalScale",.32f);
            HDMaterial.ValidateMaterial(m);
            Save(m);
            return m;
        }
        // Battens proud of the surface cast real shadows. Each board meets the sill.
        void Closeboards(float w,float h,float sill,float face,float pitch=.178f)
        {
            int count=CeilToInt(w/pitch);
            float step=w/count;
            B(0,sill+h/2,face+.012f,w,h,.02f,moulding);
            for(int k=0;k<count;k++){
                float x=-w/2+step*k+.0015f;
                float z=face-F(.001f,.009f);
                float width=step-.003f;
                Panel(V(x,sill,z),V(x+width,sill,z),V(x+width,sill+h,z),V(x,sill+h,z),
                    whitewash,F(.002f,.92f),.003f,width*.45f,.99f);
                if(k%3==1)B(x-.001f,sill+h*.5f,z-.003f,.027f,h,.018f,putty);
                else B(x-.001f,sill+h*.5f,z+.001f,.004f,h,.007f,umber);
                foreach(float y in new[]{sill+.175f,sill+h-.128f}){
                    Stud(x+width*.17f,y,z,iron,.0045f);
                    if(k%4==0)Tri(V(x+.024f,y,z-.001f),V(x+.032f,y,z-.001f),V(x+.029f,y-F(.034f,.127f),z-.001f),patina);
                }
            }
        }
    }
}
