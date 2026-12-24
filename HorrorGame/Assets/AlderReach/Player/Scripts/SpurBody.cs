using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class SpurWagon
    {
        readonly List<Object> owned=new List<Object>();
        readonly Transform[] tyres=new Transform[4];
        readonly List<Light> dipped=new List<Light>();
        Transform rim;
        Light courtesy;
        Material tail;
        Color rearGlow;
        float roll;
        T Keep<T>(T resource) where T:Object
        {
            resource.hideFlags=HideFlags.DontSave;
            owned.Add(resource);return resource;
        }
        void OnDestroy(){foreach(var item in owned)if(item)Destroy(item);}

        void PrepareBody()
        {
            var lod=car.GetComponent<LODGroup>();
            var levels=lod.GetLODs();
            var detail=new List<Renderer>(levels[0].renderers);
            Material ochre=null;
            foreach(var part in car.GetComponentsInChildren<MeshFilter>(true)){
                var mesh=part.sharedMesh;
                if(!mesh)continue;
                var r=part.GetComponent<MeshRenderer>();
                var mats=r.sharedMaterials;
                int print=-1;
                for(int slot=0;slot<mats.Length;slot++){
                    var original=mats[slot];
                    if(!original)continue;
                    if(original.name.Contains("lacquer 7798ac")){
                        if(!ochre){
                            ochre=Keep(new Material(original){name="County fleet  /  weathered ochre"});
                            ochre.SetColor("_BaseColor",new Color(.79f,.466f,.131f));
                        }
                        mats[slot]=ochre;
                    }else if(original.name.StartsWith("Type 233844"))print=slot;
                    else if(original.name.StartsWith("glow ca321b")){
                        tail=Keep(new Material(original));
                        if(tail.HasProperty("_EmissiveColor"))rearGlow=tail.GetColor("_EmissiveColor");
                        mats[slot]=tail;
                    }
                }
                r.sharedMaterials=mats;
                if(!mesh.isReadable)continue;
                if(part.name.EndsWith("running gear")&&mesh.vertexCount==48648)
                    Separate(part,detail,true);
                else if(part.name.EndsWith("cabin and controls")&&mesh.vertexCount==55726)
                    Separate(part,detail,false);
                else if(part.name.EndsWith("763 KJ")&&print>=0)
                    NumberPlate(part,print);
            }
            levels[0].renderers=detail.ToArray();lod.SetLODs(levels);lod.RecalculateBounds();
            foreach(var bulb in car.GetComponentsInChildren<Light>(true)){
                if(bulb.type==LightType.Spot){
                    bulb.range=72;
                    bulb.spotAngle=47;bulb.innerSpotAngle=22;
                    bulb.transform.localRotation=Quaternion.Euler(4.4f,Sign(bulb.transform.localPosition.x)*4,0);
                    if(bulb.TryGetComponent<HDAdditionalLightData>(out var hd))hd.volumetricDimmer=.09f;
                    dipped.Add(bulb);
                }else courtesy=bulb;
            }
            Lamps(false,false);
        }

        void NumberPlate(MeshFilter part,int slot)
        {
            // Use the same rolled type atlas, mounting hardware and worn
            // background. The front and back plates each have five glyphs.
            var original=part.sharedMesh;
            var glyphs=new SortedSet<int>(original.GetTriangles(slot));
            if(glyphs.Count!=40)return;
            var copy=Keep(Instantiate(original));
            copy.name="County  /  NSR 06";
            var uv=copy.uv;
            int i=0;
            foreach(int index in glyphs){
                int c="NSR06"[(i/4)%5];
                uv[index]=new Vector2((c%16+(i&1))/16f,1-(c/16+1-((i>>1)&1))/16f);
                i++;
            }
            copy.uv=uv;part.sharedMesh=copy;part.name=copy.name;
        }

        // MotorGear.Wheel emits four contiguous identical vertex ranges.
        // MotorCabin.Dashboard has two stalks between the spokes and hub.
        // Keep these pivots and roll the existing tread, rims and lettering,
        // leaving the axle, springs, column stalks and pedal box in place.
        static int MovingPart(int vertex,bool gear)
        {
            if(gear)return vertex<44560?vertex/11140:-1;
            int i=vertex-51200;
            return i>=0&&(i<1218||i>=1638&&i<1686||i>=2106&&i<2318)?0:-1;
        }
        void Separate(MeshFilter part,List<Renderer> lod,bool gear)
        {
            var original=part.sharedMesh;
            var fixedPart=Keep(Instantiate(original));
            var mats=part.GetComponent<MeshRenderer>().sharedMaterials;
            var v=original.vertices;var n=original.normals;var uv=original.uv;var t=original.tangents;
            int count=gear?4:1,stride=gear?11140:2318;
            var indices=new List<int>[count,mats.Length];
            for(int j=0;j<mats.Length;j++){
                int[] tris=original.GetTriangles(j);
                var keep=new List<int>();
                for(int i=0;i<tris.Length;i+=3){
                    int k=MovingPart(tris[i],gear);
                    int start=k<0?0:gear?k*stride:51200;
                    var target=k<0?keep:(indices[k,j]??=new List<int>());
                    for(int x=0;x<3;x++)target.Add(tris[i+x]-start);
                }
                fixedPart.SetTriangles(keep,j,false);
            }
            part.sharedMesh=fixedPart;
            for(int k=0;k<count;k++){
                var node=new GameObject(gear?"Wheel  /  "+(k+1):"Steering wheel").transform;
                node.SetParent(part.transform,false);
                var pivot=gear?new Vector3(k<2?-HalfTrack:HalfTrack,Radius,(k%2==0?-1:1)*HalfAxle):
                    new Vector3(-.395f,.809f,.566f);
                node.localPosition=pivot;
                if(gear)tyres[k]=node;else rim=node;
                var mesh=Keep(new Mesh{name=node.name});
                var subset=new Vector3[stride];
                int offset=gear?k*stride:51200;
                for(int i=0;i<stride;i++)subset[i]=v[i+offset]-pivot;
                mesh.vertices=subset;
                if(n.Length==v.Length)mesh.SetNormals(n,offset,stride);
                if(t.Length==v.Length)mesh.SetTangents(t,offset,stride);
                if(uv.Length==v.Length)mesh.SetUVs(0,uv,offset,stride);
                var slots=new List<Material>();
                for(int j=0;j<mats.Length;j++)if(indices[k,j]!=null)slots.Add(mats[j]);
                mesh.subMeshCount=slots.Count;
                int slot=0;
                for(int j=0;j<mats.Length;j++)
                    if(indices[k,j]!=null)mesh.SetTriangles(indices[k,j],slot++,false);
                mesh.RecalculateBounds();
                node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var visible=node.gameObject.AddComponent<MeshRenderer>();
                visible.sharedMaterials=slots.ToArray();lod.Add(visible);
            }
        }

        bool lamps,stops;
        void Lamps(bool running,bool slowing)
        {
            lamps=running;stops=slowing;
            foreach(var bulb in dipped){
                bulb.range=running?72:12;
                bulb.lightUnit=LightUnit.Lumen;
                bulb.intensity=running?3600:110;
            }
            if(courtesy)courtesy.intensity=running?12:38;
            if(tail&&rearGlow.maxColorComponent>0f)tail.SetColor("_EmissiveColor",rearGlow*(slowing?10:running?2:1));
        }

        void Present(float dt,float distance,float was)
        {
            if(lamps!=pose.running||stops!=(pose.braking&&pose.running))Lamps(pose.running,pose.braking&&pose.running);
            if(pose.running||was!=0||pose.speed!=0||distance!=0||pose.steer!=0||engine){
                roll=Repeat(roll+distance/Radius*Rad2Deg,360f);
                for(int i=0;i<tyres.Length;i++)if(tyres[i])
                    tyres[i].localRotation=Quaternion.Euler(0,i%2==1?pose.steer:0,0)*Quaternion.Euler(roll,0,0);
                if(rim)rim.localRotation=Quaternion.AngleAxis(RimTurn,new Vector3(0,-.333f,.943f));
                MotorSound(dt,was);
            }
        }
    }
}
