using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class FlagstoneBuilder
    {
        Texture2D Map(string label,int dim,Color32[] values,bool linear=true,bool repeat=false)
        {
            var tex=new Texture2D(dim,dim,TextureFormat.RGBA32,true,linear)
            {
                name=label,filterMode=FilterMode.Trilinear,anisoLevel=8,
                wrapMode=repeat?TextureWrapMode.Repeat:TextureWrapMode.Clamp
            };
            tex.SetPixels32(values);tex.Apply(true,true);Save(tex);return tex;
        }
        static float Noise(float x,float z)=>PerlinNoise(495.836f+x,853.613f+z);

        // One unique tile per pour. Sample the watershed in world coordinates so
        // the broad wet hollows and wash direction continue across expansion joints.
        Material Concrete()
        {
            var colors=new Color32[Size*Size];
            var masks=new Color32[Size*Size];
            var normals=new Color32[Size*Size];
            var plain=C("77746a");var grey=C("6c6b64");
            var earth=C("433a2e");var moss=C("424629");var pool=C("494943");
            for(int j=0;j<Columns*Columns;j++)
            {
                var face=paving[Min(j,paving.Count-1)];
                float tint=R(.939f,1.049f),level=R(-.019f,.019f);
                Color stone=Color.Lerp(plain,grey,R(0,1))*tint;
                int tileX=j%Columns*Tile,tileY=j/Columns*Tile;
                for(int row=0;row<Tile;row++)
                for(int col=0;col<Tile;col++)
                {
                    float u=Clamp01((col+.5f-Gutter)/(Tile-2*Gutter));
                    float v=Clamp01((row+.5f-Gutter)/(Tile-2*Gutter));
                    float d=face.width*u, t=face.length*v;
                    Vector3 p=face.At(d,t);
                    float x=p.x,z=p.z;
                    float coarse=Noise(.42f*x,.39f*z);
                    float mid=Noise(1.23f*x+15,1.36f*z+34);
                    float grain=Noise(7.45f*x,6.77f*z);
                    float stoneDust=R(0,1);
                    float apron=Min(face.length-t,t);
                    float edge=Min(face.width-d,d);
                    float rimDirt=T(.192f+.283f*mid,.004f,edge);
                    float sawCut=T(.109f+.079f*grain,0,apron);
                    float root=T(.468f+.336f*coarse,.053f,face.width-d);
                    float corner=sawCut*rimDirt;
                    float run=Noise(d*1.7f+grain*.27f,z*6.72f+1.37f*d);
                    float wash=Noise(x*.87f+4.15f,z*2.81f+.424f*d);
                    float backWash=Clamp01(.48f*rimDirt+.22f*sawCut+.43f*corner+
                        .39f*root+.36f*wash+.123f*grain+.177f*stoneDust-.32f);
                    float lichenBand=T(.53f,.914f,backWash+.263f*(grain-.5f)+.375f*(mid-.5f));
                    float depth=.43f*coarse+.264f*mid+.18f*wash+.069f*grain+.057f*stoneDust+
                        level+.035f*rimDirt-.113f*Abs(face.normal.z);
                    float film=T(.416f,.585f,depth);
                    float water=T(.49f,.596f,depth);
                    float trails=(run-.5f)*(.063f+.172f*backWash);
                    float value=.956f+.145f*(mid-.5f)+.104f*(grain-.5f)+.081f*(stoneDust-.5f)+trails;
                    var dye=Color.Lerp(stone*value,pool,.35f*film);
                    dye=Color.Lerp(dye,earth,backWash*.65f);
                    dye=Color.Lerp(dye,moss,.79f*lichenBand);
                    dye*=1-.23f*corner-.081f*sawCut;
                    dye.a=1;
                    float slick=Lerp(.695f+.134f*grain+.033f*run,.984f,.56f*film+.44f*water);
                    float pores=Lerp(.125f,.013f,film);
                    float rough=Clamp01(.978f-.848f*water);
                    int k=(tileY+row)*Size+tileX+col;
                    colors[k]=dye;
                    masks[k]=new Color(0,1-.17f*corner-.08f*rimDirt,rough,slick-.171f*lichenBand);
                    normals[k]=new Color(.5f+pores*(stoneDust-.5f),.5f+pores*(grain-.5f),1,1);
                }
            }
            var wet=new Material(M("ffffff","concrete",.897f)){name="Sidewalk • November wash, moss and standing rain"};
            wet.SetColor("_BaseColor",Color.white);
            wet.SetTexture("_BaseColorMap",Map("Individual concrete pours",Size,colors,false));
            wet.SetTexture("_MaskMap",Map("Drainage • saturation and pooled water",Size,masks));
            wet.SetTexture("_NormalMap",Map("Rain on brush-finished pavement",Size,normals));
            wet.SetFloat("_NormalScale",.773f);
            wet.SetFloat("_SmoothnessRemapMin",0);wet.SetFloat("_SmoothnessRemapMax",1);

            // HDRP packs detail albedo in red, smoothness in blue and normal in AG.
            // At this scale a texel spans about four millimetres. Flooded regions
            // attenuate the concrete grain via the blue channel in the mask above.
            const int dim=512;
            var detail=new Color32[dim*dim];
            for(int i=0;i<detail.Length;i++)
            {
                float a=R(-1,1);
                float sand=Noise((i%dim)*.295f,(i/dim)*.295f)-.5f;
                float track=.42f*(Noise((i%dim)*.07f,(i/dim)*.49f)-.5f);
                float pit=Chance(.051f)?-.172f:0;
                detail[i]=new Color(.5f+.074f*a+sand*.17f+track*.19f+pit,
                    .5f+track*.22f+.072f*R(-1,1),.5f+.11f*a,.5f+.062f*a+.145f*sand);
            }
            wet.SetTexture("_DetailMap",Map("Broom scores and sand",dim,detail,true,true));
            wet.SetFloat("_LinkDetailsWithBase",0);
            wet.SetTextureScale("_DetailMap",new Vector2(22.157f,20.683f));
            wet.SetFloat("_DetailNormalScale",.458f);
            wet.SetFloat("_DetailAlbedoScale",.226f);
            wet.SetFloat("_DetailSmoothnessScale",.084f);
            HDMaterial.ValidateMaterial(wet);Save(wet);
            return wet;
        }
    }
}
