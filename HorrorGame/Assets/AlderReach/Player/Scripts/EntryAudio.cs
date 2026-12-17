using UnityEngine;

namespace Alder
{
    // Local positional playback. Only a completed close makes the door slam.
    public sealed class EntryAudio : MonoBehaviour
    {
        public AudioClip woodOpen,woodShut,steelOpen,steelShut,locked,snap,cabin;
        readonly AudioSource[] voices=new AudioSource[5];
        int cursor;
        public void Play(AudioClip clip,Vector3 at,float level=.75f)
        {
            if(!clip || (at-transform.position).sqrMagnitude>400)return;
            int next=cursor++%voices.Length;
            if(!voices[next])
            {
                var voice=new GameObject("Hardware  /  "+(next+1)).AddComponent<AudioSource>();
                voice.playOnAwake=false;voice.spatialBlend=1;voice.minDistance=1.55f;voice.maxDistance=20;
                voice.dopplerLevel=0;voice.rolloffMode=AudioRolloffMode.Logarithmic;
                voices[next]=voice;
            }
            var source=voices[next];
            source.transform.position=at;source.clip=clip;source.volume=level;
            source.pitch=Random.Range(.94f,1.055f);source.Play();
        }
        void OnDestroy()
        {
            foreach(var v in voices)if(v)Destroy(v.gameObject);
        }
    }
}