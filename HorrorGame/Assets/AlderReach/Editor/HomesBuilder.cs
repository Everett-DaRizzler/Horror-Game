using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    /// <summary>Shared rain-weathered houses for the original River Road and Cedar parcels.</summary>
    public static partial class HomesBuilder
    {
        public static void Build(Transform parent)
        {
            var filters=parent.gameObject.scene.GetRootGameObjects()
                .SelectMany(r=>r.GetComponentsInChildren<MeshFilter>(true)).ToArray();
            var cedar=filters.Where(f=>f.name.StartsWith("Cedar Avenue · ",StringComparison.Ordinal)&&
                !f.name.Contains("return")&&int.TryParse(f.name.Split(' ').Last(),out int number)&&number>0&&number<=12).ToArray();
            var main=filters.FirstOrDefault(f=>f.name=="River Road | clapboard homes and private gardens");
            if(cedar.Length!=24||!main)throw new InvalidOperationException("Expected 24 original Cedar parcels and the River Road survey.");
            Kit.parent=parent;
            var run=new Street(parent);
            int address=0;
            foreach(var f in cedar.OrderBy(m=>m.name,StringComparer.Ordinal)){
                int side=f.name.Contains("north")?-1:1, num=int.Parse(f.name.Split(' ').Last());
                int row=(num+1)%2,block=(num-7-row)/2;
                int seed=(block+3)*7+(side<0?1:5)+row*5;
                int bay=Neighborhood.Entry(block,side,row);
                int drive=bay==0?(seed%2==0?1:-1):-bay;
                var mid=f.transform.TransformPoint(f.sharedMesh.bounds.center);
                var p=V(mid.x,0,46*block+26+21*row);
                int model=(bay+1)*2+((block+3+row+(side==1?1:0))&1);
                run.Cedar(p,180*row,seed,drive,row,model,++address,f.name);
            }
            // The old River Road batch bakes each house in world coordinates. Recover
            // the footprint from its broad concrete foundation, not the eaves or fence.
            var lots=new List<Vector3>();
            var v=main.sharedMesh.vertices;
            for(int n=0;n+3<v.Length;n+=4){
                var bounds=new Bounds(v[n],Vector3.zero);
                for(int j=1;j<4;j++)bounds.Encapsulate(v[n+j]);
                if(bounds.size.y>.003f||Abs(bounds.center.y-.525f)>.01f||
                   bounds.size.x<7||bounds.size.x>9.6f||bounds.size.z<8||bounds.size.z>10.7f)continue;
                Vector3 p=main.transform.TransformPoint(bounds.center);p.y=0;
                if(!lots.Exists(b=>(b-p).sqrMagnitude<.02f))lots.Add(p);
            }
            // A survey made with triangulated boxes may not have four-vertex faces.
            // Derive each centre from the local wall run in that case.
            for(int side=-1;side<=1;side+=2)for(int k=0;k<(side>0?8:9);k++){
                float z=side>0?38+k*17+(k%3-1)*1.23f:-10+k*20+(k%3-1)*1.55f;
                Vector3 site=lots.FirstOrDefault(p=>p.x*side>15&&Abs(p.z-z)<.21f);
                if(site==Vector3.zero){
                    var top=v.Where(q=>Abs(q.y-.525f)<.01f&&Abs(q.z-z)<5.4f&&q.x*side>11).ToArray();
                    float mid=top.Length==0?18.9f*side:(top.Max(a=>a.x)+top.Min(a=>a.x))*.5f;
                    site=V(Clamp(Abs(mid),16.5f,21.54f)*side,0,z);
                }
                run.Main(site,side,k,++address);
            }
            foreach(var f in cedar)f.gameObject.SetActive(false);
            main.gameObject.SetActive(false);
            Kit.parent=parent;
            Builder.Status("Residential • "+address+" lots, "+lots.Count+" measured cottage pads, "+run.assets.Count+" shared detail sets, "+run.lamps+" porch lights");
        }

        static Transform Child(Transform parent,string label,Vector3 position=default,float yaw=0)
        {
            var t=new GameObject(label).transform;t.SetParent(parent,false);
            t.localPosition=position;t.localRotation=Quaternion.Euler(0,yaw,0);return t;
        }
        static void B(float x,float y,float z,float sx,float sy,float sz,Material m,Vector3 r=default)
            =>Box(V(x,y,z),V(sx,sy,sz),m,r);
        static void R(float x,float y,float z,float a,float b,float c,float rad,Material m,int sides=8)
            =>Rod(V(x,y,z),V(a,b,c),rad,m,sides);
        static void Pad(Transform t,float x,float y,float z,float w,float h,float d)
        {
            var box=t.gameObject.AddComponent<BoxCollider>();box.center=V(x,y,z);box.size=V(w,h,d);
        }
        static float Rand(int seed,int salt)
        {
            unchecked {uint x=(uint)seed*0x9E3779B1u+(uint)salt*0x85EBCA6Bu;
                x^=x>>16;x*=0x7feb352du;x^=x>>15;x*=0x846ca68bu;x^=x>>16;
                return (x&0xffffff)/16777216f;}
        }

        sealed class Asset
        {
            readonly Mesh[] meshes;
            readonly Material[][] slots;
            readonly float[] levels;
            public Asset(string label,Action<int> generate,params float[] limits){
                levels=limits;meshes=new Mesh[levels.Length];slots=new Material[levels.Length][];
                for(int level=0;level<levels.Length;level++){
                    Group(label+" / "+(level==0?"near":level==1?"street":"ridge"));
                    generate(level);
                    var obj=Flush(false);
                    if(!obj)throw new InvalidOperationException("Empty residential mesh "+label);
                    meshes[level]=obj.GetComponent<MeshFilter>().sharedMesh;
                    slots[level]=obj.GetComponent<MeshRenderer>().sharedMaterials;
                    Object.DestroyImmediate(obj);
                }
            }
            public Transform Place(Transform parent,string name,Vector3 pos,float angle=0,float scale=1,
                Func<Material,Material> swap=null){
                var t=Child(parent,name,pos,angle);t.localScale=Vector3.one*scale;
                var lod=t.gameObject.AddComponent<LODGroup>();
                var list=new LOD[levels.Length];
                for(int i=0;i<levels.Length;i++){
                    var part=Child(t,meshes[i].name);
                    part.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes[i];
                    var r=part.gameObject.AddComponent<MeshRenderer>();
                    r.sharedMaterials=swap==null?slots[i]:slots[i].Select(swap).ToArray();
                    if(i>0&&levels[i]<.03f)r.shadowCastingMode=ShadowCastingMode.Off;
                    list[i]=new LOD(levels[i],new Renderer[]{r});
                }
                lod.SetLODs(list);lod.RecalculateBounds();return t;
            }
        }

        sealed partial class Street
        {
            readonly Transform parcels;
            readonly Dictionary<int,Plan> plans=new Dictionary<int,Plan>();
            public readonly Dictionary<string,Asset> assets=new Dictionary<string,Asset>();
            public int lamps;
            readonly Material trim,body,accent,tar,iron,zinc,wood,cedar,dark,flat,brick,copper,concrete,rust,cloth,glass,warm,hot,
                faded,dirt,green,lightGreen,olive,flower,dormant,stem,glassBack,china,roofA,roofB,leafCold,soft;
            readonly Material[] cladding,roofs,joinery,panels;
            public Street(Transform parent)
            {
                parcels=Child(parent,"Houses  /  private yards and services");
                trim=M("a8a697","paint",.57f);body=M("ababa3","wood",.55f);
                accent=M("465e56","paint",.58f);tar=M("4a4f4e","roof",.595f);
                iron=M("333933","metal",.48f,.44f);zinc=M("95978e","metal",.54f,.565f);
                wood=M("705140","wood",.49f);cedar=M("8c7257","wood",.42f);
                dark=M("171d20","plain",.48f);flat=M("24261f","paint",.35f);
                copper=M("b28354","metal",.51f,.62f);brick=M("7f4833","brick",.49f);
                concrete=M("726e63","concrete",.56f);rust=M("784530","metal",.53f,.27f);
                cloth=M("ae9f82","paint",.24f);warm=Glow("ffb56a",134f);hot=Glow("ffcb84",480f);
                glassBack=M("29343a","plain",.744f,.12f);
                glass=RainGlass();
                InsideMaterials();
                faded=M("796e5c","wood",.5f);dirt=M("433d2e","dirt",.59f);
                green=M("354936","plain",.588f);lightGreen=M("576536","plain",.593f);
                olive=M("667143","plain",.59f);flower=M("98615b","plain",.48f);
                dormant=M("796743","plain",.546f);stem=M("544231","bark",.415f);
                china=M("bcb29e","paint",.711f);soft=M("85785c","plain",.43f);
                roofA=M("514a42","roof",.54f);roofB=M("5a686a","metal",.535f,.45f);
                leafCold=M("2b3830","plain",.52f);
                cladding=Clapboard();
                roofs=new[]{tar,roofA,M("4c555b","roof",.558f),M("3f4c43","roof",.569f),M("615853","roof",.53f)};
                joinery=new[]{trim,M("b6ada0","paint",.53f),M("776959","paint",.39f),M("9b9a88","paint",.49f)};
                panels=new[]{accent,M("7a3829","paint",.56f),M("3a4d55","paint",.55f),M("57513d","paint",.57f),M("62382a","wood",.46f)};
            }
            Asset Get(string label,Action<int> make,params float[] limits)
            {
                if(!assets.TryGetValue(label,out var result))assets[label]=result=new Asset(label,make,limits);
                return result;
            }
            Material Finish(Material src,int k)
            {
                if(src==plaster)return wallTints[k%wallTints.Length];
                if(src==body)return cladding[(k*7+2)%cladding.Length];
                if(src==accent)return panels[(k*3+k/4)%panels.Length];
                if(src==trim)return joinery[(k*3+k/6)%joinery.Length];
                if(src==tar)return roofs[(k+k/3)%roofs.Length];
                return src;
            }
            sealed class Plan
            {
                public int id,kind,bay;
                public float x,z,rise,slope;
                public bool small,cross;
                public float Door=>bay*2.45f;
                public Plan(int code){
                    id=code;small=id>=6;bay=small?0:code/2-1;
                    kind=small?(id==6?3:id==7?2:id==8?1:0):id;
                    x=small?4.49f+(id-7)*.159f:6.99f;z=small?3.995f+.096f*(id%3):5f;
                    rise=small?3.13f+.083f*(id%4):3.41f+.096f*(id%3);
                    slope=kind==2?.33f:kind==3?.455f:kind==5?.365f:.395f;
                    cross=small&&(id==6||id==9);
                }
            }
            Plan Layout(int id)
            {
                if(!plans.TryGetValue(id,out var p))plans[id]=p=new Plan(id);
                return p;
            }
            Transform House(Plan p,Vector3 position,float yaw,int seed,int number,string title)
            {
                var home=Get("Dwelling "+(p.id+1).ToString("00"),level=>Construct(p,level),.31f,.106f,.023f);
                var t=home.Place(parcels,title,position,yaw,1,m=>Finish(m,seed+number));
                Inhabit(t,p,number);
                Pad(t,p.Door,.116f,-p.z-.74f,2.48f,.506f,1.55f);
                Pad(t,p.Door,.034f,-p.z-1.694f,1.749f,.369f,.395f);
                Pad(t,p.Door,-.028f,-p.z-2.085f,1.764f,.246f,.394f);
                foreach(int q in new[]{-1,1})
                    Pad(t,p.Door+q*1.115f,1.59f,-p.z-1.369f,.127f,2.44f,.127f);
                Pad(t,0,.018f,p.z+.675f,1.602f,.469f,1.37f);
                Pad(t,0,.004f,p.z+1.489f,1.667f,.237f,.317f);
                if((seed+number*3)%5!=0){
                    var lamp=Child(t,"Porch / rain glass",V(p.Door-.86f,2.106f,-p.z-.374f));
                    var light=lamp.gameObject.AddComponent<Light>();light.type=LightType.Point;
                    lamp.gameObject.AddComponent<HDAdditionalLightData>();
                    light.lightUnit=LightUnit.Lumen;light.intensity=302+99*Rand(seed,number);
                    light.range=4.66f;light.shadows=LightShadows.None;
                    light.color=C("ffb96e");lamps++;
                }
                return t;
            }
        }
    }
}
