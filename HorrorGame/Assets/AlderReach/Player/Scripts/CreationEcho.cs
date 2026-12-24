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
            if(walker.HitAge<.82f)Sound(0);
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
