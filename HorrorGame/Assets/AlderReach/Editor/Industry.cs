using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Metres throughout. Local +Y is up, +Z follows the approach sightline.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] public static class Industry
    {
        static Material steel, iron, alloy, dark, oxide, moss, yellow, wall, gum, rubber, wood, lamp, yellow2;
        static Texture2D weatheredFinish;
        const float Tau = 2f * PI;
        static float Grain(float x,float y) => PerlinNoise(x+19.37f,y+37.28f);
        static Color32 Pixel(float r,float g,float b) => new Color32((byte)(255*Clamp01(r)),(byte)(255*Clamp01(g)),(byte)(255*Clamp01(b)),255);
        static void PaintWear()
        {
            // A repeatable paint skin shared by the galvanized steel, pipe jackets and rolling stock.
            const int size=384;
            weatheredFinish=new Texture2D(size,size,TextureFormat.RGBA32,true,false);
            weatheredFinish.name="Pitted and chalked enamel";
            weatheredFinish.filterMode=FilterMode.Trilinear;
            weatheredFinish.anisoLevel=4;
            var data=new Color32[size*size];
            var random=new System.Random(170331);
            for(int j=0;j<size;j++)
            for(int i=0;i<size;i++)
            {
                float u=(float)i/size,v=(float)j/size;
                float fine=(float)random.NextDouble();
                float baseTone=Grain(u*8,v*9),pore=Grain(u*63,v*72),speck=Grain(u*122,v*141);
                float d=Clamp01(38*Min(Min(u,v),Min(1-u,1-v)));
                float weather=(baseTone-.5f)*.28f+(pore-.5f)*.36f+(speck-.5f)*.21f;
                float s=.776f+d*weather*.50f+.063f*(fine-.5f);
                float rust=d*Clamp01((.31f*baseTone+.39f*pore+.19f*speck+.11f*fine-.687f)*11);
                float edge=Clamp01((.63f*pore+.37f*speck-.722f)*5)*d;
                s=Lerp(s,.956f,edge);
                data[i+j*size]=Pixel(Lerp(s,.89f,rust),Lerp(s,.45f,rust),Lerp(s,.241f,rust));
            }
            weatheredFinish.SetPixels32(data);weatheredFinish.Apply(true,false);Kit.Save(weatheredFinish);
        }
        static Material Weathered(Material source)
        {
            if(!weatheredFinish)PaintWear();
            Material mat=new Material(source){name=source.name+" · weathered"};
            mat.SetTexture("_BaseColorMap",weatheredFinish);
            Kit.Save(mat);
            return mat;
        }
        static void WashFacade(float left,float right,float bottom,float top,float z,bool chamber)
        {
            // Darkening follows cap runoff, lower-wall splash and visible construction joints.
            int width=chamber?1024:512,height=chamber?512:256;
            var map=new Texture2D(width,height,TextureFormat.RGBA32,true,false)
            {name=chamber?"Pump wall · runoff and lichen":"Relay hut · capillary stains",filterMode=FilterMode.Trilinear,anisoLevel=6};
            var data=new Color32[width*height];
            var random=new System.Random(chamber?264:968);
            for(int j=0;j<height;j++)
            for(int i=0;i<width;i++)
            {
                float u=(float)i/width,v=(float)j/height;
                float x=Lerp(left,right,u),y=Lerp(bottom,top,v);
                float sand=(float)random.NextDouble()-.5f;
                float pit=Grain(x*14,y*18)-.5f,large=Grain(x*1.67f,y*.85f)-.5f,patch=Grain(x*4.57f,y*3.6f)-.5f;
                float streak=Grain(7*x+.25f*patch,y*.53f),rill=Grain(38*x+pit*.31f,y*1.7f);
                float cap=Pow(v,2.45f)*(.38f+.73f*streak+.4f*rill);
                float floor=Pow(1-v,2.6f)*(.63f+.59f*streak);
                float moisture=cap+floor+large*.42f+patch*.34f+pit*.18f;
                if(chamber)
                {
                    float jet=Min(Abs(x+3.804f),Abs(x+6.42f));
                    moisture+=Clamp01(1.34f-jet)*Clamp01(1.71f-y)*(.26f+.33f*rill);
                }
                float damp=Clamp01(moisture);
                float mossCover=Clamp01((moisture+.47f*patch+.38f*pit+sand*.27f-.54f)*2.25f);
                float value=.735f+large*.219f+patch*.13f+pit*.19f+sand*.141f-.281f*damp;
                if(!chamber)mossCover*=.61f;
                data[i+j*width]=Pixel(value-.097f*mossCover,value+.015f-.055f*mossCover,value-.011f-.235f*mossCover);
            }
            map.SetPixels32(data);map.Apply(true,false);Kit.Save(map);
            var m=new Material(M("999b96","concrete",.45f)){name=map.name};
            m.SetTexture("_BaseColorMap",map);Kit.Save(m);
            void Strip(float x0,float x1,float y0,float y1)
            {
                Panel(V(x0,y1,z),V(x1,y1,z),V(x1,y0,z),V(x0,y0,z),m,(x0-left)/(right-left),(y1-bottom)/(top-bottom),(x1-x0)/(right-left),(y0-y1)/(top-bottom));
            }
            if(chamber)
            {
                Strip(left,-.53f,bottom,top);Strip(.518f,right,bottom,top);
                Strip(-.53f,.518f,2.195f,top);Strip(-.53f,.518f,bottom,-.001f);
            }
            else
            {
                // A one-piece runoff decal here would close the doorway, including its collider.
                Strip(left,5.128f,bottom,top);Strip(6.172f,right,bottom,top);
                Strip(5.128f,6.172f,2.42f,top);
            }
        }
        static void Palette()
        {
            steel=M("69736f","metal",.49f,.31f); iron=M("3c4140","metal",.42f,.31f);
            alloy=M("a9b1ac","metal",.55f,.38f); dark=M("1c211d","rubber",.21f);
            oxide=M("885130","metal",.37f,.2f); moss=M("454926","grass",.47f);
            yellow=M("d6972d","paint",.52f,.18f); yellow2=M("896024","paint",.47f,.1f);
            wall=M("888982","concrete",.5f); gum=M("49685b","metal",.52f,.18f);
            rubber=M("242627","rubber",.37f);wood=M("785844","wood",.38f);
            lamp=Glow("ffbc69",540);
        }

        static float F(float a,float b) => Random.Range(a,b);
        static void B(float x,float y,float z,float w,float h,float d,Material m,float ry=0)
            => Box(V(x,y,z),V(w,h,d),m,V(0,ry,0));
        static void C(float x,float y,float z,float r,float h,Material m,int n=10)
            => Rod(V(x,y-h*.5f,z),V(x,y+h*.5f,z),r,m,n);
        static void Z(float x,float y,float z,float r,float d,Material m,int n=12)
            => Rod(V(x,y,z-d*.5f),V(x,y,z+d*.5f),r,m,n);
        static void X(float x,float y,float z,float r,float w,Material m,int n=12)
            => Rod(V(x-w*.5f,y,z),V(x+w*.5f,y,z),r,m,n);
        static void Cable(float r,Material m,params Vector3[] p)
        {
            for(int i=1;i<p.Length;i++) Rod(p[i-1],p[i],r,m,8);
        }
        static void Loop(Vector3 c, Vector3 a, Vector3 b, float rad, Material m, int n=14)
        {
            var p=c+a;
            for(int i=1;i<=n;i++)
            {
                float t=Tau*i/n; var q=c+a*Cos(t)+b*Sin(t);
                Rod(p,q,rad,m,6);p=q;
            }
        }
        static void Fleck(float x,float y,float z,float r,float h,Material m)
        {
            // Thin torn patch laid over the front of an upright surface.
            int parts=Abs(h)>.08f?6:2;
            float width=r,centre=x;
            for(int j=0;j<parts;j++)
            {
                var a=V(centre-width,y-h*j/parts,z);var b=V(centre+width,y-h*j/parts,z);
                width=F(.41f,1.03f)*r*(1-.84f*(j+1)/parts);
                centre+=F(-.29f,.29f)*r;
                Quad(a,b,V(centre+width,y-h*(j+1)/parts,z),V(centre-width,y-h*(j+1)/parts,z),m);
            }
        }
        static void Runoff(float x,float y,float z,float rx,float rz,Material m)
        {
            // Wet depressions have broken perimeters, merged at the low point.
            const int n=23;
            Vector3 left=V(x-.003f,y,z+rz),right=V(x+.003f,y,z+rz);
            float phase=F(0,Tau);
            for(int i=1;i<=n;i++)
            {
                float t=(float)i/n,sz=z+rz*(1-2*t);
                float width=.003f+rx*Sin(t*PI)*(.97f+.122f*Sin(t*19+phase));
                float mid=x+rx*.169f*Sin(t*12+phase);
                var a=V(mid-width*F(.714f,1.17f),y,sz);
                var b=V(mid+width*F(.716f,1.192f),y,sz);
                Panel(left,right,b,a,m,x*.19f,2*rz*(i-1)*.36f/n,rx*.73f,2*rz*.36f/n);
                left=a;right=b;
            }
        }
        static void Corrode(float x,float y,float z,float w,float h,int count)
        {
            for(int j=0;j<count;j++)
            {
                float px=x+F(-.48f,.48f)*w, py=y+F(-.48f,.48f)*h, r=F(.004f,.026f);
                Fleck(px,py,z,r,F(.4f,2)*r,oxide);
                if(j%5==0)Fleck(px,py,z-.0004f,r*.3f,F(.04f,.18f),oxide);
            }
        }
        // Local Z looks out of the web, the other two axes lie on its surface.
        static void FlangeWear(Vector3 origin,Vector3 along,Vector3 across,Vector3 normal,float length,float width,int clusters)
        {
            Material bright=M("a77343","metal",.38f,.16f);
            Material darkStain=M("544335","metal",.47f,.18f);
            Material lightEdge=M("9b9f8e","paint",.48f,.21f);
            for(int i=0;i<clusters;i++)
            {
                float u=F(.025f,length-.025f),v=F(-width*.48f,width*.48f);
                if(i%2==0)v=(i%4==0?1:-1)*width*.464f;
                float size=F(.003f,.021f);
                var at=origin+along*u+across*v+normal*.0011f;
                for(int j=0;j<5;j++)
                {
                    float r=size*F(.37f,1f);
                    var p=at+along*F(-1.7f,1.7f)*size+across*F(-.68f,.68f)*size+normal*(.00009f*j);
                    var a=p-along*r;var b=p+across*r*.73f;var c=p+along*r*F(.3f,1.52f);var d=p-across*r*.89f;
                    Quad(a,b,c,d,j==0?bright:j%2==1?darkStain:oxide);
                    if(j==2)Tri(a,b,b+across*.002f,lightEdge);
                }
                if(i%6==0)Tri(at,at+across*size*.52f,at-along*F(.049f,.161f),darkStain);
            }
        }
        static void Leaves(float x,float y,float z,float w,float d,int count)
        {
            Material dry=M("b0753b","leaf",.38f), damp=M("674326","leaf",.5f), tan=M("998147","leaf",.62f);
            for(int i=0;i<count;i++)
            {
                float a=F(0,Tau), l=F(.035f,.09f);
                Vector3 p=V(x+w*F(-.5f,.5f),y+F(.001f,.005f),z+d*F(-.5f,.5f));
                Vector3 u=V(Cos(a),0,Sin(a))*l,v=V(-Sin(a),0,Cos(a))*l;
                var mat=i%3==0?dry:i%3==1?damp:tan;
                Quad(p-u*.64f,p+v*.46f,p+u+V(0,.009f,0),p-v*.46f,mat);
                Quad(p+u*.3f,p-v*.69f-u*.19f+V(0,.007f,0),p-u*.46f,p+v*.71f-u*.22f,mat);
            }
        }

        public static void Truss()
        {
            Palette();
            PaintWear();
            var jade=Weathered(M("728779","metal",.57f,.24f));
            var patina=Weathered(M("596a5d","metal",.52f,.2f));
            var curb=M("747971","concrete",.65f);
            var tarmac=M("464747","asphalt",.82f);
            var zinc=Weathered(M("aab1af","metal",.62f,.34f));
            Group("03 / River span · deck, expansion joints and piers");
            B(0,-.25f,0,13.62f,.43f,100,wall);
            B(0,-.02f,0,9,.04f,100,tarmac);
            for(int i=-1;i<=1;i+=2)
            {
                B(i*.117f,.002f,0,.109f,.003f,100,yellow);
                B(i*4.23f,.002f,0,.1f,.003f,100,curb);
                B(i*5.64f,.056f,0,2.28f,.208f,100,curb);
                B(i*4.83f,.245f,0,.67f,.17f,100,patina);
                B(i*4.83f,.33f,0,.705f,.038f,100,jade);
                for(int k=0;k<210;k++)C(i*5.031f,.359f,-49.6f+k*.47f,.024f,.022f,patina,7);
                B(i*4.83f,-.77f,0,.44f,.8f,100,iron);
                B(i*4.83f,-1.18f,0,.69f,.085f,100,steel);
                B(0,-.94f,i*49.2f,13.7f,1.26f,1.6f,wall);
                for(int k=-1;k<=1;k++)B(k*4.87f,-5.4f,i*49.2f,1.45f,8,1.5f,wall);
                for(int j=-49;j<50;j+=3) B(i*5.64f,.1603f,j,2.25f,.001f,.014f,iron);
            }
            for(int j=-45;j<=45;j+=15) B(0,.003f,j,8.99f,.004f,.039f,steel);

            for(int s=-1;s<=1;s+=2)
            {
                float x=s*4.84f;
                Group("03 / "+(s>0?"North":"South")+" built-up lattice");
                B(x,7.23f,0,.32f,.46f,100,patina);
                for(int j=-50;j<=50;j+=10)
                {
                    bool detail=s>0 && j>=-10 && j<=20;
                    B(x,3.69f,j,.365f,6.75f,.271f,patina);
                    for(int f=-1;f<=1;f+=2)
                    {
                        B(x,3.73f,j+.154f*f,.55f,6.8f,.046f,jade);
                        B(x+.25f*f,3.73f,j,.047f,6.8f,.4f,jade);
                        if(j<50)B(x,7.22f+.242f*f,j+5,.51f,.06f,10,jade);
                    }
                    B(x,.395f,j,.78f,.097f,.81f,jade);
                    B(x,1.02f,j,.53f,1.19f,.372f,jade);
                    B(x,6.92f,j,.59f,.98f,.48f,jade);
                    for(int f=-1;f<=1;f+=2)
                    {
                        for(int q=-1;q<=1;q++)C(x+f*.324f,.478f,j+q*.31f,.036f,.081f,iron,6);
                        if(detail)
                        {
                            for(int k=0;k<33;k++)
                            {
                                float y=.55f+k*.19f;
                                Z(x+f*.19f,y,j-(y<1.62f?.204f:.192f),.024f,.043f,patina,8);
                                X(x+.284f,y,j+f*.094f,.021f,.042f,patina,8);
                            }
                        }
                    }
                    if(detail)
                    {
                        Corrode(x,1.02f,j-.188f,.505f,1.09f,36);
                        Corrode(x,3.93f,j-.179f,.52f,4.5f,47);
                        // Manganese stains under the rivets on the walkway side of the flange.
                        Push(V(x+.275f,0,j),V(0,-90,0));
                        Corrode(0,2.103f,-.001f,.352f,3.325f,63);
                        Pop();
                    }
                    if(j>=50)continue;
                    B(0,-.615f,j,13.32f,.47f,.26f,iron);
                    if(s==-1)
                    {
                        B(0,7.11f,j,9.7f,.36f,.3f,patina);
                        // The shorter lateral braces restrain the upper chords.
                        B(0,6.69f,j,9.7f,.108f,.154f,jade);
                        for(int bay=0;bay<18;bay++)
                        {
                            float x0=-4.72f+.524f*bay;
                            Beam(V(x0,bay%2==0?6.687f:7.04f,j),V(x0+.524f,bay%2==0?7.04f:6.687f,j),.053f,.074f,jade);
                        }
                        for(int f=-1;f<=1;f+=2)
                        {
                            Beam(V(f*4.83f,7.3f,j),V(-f*4.83f,7.3f,j+10),.117f,.19f,jade);
                            Beam(V(f*4.8f,5.7f,j),V(f*3.1f,7,j),.207f,.194f,jade);
                        }
                    }
                    for(int f=-1;f<=1;f+=2)
                    {
                        float z=j+5;
                        Vector3 a=V(x,7.04f,z+5*f),b=V(x,.46f,z);
                        Beam(a,b,.29f,.32f,patina);
                        for(int h=-1;h<=1;h+=2)
                        {
                            var v=V(h*.172f,0,0);
                            Beam(a+v,b+v,.44f,.043f,jade);
                        }
                        if(s>0 && j>=-10 && j<20)
                        {
                            var normal=Vector3.Cross(Vector3.right,(a-b).normalized)*.123f;
                            if(j<10)
                            {
                                FlangeWear(b+V(.1935f,0,0),(a-b).normalized,normal.normalized,Vector3.right,(a-b).magnitude,.42f,j<0?114:39);
                                var webNormal=(normal.z<0?normal:-normal).normalized;
                                FlangeWear(b+webNormal*.145f,(a-b).normalized,Vector3.right,webNormal,(a-b).magnitude,.29f,j<0?57:27);
                            }
                            for(int k=1;k<38;k++)
                            {
                                Vector3 p=Vector3.Lerp(a,b,k/38f)+V(.191f,0,0);
                                for(int h=-1;h<=1;h+=2)
                                {
                                    Vector3 bolt=p+normal*h;
                                    if(j==-10)
                                    {
                                        X(bolt.x+.004f,bolt.y,bolt.z,.026f,.007f,k%4==0?oxide:jade,10);
                                        Ball(bolt+V(.008f,0,0),V(.039f,.046f,.046f),patina);
                                    }
                                    else Rod(bolt,bolt+V(.024f,0,0),.023f,patina,8);
                                }
                            }
                        }
                    }
                    B(x,.554f,j+5,.61f,.42f,.79f,jade);
                    for(int h=-1;h<=1;h+=2)
                    {
                        float xx=x+.224f*h;
                        Quad(V(xx,.344f,j+4.18f),V(xx,.344f,j+5.82f),V(xx,1.232f,j+5.579f),V(xx,1.232f,j+4.421f),patina);
                        if(detail)for(int k=-3;k<=3;k++)
                        {
                            X(xx,.794f,j+5+k*.181f,.028f,.062f,iron,8);
                            X(xx,1.137f,j+5+k*.161f,.028f,.062f,iron,8);
                        }
                    }
                }
                Group("03 / "+(s>0?"North":"South")+" galvanized handrail");
                x=s*6.65f;
                B(x,.289f,0,.055f,.073f,100,steel);
                B(x,1.197f,0,.083f,.092f,100,zinc);
                Z(x,1.265f,0,.062f,100,zinc,12);
                for(int j=0;j<=50;j++)
                {
                    float z=-50+j*2;
                    B(x,.736f,z,.114f,1.154f,.119f,zinc);
                    B(x,.183f,z,.268f,.046f,.271f,steel);
                    Z(x,1.261f,z,.076f,.107f,alloy);
                    if(s>0 && Abs(z)<17)
                    {
                        X(x-.064f,1.18f,z,.026f,.046f,steel,6);
                        for(int q=-1;q<=1;q+=2)C(x-.097f,.225f,z+q*.089f,.018f,.045f,iron,6);
                    }
                    if(j<50)for(int k=1;k<13;k++)B(x,.733f,z+k/13f*2,.031f,.868f,.031f,zinc);
                }
                if(s>0)
                {
                    FlangeWear(V(x-.044f,1.191f,-5.6f),V(0,0,1),V(0,1,0),V(-1,0,0),12,.083f,75);
                    for(int k=0;k<24;k++)
                    {
                        float z=F(-4.9f,7.5f);
                        Z(x,1.265f,z,.063f,F(.013f,.061f),k%3==0?oxide:steel,12);
                    }
                }
            }
            Group("03 / Water stains, leaf litter and interrupted tracks");
            var mud=M("463324","dirt",.36f);
            var wetWalk=M("737771","concrete",.81f,.045f);
            for(int i=0;i<22;i++)
                Runoff(F(5.42f,6.29f),.1611f+i*.000013f,F(-3.66f,12),F(.038f,.178f),F(.09f,.467f),wetWalk);
            FlangeWear(V(4.83f,.349f,-5.13f),V(0,0,1),Vector3.right,V(0,1,0),7.23f,.664f,143);
            for(int j=-42;j<50;j+=8)
            {
                float x=6.363f,z=j-.17f;
                B(x,.163f,z,.28f,.006f,.581f,iron);
                B(x,.167f,z,.24f,.004f,.535f,dark);
                for(int k=-5;k<=5;k++)B(x,.172f,z+k*.047f,.248f,.009f,.018f,steel);
                B(x,.175f,z,.021f,.007f,.558f,steel);
                for(int h=-1;h<=1;h+=2) C(x,.172f,z+h*.272f,.009f,.01f,alloy,6);
            }
            for(int i=0;i<4;i++)
            {
                float x=5.75f+.145f*i+(i%2==0?-.04f:.06f);
                float z=-2.77f+.82f*i;
                var p=V(x,.164f,z);
                for(int t=-1;t<=1;t++)
                {
                    var axis=V(.029f+t*.083f,0,.211f-.061f*Abs(t));
                    var side=V(.018f,0,-.006f*t);
                    Quad(p-side,p+axis*.68f-side*.74f,p+axis,p+side,mud);
                    for(int j=0;j<3;j++)B(x+F(-.14f,.14f),.1642f,z+F(-.07f,.11f),.015f,.002f,.021f,mud,F(0,90));
                }
                B(x,.163f,z-.01f,.069f,.004f,.11f,mud,14);
            }
            Leaves(5.25f,.161f,3,.55f,14,88);Leaves(6.34f,.161f,1,.278f,10,27);
        }

        static void Forklift()
        {
            var enamel=Weathered(M("e59b2f","paint",.43f,.05f));
            var tire=M("222322","rubber",.39f);
            var leather=M("393836","rubber",.44f);
            var red=Glow("d54721",38);
            // Industrial counterbalance lift. Local -Z is the mast end.
            B(0,.432f,.06f,1.03f,.331f,2.17f,iron);
            B(0,.666f,.11f,1.074f,.359f,2.04f,enamel);
            B(0,.872f,.57f,1.058f,.238f,.97f,enamel);
            B(0,.783f,1.1f,.9f,.37f,.156f,yellow2);
            for(int s=-1;s<=1;s+=2)
            {
                for(int k=0;k<2;k++)
                {
                    float z=k==0?-.764f:.799f;
                    float r=k==0?.348f:.273f;
                    X(.495f*s,r,z,r,.232f,tire,24);
                    X(.604f*s,r,z,r*.643f,.041f,iron,22);
                    X(.631f*s,r,z,r*.453f,.031f,steel,16);
                    X(.65f*s,r,z,r*.255f,.046f,iron,12);
                    for(int j=0;j<7;j++)
                    {
                        float a=j*Tau/7;
                        X(.665f*s,r+Sin(a)*r*.368f,z+Cos(a)*r*.368f,.013f,.03f,alloy,6);
                    }
                    for(int j=0;j<24;j++)
                    {
                        float a=j*Tau/24;
                        Box(V(.495f*s,r+Cos(a)*r,z+Sin(a)*r),V(.222f,.018f,.041f),tire,V(a*Rad2Deg,0,0));
                    }
                }
                B(.536f*s,.759f,-.755f,.174f,.075f,.721f,enamel);
                // Cast guards follow the tire rather than a square wheel arch.
                for(int j=0;j<10;j++)
                {
                    float a=-1.044f+.208f*j,b=a+.208f;
                    Beam(V(.57f*s,.348f+.397f*Cos(a),-.764f+.397f*Sin(a)),
                         V(.57f*s,.348f+.397f*Cos(b),-.764f+.397f*Sin(b)),.032f,.137f,enamel);
                }
                for(int j=0;j<18;j++)
                {
                    float t=j*Tau/18;
                    float y=.348f+.282f*Cos(t),z=-.764f+.282f*Sin(t);
                    X(.614f*s,y,z,.007f,.012f,leather,6);
                }
                B(.471f*s,.564f,-.118f,.25f,.056f,.52f,steel);
                for(int j=0;j<8;j++)B(.581f*s,.599f,-.318f+.055f*j,.112f,.016f,.017f,iron);
                B(.489f*s,.723f,-.16f,.157f,.047f,.421f,tire);
                Rod(V(.54f*s,1.758f,-.55f),V(.702f*s,1.843f,-.583f),.014f,steel);
                B(.705f*s,1.873f,-.584f,.131f,.192f,.046f,dark,16*s);
                B(.705f*s,1.873f,-.606f,.116f,.155f,.013f,steel,16*s);
                B(.434f*s,.92f,.44f,.059f,.057f,.878f,iron);
                for(int j=0;j<6;j++)B(.544f*s,.847f,.36f+j*.053f,.023f,.105f,.021f,iron);
                B(.512f*s,.97f,.929f,.09f,.081f,.221f,red);
                Beam(V(.499f*s,.69f,-.68f),V(.496f*s,2.095f,-.493f),.066f,.075f,iron);
                B(.49f*s,1.508f,.751f,.077f,1.142f,.081f,iron);
                B(.498f*s,2.146f,.125f,.066f,.094f,1.39f,iron);
                B(.451f*s,2.018f,-.544f,.16f,.133f,.133f,steel);
                B(.451f*s,2.018f,-.62f,.121f,.091f,.02f,Glow("fde0ae",26));
                B(.46f*s,2.028f,-.639f,.008f,.09f,.014f,steel);
                B(.44f*s,2.028f,-.639f,.008f,.09f,.014f,steel);
                B(.437f*s,1.183f,.051f,.057f,.029f,1.104f,iron);
                B(.516f*s,.731f,.122f,.026f,.163f,.36f,steel);
                B(.522f*s,.736f,.141f,.024f,.141f,.321f,dark);
                C(.48f*s,1.877f,.756f,.052f,.124f,steel);
                B(.49f*s,1.267f,.757f,.082f,.22f,.087f,yellow);
                B(.397f*s,1.121f,-1.199f,.121f,2.082f,.161f,steel);
                B(.421f*s,1.492f,-1.31f,.014f,1.014f,.014f,alloy);
                Z(.4f*s,1.938f,-1.323f,.04f,.053f,alloy,8);
                Z(.4f*s,.751f,-1.323f,.039f,.053f,alloy,8);
                C(.31f*s,1.296f,-1.269f,.01f,1.287f,alloy,6);
                for(int j=0;j<19;j++)C(.31f*s,.714f+.067f*j,-1.269f,.016f,.049f,iron,6);
                B(.334f*s,1.209f,-1.147f,.027f,1.825f,.054f,alloy);
                B(.411f*s,1.122f,-1.29f,.173f,2.079f,.031f,iron);
                B(.281f*s,.426f,-1.498f,.129f,.751f,.081f,iron);
                B(.281f*s,.069f,-2.058f,.128f,.052f,1.169f,steel);
                Box(V(.281f*s,.053f,-2.697f),V(.128f,.019f,.14f),alloy,V(-12,0,0));
                B(.449f*s,.827f,-1.479f,.039f,.557f,.039f,steel);
                C(.238f*s,.813f,-1.16f,.049f,1.211f,iron);
                C(.238f*s,1.641f,-1.162f,.025f,.514f,alloy);
                Cable(.018f,rubber,V(.181f*s,.54f,-1.31f),V(.217f*s,1.831f,-1.328f),V(.232f*s,1.972f,-1.22f),V(.232f*s,1.938f,-1.04f),V(.201f*s,.511f,-.944f));
            }
            for(int i=0;i<9;i++)B(-.388f+i*.096f,.84f,-1.47f,.019f,.541f,.024f,steel);
            for(float y=.244f;y<=1.12f;y+=.282f)B(0,y,-1.429f,1.019f,.068f,.101f,steel);
            B(0,2.038f,-1.19f,.91f,.112f,.101f,iron);
            for(int i=0;i<6;i++)B(0,2.157f,-.503f+i*.247f,1,.062f,.061f,iron);
            B(0,2.20f,.143f,1.113f,.037f,1.424f,enamel);
            B(0,.997f,.303f,.552f,.153f,.493f,leather);
            for(int j=0;j<6;j++)Box(V(0,1.112f+.054f*j,.444f+j*.011f),V(.44f,.038f,.071f),tire,V(11,0,0));
            B(0,1.116f,.92f,.857f,.243f,.34f,iron);
            X(0,1.246f,.921f,.144f,.719f,alloy,20);
            for(int i=-1;i<=1;i+=2)
            {
                X(i*.243f,1.246f,.921f,.153f,.051f,iron,20);
                X(i*.369f,1.246f,.921f,.114f,.026f,steel,18);
            }
            X(-.431f,1.246f,.921f,.043f,.107f,oxide,8);
            Cable(.015f,dark,V(-.478f,1.24f,.921f),V(-.514f,1.146f,1.006f),V(-.426f,.957f,.89f));
            Box(V(0,1.294f,.549f),V(.534f,.527f,.137f),leather,V(11,0,0));
            Rod(V(0,.793f,-.688f),V(0,1.238f,-.402f),.04f,iron);
            Loop(V(0,1.235f,-.4f),V(.171f,0,0),V(0,-.107f,.132f),.017f,tire);
            for(int j=0;j<3;j++)
            {
                var at=V(.279f+j*.054f,1.143f+j*.033f,-.069f);
                Rod(V(at.x,.864f,-.153f),at,.014f,alloy); Ball(at,V(.043f,.06f,.043f),rubber);
            }
            C(.31f,2.26f,.581f,.075f,.083f,iron);
            C(.31f,2.349f,.581f,.064f,.111f,lamp);
            B(0,.881f,1.186f,.495f,.12f,.011f,dark);
            Push(V(.544f,.66f,.394f),V(0,-90,0));
            Corrode(0,0,-.001f,.768f,.28f,47);
            Pop();
            Push(V(-.544f,.66f,.394f),V(0,90,0));
            Corrode(0,0,-.001f,.768f,.28f,47);
            Pop();
            for(int i=0;i<6;i++)B(0,.837f+.016f*i,1.197f,.441f,.007f,.013f,steel);
        }
        static void Logs(float x,float z,int rows,int cols,bool close)
        {
            Material[] bark={M("473329","bark",.63f),M("382a23","bark",.56f),M("5e4535","bark",.59f)};
            Material[] end={M("c49465","wood",.51f),M("b68356","wood",.41f),M("deac79","wood",.45f)};
            var rings=M("a8794b","wood",.41f);
            var pith=M("e0ae78","wood",.33f);
            for(int k=0;k<2;k++)B(x,.088f,z+1.1f+k*4.8f,cols*.55f,.176f,.19f,wood);
            for(int h=-1;h<=1;h+=2)
            for(int i=0;i<2;i++)
            {
                float px=x+h*(cols*.266f+.054f),pz=z+1.1f+i*4.8f;
                B(px,.879f,pz,.101f,1.695f,.104f,steel);
                B(px,.195f,pz,.165f,.351f,.164f,iron);
                B(px,1.586f,pz,.107f,.163f,.115f,yellow2);
            }
            for(int j=0;j<rows;j++)
            for(int k=0;k<cols-(j%2);k++)
            {
                float xx=x+(k-(cols-1)*.5f)*.536f+(j%2)*.268f;
                float y=.443f+j*.456f;
                float r=F(.246f,.282f), start=z+F(-.431f,.293f);
                var m=bark[(k+j*2)%3];
                Cone(V(xx,y,start),V(xx+.028f*Sin(k*3f),y+.018f*Cos(j*7f),start+7.32f),r,r*(.94f+.041f*Sin(j+2*k)),m,close?32:11);
                Z(xx,y,start-.004f,r-.021f,.014f,end[(j+k)%3],close?32:11);
                if(!close)continue;
                float x1=xx+F(-.029f,.029f),y1=y+F(-.027f,.027f);
                if(k>=cols-3)
                {
                    var heart=V(x1,y1,start-.013f);
                    float twist=F(0,Tau),radial=F(.011f,.019f);
                    for(float ring=.021f;ring<r-.058f;ring+=F(.67f,1.35f)*radial)
                    {
                        float line=F(.0012f,.0037f);
                        var ink=F(0,1)<.31f?pith:rings;
                        for(int k2=0;k2<29;k2++)
                        {
                            float u=k2*Tau/29,v=(k2+1)*Tau/29;
                            Vector3 Radius(float t)=>V(Cos(t),Sin(t)*.97f,0)*(1+.028f*Sin(3*t+twist)+.014f*Sin(7*t));
                            var a=Radius(u);var b=Radius(v);
                            if(F(0,1)>.093f)Quad(heart+a*ring,heart+b*ring,heart+b*(ring+line),heart+a*(ring+line),ink);
                        }
                    }
                    Z(x1,y1,start-.014f,F(.008f,.017f),.008f,rings,11);
                }
                for(int a=0;a<9;a++)
                {
                    float t=F(0,Tau);
                    float l=F(.05f,.163f);
                    var v=V(Cos(t),Sin(t),0);
                    if(a<2)
                    {
                        var h=V(xx,y,start-.016f)+v*r;
                        var tip=V(x1,y1,start-.016f)+v*l;
                        var branch=Vector3.Lerp(tip,h,.58f)+V(F(-.011f,.011f),F(-.007f,.007f),0);
                        Cable(.0021f,m,tip,branch,h);
                        Rod(branch,tip+V(-v.y*.033f,v.x*.033f,0),.0013f,m,4);
                    }
                    var q=V(xx,y,start)+v*r;
                    Rod(q,q+V(0,0,F(1,5)),F(.006f,.018f),bark[(k+a)%3],5);
                }
                for(int seg=0;seg<12;seg++)
                {
                    float t=F(0,Tau),a=F(.068f,.179f);
                    var q=V(xx,y,start-.016f); var axis=V(Cos(t),Sin(t),0);
                    var e=V(Cos(t+a),Sin(t+a),0);
                    var rim=V(Cos(t+a*.49f),Sin(t+a*.49f),0);
                    Tri(q+axis*(r-.008f),q+rim*(r-F(.021f,.047f)),q+e*(r-.019f),m);
                    if(seg%3==0)Rod(q+rim*(r-.012f),q+rim*(r-.018f)+V(0,0,-F(.033f,.108f)),F(.002f,.009f),bark[seg%3],4);
                }
            }
        }
        static void Boards(float x,float y,float z,int n)
        {
            var pine=M("bc9468","wood",.44f);
            for(int i=0;i<n;i++)
            {
                B(x,y+.039f+i*.081f,z,1.403f,.073f,4.113f,pine);
                for(int j=0;j<6;j++)B(x-.58f+.235f*j,y+.038f+i*.081f,z-2.063f,.228f,.075f,.019f,(i+j)%4==1?wood:pine);
            }
            for(int i=-1;i<=1;i+=2)B(x,y+n*.04f,z+i*1.47f,1.418f,.081f*n+.006f,.039f,iron);
        }
        static void Hood(float x,float y,float z,float stem,float power)
        {
            C(x,y+stem*.5f,z,.025f,stem,iron);
            C(x,y,z,.121f,.171f,steel);
            C(x,y-.084f,z,.23f,.053f,steel,16);
            C(x,y-.119f,z,.333f,.042f,iron,20);
            C(x,y-.152f,z,.293f,.03f,Glow("ffd599",1200),20);
            if(power>0)Lamp(V(x,y-.342f,z),"ffad57",power,9);
        }
        public static void Mill()
        {
            Palette();
            var zinc=Weathered(M("819096","roof",.66f,.39f));
            var seam=M("5a6969","metal",.5f,.52f);
            var tint=M("856848","dirt",.35f);
            var gravel=M("655e51","gravel",.58f);
            var puddle=M("655f54","asphalt",.94f,.23f);
            Group("07 / Log deck · debarking yard");
            Logs(-2.521f,3.091f,5,7,true);
            Logs(-4.16f,12.4f,4,8,false);Logs(-4.06f,21.6f,3,9,false);
            Logs(-4.6f,32f,4,9,false); Logs(-4.19f,44.2f,3,7,false);
            Logs(4.217f,42,4,7,false);Logs(5.19f,51.14f,4,6,false);
            Group("07 / Saw shed · zinc cladding and roof trusses");
            B(14.79f,.067f,34.63f,14.54f,.134f,61.47f,wall);
            B(22.19f,2.73f,34.63f,.196f,5.47f,61.47f,seam);
            for(int h=-1;h<=1;h+=2)
            {
                Box(V(14.5f+h*4.24f,6.194f,34.5f),V(8.74f,.178f,63.3f),zinc,V(0,0,-h*11.22f));
                B(14.5f+h*8.49f,4.797f,34.5f,.098f,1.241f,63.3f,zinc);
                B(14.5f+h*8.5f,4.161f,34.5f,.173f,.079f,63.34f,steel);
                for(int j=0;j<346;j++)
                {
                    float z=2.94f+j*.183f;
                    B(14.5f+h*8.549f,4.80f,z,.041f,1.211f,.046f,j%9==0?oxide:seam);
                    if(j%4==0)B(14.5f+h*8.55f,4.25f,z+.048f,.017f,F(.07f,.4f),F(.012f,.067f),oxide);
                }
                B(14.5f+7.56f*h,4.518f,34.75f,.246f,.413f,61.86f,wood);
            }
            for(int j=0;j<=10;j++)
            {
                float z=4.21f+6.084f*j;
                for(int h=-1;h<=1;h+=2)
                {
                    float x=14.5f+h*7.56f;
                    B(x,.37f,z,.583f,.665f,.583f,wall);
                    B(x,2.55f,z,.342f,4.696f,.342f,seam);
                    B(x,.968f,z,.356f,1.306f,.356f,j%2==0?yellow2:wood);
                    for(int s=-1;s<=1;s+=2)
                        Beam(V(x,3.27f,z),V(x,4.52f,z+s*1.232f),.162f,.18f,wood);
                    Beam(V(x,3.13f,z),V(x-h*1.81f,4.65f,z),.195f,.208f,wood);
                    Beam(V(14.5f+h*8.5f,5.19f,z),V(14.5f,6.85f,z),.223f,.209f,wood);
                    Beam(V(x,4.657f,z),V(14.5f+3.31f*h,6.18f,z),.163f,.13f,wood);
                }
                B(14.5f,4.644f,z,15.44f,.217f,.227f,wood);
                B(14.5f,5.56f,z,.16f,2.09f,.16f,wood);
                Hood(6.53f,3.94f,z+1.94f,1.21f,j<6?4050:0);
                if(j%2==0)Hood(14,4.27f,z+.37f,2.52f,j<6?2450:0);
                if(j<8)Boards(10.22f,.16f,z+2.211f,10+j%4*4);
            }
            for(int j=0;j<3;j++)
            {
                float z=8+j*15;
                C(13.5f,7,z,.349f,1.999f,steel,14); C(13.5f,7.97f,z,.536f,.12f,seam,16);
            }
            Group("07 / Conveyor · drive train, rollers and chip extraction");
            for(int i=0;i<3;i++)
            {
                float z=12.6f+9*i;
                for(int s=-1;s<=1;s+=2)
                {
                    B(8.51f+s*.871f,1.11f,z+3.91f,.16f,.314f,7.86f,gum);
                    for(int j=0;j<=4;j++)
                    {
                        float x=8.51f+s*.871f, zz=z+j*1.93f;
                        B(x,.566f,zz,.131f,.96f,.129f,gum);
                        B(x,.18f,zz,.33f,.116f,.37f,iron);
                        Beam(V(x,.37f,zz),V(x,.97f,zz+.57f),.056f,.075f,steel);
                    }
                }
                for(int j=0;j<33;j++)
                {
                    X(8.51f,1.16f,z+j*.239f,.089f,1.954f,j%3==1?alloy:steel);
                    X(7.52f,1.16f,z+j*.239f,.032f,.114f,oxide,7);
                }
                B(8.55f,1.73f,z+5.38f,2.27f,.865f,1.48f,gum);
                B(8.55f,2.194f,z+5.38f,1.856f,.277f,1.296f,gum);
                B(8.54f,1.619f,z+4.614f,1.77f,.448f,.086f,iron);
                for(int k=0;k<4;k++)B(8.46f,1.312f+k*.061f,z+2.11f,1.078f,.05f,4.66f,wood);
                for(int h=-1;h<=1;h+=2)
                {
                    float x=8.55f+h*.444f, zz=z+5.38f;
                    Cable(.185f,seam,V(x,2.28f,zz),V(x,3.117f,zz),V(x,3.426f,zz+.191f),V(x,3.566f,zz+.427f),V(x,3.566f,zz+3.025f));
                    C(x,2.423f,zz,.221f,.077f,iron);
                    for(int k=0;k<3;k++)Z(x,3.566f,zz+.654f+k*.928f,.206f,.051f,alloy);
                }
            }
            Group("07 / Lift no. 2 · carriage and mast");
            Push(V(6.25f,.004f,5.76f),V(0,87,0));Forklift();Pop();
            Lamp(V(5.66f,3.187f,5.357f),"ffbd6a",2040,4.8f);
            Group("07 / Yard runoff and sawdust");
            for(int j=0;j<63;j++)
            {
                float x=F(-.76f,6.19f),z=F(2.3f,28);
                Runoff(x,.001f+j*.000069f,z,F(.086f,.489f),F(.207f,1.33f),puddle);
            }
            for(int i=0;i<340;i++)
            {
                float x=F(-1.42f,.64f)+(i%2==0?0:5.8f), z=F(.61f,19);
                B(x,.014f,z,F(.014f,.091f),.015f,F(.011f,.046f),i%3==0?wood:tint,F(0,180));
            }
            for(int j=0;j<129;j++)
            for(int s=-1;s<=1;s+=2)
            {
                float z=F(.11f,.135f)+.144f*j;
                float x=1.438f+.906f*s+Sin(z*.352f)*.52f;
                float turn=Cos(z*.352f)*10;
                if(F(0,1)>.225f)
                    for(int side=-1;side<=1;side+=2)
                        B(x+.078f*side,.006f,z+F(-.009f,.009f),F(.105f,.183f),.003f,F(.024f,.047f),gravel,turn+F(18,26)*side);
            }
            new LandmarkRooms().Mill();
        }

        static void Louver(float x,float y,float z,float w,float h,int count)
        {
            B(x,y,z,w+.055f,h+.066f,.052f,steel);
            B(x,y,z-.036f,w,h,.032f,dark);
            for(int i=0;i<count;i++)
                Box(V(x,y-h*.5f+(i+.57f)*h/count,z-.067f),V(w,.017f,h/count*.879f),steel,V(-32,0,0));
        }
        static void FuseBox(float x,float y,float z)
        {
            B(x,y,z-.082f,.376f,.485f,.164f,steel);
            B(x,y,z-.179f,.36f,.467f,.035f,alloy);
            B(x+.118f,y,z-.202f,.052f,.142f,.028f,iron);
            B(x-.042f,y+.078f,z-.201f,.135f,.08f,.014f,steel);
            for(int s=-1;s<=1;s+=2)
            {
                for(int h=-1;h<=1;h+=2)Z(x+.152f*s,y+.201f*h,z-.204f,.015f,.014f,iron,6);
                C(x+.059f*s,y-.262f,z-.087f,.032f,.057f,iron);
            }
        }
        static void ServiceDoor(string name,float x,float z,float bottom,bool relay)
        {
            for(int h=-1;h<=1;h+=2)
                B(x+.542f*h,bottom+1.115f,z,.086f,2.23f,.148f,iron);
            B(x,bottom+2.21f,z,1.146f,.091f,.136f,steel);
            B(x,bottom+.022f,z,1.12f,.044f,.202f,alloy);
            AccessBuilder.Door(name,V(x,bottom+.044f,z),.998f,2.12f,0,false,1,!relay);
            Corrode(x,bottom+2.245f,z-.07f,1.034f,.059f,27);
            Corrode(x+.546f,bottom+.218f,z-.076f,.063f,.19f,21);
        }
        static void MossLip(float x,float y,float z,float width)
        {
            // Short segmented runners interrupt the straight edge of saturated concrete.
            var darkLeaf=M("313b26","leaf",.46f);
            var green=M("727643","leaf",.5f);
            int knots=(int)(width*5f);
            for(int k=0;k<knots;k++)
            {
                var tip=V(x+F(-width*.486f,width*.486f),y,z);
                float drape=F(.09f,.62f);
                int parts=(int)(drape/.045f);
                for(int j=0;j<parts;j++)
                {
                    Vector3 p=tip+V(F(-.025f,.025f),-.049f,F(-.016f,.012f));
                    Rod(tip,p,.004f,moss,4);
                    Vector3 d=V((j%2==0?-1:1)*F(.029f,.089f),F(-.068f,-.013f),F(-.052f,-.019f));
                    Vector3 edge=V(.002f,.025f,.011f);
                    Quad(tip,tip+d*.4f-edge,tip+d,tip+d*.41f+edge,j%3==0?green:darkLeaf);
                    tip=p;
                }
            }
        }
        static void ChainPanel(float w)
        {
            // The wire pattern is geometric instead of a solid grey fence.
            const float h=2.16f, y=.177f;
            for(int s=-1;s<=1;s+=2)
            for(float t=-h;t<w;t+=.148f)
            {
                float start=Max(0,-t),stop=Min(h,w-t);
                if(stop-start<.001f)continue;
                float ys=y+(s<0?h:0);
                Vector3 a=V(t+start,ys+start*s,.004f*s);
                Vector3 b=V(t+stop,ys+stop*s,.004f*s);
                Vector3 thin=V(.0037f,-.0037f*s,0);
                Quad(a-thin,b-thin,b+thin,a+thin,steel);
            }
            X(w*.5f,y,0,.021f,w,steel);
            X(w*.5f,y+h,0,.024f,w,steel);
            B(w*.5f,.069f,0,w,.136f,.238f,wall);
            for(int i=0;i<4;i++)
            {
                float z=-.069f*i;
                X(w*.5f,2.424f+i*.107f,z,.004f,w,iron,5);
                for(float x=.09f;x<w;x+=.345f)
                    Rod(V(x-.025f,2.4f+i*.107f,z),V(x+.025f,2.45f+i*.107f,z),.0047f,iron,4);
            }
        }
        static void Fence(Vector3 p,float yaw,int bays,float width)
        {
            Push(p,V(0,yaw,0));
            for(int j=0;j<=bays;j++)
            {
                float x=width*j;
                C(x,1.258f,0,.047f,2.52f,steel,10);
                C(x,2.52f,0,.053f,.047f,alloy,10);
                for(int i=0;i<5;i++)C(x,.205f+.53f*i,0,.055f,.036f,alloy,8);
                Rod(V(x,2.33f,0),V(x,2.782f,-.241f),.019f,iron);
                if(j==bays)continue;
                Push(V(x,0,0));ChainPanel(width);Pop();
            }
            Pop();
        }
        static void Dish(float x,float y,float z,float yaw,float r)
        {
            Push(V(x,y,z),V(0,yaw,0));
            C(0,0,0,.055f,2.2f*r+.686f,steel);
            Z(0,0,-.259f,.071f,.477f,iron);
            Z(0,0,-.56f,r,.364f,steel,28);
            Z(0,0,-.741f,r*.927f,.027f,alloy,32);
            for(int k=0;k<8;k++)
            {
                float a=k*PI/4;
                Z(r*Cos(a),r*Sin(a),-.619f,.024f,.272f,iron,6);
            }
            Pop();
        }
        public static void Relay()
        {
            Palette();
            var white=M("a2a19b","concrete",.54f);
            var haze=Weathered(M("717c78","metal",.49f,.24f));
            var signal=Glow("ff1510",1850);
            var red=M("763f31","paint",.49f,.39f);
            Group("08 / North Spur · fenced compound");
            Fence(V(1.71f,0,4.61f),-94,5,2.773f);
            Fence(V(1.71f,0,4.61f),-35,1,2.162f);
            Fence(V(.743f,0,18.44f),0,3,3.033f);
            Fence(V(9.84f,0,12),-90,3,2.147f);
            for(int j=0;j<3;j++)
            {
                float z=6.53f+j*1.714f;
                B(2.667f,.187f,z,1.319f,.274f,1.36f,iron);
                B(2.667f,.838f,z,1.332f,1.088f,1.331f,haze);
                B(2.667f,1.413f,z,1.414f,.086f,1.407f,alloy);
                Louver(2.66f,.833f,z-.688f,1.016f,.776f,11);
                for(int k=0;k<17;k++)B(1.983f,.839f,z-.568f+.067f*k,.047f,.913f,.027f,iron);
                B(2.332f,1.099f,z-.786f,.142f,.116f,.011f,yellow);
                C(2.66f,1.46f,z,.442f,.041f,iron,24);
                for(int k=0;k<7;k++)B(2.66f,1.481f,z,.837f,.019f,.015f,alloy,k*25.7f);
            }
            Group("08 / Equipment hut · vented panels and cable drops");
            // Hollow block walls in place of the former solid equipment hut.
            B(3.552f,1.544f,9,.178f,3.111f,6,white);
            B(9.876f,1.544f,9,.178f,3.111f,6,white);
            B(6.714f,1.544f,11.911f,6.502f,3.111f,.178f,white);
            B(4.302f,1.544f,6.089f,1.678f,3.111f,.178f,white);
            B(8.062f,1.544f,6.089f,3.806f,3.111f,.178f,white);
            B(5.65f,2.758f,6.089f,1.034f,.683f,.178f,white);
            WashFacade(3.464f,9.956f,.243f,3.078f,5.9975f,false);
            B(6.714f,3.123f,9,6.884f,.183f,6.358f,wall);
            B(6.714f,3.234f,9,6.972f,.041f,6.43f,steel);
            B(6.714f,.13f,9,6.577f,.26f,6.07f,steel);
            B(5.85f,.081f,5.544f,3.18f,.162f,.922f,wall);
            for(int j=0;j<14;j++)
            {
                float y=.176f+.212f*j;
                if(y>2.417f)B(6.71f,y,5.997f,6.5f,.009f,.005f,wall);
                else
                {
                    B(4.302f,y,5.997f,1.678f,.009f,.005f,wall);
                    B(8.062f,y,5.997f,3.806f,.009f,.005f,wall);
                }
            }
            for(int i=0;i<116;i++)
            {
                float x=F(3.62f,9.8f);
                Fleck(x,3.207f,5.818f,F(.01f,.09f),F(.04f,.26f),moss);
                if(x<5.08f||x>6.28f)Fleck(x,.16f,5.987f,F(.02f,.091f),F(-.47f,-.08f),moss);
            }
            MossLip(4.863f,3.209f,5.80f,2.46f);
            ServiceDoor("North Spur Relay",5.65f,5.97f,.258f,true);
            Louver(4.675f,2.078f,5.962f,.45f,.383f,5);
            FuseBox(4.252f,1.167f,6);
            for(int j=0;j<3;j++)
            {
                float x=3.735f+j*.115f,y=2.612f+.095f*j;
                Cable(.036f,dark,V(3.36f,1.44f-.103f*j,5.865f),V(x-.133f,1.531f-.103f*j,5.865f),V(x,1.737f-.102f*j,5.865f),V(x,y-.164f,5.865f),V(x+.133f,y,5.865f),V(7.744f,y,5.865f),V(7.744f,y,6));
                C(4.186f+.066f*j,.538f,5.914f,.022f,.841f,steel);
                B(4.56f+j*1.16f,2.698f,5.835f,.049f,.347f,.049f,alloy);
            }
            C(5.65f,2.723f,5.682f,.036f,.186f,steel);
            Z(5.65f,2.823f,5.833f,.035f,.328f,iron);
            C(5.65f,2.671f,5.682f,.213f,.083f,steel,16);
            C(5.65f,2.609f,5.682f,.167f,.056f,Glow("ffebbf",780),16);
            Lamp(V(5.65f,2.37f,5.212f),"ffddaa",1280,5.8f);
            // Mixed aggregate at the fence toe and a rutted maintenance lane.
            var stone=M("888477","rock",.61f);
            var wetGravel=M("6d7474","water",.965f,.19f);
            for(int j=0;j<62;j++)
            {
                float z=F(1.76f,15.75f);
                float x=F(-.298f,.227f)+(j%2==0?.783f:-.965f)+.224f*Sin(.6f*z);
                F(.064f,.226f);F(.176f,.59f); // Retain seeded stone placement. The wet surface is generated in SurfaceWeather.
            }
            for(int j=0;j<122;j++)
            {
                float z=F(4.67f,16.76f),x=F(1.307f,1.673f)-.07f*(z-4.61f),r=F(.029f,.169f);
                Ball(V(x,.007f,z),V(r,.662f*r,r*.876f),j%2==0?stone:wall,V(F(-7,28),F(0,180),11));
            }
            Group("08 / Radio tower · lattice, feeds and beacons");
            Push(V(5.685f,0,13.73f),V(0,15,0));
            for(int j=0;j<16;j++)
            {
                float y=j*2.24f,w=Max(.492f,1.349f-.077f*j),w1=Max(.492f,w-.077f);
                var m=(j/3)%2==0?red:steel;
                for(int k=0;k<4;k++)
                {
                    Push(Vector3.zero,V(0,k*90,0));
                    if(j==0)B(-w,.317f,-w,.576f,.667f,.576f,wall);
                    Rod(V(-w,y,-w),V(-w1,y+2.24f,-w1),.069f,m);
                    for(int s=-1;s<=1;s+=2)
                        Beam(V(s*w,y,-w),V(-s*w1,y+2.24f,-w1),.052f,.069f,m);
                    B(0,y,-w,w*2,.066f,.066f,m);
                    Pop();
                }
                for(int k=0;k<7;k++)B(0,y+.32f*k,0,.421f,.021f,.024f,steel);
                if(j%4==0)
                {
                    X(.991f,4.825f+y,-.86f,.046f,.995f,steel);
                    C(1.458f,4.957f+y,-.86f,.085f,.253f,iron);
                    C(1.458f,5.178f+y,-.86f,.097f,.22f,signal,14);
                }
            }
            Lamp(V(1.46f,5.21f,-1.08f),"ff3424",86,2.45f);
            for(int s=-1;s<=1;s+=2)
            {
                C(.224f*s,17.92f,0,.036f,35.84f,alloy);
                C(.364f*s,18.54f,.115f,.033f,37.08f,steel);
                C(1.045f*s,7,.25f,.044f,14,alloy);
            }
            for(int i=0;i<5;i++)Dish(-1.068f,4.529f+i*2.39f,-.8f,i%2==0?81:63,i%2==0?.496f:.665f);
            Dish(.69f,10.949f,.69f,176,.75f);
            for(int j=0;j<3;j++)
            {
                Push(Vector3.zero,V(0,22+120*j,0));
                for(int i=0;i<2;i++)
                {
                    var a=V(0,16+13*i,0);var b=V(-7-i*.74f,.08f,-4.3f);
                    Rod(a,b,.012f,iron,6);
                    B(b.x,.078f,b.z,.44f,.224f,.358f,wall);
                    Rod(b,b+(a-b).normalized*.74f,.045f,alloy,8);
                    for(int k=0;k<4;k++)Rod(Vector3.Lerp(b,a,.258f+.008f*k),Vector3.Lerp(b,a,.262f+.008f*k),.046f,steel,7);
                }
                Pop();
            }
            Pop();
            Leaves(1.08f,.002f,3,3.44f,5,53);
            new LandmarkRooms().Relay();
        }

        static void Pipe(float x,float y,float z)
        {
            const float r=.393f, curve=.923f;
            var pipe=Weathered(M("526469","metal",.48f,.22f));
            var flange=M("795a48","metal",.45f,.28f);
            var joint=M("535d61","metal",.48f,.29f);
            B(x,y,z-.047f,1.886f,1.922f,.116f,wall);
            Z(x,y,z-.176f,.727f,.167f,joint,32);
            Z(x,y,z-.288f,.668f,.064f,flange,32);
            Z(x,y,z-.414f,.537f,.214f,joint,24);
            Z(x,y,z-.993f,r,1.301f,pipe,28);
            for(int j=0;j<12;j++)
            {
                float t=Tau*j/12;
                Z(x+.592f*Cos(t),y+.592f*Sin(t),z-.377f,.051f,.154f,oxide,6);
                Z(x+.592f*Cos(t),y+.592f*Sin(t),z-.345f,.077f,.041f,iron,12);
            }
            for(int j=0;j<4;j++)
            {
                for(int edge=-1;edge<=1;edge+=2)
                    Z(x+.837f*edge,y-.816f+j*.538f,z-.122f,.036f,.051f,iron,6);
            }
            Z(x,y,z-1.623f,.406f,.049f,joint,28);
            // Smooth, uninterrupted toroidal elbow. Axial seams at each fabricated segment.
            const int bands=24,sides=40;
            for(int i=0;i<bands;i++)
            {
                for(int j=0;j<sides;j++)
                {
                    float t0=PI*.5f*i/bands,t1=PI*.5f*(i+1)/bands;
                    float u0=Tau*j/sides,u1=Tau*(j+1)/sides;
                    Vector3 a=V(x+r*Cos(u0),y-curve+(curve+r*Sin(u0))*Cos(t0),z-1.64f-(curve+r*Sin(u0))*Sin(t0));
                    Vector3 b=V(x+r*Cos(u1),y-curve+(curve+r*Sin(u1))*Cos(t0),z-1.64f-(curve+r*Sin(u1))*Sin(t0));
                    Vector3 c=V(x+r*Cos(u1),y-curve+(curve+r*Sin(u1))*Cos(t1),z-1.64f-(curve+r*Sin(u1))*Sin(t1));
                    Vector3 d=V(x+r*Cos(u0),y-curve+(curve+r*Sin(u0))*Cos(t1),z-1.64f-(curve+r*Sin(u0))*Sin(t1));
                    Quad(a,b,c,d,pipe);
                    if(i%6==0)Rod(a,b,.007f,j%5==0?oxide:joint,6);
                    if(F(0,1)<.275f)
                    {
                        Vector3 n=V(Cos(u0),Sin(u0)*Cos(t0),-Sin(u0)*Sin(t0))*.0028f;
                        Quad(a+n,Vector3.Lerp(a,b,F(.031f,.261f))+n,Vector3.Lerp(a,c,F(.069f,.28f))+n,Vector3.Lerp(a,d,F(.093f,.58f))+n,oxide);
                    }
                }
            }
            float zz=z-1.64f-curve,h=y-curve-.181f;
            C(x,(h-2.61f)*.5f,zz,r,h+2.984f,pipe,32);
            C(x,h,zz,.491f,.216f,joint,24);
            for(int s=-1;s<=1;s+=2)C(x,h+.042f*s,zz,.586f,.06f,flange,28);
            for(int i=0;i<14;i++)
            {
                float t=Tau*i/14;
                C(x+.532f*Cos(t),h,zz+.532f*Sin(t),.029f,.249f,oxide,6);
            }
        }

        public static void Pump()
        {
            Palette();
            var algae=M("444935","concrete",.62f);
            var fungus=M("464831","leaf",.52f);
            var grey=M("767772","concrete",.53f);
            var azul=Weathered(M("54635f","metal",.48f,.27f));
            yellow=Weathered(yellow);
            Group("09 / High water · retaining wall and pump chamber");
            B(-4.783f,1.065f,5.218f,8.506f,6.627f,.441f,grey);
            B(1.52f,1.065f,5.218f,2.005f,6.627f,.441f,grey);
            B(0,3.277f,5.218f,1.131f,2.204f,.443f,grey);
            B(0,-1.118f,5.218f,1.131f,2.238f,.443f,wall);
            B(-3.241f,4.502f,8.082f,11.754f,.254f,6.382f,algae);
            B(-3.241f,2.192f,11.112f,11.615f,4.515f,.335f,wall);
            B(-3.241f,-.12f,8.07f,11.622f,.242f,6.133f,wall);
            B(2.387f,1.139f,8.114f,.279f,6.573f,6.122f,grey);
            B(-8.865f,1.139f,8.114f,.342f,6.573f,6.122f,grey);
            WashFacade(-9.024f,2.514f,-1.18f,4.378f,4.994f,true);
            for(int j=0;j<10;j++)
            {
                float x=-8.79f+j*1.18f;
                if(Abs(x)<.61f)continue;
                B(x,1.589f,4.993f,.015f,5.523f,.012f,algae);
                for(int k=0;k<=5;k++)Z(x+.063f,-.62f+k*.827f,4.987f,.021f,.015f,iron,7);
            }
            for(int i=0;i<5;i++)
            {
                float y=-.815f+i*1.195f;
                B(-4.769f,y,4.992f,8.408f,.012f,.013f,algae);
                B(1.535f,y,4.992f,1.923f,.013f,.013f,algae);
            }
            Louver(-6.789f,2.967f,4.969f,1.001f,.669f,7);
            ServiceDoor("Pump House",0,4.956f,0,false);
            for(int j=0;j<149;j++)
            {
                float x=F(-8.968f,2.45f),r=F(.003f,.037f);
                float h=F(.017f,.174f)+Pow(.5f+.5f*Sin(x*3.13f),3)*F(.033f,.318f);
                Fleck(x,4.367f,4.978f,r,h,j%3==0?algae:fungus);
                if(j%2==0)Fleck(x,4.559f,4.886f,r*.7f,F(.04f,.225f),fungus);
                if(j%4==0 && Abs(x)>.66f)Fleck(x,-.872f,4.974f,r,F(-.193f,-.051f),algae);
            }
            MossLip(-5.632f,4.625f,4.857f,6.257f);
            MossLip(1.64f,4.625f,4.857f,1.757f);
            Group("09 / Penstocks · segmented elbows and flanges");
            Pipe(-6.42f,1.226f,5);Pipe(-3.804f,1.226f,5);
            Lamp(V(-4.874f,2.943f,1.203f),"b3cbd0",438,5.61f);
            // A conduit follows the wall, then drops to the grating.
            for(int j=0;j<2;j++)
            {
                float y=1.064f+j*.115f,x=-1.083f-j*.091f;
                Cable(.023f,steel,V(-8.668f,y,4.834f),V(x-.161f,y,4.834f),V(x,y-.121f,4.834f),V(x,-.247f,4.834f));
                for(int i=0;i<7;i++)X(-1.677f-i*.846f,y,4.834f,.036f,.057f,iron);
            }
            Group("09 / Service gantry · open mesh deck");
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.993f;
                B(x,-.096f,-.5f,.144f,.169f,11.01f,iron);
                B(x,.042f,-.5f,.024f,.128f,11.01f,steel);
                Z(x,1.051f,-.5f,.029f,11,yellow,10);
                Z(x,.528f,-.5f,.021f,11,yellow2,8);
                for(int j=0;j<8;j++)
                {
                    float z=-5.883f+j*1.541f;
                    C(x,.515f,z,.025f,1.078f,yellow);
                    C(x,.043f,z,.052f,.14f,oxide,6);
                    Z(x,1.051f,z,.038f,.105f,yellow2);
                    B(0,-.131f,z,2.116f,.118f,.106f,steel);
                    if(j%2==0)C(x,-1.21f,z,.093f,2.399f,iron);
                }
                for(int j=0;j<91;j++)Z(x,1.051f,F(-5.931f,4.97f),.0297f,F(.008f,.067f),j%2==0?oxide:yellow2,9);
            }
            for(int i=0;i<51;i++)B(-.962f+i*.0385f,-.016f,-.5f,.009f,.031f,11,steel);
            for(int j=0;j<186;j++)B(0,-.008f,-5.949f+.059f*j,1.98f,.017f,j%16==0?.04f:.008f,j%16==0?iron:steel);
            Leaves(0,.004f,2,1.85f,4.86f,46);
            Group("09 / Service lamp and amber spill");
            FuseBox(1.276f,1.136f,4.979f);
            Cable(.021f,steel,V(1.276f,1.382f,4.858f),V(1.276f,2.546f,4.858f),V(1.173f,2.634f,4.858f),V(.018f,2.634f,4.858f),V(.018f,2.43f,4.858f));
            Cable(.022f,steel,V(1.276f,.879f,4.858f),V(1.276f,.663f,4.858f),V(1.433f,.52f,4.858f),V(2.56f,.52f,4.858f));
            for(int i=0;i<4;i++)C(1.276f,1.545f+i*.274f,4.858f,.031f,.039f,iron,8);
            B(0,2.476f,4.899f,.284f,.371f,.147f,steel);
            Ball(V(0,2.476f,4.768f),V(.233f,.314f,.204f),Glow("ffdaa2",85));
            for(int j=-1;j<=1;j++)
            {
                C(j*.072f,2.47f,4.664f,.008f,.321f,iron,6);
                X(0,2.469f+j*.094f,4.657f,.007f,.238f,iron,6);
            }
            C(0,2.646f,4.764f,.157f,.059f,iron);
            Lamp(V(0,2.39f,4.424f),"ffdeaa",207,3.8f);
            Lamp(V(.509f,1.633f,5.766f),"ffac56",2350,4.25f);
            Lamp(V(.416f,.212f,4.739f),"ffb366",168,1.55f);
            for(int j=0;j<2;j++)
            {
                // The pipe headers carry through the wall into the pump chamber.
                float x=-3.804f-j*2.616f;
                Z(x,1.226f,6.606f,.436f,2.446f,azul,22);
                Z(x,1.226f,6.102f,.52f,.107f,steel,24);
                C(x,1.875f,6.62f,.099f,.827f,steel);
                Loop(V(x,2.282f,6.62f),V(.26f,0,0),V(0,0,.26f),.024f,oxide,18);
                X(x,2.282f,6.62f,.022f,.516f,oxide);
                Z(x,2.282f,6.62f,.022f,.516f,oxide);
                B(x,.306f,8.21f,1.871f,.598f,2.479f,grey);
                Z(x,1.214f,8.463f,.585f,1.701f,gum,22);
                for(int h=0;h<9;h++)Z(x,1.212f,8.06f+.111f*h,.62f,.029f,iron,22);
                B(x+.496f,1.521f,8.721f,.374f,.274f,.458f,steel);
            }
            // Tapered grooves, a pale broken lip and a narrow dark core.
            for(int j=0;j<5;j++)
            {
                float y=2.893f+j*.175f+F(-.03f,.03f);
                var a=V(-1.626f+.072f*j+F(-.143f,.159f),y-.152f,4.976f);
                var b=V(.569f-.095f*j+F(-.094f,.159f),y+.334f+F(-.041f,.033f),4.976f);
                var pos=a;
                var u=V(0,.001f,0);
                for(int k=1;k<=41;k++)
                {
                    float t=k/41f;
                    Vector3 p=Vector3.Lerp(a,b,t)+V(0,.053f*Sin(t*PI)+F(-.013f,.013f),0);
                    Vector3 v=V(0,.001f+F(.007f,.027f)*Sin(t*PI),0);
                    var recess=V(0,0,-.009f);
                    if(F(0,1)>.087f)
                    {
                        Quad(pos-u,pos+u,p+v,p-v,k%4==0?oxide:iron);
                        Quad(pos+u,pos+u*F(1.25f,2.55f)+recess,p+v*F(1.35f,2.18f)+recess,p+v,wall);
                        Quad(pos-u,pos-u*F(1.14f,1.89f)+recess,p-v*F(1.22f,2.11f)+recess,p-v,algae);
                    }
                    if(k%3==0)Fleck(p.x,p.y-.012f,4.968f,.006f,F(.01f,.083f),oxide);
                    if(k%2==0)Fleck(p.x+F(-.012f,.024f),p.y+F(-.039f,.031f),4.965f,F(.004f,.019f),F(.003f,.021f),k%4==0?wall:algae);
                    pos=p;u=v;
                }
            }
            new LandmarkRooms().Pump();
        }
    }
}





