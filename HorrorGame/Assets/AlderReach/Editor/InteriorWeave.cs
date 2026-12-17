using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class InteriorFabric
    {
        sealed partial class Studio
        {
            // R is metalness, G cavity occlusion, B detail coverage, A smoothness.
            // Surface colours are sRGB. Tangent vectors and mask channels are linear.
            readonly struct Dye
            {
                public readonly Color32 pigment, packed;
                public readonly float relief;
                public Dye(float value,float height,float smooth,float ao=1,float warmth=0,float alpha=1)
                {
                    pigment=new Color32(Byte(value+.28f*warmth),Byte(value),Byte(value-.52f*warmth),Byte(alpha));
                    relief=height;
                    packed=new Color32(0,Byte(ao),255,Byte(smooth));
                }
                public Dye(Color c,float height,float smooth,float ao=1)
                {
                    pigment=(Color32)c;relief=height;
                    packed=new Color32(0,Byte(ao),255,Byte(smooth));
                }
            }
            sealed class Cloth
            {
                public Texture2D face,normal,mask;
            }
            readonly Dictionary<string,Cloth> swatches=new Dictionary<string,Cloth>();
            readonly Dictionary<string,Material> library=new Dictionary<string,Material>();
            static byte Byte(float v)=>(byte)(Clamp01(v)*255+.5f);
            static float Rnd(int a,int b)
            {
                unchecked {
                    uint h=(uint)a*0x9e3779b9u+(uint)b*0x8da6b343u;
                    h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;h^=h>>16;
                    return (h&0xffffff)/16777216f;
                }
            }
            static float Frac(float x)=>x-Floor(x);
            static float Soft(float t)=>t*t*(3-2*t);
            static float Fade(float l,float r,float x)=>Soft(Clamp01((x-l)/(r-l)));
            static float Pulse(float x,float size)=>Exp(-(x*x)/(size*size));
            static float Edge(float x)=>Abs(Frac(x+.5f)-.5f);
            // Wrapped value noise. Unlike PerlinNoise, opposite borders agree including slopes.
            static float N(float u,float v,int nx,int ny,int salt)
            {
                float x=u*nx,z=v*ny;
                int i=FloorToInt(x),j=FloorToInt(z);
                float a=Soft(x-i),b=Soft(z-j);
                i=((i%nx)+nx)%nx;j=((j%ny)+ny)%ny;
                int k=(i+1)%nx,m=(j+1)%ny;
                int r=salt*523;
                return LerpUnclamped(LerpUnclamped(Rnd(r+i,j),Rnd(r+k,j),a),
                    LerpUnclamped(Rnd(r+i,m),Rnd(r+k,m),a),b)-.5f;
            }
            static float Cloud(float u,float v,int w,int h,int salt)=>
                N(u,v,w,h,salt)+.49f*N(u,v,w*2,h*2,salt+1)+.25f*N(u,v,w*4,h*4,salt+2);
            static Texture2D Texture(string name,int width,int height,Color32[] values,bool linear=false,bool clamp=false)
            {
                var t=new Texture2D(width,height,TextureFormat.RGBA32,true,linear){
                    name="Valley interiors / "+name,filterMode=FilterMode.Trilinear,anisoLevel=8,
                    wrapMode=clamp?TextureWrapMode.Clamp:TextureWrapMode.Repeat};
                t.SetPixels32(values);t.Apply(true,true);Save(t);return t;
            }
            void Make(string name,int w,int h,Func<float,float,float,Dye> brush,float strength=1)
            {
                int count=w*h;
                var color=new Color32[count];var mask=new Color32[count];var height=new float[count];
                var normal=new Color32[count];
                // Only arithmetic in workers. All Unity object construction is on the editor thread.
                Parallel.For(0,h,j=>{
                    for(int i=0;i<w;i++){
                        Dye p=brush((i+.5f)/w,(j+.5f)/h,Rnd(i+97,j+193)-.5f);
                        int k=j*w+i;color[k]=p.pigment;mask[k]=p.packed;height[k]=p.relief;
                    }
                });
                Parallel.For(0,h,j=>{
                    for(int i=0;i<w;i++){
                        float dx=(height[j*w+(i+w-1)%w]-height[j*w+(i+1)%w])*strength;
                        float dy=(height[((j+h-1)%h)*w+i]-height[((j+1)%h)*w+i])*strength;
                        float half=.5f/Sqrt(dx*dx+dy*dy+1);
                        normal[i+j*w]=new Color32(Byte(.5f+dx*half),Byte(.5f+dy*half),Byte(.5f+half),255);
                    }
                });
                swatches.Add(name,new Cloth{face=Texture(name,w,h,color),
                    normal=Texture(name+" / relief",w,h,normal,true),mask=Texture(name+" / finish",w,h,mask,true)});
            }
            Material Coat(string id,Color tint,float scale=1,float bump=1,float polish=1,float metal=0,bool glass=false)
            {
                var rgb=(Color32)tint;
                string key=id+" "+ColorUtility.ToHtmlStringRGBA(rgb)+" "+scale+" "+bump+" "+polish+" "+metal;
                if(library.TryGetValue(key,out var cached))return cached;
                var tex=swatches[id];
                var m=new Material(Shader.Find("HDRP/Lit")){
                    name="Valley interiors / "+id+" "+ColorUtility.ToHtmlStringRGB(rgb),enableInstancing=true};
                m.SetFloat("_DoubleSidedEnable",1);
                m.SetFloat("_DoubleSidedNormalMode",1);
                m.SetColor("_BaseColor",tint);
                m.SetTexture("_BaseColorMap",tex.face);
                m.SetTextureScale("_BaseColorMap",new Vector2(scale,scale));
                m.SetTexture("_NormalMap",tex.normal);m.SetFloat("_NormalScale",bump);
                m.SetTexture("_MaskMap",tex.mask);
                m.SetFloat("_SmoothnessRemapMin",0);m.SetFloat("_SmoothnessRemapMax",polish);
                m.SetFloat("_MetallicRemapMin",metal);m.SetFloat("_MetallicRemapMax",metal);
                m.SetFloat("_AORemapMin",0);m.SetFloat("_AORemapMax",1);
                if(glass){
                    m.SetFloat("_SurfaceType",1);m.SetFloat("_BlendMode",0);
                    m.SetFloat("_EnableBlendModePreserveSpecularLighting",1);
                    m.SetFloat("_TransparentZWrite",0);m.renderQueue=3000;
                }
                HDMaterial.ValidateMaterial(m);Save(m);library.Add(key,m);
                return m;
            }
            void Palette()
            {
                Make("Limewash",768,640,Plaster);
                Make("Sprig",1280,1024,WallPaper,1.18f);
                Make("Bramble",1152,896,(u,v,t)=>WallPaper(u,v,t,true),1.24f);
                Make("Stipple",384,384,Stipple);
                Make("Fir",1536,768,Boards,1.45f);
                Make("Ash",768,384,Grain,1.2f);
                Make("Paint",384,384,Paint);
                Make("Ceramic",512,512,Ceramic,1.5f);
                Make("Ivory",384,384,(u,v,t)=>Glazed(u*4,v*4,t,114,115),1.62f);
                Make("Glaze",512,512,Brick,1.3f);
                Make("Satin",256,256,Satin);
                Make("duck",384,384,(u,v,t)=>Thread(u,v,t,0));
                Make("linen",384,384,(u,v,t)=>Thread(u,v,t,1));
                Make("wool",384,384,(u,v,t)=>Thread(u,v,t,2));
                Make("quilt",512,512,(u,v,t)=>Thread(u,v,t,3));
                Make("dish",256,256,(u,v,t)=>Thread(u,v,t,4));
                Make("Damask",512,512,(u,v,t)=>Thread(u,v,t,5));
                Make("Coir",512,256,Matting,1.46f);
                Make("Runner",768,512,(u,v,t)=>Rug(u,v,t,false));
                Make("Kashan",768,512,(u,v,t)=>Rug(u,v,t,true));
                Make("Sash",768,768,GlassLight,1.58f);
                Make("Pegboard",256,256,Pegs,1.5f);
                Make("Flag",512,512,WorkshopFloor);
                Make("Block",512,512,Cinder,1.26f);
                Make("Shiplap",512,512,Cladding,1.4f);
                Make("Reed",512,512,Reeded,1.54f);
                Etchings();
            }
            static Dye Plaster(float u,float v,float grit)
            {
                float edges=Pulse(Edge(v),.064f),baseboard=Pulse(v-.062f,.043f);
                float fibres=Cloud(u,v,66,72,64),wash=Cloud(u,v,4,3,67);
                float stipple=N(u,v,279,267,58);
                float patch=Fade(.33f,.67f,fibres+.24f*N(u,v,12,20,60));
                float old=Fade(.31f,.7f,Cloud(u,v,19,3,74)+.31f*N(u,v,83,9,39));
                float shadow=edges*.143f+baseboard*.037f;
                float tone=.916f+.087f*wash+.041f*fibres+.048f*stipple+.051f*grit-.045f*patch-shadow-old*.163f*(.416f+edges);
                return new Dye(tone,.079f*fibres+.021f*grit+.086f*stipple-.051f*patch,
                    .231f+.068f*stipple-.023f*wash+.023f*grit,1-.24f*edges-.08f*baseboard,.044f*old);
            }
            // Small two-ink print on a cream ground. Each spray has its own
            // bend, pairs of pointed leaves, centre veins and an ochre floret.
            // Offset every other row, respecting the paper repeat at seams.
            static Dye WallPaper(float u,float v,float grit)=>WallPaper(u,v,grit,false);
            static Dye WallPaper(float u,float v,float grit,bool wild)
            {
                var sizing=Plaster(u,v,grit);
                float nap=Cloud(u,v,126,156,715);
                int count=wild?23:18;
                float y=v*(wild?18:14);
                int row=FloorToInt(y);
                float x=u*count+.5f*(row%2);
                int col=FloorToInt(x)%count;
                int id=col+row*count;
                float scale=wild?.793f+.126f*Rnd(id,54):.89f+.281f*Rnd(id,26);
                float a=(Frac(x)-.5f)*scale+.032f*nap+.011f*grit+.282f*(Rnd(id,814)-.5f);
                float b=(Frac(y)-.5f)*scale+.024f*nap+.009f*grit+.236f*(Rnd(id,639)-.5f);
                float angle=(Rnd(id,921)-.5f)*3.917f;
                float s=Sin(angle),c=Cos(angle);
                float dx=a*c+b*s,dy=b*c-a*s;
                float bow=Sin(12*dy)*.033f;
                float stem=Pulse(dx-bow,.0074f)*Fade(-.268f,-.19f,dy)*Fade(.214f,.14f,dy);
                float shape=0,midrib=0;
                for(int i=0;i<5;i++){
                    float direction=i%2==0?-1:1;
                    float bud=-.163f+.063f*i;
                    float shift=Sin(12*bud)*.033f;
                    float q=(dx-shift)*direction,r=dy-bud;
                    float length=.124f+Rnd(id,211+i)*.082f;
                    float pitch=(i==4?.96f:.26f)+Rnd(id,432+i)*.42f;
                    float outX=Cos(pitch),outY=Sin(pitch);
                    float t=(q*outX+r*outY)/length;
                    if(t<=0||t>=1)continue;
                    float curve=Sin(t*PI);
                    float width=.051f*curve;
                    float across=Abs(r*outX-q*outY-.008f*Sin(2*PI*t));
                    float ink=Fade(width+.012f,width-.009f,across);
                    shape=Max(shape,ink);
                    midrib=Max(midrib,Pulse(across,.0061f)*curve);
                }
                float dotX=(dx-.028f)*1.08f,dotY=dy-.217f;
                float radial=Sqrt(dotX*dotX+dotY*dotY);
                float head=.051f+.014f*Cos(5*Atan2(dotY,dotX));
                float petal=Fade(head+.007f,head-.014f,radial);
                float flower=Pulse(radial,.019f);
                float oldPaste=Cloud(u,v,10,12,723);
                float wear=Clamp01(.646f+.416f*nap+.214f*grit+.249f*oldPaste);
                float seam=Pulse(Edge(u*6),.006f);
                Color paper=(Color)sizing.pigment;
                Color leaf=Color.Lerp(new Color(.29f,.402f,.311f),new Color(.2f,.324f,.309f),Rnd(id,816));
                // A meandering vine and berries occupy the spaces between sprays.
                float bough=(u*count)+Sin((y*.5f+u*3)*PI*2)*.137f;
                float strand=Pulse(Edge(bough),.021f);
                float berry=Pulse(Edge(bough-.084f),.066f)*Pulse(Edge(y-.318f),.06f);
                float offset=Edge(bough-.143f*Sin(y*PI*4));
                float frond=Pulse(offset,.042f)*Pulse(Edge(y*2-.172f),.114f);
                float bloom=Pulse(Edge(x-.316f),.041f)*Pulse(Edge(y-.171f),.039f);
                if(wild)leaf=Color.Lerp(leaf,new Color(.202f,.306f,.413f),.76f);
                Color dye=Color.Lerp(paper,leaf,Max(stem,shape-.47f*midrib)*wear);
                dye=Color.Lerp(dye,leaf,(wild?.654f:.316f)*wear*Clamp01(strand+frond));
                dye=Color.Lerp(dye,new Color(.621f,.333f,.241f),wear*Clamp01(.61f*berry+bloom));
                dye=Color.Lerp(dye,new Color(.616f,.391f,.208f),petal*wear);
                dye=Color.Lerp(dye,paper,.872f*flower);
                dye*=1-.096f*seam;
                dye.a=1;
                return new Dye(dye,sizing.relief*.614f+.018f*shape-.046f*seam,
                    .293f+.043f*nap+.034f*grit-.024f*shape,sizing.packed.g/255f);
            }
            static Dye Stipple(float u,float v,float grit)
            {
                float low=Cloud(u,v,8,7,80);
                float roller=Cloud(u,v,27,11,483);
                float grain=N(u,v,137,152,76);
                float dimples=Fade(.25f,.42f,grain+.25f*low+.24f*grit);
                return new Dye(.905f+.048f*grit+.108f*low+.08f*grain-.083f*dimples+.046f*roller,
                    .138f*grain+.04f*grit-.074f*dimples+.096f*roller,.238f+.04f*grit+.09f*low);
            }
            static Dye Paint(float u,float v,float grit)
            {
                float fibres=Cloud(u,v,9,116,89);
                float knots=Cloud(u,v,8,3,86);
                float strip=Fade(.4f,.59f,fibres+.33f*knots+.28f*grit);
                return new Dye(.922f+.031f*grit+.065f*fibres+.052f*knots-.14f*strip,
                    .036f*fibres+.029f*grit-.062f*strip,.47f+.038f*grit+.14f*fibres-.17f*strip,1,.19f*strip);
            }
            static Dye Satin(float u,float v,float grit)
            {
                float lines=Cloud(u,v,8,84,661),patch=Cloud(u,v,8,8,671);
                float score=Fade(.48f,.60f,lines+.27f*grit+.37f*patch);
                return new Dye(.948f+.027f*lines+.02f*grit+.043f*patch-.111f*score,
                    .01f*grit+.017f*lines-.047f*score,.68f+.067f*lines+.054f*grit-.23f*score+.07f*patch);
            }
            static Dye Reeded(float u,float v,float grit)
            {
                float x=u*8;
                float flake=Cloud(u,v,53,19,616);
                float old=Cloud(u,v,13,18,184);
                float seam=Pulse(Edge(x),.013f);
                float bead=Pulse(Edge(x)-.039f,.017f);
                float groove=Pulse(Edge(x)-.066f,.011f);
                float nick=Fade(.435f,.606f,flake+.32f*grit+.34f*old);
                float brush=Cloud(u,v,82,8,914);
                float step=Rnd(538,FloorToInt(x))-.5f;
                float tone=.912f+.062f*step+.074f*brush+.069f*grit+.081f*old-.283f*seam+.109f*bead-.118f*groove+.107f*nick;
                float relief=.041f*brush+.019f*grit-.203f*seam+.059f*bead-.059f*groove-.088f*nick;
                return new Dye(tone,relief,.461f+.09f*old-.094f*seam-.181f*nick,1-.614f*seam-.088f*groove,.034f+.316f*nick);
            }
            static Dye Matting(float u,float v,float grit)
            {
                float nap=N(u,v,144,116,728);
                float shift=.003f*nap;
                float x=u+shift;
                float a=Edge(x*24);
                float chevron=Sin((v*34+.493f*a)*2*PI);
                float twine=Sin((v*67+a*3)*2*PI);
                float warp=Edge(48*x);
                float seam=Pulse(warp,.057f);
                float worn=Fade(.11f,.62f,Cloud(u,v,6,3,532)+.324f*nap+.203f*grit);
                float rim=Min(2*Edge(u),Edge(v));
                float braid=Pulse(rim-.114f,.014f)+Pulse(rim-.079f,.006f);
                float band=1-Fade(.031f,.046f,rim);
                float rough=.102f*chevron+.085f*twine+.146f*nap+.157f*grit;
                float value=.756f+rough-.264f*seam-.332f*braid-.149f*band-.191f*worn;
                return new Dye(value,.762f*rough-.098f*seam+.05f*band,.224f+.133f*worn,1-.366f*seam,.121f);
            }
            static Dye Thread(float u,float v,float grit,int kind)
            {
                float x=Frac(u+N(u,v,13,5,621)*.0032f),y=Frac(v+N(u,v,6,18,312)*.0035f);
                float threads=kind==2?76:kind==3||kind==5?94:kind==4?48:81;
                float twill=Sin(x*PI*2*threads)*Sin(y*PI*2*threads);
                float thread=Cos((x+y)*PI*threads*2)+.56f*Cos((x-y)*PI*threads*2);
                float noise=Cloud(u,v,11,13,201);
                float slub=Cloud(u,v,39,73,240);
                float weave=.41f*thread+.63f*twill+.43f*slub;
                float value=.916f+.055f*noise+.057f*weave+.116f*grit;
                float fibres=.062f*weave+.097f*grit;
                float warmth=.04f*noise;
                if(kind==2){
                    fibres+=.105f*slub+.074f*grit;
                    value+=.082f*slub;
                }
                if(kind==3||kind==4){
                    float d=Edge((x+y)*3),b=Edge((x-y)*3);
                    float seam=Pulse(Min(d,b),.038f);
                    if(kind==3){
                        value-=.085f*seam;
                        fibres-=.183f*seam;
                        float stripe=1-Fade(.04f,.05f,Edge(u*5));
                        value-=.082f*stripe;
                    }else{
                        float check=Fade(.51f,.56f,Frac(x*4))+Fade(.51f,.56f,Frac(y*4));
                        value-=.132f*check;
                        value-=.127f*Pulse(Min(Edge(x*4),Edge(y*4)),.037f);
                        warmth+=check*.123f;
                    }
                }
                if(kind==5){
                    float a=Edge(x*3),b=Edge(y*2);
                    float line=Pulse(Edge(x*3+y*2),.054f)+Pulse(Edge(x*3-y*2),.054f);
                    float heart=Pulse(a,.098f)*Pulse(b,.12f);
                    float petal=Pulse(a-.064f,.033f)*Pulse(b-.071f,.078f);
                    float sketch=Max(heart,petal)+.5f*line;
                    value-=.083f*sketch+.037f*Cos(x*36*PI);
                    fibres+=.036f*sketch;
                }
                return new Dye(value,fibres,.182f+.045f*grit+.032f*weave,1,warmth);
            }
        }
    }
}