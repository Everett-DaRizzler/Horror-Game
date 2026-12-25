using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class Apparition
    {
        // The wrists bear the weight on the sill one after the other, then
        // release into the normal four-limbed gait. The targets stay on the
        // rock as the pelvis rises, limited by the existing arm solver.
        internal void BraceOnSill(Vector3 ledge,float age)
        {
            for(int s=-1;s<=1;s+=2){
                var arm=s<0?left:right;
                float t=age-(s<0?0:.12f);
                float hold=Ease(t/.29f)*(1-Ease((t-.74f)/.31f));
                if(hold<=0)continue;
                var hand=transform.InverseTransformPoint(arm.hand.position);
                var contact=transform.InverseTransformPoint(ledge)+P(s*.31f,.09f,s*.046f);
                var wrist=arm.hand.rotation;
                Forelimb(arm,Vector3.Lerp(hand,contact,hold),P(s,.25f,-.56f));
                arm.hand.rotation=Quaternion.Slerp(wrist,
                    transform.rotation*Quaternion.Euler(-86,s*11,0),hold);
            }
        }
    }

    public sealed partial class CreationPassage
    {
        // Shape the wet brow and fingers without lighting up the full passage.
        static Light BroodLamp(Transform parent,Color color)
        {
            var l=Node(parent,"Catchlight",Vector3.zero).gameObject.AddComponent<Light>();
            l.type=LightType.Spot;l.color=color;l.shadows=LightShadows.None;
            l.gameObject.AddComponent<HDAdditionalLightData>().volumetricDimmer=0;
            l.lightUnit=LightUnit.Candela;l.spotAngle=94;l.innerSpotAngle=49;
            return l;
        }
        static void PlaceBroodLamp(Light light,Vector3 at,Vector3 aim,float cd,float length)
        {
            light.transform.SetPositionAndRotation(at,Quaternion.LookRotation(aim-at));
            light.range=length;light.intensity=cd;
        }
        readonly Plane[] hunterView=new Plane[6];

        // Keep updating the guest trajectory even if a camera turns away.
        // A burst that includes both emergence and pursuit still has to go
        // around the baffle and down from the rail. Never snap on a mode change.
        static CaveHunt BlendHunter(CaveHunt previous,CaveHunt sample,Vector3 door,int side,float dt)
        {
            var goal=sample.feet;
            bool wasInside=Abs(previous.feet.z-door.z)<.19f&&side*(previous.feet.x-door.x)>.18f;
            bool nowInside=Abs(goal.z-door.z)<.19f&&side*(goal.x-door.x)>.18f;
            bool toDoor=wasInside&&Abs(goal.z-door.z)>.38f||nowInside&&Abs(previous.feet.z-door.z)>.38f;
            if(toDoor&&sample.mode!=Scale&&sample.mode!=Gone)goal=door;
            float k=1-Exp(-14*dt);
            sample.feet=Vector3.MoveTowards(previous.feet,Vector3.Lerp(previous.feet,goal,k),dt*11);
            sample.yaw=MoveTowardsAngle(previous.yaw,sample.yaw,dt*310);
            sample.grip=MoveTowards(previous.grip,sample.grip,dt*1.92f);
            return sample;
        }
        // Network changes are targets for the world body. Even the death
        // animation uses that same body. No camera-relative character.
        void ShowHunter(Resident r,float now,float dt,bool host)
        {
            if(!r.rig)return;
            var cradle=r.rig.transform.parent;
            var point=eye.transform.position;
            CaveHunt previous=r.drawn;
            r.drawn=host||!r.sampled?r.state:BlendHunter(previous,r.state,r.door,r.side,dt);
            r.sampled=true;
            var h=r.drawn;
            float distance=(h.feet-point).sqrMagnitude;
            // Test the expanded viewing frustum, including its wide corners.
            // Nearby bodies stay posed even if the player turns all the way around.
            var bounds=new Bounds(h.feet+Vector3.up*1.96f,Vector3.one*(r.posed?17:13));
            bool render=distance<47*47||GeometryUtility.TestPlanesAABB(hunterView,bounds);
            if(r.screen){
                bounds.center=r.home+Vector3.up*3;
                bool show=distance<52*52||GeometryUtility.TestPlanesAABB(hunterView,bounds);
                if(show!=r.screen.enabled)r.screen.enabled=show;
            }
            if(!render||h.mode==Gone){
                if(cradle.gameObject.activeSelf)cradle.gameObject.SetActive(false);
                r.posed=false;
                return;
            }
            bool initial=!r.posed;
            if(initial){
                previous=h;
                cradle.gameObject.SetActive(true);r.posed=true;
                r.lit=h.mode==Rest?.022f:.58f;r.foldStart=-1;
                r.reach=0;
            }
            float step=(previous.feet-h.feet).magnitude;
            r.travelled+=step;
            r.speed=Lerp(r.speed,Min(8,step/Max(.004f,dt)),1-Exp(-20*dt));
            bool engaged=h.mode==Warn||h.mode==Chase;
            if(!initial&&h.mode==Rest&&previous.mode==Rest&&step<.0001f&&h.grip==previous.grip&&
                h.yaw==previous.yaw&&now<r.nextPose)return;
            r.nextPose=now+(distance<16*16?.043f:distance<40*40?.105f:.251f);
            float age=Max(0,now-h.since);
            float hang=h.grip;
            var direction=Quaternion.Euler(0,h.yaw,0);
            bool striking=h.mode==Flee&&age<.35f;
            float reach=r.reach=MoveTowards(r.reach,h.mode==Chase||striking?1:0,dt*2.8f);
            float call=h.mode==Warn?Ease(0,.34f,age)*(1-Ease(1.39f,2.35f,age)):0;
            float breath=Sin(now*3.14f+.71f*r.kind);
            float tilt=180*hang;
            var roll=direction*Quaternion.Euler(0,0,tilt);
            // Rotate about the torso instead of swinging the skull through the
            // wall. The soles stay on the rail until the release has started.
            Vector3 shift=roll*Vector3.up;
            shift.y=0;
            cradle.SetPositionAndRotation(h.feet+Vector3.up*(4.29f*hang)-shift*1.26f,roll);
            var actor=r.rig;
            float tucked=h.mode==Rest?1:h.mode==Listen?1-Ease(.22f,1.78f,age):0;
            tucked=r.tuck=initial?tucked:MoveTowards(r.tuck,tucked,dt*1.95f);
            float bend=r.kind==0?.42f+.14f*call+.27f*tucked:r.kind==1?.13f+.51f*tucked:.08f;
            if(h.mode==Scale)bend=Lerp(.68f,.23f,Ease(.53f,1.16f,age));
            float turn=Sin(3.49f*now+.61f*r.kind)*(h.mode==Search?37:h.mode==Watch?11:4);
            float yawRate=DeltaAngle(previous.yaw,h.yaw)/Max(.004f,dt);
            float sway=r.kind==0?-13:r.kind==1?11:-6;
            int pose=r.kind==2?(hang>.19f?0:2):r.kind==0?3:0;
            // Rear up on the approach. Keep the head above the lip until
            // the wrists have taken the weight, then fold into a crawl.
            if(h.mode==Flee&&r.kind==2&&!striking&&
                (h.feet-r.home).sqrMagnitude<1.55f*1.55f)pose=0;
            if(h.mode==Scale)pose=age<.76f?0:2;
            if(!initial&&actor.variant!=pose){
                r.foldStart=now;
                r.pelvis=actor.pelvis.localPosition;
                for(int i=0;i<r.folded.Length;i++)r.folded[i]=r.skeleton[i].localRotation;
            }
            actor.variant=pose;
            actor.Pose(now,r.travelled,r.speed,yawRate,turn,bend,reach);
            var local=Quaternion.Inverse(roll)*actor.head.rotation;
            var attention=Quaternion.Euler(pose==2?-8:9,turn,sway*(1-reach));
            actor.head.rotation=roll*Quaternion.Slerp(local,attention,.54f);
            actor.jaw.localRotation=Quaternion.Euler((r.kind==1?3:1)+2*breath+9*call+reach*25+
                (striking?15:0),2*breath,r.kind-1);
            if(hang>.19f){
                float grip=Ease(.19f,.87f,hang);
                for(int side=-1;side<=1;side+=2){
                    var limb=side<0?actor.left:actor.right;
                    float swing=side*Sin(actor.FootPhase*PI*2)*Min(1,r.speed);
                    limb.arm.rotation=Quaternion.Slerp(limb.arm.rotation,roll*Quaternion.Euler(6*side+21*swing,0,side*13),grip);
                    limb.elbow.rotation=Quaternion.Slerp(limb.elbow.rotation,roll*Quaternion.Euler(-8-15*swing,0,side*9),grip);
                }
            }
            if(r.foldStart>=0&&now-r.foldStart<.23f){
                float fall=Ease(0,.23f,now-r.foldStart);
                actor.pelvis.localPosition=Vector3.Lerp(r.pelvis,actor.pelvis.localPosition,fall);
                for(int i=0;i<r.folded.Length;i++){
                    var joint=r.skeleton[i];
                    joint.localRotation=Quaternion.Slerp(r.folded[i],joint.localRotation,fall);
                }
            }
            if(h.mode==Scale){
                actor.BraceOnSill(r.home+new Vector3(r.side*.79f,Karst.Lip,0),age);
            }
            float intensity=h.mode==Rest?.022f:h.mode==Listen?.34f:engaged?.87f:.46f;
            float interval=h.mode==Rest?.084f:dt;
            r.lit=MoveTowards(r.lit,intensity,interval*1.2f);
            bool near=distance<39*39;
            if(r.key.enabled!=near){r.key.enabled=near;r.rim.enabled=near;}
            if(!near)return;
            var face=FacePoint(actor);
            var centre=Vector3.Lerp(face,actor.chest.position,.44f);
            float factor=r.lit*(1-.41f*reach)*(1-Ease(24*24,39*39,distance));
            if(h.mode==Scale)factor*=1-Ease(.77f,1.82f,age);
            PlaceBroodLamp(r.key,centre+direction*new Vector3(.47f,.28f,.92f),centre,383*factor,2.17f);
            PlaceBroodLamp(r.rim,centre+direction*new Vector3(-.72f,.28f,-.43f),centre,688*factor,2.1f);
        }
    }
}
