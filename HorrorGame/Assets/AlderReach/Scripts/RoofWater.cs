using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class DownpourField
    {
        struct Pool
        {
            public Light lamp;
            public Color tint;
            public float level, radius, weight;
            public bool owns;
        }
        readonly List<Pool> lamps=new List<Pool>(24);
        Eave[] original;
        int installedEdges;
        const int LipLimit=648;
        public int Overflow { get; private set; }
        public Light PumpLamp { get; private set; }
        public int ServiceLights=>lamps.Count;

        // Coordinates are metres in the site's modelling frame. The gutter
        // breaks and door header use their own, concentrated catchment area.
        void PrepareRoofs()
        {
            original=eaves;
            var next=new List<Eave>(eaves);
            void Line(Transform site,Vector3 a,Vector3 b,float rate)
            {
                next.Add(new Eave{a=site.TransformPoint(a),b=site.TransformPoint(b),rate=rate});
            }
            var mill=GameObject.Find("07   Mill Yard");
            if(mill){
                for(int k=0;k<11;k++){
                    float z=2.88f+5.72f*k;
                    float x=5.689f;
                    Line(mill.transform,new Vector3(x,5.264f,z),new Vector3(x,5.264f,z+5.715f),36);
                    float low=z+1.4f+1.18f*Sin(k*3.81f);
                    Line(mill.transform,new Vector3(x,5.255f,low),new Vector3(x,5.255f,low+.19f),17);
                }
            }
            var pump=GameObject.Find("09   Pump House");
            if(pump){
                for(int i=0;i<3;i++){
                    float x=-8.96f+i*3.83f;
                    Line(pump.transform,new Vector3(x,4.513f,4.737f),new Vector3(x+3.828f,4.513f,4.737f),59);
                }
                Line(pump.transform,new Vector3(-.681f,2.215f,4.68f),new Vector3(.669f,2.215f,4.68f),63);
                foreach(float x in new[]{-8.67f,-4.75f,-1.74f,1.92f})
                    Line(pump.transform,new Vector3(x,4.484f,4.695f),new Vector3(x+.061f,4.484f,4.695f),27);
            }
            var shelter=GameObject.Find("River Road | Route 6 glass shelter");
            if(shelter){
                var b=shelter.GetComponent<MeshRenderer>().bounds;
                float x=b.max.x+.006f;
                Line(shelter.transform.parent,new Vector3(x,b.max.y-.047f,b.min.z),new Vector3(x,b.max.y-.047f,b.max.z),35);
            }
            eaves=next.ToArray();
            installedEdges=eaves.Length;
            foreach(var lamp in FindObjectsByType<Light>()){
                bool cage=lamp.name=="Practical ffdeaa";
                bool hood=lamp.name=="Practical ffad57";
                bool glass=lamp.name=="Practical ffd094";
                if(!cage&&!hood&&!glass)continue;
                if(cage)PumpLamp=lamp;
                bool own=true;
                if(hours)foreach(var c in hours.circuits)if(c.source==lamp){own=false;break;}
                lamps.Add(new Pool{lamp=lamp,tint=lamp.color,level=lamp.intensity,
                    radius=lamp.shapeRadius,weight=cage?1.42f:hood?.29f:.68f,owns=own});
                if(!own)continue;
                lamp.intensity*=cage?6.6f:hood?1.53f:1.86f;
                if(!glass){
                    lamp.color=cage?new Color(1,.651f,.326f):new Color(1,.61f,.314f);
                    lamp.shapeRadius=cage?.115f:.211f;
                }
            }
        }

        void LocalLamps()
        {
            foreach(var pool in lamps){
                var l=pool.lamp;
                if(!l||!l.isActiveAndEnabled)continue;
                float intensity=l.intensity;
                if(intensity<1)continue;
                var p=l.transform.position;
                float d=(p-eye).sqrMagnitude;
                int last=street.Length-1;
                if(d>27*27||d>=cost[last])continue;
                while(last>0&&d<cost[last-1]){
                    cost[last]=cost[last-1];street[last]=street[last-1];last--;
                }
                cost[last]=d;
                street[last]=new Vector4(p.x,p.y,p.z,intensity*pool.weight*.00057f);
            }
        }
        // Water joins in veins at the edge of a long gutter before it
        // breaks into separate drops. The first few decimetres stay linked.
        // A short trace prevents the vein continuing through lintels.
        void Overflowing()
        {
            Overflow=0;
            if(!useGlints||original==null)return;
            for(int j=original.Length;j<installedEdges;j++){
                var edge=eaves[j];
                Vector3 mid=(edge.a+edge.b)*.5f;
                if((mid-eye).sqrMagnitude>24*24||!Frustum(mid,3.4f))continue;
                int count=Clamp(CeilToInt(Vector3.Distance(edge.a,edge.b)*3.8f),2,18);
                for(int m=0;m<count;m++){
                    float key=j*6.76f+m*8.23f;
                    float k=stormClock+key;
                    float flow=.55f+.29f*Sin(3.16f*k)+.15f*Sin(k*7.9f);
                    if(flow<.24f)continue;
                    float t=(m+.49f+.34f*Sin(key))/count;
                    var origin=Vector3.Lerp(edge.a,edge.b,t);
                    float limit=Min(edge.rate<30?.94f:.58f,flow*.91f)*strength;
                    if(Probe(origin,Vector3.down,limit,out var hit))limit=Min(limit,hit.distance-.009f);
                    if(limit<.06f)continue;
                    var prior=origin;
                    float fallTime=Sqrt(.204f*limit);
                    for(int q=1;q<=4;q++){
                        float h=q*.25f;
                        float seconds=fallTime*h;
                        var p=origin+Vector3.down*(4.905f*seconds*seconds)
                            +wind*(seconds*seconds*.038f);
                        float mass=(.44f+.84f*flow)*(1-.57f*h)*(.018f+.008f*Cos(28*k-17*seconds));
                        Strand(prior,p-prior,mass,6);
                        prior=p;
                        if(++Overflow>=LipLimit)return;
                    }
                }
            }
        }
        void RestoreRoofs()
        {
            foreach(var pool in lamps){
                var lamp=pool.lamp;
                if(!pool.owns||!lamp)continue;
                lamp.intensity=pool.level;
                lamp.shapeRadius=pool.radius;
                lamp.color=pool.tint;
            }
            PumpLamp=null;
            lamps.Clear();
            if(original!=null)eaves=original;
            original=null;
        }
    }
}
