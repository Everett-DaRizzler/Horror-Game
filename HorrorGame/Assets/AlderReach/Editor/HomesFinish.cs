using System;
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
            static byte Byte(float v)=>(byte)Clamp(RoundToInt(v*255),0,255);
            static Texture2D Map(string name,int width,int height,bool linear,Color32[] pixels)
            {
                var t=new Texture2D(width,height,TextureFormat.RGBA32,true,linear){
                    name="Residential • "+name,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat,anisoLevel=8};
                t.SetPixels32(pixels);t.Apply(true,true);Save(t);return t;
            }
            static Texture2D Normals(string name,int w,int h,float[] field,float amount)
            {
                var pix=new Color32[w*h];
                for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                    float dx=(field[(i+w-1)%w+j*w]-field[(i+1)%w+j*w])*amount;
                    float dy=(field[i+((j+h-1)%h)*w]-field[i+((j+1)%h)*w])*amount;
                    var v=V(dx,dy,1).normalized;
                    pix[i+j*w]=new Color32(Byte(.5f+.5f*v.x),Byte(.5f+.5f*v.y),Byte(.5f+.5f*v.z),255);
                }
                return Map(name,w,h,true,pix);
            }

            // Four different 19 cm clapboard courses per repeat. The lower edge retains
            // a trace of rain, the upper rabbet occludes light and collects mildew.
            Material[] Clapboard()
            {
                const int w=768,h=256;
                var col=new Color32[w*h];var mask=new Color32[w*h];var field=new float[w*h];
                for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                    int k=i+w*j;
                    float x=i/(float)w,y=j/(float)h;
                    float u=x*2*PI,t=Repeat(4*y,1);
                    float grit=Rand(i+374,j+19)-.5f;
                    float wave=Cos(u*2+.08f*j)+.59f*Sin(4*u+.07f*j);
                    float grain=PerlinNoise(21+.026f*i,39+.604f*j+.451f*wave);
                    float pores=PerlinNoise(51.3f+.133f*i,9.3f+.167f*j);
                    float wash=PerlinNoise(7.49f+.041f*i,5.8f+.020f*j);
                    float edge=Pow(1-t,8)+Pow(t,9);
                    float scab=SmoothStep(0,1,InverseLerp(.75f,.831f,pores*.63f+wash*.35f+grit*.091f+edge*.139f));
                    float patina=Pow(PerlinNoise(22.3f+.081f*i,7.9f+.005f*j),3.5f);
                    float dirt=.12f*patina+.068f*edge+.07f*(wash-.54f);
                    float crack=Clamp01((.199f-grain)*5.12f)*(.18f+Pow(wash,2));
                    float v=.914f-.402f*scab-dirt+grit*.049f+.088f*(grain-.615f)-crack*.37f;
                    v*=1-.151f*Pow(t,11);
                    col[k]=new Color32(Byte(v),Byte(v-.071f*scab),Byte(v-.163f*scab-.041f*patina),255);
                    mask[k]=new Color32(0,Byte(.994f-.155f*edge-.27f*scab),255,Byte(.47f+.36f*patina+.16f*Pow(1-t,7)-.19f*scab+grit*.067f));
                    field[k]=.116f*grain+.055f*grit-.19f*scab-.083f*crack;
                }
                var baseMap=Map("alkyd • chalk and flaking paint",w,h,false,col);
                var texMask=Map("alkyd • water retained in the lap",w,h,true,mask);
                var normal=Normals("alkyd • paint ridges and grain",w,h,field,.997f);
                string[] paints={"aab1a7","7d9489","98a4a2","c2b99e","b0a793","81929b","a9a594","9c8e7b","a8aa96"};
                var palette=new Material[paints.Length];int index=0;
                foreach(string hex in paints){
                    var m=new Material(body){name="Residential • aged clapboard "+hex};
                    m.SetTexture("_BaseColorMap",baseMap);m.SetColor("_BaseColor",C(hex));
                    m.SetTexture("_NormalMap",normal);m.SetTexture("_MaskMap",texMask);
                    m.SetFloat("_SmoothnessRemapMin",.284f);m.SetFloat("_SmoothnessRemapMax",.79f);
                    m.SetFloat("_NormalScale",.86f);HDMaterial.ValidateMaterial(m);Save(m);palette[index++]=m;
                }
                return palette;
            }
            Material RainGlass()
            {
                const int n=512;
                var relief=new float[n*n];
                var rgba=new Color32[n*n];
                for(int i=0;i<2340;i++){
                    int px=(int)(Rand(79,i)*n),py=(int)(Rand(301,i)*n);
                    float rx=.8f+Pow(Rand(i+81,91),3)*2.38f;
                    float ry=rx*(1.02f+.73f*Rand(i,25));
                    int tail=i%13==0?11+(int)(Rand(i,634)*98):0;
                    for(int y=-(int)ry-1;y<=(int)ry+1+tail;y++)
                    for(int x=-(int)rx-2;x<=(int)rx+2;x++){
                        int idx=(py+y+n)%n*n+(px+x+n)%n;
                        float d=1-x*x/(rx*rx)-y*y/(ry*ry);
                        float bead=d>0?Sqrt(d):0;
                        if(tail>0&&y>0){
                            float wander=.789f*Sin(y*.13f+px);
                            bead=Max(bead,.48f*Clamp01(1-Abs(x-wander)/(.57f+.2f*rx))*(1-y/(tail+ry+2)));
                        }
                        relief[idx]=Max(relief[idx],bead);
                    }
                }
                for(int i=0;i<rgba.Length;i++)rgba[i]=new Color32(216,225,232,Byte(.44f+.32f*relief[i]+.10f*Rand(i%n,145)));
                var m=new Material(Shader.Find("HDRP/Lit")){name="Residential • storm sash and running droplets",enableInstancing=true,renderQueue=(int)RenderQueue.Transparent};
                m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_DoubleSidedNormalMode",1);
                m.SetFloat("_SurfaceType",1);m.SetFloat("_BlendMode",0);
                m.SetFloat("_EnableBlendModePreserveSpecularLighting",1);
                m.SetFloat("_TransparentZWrite",0);m.SetFloat("_Smoothness",.97f);
                m.SetFloat("_NormalScale",.57f);m.SetColor("_BaseColor",new Color(.38f,.48f,.49f,.34f));
                m.SetTexture("_NormalMap",Normals("rain beads • refraction normal",n,n,relief,.907f));
                m.SetTexture("_BaseColorMap",Map("rain beads • silver trails",n,n,false,rgba));
                HDMaterial.ValidateMaterial(m);Save(m);return m;
            }
        }
    }
}