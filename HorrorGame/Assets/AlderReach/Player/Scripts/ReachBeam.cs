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
        float beamFocus;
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
                info.volumetricDimmer=0;
                spill.lightUnit=LightUnit.Candela;spill.color=new Color(1,.829f,.608f);
                spill.range=4.8f;spill.shadows=LightShadows.None;
                beam.lightUnit=LightUnit.Candela;beam.range=64;
                mainCone=beam.GetComponent<HDAdditionalLightData>();
                originalSpecular=mainCone&&mainCone.affectSpecular;
                // Keep the rain visible without making the air brighter than the trail.
                if(mainCone)mainCone.volumetricDimmer=.053f;
                beam.color=new Color(1,.91f,.786f);
            }
            var threat=game.presence;
            bool breach=Seated&&threat&&threat.Current.breach>0&&
                (threat.Current.seatEye-transform.position).sqrMagnitude<5;
            bool soften=Seated||game.inquiry.Progress.Ending==2&&game.inquiry.Clock-game.inquiry.EndingAt<7.3f;
            if(soften!=glassGlare){
                glassGlare=soften;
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
            // The creature is skinned without a rigid head collider. Don't
            // meter the far wall through its face during a close encounter.
            float faceGain=1;
            if(threat&&threat.Current.Visible){
                var f=threat.Current;
                var delta=f.feet+Vector3.up*(f.variant==2?.9f:f.confined?1.5f:2.32f)-eye;
                float metres=delta.magnitude;
                if(metres<4.2f&&Vector3.Dot(delta.normalized,gaze)>.71f){
                    range=Min(range,metres);
                    faceGain=Lerp(.23f,1,SmoothStep(0,1,InverseLerp(1.8f,4.2f,metres)));
                }
            }
            // Open up at arm's length. Reduce output quickly on paper and ease
            // back up when a branch or a door frame moves out of the beam.
            float target=InverseLerp(1.28f,9.6f,range);
            float response=target<beamFocus?32f:7f;
            beamFocus=axis==Vector3.zero?target:Lerp(beamFocus,target,1-Exp(-response*dt));
            // HDRP uses full cone angles in degrees and spot intensity in candela.
            beam.spotAngle=Lerp(106,88,beamFocus);
            beam.innerSpotAngle=Lerp(31,38,beamFocus);
            float closePower=Lerp(860,1570,InverseLerp(.86f,1.28f,range));
            beam.intensity=Lerp(closePower,27000,beamFocus*Lerp(.62f,1,beamFocus));
            beam.intensity*=faceGain;
            spill.intensity=Lerp(128,370,beamFocus)*Sqrt(faceGain);
            if(Seated){
                // At the side window the bezel sits centimetres from the glass.
                beam.intensity=Min(beam.intensity,breach?16:Lerp(112,5600,beamFocus));
                spill.intensity=breach?3:23;
            }
            var direction=(eye+gaze*range-beam.transform.position).normalized;
            float present=1-Exp(-24*dt);
            axis=axis==Vector3.zero?direction:Vector3.Slerp(axis,direction,present);
            beam.transform.rotation=Quaternion.LookRotation(Vector3.Slerp(axis,body.torch.forward,.1f));
        }
    }
}
