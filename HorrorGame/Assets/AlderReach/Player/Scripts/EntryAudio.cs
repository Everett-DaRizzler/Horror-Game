using System;
using UnityEngine;

namespace Alder
{
    // Installed on the listening camera. World actions come from accepted
    // changes, except for locally testing a lock. No gameplay state lives here.
    public sealed class EntryAudio : MonoBehaviour
    {
        // Earlier scenes still supply these seven references without the bank.
        public AudioClip woodOpen,woodShut,steelOpen,steelShut,locked,snap,cabin;
        public enum Cue
        {
            OakOpen,OakReturn,OakShut,SteelOpen,SteelReturn,SteelShut,
            MarketOpen,MarketReturn,MarketShut,Glaze,Locked,CarLocked,
            SwitchOn,SwitchOff,DeadSwitch,Sit,Leave,Cabin,Paper,Slide,Key,Dial,Count
        }
        public const int Takes=3;
        [HideInInspector] public AudioClip[] sounds=Array.Empty<AudioClip>();
        [HideInInspector] public AudioClip[] torch=Array.Empty<AudioClip>();
        [Range(0,1)] public float hardwareLevel=.73f, handlingLevel=.58f;
        const int WorldVoices=6, PrivateVoices=2, Settle=WorldVoices+PrivateVoices;
        readonly AudioSource[] voices=new AudioSource[Settle+1];
        readonly AudioLowPassFilter[] filters=new AudioLowPassFilter[WorldVoices];
        readonly int[] last=new int[(int)Cue.Count];
        readonly System.Random random=new System.Random();
        int nextWorld,nextPrivate;

        // Before the instanced walker first indexes its gear sounds. Keep the
        // original prefab, 3D partner occlusion and local kit sources intact.
        public void FitTorch(PlayerFoley foley)
        {
            if(!foley || foley.clips==null || torch==null || torch.Length!=4)return;
            for(int i=0;i<foley.clips.Length;i++)
            {
                if(!foley.clips[i])continue;
                int n=foley.clips[i].name switch {
                    "on_01"=>0,"on_02"=>1,"off_01"=>2,"off_02"=>3,_=>-1
                };
                if(n>=0 && torch[n])foley.clips[i]=torch[n];
            }
        }

        AudioClip Pick(Cue cue)
        {
            int first=(int)cue*Takes;
            if(sounds!=null && first+Takes<=sounds.Length)
            {
                int previous=last[(int)cue]-1;
                int index=random.Next(previous<0?Takes:Takes-1);
                if(previous>=0 && index>=previous)index++;
                last[(int)cue]=index+1;
                if(sounds[first+index])return sounds[first+index];
            }
            return cue switch
            {
                Cue.OakOpen or Cue.MarketOpen=>woodOpen,
                Cue.OakShut or Cue.MarketShut=>woodShut,
                Cue.SteelOpen=>steelOpen,Cue.SteelShut=>steelShut,
                Cue.SwitchOn or Cue.SwitchOff or Cue.DeadSwitch=>snap,
                Cue.Locked or Cue.CarLocked=>locked,
                Cue.Sit or Cue.Leave=>cabin,
                _=>null
            };
        }

        AudioSource Voice(int slot)
        {
            if(voices[slot])return voices[slot];
            var source=new GameObject("Hardware  /  "+(slot+1)).AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.loop=false;
            source.dopplerLevel=0;
            source.priority=108;
            source.spatialBlend=slot<WorldVoices?1:0;
            source.reverbZoneMix=slot<WorldVoices?.73f:.08f;
            if(slot<WorldVoices)
            {
                source.minDistance=1.55f;
                source.maxDistance=20;
                source.rolloffMode=AudioRolloffMode.Logarithmic;
                var filter=source.gameObject.AddComponent<AudioLowPassFilter>();
                filter.lowpassResonanceQ=1;
                filter.enabled=false;
                filters[slot]=filter;
            }
            return voices[slot]=source;
        }

        float Range(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());

        void Emit(Cue cue,Vector3 at,float gain)
        {
            Vector3 ray=at-transform.position;
            float d=ray.magnitude;
            if(d>=20)return;
            var clip=Pick(cue);
            if(!clip)return;
            int slot=nextWorld;
            nextWorld=(slot+1)%WorldVoices;
            var source=Voice(slot);
            // One obstruction query on distant triggers only. Stay clear of the
            // listener's body and the leaf or panel at the far end of the ray.
            bool behind=d>3 && Physics.Raycast(transform.position,ray/d,d-.47f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            var filter=filters[slot];
            filter.enabled=behind || d>6;
            if(filter.enabled)filter.cutoffFrequency=behind?1790:Mathf.Lerp(13800,4300,d/20);
            source.transform.position=at;
            source.clip=clip;
            source.spread=Mathf.Lerp(69,14,Mathf.InverseLerp(1,5,d));
            float edge=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(14,20,d));
            source.volume=hardwareLevel*gain*edge*(behind?.48f:1)*Range(.94f,1);
            source.pitch=Range(.982f,1.019f);
            source.Play();
        }

        void Handle(Cue cue,float gain)
        {
            var clip=Pick(cue);
            if(!clip)return;
            var source=Voice(WorldVoices+nextPrivate);
            nextPrivate=(nextPrivate+1)%PrivateVoices;
            source.clip=clip;
            source.volume=handlingLevel*gain*Range(.92f,1);
            source.pitch=Range(.977f,1.02f);
            source.Play();
        }

        public void Interact(AccessPoint point,bool denied)
        {
            var at=point.Centre;
            if(point.kind==AccessPoint.Kind.Lamp)
            {
                Emit(point.fault?Cue.DeadSwitch:point.On?Cue.SwitchOn:Cue.SwitchOff,at,.77f);
                return;
            }
            if(denied)
            {
                bool car=point.kind==AccessPoint.Kind.Car;
                if(car)
                {
                    int side=point.transform.InverseTransformPoint(transform.position).x<0?-1:1;
                    at=point.transform.TransformPoint(.85f*side,.9f,.08f);
                }
                Emit(car?Cue.CarLocked:Cue.Locked,at,.71f);
                return;
            }
            bool steel=point.finish==1;
            if(point.On)Emit(steel?Cue.SteelOpen:Cue.OakOpen,at,.91f);
            else
            {
                Emit(steel?Cue.SteelReturn:Cue.OakReturn,at,.62f);
                point.closingSound=this;
            }
        }

        // The return stroke has no impact. Only actual arrival at the frame
        // triggers the stop, so reversing or blocking a leaf cannot slam it.
        public void Shut(AccessPoint point)
        {
            Emit(point.finish==1?Cue.SteelShut:Cue.OakShut,point.Centre,.83f);
            if(point.finish==2)Emit(Cue.Glaze,point.Centre,.48f);
        }

        public void Market(Transform hinge,bool open)=>
            Emit(open?Cue.MarketOpen:Cue.MarketReturn,hinge.TransformPoint(0,1.08f,-.515f),open?.88f:.57f);
        public void MarketShut(Transform hinge)=>
            Emit(Cue.MarketShut,hinge.TransformPoint(0,1.08f,-.515f),.84f);

        public void Ride(AccessPoint car,int side,bool boarding,bool local)
        {
            if(!car)return;
            Emit(boarding?Cue.Sit:Cue.Leave,car.transform.TransformPoint(side*.82f,.93f,.04f),.83f);
            if(!local)return;
            if(voices[Settle])voices[Settle].Stop();
            if(!boarding)return;
            var clip=Pick(Cue.Cabin);
            if(!clip)return;
            var source=Voice(Settle);
            source.clip=clip;
            source.panStereo=side*.24f;
            source.volume=hardwareLevel*.19f;
            source.pitch=Range(.96f,1.046f);
            source.PlayDelayed(Range(1.39f,2.33f));
        }

        public void Paper()=>Handle(Cue.Paper,.52f);
        public void Dial()=>Handle(Cue.Dial,.58f);
        public void Slide(Vector3 at)=>Emit(Cue.Slide,at,.69f);
        public void Key(Vector3 at)=>Emit(Cue.Key,at,.68f);

        void OnDestroy()
        {
            foreach(var v in voices)if(v)Destroy(v.gameObject);
        }
    }
}
