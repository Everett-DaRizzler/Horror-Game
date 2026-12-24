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
        static readonly Vector3 WheelHub=new Vector3(-.395f,.809f,.566f);
        const float RoadPower=620000;
        Texture2D reflector;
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
            reflector=RoadPattern();
            foreach(var bulb in car.GetComponentsInChildren<Light>(true)){
                if(bulb.type==LightType.Spot){
                    // Lift the effective reflector origin a little above the
                    // bumper so the wet asphalt also receives the near beam.
                    bulb.transform.localPosition+=Vector3.up*.178f;
                    bulb.spotAngle=58;bulb.innerSpotAngle=36;
                    bulb.transform.localRotation=Quaternion.Euler(2.22f,Sign(bulb.transform.localPosition.x)*1.86f,0);
                    bulb.shapeRadius=.074f;
                    bulb.color=new Color(1,.897f,.748f);
                    if(bulb.TryGetComponent<HDAdditionalLightData>(out var hd))hd.volumetricDimmer=.007f;
                    dipped.Add(bulb);
                }else courtesy=bulb;
            }
            Lamps(false,false);
        }

        // Share one soft reflector profile between the two authored fixtures.
        // Keep a broad, continuous wash across both verges even on bends.
        // The native spot falloff softens the perimeter of the lens.
        Texture2D RoadPattern()
        {
            const int size=128;
            var pattern=Keep(new Texture2D(size,size,TextureFormat.RGBA32,true,true){
                name="North Spur 06  /  fluted headlamp lens",
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            });
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float u=(x+.5f)*(2f/size)-1,v=(y+.5f)*(2f/size)-1;
                float core=SmoothStep(1,0,InverseLerp(.042f,1,u*u*2.55f+v*v*6.1f));
                byte value=(byte)RoundToInt(255*(.76f+.24f*core));
                pixels[y*size+x]=new Color32(value,value,value,255);
            }
            pattern.SetPixels32(pixels);pattern.Apply(true,true);
            return pattern;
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
                var pivot=gear?new Vector3(k<2?-HalfTrack:HalfTrack,Radius,(k%2==0?-1:1)*HalfAxle):WheelHub;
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

        bool lamps,stops,lampsReady;
        void Lamps(bool running,bool slowing)
        {
            if(!lampsReady||running!=lamps){
                lampsReady=true;lamps=running;
                foreach(var bulb in dipped){
                    bulb.cookie=running?reflector:null;
                    bulb.range=running?164:12;
                    bulb.lightUnit=running?LightUnit.Candela:LightUnit.Lumen;
                    bulb.intensity=running?RoadPower:110;
                }
                if(courtesy)courtesy.intensity=running?12:38;
            }
            stops=slowing;
            if(tail&&rearGlow.maxColorComponent>0f)tail.SetColor("_EmissiveColor",rearGlow*(slowing?10:running?2:1));
        }

        // A wall just off the bumper should not bleach the entire cabin.
        // Meter each side separately and bring the output back up smoothly
        // as the car clears a gate. The level probe ignores the pavement.
        void MeterRoad(float dt)
        {
            var axis=car.transform.forward;
            foreach(var bulb in dipped){
                float target=RoadPower;
                if(Physics.Raycast(bulb.transform.position+axis*.056f,axis,out var hit,8,Solid,
                    QueryTriggerInteraction.Ignore)&&hit.transform!=car.transform&&hit.normal.y<.72f){
                    target*=Max(.002f,hit.distance*hit.distance/64f);
                }
                float old=bulb.intensity;
                float value=Min(target,old+RoadPower*3.4f*dt);
                if(value!=old)bulb.intensity=value;
            }
        }

        void Present(float dt,float distance,float was)
        {
            if(lamps!=pose.running||stops!=(pose.braking&&pose.running))Lamps(pose.running,pose.braking&&pose.running);
            if(pose.running)MeterRoad(dt);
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
