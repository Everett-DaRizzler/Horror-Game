using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class CivicFinish
    {
        // Procedural material layers are persisted in the edit-time mesh bank. No run-time noise,
        // per-frame decal projectors, global changes to material assets or extra texture imports.
        enum FinishType { Varnish,Stoneware,Canvas,Cast }
        static Texture2D MapData(string key,int w,int h,Color32[] pixels,bool linear,bool tiled=true)
        {
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,true,linear){
                name=key,wrapMode=tiled?TextureWrapMode.Repeat:TextureWrapMode.Clamp,
                filterMode=FilterMode.Trilinear,anisoLevel=tiled?7:3};
            tex.SetPixels32(pixels);tex.Apply(true,true);Save(tex);return tex;
        }
        static float Noise(float x,float y)=>PerlinNoise(51.32f+x,18.54f+y)-.5f;
        // Match opposing edges for tiled material UVs. Detail remains at full resolution in the centre.
        static float Tile(float u,float v,float w,float h)
        {
            float a=u*w,b=v*h;
            float x=Lerp(Noise(a,b),Noise(a-w,b),SmoothStep(0,1,InverseLerp(.82f,1,u)));
            float y=Lerp(Noise(a,b-h),Noise(a-w,b-h),SmoothStep(0,1,InverseLerp(.82f,1,u)));
            return Lerp(x,y,SmoothStep(0,1,InverseLerp(.82f,1,v)));
        }
        static byte U8(float n)=>(byte)RoundToInt(255*Clamp01(n));
        (Texture2D albedo,Texture2D mask) Samples(FinishType type)
        {
            const int n=512;
            var colors=new Color32[n*n];var masks=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                float x=(float)i/n,y=(float)j/n;
                float fine=R(-.5f,.5f), slow=Tile(x,y,4,5),mid=Tile(x,y,17,21),fast=Tile(x,y,89,91);
                float brightness=.86f+fine*.072f+slow*.069f+mid*.054f;
                float shade=.97f,polish=.52f+mid*.31f+fast*.12f+fine*.16f;
                float dye=0,metal=0;
                switch(type){
                case FinishType.Varnish:{
                    float grain=Tile(x,y,4,90),pores=Tile(x,y,19,227);
                    float distance=Vector2.Distance(new Vector2((x-.514f)*.63f,y-.411f),Vector2.zero);
                    float knot=Exp(-distance*45);
                    float whorl=Exp(-Vector2.Distance(new Vector2((x-.19f)*.79f,y-.71f),Vector2.zero)*61);
                    float burl=Exp(-Vector2.Distance(new Vector2((x-.818f)*.61f,y-.171f),Vector2.zero)*71);
                    knot+=whorl*.53f+burl*.81f;
                    float ring=Circle*(y*43+slow*1.96f+mid*.42f+pores*.082f+knot*4.3f);
                    float dark=Pow(Abs(Sin(ring)),22)*.081f+knot*.167f;
                    brightness+=.15f*grain+.118f*pores+.114f*slow+.107f*mid-dark;
                    polish+=pores*.201f-dark*.46f+slow*.284f+mid*.291f;
                    shade-=.38f*dark;dye=grain*.032f-.059f*dark;
                    break;
                }
                case FinishType.Cast:{
                    var chip=SmoothStep(0,1,InverseLerp(.34f,.58f,fast+mid*.53f+slow*.77f+fine*.152f));
                    brightness-=chip*.38f;dye=chip*.174f;
                    polish+=slow*.43f-chip*.34f;shade-=chip*.29f;metal=.8f-chip*.6f;
                    break;
                }
                case FinishType.Canvas:{
                    bool warp=((i/4+j/4)%2)==1;
                    float loop=Sin(Circle*(warp?i:j)/4f);
                    brightness+=.053f*loop+fine*.046f;
                    polish+=loop*.22f;shade+=.051f*loop-.051f;
                    break;
                }
                default:{
                    float pit=SmoothStep(0,1,InverseLerp(.478f,.66f,fast+mid*.41f+fine*.39f));
                    shade-=.42f*pit;brightness-=pit*.307f-fast*.091f;
                    polish+=slow*.37f-pit*.26f;
                    break;
                }}
                colors[i+j*n]=new Color32(U8(brightness+dye),U8(brightness),U8(brightness-dye),255);
                masks[i+j*n]=new Color32(U8(metal),U8(shade),0,U8(polish));
            }
            return (MapData(type+" / pigmentation",n,n,colors,false),MapData(type+" / wear and polish",n,n,masks,true));
        }
        static Material Coat(string name,string tint,(Texture2D albedo,Texture2D mask) maps,
            string substrate,float smooth,float bump=0,float metal=0)
        {
            var m=new Material(M(tint,substrate,smooth,metal)){name=substrate+" / "+name};
            m.SetColor("_BaseColor",C(tint));m.SetTexture("_BaseColorMap",maps.albedo);
            m.SetTexture("_MaskMap",maps.mask);m.SetFloat("_NormalScale",bump);
            m.SetFloat("_SmoothnessRemapMin",Max(.01f,smooth-.232f));
            m.SetFloat("_SmoothnessRemapMax",Min(.98f,smooth+.23f));
            m.SetFloat("_MetallicRemapMin",metal*.57f);m.SetFloat("_MetallicRemapMax",metal);
            HDMaterial.ValidateMaterial(m);Save(m);return m;
        }
        Material Overlay(string key,float strength,Func<float,float,float> fn)
        {
            const int n=192;var px=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                float x=2f*i/(n-1)-1,y=2f*j/(n-1)-1;
                px[j*n+i]=new Color32(0,0,0,U8(strength*Clamp01(fn(x,y))));
            }
            var tex=MapData("Alder / "+key+" alpha",n,n,px,false,false);
            var m=new Material(Shader.Find("HDRP/Unlit")){name="Alder / "+key,renderQueue=3000};
            m.SetColor("_UnlitColor",Color.white);m.SetTexture("_UnlitColorMap",tex);
            m.SetFloat("_SurfaceType",1);m.SetFloat("_BlendMode",0);m.SetFloat("_DoubleSidedEnable",1);
            m.SetFloat("_EnableFogOnTransparent",1);m.SetFloat("_TransparentZWrite",0);
            HDMaterial.ValidateMaterial(m);Save(m);return m;
        }
        void Surfaces()
        {
            var wood=Samples(FinishType.Varnish);
            pine=Coat("Yellow pine / worn varnish","b88756",wood,"wood",.471f,.192f);
            oak=Coat("Oil and wax / oak","92603e",wood,"wood",.468f,.151f);
            mahogany=Coat("Bakelite stain / old oak","684734",wood,"wood",.517f,.176f);
            ply=Coat("Clear shellac / birch","c6a478",wood,"wood",.372f,.234f);
            firLight=Coat("Sanded / amber finish","9f714c",wood,"wood",.599f,.198f);
            firBase=Coat("Floor / amber finish","936446",wood,"wood",.623f,.188f);
            firDeep=Coat("Worn edges / amber finish","885a40",wood,"wood",.576f,.199f);
            edgegrain=Coat("Red fir / vertical grain","9b714e",wood,"wood",.409f,.298f);
            var weave=Samples(FinishType.Canvas);
            burlap=Coat("Linen tape","b8996f",weave,"paint",.232f,.072f);
            velvet=Coat("Stage / moss velvet","4a5035",weave,"paint",.292f,.071f);
            indigo=Coat("Oilskin canvas","374753",weave,"paint",.345f,.096f);
            tweed=Coat("Ranger / twill","555739",weave,"paint",.297f,.095f);
            var metal=Samples(FinishType.Cast);
            steel=Coat("Dull zinc","93958b",metal,"metal",.561f,.173f,.65f);
            porcelain=Coat("Chipped cream enamel","c6bb9f",metal,"paint",.507f,.091f,.093f);
            patina=Coat("Municipal / bottle green","54756a",metal,"metal",.485f,.201f,.402f);
            var stone=Samples(FinishType.Stoneware);
            concrete=Coat("Worn aggregate","85837a",stone,"concrete",.409f,.297f);
            plaster=Coat("Matte distemper","cbc4ae",stone,"paint",.303f,.076f);
            soft=Overlay("Penumbra",.245f,(x,y)=>Pow(Max(0,1-x*x-y*y),2.4f));
            contact=Overlay("Contact",.296f,(x,y)=>Pow(1-Max(x*x,y*y),1.786f));
            edge=Overlay("Floor return",.312f,(x,y)=>Pow(.5f-.5f*y,2.71f)*Clamp01((1-Abs(x))*23));
            stain=Overlay("Seepage",.352f,(x,y)=>{
                float d=1-x*x-y*y;
                return Clamp01(d*5)*Clamp01((d+Noise(x*3,y*3)*.84f+Noise(x*19,y*21)*.54f+R(-.18f,.18f)-.32f)*1.384f);
            });
            streak=Overlay("Stained plaster",.383f,(x,y)=>{
                float d=Max(0,1-x*x-y*y);
                return d*Clamp01(.22f+Noise(x*12,y*1.3f)*1.72f+Noise(x*72,y*4)*.84f+R(-.09f,.09f));
            });
            shoe=Overlay("Heel and tread",.332f,(x,y)=>{
                float a=y>.08f?.67f:.778f;
                float r=1-x*x/(a*a)-Pow((y-(y>.08f?.514f:-.41f))/(y>.08f?.356f:.546f),2);
                float t=Sin(y*33+Abs(x)*2.86f);
                return Clamp01(r*4)*Clamp01(.278f+t*.629f+Noise(7*x,20*y)*1.375f+R(-.271f,.271f));
            });
            skid=Overlay("Rubber scuff",.381f,(x,y)=>Clamp01(1-x*x-y*y)*Clamp01(.34f+Noise(x*18,y)*1.439f+R(-.17f,.17f)));
        }
        void Refinish(Scene scene)
        {
            var velvetRug=M("773e2f","paint",.239f);
            var wornLight=new Material(firLight){name="wood / weathered blonde"};
            var wornOak=new Material(firBase){name="wood / weathered cedar"};
            var wornDeep=new Material(firDeep){name="wood / weathered walnut"};
            foreach(var m in new[]{wornLight,wornOak,wornDeep}){
                m.SetFloat("_SmoothnessRemapMin",.214f);m.SetFloat("_SmoothnessRemapMax",.712f);
                HDMaterial.ValidateMaterial(m);Save(m);
            }
            foreach(var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>()){
                if(renderer.gameObject.scene!=scene)continue;
                string id=renderer.name;
                if(id.StartsWith("Alder Market | grocery run "))ThinCartons(renderer);
                bool hall=id.StartsWith("04 · ")||id.StartsWith("04 / Hall"),look=id.StartsWith("06 / Hemlock"),
                    mill=id.StartsWith("07 / Tally")||id.StartsWith("07 / Saw shed • tally"),
                    radio=id.StartsWith("08 / Relay room"),pump=id.StartsWith("09 / Pump room")||id.StartsWith("09 / Service lamp"),
                    office=id.StartsWith("10 · Ranger")||id.StartsWith("10 / District office")||id.StartsWith("10 · Field office");
                if(!(hall||look||mill||radio||pump||office))continue;
                var a=renderer.sharedMaterials;int before=slots;
                for(int i=0;i<a.Length;i++){
                    if(!a[i])continue;
                    string n=a[i].name.ToLowerInvariant();
                    Material swap=null;
                    if(n.StartsWith("wood ")){
                        if(n.StartsWith("wood aa7951 ")||n.StartsWith("wood b48755 "))swap=pine;
                        if(n.StartsWith("wood 98643e ")||n.StartsWith("wood 835b3a ")||n.StartsWith("wood 75452c "))swap=oak;
                        if(n.StartsWith("wood 4a3528 ")||n.StartsWith("wood 4d3627 ")||n.StartsWith("wood 795538 "))swap=mahogany;
                        if(n.StartsWith("wood 976942 "))swap=firLight;
                        if(id.StartsWith("04 · Community hall / foundation")){
                            if(n.StartsWith("wood aa7951 "))swap=firBase;
                            if(n.StartsWith("wood 835b3a "))swap=firDeep;
                        }
                        if(id.StartsWith("06 / Hemlock • matched")||id.StartsWith("07 / Tally")){
                            if(n.StartsWith("wood 98643e "))swap=wornDeep;
                            if(n.StartsWith("wood b48755 "))swap=wornLight;
                            if(n.StartsWith("wood 4a3528 "))swap=wornOak;
                        }
                        if(id.StartsWith("10 · Ranger station")){
                            if(n.StartsWith("wood 835b3a "))swap=wornOak;
                            if(n.StartsWith("wood 75452c "))swap=wornDeep;
                            if(n.StartsWith("wood 4d3627 "))swap=wornDeep;
                            if(n.StartsWith("wood 795538 "))swap=oak;
                        }
                    }
                    if(hall&&n.StartsWith("paint 522e25 "))swap=velvet;
                    if(hall&&n.StartsWith("paint 76362b "))swap=velvet;
                    if(look&&n.StartsWith("paint 743c33 "))swap=velvetRug;
                    if(mill&&n.StartsWith("glass 9cb1a9 "))swap=Glass("88989d",.115f);
                    if(pump&&n.StartsWith("metal 49685b "))swap=patina;
                    if(hall&&n.StartsWith("paint ddcfab ")){ReadChairs(renderer,i);swap=porcelain;}
                    if(mill&&n.StartsWith("paint cdc5a9 "))swap=plaster;
                    if(pump&&n.StartsWith("concrete 767772 "))swap=concrete;
                    if(swap){a[i]=swap;slots++;}
                }
                if(slots>before){renderer.sharedMaterials=a;EditorUtility.SetDirty(renderer);}
            }
        }
    }
}