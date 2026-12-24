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
        float beamFocus, paperGain=1;
        HDAdditionalLightData mainCone;
        bool glassGlare,originalSpecular;
        void AimBeam(float dt){
            if(!spill){
                // A soft diffuse return approximates the light bouncing off the
                // first surface. Never attach the bright point to the fingers.
                var socket=new GameObject("Flashlight / diffuse return");
                socket.transform.SetParent(beam.transform,false);
                socket.transform.localPosition=Vector3.forward;
                spill=socket.AddComponent<Light>();spill.type=LightType.Point;
                var info=socket.AddComponent<HDAdditionalLightData>();
                info.affectSpecular=false;
                spill.shapeRadius=.33f;
                info.volumetricDimmer=0;
                spill.lightUnit=LightUnit.Candela;spill.color=new Color(1,.875f,.728f);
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
            bool below=game&&game.passage&&game.passage.UndergroundView;
            if(below)game.passage.MeterBrood(eye,gaze,ref range,ref faceGain);
            float target=InverseLerp(1.28f,9.6f,range);
            float response=target<beamFocus?32f:7f;
            beamFocus=axis==Vector3.zero?target:Lerp(beamFocus,target,1-Exp(-response*dt));
            // HDRP uses full cone angles in degrees and spot intensity in candela.
            beam.spotAngle=Lerp(106,88,beamFocus);
            beam.innerSpotAngle=Lerp(31,38,beamFocus);
            float closePower=Lerp(860,1570,InverseLerp(.86f,1.28f,range));
            beam.intensity=Lerp(closePower,27000,beamFocus*Lerp(.62f,1,beamFocus));
            // A page lies closer than the floor below it. Its sheet is visual
            // geometry, so the physical ray alone tends to bleach its print.
            float paper=0;
            if(!below&&game.inquiry&&range<3.8f){
                foreach(var item in game.inquiry.sites){
                    if(!item.anchor)continue;
                    var offset=item.Aim-eye;
                    float along=Vector3.Dot(offset,gaze);
                    if(along<.08f||along>Min(range+.16f,2.8f))continue;
                    float near=1-SmoothStep(0,1,InverseLerp(1.63f,2.76f,along));
                    float radial=(offset-along*gaze).sqrMagnitude;
                    float spread=Max(.067f,along*along*.056f);
                    float direct=1-SmoothStep(0,1,InverseLerp(.015f,spread,radial));
                    paper=Max(paper,near*direct);
                }
            }
            float responseTime=paperGain>1-.68f*paper?24f:6f;
            paperGain=Lerp(paperGain,1-.68f*paper,1-Exp(-responseTime*dt));
            beam.intensity*=faceGain*paperGain;
            // Keep the bounce on this side of the wall, even when the lens is
            // nearly touching it. Clamp changes so a thin branch cannot flare up.
            float surface=hit.collider?hit.distance:range;
            float throwDist=Min(surface*.55f,Lerp(.53f,1.03f,beamFocus));
            var origin=beam.transform.position;
            spill.transform.position=Vector3.Lerp(origin,eye+gaze*throwDist,.82f);
            spill.range=Lerp(1.85f,4.2f,beamFocus);
            spill.intensity=Lerp(28,143,beamFocus)*Sqrt(faceGain*paperGain)
                *Lerp(.14f,1,InverseLerp(.17f,.97f,surface));
            if(below){
                // More spill in the vault, without washing out a near face or a ledger.
                float stone=SmoothStep(0,1,InverseLerp(1.45f,5.2f,surface))*Min(1,faceGain);
                beam.intensity*=Lerp(1.12f,2.52f,stone);
                beam.spotAngle+=10*stone; beam.innerSpotAngle+=6*stone;
                spill.range+=2.6f*stone; spill.intensity*=Lerp(1.32f,5.4f,stone);
            }
            if(Seated){
                // At the side window the bezel sits centimetres from the glass.
                beam.intensity=Min(beam.intensity,breach?16:Lerp(112,5600,beamFocus));
                spill.intensity=Min(spill.intensity,breach?1.5f:9);
            }
            var direction=(eye+gaze*range-beam.transform.position).normalized;
            float present=1-Exp(-24*dt);
            axis=axis==Vector3.zero?direction:Vector3.Slerp(axis,direction,present);
            beam.transform.rotation=Quaternion.LookRotation(Vector3.Slerp(axis,body.torch.forward,.1f));
        }
    }
}
