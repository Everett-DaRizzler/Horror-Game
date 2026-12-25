using UnityEngine;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        AudioClip heel,arc;
        void PrepareEcho(){
            if(!heel)heel=Resources.Load<AudioClip>("Creation/Heel");
            if(!arc)arc=Resources.Load<AudioClip>("Creation/Arc");
        }
        void HearCatch(){
            if(!eye.enabled||!walker.Incapacitated||heardDeath==walker.Deaths)return;
            heardDeath=walker.Deaths;
            if(walker.HitAge>=.82f)return;
            Sound(0);
            Scream(call,walker.Attacker);
        }
        void Scream(AudioSource source,int kind){
            if(!source)return;
            source.clip=kind==0&&heel?heel:kind==1&&arc?arc:banks[8];
            source.pitch=kind==0?.79f:kind==1?.69f:.96f;
            source.volume=kind==2?.87f:.71f;
            source.Play();
        }
        void HearWitness(Vector3 feet,int kind){
            if(!beds||(feet-eye.transform.position).sqrMagnitude>34*34)return;
            // Anchor a single cry to the strike site, never to the fleeing body.
            var emitter=Node(below,"Brood / witnessed catch",Vector3.zero);
            emitter.position=feet+Vector3.up;
            var voice=emitter.gameObject.AddComponent<AudioSource>();
            voice.playOnAwake=false;voice.spatialBlend=1;voice.dopplerLevel=0;
            voice.minDistance=3;voice.maxDistance=34;voice.rolloffMode=AudioRolloffMode.Linear;
            Scream(voice,kind);
            Destroy(emitter.gameObject,voice.clip.length/voice.pitch+.1f);
        }
        void EndEcho(){
            Threatened=false;beast=-1;
            if(colony!=null){
                foreach(var r in colony)if(r.rig)r.rig.transform.parent.gameObject.SetActive(false);
                colony=null;
            }
        }
    }
}
