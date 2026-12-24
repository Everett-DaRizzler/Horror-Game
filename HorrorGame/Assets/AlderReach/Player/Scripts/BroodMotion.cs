using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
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
        void FollowBrood(Vector3 feet,Quaternion direction,float age,float advance)
        {
            var actor=brood[beast];
            float step=Vector3.Distance(oldFoot,feet);
            oldFoot=feet;attackDistance+=step;
            float speed=Min(7,step/Max(.008f,Time.deltaTime));
            float breath=Sin(age*3.14f+.71f*beast);
            float lean=Ease(.59f,1,advance);
            float call=Ease(.07f,.9f,age)*(1-Ease(1.3f,2.24f,age));
            // Rafter is carried by its toes and drops into the low-water gait.
            float hang=beast==2?1-Ease(.88f,1.68f,age):0;
            float pitch=beast==2?11*Sin(PI*hang):0;
            float settle=beast==2?-.1f*Exp(-Pow((age-1.71f)/.113f,2)):0;
            float leanOver=hang*(179+4*Sin(age*3));
            animal.SetPositionAndRotation(feet+Vector3.up*(hang*(4.06f+.085f*breath)+settle),
                direction*Quaternion.Euler(pitch,0,leanOver));
            float sway=beast==0?-13:beast==1?11:-6;
            float bend=beast==0?.43f+.16f*call:beast==1?.12f:.07f;
            float turn=Sin(3.49f*age+.61f*beast)*4;
            actor.variant=beast==2?(hang>.26f?0:2):beast==0?3:0;
            actor.Pose(age,attackDistance,speed,0,turn,bend,lean);
            var local=Quaternion.Inverse(animal.rotation)*actor.head.rotation;
            var attention=Quaternion.Euler(beast==2&&hang<.26f?-8:9,turn,sway*(1-lean));
            actor.head.rotation=animal.rotation*Quaternion.Slerp(local,attention,.54f);
            actor.jaw.localRotation=Quaternion.Euler((beast==1?3:1)+2*breath+6*call+lean*21,2*breath,beast-1);
            if(hang>.26f){
                float grip=Ease(.28f,.9f,hang);
                for(int side=-1;side<=1;side+=2){
                    var limb=side<0?actor.left:actor.right;
                    limb.arm.rotation=Quaternion.Slerp(limb.arm.rotation,animal.rotation*Quaternion.Euler(6*side,0,side*13),grip);
                    limb.elbow.rotation=Quaternion.Slerp(limb.elbow.rotation,animal.rotation*Quaternion.Euler(-8,0,side*9),grip);
                }
            }
            // Aim two narrow sources. Their cones end within one body length.
            Vector3 face=FacePoint(actor);
            Vector3 centre=Vector3.Lerp(face,actor.chest.position,.44f);
            float factor=1-.32f*advance;
            PlaceBroodLamp(organ,centre+direction*new Vector3(.47f,.28f,.92f),centre,383*factor,2.17f);
            PlaceBroodLamp(rim,centre+direction*new Vector3(-.72f,.28f,-.43f),centre,688*factor,2.1f);
        }
        // This contact actor is camera-local presentation. Its movement never
        // alters the physical pursuit or a different participant's viewpoint.
        void BroodCloseup(int kind,Vector3 faceCentre,Quaternion facing,float scale,float time,float bite)
        {
            if(!portrait||kind<0||kind>=startle.Length||!startle[kind])return;
            scale=Clamp(scale,.12f,2);bite=Clamp01(bite);
            var actor=startle[kind];
            if(impression!=actor){
                if(impression)impression.gameObject.SetActive(false);
                impression=actor;actor.gameObject.SetActive(true);
                portrait.gameObject.SetActive(true);
            }
            var root=actor.transform;
            float twitch=Sin(time*27+kind);
            root.localScale=Vector3.one*scale;
            root.SetPositionAndRotation(faceCentre-facing*new Vector3(0,1.73f,.9f)*scale,facing);
            actor.Pose(time,0,0,0,twitch*4,.34f,bite*.74f);
            actor.head.rotation=facing*Quaternion.Euler(-3+6*bite+1.72f*twitch,2*Sin(17*time),
                (kind==0?-1:1)*(3+2.4f*Sin(time*12)));
            actor.jaw.localRotation=Quaternion.Euler(3+29*bite+3*twitch,3*twitch,(kind-1)*4*bite);
            root.position+=faceCentre-FacePoint(actor);
            // Let cropped fingers graze the frame without crossing the eye line.
            for(int sign=-1;sign<=1;sign+=2){
                var arm=sign<0?actor.left:actor.right;
                arm.arm.rotation=facing*Quaternion.Euler(-51-26*bite,0,sign*19);
                arm.elbow.rotation=facing*Quaternion.Euler(-116-11*bite,-4*sign,-sign*6);
            }
            Vector3 key=faceCentre+facing*new Vector3(.229f,.208f,.424f)*scale;
            Vector3 edge=faceCentre+facing*new Vector3(-.341f,.076f,-.092f)*scale;
            float intensity=scale*scale*(1+.34f*Exp(-Pow((time-.125f)/.07f,2)));
            PlaceBroodLamp(portraitKey,key,faceCentre,80*intensity,.91f*scale);
            PlaceBroodLamp(portraitEdge,edge,faceCentre,77*intensity,.73f*scale);
        }
        void HideBroodCloseup()
        {
            if(impression)impression.gameObject.SetActive(false);
            if(portrait&&portrait.gameObject.activeSelf)portrait.gameObject.SetActive(false);
            impression=null;
        }
    }
}
