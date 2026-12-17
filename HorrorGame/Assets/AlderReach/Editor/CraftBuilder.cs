using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Editor-only second construction pass. All positions below are in each site's
    // own architectural coordinates. No scene searches or runtime update loops.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class CraftBuilder
    {
        static System.Random random;
        static float R(float a,float b) => Mathf.Lerp(a,b,(float)random.NextDouble());
        static int[] signs = {-1,1};
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        static Material cedar, drift, stain, trim, iron, zinc, rust, black, green, enamel, ochre, concrete,
                        glass, runoff, cut, bark, woody, moss, leaf, bronze, ink, paper, soft, filament;
        static void B(float x,float y,float z,float w,float h,float d,Material m) => Box(V(x,y,z),V(w,h,d),m);
        static void Bar(float x,float y0,float y1,float z,float r,Material m,int n=10) => Rod(V(x,y0,z),V(x,y1,z),r,m,n);
        static void Face(float x,float y,float z,float w,float h,Material m,float start=0,float end=1)
        {
            Panel(V(x-w*.5f,y-h*.5f,z),V(x+w*.5f,y-h*.5f,z),
                  V(x+w*.5f,y+h*.5f,z),V(x-w*.5f,y+h*.5f,z),m,start,0,end,1);
        }
        static void Part(string name){ Flush(false); Group(name); }
        // Proxy only the solid mass. Small fittings and loose debris should
        // neither catch the walking capsule nor raise the ground ray.
        static void Solid(string name,Vector3 center,Vector3 size)
        {
            var go=new GameObject(name);
            go.transform.SetParent(Kit.parent,false);
            go.transform.localPosition=local.MultiplyPoint3x4(center);
            go.transform.localRotation=local.rotation;
            go.AddComponent<BoxCollider>().size=size;
        }
        static void AtSite(int index, Action build)
        {
            random=new System.Random(90280+index*631);
            Push(Builder.origins[index],V(0,Builder.headings[index],0));
            try { build(); Flush(false); }
            finally { Pop(); }
        }
        public static void Build(Transform parent)
        {
            Kit.parent=parent;
            random=new System.Random(197609);
            cedar=M("846140","wood",.67f);
            drift=M("695645","wood",.74f);
            stain=M("42382F","wood",.77f);
            trim=M("353C32","wood",.64f);
            iron=M("373D39","metal",.66f,.51f);
            zinc=M("8F9082","metal",.68f,.48f);
            rust=M("875338","metal",.52f,.24f);
            bronze=M("997345","metal",.72f,.53f);
            black=M("201F1B","paint",.43f);
            green=M("32483D","paint",.6f);
            enamel=M("DDCFAC","paint",.5f);
            ochre=M("C9984B","paint",.59f);
            concrete=M("77746B","concrete",.62f);
            bark=M("504234","bark",.72f);
            woody=M("6B5542","bark",.69f);
            moss=M("516034","grass",.71f);
            leaf=M("355338","grass",.66f);
            ink=M("373C38","paint",.31f);
            paper=M("D0C8AB","paint",.25f);
            soft=M("ADA587","paint",.24f);
            filament=Glow("FFD79D",290);
            MakeSurfaces();
            AtSite(3,Hall);
            AtSite(4,Fern);
            AtSite(5,Cabin);
            AtSite(9,Ranger);
        }

        static Texture2D Map(string name,int size,Func<float,float,Color> generate)
        {
            var map=new Texture2D(size,size,TextureFormat.RGBA32,true,false){name=name,wrapMode=TextureWrapMode.Repeat,anisoLevel=4};
            var data=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
                data[y*size+x]=generate((x+.5f)/size,(y+.5f)/size);
            map.SetPixels32(data); map.Apply(true,true); Save(map); return map;
        }
        static Material Coating(Material source,Texture2D texture,string label)
        {
            var m=new Material(source){name=label};
            m.SetTexture("_BaseColorMap",texture);
            HDMaterial.ValidateMaterial(m);
            Save(m);return m;
        }
        static void MakeSurfaces()
        {
            // Taper iron oxide and algae trails as they run down the cladding.
            runoff=Coating(Glass("504735",.69f),Map("Eaves • runoff and splashback",384,(x,y)=>{
                float f=PerlinNoise(46*x+PerlinNoise(7*x,4*y)*.45f,1.82f*y);
                float pockets=PerlinNoise(6*x,3*y);
                float alpha=Clamp01(2.6f*(.77f*f+.45f*pockets-.85f*(1-y)-.31f));
                alpha*=SmoothStep(0,1,Min(x,1-x)*15f)*SmoothStep(0,1,(1-y)*21);
                return new Color(.56f+.33f*pockets,.65f+.3f*pockets,.52f+.17f*f,alpha);
            }),"Stains • vertical runnels");
            glass=Coating(Glass("CCD9D6",.63f),Map("Wash • rain on vertical glass",512,(x,y)=>{
                float n=PerlinNoise(118*x+.68f*PerlinNoise(11*x,7*y),5.7f*y);
                float d=PerlinNoise(164*x,143*y);
                float a=SmoothStep(0,1,(n-.63f)*5.8f)*.53f+SmoothStep(0,1,(d-.73f)*7)*.89f;
                float shine=.58f+.42f*SmoothStep(0,1,(d-.7f)*9);
                return new Color(shine,shine,shine,.026f+a);
            }),"Glazing • beads and coalescing drops");
            cut=Coating(M("F0CCA0","plain",.48f),Map("Fuel • cut Douglas fir growth rings",256,(u,v)=>{
                float x=2*u-.959f,y=2*v-1.11f;
                float p=Atan2(y,x),r=Sqrt(x*x+y*y);
                float t=r+.036f*PerlinNoise(x*3,y*2)+.018f*Sin(p*3)*r;
                float grain=Pow(.5f+.5f*Cos(115*t+2*Sin(7*t)),6);
                float fade=.76f-.17f*grain-.13f*r+.16f*PerlinNoise(18*x,8*y)+R(-.04f,.04f);
                if(Abs(Sin(2*p+.08f*Sin(21*r)))<.022f && t>.53f)fade*=.52f;
                return new Color(fade,fade*.86f,fade*.7f,1);
            }),"Firewood • sawn hearts");
        }
        static void Nut(Vector3 p,Vector3 outwards,float r,Material finish)
        {
            Rod(p,p+outwards*(.19f*r),r*1.6f,iron,10);
            Rod(p+outwards*(.18f*r),p+outwards*(.78f*r),r,finish,6);
        }
        static void Tube(float r,Material m,params Vector3[] route)
        {
            for(int i=0;i+1<route.Length;i++){
                var a=route[i];var b=route[i+1];var d=(b-a).normalized;
                Rod(a-d*(.19f*r),b+d*(.19f*r),r,m,12);
                if(i!=0)Rod(a-d*r*.23f,a+d*r*.51f,r*1.13f,m,12);
            }
        }
        // All fixtures use a local wall at z=0, outward normal -Z.
        static void Plaque(string text,Vector3 p,float width,float height,Material body,Material letters,float size)
        {
            Push(p);
            B(0,0,-.013f,width,height,.026f,body);
            foreach(int s in signs){
                B(0,s*(height*.5f-.018f),-.027f,width-.033f,.005f,.003f,letters);
                B(s*(width*.5f-.016f),0,-.027f,.005f,height-.032f,.003f,letters);
                Nut(V(s*(width*.5f-.039f),0,-.027f),-Z,.008f,zinc);
            }
            Text(text,V(0,-.001f,-.031f),size,letters);
            for(int k=0;k<12;k++){
                float x=R(-.46f,.46f)*width,y=R(-.48f,.48f)*height;
                Tri(V(x,y,-.029f),V(x+R(.003f,.025f),y+.002f,-.029f),V(x+.004f,y+R(.002f,.009f),-.029f),rust);
            }
            Pop();
        }
        static void Sconce(Vector3 p,float lumen,float distance)
        {
            Push(p);
            Rod(V(0,0,0),V(0,0,-.051f),.085f,iron,20);
            Tube(.024f,iron,V(0,0,-.046f),V(0,.059f,-.18f),V(0,.053f,-.248f),V(0,.012f,-.28f),V(0,-.057f,-.28f));
            Bar(0,-.083f,-.041f,-.28f,.052f,bronze,16);
            Cone(V(0,-.151f,-.28f),V(0,-.081f,-.28f),.173f,.06f,iron,22);
            Bar(0,-.162f,-.151f,-.28f,.176f,iron,24);
            Bar(0,-.17f,-.162f,-.28f,.155f,filament,24);
            Cone(V(0,-.278f,-.28f),V(0,-.169f,-.28f),.049f,.066f,filament,14);
            Bar(0,-.285f,-.275f,-.28f,.065f,iron,12);
            for(int j=0;j<6;j++){
                float a=2*PI*j/6;
                var d=V(Cos(a),0,Sin(a));
                Rod(V(0,-.161f,-.28f)+d*.079f,V(0,-.284f,-.28f)+d*.057f,.0048f,iron,5);
            }
            Lamp(V(0,-.331f,-.46f),"FFC17C",lumen,distance);
            Pop();
        }
        static void Meter(Vector3 p,float top,float bottom)
        {
            Push(p);
            B(0,-.022f,-.092f,.397f,.613f,.163f,iron);
            B(0,-.015f,-.185f,.373f,.572f,.041f,zinc);
            B(0,.284f,-.109f,.428f,.031f,.234f,iron);
            Rod(V(0,.083f,-.205f),V(0,.083f,-.251f),.128f,iron,24);
            Rod(V(0,.083f,-.25f),V(0,.083f,-.278f),.113f,enamel,24);
            B(0,.11f,-.281f,.114f,.038f,.009f,black);
            Text("03482",V(0,.11f,-.286f),.023f,paper);
            for(int k=-2;k<3;k++){
                float x=.029f*k;
                Rod(V(x,.065f,-.28f),V(x,.065f,-.284f),.011f,bronze,12);
                Rod(V(x,.065f,-.286f),V(x+.008f*Sin(k*17),.065f+.008f*Cos(k*17),-.286f),.0014f,black,4);
            }
            Rod(V(0,.083f,-.286f),V(0,.083f,-.312f),.117f,Glass("AAC4C0",.21f),24);
            B(0,-.179f,-.209f,.173f,.089f,.011f,ochre);
            Text("CAUTION",V(0,-.173f,-.217f),.022f,ink);
            foreach(int s in signs){
                Nut(V(s*.16f,-.27f,-.206f),-Z,.008f,iron);
                Nut(V(s*.16f,.235f,-.206f),-Z,.008f,iron);
            }
            Tube(.025f,iron,V(-.083f,.295f,-.089f),V(-.083f,top-.11f,-.089f),
                 V(-.083f,top-.041f,-.067f),V(-.083f,top,0));
            Tube(.032f,zinc,V(.075f,-.314f,-.102f),V(.075f,bottom,-.102f));
            B(-.28f,-.45f,-.075f,.155f,.218f,.124f,iron);
            B(-.28f,-.44f,-.147f,.141f,.191f,.023f,green);
            Tube(.013f,iron,V(-.125f,-.248f,-.093f),V(-.125f,-.432f,-.093f),V(-.179f,-.496f,-.093f),V(-.214f,-.496f,-.093f));
            Bar(-.28f,bottom,-.531f,-.061f,.014f,iron);
            Face(0,-.55f,-.009f,.67f,.63f,runoff);
            Pop();
        }
    }
}
