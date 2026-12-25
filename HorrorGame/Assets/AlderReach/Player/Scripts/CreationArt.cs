using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        readonly List<Object> assets=new List<Object>();
        readonly Material[] finish=new Material[20];
        readonly Renderer[] pilot=new Renderer[Locks];
        readonly Dictionary<string,(Mesh mesh,Material[] paints)> dies=new Dictionary<string,(Mesh,Material[])>();
        Transform hatch;
        Light signal;
        static Transform Node(Transform parent,string label,Vector3 pos){
            var t=new GameObject(label){hideFlags=HideFlags.DontSave}.transform;
            if(parent)t.SetParent(parent,false);
            t.localPosition=pos;
            return t;
        }
        T Keep<T>(T thing) where T:Object{thing.hideFlags=HideFlags.DontSave;assets.Add(thing);return thing;}
        void Palette(){
            var maps=new Dictionary<string,Material>();
            foreach(var m in Resources.FindObjectsOfTypeAll<Material>()){
                if(!m||!m.HasProperty("_BaseColorMap"))continue;
                var d=m.GetTexture("_BaseColorMap");
                if(d&&m.HasProperty("_NormalMap"))maps[d.name]=m;
            }
            var lit=Shader.Find("HDRP/Lit");
            void Make(int i,string name,string map,string hex,float gloss,float metal=0,Color emission=default){
                var m=finish[i]=Keep(new Material(lit){name="Blackwater / "+name});
                if(map!=null&&maps.TryGetValue(map,out var source)){
                    foreach(string k in new[]{"_BaseColorMap","_NormalMap","_MaskMap"})
                        if(source.HasProperty(k))m.SetTexture(k,source.GetTexture(k));
                }
                ColorUtility.TryParseHtmlString("#"+hex,out var color);
                m.SetColor("_BaseColor",color);
                m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",gloss);
                m.SetFloat("_SmoothnessRemapMin",gloss*.56f);
                m.SetFloat("_SmoothnessRemapMax",Min(.99f,gloss+.18f));
                if(emission.maxColorComponent>0)m.SetColor("_EmissiveColor",emission);
                HDMaterial.ValidateMaterial(m);
            }
            Make(0,"Slate","rock","a09a86",.76f);Make(1,"Moss","rock","879474",.71f);
            Make(2,"Limestone","rock","cacac1",.69f);Make(3,"Chert","rock","888488",.81f);
            Make(4,"Oak","wood","a6815c",.66f);Make(5,"Cast iron","metal","936957",.64f,.46f);
            Make(6,"Worn nickel","metal","b1aca3",.71f,.67f);Make(7,"Shaft",null,"010406",0);
            Make(8,"Manila","wood","d4b282",.28f);Make(9,"Enamel","metal","77b0ab",.72f,.33f);
            Make(10,"Aged ceramic","rock","c4ac82",.36f);Make(11,"Flaking oxide","metal","8e3926",.46f,.16f);
            Make(12,"Open",null,"ebaf42",.7f,0,new Color(85,28,2));
            Make(13,"Closed",null,"437e76",.65f,0,new Color(2,20,17));
            Make(14,"Cartilage","rock","b5a995",.84f,0,new Color(.035f,.026f,.018f));
            Make(15,"Chitin","metal","485057",.86f,.23f);
            Make(16,"Cilia","wood","74332c",.64f);
            Make(17,"Photophore",null,"efe4ba",.69f,0,new Color(6,13,12));
            Make(18,"Teeth",null,"c4bd91",.62f);
            Make(19,"Rust","metal","813526",.32f);
        }
        Transform CastPart(string model,Transform parent,Vector3 at,float yaw=0){
            if(!dies.TryGetValue(model,out var die)){
                // BMesh vertices and per-triangle surface indices in Unity metres.
                var bytes=Resources.Load<TextAsset>("Creation/"+model);
                using var reader=new BinaryReader(new MemoryStream(bytes.bytes));
                int n=reader.ReadInt32(),tris=reader.ReadInt32();
                var p=new Vector3[n];var uv=new Vector2[n];
                for(int i=0;i<n;i++){
                    var a=p[i]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                    uv[i]=new Vector2(a.x+.6f*a.z,a.y+.46f*a.z-.09f*a.x);
                }
                var groups=new SortedDictionary<int,List<int>>();
                for(int i=0;i<tris;i++){
                    int slot=reader.ReadInt32();
                    if(!groups.TryGetValue(slot,out var list))groups[slot]=list=new List<int>();
                    for(int j=0;j<3;j++)list.Add(reader.ReadInt32());
                }
                var mesh=Keep(new Mesh{name=model,indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16});
                mesh.vertices=p;mesh.uv=uv;mesh.subMeshCount=groups.Count;
                var paints=new Material[groups.Count];int sub=0;
                foreach(var pair in groups){mesh.SetTriangles(pair.Value,sub);paints[sub++]=finish[pair.Key];}
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                mesh.UploadMeshData(true);dies.Add(model,die=(mesh,paints));
            }
            var t=Node(parent,model,at);t.localRotation=Quaternion.Euler(0,yaw,0);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=die.mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=die.paints;
            return t;
        }
        readonly Dictionary<PrimitiveType,Mesh> standards=new Dictionary<PrimitiveType,Mesh>();
        Mesh Standard(PrimitiveType type){
            if(standards.TryGetValue(type,out var mesh))return mesh;
            var source=GameObject.CreatePrimitive(type);
            source.hideFlags=HideFlags.DontSave;source.SetActive(false);
            mesh=source.GetComponent<MeshFilter>().sharedMesh;Destroy(source);
            return standards[type]=mesh;
        }
        Transform Shape(Transform parent,PrimitiveType type,string label,int material,Vector3 p,Vector3 size){
            var t=Node(parent,label,p);t.localScale=size;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=Standard(type);
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=finish[material];
            return t;
        }
        // The four indicator combinations recur ten times. Bake the positions
        // once so the gauges need one renderer each, without transient colliders.
        readonly Mesh[] banksOfFour=new Mesh[4];
        void Indicators(Transform parent,int i){
            if(!banksOfFour[i]){
                var units=new CombineInstance[4];
                for(int j=0;j<4;j++){
                    units[j].mesh=Standard(PrimitiveType.Cube);
                    units[j].transform=Matrix4x4.TRS(new Vector3(-.12f+j*.08f,.966f,.267f),
                        Quaternion.identity,new Vector3(.061f,.036f,.034f));
                }
                var bank=Keep(new Mesh{name="Enamel indicators"});
                bank.CombineMeshes(units,true,true);
                if(i<3){
                    var tris=bank.triangles;int boundary=(i+1)*tris.Length/4;
                    bank.subMeshCount=2;
                    bank.SetTriangles(tris,0,boundary,0,false);
                    bank.SetTriangles(tris,boundary,tris.Length-boundary,1,false);
                }
                bank.UploadMeshData(true);banksOfFour[i]=bank;
            }
            var o=Node(parent,"Bank",Vector3.zero).gameObject;
            o.AddComponent<MeshFilter>().sharedMesh=banksOfFour[i];
            var r=o.AddComponent<MeshRenderer>();
            if(i==3)r.sharedMaterial=finish[10];
            else r.sharedMaterials=new[]{finish[10],finish[5]};
        }
        static void Solid(Transform root,Vector3 middle,Vector3 size){
            var wall=root.gameObject.AddComponent<BoxCollider>();wall.center=middle;wall.size=size;
        }
        static Light Lamp(Transform parent,Vector3 at,Color tint,float brightness,float range){
            var l=Node(parent,"Caged light",at).gameObject.AddComponent<Light>();
            l.type=LightType.Point;l.color=tint;l.range=range;l.shadows=LightShadows.None;
            l.gameObject.AddComponent<HDAdditionalLightData>().volumetricDimmer=.38f;
            l.lightUnit=LightUnit.Candela;l.intensity=brightness;return l;
        }
        void BuildSurface(){
            Palette();
            var ring=CastPart("Drawstone",surface,Well);
            for(int i=0;i<24;i++){
                var segment=Node(ring,"Coping",Vector3.zero);segment.localRotation=Quaternion.Euler(0,15*i,0);
                Solid(segment,new Vector3(0,.295f,1.03f),new Vector3(.288f,.68f,.42f));
            }
            for(int i=-1;i<=1;i+=2)Solid(ring,new Vector3(i*1.062f,1.81f,0),new Vector3(.18f,3.59f,.19f));
            Shape(ring,PrimitiveType.Cylinder,"Black water",7,new Vector3(0,.074f,0),new Vector3(1.84f,.028f,1.84f));
            hatch=CastPart("Culvert",surface,Cover);
        }
        void InstallPanels(){
            for(int n=0;n<Locks;n++){
                int z=n/4,i=n%4;
                var t=CastPart("Governor",below,cave.Station(z,i)-Origin,cave.StationYaw(z,i));
                Solid(t,new Vector3(0,.82f,0),new Vector3(.79f,1.68f,.48f));
                var mark=Shape(t,PrimitiveType.Capsule,"Inspection lamp",7,new Vector3(0,1.828f,0),new Vector3(.127f,.142f,.127f));
                pilot[n]=mark.GetComponent<Renderer>();
                Indicators(t,i);
            }
            // A single moving pool marks the next repair, leaving the other
            // stations lit only by their status lenses and nearby fixtures.
            signal=Lamp(below,Vector3.zero,new Color(1,.55f,.25f),286,6.6f);
            signal.shapeRadius=.18f;
            signal.GetComponent<HDAdditionalLightData>().volumetricDimmer=.11f;
        }
        void PanelLight(int next){
            for(int i=0;i<Locks;i++)pilot[i].sharedMaterial=finish[i==next?12:i<next?13:7];
            signal.transform.position=next==Locks?cave.Exit+new Vector3(0,1.4f,-1):
                cave.Station(next/4,next%4)+new Vector3(0,1.91f,-.91f);
        }
    }
}
