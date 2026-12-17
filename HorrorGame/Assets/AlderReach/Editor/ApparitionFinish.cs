using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class Figure
    {
        Material skin,edge,depth,lens,horn,coat,lining,denim,leather,rubber,brass,thread;

        // Kit.Start clears the batch dictionary. Share the three tiled PBR sets
        // across the two authored meshes without retaining cross-build references.
        void Finish()
        {
            skin=Surface("Rain  /  wax","ffffff",.56f,0,1);
            edge=Surface("Rain  /  folds","6d5a4b",.626f);
            depth=Surface("Rain  /  recesses","100e0c",.479f);
            lens=Surface("Rain  /  lens","453f2f",.955f);
            horn=Surface("Rain  /  horn","83785e",.683f);
            coat=Surface("Rain  /  patched oilskin","ffffff",.584f,0,2);
            lining=Surface("Rain  /  copper lining","635140",.491f);
            denim=Surface("Rain  /  work cloth","ffffff",.354f,0,3);
            leather=Surface("Rain  /  oiled uppers","352b25",.593f,0,0,coat);
            rubber=Surface("Rain  /  vulcanized","1e1d19",.443f);
            brass=Surface("Rain  /  tarnished snaps","77664e",.599f,.66f);
            thread=Surface("Rain  /  worn edge","565449",.468f);
        }
        static Material Surface(string label,string tint,float gloss,float alloy=0,int kind=0,Material relief=null)
        {
            if (Kit.mats.TryGetValue(label,out var shared)) return shared;
            var mat=new Material(Shader.Find("HDRP/Lit")) { name=label };
            mat.SetColor("_BaseColor",Kit.C(tint));
            mat.SetFloat("_Metallic",alloy);
            mat.SetFloat("_Smoothness",gloss);
            mat.SetFloat("_DoubleSidedEnable",1);
            mat.SetFloat("_DoubleSidedNormalMode",1);
            if (kind>0) Paint(mat,kind,gloss);
            if (relief)
            {
                mat.SetTexture("_NormalMap",relief.GetTexture("_NormalMap"));
                mat.SetFloat("_NormalScale",.8f);
            }
            HDMaterial.ValidateMaterial(mat);
            Kit.Save(mat);
            Kit.mats.Add(label,mat);
            return mat;
        }

        static byte Ch(float c) => (byte)Clamp(RoundToInt(c),0,255);
        static float Hash(int x,int y,int key)
        {
            unchecked
            {
                uint h=(uint)x*0x8da6b343u^(uint)y*0xd8163841u^(uint)key*0xcb1ab31fu;
                h=(h^(h>>16))*0x7feb352du;
                h=(h^(h>>15))*0x846ca68bu;
                return ((h^(h>>16))>>8)*(1/16777216f);
            }
        }
        static float Noise(float u,float v,int n,int m,int seed)
        {
            float x=n*u,y=m*v;
            int i=FloorToInt(x),j=FloorToInt(y);
            int a=(i%n+n)%n,b=(j%m+m)%m,c=(a+1)%n,d=(b+1)%m;
            float f=E(0,1,x-i),g=E(0,1,y-j);
            return Lerp(Lerp(Hash(a,b,seed),Hash(c,b,seed),f),
                Lerp(Hash(a,d,seed),Hash(c,d,seed),f),g)-.5f;
        }
        static void Paint(Material mat,int kind,float gloss)
        {
            const int N=512;
            var color=new Color32[N*N];
            var normal=new Color32[N*N];
            var mask=new Color32[N*N];
            var height=new float[N*N];
            for (int y=0;y<N;y++)
            for (int x=0;x<N;x++)
            {
                int i=x+y*N;
                float u=(float)x/N,v=(float)y/N;
                float grit=Hash(x,y,73)-.5f;
                float coarse=Noise(u,v,8,9,13)+.54f*Noise(u,v,17,23,59);
                float medium=Noise(u,v,39,31,71);
                float grain=Noise(u,v,171,196,17);
                float warp=u+.0031f*medium+.0045f*coarse;
                float rain=Noise(warp,v,97,5,49);
                float damp=E(-.11f,.39f,coarse+.31f*rain+.13f*grain);
                float r,g,b,h,s=gloss+.17f*damp+.061f*grit+.082f*medium-.059f;
                if (kind==1)
                {
                    float stain=Noise(warp+.021f*grain,v,14,17,129);
                    float bruise=E(.08f,.5f,-coarse-.22f*medium);
                    float vessels=B(Noise(warp+.0038f*grain,v,8,11,35)+medium*.095f,.019f)*E(.06f,.46f,stain);
                    float pore=E(.261f,.42f,grain+.148f*grit);
                    float stipple=E(.4f,.49f,medium+.15f*grit);
                    float l=39*coarse+29*stain+14*medium+18*grain+11*grit-18*pore-39*stipple;
                    r=146+l-24*vessels-19*bruise;
                    g=138+l-11*vessels-15*bruise+16*stain;
                    b=116+l-4*vessels+3*bruise+10*medium;
                    h=.103f*coarse+.139f*medium+.087f*grain+.04f*grit-.148f*pore+.049f*vessels;
                    s-=.14f*bruise+.075f*stipple;
                }
                else
                {
                    float twill=Sin(Tau*(121*u+83*v+.102f*medium));
                    float thread=Noise(u,v,227,43,8);
                    float worn=E(.21f,.42f,medium+.21f*coarse+.2f*grain+.19f*grit);
                    float l=14*coarse+8*medium+14*grain+9*grit+19*worn-13*damp+9*rain;
                    if (kind==2)
                    {
                        float wax=B(Noise(warp,v,21,12,84)+.17f*grain,.045f)*E(0,.482f,coarse);
                        r=47+l+9*wax; g=52+l+5*wax; b=47+l+2*wax;
                        h=.176f*coarse+.16f*medium+.077f*grain+.052f*twill+.08f*thread+.09f*grit-.07f*wax;
                        s-=.132f*worn;
                    }
                    else
                    {
                        l+=5*twill+13*thread;
                        r=38+l; g=40+l; b=40+l;
                        h=.14f*grain+.124f*thread+.126f*twill+.142f*grit+.121f*medium;
                        s+=.02f*twill;
                    }
                }
                // Aperiodic bead centres in a repeating lattice. Long drops
                // interrupt both the dyed colour and the local normal.
                float dx=Repeat(u*39,1)-.5f;
                float dy=Repeat(v*24,1)-.5f;
                int ix=FloorToInt(u*39),iy=FloorToInt(v*24);
                float seed=Hash(ix,iy,3);
                float bead=0;
                if (seed>.53f)
                {
                    dx-=(Hash(ix,iy,1)-.5f)*.53f;
                    dy-=(Hash(ix,iy,2)-.5f)*.51f;
                    float size=.12f*seed;
                    bead=Sqrt(Max(0,1-Sq(dx/size)-Sq(dy/(size*(.6f+seed*.81f)))));
                }
                height[i]=h+.56f*bead;
                color[i]=new Color32(Ch(r-7*bead),Ch(g-6*bead),Ch(b-5*bead),255);
                mask[i]=new Color32(0,Ch(248+18*grain),255,Ch(255*Lerp(s,.943f,bead)));
            }
            for (int y=0;y<N;y++)
            for (int x=0;x<N;x++)
            {
                float dx=height[(x+N-1)%N+y*N]-height[(x+1)%N+y*N];
                float dy=height[x+((y+N-1)%N)*N]-height[x+((y+1)%N)*N];
                Vector3 d=V(dx,dy,.94f).normalized;
                normal[x+y*N]=new Color32(Ch(127.5f+127.5f*d.x),Ch(127.5f+127.5f*d.y),
                    Ch(127.5f+127.5f*d.z),255);
            }
            Texture2D Tile(string label,Color32[] data,bool linear)
            {
                var tex=new Texture2D(N,N,TextureFormat.RGBA32,true,linear)
                {
                    name=mat.name+"  /  "+label,anisoLevel=4,
                    wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear
                };
                tex.SetPixels32(data);
                tex.Apply(true,false);
                Kit.Save(tex);
                return tex;
            }
            mat.SetTexture("_BaseColorMap",Tile("Albedo",color,false));
            mat.SetTexture("_NormalMap",Tile("Relief",normal,true));
            mat.SetFloat("_NormalScale",.83f);
            mat.SetTexture("_MaskMap",Tile("Rain",mask,true));
            mat.SetFloat("_MetallicRemapMin",0);
            mat.SetFloat("_MetallicRemapMax",0);
            mat.SetFloat("_SmoothnessRemapMin",0);
            mat.SetFloat("_SmoothnessRemapMax",1);
        }
    }
}
