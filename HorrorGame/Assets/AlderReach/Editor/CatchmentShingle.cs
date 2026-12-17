using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;

namespace Alder
{
    public static partial class BanksBuilder
    {
        // Pebbles smaller than the geometric wash are resolved in millimetres.
        // Individual grains have a shared height, pigment, occlusion and wetness
        // field. Periodic rasterization keeps every map seamless at the UV wrap.
        sealed class Gravel
        {
            const int W=1024;
            readonly float[] h=new float[W*W];
            readonly Color32[] dye=new Color32[W*W],mask=new Color32[W*W],bump=new Color32[W*W];
            readonly Random rng=new Random(393577);
            static int I(int x,int y)=>((y&(W-1))*W)+(x&(W-1));
            float F(float low,float high)=>R(rng,low,high);
            static byte Byte(float x)=>(byte)Clamp(RoundToInt(x),0,255);

            float Per(float x,float z,float repeat)
            {
                float a=SmoothStep(0,1,x),b=SmoothStep(0,1,z);
                x*=repeat;z*=repeat;
                return Lerp(Lerp(N(x,z),N(x-repeat,z),a),Lerp(N(x,z-repeat),N(x-repeat,z-repeat),a),b);
            }

            void Silt()
            {
                for(int j=0;j<W;j++)for(int i=0;i<W;i++)
                {
                    int k=I(i,j);
                    float x=i/(float)W,y=j/(float)W;
                    float s=Per(x,y,6), b=Per(x,y,37);
                    float f=F(-1,1),p=F(-1,1);
                    float l=51+s*11+b*7+f*9;
                    dye[k]=new Color32(Byte(l+8+p*3),Byte(l+1+s*6),Byte(l-3-p*2),255);
                    h[k]=.11f*f+.35f*s+.21f*b;
                    mask[k]=new Color32(0,Byte(181+p*27),0,Byte(198+b*23+s*22-f*13));
                }
            }

            void Stone(int id,float r)
            {
                float x=F(0,W),z=F(0,W),ratio=F(.37f,.95f),angle=F(-PI,PI);
                if(id%4>0)angle*=.44f;
                float cs=Cos(angle),sn=Sin(angle),pitch=F(-.23f,.21f);
                float shear=F(-.29f,.31f),facet=F(-.23f,.065f);
                float skew=F(.65f,1.4f);
                float shape=F(.01f,.61f),shale=F(-.25f,.34f);
                float v=F(0,1),tone=F(.79f,1.09f);
                bool flint=r>3.5f&&F(0,1)<.19f;
                float red,green,blue;
                if(v<.29f){red=75;green=73;blue=69;}
                else if(v<.52f){red=109;green=107;blue=99;}
                else if(v<.67f){red=90;green=73;blue=58;}
                else if(v<.83f){red=68;green=76;blue=83;}
                else if(v<.94f){red=137;green=121;blue=97;}
                else {red=159;green=158;blue=154;}
                int reach=CeilToInt(r*1.34f+1.2f);
                for(int j=FloorToInt(z)-reach;j<=FloorToInt(z)+reach;j++)
                for(int i=FloorToInt(x)-reach;i<=FloorToInt(x)+reach;i++)
                {
                    float u=((i-x)*cs+(j-z)*sn)/r;
                    float w=(-(i-x)*sn+(j-z)*cs)/(r*ratio)+shear*u;
                    float q=u*u+w*w;
                    if(q>1.85f)continue;
                    float cut=Max(u*.62f-w*.68f-.86f,w*.79f+u*.41f-.89f);
                    float a=1-q+shape*(u*u*w*w*1.45f)+facet*u*w+pitch*w;
                    a=Min(a,-cut*3.7f);
                    if(a<-.34f)continue;
                    int k=I(i,j);
                    if(a<0)
                    {
                        if(a>-.23f)mask[k].g=Byte(mask[k].g*.908f);
                        continue;
                    }
                    float rough=F(-1,1);
                    float rain=Min(1,.5f+.7f*a);
                    float body=Sqrt(Clamp01(a));
                    float height=(.12f+body*.31f+pitch*.43f*u)*r*skew;
                    height=Min(height,(.40f+shale*.18f*w)*r*skew);
                    if(height<h[k])continue;
                    float streak=Abs(w+shale+u*.56f+Sin(u*6+.76f)*.041f);
                    float vein=flint&&streak<.074f?F(12,29):0;
                    float am=tone*(.74f+.26f*body+.044f*rough+pitch*.25f*u);
                    float grain=rough*3.5f;
                    dye[k]=new Color32(Byte(red*am+grain+vein),Byte(green*am+grain+vein),Byte(blue*am+grain+vein),255);
                    h[k]=height+.079f*rough;
                    mask[k]=new Color32(0,Byte(126+129*body),0,Byte(180+19*rain-8*rough+16*shale));
                }
            }

            static Texture2D SaveMap(string name,Color32[] pixels,bool data)
            {
                var tex=new Texture2D(W,W,TextureFormat.RGBA32,true,data){
                    name="Waterline • "+name,anisoLevel=8,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear};
                tex.SetPixels32(pixels);tex.Apply(true,false);
                tex.Compress(false);tex.Apply(false,true);
                Save(tex);return tex;
            }

            public Material Bake()
            {
                Silt();
                // Graded gravel deposits. A spread of fine sand, river stone and
                // fresh basalt flecks, with an occasional pale quartz vein.
                for(int j=0;j<126000;j++)Stone(j,F(.54f,1.83f));
                for(int j=0;j<13530;j++)Stone(j,F(1.35f,4.23f));
                for(int j=0;j<2600;j++)Stone(j,F(3.2f,8.48f));
                for(int j=0;j<615;j++)Stone(j,F(7.5f,16.3f));
                for(int j=0;j<W;j++)for(int i=0;i<W;i++)
                {
                    int k=I(i,j);
                    float u=h[I(i-1,j)]-h[I(i+1,j)];
                    float v=h[I(i,j-1)]-h[I(i,j+1)];
                    var n=V(u*.48f,v*.48f,1).normalized;
                    bump[k]=new Color32(Byte(127.5f*(1+n.x)),Byte(127.5f*(1+n.y)),Byte(127.5f*(1+n.z)),255);
                    float edge=0;
                    for(int a=0;a<4;a++)
                    {
                        int d=a%2==0?-1:1;
                        float H(int offset)=>h[I(i+(a<2?offset*d:0),j+(a<2?0:offset*d))];
                        edge+=Clamp01(Max((H(2)-h[k])*.53f,(H(6)-h[k])*.16f));
                    }
                    mask[k].g=Byte(mask[k].g*(1-.092f*edge));
                }
                var mat=new Material(M("afa79f","gravel",.75f)){name="Panned slate • millimetre finish"};
                mat.SetTexture("_BaseColorMap",SaveMap("wet slate and sandstone",dye,false));
                mat.SetTexture("_NormalMap",SaveMap("rounding and bedding normals",bump,true));
                mat.SetTexture("_MaskMap",SaveMap("contact shade and wetting",mask,true));
                mat.SetFloat("_NormalScale",.98f);
                mat.SetFloat("_SmoothnessRemapMin",.08f);mat.SetFloat("_SmoothnessRemapMax",.995f);
                mat.SetFloat("_AORemapMin",.12f);mat.SetFloat("_AORemapMax",1);
                mat.SetColor("_BaseColor",new Color(.929f,.987f,1));
                HDMaterial.ValidateMaterial(mat);Save(mat);return mat;
            }
        }

        static Material Alluvium()
        {
            var gravel=new Gravel().Bake();
            var silt=M("70593f","dirt",.73f);
            silt.SetFloat("_NormalScale",.67f);
            var damp=M("47502f","grass",.59f);
            damp.SetFloat("_NormalScale",.73f);
            var finish=Layered("Flood bar • pebble deposit, wet mud and moss",silt,gravel,damp);
            return finish;
        }
    }
}
