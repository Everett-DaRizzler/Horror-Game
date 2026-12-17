using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class WorksBuilder
    {
        static float N(float x,float y)=>PerlinNoise(x+217.37f,y+81.53f);
        static byte Channel(float v)=>(byte)RoundToInt(255*Clamp01(v));
        static Color32 Rgb(float r,float g,float b)=>new Color32(Channel(r),Channel(g),Channel(b),255);
        static Texture2D Map(string label,int w,int h,Color32[] pixels,bool mask=false)
        {
            var texture=new Texture2D(w,h,TextureFormat.RGBA32,true,mask)
            {name=label,anisoLevel=6,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat};
            texture.SetPixels32(pixels);texture.Apply(true,false);Save(texture);return texture;
        }
        static Material Skin(string label,Material source,Texture2D map,Texture2D mask=null)
        {
            var material=new Material(source){name=label};
            material.SetTexture("_BaseColorMap",map);
            if(mask)material.SetTexture("_MaskMap",mask);
            Save(material);return material;
        }
        void Surfaces()
        {
            // Rough oxides interrupt the highlights of the surviving enamel.
            const int s=384;
            var plate=new Color32[s*s];var wear=new Color32[s*s];
            var soffit=new Color32[s*s];var wet=new Color32[s*s];var aggregate=new Color32[s*s];
            var noise=new System.Random(451);
            for(int j=0;j<s;j++)
            for(int i=0;i<s;i++)
            {
                int id=j*s+i;float u=(float)i/s,v=(float)j/s;
                float random=(float)noise.NextDouble();
                float broad=N(4*u,5*v),rake=N(37*u,4*v),grit=N(77*u,74*v),pore=N(138*u,166*v);
                float fade=Clamp01(Min(Min(u,1-u),Min(v,1-v))*22);
                float metal=fade*Clamp01((.39f*grit+.33f*broad+.14f*pore+.14f*random-.591f)*16);
                float oxide=fade*Clamp01((.24f*rake+.54f*grit+.22f*random-.636f)*19);
                float a=.812f+fade*(.25f*(broad-.5f)+.35f*(grit-.5f)+.22f*(pore-.5f))+.127f*(random-.5f);
                float dust=metal*.12f+oxide*.06f;
                plate[id]=Rgb(a+.071f*oxide-dust,a-.225f*oxide-dust,a-.418f*oxide-dust);
                wear[id]=new Color32(Channel(1-metal),Channel(.86f+.16f*random-.24f*metal),0,Channel(.88f-.6f*metal-.24f*oxide));
                float run=N(58*u+.16f*grit,2*v);
                float bleed=Clamp01((.55f*rake+.37f*run+.18f*grit-.392f)*3.1f);
                float damp=Clamp01(Pow(v,3.6f)*(.44f+bleed)+Pow(1-v,2.86f)*(.59f+.47f*run)+.45f*(broad-.5f));
                float bloom=Clamp01((damp+.37f*grit+.3f*random-.86f)*3.3f);
                float value=.747f+(random-.5f)*.191f+.2f*(pore-.5f)+.26f*(grit-.5f)+.15f*(broad-.5f)-damp*.29f;
                soffit[id]=Rgb(value-.051f*bloom,value-.011f*bloom,value-.153f*bloom);
                float patch=N(u*14f+.69f*grit,v*9f+.42f*pore);
                float rain=Clamp01((broad*.59f+patch*.41f-.411f)*4f)*fade;
                float gray=.78f+fade*((grit-.5f)*.22f+.173f*(patch-.5f)-rain*.19f)+.09f*(random-.5f);
                aggregate[id]=Rgb(gray,gray-.021f,gray-.051f);
                wet[id]=new Color32(0,Channel(.87f+.1f*random),0,Channel(.29f+.683f*rain));
            }
            var skin=Map("Foundry • pickled enamel",s,s,plate);
            var rough=Map("Foundry • pits and exposed steel",s,s,wear,true);
            Material Paint(string name,string hex,float sheen,float metal)
            {
                var m=Skin(name,M(hex,"metal",sheen,metal),skin,rough);
                m.SetFloat("_MetallicRemapMin",.08f);
                return m;
            }
            blue=Paint("Station • rain blue","59757b",.66f,.41f);
            jade=Paint("Works • bottle green","4e7465",.59f,.32f);
            steel=Paint("Works • weathered zinc","92958c",.65f,.55f);
            cast=Paint("Works • machine iron","656661",.51f,.51f);
            red=Paint("Works • oxblood primer","ac5034",.49f,.25f);
            yellow=Paint("Works • faded amber","d09a3e",.55f,.21f);
            var pour=Map("Salt bloom, capillary rise and lichen",s,s,soffit);
            pour.wrapMode=TextureWrapMode.Clamp;
            cement=Skin("Service • shuttered pier",M("a2a39a","concrete",.53f),pour);
            face=Skin("Service • seepage and mortar",M("afa99d","concrete",.51f),pour);
            var stones=Map("Loading dock • bruised aggregate",s,s,aggregate);
            var slick=Map("Loading dock • depressions",s,s,wet,true);
            slab=Skin("Loading dock • wet concrete",M("8a887f","concrete",.69f),stones,slick);
            grit=Skin("Works • crushed flagstone",M("72695f","gravel",.68f),stones,slick);
            saw=GrainAtlas();
        }
        Material GrainAtlas()
        {
            // Nine different pith positions, knot disturbances and cambium layers.
            const int cell=256,size=cell*3;
            var texels=new Color32[size*size];var noise=new System.Random(1804);
            for(int j=0;j<size;j++)
            for(int i=0;i<size;i++)
            {
                int variant=i/cell+3*(j/cell);
                float x=(i%cell+.5f)/cell*2-1,y=(j%cell+.5f)/cell*2-1;
                float random=(float)noise.NextDouble();
                float dx=x+.127f*Sin(variant*4.1f),dy=y+.112f*Cos(variant*1.31f);
                float t=Atan2(dy,dx),r=Sqrt(dx*dx+dy*dy);
                float outer=Sqrt(x*x+y*y);
                float broad=N(x*4+variant*12,y*5),grain=N(x*42,y*47+variant);
                float knot=(x-.6f*Sin(variant+2))*(x-.6f*Sin(variant+2))+(y-.36f)*(y-.36f);
                float warp=.076f*(broad-.5f)+.008f*Sin(t*6+variant)+.044f*Exp(-knot*92);
                float rings=(r+warp)*(28+variant%5*2)+.52f*Sin(r*16.1f+variant)+.16f*Sin(t*5-r*16);
                float late=Pow(.5f+.5f*Sin(Tau*rings),5);
                float split=0;
                for(int q=0;q<3;q++)
                {
                    float theta=variant*1.431f+q*1.894f+.021f*Sin(r*19+q)+.008f*(grain-.5f);
                    float offset=Abs(dx*Sin(theta)-dy*Cos(theta));
                    if(dx*Cos(theta)+dy*Sin(theta)>.09f+.19f*q)
                        split=Max(split,Clamp01((.011f-offset)*111)*SmoothStep(.45f,1,outer));
                }
                float sawLine=.027f*Sin(219*y+variant*x*13f+1.8f*grain);
                float sapwood=SmoothStep(0,1,InverseLerp(.61f,.91f,r+.15f*(grain-.5f)));
                float discolor=Clamp01((outer-.75f+.16f*(broad-.5f))/.19f);
                float tone=.63f+.037f*(variant%3)+.132f*sapwood-.145f*late+.209f*(broad-.5f)+.106f*(grain-.5f)
                    +.165f*(random-.5f)+sawLine-.31f*discolor-.19f*Exp(-knot*166)-.16f*Exp(-r*44);
                tone*=1-.73f*split;
                texels[i+j*size]=Rgb(tone,tone*(.697f+sapwood*.04f),tone*(.439f+.052f*grain));
            }
            var m=Skin("Log deck • fresh crosscut and wet cambium",M("cac3bf","wood",.53f),Map("Douglas fir • transverse sections",size,size,texels));
            m.SetFloat("_NormalScale",.15f);return m;
        }
    }
}
