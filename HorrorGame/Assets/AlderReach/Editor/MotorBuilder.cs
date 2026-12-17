using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Assemble in a separate hierarchy. The original integrated street mesh is never rewritten.
    public static class MotorBuilder
    {
        public static void Build(Transform parent)
        {
            var scene=parent.gameObject.scene;
            var existing=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshFilter>(true)).ToArray();
            var old=existing.Where(f=>f.name=="River Road | blue estate wagon").ToArray();
            var cars=new Dictionary<int,MotorCar>();
            var paints=new MotorFinish();
            void Park(int type,string label,string color,string number,Vector3 position,float yaw,bool ember=false)
            {
                if(!cars.TryGetValue(type,out var design)){
                    design=new MotorCar(type,paints);
                    design.Fabricate();
                    cars.Add(type,design);
                }
                design.Place(parent,label,position,yaw,color,number,ember);
            }
            Park(0,"Alder Market · coast blue estate","7798ac","763 KJ",V(3.372f,0,9.319f),-1.52f,true);
            Park(1,"River Road · four door saloon","873f35","42S 819",V(-3.357f,.001f,-48.6f),181.65f);
            void Drive(int side,int house,int type,string tint,string number,bool outwards,float turn)
            {
                string address="Cedar Avenue · "+(side<0?"north ":"south ")+house;
                var parcel=existing.FirstOrDefault(f=>f.name==address&&f.sharedMesh!=null);
                if(!parcel){Debug.LogWarning("No parking location for "+address);return;}
                // Even numbers have a six-metre apron facing +Z. Bounds are centred on the ridge.
                int block=(house-8)/2,n=(block+3)*7+(side<0?1:5)+5,bay=n%3-1;
                int drive=bay==0?(n%2==0?1:-1):-bay;
                float mid=parcel.transform.TransformPoint(parcel.sharedMesh.bounds.center).x;
                float x=mid-4.971f*drive;
                float z=46*block+47+8.484f;
                if(Abs(Abs(mid)-52)>7||Abs(x)>64||Abs(x)<40){
                    Debug.LogWarning("Skipping shifted parking apron at "+address);return;
                }
                Park(type,address+" · parked",tint,number,V(x,.0274f,z),(outwards?0:180)+turn);
            }
            Drive(-1,2,2,"9d754b","A57 803",false,-1.29f);
            Drive(-1,6,1,"b0a998","239 PT",true,2.21f);
            Drive(-1,10,0,"354c46","B61 JT",false,.71f);
            Drive(1,4,0,"a68663","GZ 482",true,1.8f);
            Drive(1,8,2,"6c3730","FN 384",true,-1.89f);
            Drive(1,12,1,"53636c","068 RQ",false,1.07f);
            foreach(var f in old)f.gameObject.SetActive(false);
        }
    }

    sealed partial class MotorFinish
    {
        public readonly Material body,steel,metal,rubber,black,charcoal,pin,tyre,brake,glass,lens,red,amber,white,
            cloth,vinyl,wood,stitch,lining,letters,darkLetters,reflector,mirror,rearMirror,clear,glow,blue,tail,alloy;
        readonly Dictionary<string,Material> colours=new Dictionary<string,Material>();
        static byte Byte(float f)=>(byte)Clamp(RoundToInt(f*255),0,255);
        static float Noise(int x,int y,int salt){
            unchecked{
                uint h=(uint)x*747796405u+(uint)y*2891336453u+(uint)salt*3331037713u;
                h=((h>>((int)(h>>28)+4))^h)*277803737u;h=(h>>22)^h;
                return h/4294967296f;
            }
        }
        static Texture2D Map(string name,int size,bool linear,Func<int,int,Color32> sample){
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,linear){
                name="Motor · "+name,filterMode=FilterMode.Trilinear,anisoLevel=6,wrapMode=TextureWrapMode.Repeat};
            var data=new Color32[size*size];
            for(int j=0;j<size;j++)for(int i=0;i<size;i++)data[j*size+i]=sample(i,j);
            tex.SetPixels32(data);tex.Apply(true,false);Save(tex);return tex;
        }
        static Material Finish(string name,string color,float smooth,float metallic=0,Texture2D map=null,Texture2D mask=null,float opacity=1,float coat=0){
            var m=new Material(Shader.Find("HDRP/Lit")){name="Motor · "+name,enableInstancing=true};
            var c=C(color);c.a=opacity;
            m.SetColor("_BaseColor",c);m.SetFloat("_Smoothness",smooth);m.SetFloat("_Metallic",metallic);
            m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_DoubleSidedNormalMode",1);m.SetFloat("_CoatMask",coat);
            if(map)m.SetTexture("_BaseColorMap",map);
            if(mask){
                m.SetTexture("_MaskMap",mask);
                m.SetFloat("_MetallicRemapMin",metallic);m.SetFloat("_MetallicRemapMax",metallic);
                m.SetFloat("_SmoothnessRemapMin",smooth-.288f);m.SetFloat("_SmoothnessRemapMax",Min(smooth+.119f,1));
            }
            if(opacity<1){
                m.SetFloat("_SurfaceType",1);m.SetFloat("_BlendMode",0);m.SetFloat("_TransparentZWrite",0);
                m.SetFloat("_EnableBlendModePreserveSpecularLighting",1);m.renderQueue=(int)RenderQueue.Transparent;
            }
            HDMaterial.ValidateMaterial(m);Save(m);return m;
        }
        public Material Paint(string hex){
            if(!colours.TryGetValue(hex,out var m)){
                m=new Material(body){name="Motor · lacquer "+hex};m.SetColor("_BaseColor",C(hex));
                HDMaterial.ValidateMaterial(m);Save(m);colours.Add(hex,m);
            }
            return m;
        }
        public MotorFinish(){
            const int n=512;
            var finish=Map("rain tracks and wax",n,true,(x,y)=>{
                float grain=Noise(x,y,3),fine=Noise(x/2,y/2,5);
                float trickle=Pow(Noise(x,9,7),12)*(.33f+.18f*Sin(y*.052f+x));
                float wax=.745f+.081f*Sin(.06136f*x+.2f*Sin(.06136f*y))+.125f*grain-.129f*fine-trickle;
                return new Color32(0,Byte(.951f+.048f*fine),255,Byte(wax));});
            var enamel=Map("mineral dust",n,false,(x,y)=>{
                float grit=Noise(x,y,42),cloud=Noise(x/4,y/4,88);
                float k=.974f+.039f*(grit-.5f)+.018f*cloud-(grit<.003f?.204f:0);
                return new Color32(Byte(k),Byte(k),Byte(k),255);});
            var rain=Map("laminated glass",n,false,(x,y)=>{
                float grime=.11f*Pow(Noise(x,33,2),11)+.04f*Noise(x,y,12);
                float drops=Noise(x/2,y/2,19)>.998f?.19f:0;
                byte shade=Byte(.987f-grime*.36f);
                return new Color32(shade,shade,255,Byte(.646f+grime+drops));});
            var textile=Map("woven velour",256,false,(x,y)=>{
                float warp=Sin(PI*.5f*x+.29f*Cos(PI*.5f*y));
                float shade=.91f+.037f*warp+.167f*(Noise(x,y,97)-.5f)+.022f*Sin(PI*.25f*y);
                byte k=Byte(shade);return new Color32(k,k,k,255);});
            body=Finish("metallic base","7798ac",.705f,.355f,enamel,finish,1,.58f);
            steel=Finish("chrome","d9dcdb",.836f,.76f,null,finish);
            alloy=Finish("polished wheel lip","e8e6df",.752f,.487f,enamel,finish,1,.3f);
            metal=Finish("cast aluminium","8e9492",.508f,.687f,enamel,finish);
            rubber=M("232628","plain",.344f);black=M("101317","plain",.241f);charcoal=M("343639","plain",.34f);
            pin=M("535654","plain",.47f,.26f);tyre=Finish("tyre sidewall","282928",.293f,0,textile);
            brake=M("5f5a51","plain",.34f,.64f);
            glass=Finish("laminated smoke blue","63818b",.94f,.025f,rain,finish,.308f);
            lens=Finish("fluted optic","ccdcdf",.82f,.08f,enamel,finish,.52f);
            red=Finish("ruby reflex","9f2216",.733f,.21f,enamel,finish,1,.61f);
            amber=Finish("amber marker","d2872d",.745f,.19f,enamel,finish,1,.59f);
            white=M("e3dfce","plain",.42f,.065f);
            cloth=Finish("slate blue velour","6c7780",.259f,0,textile);
            vinyl=Finish("graphite vinyl","394249",.344f,0,textile);
            wood=M("8d5c39","wood",.61f,.058f);
            stitch=M("a49782","plain",.26f);lining=Finish("headlining","aca390",.29f,0,textile);
            letters=M("efe7cf","Type",.32f);darkLetters=M("233844","Type",.32f);
            reflector=Finish("silvered reflectors","b4b8ae",.75f,.67f);
            mirror=Finish("mirror","b6c6ce",.913f,.97f);
            rearMirror=Finish("inside mirror","797c78",.895f,.897f);
            clear=M("ced4c4","plain",.579f,.16f);
            glow=Glow("ffd18e",193);blue=M("476c80","plain",.363f);
            tail=Glow("ca321b",17);
            Rain();
        }
    }

    sealed class MotorPart
    {
        public Mesh mesh;
        public Material[] materials;
        public MotorPart(Mesh m,Material[] slots){mesh=m;materials=slots;}
        public Renderer Attach(Transform anchor,Material original,Material substitute,bool glass=false){
            var go=new GameObject(mesh.name);go.transform.SetParent(anchor,false);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();
            r.sharedMaterials=materials.Select(m=>m==original?substitute:m).ToArray();
            if(glass){r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
            return r;
        }
    }

    sealed partial class MotorCar : MotorSurface
    {
        readonly int type;
        readonly MotorFinish f;
        bool pickup=>type==2;
        bool sedan=>type==1;
        bool wagon=>type==0;
        string model=>pickup?"Cedar 20":sedan?"Rainier 4":"Coastline GL";
        readonly List<MotorPart> close=new List<MotorPart>(), distant=new List<MotorPart>();
        MotorPart glassView,farGlass;
        public MotorCar(int style,MotorFinish materials){type=style;f=materials;}
        public void Fabricate(){
            near=true;Shell();Exterior();Oxidation();close.Add(End(model+" · coachwork"));
            Salon();close.Add(End(model+" · cabin and controls"));
            RunningGear();close.Add(End(model+" · running gear"));
            Glazing();glassView=End(model+" · window glass");
            near=false;Shell();Exterior();RunningGear();distant.Add(End(model+" · street distance"));
            Glazing();farGlass=End(model+" · distant glass");near=true;
        }
        public void Place(Transform parent,string address,Vector3 pos,float yaw,string color,string plate,bool ember){
            var node=new GameObject(address+" | "+model).transform;node.SetParent(parent,false);
            node.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
            var entry=node.gameObject.AddComponent<AccessPoint>();
            entry.kind=AccessPoint.Kind.Car;
            entry.label=model+"  ·  "+plate;
            entry.locked=plate=="42S 819"||plate=="B61 JT"||plate=="FN 384";
            entry.seatHeight=pickup?1.31f:sedan?1.164f:1.215f;
            Material paint=f.Paint(color);
            var high=close.Select(x=>x.Attach(node,f.body,paint)).ToList();
            high.Add(glassView.Attach(node,f.body,paint,true));
            Registration(plate,ember);
            high.Add(End(model+" · "+plate).Attach(node,f.body,paint));
            var low=distant.Select(x=>x.Attach(node,f.body,paint)).ToList();
            low.Add(farGlass.Attach(node,f.body,paint,true));
            var lod=node.gameObject.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.125f,high.ToArray()),new LOD(.013f,low.ToArray())});
            lod.RecalculateBounds();
            // Smooth static body volumes keep both character controllers off edge trim, steps and mirrors.
            void Hull(Vector3 p,Vector3 size){
                var b=node.gameObject.AddComponent<BoxCollider>();b.center=p;b.size=size;
            }
            Hull(V(0,(belt+.065f)*.5f,0),V(1.854f,belt-.065f,4.558f));
            Hull(V(0,.439f,0),V(1.736f,.228f,4.743f));
            Hull(V(0,(roof+belt)*.5f,(rearTop+frontTop)*.5f),V(1.571f,roof-belt+.12f,frontTop-rearTop+.16f));
            Hull(V(0,belt+.151f,(rearBase+frontBase)*.5f),V(1.682f,.35f,frontBase-rearBase-.084f));
            if(ember){
                var lamp=new GameObject("Courtesy lamp · warm filament");
                lamp.transform.SetParent(node,false);lamp.transform.localPosition=V(0,roof-.085f,-.254f);
                var light=lamp.AddComponent<Light>();light.type=LightType.Point;light.lightUnit=LightUnit.Lumen;
                if(!lamp.GetComponent<HDAdditionalLightData>())lamp.AddComponent<HDAdditionalLightData>();
                light.color=C("ffcc96");light.range=1.57f;light.intensity=124;light.shadows=LightShadows.None;
                foreach(int side in signs){
                    var head=new GameObject("Dipped lamp · "+(side<0?"left":"right"));
                    head.transform.SetParent(node,false);head.transform.localPosition=V(.628f*side,belt-.176f,2.385f);
                    head.transform.localRotation=Quaternion.Euler(8.4f,side*3.3f,0);
                    var beam=head.AddComponent<Light>();beam.type=LightType.Spot;
                    if(!head.GetComponent<HDAdditionalLightData>())head.AddComponent<HDAdditionalLightData>();
                    beam.lightUnit=LightUnit.Lumen;beam.intensity=190;beam.range=13;beam.spotAngle=49;
                    beam.innerSpotAngle=27;beam.shadows=LightShadows.None;beam.color=C("ffd49c");
                }
            }
        }
    }
}

