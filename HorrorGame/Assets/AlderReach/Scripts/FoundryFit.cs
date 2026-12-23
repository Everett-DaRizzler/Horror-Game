using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    /// <summary>
    /// Detail kit for the two original industrial sites. Dimensions are metres in the
    /// local frames used by Industry, WorksPlant and WorksPump. All parts are static,
    /// visual only, and combined by assembly under their existing landmarks.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FoundryFit : MonoBehaviour
    {
        public int Assemblies => objects.Count;
        public int Triangles { get; private set; }
        public int Vertices { get; private set; }
        public int Reels { get; private set; }
        public int Gauges { get; private set; }

        Material skin;
        readonly List<GameObject> objects = new(6);
        readonly List<Mesh> meshes = new(6);

        void Start()
        {
            // Only the render camera owns additions. In-process network tests
            // also instantiate camera-disabled peers in this same physical scene.
            if (!TryGetComponent<Camera>(out var view) || !view.enabled) return;
            var yard = GameObject.Find("07   Mill Yard");
            var works = GameObject.Find("09   Pump House");
            if (!yard && !works) return;
            var lit = Shader.Find("HDRP/Lit");
            var paint = Resources.Load<Texture2D>("Foundry/Millwork");
            var normal = Resources.Load<Texture2D>("Foundry/MillworkN");
            var mask = Resources.Load<Texture2D>("Foundry/MillworkM");
            if (!lit || !paint || !normal || !mask) return;

            skin = new Material(lit){name = "Alder Reach / foundry steel and timber", hideFlags = HideFlags.DontSave};
            skin.SetColor("_BaseColor", Color.white);
            skin.SetTexture("_BaseColorMap", paint);
            skin.SetTexture("_NormalMap", normal);
            skin.SetTexture("_MaskMap", mask);
            skin.SetFloat("_NormalScale", .84f);
            skin.SetFloat("_AORemapMin", 0);
            skin.SetFloat("_AORemapMax", 1);
            skin.SetFloat("_MetallicRemapMin", 0);
            skin.SetFloat("_MetallicRemapMax", 1);
            skin.SetFloat("_SmoothnessRemapMin", 0);
            skin.SetFloat("_SmoothnessRemapMax", 1);
            HDMaterial.ValidateMaterial(skin);

            var kit = new Lathe();
            if (yard)
            {
                kit.Lift();
                Fit(kit, yard, "Mill / lift no. 2 fittings", P(6.25f,.004f,5.76f),87,.067f);
                Reel(6.22f,.016f,9.19f,29,.63f);
                Reel(6.117f,.014f,11.481f,-16,.451f);
                Reel(8.672f,.137f,50.71f,43,.86f);
                void Reel(float x,float y,float z,float yaw,float radius)
                {
                    kit.Drum(radius,Reels);
                    Fit(kit,yard,"Mill / cable reel "+(++Reels),P(x,y+radius,z),yaw,.038f);
                }
            }
            if (works)
            {
                kit.Gauge(-3.763f, .79f);
                kit.Gauge(-6.379f, 1.22f);
                Gauges = 2;
                Fit(kit,works,"Pump / filled gauges and valves",Vector3.zero,0,.066f);
                kit.Gantry();
                Fit(kit,works,"Pump / rail unions and tangs",Vector3.zero,0,.184f);
            }
        }

        void Fit(Lathe kit, GameObject site, string title, Vector3 p, float yaw, float distance)
        {
            var mesh=kit.Take(title);
            Triangles+=(int)mesh.GetIndexCount(0)/3;
            Vertices+=mesh.vertexCount;
            meshes.Add(mesh);
            var node=new GameObject(title){layer=site.layer,hideFlags=HideFlags.DontSave};
            objects.Add(node);
            node.transform.SetParent(site.transform,false);
            node.transform.SetLocalPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rd=node.AddComponent<MeshRenderer>();
            rd.sharedMaterial=skin;
            rd.motionVectorGenerationMode=MotionVectorGenerationMode.Camera;
            rd.lightProbeUsage=LightProbeUsage.Off;
            rd.reflectionProbeUsage=ReflectionProbeUsage.Off;
            // Use the existing cast shadow of the host and avoid submitting
            // thousands of tiny mechanical parts to all local point lights.
            rd.shadowCastingMode=ShadowCastingMode.Off;
            var lod=node.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(distance,new Renderer[]{rd})});
            lod.RecalculateBounds();
        }

        void OnEnable() { foreach(var obj in objects) if(obj)obj.SetActive(true); }
        void OnDisable() { foreach(var obj in objects) if(obj)obj.SetActive(false); }
        void OnDestroy()
        {
            foreach(var obj in objects) if(obj)Destroy(obj);
            foreach(var m in meshes) if(m)Destroy(m);
            if (skin)Destroy(skin);
        }

        static Vector3 P(float x,float y,float z) => new(x,y,z);

        // One 4 by 4 swatch sheet. The inset keeps a guard band for mip filtering.
        enum Stock { Zinc,Cast,Tread,Oak,Brass,Ocher,Seat,Steel,Dial,Rubber,Pine,Stripe,Red,Trim,Plate,Fibre }

        sealed class Lathe
        {
            const float Tau = PI*2;
            const Stock Zinc=Stock.Zinc, Cast=Stock.Cast, Tread=Stock.Tread, Oak=Stock.Oak,
                Brass=Stock.Brass, Ocher=Stock.Ocher, Seat=Stock.Seat, Steel=Stock.Steel,
                Dial=Stock.Dial, Rubber=Stock.Rubber, Pine=Stock.Pine, Stripe=Stock.Stripe,
                Red=Stock.Red, Trim=Stock.Trim, Plate=Stock.Plate, Fibre=Stock.Fibre;
            static readonly Vector3 X=Vector3.right, Y=Vector3.up, Z=Vector3.forward;
            readonly List<Vector3> points=new(24000),normals=new(24000);
            readonly List<Vector2> uv=new(24000);
            readonly List<int> faces=new(72000);

            public Mesh Take(string title)
            {
                var mesh=new Mesh{name=title,hideFlags=HideFlags.DontSave};
                if(points.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetUVs(0,uv);
                mesh.SetTriangles(faces,0,true);
                mesh.RecalculateTangents();
                mesh.UploadMeshData(true);
                points.Clear(); normals.Clear(); uv.Clear(); faces.Clear();
                return mesh;
            }

            int Add(Vector3 p,Vector3 normal,Stock tile,float u,float v)
            {
                int n=(int)tile;
                points.Add(p);
                normals.Add(normal);
                uv.Add(new Vector2((n%4+.018f+u*.964f)*.25f,
                    1-(n/4+.982f-v*.964f)*.25f));
                return points.Count-1;
            }
            void Tri(int a,int b,int c) {faces.Add(a);faces.Add(b);faces.Add(c);}
            void Quad(int a,int b,int c,int d) {Tri(a,b,c);Tri(c,d,a);}

            // A face can use part of its wood grain tile, keeping the grain vertical.
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Stock tile,float u0=0,float u1=1,
                float v0=0,float v1=1)
            {
                var n=Vector3.Cross((b-a).normalized,(c-b).normalized).normalized;
                int first=Add(a,n,tile,u0,v0);
                Add(b,n,tile,u1,v0); Add(c,n,tile,u1,v1); Add(d,n,tile,u0,v1);
                Quad(first,first+1,first+2,first+3);
            }

            void Box(Stock tile,Vector3 centre,Vector3 size,float bevel=0,Vector3 rotation=default)
            {
                var q=Quaternion.Euler(rotation);
                var x=q*X;var y=q*Y;var z=q*Z;
                float a=size.x*.5f,b=size.y*.5f,c=size.z*.5f;
                float r=Min(bevel,.89f*Min(a,Min(b,c)));
                void Side(Vector3 n,float w,Vector3 u,float h,Vector3 v,float d)
                {
                    var p=centre+w*n;
                    if(r<=0){
                        Face(p-u*h-v*d,p+u*h-v*d,p+u*h+v*d,p-u*h+v*d,tile);
                        return;
                    }
                    int start=points.Count;
                    for(int j=0;j<4;j++) for(int i=0;i<4;i++)
                    {
                        float f=i<2?-1:1,g=j<2?-1:1;
                        var normal=(n+((i==0||i==3)?f*u:Vector3.zero)+((j==0||j==3)?g*v:Vector3.zero)).normalized;
                        var corner=p-n*r+u*(f*(h-r))+v*(g*(d-r));
                        Add(corner+normal*r,normal,tile,i==0?0:i==3?1:i==1?r/(2*h):1-r/(2*h),
                            j==0?0:j==3?1:j==1?r/(2*d):1-r/(2*d));
                        if(i==0||j==0)continue;
                        int k=start+4*j+i;
                        Quad(k-5,k-4,k,k-1);
                    }
                }
                Side(z,c,x,a,y,b); Side(-z,c,-x,a,y,b);
                Side(x,a,-z,c,y,b); Side(-x,a,z,c,y,b);
                Side(y,b,x,a,-z,c); Side(-y,b,x,a,z,c);
            }

            // A turned sleeve. Independent end normals preserve the turned lip.
            void Axle(Stock t, Vector3 a, Vector3 b, float radius, int count=10,
                float endRadius=-1, bool capped=true, bool hex=false)
            {
                var vector=b-a;
                float length=vector.magnitude;
                if(length<.00001f)return;
                var axis=vector/length;
                var u=Vector3.Cross(axis,Abs(axis.y)>.85f?X:Y).normalized;
                var v=Vector3.Cross(axis,u);
                float end=endRadius<0?radius:endRadius;
                float slope=(radius-end)/length;
                var pr=u;
                for(int j=0;j<=count;j++)
                {
                    float f=(float)j/count,angle=f*Tau;
                    var r=Cos(angle)*u+Sin(angle)*v;
                    if(hex){
                        if(j>0)Face(a+pr*radius,a+r*radius,b+r*end,b+pr*end,t);
                    } else {
                        var nn=(r+axis*slope).normalized;
                        int w=Add(a+r*radius,nn,t,f,0);
                        Add(b+r*end,nn,t,f,1);
                        if(j>0)Quad(w-2,w,w+1,w-1);
                    }
                    pr=r;
                }
                if(!capped)return;
                Disc(t,a,u,-v,radius,count);
                Disc(t,b,u,v,end,count);
            }
            void Disc(Stock t,Vector3 centre,Vector3 u,Vector3 v,float r,int count)
            {
                var norm=Vector3.Cross(u,v).normalized;
                int start=Add(centre,norm,t,.5f,.5f);
                for(int i=0;i<=count;i++)
                {
                    float k=Tau*i/count;
                    float x=Cos(k),y=Sin(k);
                    int ix=Add(centre+r*(x*u+y*v),norm,t,.5f+.5f*x,.5f+.5f*y);
                    if(i>0)Tri(start,ix-1,ix);
                }
            }
            void Nut(Vector3 p, Vector3 axis, float radius,Stock material)
            {
                Axle(Cast,p-axis*(.22f*radius),p+axis*(.13f*radius),radius*1.29f,10);
                Axle(material,p+axis*(.12f*radius),p+axis*(.77f*radius),radius,6,radius*.92f,true,true);
            }

            // A rolled seam or wire with a circular section. The same sweep
            // also follows the alternating pitch of cable on the drums.
            void Coil(Stock tile,Vector3 p,Vector3 u,Vector3 v,float radius,float wire,
                int steps=28,int sides=6,float travel=0,float turns=1)
            {
                var axis=Vector3.Cross(u,v).normalized;
                float slope=travel/(Tau*turns*radius);
                float normalize=1/Sqrt(1+slope*slope);
                for(int j=0;j<=steps;j++)
                {
                    float k=(float)j/steps,ang=Tau*k*turns;
                    var radial=u*Cos(ang)+v*Sin(ang);
                    var center=p+radial*radius+axis*(travel*k);
                    var across=(axis-slope*(-u*Sin(ang)+v*Cos(ang)))*normalize;
                    for(int i=0;i<=sides;i++)
                    {
                        float f=(float)i/sides;
                        var normal=radial*Cos(Tau*f)+across*Sin(Tau*f);
                        int r=Add(center+normal*wire,normal,tile,k,f);
                        if(i!=0&&j!=0)Quad(r-sides-2,r-1,r,r-sides-1);
                    }
                }
            }

            void Line(Stock stock,float radius,params Vector3[] path)
            {
                for(int i=1;i<path.Length;i++)Axle(stock,path[i-1],path[i],radius,7);
            }

            public void Drum(float r,int variant)
            {
                // The original drum and wooden chocks remain the solid core.
                // The last winding wraps over its ridged cable pack.
                Coil(Rubber,-Z*(.455f*r),X,Y,.647f*r,.035f*r,350,6,.91f*r,13);
                // The original power lead cuts straight through the stave at
                // this point. Fit a steel eye and a flexible two-band boot
                // along the actual lead, between the two original cable points.
                if (variant==0)
                {
                    var outlet=P(-.23938f,-.39975f,-.394f);
                    var axis=P(-.14571f,-.358f,-.42606f).normalized;
                    Axle(Cast,outlet+Z*.012f,outlet-Z*.0075f,.068f,22);
                    Coil(Trim,outlet-Z*.008f,X,Y,.061f,.006f,26,6);
                    Axle(Rubber,outlet-axis*.016f,outlet+axis*.086f,.047f,18,.034f);
                    foreach(float k in new[]{.031f,.058f})
                        Axle(Trim,outlet+k*axis,outlet+(k+.011f)*axis,.043f,14);
                    for(int i=-1;i<=1;i+=2)Nut(outlet-Z*.009f+X*(i*.052f),-Z,.008f,Zinc);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    Vector3 axis=Z*side;
                    for(int k=-7;k<7;k++)
                    {
                        float u0=Max(-.989f,k*.146f+.004f);
                        float u1=Min(.989f,(k+1)*.146f-.004f);
                        int seed=Abs(53*k+13*variant+side);
                        float z=.6234f+(seed%4)*.0019f;
                        Stock wood=seed%6<=1?Oak:Pine;
                        Vector3 Edge(float x,int sign,float d)=>r*P(side*x,sign*Sqrt(Max(.0001f,.998f-x*x)),side*d);
                        float start=((seed*11)%17)*.042f;
                        int parts=Abs(k)>5?7:3;
                        for(int m=0;m<parts;m++)
                        {
                            float a=Lerp(u0,u1,(float)m/parts),b=Lerp(u0,u1,(float)(m+1)/parts);
                            float sa=start+(a-u0)*1.7f,sb=start+(b-u0)*1.7f;
                            Face(Edge(a,-1,z),Edge(b,-1,z),Edge(b,1,z),Edge(a,1,z),
                                wood,sa,sb,.5f-.47f*Sqrt(1-a*a),.5f+.47f*Sqrt(1-a*a));
                            Face(Edge(a,1,z),Edge(b,1,z),Edge(b,1,.61f),Edge(a,1,.61f),Oak);
                            Face(Edge(b,-1,z),Edge(a,-1,z),Edge(a,-1,.61f),Edge(b,-1,.61f),Oak);
                        }
                        Face(Edge(u0,-1,z),Edge(u0,1,z),Edge(u0,1,.61f),Edge(u0,-1,.61f),Oak);
                        Face(Edge(u1,1,z),Edge(u1,-1,z),Edge(u1,-1,.61f),Edge(u1,1,.61f),Oak);

                        // Recessed nail heads at alternating distances down the planks.
                        float x=(u0+u1)*.5f,y=Sqrt(Max(.008f,.903f-x*x));
                        for(int end=-1;end<=1;end+=2)
                        {
                            var nail=P(x*side,y*end*.91f,side*z)*r;
                            Axle(seed%3==0?Cast:Steel,nail-axis*(r*.008f),nail+axis*(r*.004f),.014f*r,7);
                        }
                    }
                    Coil(Cast,axis*(.62f*r),X,Y,.986f*r,.017f*r,54,5);
                    Coil(Trim,axis*(.635f*r),X,Y,.306f*r,.012f*r,32,5);
                    Coil(Steel,axis*(.67f*r),X,Y,.117f*r,.018f*r,24,7);
                    for(int j=0;j<8;j++)
                    {
                        float t=Tau*(j+.5f)/8;
                        Nut(P(.247f*Cos(t),.247f*Sin(t),.64f*side)*r,axis,.026f*r,j%3==0?Zinc:Trim);
                    }
                }
            }

            public void Gauge(float x,float angle)
            {
                // Attach to WorksPump's 262 mm casting, just ahead of the old
                // coarse pointer. The dial reads toward the walkway, local -Z.
                Vector3 centre=P(x,1.956f,3.831f);
                Axle(Steel,centre+Z*.035f,centre+Z*.002f,.119f,44,.116f);
                Coil(Zinc,centre,X,Y,.111f,.0097f,52,8);
                Coil(Rubber,centre-Z*.0013f,X,Y,.1015f,.0037f,46,5);
                int origin=Add(centre,-Z,Dial,.5f,.5f);
                for(int i=0;i<=48;i++)
                {
                    float t=i*Tau/48;
                    int ring=Add(centre+P(Cos(t),-Sin(t),0)*.103f,-Z,Dial,
                        .5f+.5f*Cos(t),.5f-.5f*Sin(t));
                    if(i>0)Tri(origin,ring-1,ring);
                }
                Vector3 pivot=centre-Z*.005f;
                Vector3 dir=P(Cos(angle*PI),Sin(angle*PI),0);
                Axle(Red,pivot-dir*.023f,pivot+dir*.089f,.0046f,7,.0011f);
                Axle(Cast,pivot+Z*.006f,pivot-Z*.005f,.009f,14);
                Axle(Brass,pivot-Z*.005f,pivot-Z*.007f,.0064f,10);
                for(int i=0;i<6;i++){
                    var rim=centre+P(Cos(Tau*i/6),Sin(Tau*i/6),0)*.119f;
                    Nut(rim+Z*.008f,-Z,.0065f,Brass);
                }
                // A needle valve on the threaded nipple, with a cast handwheel.
                var tap=P(x,1.744f,3.933f);
                Axle(Brass,tap-.071f*Y,tap+.06f*Y,.039f,8,.037f,true,true);
                Axle(Cast,tap,tap+X*.112f,.023f,10,.019f);
                Axle(Zinc,tap+.084f*X,tap+.136f*X,.0136f,10);
                var hand=tap+.134f*X;
                Coil(Red,hand,Y,Z,.065f,.008f,26,6);
                for(int i=0;i<4;i++){
                    var sp=Y*Cos(.27f+i*PI*.5f)+Z*Sin(.27f+i*PI*.5f);
                    Axle(Red,hand,hand+.065f*sp,.0066f,7);
                }
                Nut(hand,X,.011f,Zinc);
                foreach(float step in new[]{-.064f,-.045f,.044f,.061f})
                    Axle(Trim,tap+step*Y,tap+(step+.009f)*Y,.041f,10);
            }
            public void Gantry()
            {
                // Rail couplings and exposed fastening lugs sit over the original
                // yellow bands. The grip remains at the original 1.051 m centre.
                for(int side=-1;side<=1;side+=2)
                for(int k=0;k<8;k++)
                {
                    Vector3 seat=P(.993f*side,1.051f,-5.883f+k*1.541f);
                    Axle(Cast,seat-Z*.061f,seat+Z*.061f,.041f,14);
                    Axle(Trim,seat-Z*.056f,seat-Z*.041f,.0445f,14);
                    Axle(Trim,seat+Z*.041f,seat+Z*.056f,.0445f,14);
                    Axle(Cast,seat-Y*.074f,seat,.039f,12);
                    Nut(seat-X*side*.038f,-X*side,.011f,Zinc);
                    Axle(Cast,seat-Y*.52f-Z*.062f,seat-Y*.52f+Z*.062f,.034f,10);
                }
            }

            void Wheel(int side,bool front)
            {
                float radius=front?.348f:.273f;
                var outwards=X*side;
                var hub=P(side*.611f,radius,front?-.764f:.799f);
                // Successive turned edges soften the original tyre/hub step.
                Coil(Tread,hub-outwards*.007f,Y,Z,radius*.839f,.026f,36,7);
                Coil(Rubber,hub-outwards*.017f,Y,Z,radius*.936f,.021f,36,7);
                Coil(Cast,hub+outwards*.008f,Y,Z,radius*.655f,.014f,32,6);
                Coil(Trim,hub+outwards*.016f,Y,Z,radius*.583f,.009f,36,6);
                Coil(Cast,hub+outwards*.031f,Y,Z,radius*.467f,.013f,28,6);
                Axle(Trim,hub+outwards*.056f,hub+outwards*.069f,radius*.198f,14,radius*.163f);
                Axle(Cast,hub+outwards*.069f,hub+outwards*.073f,radius*.149f,12,radius*.146f);
                Nut(hub+.073f*outwards,outwards,.022f,Zinc);
                for(int k=0;k<7;k++)
                {
                    float a=k*Tau/7;
                    var radial=Y*Sin(a)+Z*Cos(a);
                    Axle(Cast,hub+radial*(radius*.368f)+outwards*.035f,
                        hub+radial*(radius*.368f)+outwards*.04f,.023f,8);
                    Nut(hub+radial*(radius*.368f)+outwards*.067f,outwards,.011f,Zinc);
                    var vent=hub+(Y*Sin(a+.396f)+Z*Cos(a+.396f))*radius*.525f;
                    Axle(Rubber,vent+outwards*.009f,vent+outwards*.019f,radius*.049f,9);
                }
                // Moulded chevrons. Stop raised rubber at the floor contact.
                for(int j=0;j<24;j++){
                    float a=Tau*j/24;
                    var radial=Y*Cos(a)+Z*Sin(a);
                    if(radial.y<-.965f)continue;
                    var basePoint=hub-outwards*.116f+radial*(radius+.009f);
                    for(int flank=-1;flank<=1;flank+=2){
                        var tread=basePoint+X*(.056f*flank);
                        Box(Tread,tread,P(.122f,.015f,.034f),0,P(a*Rad2Deg,-flank*12,0));
                    }
                }
            }

            void Mast(int side)
            {
                var outwards=X*side;
                var cap=P(.397f*side,2.031f,-1.2f);
                Box(Steel,cap,P(.139f,.065f,.243f),.009f);
                Axle(Cast,cap-outwards*.12f,cap+outwards*.058f,.075f,14);
                Nut(cap+outwards*.065f,outwards,.032f,Trim);
                // Return sheave, retaining pin, grease nipple and polished lift ram.
                var pulley=P(.22f*side,1.898f,-1.165f);
                Axle(Tread,pulley-.065f*X,pulley+.065f*X,.094f,18);
                Axle(Zinc,pulley-.073f*X,pulley+.073f*X,.056f,16);
                Nut(pulley+.071f*outwards,outwards,.021f,Brass);
                Axle(Zinc,P(.238f*side,1.397f,-1.16f),pulley,.031f,14);
                Axle(Trim,P(.238f*side,1.383f,-1.16f),P(.238f*side,1.432f,-1.16f),.054f,12);
                for(int i=0;i<3;i++){
                    var c=P(.238f*side,1.403f+.019f*i,-1.16f);
                    Axle(Cast,c,c+Y*.008f,.055f,12);
                }
                for(int j=0;j<12;j++){
                    var pin=P(.411f*side,.362f+.139f*j,-1.307f);
                    Nut(pin,-Z,.012f,j%3==0?Trim:Cast);
                }
                var bar=P(.463f*side,.742f,-1.2f);
                Axle(Cast,bar-Y*.276f,bar+Y*.187f,.021f,8);
                Line(Rubber,.013f,bar,bar+P(.06f*side,-.102f,-.003f),bar+P(.077f*side,-.273f,.069f),
                    bar+P(.07f*side,-.309f,.214f),bar+P(0,-.276f,.346f));
                foreach(float height in new[]{-.223f,.075f})
                {
                    var x=bar+Y*height;
                    Axle(Trim,x,x+.027f*Y,.027f,8);
                }

                // Black serrated heel pad, brake piping and the retaining clips.
                Box(Steel,P(.556f*side,.535f,-.121f),P(.146f,.021f,.512f),.006f);
                Box(Ocher,P(.591f*side,.554f,-.119f),P(.084f,.031f,.526f),.008f);
                for(int k=0;k<12;k++)
                    Box(Trim,P(.61f*side,.588f,-.355f+.043f*k),P(.064f,.016f,.014f));
                var stop=P(.281f*side,.927f,-1.507f);
                Box(Ocher,stop,P(.176f,.084f,.112f),.008f);
                Nut(stop-.056f*Z,-Z,.022f,Trim);
                Axle(Zinc,stop+.033f*Y,stop+.11f*Y,.011f);
                Axle(Tread,stop+.098f*Y,stop+.151f*Y,.024f);
            }

            void Flank(int side)
            {
                Vector3 outward=X*side;
                // A curved steel grab, mounted on the front upright on two flanges.
                var a=P(.495f*side,1.182f,-.609f);
                var b=a+P(.001f*side,.456f,.061f);
                Line(Trim,.016f,a,a+P(side*.092f,.036f,.006f),a+P(side*.108f,.061f,.014f),
                    b+P(side*.108f,-.062f,-.006f),b+P(side*.091f,-.038f,-.004f),b);
                Line(Rubber,.021f,a+P(side*.108f,.101f,.02f),b+P(side*.108f,-.106f,-.012f));
                Nut(a+.032f*outward,outward,.024f,Cast);
                Nut(b+.032f*outward,outward,.024f,Cast);
                var rail=P(.526f*side,1.62f,.757f);
                Box(Ocher,rail,P(.038f,.51f,.096f),.008f);
                for(int j=0;j<3;j++)Nut(rail+P(.021f*side,.193f*(j-1),0),outward,.012f,Cast);
                // Rolled edge of the bonnet, removable lower service panel and bolts.
                var box=P(.551f*side,.668f,.469f);
                Box(Steel,box,P(.029f,.326f,.71f),.011f);
                Box(Ocher,box+.014f*outward,P(.019f,.297f,.685f),.008f);
                for(int j=0;j<2;j++)for(int k=-1;k<=1;k++)
                    Nut(box+P(.024f*side,(j-.5f)*.231f,.304f*k),outward,.012f,j==0?Cast:Zinc);
                var sign=box+.026f*outward-Z*.141f;
                var across=-Z*side*.125f;
                Face(sign-across-Y*.079f,sign+across-Y*.079f,sign+across+Y*.079f,sign-across+Y*.079f,Plate,1,0);
                for(int j=0;j<6;j++){
                    var vent=box+.024f*outward+Z*(.061f+j*.044f);
                    Box(Cast,vent,P(.014f,.159f,.025f));
                    Box(Steel,vent+outward*.009f+Z*.009f,P(.013f,.164f,.013f));
                }
                Box(Ocher,P(.54f*side,.956f,.568f),P(.052f,.079f,.932f),.019f);
                Box(Trim,P(.54f*side,.993f,.565f),P(.023f,.017f,.91f),.007f);
                var light=P(.55f*side,.928f,.953f);
                Box(Steel,light,P(.052f,.132f,.237f),.02f);
                Box(Red,light+outward*.026f,P(.032f,.093f,.195f),.014f);
                for(int i=0;i<6;i++)Box(Ocher,light+P(.042f*side,0,(i-2.5f)*.031f),P(.004f,.084f,.004f));

                // A bound elbow pad on the existing side restraint.
                var arm=P(.437f*side,1.208f,.288f);
                Box(Seat,arm,P(.081f,.064f,.511f),.028f);
                Box(Rubber,arm-Y*.017f,P(.086f,.029f,.495f),.011f);
                for(int i=-1;i<=1;i+=2)
                    Nut(arm+outward*.043f+P(0,-.014f,i*.158f),outward,.008f,Trim);
                // The clamped fuel bottle sits behind the seat. Follow its original axis.
                Vector3 cylinder=P(0,1.246f,.921f);
                Axle(Trim,cylinder+outward*.347f,cylinder+outward*.389f,.145f,22,.117f);
                Axle(Zinc,cylinder+outward*.389f,cylinder+outward*.408f,.117f,20,.079f);
                Coil(Zinc,cylinder+outward*.35f,Y,Z,.141f,.009f,26);
                Coil(Steel,cylinder+outward*.245f,Y,Z,.151f,.012f);
                var clamp=cylinder+outward*.245f+Z*.145f;
                Box(Trim,clamp,P(.077f,.068f,.031f),.006f);
                Nut(clamp+Z*.016f,Z,.014f,Cast);
                if(side>0){
                    Axle(Brass,cylinder+.401f*X,cylinder+.47f*X,.028f,8,.028f,true,true);
                    Coil(Cast,cylinder+.424f*X,Y,Z,.057f,.008f);
                    for(int j=0;j<3;j++){
                        var r=Z*Sin(Tau*j/3)+Y*Cos(Tau*j/3);
                        Axle(Cast,cylinder+.408f*X+r*.052f,cylinder+.463f*X+r*.052f,.008f);
                    }
                    Line(Rubber,.012f,cylinder+.465f*X,cylinder+P(.516f,-.028f,.022f),
                        cylinder+P(.526f,-.151f,.066f),cylinder+P(.341f,-.264f,.063f));
                }
                // Seat bolsters and perimeter welt, slightly compressed by the frame.
                Box(Seat,P(.243f*side,1.058f,.271f),P(.125f,.121f,.438f),.047f);
                Box(Seat,P(.234f*side,1.306f,.497f),P(.107f,.535f,.157f),.043f,P(11,0,0));
                Line(Tread,.0048f,P(.296f*side,1.097f,.117f),P(.296f*side,1.096f,.432f),
                    P(.284f*side,1.302f,.497f),P(.283f*side,1.527f,.549f));
                var foot=P(.501f*side,2.119f,.747f);
                Nut(foot+.037f*outward,outward,.021f,Trim);
                Box(Steel,foot,P(.102f,.138f,.123f),.019f);
                Line(Rubber,.009f,P(.491f*side,2.144f,.789f),P(.487f*side,1.98f,.811f),
                    P(.481f*side,1.883f,.791f),P(.487f*side,1.203f,.789f));
                Box(Ocher,P(side*.54f,2.209f,.145f),P(.057f,.048f,1.42f),.014f);
                for(int j=0;j<4;j++)Nut(P(side*.569f,2.208f,-.448f+.395f*j),outward,.01f,Trim);
            }

            public void Lift()
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Wheel(s,true);
                    Wheel(s,false);
                    Mast(s);
                    Flank(s);
                }
                // Padded centre and pleated seat. A folded belt with a steel buckle.
                Box(Seat,P(0,1.069f,.274f),P(.527f,.081f,.427f),.039f);
                for(int j=0;j<6;j++)
                    Box(Seat,P(0,1.114f+.066f*j,.445f+.013f*j),P(.46f,.072f,.102f),.034f,P(11,0,0));
                Line(Rubber,.014f,P(-.257f,.958f,.367f),P(-.226f,1.105f,.421f),P(-.091f,1.122f,.367f));
                Box(Trim,P(-.096f,1.128f,.36f),P(.061f,.018f,.039f),.005f,P(0,27,0));
                Box(Rubber,P(.232f,1.136f,.394f),P(.056f,.1f,.058f),.016f);
                Box(Red,P(.232f,1.184f,.394f),P(.038f,.016f,.039f),.004f);
                // Three steering spokes follow the tilted original steering wheel.
                var wheel=P(0,1.235f,-.4f);
                Coil(Tread,wheel,X,P(0,-.107f,.132f).normalized,.17f,.022f,40,9);
                for(int j=0;j<3;j++)
                {
                    var reach=X*.171f*Cos(Tau*j/3)+P(0,-.107f,.132f)*Sin(Tau*j/3);
                    Axle(Cast,wheel,wheel+reach,.014f,8,.009f);
                }
                Axle(Tread,wheel-P(0,.027f,.022f),wheel+P(0,.028f,.023f),.051f,16,.037f);
                Box(Steel,P(0,1.046f,-.634f),P(.621f,.19f,.169f),.037f,P(13,0,0));
                for(int j=-1;j<=1;j++){
                    var knob=P(j*.176f,1.052f,-.563f);
                    Axle(Trim,knob,knob+P(0,.009f,.029f),.052f,12);
                    Axle(Tread,knob+P(0,.008f,.029f),knob+P(0,.011f,.032f),.046f,12);
                }
                Box(Cast,P(0,2.038f,-1.236f),P(.876f,.091f,.014f));
                Face(P(-.435f,2.003f,-1.245f),P(-.435f,2.074f,-1.245f),
                    P(.435f,2.074f,-1.245f),P(.435f,2.003f,-1.245f),Stripe);
            }
        }
    }
}
