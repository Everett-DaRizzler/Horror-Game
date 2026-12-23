using System;
using Unity.Netcode;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // One cartridge per life. The host publishes a time-stamped flight so
    // spectators and late joiners see the same arc.
    public sealed partial class ReachPlayer
    {
        public struct SignalFlight : INetworkSerializable, IEquatable<SignalFlight>
        {
            public bool fired,water;
            public float started,stop;
            public Vector3 origin,velocity,impact,normal;
            public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
            {
                s.SerializeValue(ref fired);s.SerializeValue(ref water);
                s.SerializeValue(ref started);s.SerializeValue(ref stop);
                s.SerializeValue(ref origin);s.SerializeValue(ref velocity);
                s.SerializeValue(ref impact);s.SerializeValue(ref normal);
            }
            public bool Equals(SignalFlight b) => fired==b.fired&&started==b.started&&water==b.water&&
                stop==b.stop&&origin.Equals(b.origin)&&velocity.Equals(b.velocity)&&impact.Equals(b.impact)&&normal.Equals(b.normal);
            public const float Duration=18f,Canopy=3.2f;
            static readonly Vector3 Wind=new Vector3(-1.72f,0,.68f);
            static Vector3 Coast(Vector3 v,float drag,float t)
            {
                // Exact integration with linear resistance, wind and gravity.
                Vector3 terminal=Wind+Vector3.down*(9.81f/drag);
                return terminal*t+(v-terminal)*((1-Exp(-drag*t))/drag);
            }
            public Vector3 Free(float t)
            {
                if(t<=Canopy)return origin+Coast(velocity,.23f,Max(0,t));
                var limit=Wind+Vector3.down*(9.81f/.23f);
                var opening=limit+(velocity-limit)*Exp(-.23f*Canopy);
                return origin+Coast(velocity,.23f,Canopy)+Coast(opening,1.26f,t-Canopy);
            }
            public Vector3 Position(float t)=>t>=stop?impact:Free(t);
        }

        readonly NetworkVariable<bool> signalDrawn=new NetworkVariable<bool>();
        readonly NetworkVariable<SignalFlight> launched=new NetworkVariable<SignalFlight>();
        SignalFlight soloFlare;
        SignalFlight Shot=>IsSpawned?launched.Value:soloFlare;
        float SignalNow=>game&&game.inquiry?game.inquiry.Clock:Time.timeSinceLevelLoad;
        bool selected,displayed;
        float observedLaunch=-1f,requestLife;
        float switched=-100f,fireRequest=-100f,recoil=-100f;
        SignalPistol pistol;
        SignalLight signal;
        Renderer torchCasing;

        public bool FlareSelected=>Local?selected:IsSpawned&&signalDrawn.Value;
        // Both timestamps use the same clock. A previous life's signal can
        // keep burning while the new cartridge is ready. Rescue teleports
        // leave returnBy unchanged, and late joiners need no local death count.
        bool HasCartridge
        {
            get
            {
                var flight=Shot;
                return returned&&!Incapacitated&&(!flight.fired||flight.started<returnBy);
            }
        }
        public bool FlareReady=>HasCartridge&&(requestLife!=returnBy||Time.unscaledTime-fireRequest>2.5f);
        public float FlareAge=>Shot.fired?Max(0,SignalNow-Shot.started):-1;
        public bool FlareActive=>Shot.fired&&FlareAge<SignalFlight.Duration;
        public Vector3 FlarePosition=>Shot.Position(FlareAge);
        public float FlareImpactTime=>Shot.stop;
        public Vector3 FlareImpact=>Shot.impact;

        public void SelectFlare(bool drawGun)
        {
            if(!ready||!Local||!game||Incapacitated||game.PausedForReading||selected==drawGun)return;
            selected=drawGun;
            if(IsSpawned&&IsOwner)DrawSignalRpc(drawGun);
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void DrawSignalRpc(bool value)
        {
            if(ready)signalDrawn.Value=value;
        }
        public bool FireFlare()
        {
            if(!ready||!Local||!game||!selected||!FlareReady||game.PausedForReading||
                game.Surveying||IsSpawned&&!IsOwner)return false;
            requestLife=returnBy;
            fireRequest=Time.unscaledTime;
            recoil=Time.time;
            if(!IsSpawned)Launch(yaw,pitch);
            else FireSignalRpc(yaw,pitch);
            return true;
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void FireSignalRpc(float heading,float elevation)
        {
            if(!ready||!game||!signalDrawn.Value||!HasCartridge||
                !float.IsFinite(heading)||!float.IsFinite(elevation))return;
            if(Seated)heading=Heading+Clamp(DeltaAngle(Heading,heading),-112f,112f);
            Launch(heading,Clamp(elevation,Seated?-43f:-78f,Seated?64f:82f));
        }

        // Never accept a muzzle position, hit, burn duration or ammo count from
        // a client. Sweep the curved path on the host, including close walls.
        void Launch(float heading,float elevation)
        {
            Quaternion q=Quaternion.Euler(elevation,heading,0);
            Vector3 eye=transform.TransformPoint(0,1.692f+body.bob,.124f);
            Vector3 gaze=q*Vector3.forward;
            Vector3 offset=q*new Vector3(.155f,-.114f,.487f);
            float convergence=14;
            if(Cast(eye,gaze,convergence,out var target))convergence=target.distance;
            if(Cast(eye,offset.normalized,offset.magnitude+.035f,out var nearby))
                offset=offset.normalized*Max(0,nearby.distance-.063f);
            if(convergence<.9f)offset=Vector3.zero;
            var shot=new SignalFlight{
                fired=true,origin=eye+offset,started=SignalNow,stop=SignalFlight.Duration+1f,
                velocity=(gaze*convergence-offset).normalized*78f
            };
            if(shot.velocity.sqrMagnitude<1)shot.velocity=gaze*78f;
            Vector3 last=shot.origin;
            if(waterways==null)waterways=FindObjectsByType<RiverFlow>();
            // Maximum chord sag about 7 mm; thin window glass still catches a shot.
            const float step=1/24f;
            for(int i=1;i<=SignalFlight.Duration*24;i++)
            {
                float t=i*step;
                Vector3 next=shot.Free(t);
                Vector3 delta=next-last;
                float d=delta.magnitude;
                if(d>.0001f&&Cast(last,delta/d,d,out var hit)){
                    shot.stop=t-step+step*(hit.distance/d);
                    shot.impact=hit.point+hit.normal*.048f;
                    shot.normal=hit.normal;
                    break;
                }
                if(next.y<last.y)foreach(var river in waterways){
                    if(!river||!river.TryCurrent(next,out float depth,out _))continue;
                    shot.water=true;shot.normal=Vector3.up;
                    shot.stop=t-step*Clamp01(depth/Max(.001f,last.y-next.y));
                    shot.impact=next+Vector3.up*(depth+.035f);
                    break;
                }
                if(shot.water)break;
                last=next;
            }
            if(shot.stop>SignalFlight.Duration)shot.impact=last;
            if(IsSpawned)launched.Value=shot;
            else soloFlare=shot;
        }
        bool Cast(Vector3 start,Vector3 dir,float distance,out RaycastHit hit)
        {
            Vector3 castOrigin=start;
            // A steep downward shot may cross the owner's capsule. Signal
            // rounds carry no damage and pass friendly players harmlessly.
            for(int i=0;i<8&&distance>.0001f;i++)
            {
                if(!Physics.Raycast(start,dir,out hit,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return false;
                if(!hit.collider.GetComponentInParent<ReachPlayer>()){
                    hit.distance+=Vector3.Distance(start,castOrigin);
                    return true;
                }
                float step=hit.distance+.002f;
                start+=dir*step;distance-=step;
            }
            hit=default;return false;
        }

        void UpdateSignal(float dt)
        {
            bool equip=FlareSelected;
            if(equip!=displayed){
                displayed=equip;switched=Time.time;
                if(!torchCasing)torchCasing=body.torch.GetComponent<Renderer>();
                if(!pistol)pistol=SignalPistol.Create(body.torch);
                if(torchCasing)torchCasing.enabled=!equip;
                pistol.gameObject.SetActive(equip);
                if(Local)foley.Cue("interact");
            }
            var flight=Shot;
            if(flight.fired&&flight.started!=observedLaunch){
                // Keep a single current beacon per walker on every peer.
                if(signal)Destroy(signal.gameObject);
                observedLaunch=flight.started;
                var age=FlareAge;
                if(!Local)recoil=Time.time-age;
                signal=age<SignalFlight.Duration
                    ?SignalLight.Spawn(this,game.GetComponent<Camera>(),flight,age):null;
            }
            body.signalGrip=equip;
            body.signalDip=Cos(Clamp01((Time.time-switched)/.23f)*PI*.5f);
            float kickAge=Time.time-recoil;
            body.signalKick=equip&&kickAge<.45f?Min(1,kickAge*35f)*Exp(-10.5f*kickAge):0;
            if(pistol&&equip)pistol.SetHammer(!FlareReady,body.signalKick);
            if(signal){
                if(!FlareActive)Destroy(signal.gameObject);
                else signal.Draw(FlareAge);
            }
        }
    }
}
