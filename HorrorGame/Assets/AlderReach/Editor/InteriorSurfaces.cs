using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class InteriorFabric
    {
        sealed partial class Studio
        {
            // A rift-sawn ribbon 3.84 m by 1.92 m. Every plank has its own stain,
            // terminal checks, scarf offsets, nail heads and changes in grain direction.
            static Dye Boards(float u,float v,float grit)
            {
                float row=v*14;
                int j=FloorToInt(row);
                float y=Frac(row);
                float shift=Rnd(j,810);
                float x=Frac(u+shift);
                float join=.284f+.416f*Rnd(1401,j);
                int k=x<join?j+91:j+122;
                float t=x<join?x:x-join,length=x<join?join:1-join;
                float d=Min(t,length-t),dy=Edge(y);
                float across=dy*54.85f;
                float braces=d*1536;
                float edge=Min(across,braces);
                float cut=Pulse(edge,.7f),round=Pulse(edge,1.84f);
                float nail=Pulse(braces-10,1.24f)*Pulse(across-7,1.18f);
                float hole=Pulse(braces-10,2.02f)*Pulse(across-7,1.92f);
                float end=Pulse(braces,13f);
                float stain=Rnd(k,5)-.5f;
                float stripe=Cloud(t,y,23,3,k+72);
                float check=Cloud(t,y,18,18,k+472);
                float warp=t*2*PI;
                float knotX=(t-length*(.14f+.71f*Rnd(k,98)))*27;
                float knotY=y-.19f-.61f*Rnd(k,651);
                float dist=knotX*knotX+knotY*knotY*3.34f;
                float knot=Exp(-12*dist)*Fade(.37f,.58f,Rnd(641,k));
                float angle=y+.116f*stripe+.031f*Sin(warp*1.21f)+knotY*knot*.52f;
                float arc=Sin((angle*6.5f+Cloud(t,y,6,5,k+3)*.6f)*2*PI);
                float fig=Cloud(t,angle,8,11,k+15);
                float pore=Cloud(t,y,85,29,k+45);
                float split=Fade(.34f,.544f,pore+.22f*fig+.155f*grit);
                float ray=Fade(.28f,.53f,check+.029f*arc)*end;
                float nicks=Fade(.39f,.561f,Cloud(t,y,71,19,k+156)+.277f*grit);
                float scuff=Cloud(u,v,8,10,521);
                float wear=Fade(.1f,.61f,scuff+.28f*grit+.21f*check);
                float value=.777f+.23f*stain+.175f*fig+.16f*pore+.072f*stripe+.029f*arc+.097f*grit;
                value-=.114f*split+.07f*ray+.28f*knot+.27f*cut+.096f*round+.32f*hole;
                value+=.31f*nail+.108f*wear+.112f*nicks;
                float gloss=.579f+.103f*stain+.116f*fig-.052f*pore-.207f*round-.211f*wear+.091f*nail+.162f*scuff;
                return new Dye(value,.032f*grit+.028f*pore+.032f*fig-.057f*split-.057f*knot-.134f*cut-.083f*round-.121f*hole,
                    gloss,1-.376f*round-.45f*cut-.28f*hole,.096f+.082f*stain-.063f*wear+.028f*fig);
            }
            static Dye Grain(float u,float v,float grit)
            {
                float warp=Cloud(u,v,4,3,61);
                float a=Edge(u-.626f)*5.7f,b=Frac(v-.114f)-.5f;
                float knot=Exp(-61*(a*a+3*b*b));
                float y=v+.084f*warp+.28f*knot*b;
                float lines=Sin((y*21.0f+.28f*N(u,y,13,6,19))*2*PI);
                float strip=Cloud(u,y,11,57,74);
                float pore=Cloud(u,y,43,124,32);
                float pattern=Cloud(u,y,7,23,82);
                float grain=Fade(.25f,.466f,pore+.311f*pattern+.23f*grit);
                float nicks=Fade(.448f,.579f,Cloud(u,v,23,51,91)+.36f*grit);
                float rub=Cloud(u,v,4,6,29);
                float v0=.78f+.197f*pattern+.148f*pore+.154f*strip+.113f*warp+.027f*lines+.071f*grit;
                v0+=.132f*nicks-.235f*knot-.13f*grain;
                return new Dye(v0,.025f*grit+.036f*strip+.02f*lines-.068f*grain-.064f*nicks,
                    .529f-.181f*grain+.108f*rub+.054f*pattern+.072f*strip-.267f*nicks,1-.17f*grain,.114f+.089f*pattern-.067f*rub);
            }
            static Dye Brick(float u,float v,float grit)
            {
                float row=v*8;
                return Glazed(u*4+(FloorToInt(row)%2)*.5f,row,grit,60,119);
            }
            static Dye Ceramic(float u,float v,float grit)=>Glazed(u*4,v*4,grit,120,120);
            static Dye Glazed(float x,float y,float grit,float a,float b)
            {
                int i=FloorToInt(x),j=FloorToInt(y);
                float tone=Rnd(i+501,j+781)-.5f;
                float u=Frac(x),v=Frac(y);
                float edge=Min(a*Edge(x),b*Edge(y));
                float mottling=Cloud(u,v,6,6,227+i+8*j);
                float fleck=Cloud(u,v,19,28,432+j+8*i);
                float grout=1-Fade(.53f,1.39f,edge+.41f*fleck);
                float shoulder=Pulse(edge,2.11f);
                float cook=Fade(.386f,.515f,.425f*grit+fleck);
                float value=.933f+.06f*tone+.049f*mottling+.031f*grit+.032f*fleck-.107f*cook;
                float gap=.474f+.116f*grit+.123f*fleck+.18f*mottling;
                float light=LerpUnclamped(value,gap,grout)-.056f*shoulder;
                Color pigment=new Color(light+.012f,light,light-.017f);
                if(a==b&&((i+j)&1)!=0){
                    var celadon=new Color(light*.636f,light*.721f,light*.704f);
                    pigment=Color.Lerp(celadon,pigment,grout);
                }
                return new Dye(pigment,
                    .012f*grit+.024f*mottling+.018f*fleck-.131f*shoulder-.113f*grout,
                    Lerp(.669f+.083f*fleck+.077f*mottling+.079f*tone,.213f,grout),
                    1-.311f*grout-.109f*shoulder);
            }
            static Dye Pegs(float u,float v,float grit)
            {
                float r=Sqrt(Edge(12*u)*Edge(12*u)+Edge(12*v)*Edge(12*v));
                float hole=1-Fade(.088f,.154f,r);
                float rim=Pulse(r-.152f,.042f);
                float fray=Cloud(u,v,19,59,537);
                float flake=Fade(.396f,.529f,fray+.332f*grit);
                float grime=Fade(.27f,.507f,Cloud(u,v,6,3,543)+.13f*grit);
                float board=.801f+.173f*grit+.184f*Cloud(u,v,11,8,527)+.117f*fray+.186f*flake-.172f*grime;
                return new Dye(board-.692f*hole+.097f*rim,.057f*grit-.342f*hole+.06f*rim-.062f*flake,.315f-.244f*hole,
                    1-.947f*hole,.051f);
            }
            static Dye Cladding(float u,float v,float grit)
            {
                float x=u*8;
                Dye grain=Grain(v,u,grit);
                float seam=Pulse(Edge(x),.017f),bead=Pulse(Edge(x)-.048f,.029f);
                float pit=Pulse(Edge(Frac(x)-.112f),.024f)*Pulse(Edge(v*2-.184f),.0072f);
                float variation=.157f*(Rnd(671,FloorToInt(x))-.5f);
                return new Dye(grain.pigment.g/255f+variation-.312f*seam+.031f*bead-.47f*pit,
                    grain.relief-.267f*seam+.06f*bead-.16f*pit,grain.packed.a/360f-.184f*seam,1-.63f*seam,.073f);
            }
            static Dye Cinder(float u,float v,float grit)
            {
                // Staggered cement block roughly sixteen by eight inches.
                float y=8*v;
                int j=FloorToInt(y);
                float x=4*u+(j%2)*.5f;
                int i=FloorToInt(x)%4;
                float age=Cloud(u,v,6,9,763);
                float sand=Cloud(u,v,114,132,311);
                float grain=Cloud(u,v,63,76,903);
                float joint=Min(Edge(x),Edge(y)*.5f);
                float d=joint+.018f*grain+.006f*grit;
                float mortar=1-Fade(.005f,.02f,d);
                float arris=Pulse(d-.026f,.009f);
                float pores=Fade(.35f,.56f,grain+.43f*grit+.24f*age);
                float scale=.763f+.121f*(Rnd(i+534,j)-.5f)+.154f*sand+.193f*grit+.159f*grain+.206f*age;
                float wash=Fade(.31f,.629f,Cloud(u,v,9,6,458)+.312f*sand);
                float tone=scale-.213f*pores-.137f*mortar+.047f*arris+.104f*wash;
                float depth=.052f*sand+.052f*grain+.046f*grit-.114f*mortar+.019f*arris-.147f*pores;
                return new Dye(tone,depth,.296f+.148f*age-.094f*pores,1-.341f*mortar-.299f*pores,.033f*age);
            }
            static Dye WorkshopFloor(float u,float v,float grit)
            {
                float oil=Cloud(u,v,7,6,702)+.147f*Cloud(u,v,53,46,712);
                float pores=Cloud(u,v,94,87,722);
                float sand=Cloud(u,v,23,19,738);
                float blot=Fade(.092f,.248f,oil+.124f*pores+.093f*sand+.081f*Cloud(u,v,4,7,636));
                float grain=Fade(.426f,.54f,pores+.581f*grit);
                float saw=Fade(.372f,.566f,Cloud(u,v,39,17,826)+.42f*grit);
                return new Dye(.756f+.183f*grit+.188f*pores+.14f*sand-.269f*blot-.21f*grain+.266f*saw,
                    (.073f*pores+.066f*grit-.096f*grain+.092f*saw)*(1-.81f*blot),.363f+.091f*pores+.533f*blot-.152f*saw,1-.28f*grain,.17f*saw);
            }

            // Running beads above a cool, slightly dusty sash. High relief stays local
            // to the meniscus. Beyond the droplets the view of the street stays legible.
            static Dye GlassLight(float u,float v,float grit)
            {
                float drops=0,lip=0,trace=0;
                for(int k=0;k<3;k++){
                    int size=k==0?19:k==1?51:88;
                    float x=u*size,y=v*size;
                    int i=FloorToInt(x),j=FloorToInt(y);
                    float weight=Rnd(i+417,j+47*k);
                    float dx=Frac(x)-.166f-.671f*Rnd(71+i,j+888);
                    float dy=Frac(y)-.22f-.58f*Rnd(342+i,j+99);
                    float rx=.037f+.075f*weight;
                    float ry=rx*(1.09f+.458f*Rnd(i+771,j));
                    float r=dx*dx/(rx*rx)+dy*dy/(ry*ry);
                    float drop=Sqrt(Max(0,1-r))*Fade(.33f,.634f,weight);
                    drops=Max(drops,drop);
                    lip=Max(lip,Pulse(r-1.03f,.43f)*Fade(.44f,.65f,weight));
                }
                for(int k=0;k<2;k++){
                    float x=u*19,y=v*3;
                    int i=FloorToInt(x),j=FloorToInt(y)-k;
                    float r=Rnd(i+341,(j+3)%3);
                    float t=y-j-.71f*Rnd(i+763,(j+3)%3);
                    if(r<.52f||t<0||t>1.01f)continue;
                    float dx=Frac(x)-.25f-.49f*Rnd(771+i,(j+3)%3)+Sin(t*22+i)*.032f+.011f*Sin(t*83+j);
                    trace=Max(trace,Pulse(dx,.035f)*(1-t));
                    drops=Max(drops,.71f*Pulse(dx,.071f)*Pulse(t-.027f,.024f));
                }
                float cool=Cloud(u,v,8,3,751);
                float value=.826f+.198f*drops+.183f*lip+.057f*cool+.089f*trace;
                return new Dye(value,.79f*drops-.15f*lip+.19f*trace,.93f+.067f*cool+.053f*drops,1,0,
                    .083f+.041f*cool+.394f*drops+.485f*lip+.197f*trace+.013f*grit);
            }

            static readonly Color Crimson=new Color(.49f,.223f,.156f);
            static readonly Color BrickRed=new Color(.388f,.119f,.094f);
            static readonly Color Blue=new Color(.131f,.187f,.194f);
            static readonly Color Flax=new Color(.789f,.623f,.394f);
            static readonly Color Ochre=new Color(.652f,.391f,.194f);
            static readonly Color Slate=new Color(.297f,.392f,.365f);
            // The motif is indexed in a grid of woven knots. Imperfect registration,
            // bands of differently dyed yarn and wear on the pile soften the borders.
            static Dye Rug(float u,float v,float grit,bool rose)
            {
                float slub=N(u,v,4,117,555),wear=Cloud(u,v,19,16,543);
                float x=Abs(2*Floor((u+.003f*N(u,v,8,7,19))*384+.5f)/384-1);
                float y=Abs(2*Floor((v+.006f*N(u,v,8,10,99))*256+.5f)/256-1);
                float edge=Min((1-x)*1.48f,1-y);
                float axis=(1-x)*1.48f<1-y?y:x*1.5f;
                float join=Abs(1-x)*1.5f+Abs(1-y);
                Color c=rose?BrickRed:Blue,accent=rose?Blue:BrickRed;
                if(edge<.224f){
                    float pearl=Edge(axis*7.4f);
                    float flower=Abs(edge-.125f)+.113f*pearl;
                    c=accent;
                    if(edge<.032f||edge>.194f||Abs(edge-.064f)<.013f)c=Crimson;
                    if(Abs(edge-.028f)<.008f||Abs(edge-.077f)<.008f||Abs(edge-.18f)<.012f||Abs(edge-.212f)<.007f)c=Flax;
                    if(edge>.078f&&edge<.174f){
                        if(flower<.044f)c=Ochre;
                        if(Abs(flower-.041f)<.009f)c=Flax;
                        if(flower<.022f)c=Slate;
                        if(Abs(flower-.073f)<.012f)c=Crimson;
                    }
                }else{
                    float d=Edge(x*3)*.5f+Edge(y*2);
                    float rosebud=Edge(x*1.5f)+Edge(y*2.0f);
                    if(rosebud<.327f)c=rose?Crimson:Slate;
                    if(Abs(rosebud-.245f)<.021f||d<.127f)c=Ochre;
                    if(d<.094f)c=Flax;
                    if(d<.058f)c=accent;
                    float lobes=x*1.51f+y+.02f*Sin(83*x)*Cos(62*y);
                    if(lobes<.529f||join<.838f){
                        float l=lobes<.529f?lobes:join-.312f;
                        c=accent;
                        if(l<.484f)c=Flax;
                        if(l<.462f)c=accent;
                        if(l<.426f&&l>.384f)c=Ochre;
                        if(l<.343f)c=rose?Crimson:Slate;
                        if(l<.223f)c=Flax;
                        if(l<.191f)c=accent;
                        if(l<.139f)c=Ochre;
                        if(l<.093f)c=BrickRed;
                        if(l<.041f||d<.04f)c=Flax;
                    }
                }
                float threads=.055f*Sin(494*v*PI)+.041f*Cos(576*u*PI)+grit*.19f;
                c=Color.Lerp(c,Flax,.12f+.123f*wear+.106f*slub)*(.91f+threads+.135f*wear+.108f*slub);
                c.a=1;
                return new Dye(c,threads*.64f+.041f*wear,.164f+grit*.057f);
            }
        }
    }
}