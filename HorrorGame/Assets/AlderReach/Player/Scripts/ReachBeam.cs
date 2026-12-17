using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class ReachPlayer
    {
        Light spill;
        Vector3 axis;
        HDAdditionalLightData mainCone;
        bool glassGlare,originalSpecular;
        void AimBeam(float dt){
            if(!spill){
                // A low-power pool behind the bezel suggests bounce from the
                // sleeve and wet ground. The main cone still casts the shadows.
                var socket=new GameObject("Sleeve / reflected spill");
                socket.transform.SetParent(beam.transform,false);
                socket.transform.localPosition=new Vector3(0,.06f,.018f);
                spill=socket.AddComponent<Light>();spill.type=LightType.Point;
                var info=socket.AddComponent<HDAdditionalLightData>();
                info.affectSpecular=false;
                spill.lightUnit=LightUnit.Lumen;spill.color=new Color(1,.829f,.608f);
                spill.range=2.37f;spill.shadows=LightShadows.None;
                spill.intensity=31;
                beam.spotAngle=59;beam.innerSpotAngle=14;beam.range=44;
                beam.intensity=2760;
                beam.color=new Color(1,.91f,.786f);
            }
            bool soften=game.inquiry.Progress.Ending==2&&game.inquiry.Clock-game.inquiry.EndingAt<7.3f;
            if(soften!=glassGlare){
                glassGlare=soften;
                if(!mainCone){
                    mainCone=beam.GetComponent<HDAdditionalLightData>();
                    originalSpecular=mainCone&&mainCone.affectSpecular;
                }
                // The wet sash would mirror a white disc over the two fine trails.
                if(mainCone)mainCone.affectSpecular=originalSpecular&&!soften;
            }
            spill.enabled=beam.enabled;
            if(!beam.enabled){axis=Vector3.zero;return;}
            // Converge the handheld light on the paper or wall being inspected.
            // The transform of the hand still supplies small gait and lean motion.
            var gaze=Quaternion.Euler(Pitch,Yaw,0)*Vector3.forward;
            var eye=transform.TransformPoint(0,1.692f+body.bob,.124f);
            float range=10f;
            if(Physics.Raycast(eye,gaze,out var hit,range,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                range=Clamp(hit.distance,.86f,10f);
            float focus=InverseLerp(1.1f,9.6f,range);
            beam.spotAngle=MoveTowards(beam.spotAngle,Lerp(62,37,focus),97*dt);
            beam.intensity=Lerp(2130,3980,focus);
            var direction=(eye+gaze*range-beam.transform.position).normalized;
            float present=1-Exp(-24*dt);
            axis=axis==Vector3.zero?direction:Vector3.Slerp(axis,direction,present);
            beam.transform.rotation=Quaternion.LookRotation(Vector3.Slerp(axis,body.torch.forward,.1f));
            spill.intensity=Lerp(53,16,InverseLerp(.97f,6,range));
        }
    }
}