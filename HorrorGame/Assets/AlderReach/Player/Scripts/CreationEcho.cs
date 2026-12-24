using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        // A shared physical apparition in the passage. Only the host spends
        // a crossing. A new guest receives the mask, never a replay.
        static readonly int[] intrusions={1,-1,0,2,-1,1,2,-1,0,1};
        float inspectAfter,heardEcho;
        bool closeVisible;
        AudioSource snarl;
        AudioClip heel,arc;

        void PrepareEcho(){
            if(snarl||!eye.enabled)return;
            snarl=Node(transform,"Gallery / breath",Vector3.zero).gameObject.AddComponent<AudioSource>();
            snarl.playOnAwake=false;snarl.spatialBlend=1;snarl.dopplerLevel=0;
            snarl.minDistance=2.5f;snarl.maxDistance=30;snarl.rolloffMode=AudioRolloffMode.Linear;
            heel=Resources.Load<AudioClip>("Creation/Heel");
            arc=Resources.Load<AudioClip>("Creation/Arc");
        }
        void TriggerEcho(PassageState s){
            if(Now<inspectAfter||Now<recordUntil-7.75f||Attack.victim!=0||
                (s.witness!=0&&Now-s.echoTime<38))return;
            inspectAfter=Now+.072f;
            foreach(var actor in ReachPlayer.Walkers){
                if(!Candidate(actor)||!actor.Grounded||actor.Speed<.4f)continue;
                var feet=actor.transform.position;
                int z=cave.Zone(feet);
                int species=intrusions[z];
                if(species<0||(s.startled&(1<<z))!=0)continue;
                float at=cave.Progress(feet);
                // Stay clear of broken decking, yellow paint and puzzle desks.
                float variation=Repeat(s.entry*.071f+z*.618f,.032f);
                float front=(z==2||z==5||z==8?.235f:.718f)+variation;
                if(at<front||at>front+.062f)continue;
                var look=Quaternion.Euler(Clamp(actor.Pitch,-20,20),actor.Yaw,0)*Vector3.forward;
                var point=feet+Vector3.up*1.56f;
                if(Physics.Raycast(point,look,1.65f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                s.startled|=(ushort)(1<<z);s.echoSpecies=(byte)species;s.witness=Tag(actor);
                s.echoTime=Now+.11f;
                nextStir=Max(nextStir,Now+12);
                SetState(s);return;
            }
        }
        void Stinger(int k,Vector3 point){
            if(!snarl)return;
            snarl.transform.position=point;
            snarl.pitch=k==0?.91f:k==1?.84f:.74f;
            var clip=k==0?heel:k==1?arc:banks[8];
            if(clip)snarl.PlayOneShot(clip,k==2?.76f:.98f);
        }
        void PresentEcho(PassageState s){
            if(!eye.enabled||!cave)return;
            bool death=walker.Incapacitated;
            float age=death?walker.HitAge:Now-s.echoTime;
            int kind=death?Min(2,(int)walker.Attacker):s.echoSpecies;
            ReachPlayer subject=null;
            if(death){
                if(age<.82f)subject=walker;
            }else if(s.witness!=0&&age>=0&&age<1.09f){
                foreach(var actor in ReachPlayer.Walkers){
                    if(actor&&actor.InWorld(game)&&Tag(actor)==s.witness){subject=actor;break;}
                }
            }
            if(!subject){
                if(closeVisible){HideBroodCloseup();closeVisible=false;}
                return;
            }
            var look=subject==walker?eye.transform.rotation:Quaternion.Euler(subject.Pitch,subject.Yaw,0);
            var at=subject==walker?eye.transform.position:subject.transform.TransformPoint(0,1.68f,.124f);
            bool strike=death?heardDeath!=walker.Deaths:heardEcho!=s.echoTime;
            if(strike){
                if(death)heardDeath=walker.Deaths;else heardEcho=s.echoTime;
                Stinger(kind,at+look*Vector3.forward*.72f);
                if(death)Sound(0);
            }
            float lunge=Ease(0,death?.121f:.209f,age);
            float release=death?0:Ease(.48f,1.09f,age);
            float near=Max(eye.nearClipPlane+.155f,death?.313f:.41f);
            float reach=Lerp(2.05f,near,lunge)+release*1.35f;
            float side=(kind==1?-1:1)*(.51f*(1-lunge)+.55f*release)+.014f*Sin(age*31);
            float high=(kind==2?1.04f:-.47f)*(1-lunge)+(kind==2?1.73f:-1.65f)*release;
            var centre=at+look*new Vector3(side,high+.013f*Sin(age*38),reach);
            var aim=Quaternion.LookRotation(at-centre,look*Vector3.up);
            float roll=kind==2?176:kind==1?16:-21;
            BroodCloseup(kind,centre,aim*Quaternion.Euler(0,0,roll+5*Sin(19*age)),
                1,age,Clamp01(lunge*1.42f-release));
            closeVisible=true;
        }
        void EndEcho(){
            if(closeVisible)HideBroodCloseup();
            closeVisible=false;inspectAfter=heardEcho=0;
            if(snarl)snarl.Stop();
        }
    }
}
