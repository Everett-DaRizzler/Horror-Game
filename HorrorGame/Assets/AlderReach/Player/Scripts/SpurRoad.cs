using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class SpurWagon
    {
        // Dimensions in metres, measured at the Coastline wheel centres.
        const float HalfAxle=1.396f, HalfTrack=.79f, Radius=.329f;
        readonly RaycastHit[] groundHits=new RaycastHit[32];
        readonly Collider[] shellHits=new Collider[48];
        RiverFlow[] streams;
        float course;
        Quaternion fitted;
        const int Solid=Physics.DefaultRaycastLayers;

        // Try both ordinary doors first. In a narrow lane a crew can also
        // climb out over either end. Check the path as well as the landing
        // so a clear spot across a fence does not count as an exit.
        bool ExitPoint(ReachPlayer actor,out Vector3 safe)
        {
            if(car.TryExit(actor.Side,out safe))return true;
            int near=actor.WagonSeat>=2?-1:1;
            for(int end=0;end<2;end++)
            for(int slot=0;slot<3;slot++){
                int sign=end==0?near:-near;
                float x=slot==0?actor.Side*.82f:slot==1?0:-actor.Side*.82f;
                var foot=car.transform.TransformPoint(x,0,sign*3.02f);
                if(!Physics.Raycast(foot+Vector3.up,Vector3.down,out var h,1.5f,Solid,
                    QueryTriggerInteraction.Ignore)||h.normal.y<.72f||Abs(h.point.y-foot.y)>.45f)continue;
                var spot=h.point+Vector3.up*.05f;
                if(Physics.CheckCapsule(spot+Vector3.up*.30f,spot+Vector3.up*1.51f,.296f,
                    Solid,QueryTriggerInteraction.Ignore))continue;
                bool blocked=false;
                foreach(var p in ReachPlayer.Walkers)
                    if(p&&p.InWorld(game)&&!p.Seated&&(p.transform.position-spot).sqrMagnitude<.45f){
                        blocked=true;break;
                    }
                if(blocked)continue;
                var from=car.transform.TransformPoint(x,.72f,sign*2);
                var delta=spot+Vector3.up*.72f-from;
                int n=Physics.SphereCastNonAlloc(from,.26f,delta.normalized,groundHits,delta.magnitude,
                    Solid,QueryTriggerInteraction.Ignore);
                if(n>=groundHits.Length)continue;
                for(int i=0;i<n;i++)
                    if(groundHits[i].transform!=car.transform){blocked=true;break;}
                if(!blocked){safe=spot;return true;}
            }
            safe=default;
            return false;
        }

        bool Foot(Vector3 point,out float height)
        {
            height=float.NegativeInfinity;
            int count=Physics.RaycastNonAlloc(point+Vector3.up*1.28f,Vector3.down,groundHits,2.55f,
                Solid,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++){
                var h=groundHits[i];
                if(h.normal.y<.76f||h.point.y<=height||h.collider.transform==car.transform||
                    h.collider.GetComponentInParent<SpurWagon>()||h.collider.GetComponentInParent<ReachPlayer>())continue;
                height=h.point.y;
            }
            return float.IsFinite(height);
        }

        // Fit a plane through the front/back and left/right contact pairs.
        // Steep drop-offs, deep water and twisted terrain stop the wheelbase.
        bool Contact(Vector3 at,float yaw,out Vector3 place,out Quaternion rotation)
        {
            place=at;rotation=Quaternion.Euler(0,yaw,0);
            var f=rotation*Vector3.forward;
            var r=rotation*Vector3.right;
            var fore=f*HalfAxle;var side=r*HalfTrack;
            if(!Foot(at+fore-side,out float fl)||!Foot(at+fore+side,out float fr)||
               !Foot(at-fore-side,out float rl)||!Foot(at-fore+side,out float rr))return false;
            float slope=(fl+fr-rl-rr)/(4*HalfAxle),bank=(fr+rr-fl-rl)/(4*HalfTrack);
            float flex=Abs(fl+rr-rl-fr)*.25f;
            if(Abs(slope)>.44f||Abs(bank)>.29f||flex>.15f)return false;
            place.y=(fl+fr+rl+rr)*.25f+.009f;
            if(Abs(at.y-place.y)>.30f)return false;
            if(streams==null)streams=FindObjectsByType<RiverFlow>();
            foreach(var water in streams)
                if(water&&water.TryCurrent(place,out var depth,out _)&&depth>.24f)return false;
            var tangent=f+Vector3.up*slope;
            rotation=Quaternion.LookRotation(tangent,Vector3.Cross(tangent,r+Vector3.up*bank));
            return true;
        }

        bool Clear(Vector3 center,Quaternion rotation)
        {
            // Use a raised chassis volume, so the floor, ruts and small steps
            // don't act as walls. Each increment is shorter than a tyre diameter.
            int count=Physics.OverlapBoxNonAlloc(center+rotation*new Vector3(0,.89f,.014f),
                new Vector3(.956f,.578f,2.388f),shellHits,rotation,Solid,QueryTriggerInteraction.Ignore);
            if(count>=shellHits.Length)return false;
            for(int i=0;i<count;i++){
                var hit=shellHits[i];
                if(hit.transform==car.transform||hit.GetComponentInParent<SpurWagon>())continue;
                if(hit.GetComponentInParent<ReachPlayer>())continue;
                return false;
            }
            // Remote walkers have disabled character controllers. Test their
            // host poses explicitly, and permit backing away from a close door.
            foreach(var person in ReachPlayer.Walkers){
                if(!person||!person.InWorld(game)||person.Seated)continue;
                Vector3 d=person.transform.position-center;
                if(d.sqrMagnitude>14f)continue;
                var local=Quaternion.Inverse(rotation)*d;
                if(Abs(local.x)<1.21f&&Abs(local.z)<2.66f&&local.y<1.48f&&local.y> -1.72f&&
                    d.sqrMagnitude<(person.transform.position-pose.position).sqrMagnitude)return false;
            }
            return true;
        }

        // Rear-axle bicycle model. The car follows the driver's steering and
        // the actual colliders on the road, including when off the main route.
        void Integrate(float dt,bool holding)
        {
            float speed=pose.speed;
            float lockAngle=Lerp(34,7,InverseLerp(3,14,Abs(speed)));
            float angle=turn*lockAngle;
            // Release the front wheels briskly. A held turn still winds on
            // progressively, and the rear axle never aims toward the camera.
            pose.steer=MoveTowards(pose.steer,angle,(turn==0?320:73)*dt);
            if(holding) speed=MoveTowards(speed,0,10f*dt);
            else if(throttle==0)speed=MoveTowards(speed,0,dt*(1.72f+.044f*Abs(speed)));
            else{
                float grade=(pose.rotation*Vector3.forward).y*throttle;
                float accel=Clamp(4.25f-7.5f*grade-.0105f*speed*speed,1.24f,5);
                speed=MoveTowards(speed,throttle>0?14.4f:-4.8f,dt*(speed*throttle<0?7.7f:accel));
            }
            pose.speed=speed;
            if(speed==0||dt<=0)return;

            float travel=speed*dt;
            float delta=travel*Tan(pose.steer*Deg2Rad)/(2*HalfAxle)*Rad2Deg;
            // Retain the exact bearing through repeated suspension fits. Reading
            // Euler yaw back from each banked frame slowly walks the bearing.
            if(!fitted.Equals(pose.rotation))course=pose.rotation.eulerAngles.y;
            float next=delta==0?course:DeltaAngle(0,course+delta);
            Vector3 tangent=Quaternion.Euler(0,course+delta*.5f,0)*Vector3.forward;
            Vector3 center=pose.position+travel*tangent;
            if(delta!=0){
                var departure=Quaternion.Euler(0,course,0)*Vector3.forward;
                var arrival=Quaternion.Euler(0,next,0)*Vector3.forward;
                center+=(arrival-departure)*HalfAxle;
            }
            if(!Contact(center,next,out var position,out var orientation)||!Clear(position,orientation)){
                pose.speed=0;pose.braking=true;return;
            }
            course=next;fitted=orientation;
            pose.position=position;pose.rotation=orientation;
        }
    }
}
