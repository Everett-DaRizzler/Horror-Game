using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Each cell is an authored plant community. Curved shoots are rasterised in
    // cohorts, with a folded lamina, stem, rachis and individual fruiting parts.
    // No opaque background colour, no imported artwork and no per-frame textures.
    internal sealed class MeadowAtlas
    {
        const int Side=256, Width=Side*4;
        readonly Color32[] colour=new Color32[Width*Width], tangent=new Color32[Width*Width], film=new Color32[Width*Width];
        readonly System.Random dice=new System.Random(7438161);
        int ox,oy;
        float R(float a,float b)=>a+(b-a)*(float)dice.NextDouble();
        static Color Tint(int r,int g,int b)=>new Color(r/255f,g/255f,b/255f,1);
        static Vector2 D(float a)=>new Vector2(Cos(a),Sin(a));
        static float Wave(int x,int y){
            unchecked{uint n=(uint)(x*12737+y*3719911);n^=n>>13;n*=0x85ebca6bu;n^=n>>15;return (n&255)/255f;}
        }

        // Two sloping faces meet in a vein just off the centre of each blade.
        void Stroke(Vector2 a,Vector2 b,float ra,float rb,Color tone,float gloss,bool flat=false)
        {
            var delta=b-a;float square=delta.sqrMagnitude;
            if(square<.0001f)return;
            Vector2 along=delta/Sqrt(square);
            float inv=1/square;
            float w=Max(ra,rb)+.65f;
            int x0=Max(5,FloorToInt(Min(a.x,b.x)-w)),x1=Min(Side-6,CeilToInt(Max(a.x,b.x)+w));
            int y0=Max(5,FloorToInt(Min(a.y,b.y)-w)),y1=Min(Side-6,CeilToInt(Max(a.y,b.y)+w));
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                float ax=x-a.x,ay=y-a.y;
                float t=Clamp01((ax*delta.x+ay*delta.y)*inv);
                float dx=ax-t*delta.x,dy=ay-t*delta.y;
                float r=LerpUnclamped(ra,rb,t);
                float d2=dx*dx+dy*dy;
                if(d2>(r+.41f)*(r+.41f))continue;
                float u=Clamp((dx*along.y-dy*along.x)/Max(r,.22f),-1,1);
                float alpha=Clamp01(r+.55f-Sqrt(d2));
                int index=ox+x+Width*(oy+y);
                if(alpha<.35f&&colour[index].a>140)continue;
                float fleck=Wave(x+ox,y+oy);
                float rib=Max(0,1-Abs(u-.07f)*7);
                float light=.89f+.18f*fleck+.116f*u+.131f*rib;
                if(!flat&&r>3)light+=.073f*Sin(y*.74f-Abs(u)*4.95f);
                float ao=.45f+.55f*Clamp01((y-18)/104f);
                var rgb=tone*(light*(.57f+.43f*ao));rgb.a=alpha;
                colour[index]=rgb;
                float fold=flat?.09f*u:.25f*u+.138f*Sign(u-.064f);
                tangent[index]=new Color(.5f+.5f*along.y*fold,.5f-.5f*along.x*fold,.97f,1);
                film[index]=new Color(0,ao,1,Clamp(gloss+.074f*fleck+.09f*rib,.32f,.89f));
            }
        }

        // A wind-bent shoot with independent blade width and curvature.
        void Limb(Vector2 a,Vector2 bend,Vector2 tip,float radius,Color baseColour,float shine,bool lobe=false)
        {
            Vector2 p=a;float r=lobe?.24f:radius;
            int pieces=lobe?12:9;
            for(int j=1;j<=pieces;j++){
                float t=(float)j/pieces,u=1-t;
                var q=u*u*a+2*t*u*bend+t*t*tip;
                float next=lobe?radius*Pow(Max(0,Sin(PI*t)),.62f)*(.92f+.18f*t):
                    radius*(1-.36f*t-.568f*t*t*t*t);
                Stroke(p,q,r,next,baseColour*(.74f+.45f*t),shine);
                p=q;r=next;
            }
        }

        void Panicle(Vector2 basePoint,float total,int style)
        {
            float az=R(-.39f,.39f);
            var up=new Vector2(Sin(az),Cos(az));var side=new Vector2(up.y,-up.x);
            var tip=basePoint+up*total;
            tip.y=Min(tip.y,239);tip.x=Clamp(tip.x,29,227);
            var baseColour=style==0?Tint(132,123,82):style==1?Tint(107,102,69):Tint(128,117,86);
            Limb(basePoint,new Vector2(basePoint.x+R(-16,16),(basePoint.y+tip.y)*.53f),tip,.92f,baseColour,.51f);
            int count=style==0?17:style==2?13:9;
            for(int k=0;k<count;k++){
                float t=k/(float)count;
                var begin=tip-up*((style==1?34:43)*(1-t));
                var lateral=side*(k%2==0?1:-1);
                float spread=R(3,style==2?17:style==1?5:8)*(1.22f-t*.78f);
                var seed=begin+up*R(3.2f,8.3f)+lateral*spread;
                var straw=Color.Lerp(baseColour,Tint(176,157,104),R(.06f,.47f));
                Stroke(begin,seed,.73f,.53f,straw,.4f);
                Stroke(seed,seed+up*R(2.5f,5.4f),R(.85f,1.68f),.27f,straw,.46f);
                if(style==2){
                    Stroke(seed-up*2,seed+lateral*R(3,5)+up*R(3,6),1.09f,.24f,straw*.86f,.47f);
                    Stroke(seed+up*2,seed-lateral*R(2,4)+up*R(4,9),.96f,.25f,straw,.36f);
                }
            }
        }

        void Grass(int type)
        {
            bool rank=type==2||type==4||type==6||type==10;
            bool golden=type==3||type==5||type==7;
            bool river=type==4||type==5;
            int count=rank?10:12;
            Color middle=golden?Tint(123,122,81):river?Tint(97,117,70):
                type==0?Tint(109,124,78):type==1?Tint(105,113,73):type==6?Tint(79,107,75):Tint(95,113,71);
            var shadow=Color.Lerp(middle,Tint(48,49,31),.39f);
            for(int row=0;row<3;row++){
                for(int s=0;s<count;s++){
                    float x=R(19,237);
                    float shape=1-.73f*Pow(Abs(x-128)/112,2);
                    float height=R(125,188)*(.938f-.191f*row)*shape;
                    if(rank)height*=1.12f;
                    int shoots=dice.Next(4,10);
                    float lay=R(-41,41)+(type==7?41:0);
                    var clump=Color.Lerp(shadow,middle,R(.14f,1.17f))*R(.78f,1.18f);
                    for(int b=0;b<shoots;b++){
                        var start=new Vector2(x+R(-7,7),R(1,28));
                        float top=height*R(.46f,1.20f);
                        float lean=R(-49,49)+lay;
                        var knee=new Vector2(Clamp(x+lean*.24f,11,245),Min(top*.87f+R(6,26),241));
                        var tip=new Vector2(Clamp(x+lean,7,249),Min(top*(1-Min(.49f,Abs(lean)*.0032f)),242));
                        if(b%5==1){tip.y*=.62f;knee.y*=1.17f;}
                        var shade=R(0,1)<(golden?.39f:.108f)?Tint(146,125,76):clump;
                        Limb(start,knee,tip,R(.87f,river?3.94f:rank?2.43f:1.94f),shade*R(.70f,1.22f),R(.39f,.681f));
                    }
                }
            }
            if(type==2||type==3||type==5||type==10)
                for(int i=0;i<(type==3?5:type==5?4:3);i++)Panicle(new Vector2(R(41,217),12),R(146,234),type%3);
        }

        void Clover(int type)
        {
            Grass(type==9?1:0);
            for(int j=0;j<31;j++){
                var p=new Vector2(R(41,219),R(3,27));float az=R(-.6f,.6f);
                var up=new Vector2(Sin(az),Cos(az));var side=new Vector2(up.y,-up.x);
                var tip=p+up*R(88,208);
                tip.x=Clamp(tip.x,29,227);
                var low=type==8?Tint(77,101,57):Tint(83,109,71);
                Limb(p,p+up*53,tip,1.31f,low,.42f);
                for(int f=0;f<7;f++){
                    var start=Vector2.Lerp(p,tip,.34f+f*.098f);
                    var tangent=side*(f%2==1?1:-1);
                    float reach=R(14,29)*(1.25f-.083f*f);
                    var col=Color.Lerp(low,Tint(138,142,78),R(0,.39f))*R(.65f,1.2f);
                    Limb(start,start+tangent*reach*.51f+up*R(6,19),start+tangent*reach+up*R(-3,12),R(3.8f,7.2f),col,R(.4f,.678f),true);
                }
                if(j%6==1){
                    var flower=type==8?Tint(164,154,135):Tint(142,109,124);
                    for(int f=0;f<15;f++){
                        var d=D(f*2.4f)*R(1.8f,6.2f);
                        Stroke(tip+d*.43f,tip+d+up*R(.2f,2.84f),1.8f,.91f,flower*R(.69f,1.31f),.53f);
                    }
                }
            }
        }

        void Dock(int kind)
        {
            for(int i=0;i<14;i++){
                var p=new Vector2(R(51,205),R(10,44));
                var mid=kind==11?Tint(75,112,70):kind==12?Tint(115,111,71):Tint(73,99,68);
                for(int s=0;s<7;s++){
                    float dx=R(-95,95),h=R(54,174);
                    var bend=new Vector2(Clamp(p.x+.32f*dx,22,234),h+R(-11,26));
                    var tip=new Vector2(Clamp(p.x+dx,17,239),Clamp(h+R(-53,61),27,242));
                    var green=Color.Lerp(mid,Tint(134,139,71),R(.06f,.43f))*R(.59f,1.07f);
                    float r=R(4,kind==11?18:10);
                    Limb(p,bend,tip,r,green,R(.44f,.673f),true);
                    Limb(p,bend,tip,.74f,green*1.27f,.43f);
                }
            }
        }

        void Paint()
        {
            var flat=new Color32(128,128,255,255);var matte=new Color32(0,196,255,103);
            for(int i=0;i<colour.Length;i++){tangent[i]=flat;film[i]=matte;colour[i]=new Color32(71,81,46,0);}
            for(int i=0;i<16;i++){
                ox=(i%4)*Side;oy=(i/4)*Side;
                if(i==8||i==9)Clover(i);
                else if(i<11)Grass(i);
                else if(i<14)Dock(i);
                else{
                    // Two narrow strips carry pigmentation for the individually
                    // modelled leaves and taller flower stalks in the nearest ring.
                    var mid=i==14?Tint(104,121,72):Tint(144,131,82);
                    for(int y=5;y<251;y++)for(int x=5;x<251;x++){
                        float t=(x-128)/123f;
                        float tone=.49f+.51f*Clamp01(y/168f)+.078f*t+.13f*Wave(x,y);
                        float rib=Exp(-Abs(t)*21);
                        int k=ox+x+Width*(oy+y);
                        var c=mid*(tone+.134f*rib+.037f*Sin(x*.61f));c.a=1;
                        colour[k]=c;tangent[k]=new Color(.5f+.122f*Sign(t),.49f,.97f,1);
                        film[k]=new Color(0,.62f+.38f*Clamp01(y/126f),1,.571f+.083f*rib);
                    }
                }
            }
            // Extrude colour by a texel. Empty pixels always retain zero coverage.
            for(int y=1;y<Width-1;y++)for(int x=1;x<Width-1;x++){
                int k=x+y*Width;if(colour[k].a!=0)continue;
                int p=colour[k-1].a>136?k-1:colour[k+1].a>136?k+1:
                    colour[k-Width].a>136?k-Width:colour[k+Width].a>136?k+Width:-1;
                if(p<0)continue;
                var copy=colour[p];copy.a=0;colour[k]=copy;
                tangent[k]=tangent[p];film[k]=film[p];
            }
        }

        static Texture2D Sheet(string name,Color32[] rgb,bool linear)
        {
            var tex=new Texture2D(Width,Width,TextureFormat.RGBA32,true,linear){
                name="Meadow • "+name,filterMode=FilterMode.Trilinear,anisoLevel=3,
                wrapMode=TextureWrapMode.Clamp,mipMapBias=-.26f};
            tex.SetPixels32(rgb,0);
            if(!linear){
                // Use coverage-weighted colour for lower detail. A slight, bounded
                // adjustment protects thin tips without swelling a distant patch.
                int size=Width;
                for(int level=1;size>1;level++){
                    int next=size/2;var raw=new Color32[next*next];var output=new Color32[next*next];
                    for(int y=0;y<next;y++)for(int x=0;x<next;x++){
                        int p=2*x+size*2*y;
                        var a=rgb[p];var b=rgb[p+1];var c=rgb[p+size];var d=rgb[p+size+1];
                        int alpha=a.a+b.a+c.a+d.a,l=x+y*next;
                        if(alpha==0){raw[l]=output[l]=a;continue;}
                        var pixel=new Color32(
                            (byte)((a.r*a.a+b.r*b.a+c.r*c.a+d.r*d.a)/alpha),
                            (byte)((a.g*a.a+b.g*b.a+c.g*c.a+d.g*d.a)/alpha),
                            (byte)((a.b*a.a+b.b*b.a+c.b*c.a+d.b*d.a)/alpha),
                            (byte)((alpha+2)/4));
                        raw[l]=pixel;
                        pixel.a=(byte)Min(255,RoundToInt(pixel.a*(1+.066f*Min(level,4))));
                        output[l]=pixel;
                    }
                    tex.SetPixels32(output,level);size=next;rgb=raw;
                }
            }
            tex.Apply(linear,true);Save(tex);return tex;
        }

        public Material Build()
        {
            Paint();
            var mat=new Material(Shader.Find("HDRP/Lit")){
                enableInstancing=true,name="Meadow • rain on bentgrass, rush, dock and vetch",renderQueue=2450};
            mat.SetColor("_BaseColor",Color.white);
            mat.SetTexture("_BaseColorMap",Sheet("swards, ligules and fruit",colour,false));
            mat.SetTexture("_NormalMap",Sheet("blade folds",tangent,true));
            mat.SetTexture("_MaskMap",Sheet("root shade and water",film,true));
            mat.SetFloat("_AlphaCutoffEnable",1);
            mat.SetFloat("_AlphaCutoff",.423f);
            mat.SetFloat("_NormalScale",.67f);
            mat.SetFloat("_DoubleSidedEnable",1);
            mat.SetFloat("_DoubleSidedNormalMode",2);
            mat.SetFloat("_SmoothnessRemapMin",.08f);
            mat.SetFloat("_SmoothnessRemapMax",.996f);
            mat.SetFloat("_MetallicRemapMax",0);
            mat.SetFloat("_MetallicRemapMin",0);
            mat.SetFloat("_EnableGeometricSpecularAA",1);
            HDMaterial.ValidateMaterial(mat);
            Save(mat);return mat;
        }
    }
}
