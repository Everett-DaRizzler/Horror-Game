using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Call after Kit.Start with an empty batch. Origin at the centre of the support
    // surface. The reader stands on local -Z. No colliders or state in the artwork.
    public static class EvidenceArt
    {
        public static GameObject Build(GameObject anchor, string kind, string heading,
            string imprint = "", string detail = "")
        {
            var prior = Kit.parent;
            var matrix = Kit.local;
            Group("Leave a light / " + kind);
            Kit.parent = anchor.transform;
            Kit.local = Matrix4x4.identity;
            try {
                var shop = new Bench(heading ?? "", imprint ?? "", detail ?? "");
                switch (kind) {
                    case "key": shop.Key(); break;
                    case "ticket": shop.Ticket(); break;
                    case "letter": case "form": case "file": case "drawing": shop.Papers(kind); break;
                    case "tracing": shop.Tracing(); break;
                    case "punch": shop.Punch(); break;
                    case "hooks": shop.Hooks(); break;
                    case "window": shop.Window(); break;
                    case "dial": shop.Dial(); break;
                    case "slot": shop.Slot(); break;
                    default: throw new ArgumentException("Unknown evidence model " + kind, nameof(kind));
                }
                return Flush(false);
            }
            finally {
                Kit.parent = prior;
                Kit.local = matrix;
            }
        }

        // Print onto the stock before bending it. This keeps type, creases, faded
        // stamps and wax marks in one opaque, mipmapped pass even at grazing angles.
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
        sealed class Print
        {
            readonly int w, h;
            readonly Color32[] px;
            readonly System.Random rng;
            float R() => (float)rng.NextDouble();
            public readonly Color ink = C("19363b"), red = C("ac4326"), blue = C("364368");
            public Print(int width, int height, string stock, int seed)
            {
                w = width; h = height;
                rng = new System.Random(seed);
                var paper = C(stock);
                var straw = C("9b6230");
                px = new Color32[w*h];
                for (int y=0; y<h; y++) for (int x=0; x<w; x++) {
                    float tide = PerlinNoise(x*.033f, y*.029f + seed%93);
                    float edge = Min(Min(x, w-1-x), Min(y, h-1-y));
                    float stain = .36f*Clamp01(1f-edge/(2+14*tide)) + .19f*Max(0,tide-.5f);
                    var c = Color.Lerp(paper, straw, stain);
                    c *= .934f+.108f*R()+.043f*(tide-.5f);
                    c.a = 1;
                    px[y*w+x] = c;
                }
                for (int i=0; i<w*h/110; i++) {
                    float x=w*R(), y=h*R();
                    Stroke(x,y,x+5*R()-2,y+R()*3-2,.68f,i%3==0?Color.white:straw,.22f);
                }
            }

            void Pigment(int x,int y,Color c,float density)
            {
                int p=(h-1-y)*w+x;
                px[p]=Color.Lerp(px[p], c, density);
            }
            public void Stroke(float x,float y,float x2,float y2,float width,Color c,
                float opacity=.91f,bool wax=false)
            {
                float dx=x2-x, dy=y2-y, r=.5f*width;
                float d=Max(.001f,dx*dx+dy*dy);
                int left=Max(0,FloorToInt(Min(x,x2)-r)), right=Min(w-1,CeilToInt(Max(x,x2)+r));
                int top=Max(0,FloorToInt(Min(y,y2)-r)), bottom=Min(h-1,CeilToInt(Max(y,y2)+r));
                for (int j=top; j<=bottom; j++) for (int i=left; i<=right; i++) {
                    float t=Clamp01(((i-x)*dx+(j-y)*dy)/d);
                    float u=i-x-dx*t, v=j-y-dy*t;
                    float coverage=Clamp01(.5f+r-Sqrt(u*u+v*v));
                    if (coverage>0) Pigment(i,j,c,coverage*opacity*(wax?R()*1.25f:.84f+.16f*R()));
                }
            }
            public void Frame(int l,int t,int r,int b,float thickness,Color c)
            {
                Stroke(l,t,r,t,thickness,c); Stroke(r,t,r,b,thickness,c);
                Stroke(l,b,r,b,thickness,c); Stroke(l,t,l,b,thickness,c);
            }

            // Read the same sixteen-column alphabet as Kit.Text. The imported
            // asset is deliberately non-readable, so decode a temporary CPU copy.
            static readonly Lazy<Color32[]> alphabet = new Lazy<Color32[]>(() => {
                var source=new Texture2D(2,2,TextureFormat.RGBA32,false);
                try {
                    if (!source.LoadImage(File.ReadAllBytes(Pack.Art+"Type.png")) ||
                        source.width!=1024 || source.height!=1024)
                        throw new InvalidDataException("Expected the Alder Reach 1024 px Type atlas");
                    return source.GetPixels32();
                } finally { UnityEngine.Object.DestroyImmediate(source); }
            });
            public void Type(string s,int centre,int mid,int fit,int cap,Color c,float slope=0)
            {
                if (string.IsNullOrWhiteSpace(s)) return;
                int Advance(char ch) => " !.,'Iil:|".Contains(ch)?17:"MWmw@".Contains(ch)?53:37;
                int extent=0;
                foreach (char ch in s) extent+=Advance(ch);
                float scale=Min(cap/38f,fit/(extent+12f));
                var mask=alphabet.Value;
                float pen=centre-.5f*extent*scale;
                foreach (char ch in s) {
                    var glyph=ch<32 || ch>126?'-':ch;
                    float cx=pen+Advance(ch)*.5f*scale, cy=mid+(cx-centre)*slope;
                    pen+=Advance(ch)*scale;
                    if (ch==' ') continue;
                    for (int y=Max(0,FloorToInt(cy-scale*30));y<Min(h,cy+scale*35);y++)
                    for (int x=Max(0,FloorToInt(cx-scale*31));x<Min(w,cx+scale*32);x++) {
                        int a=0;
                        for (int k=0;k<4;k++) {
                            int col=FloorToInt(32+(x-cx+.25f+.5f*(k%2))/scale);
                            int row=FloorToInt(29+(y-cy+.25f+.5f*(k/2))/scale);
                            if (row>=0 && row<64 && col>=0 && col<64)
                                a+=mask[(1023-glyph/16*64-row)*1024+glyph%16*64+col].a;
                        }
                        if (a>0) Pigment(x,y,c,a/1020f*(.81f+.19f*R()));
                    }
                }
            }

            public Material Finish(string name)
            {
                var map=new Texture2D(w,h,TextureFormat.RGBA32,true) {
                    name=name+" / ink", wrapMode=TextureWrapMode.Clamp,
                    filterMode=FilterMode.Trilinear, anisoLevel=6
                };
                map.SetPixels32(px); map.Apply(); map.Compress(false); map.Apply(false,true);
                Save(map);
                var m=new Material(Shader.Find("HDRP/Lit")) {name=name};
                m.SetFloat("_DoubleSidedEnable",1);
                m.SetFloat("_DoubleSidedNormalMode",1);
                m.SetColor("_BaseColor",Color.white);
                m.SetTexture("_BaseColorMap",map);
                m.SetFloat("_Smoothness",.238f);
                HDMaterial.ValidateMaterial(m);
                Save(m);
                return m;
            }

            // The kitchen and bathroom are lit, in the room order of the four
            // switches. Leave paper grain showing through every wax stroke.
            public void RainPicture()
            {
                var pine=C("306653"); var lake=C("355285"); var charcoal=C("352f40");
                var butter=C("ffbb19"); var plum=C("803038");
                void Wax(Color c,float n,params int[] points) {
                    for (int k=0;k<points.Length-2;k+=2) {
                        float x=points[k],y=points[k+1],dx=points[k+2]-x,dy=points[k+3]-y;
                        int steps=1+FloorToInt(Sqrt(dx*dx+dy*dy)/15);
                        for (int j=1;j<=steps;j++) {
                            float u=points[k]+dx*j/steps+4*R()-2,v=points[k+1]+dy*j/steps+4*R()-2;
                            Stroke(x,y,u,v,n,c,1,true); x=u;y=v;
                        }
                    }
                }
                for(int i=0;i<82;i++){
                    int x=29+(int)(307*R()),y=41+(int)(128*R());
                    Wax(lake,2+R()*2,x,y,x-10,y+21);
                }
                for (int j=0;j<14;j++)
                    Wax(pine,6,15,304+4*j,127,298+4*j,324,309+4*j);
                foreach (int x in new[]{49,297}) {
                    Wax(charcoal,9,x,188,x-3,329);
                    for (int j=0;j<12;j++) Wax(pine,7,x-12-j*2,185+j*10,x,139+j*10,x+10+j*2,186+j*10);
                }
                for(int j=0;j<28;j++) Wax(red,5,73+j*3,202-3*j,260-j*4,201-j*3);
                Wax(plum,8,63,206,162,110,269,207,66,206);
                Wax(lake,7,86,211,88,323,248,322,241,210);
                Wax(charcoal,5,154,319,155,271,184,272,185,319);
                Wax(plum,6,175,297,178,297);
                for(int i=0;i<4;i++) {
                    int x=94+i*37;
                    bool lit=i==1 || i==3;
                    for(int j=0;j<8;j++) Wax(lit?butter:lake,7,x,228+j*4,x+29,226+j*4);
                    Wax(charcoal,4,x,223,x+31,223,x+30,259,x,260,x,223);
                    Wax(charcoal,3,x+15,224,x+15,260); Wax(charcoal,3,x,242,x+30,241);
                    if(lit) for(int j=0;j<7;j++) Wax(butter,5,x+j,270+j*16,x+28-j,271+j*16);
                }
                for(int j=0;j<5;j++) Wax(lake,3,27,368+4*j,98,363+4*j,208,365+4*j,331,369+4*j);
            }
        }

        sealed class Bench
        {
            readonly string heading,imprint,detail;
            readonly int seed;
            static Material Paper => M("d5c5a2","paint",.19f);
            static Material Kraft => M("aa7948","paint",.24f);
            static Material Ochre => M("df5e27","paint",.27f);
            static Material Blue => M("263344","paint",.3f);
            static Material Black => M("242423","metal",.38f,.35f);
            static Material Tin => M("b4b4a8","metal",.61f,.72f);
            static Material Gold => M("d6a656","metal",.54f,.71f);
            static Material Patina => M("7a542c","metal",.4f,.52f);

            public Bench(string a,string b,string c)
            {
                heading=a; imprint=b; detail=c;
                int n=17;
                foreach(char ch in a+b+c) n=(n*31+ch)%1048573;
                seed=n;
            }

            static void Block(float x,float y,float z,float w,float h,float d,Material m)
                => Box(V(x,y,z),V(w,h,d),m);
            static void Plate(float x,float y,float z,float w,float d,Material m)
            {
                Panel(V(x-w/2,y,z+d/2),V(x+w/2,y,z+d/2),V(x+w/2,y,z-d/2),V(x-w/2,y,z-d/2),m,0,1,1,-1);
            }
            static void Face(float x,float y,float z,float w,float h,Material m)
            {
                Panel(V(x-w/2,y+h/2,z),V(x+w/2,y+h/2,z),V(x+w/2,y-h/2,z),V(x-w/2,y-h/2,z),m,0,1,1,-1);
            }
            // A wire torus can also be a short hook or a split ring.
            static void Loop(Vector3 p,float radius,float wire,Material m,float sweep=360)
            {
                const int sides=5;
                int n=CeilToInt(20*Abs(sweep)/360);
                Vector3 On(int i,int j) {
                    float t=sweep*Deg2Rad*i/n, a=2*PI*j/sides;
                    float r=radius+wire*Cos(a);
                    return p+V(Cos(t)*r,wire*Sin(a),Sin(t)*r);
                }
                for (int i=0;i<n;i++) for (int j=0;j<sides;j++)
                    Quad(On(i,j),On(i,j+1),On(i+1,j+1),On(i+1,j),m);
            }

            // Letter stock folds into thirds. Lift the corners independently to keep
            // the creased silhouette distinct from the flat carbon copies beneath.
            void Sheet(Material m,float y,float w,float d,float lift,bool torn=false)
            {
                const int n=9, rows=12;
                Vector3 P(int i,int j) {
                    float u=i/(float)n, v=j/(float)rows;
                    float curl=Pow(Abs(2*u-1),4)*(.42f+.31f*Sin(seed%13+v*5));
                    float folds=Abs(v*3-1.5f);
                    float ridge=Clamp01(1-2*Abs(folds-.5f));
                    float edge=torn && i==0?(j%2==0?.0017f:0):0;
                    return V((u-.5f)*w+edge,y+lift*(curl+ridge*.46f+Pow(v*u,9)),(.5f-v)*d);
                }
                for(int i=0;i<n;i++) for(int j=0;j<rows;j++)
                    Panel(P(i,j),P(i+1,j),P(i+1,j+1),P(i,j+1),m,
                        i/(float)n,1-j/(float)rows,1f/n,-1f/rows);
            }

            // Rolled black jaw and folded-down sprung handles.
            static void Clip(float x,float y,float z)
            {
                Push(V(x,y,z));
                Block(0,-.003f,.002f,.036f,.008f,.003f,Black);
                Block(0,.001f,-.0055f,.036f,.0014f,.014f,Black);
                Rod(V(-.018f,.002f,-.012f),V(.018f,.002f,-.012f),.0016f,Black,7);
                for (int s=-1;s<=1;s+=2) {
                    Rod(V(s*.015f,.003f,-.012f),V(s*.006f,.002f,-.032f),.00082f,Tin,5);
                    Rod(V(s*.006f,.002f,-.032f),V(s*.009f,.002f,-.039f),.00082f,Tin,5);
                }
                Rod(V(.009f,.002f,-.039f),V(-.009f,.002f,-.039f),.00082f,Tin,5);
                Pop();
            }

            public void Papers(string kind)
            {
                bool file=kind=="file", form=file || kind=="form";
                bool drawing=kind=="drawing";
                var p=new Print(352,448,drawing?"efe8cf":form?"e1e0ca":"eee3c3",seed);
                if(drawing) {
                    p.RainPicture();
                    p.Type(heading,176,24,272,16,p.blue,.034f);
                    p.Type(imprint,176,401,289,15,p.red,-.027f);
                    p.Type(detail,176,425,292,12,p.ink);
                } else if(form) {
                    p.Frame(15,17,336,430,2,p.ink);
                    p.Stroke(15,85,336,85,5,p.ink);
                    p.Type("ALDER REACH",176,35,218,12,p.red);
                    p.Type(heading,192,63,258,22,p.ink);
                    p.Type(imprint,176,117,280,27,p.blue,-.021f);
                    p.Type(detail,176,151,291,14,p.ink);
                    p.Stroke(15,172,336,172,3,p.ink);
                    for(int j=1;j<=10;j++) p.Stroke(15,172+j*21,336,172+j*21,1,p.blue,.6f);
                    foreach (int x in new[]{48,222,265}) p.Stroke(x,172,x,382,1,p.ink);
                    for(int j=0;j<8;j++) {
                        int row=185+21*j;
                        p.Stroke(25,row,30,row+3,2,p.blue);
                        p.Stroke(30,row+3,40,row-6,2,p.blue);
                        for(int k=0;k<3;k++) p.Stroke(59+k*43,row,85+k*43+9*Sin(seed%37+j+k*5),row-2,2,p.blue,.65f);
                    }
                    p.Type("NOV  7  1996",230,404,155,14,p.red,-.052f);
                } else {
                    for(int j=0;j<15;j++) p.Stroke(12,56+j*25,336,56+j*25,1,p.blue,.38f);
                    p.Stroke(36,0,36,448,1.3f,p.red,.57f);
                    p.Type("NOV  7  1996",257,43,134,11,p.blue);
                    p.Type(heading,183,112,274,19,p.ink,-.023f);
                    p.Type(imprint,183,188,271,24,p.blue,.024f);
                    p.Type(detail,183,264,267,15,p.ink,-.019f);
                    p.Stroke(60,276,308,272,2,p.red,.64f);
                    p.Stroke(61,280,286,277,1,p.red,.71f);
                    // Brown half-ring left by the bottom of a damp cup.
                    float radius=56+seed%13;
                    for(int i=0;i<50;i++) {
                        float a=.093f*i;
                        p.Stroke(308+radius*Cos(a),376+radius*Sin(a),
                            308+radius*Cos(a+.093f),376+radius*Sin(a+.093f),2.8f,C("804520"),
                            .12f+.08f*Sin(5*a));
                    }
                }
                for(int j=149;j<448;j+=150) {
                    p.Stroke(0,j,351,j,2,p.ink,.19f);
                    p.Stroke(0,j+2,351,j+2,1,Color.white,.59f);
                }
                float y=file?.022f:form?.009f:.003f;
                float w=file?.249f:.216f, d=file?.308f:.271f;
                if(!form && !drawing) {
                    // The second fold of the open envelope peeks out at two corners.
                    Push(V(-.003f,0,-.072f),V(0,-5,0));
                    Block(0,.00065f,0,.21f,.0013f,.102f,Kraft);
                    Tri(V(-.104f,.0014f,.051f),V(.104f,.0014f,.051f),V(0,.0022f,-.028f),Paper);
                    Pop();
                }
                float low=form||drawing?0:.0014f;
                Block(0,(y+low)*.5f,0,w,y-low,d,file?Kraft:form?Blue:Paper);
                if(file || form) {
                    for(int i=0;i<5;i++)
                        Block(.002f*Cos(i),y*(.21f+.15f*i),.002f*Sin(i),w-.001f,.0008f,d+.001f,
                            i==1?Blue:Paper);
                    Clip(-.091f,y+.0013f,.135f);
                }
                Block(file?.112f:.097f,y+.0004f,.062f,.039f,.0008f,.026f,Ochre);
                Sheet(p.Finish(heading),y+.001f,.207f,.268f,form?.0016f:.0053f);
            }

            // The eye of the key is open. Shoulder, bitting and two long milling
            // marks catch the beam independently of the flat inspection tag.
            public void Key()
            {
                var p=new Print(320,172,"f5c983",seed);
                p.Frame(19,10,309,161,2,p.ink);
                p.Stroke(286,0,286,172,24,p.red);
                p.Type(heading,157,40,211,19,p.ink);
                p.Stroke(54,61,261,61,2,p.ink);
                p.Type(imprint,157,95,209,38,p.blue,-.032f);
                p.Type(detail,157,139,211,13,p.ink);
                Block(.044f,.001f,0,.104f,.002f,.056f,Kraft);
                Plate(.044f,.00215f,0,.104f,.056f,p.Finish(heading));
                Rod(V(.001f,.0022f,0),V(.001f,.0027f,0),.0042f,Black);
                Loop(V(.001f,.0028f,0),.004f,.0009f,Gold);
                Push(V(-.0105f,.0038f,0),V(14,0,0));
                Loop(Vector3.zero,.0115f,.00076f,Tin);
                Loop(V(0,.0013f,0),.0115f,.00068f,Tin,315);
                Pop();
                Push(V(-.022f,0,0),V(0,-17,0));
                Vector3 Bow(int j,bool outer,float y) {
                    float a=PI*j/10;
                    if(!outer) return V(.0036f*Cos(a),y,.0036f*Sin(a));
                    return V(.015f*Cos(a)-.007f,y,.0146f*Sin(a));
                }
                for (int j=0;j<20;j++) {
                    var a=Bow(j,true,.0033f); var b=Bow(j+1,true,.0033f);
                    var c=Bow(j,false,.0033f); var d=Bow(j+1,false,.0033f);
                    var t=Vector3.down*.0033f;
                    Quad(c,d,b,a,Gold);
                    Quad(a,b,b+t,a+t,Gold);
                    Quad(c,c+t,d+t,d,Patina);
                    Quad(a+t,b+t,d+t,c+t,Patina);
                }
                Loop(V(0,.0034f,0),.0041f,.0005f,Patina);
                for(int i=0;i<3;i++) Block(-.009f-.0027f*i,.00347f,0,.0008f,.00034f,.017f,Patina);
                Block(-.021f,.00175f,0,.010f,.0035f,.015f,Gold);
                float x=-.025f, z=.005f;
                for(int j=0;j<13;j++) {
                    float x2=x-.003f;
                    float cut=j==12?-.003f:j%2==0?.005f:.001f+.002f*Sin(seed%31+j*4);
                    var a=V(x,.0029f,z); var b=V(x2,.0029f,cut);
                    var c=V(x,.0029f,-.005f); var d=V(x2,.0029f,-.005f);
                    var t=Vector3.down*.0029f;
                    Quad(a,c,d,b,Gold); Quad(a,b,b+t,a+t,Gold);
                    Quad(c,c+t,d+t,d,Gold); Quad(a+t,b+t,d+t,c+t,Gold);
                    if(j==12) Quad(b,d,d+t,b+t,Gold);
                    x=x2; z=cut;
                }
                Block(-.042f,.00303f,-.002f,.035f,.00026f,.0016f,Patina);
                Block(-.043f,.00327f,-.0035f,.036f,.00074f,.0011f,Gold);
                Pop();
            }

            Print Stub(string a,string b,string c)
            {
                var p=new Print(384,184,"f8d294",seed);
                p.Frame(14,12,372,172,3,p.ink);
                p.Frame(20,18,296,166,1,p.ink);
                p.Stroke(26,43,291,43,37,p.red);
                p.Type(a,158,45,241,23,C("fff2d2"));
                p.Type(b,159,97,243,39,p.ink);
                p.Type(c,159,142,251,15,p.blue);
                for(int j=0;j<18;j++) p.Stroke(307,3+10*j,307,8+10*j,2,p.ink);
                p.Type("RTE",340,40,42,13,p.ink);
                p.Type("6",340,89,44,46,p.red);
                p.Type("NOV",340,143,40,13,p.ink);
                return p;
            }
            public void Ticket()
            {
                Block(0,.001f,0,.185f,.002f,.09f,Kraft);
                Push(V(-.004f,.002f,.003f),V(0,-4,0));
                Block(-.082f,.0004f,0,.033f,.0008f,.038f,Ochre);
                Sheet(Stub(heading,imprint,detail).Finish(heading),.00085f,.183f,.089f,.0031f,true);
                Pop();
            }

            public void Punch()
            {
                Block(0,.004f,0,.231f,.008f,.194f,Kraft);
                Block(0,.011f,0,.222f,.006f,.188f,Paper);
                Block(-.004f,.0146f,-.002f,.226f,.0012f,.19f,Blue);
                Block(0,.016f,0,.22f,.0016f,.187f,Paper);
                var p=new Print(432,368,"dae0ca",seed);
                p.Frame(45,16,415,348,2,p.blue);
                p.Type(heading,253,43,290,24,p.ink);
                p.Stroke(45,66,415,66,2,p.blue);
                p.Type(imprint,228,91,319,23,p.red,-.025f);
                p.Type(detail,229,126,333,16,p.ink);
                for(int i=0;i<9;i++) p.Stroke(45,148+i*22,415,148+i*22,1,p.blue);
                for(int j=1;j<=5;j++) p.Stroke(45+60*j,148,45+60*j,348,1,p.blue);
                for(int j=0;j<25;j++) p.Stroke(34,15+j*14,34,20+j*14,1,p.red);
                Plate(0,.01698f,0,.22f,.186f,p.Finish(heading));
                Block(-.105f,.0175f,0,.017f,.003f,.193f,Ochre);
                Clip(-.078f,.018f,.094f);
                Box(V(-.081f,.0188f,.068f),V(.011f,.0013f,.028f),Blue,V(0,17,0));
                for(int j=-1;j<=1;j++) {
                    float z=j*.061f;
                    Rod(V(-.106f,.0191f,z-.005f),V(-.106f,.0191f,z+.005f),.00083f,Tin,6);
                }
                // Brass conductor's pliers, the sprung arms are open with a gap
                // between the hollow die and the round anvil. Toothed grip inset.
                Push(V(.007f,.0171f,-.035f),V(0,-11,0));
                Block(-.045f,.006f,0,.068f,.012f,.024f,Patina);
                Block(-.045f,.0125f,0,.067f,.002f,.023f,Gold);
                Block(-.022f,.025f,0,.019f,.036f,.026f,Gold);
                Rod(V(-.065f,.0134f,0),V(-.065f,.018f,0),.008f,Tin,12);
                Rod(V(-.065f,.018f,0),V(-.065f,.0185f,0),.004f,Black);
                Rod(V(-.065f,.024f,0),V(-.065f,.039f,0),.004f,Tin);
                Block(-.041f,.038f,0,.066f,.009f,.021f,Gold);
                Rod(V(-.023f,.030f,-.014f),V(-.023f,.030f,.014f),.0104f,Patina,14);
                Rod(V(-.023f,.030f,-.016f),V(-.023f,.030f,.016f),.0061f,Tin,10);
                Block(-.023f,.030f,-.0162f,.007f,.0014f,.0006f,Black);
                for(int s=-1;s<=1;s+=2) {
                    var a=V(-.017f,.026f+s*.010f,0);
                    var b=V(.024f,.030f+s*.023f,0);
                    var c=V(.089f,.032f+s*.025f,0);
                    Beam(a,b,.011f,.019f,Gold); Beam(b,c,.013f,.021f,Gold);
                    Rod(c-Vector3.forward*.0104f,c+Vector3.forward*.0104f,.0065f,Gold);
                    if (s<0) continue;
                    Block(.057f,.062f,0,.061f,.004f,.016f,Patina);
                    for(int j=0;j<9;j++)
                        Block(.032f+j*.006f,.0643f,0,.0023f,.001f,.0162f,Gold);
                }
                for(int k=0;k<5;k++) Loop(V(.015f,.021f+k*.0053f,0),.007f,.00115f,Tin);
                Pop();
            }

            public void Tracing()
            {
                Block(0,.0031f,0,.206f,.0062f,.269f,Kraft);
                Push(V(.005f,.0063f,-.089f),V(0,-3,0));
                Plate(0,0,0,.175f,.083f,Stub("ALDER REACH","ROUTE 6","NOV  7  1996").Finish("Counterfoil"));
                Pop();
                // A milky ghost of the upper edge of the ticket, printed into the
                // vellum to avoid transparent sorting against the bent front edge.
                var p=new Print(344,344,"dddcc7",seed);
                p.Type(heading,197,38,242,18,p.ink);
                p.Type(imprint,172,86,283,25,p.blue,-.02f);
                p.Type(detail,172,126,303,14,p.ink);
                for(int i=0;i<3;i++) {
                    int x=75+i*96;
                    p.Frame(x-30,171,x+31,229,1,p.ink);
                    p.Stroke(x-17,217,x+16,183,1,p.blue,.68f);
                    p.Stroke(x-15,181,x+13,216,1,p.blue,.58f);
                }
                p.Stroke(30,323,308,308,24,p.red,.21f);
                p.Stroke(29,307,313,292,2,p.ink,.28f);
                Block(.095f,.0066f,.077f,.034f,.0008f,.025f,Ochre);
                Push(V(0,0,.035f));
                Sheet(p.Finish(heading),.007f,.196f,.196f,.0018f,true);
                Pop();
                Clip(-.084f,.0085f,.134f);
            }

            // Punched tags use a web of quads between a circular hole and the
            // rectangular stock. The notches are missing geometry at the free end.
            static void Tag(int holes,int nicks,Material paper)
            {
                const float w=.026f;
                for (int k=0;k<holes;k++) {
                    float r=w/holes,x=-w+r+2*r*k;
                    Vector3 Rim(int j,bool outer) {
                        float a=PI*j/8;
                        var u=Cos(a); var v=Sin(a);
                        float scale=1/Max(Abs(u),Abs(v));
                        return outer ? V(x+u*scale*r,0,.031f+v*scale*.011f)
                                     : V(x+u*.0048f,0,.031f+v*.0048f);
                    }
                    for(int j=0;j<16;j++)
                        Quad(Rim(j,false),Rim(j+1,false),Rim(j+1,true),Rim(j,true),paper);
                    Loop(V(x,.0001f,.031f),.0053f,.00083f,Patina);
                }
                Quad(V(-w,0,.02f),V(w,0,.02f),V(w,0,-.025f),V(-w,0,-.025f),paper);
                for(int k=0;k<nicks;k++) {
                    float r=w/nicks,x=-w+r+2*r*k;
                    for(int j=-1;j<=1;j+=2) {
                        float l=x+j*r;
                        var a=V(l,0,-.025f); var b=V(x,0,-.025f);
                        var c=V(x+j*.0065f,0,-.041f);var d=V(l,0,-.041f);
                        if (j<0) Quad(a,b,c,d,paper);
                        else Quad(d,c,b,a,paper);
                    }
                }
                Block(0,.00018f,.009f,.039f,.00036f,.003f,Blue);
                Block(-.006f,.00018f,.003f,.027f,.00036f,.0013f,Blue);
            }

            public void Hooks()
            {
                var walnut=M("775039","wood",.37f);
                Block(0,.009f,.002f,.295f,.018f,.151f,walnut);
                Block(0,.018f,-.067f,.296f,.008f,.012f,walnut);
                Push(V(0,.0175f,-.007f),V(18,0,0));
                Block(0,.082f,.006f,.284f,.164f,.018f,walnut);
                var p=new Print(512,52,"e2cf9c",seed);
                p.Frame(4,4,507,47,2,p.red);
                p.Type(heading,256,27,466,31,p.ink);
                Face(0,.144f,-.0032f,.236f,.025f,p.Finish(heading));
                for(int i=-1;i<=1;i++) {
                    float x=.089f*i;
                    float hook=x+(i<0?0:-.013f);
                    Rod(V(hook,.106f,-.002f),V(hook,.106f,-.011f),.010f,Patina,12);
                    Rod(V(hook,.105f,-.004f),V(hook,.105f,-.029f),.0026f,Gold,8);
                    Rod(V(hook,.105f,-.029f),V(hook,.115f,-.033f),.0026f,Gold,8);
                    Push(V(x,.072f,-.019f),V(-90,0,0));
                    Tag(i<0?1:2,i==0?2:1,Paper);
                    Pop();
                }
                for (int i=-1;i<=1;i+=2) for (int j=-1;j<=1;j+=2) {
                    float y=j<0?.017f:.143f;
                    Rod(V(i*.128f,y,-.003f),V(i*.128f,y,-.005f),.004f,Tin,8);
                }
                Pop();
                var label=new Print(512,56,"deb67a",seed);
                label.Type(imprint,104,30,182,27,label.red);
                label.Type(detail,345,30,290,24,label.ink);
                Plate(0,.0182f,-.041f,.228f,.024f,label.Finish("Rack legend"));
                Block(-.124f,.0185f,-.042f,.019f,.0014f,.029f,Ochre);
            }

            public void Window()
            {
                // An accordion of four cut bays, standing on its own folded feet.
                // The reverse tag is visible from behind or across the apertures.
                var card=M("c69664","paint",.24f);
                for(int j=0;j<4;j++) {
                    float z=j%2==0?.015f:-.015f;
                    float x=-.142f+j*.071f;
                    Vector3 P(float u,float y) => V(x+.071f*u,y,z*(1-2*u)-.021f);
                    void Strip(float a,float b,float top,float bottom,Material m) {
                        Quad(P(a,top),P(b,top),P(b,bottom),P(a,bottom),m);
                    }
                    Strip(0,1,.112f,.090f,card); Strip(0,1,.046f,0,card);
                    Strip(0,.215f,.090f,.046f,card); Strip(.785f,1,.09f,.046f,card);
                    var a=P(0,.112f); var b=P(1,.112f);
                    var t=P(.50f,.151f);
                    Tri(a,t,b,j%2==0?Kraft:Ochre);
                    Beam(a,t,.003f,.0027f,Blue); Beam(t,b,.003f,.0027f,Blue);
                    Beam(P(.20f,.045f),P(.80f,.045f),.003f,.003f,Paper);
                    var f=P(0,.0006f); var g=P(1,.0006f);
                    Quad(g,f,f+Vector3.forward*.064f,g+Vector3.forward*.064f,card);
                }
                var p=new Print(440,48,"efe0bb",seed);
                p.Type(heading,220,25,411,28,p.ink);
                Block(0,.104f,-.037f,.251f,.021f,.002f,Kraft);
                Face(0,.104f,-.0382f,.248f,.020f,p.Finish(heading));
                var sill=new Print(408,48,"ddaa67",seed);
                sill.Type(detail,204,24,381,23,sill.ink);
                Block(0,.024f,-.037f,.25f,.027f,.002f,Kraft);
                Face(0,.024f,-.0382f,.248f,.026f,sill.Finish("Sill strip"));
                Push(V(.043f,.002f,.051f),V(0,-9,0));
                Tag(2,1,Gold);
                var mark=new Print(192,44,"eabb73",seed);
                mark.Type(imprint,96,22,175,24,mark.ink);
                Plate(0,.0006f,-.011f,.042f,.011f,mark.Finish("Return portion"));
                Pop();
            }

            static void Fastener(float x,float y,float z)
            {
                Rod(V(x,y,z),V(x,y+.0021f,z),.0046f,Tin,10);
                Box(V(x,y+.00235f,z),V(.0066f,.0006f,.001f),Black,V(0,37,0));
            }

            public void Dial()
            {
                var enamel=M("982e22","metal",.36f,.13f);
                Block(0,.045f,.012f,.279f,.09f,.177f,enamel);
                Block(0,.092f,.012f,.282f,.004f,.181f,Black);
                Block(0,.102f,.012f,.286f,.016f,.184f,enamel);
                Block(0,.1108f,.012f,.274f,.0018f,.17f,Patina);
                Block(0,.1117f,.012f,.266f,.0016f,.162f,enamel);
                for(int j=-1;j<=1;j+=2) {
                    Rod(V(j*.053f,.093f,.100f),V(j*.104f,.093f,.100f),.006f,Tin);
                    for(int k=-1;k<=1;k+=2) Fastener(j*.126f,.1126f,.012f+k*.073f);
                }
                var p=new Print(448,212,"e7d1a4",seed);
                p.Frame(8,8,439,203,4,p.ink);
                p.Frame(14,14,433,197,1,p.ink);
                p.Type(heading,224,51,379,32,p.ink);
                p.Type(imprint,224,106,375,33,p.red,-.03f);
                p.Stroke(39,138,409,138,2,p.ink);
                p.Type(detail,224,168,378,23,p.ink);
                Plate(0,.11275f,.013f,.193f,.092f,p.Finish(heading));
                // Brass hasp over the seam, with three independent knurled drums.
                Block(0,.078f,-.081f,.078f,.053f,.007f,Gold);
                Block(0,.068f,-.085f,.061f,.026f,.003f,Black);
                Rod(V(-.039f,.098f,-.085f),V(.039f,.098f,-.085f),.0055f,Patina,10);
                var dial=new Print(56,64,"f3deb3",seed);
                dial.Type("0",28,32,46,43,dial.ink);
                var zero=dial.Finish("Drum reset");
                for(int i=-1;i<=1;i++) {
                    float x=i*.019f;
                    Rod(V(x-.0072f,.068f,-.087f),V(x+.0072f,.068f,-.087f),.014f,Gold,12);
                    for(int j=0;j<5;j++) {
                        float a=PI*(j-2)/5;
                        float y=.068f+.0141f*Sin(a);
                        float z=-.087f-.0141f*Cos(a);
                        Rod(V(x-.007f,y,z),V(x+.007f,y,z),.0009f,Patina,5);
                    }
                    Push(V(x,.076f,-.0994f),V(33,0,0));
                    Face(0,0,-.00055f,.012f,.013f,zero);
                    Pop();
                }
                Block(-.10f,.1131f,-.038f,.031f,.001f,.022f,Ochre);
            }

            public void Slot()
            {
                var oak=M("714931","wood",.38f);
                Block(0,.017f,0,.309f,.034f,.190f,oak);
                Block(0,.038f,0,.299f,.008f,.181f,Patina);
                Block(0,.044f,0,.289f,.004f,.172f,Gold);
                Block(0,.0467f,-.029f,.249f,.0015f,.035f,Black);
                Block(0,.0502f,-.042f,.248f,.005f,.007f,Patina);
                Rod(V(-.127f,.052f,-.011f),V(.127f,.052f,-.011f),.004f,Tin);
                Box(V(0,.050f,-.021f),V(.237f,.003f,.020f),Gold,V(-12,0,0));
                Block(0,.048f,-.067f,.044f,.001f,.022f,Ochre);
                for(int i=-1;i<=1;i+=2) for(int j=-1;j<=1;j+=2)
                    Fastener(.130f*i,.0461f,.073f*j);
                // A forward-raked counting head behind the ticket throat.
                Block(0,.080f,.042f,.239f,.068f,.069f,Patina);
                Push(V(0,.084f,.005f),V(22,0,0));
                Block(0,0,0,.242f,.074f,.012f,Gold);
                var p=new Print(352,164,"f3dbab",seed);
                p.Frame(5,6,345,157,2,p.ink);
                p.Type(heading,176,38,315,29,p.ink);
                p.Type(imprint,176,83,316,28,p.red);
                p.Type(detail,176,129,312,17,p.ink);
                Face(-.050f,0,-.0062f,.124f,.057f,p.Finish(heading));
                Block(.066f,0,-.007f,.092f,.041f,.003f,Black);
                var number=new Print(48,72,"262621",seed);
                number.Type("0",24,36,40,45,C("f6ead2"));
                var digit=number.Finish("Tally counter");
                for(int j=0;j<4;j++)
                    Face(.036f+.020f*j,0,-.0088f,.016f,.026f,digit);
                Pop();
                Rod(V(.117f,.083f,.042f),V(.134f,.083f,.042f),.0046f,Tin);
                Rod(V(.133f,.083f,.042f),V(.133f,.130f,.062f),.0039f,Tin);
                Rod(V(.125f,.13f,.062f),V(.147f,.13f,.062f),.009f,Black);
            }
        }
    }
}
