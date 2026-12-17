using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // Small physical flotsam is local visual detail. It cannot block either
    // player's controller, operate doors, or change shared game state.
    [DisallowMultipleComponent]
    public sealed class BranchDrift : MonoBehaviour
    {
        public Camera view;
        public RiverFlow[] channels;
        public Rigidbody[] wood;
        public float[] lengths, thickness;
        public int Afloat {get;private set;}
        public int Snagged {get;private set;}
        public int Returns {get;private set;}
        public float Travel {get;private set;}
        public int Collisions {get;private set;}
        float[] slow,age;
        int[] course;
        float scan;
        Vector3 last;
        uint seed=0x4e973b6a;
        bool reset;
        float RandomValue(){
            seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;return (seed&0xffffffu)/16777216f;
        }
        float Between(float a,float b)=>Lerp(a,b,RandomValue());

        void OnEnable(){
            int n=wood==null?0:wood.Length;
            slow=new float[n];age=new float[n];course=new int[n];
            for(int i=0;i<n;i++){course[i]=-1;if(wood[i])wood[i].gameObject.SetActive(false);}
            reset=true;scan=0;
        }
        void OnDisable(){
            if(wood!=null)foreach(var rb in wood)if(rb)rb.gameObject.SetActive(false);
        }
        void Remove(int i){
            course[i]=-1;wood[i].gameObject.SetActive(false);
        }
        static bool SampleFlow(RiverFlow r, Vector3 p, out Vector3 q, out Vector3 flow){
            q=p;flow=Vector3.zero;
            return r&&r.isActiveAndEnabled&&r.TryGetSurface(p,out q)&&r.TryCurrent(q-Vector3.up*.52f,out _,out flow);
        }
        void Feed(int id,int stream,Vector3 q,Vector3 v){
            var body=wood[id];
            body.transform.SetPositionAndRotation(q+Vector3.up*(thickness[id]*.46f),
                Quaternion.Euler(Between(-8,8),Between(-180,180),Between(-25,25)));
            body.gameObject.SetActive(true);
            body.linearVelocity=v*Between(.66f,1.07f);body.angularVelocity=Vector3.up*Between(-.48f,.48f);
            var col=body.GetComponent<Collider>();
            foreach(var p in FindObjectsByType<ReachPlayer>())if(p&&p.motor&&p.motor.enabled)Physics.IgnoreCollision(col,p.motor);
            age[id]=slow[id]=0;course[id]=stream;Returns++;
        }

        void Populate(Vector3 eye,bool first){
            int limit=first?wood.Length:2;
            for(int j=0;j<channels.Length&&limit>0;j++){
                var r=channels[j];if(!r||!r.enabled)continue;
                var at=r.transform.InverseTransformPoint(eye);
                var tiles=r.tiles;
                if(tiles==null||tiles.Length==0||at.x<tiles[0].start-25||at.x>tiles[tiles.Length-1].end+25)continue;
                // Main span and bridge fit an extended band. The upland streams
                // have short, winding local axes, so sample more conservatively.
                bool broad=tiles.Length>20;
                if(broad&&(Abs(at.y+6.5f)>21||Abs(at.z-220)>157))continue;
                if(!broad&&(Abs(at.y)>25||Abs(at.z)>58))continue;
                int left=broad?9:3;
                for(int i=0;i<course.Length;i++)if(course[i]==j)left--;
                for(int i=0;i<wood.Length&&left>0&&limit>0;i++){
                    if(course[i]>=0)continue;
                    for(int k=0;k<8;k++){
                        float dx=first?Between(-22,18):Between(-28,-17);
                        float xx=broad?at.x+dx:Clamp(at.x+dx*.62f,tiles[0].start+.7f,tiles[tiles.Length-1].end-.9f);
                        float z=broad?at.z+Between(-24,24):Between(-7,7);
                        var p=r.transform.TransformPoint(new Vector3(xx,0,z));
                        if(!SampleFlow(r,p,out var q,out var v))continue;
                        if((eye-q).sqrMagnitude>36*36||(eye-q).sqrMagnitude<(first?2.25f:12*12))continue;
                        if(Physics.CheckSphere(q,thickness[i]+.109f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                        bool busy=false;
                        for(int m=0;m<wood.Length;m++)if(course[m]>=0&&(wood[m].position-q).sqrMagnitude<8){busy=true;break;}
                        if(busy)continue;
                        Feed(i,j,q,v);limit--;left--;break;
                    }
                }
            }
        }
        void FixedUpdate(){
            if(!view||channels==null||wood==null||wood.Length==0)return;
            float dt=Time.fixedDeltaTime;
            Vector3 eye=view.transform.position;
            if((eye-last).sqrMagnitude>33*33)reset=true;
            if(reset){
                for(int i=0;i<wood.Length;i++)if(course[i]>=0)Remove(i);
                last=eye;scan=0;
            }
            if((scan-=dt)<=0){
                Populate(eye,reset);reset=false;scan=.67f;last=eye;
            }
            Afloat=Snagged=0;
            for(int i=0;i<course.Length;i++){
                if(course[i]<0)continue;
                var rb=wood[i];var r=channels[course[i]];
                Vector3 p=rb.position,v=rb.linearVelocity;
                float d=(eye-p).sqrMagnitude;
                age[i]+=dt;
                if(d>42*42||!SampleFlow(r,p,out var q,out var current)||Abs(q.y-p.y)>1.42f){Remove(i);continue;}
                var tangent=rb.rotation*Vector3.forward;
                // A heave spring and two independent end samples let the bow
                // lift on a standing wave and the stern follow on the next crest.
                float arm=lengths[i]*.386f;
                var nose=p+tangent*arm;var tail=p-tangent*arm;
                float y=q.y,pitch=0;
                if(r.TryGetSurface(nose,out var f)&&r.TryGetSurface(tail,out var b)){
                    y=.6f*y+.2f*(f.y+b.y);
                    pitch=Clamp((f.y-b.y)/(2*arm),-.67f,.67f);
                }
                float delta=y+thickness[i]*.185f-p.y;
                var eddy=Vector3.Cross(current,Vector3.up)*(.167f*Sin(p.x*.625f+p.z*.327f+age[i]*1.11f));
                var force=(current*(.793f+.113f*Cos(p.z*.68f))+eddy-v)*2.53f;
                force.y=Clamp(116*delta-17*v.y,-10,16);
                rb.AddForce(force,ForceMode.Acceleration);
                var desired=tangent;desired.y=pitch;
                var turn=Vector3.Cross(tangent,desired.normalized)*38;
                turn.y=.75f*Sin(age[i]*1.137f+i*2.7f)+.24f*Cos(2*p.z);
                turn.z+=.14f*Sin(3*age[i]);
                var omega=rb.angularVelocity;
                rb.AddTorque(turn-new Vector3(omega.x*6.1f,omega.y*1.05f,omega.z*6.1f),ForceMode.Acceleration);
                if(v.sqrMagnitude>.16f){Travel+=dt*Min(4,v.magnitude);slow[i]=0;Afloat++;}
                else{
                    if(slow[i]==0)Collisions++;
                    slow[i]+=dt;Snagged++;
                    if(slow[i]>9&&d>17*17)Remove(i);
                }
            }
        }
    }
}