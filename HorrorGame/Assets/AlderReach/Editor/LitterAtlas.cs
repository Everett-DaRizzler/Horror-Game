using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // A continuous UV gutter around each swatch keeps a dark bark mip out of
    // the lighter leaves. All colour and surface patterns are generated here.
    internal static class LitterAtlas
    {
        public const int Resolution=160;
        const int Size=4*Resolution;
        static float N(float x,float y)=>PerlinNoise(353.47f+x,421.27f+y);
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static float Fine(float f,float thickness)=>1-Ease(thickness*.19f,thickness,Abs(f));
        static float Nearest(float t)=>Abs(Repeat(t+.5f,1)-.5f);
        static float Rand(int x,int y){
            unchecked{
                uint b=2654435761u*(uint)x+2246822519u*(uint)y+1381;
                b^=b>>13;b*=3266489917u;b^=b>>16;return (b&0xffff)/65535f;
            }
        }
        static Texture2D Texture(string label,bool linear,Color32[] pixels)
        {
            var tex=new Texture2D(Size,Size,TextureFormat.RGBA32,true,linear){
                name="Windfall • "+label,anisoLevel=8,wrapMode=TextureWrapMode.Clamp,
                filterMode=FilterMode.Trilinear,mipMapBias=-.25f};
            tex.SetPixels32(pixels);tex.Apply(true,true);
            Save(tex);return tex;
        }

        public static Material Build()
        {
            string[] colours={"aa6131","924235","bd8037","776037","b89243","905025","745335","667043",
                "b68d62","5c4638","473d36","455236","73503a","422e21","645e5c","817161"};
            var rust=C("603729");var spots=C("3c2b1e");var yellow=C("dfb76a");var heart=C("ead0a3");
            var rgb=new Color32[Size*Size];
            var mask=new Color32[rgb.Length];
            var bumps=new float[rgb.Length];var normals=new Color32[rgb.Length];
            for(int slot=0;slot<16;slot++)
            {
                var baseTone=C(colours[slot]);
                for(int row=0;row<Resolution;row++)for(int col=0;col<Resolution;col++){
                    int x=(slot&3)*Resolution+col,y=(slot>>2)*Resolution+row;
                    int index=x+y*Size;
                    float u=Clamp01((col-5f)/(Resolution-10)),v=Clamp01((row-5f)/(Resolution-10));
                    float fibre=N(x*.0561f,y*.0513f),dust=N(x*.27f,y*.29f),speck=Rand(x,y);
                    float lightness=.692f+fibre*.43f+dust*.226f+.172f*(speck-.5f);
                    float height=.13f*dust+.03f*speck;
                    float gloss=.36f+.32f*fibre+.05f*speck;
                    Color tone=baseTone;
                    if(slot<8)
                    {
                        float a=(u-.5f)/.408f,b=(v-.5f)/.408f;
                        float rad=Sqrt(a*a+b*b);
                        float axis,away,t;
                        if(slot<4){
                            float theta=Atan2(a,b),branch=Round(theta/(66*Deg2Rad))*66*Deg2Rad;
                            away=Sin(theta-branch)*rad;
                            t=Cos(theta-branch)*rad;
                            axis=Fine(away,.021f*(1.2f-.56f*rad));
                        }
                        else{
                            away=(u-.5f)*2;
                            t=v;
                            axis=Fine(away,.024f*(1.3f-.60f*t));
                        }
                        float vein=Fine(Nearest((t-Abs(away)*.503f-.047f*(fibre-.5f))*(slot<4?6:8)),.074f);
                        var dots=Ease(.675f,.756f,dust*.83f+speck*.17f);
                        float rim=slot<4?Ease(.52f,1.025f,rad):Ease(.57f,.947f,Abs(away));
                        float bleaching=N(x*.022f+27,y*.021f);
                        tone=Color.Lerp(tone,rust,Clamp01(1.9f*(bleaching-.35f)+.49f*rim));
                        tone=Color.Lerp(tone,spots,dots*.87f);
                        tone=Color.Lerp(tone,yellow,Clamp01(.51f*axis+.18f*vein));
                        height+=.207f*axis+.066f*vein-.12f*dots;
                        gloss=.667f+.188f*fibre-.14f*dots-.063f*axis;
                    }
                    else if(slot<=11)
                    {
                        float crack=N(x*.193f,y*.025f);
                        var streak=Ease(.41f,.86f,crack);
                        lightness+=.38f*(crack-.53f)-.2f*streak;
                        height+=.26f*crack+.089f*fibre;
                        gloss+=.045f*fibre+.05f;
                        if(slot==8)tone=Color.Lerp(tone,heart,.29f*Ease(.4f,.5f,Sin(Atan2(u-.5f,v-.5f)+67*Vector2.Distance(new Vector2(u,v),new Vector2(.5f,.5f)))));
                    }
                    else if(slot<=13)
                    {
                        float stripe=N(x*.083f,y*.015f);
                        lightness*=.51f+.37f*stripe+.52f*v;
                        height+=.14f*stripe;
                        gloss+=.12f;
                    }
                    else{
                        float shale=N(.027f*x+.12f*y,.017f*y);
                        lightness+=.63f*(shale-.5f);
                        height+=.23f*shale+.27f*fibre;
                        gloss+=.207f*(1-dust)+.084f;
                    }
                    tone*=lightness;tone.a=1;rgb[index]=tone;
                    bumps[index]=height;
                    mask[index]=new Color(0,.82f+.18f*fibre,1,Clamp01(gloss));
                }
            }
            for(int y=0;y<Size;y++)for(int x=0;x<Size;x++){
                int k=x+y*Size;
                float scale=((y/Resolution)*4+x/Resolution)<8?.66f:1.17f;
                float dx=bumps[k+(x==0?0:-1)]-bumps[k+(x==Size-1?0:1)];
                float dy=bumps[k+(y==0?0:-Size)]-bumps[k+(y==Size-1?0:Size)];
                var n=new Vector3(dx*scale,dy*scale,1).normalized;
                normals[k]=new Color(.5f+n.x*.5f,.5f+n.y*.5f,.5f+n.z*.5f,1);
            }
            var m=new Material(Shader.Find("HDRP/Lit")){name="Windfall • saturated alder, maple, duff and stone",enableInstancing=true};
            m.SetColor("_BaseColor",Color.white);
            m.SetTexture("_BaseColorMap",Texture("vein and heartwood",false,rgb));
            m.SetTexture("_MaskMap",Texture("wet film and cavities",true,mask));
            m.SetTexture("_NormalMap",Texture("raised fibres",true,normals));
            m.SetFloat("_NormalScale",.87f);m.SetFloat("_DoubleSidedEnable",1);
            m.SetFloat("_DoubleSidedNormalMode",1);m.SetFloat("_SmoothnessRemapMin",.01f);m.SetFloat("_SmoothnessRemapMax",.994f);
            HDMaterial.ValidateMaterial(m);Save(m);
            return m;
        }
    }
}
