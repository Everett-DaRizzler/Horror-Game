using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Bearing;

namespace Alder
{
    [DefaultExecutionOrder(940),RequireComponent(typeof(NightPresence))]
    public sealed class NightScore:MonoBehaviour
    {
        [Tooltip("Three phase-aligned loops, then the freely decaying coda")]
        public AudioClip[] music;
        public AudioClip[] foley;
        [Range(0,1)] public float scoreLevel=.84f,worldLevel=.94f;
        public Vector3 Mix {get;private set;}
        public int Actions{get;private set;}
        public int EndCues{get;private set;}
        public bool Streaming=>beds[0]&&beds[0].isPlaying;
        public int PhaseError{
            get{
                if(!Streaming)return 0;
                int error=0;
                for(int j=1;j<=2;j++){
                    int d=Abs(beds[j].timeSamples-beds[0].timeSamples);
                    error=Max(error,Min(d,music[0].samples-d));
                }
                return error;
            }
        }
        readonly AudioSource[] beds=new AudioSource[4];
        readonly AudioSource[] voices=new AudioSource[12];
        readonly AudioLowPassFilter[] filter=new AudioLowPassFilter[12];
        public const int FirstStep=10;
        const int Rustle=13,Call=14;
        NightPresence director;
        NightShift story;
        AlderGame game;
        Camera view;
        Soundscape sound;
        float lastSound,aftershock,lastFoot,focus,lastSight,nextAllowed;
        int lead,round=-1,serial,facing;
        Bearing previous;
        bool stopped;
        AudioSource Source(string label,bool local){
            var go=new GameObject(label);go.transform.SetParent(transform,false);
            var s=go.AddComponent<AudioSource>();
            s.playOnAwake=false;s.dopplerLevel=0;s.spatialBlend=local?0:1;
            s.volume=0;s.priority=local?74:93;
            s.bypassReverbZones=local;
            if(!local){
                s.rolloffMode=AudioRolloffMode.Logarithmic;
                s.minDistance=3.25f;s.maxDistance=80;
            }
            return s;
        }
        void Start(){
            game=GetComponent<AlderGame>();view=GetComponent<Camera>();
            if(!view.enabled)return;
            director=GetComponent<NightPresence>();story=GetComponent<NightShift>();sound=GetComponent<Soundscape>();
            for(int j=0;j<4;j++){
                var s=beds[j]=Source("Two Suns / "+music[j].name,true);
                s.clip=music[j];s.loop=j!=3;s.reverbZoneMix=0;
            }
            for(int j=0;j<voices.Length;j++){
                var s=voices[j]=Source("Distant sound / "+j,false);
                filter[j]=s.gameObject.AddComponent<AudioLowPassFilter>();
            }
        }
        void ResetScore(){
            round=story.Round;
            foreach(var v in voices)if(v)v.Stop();
            foreach(var b in beds)if(b){b.Stop();b.volume=0;}
            Actions=lead=serial=facing=EndCues=0;
            focus=lastFoot=0;lastSound=aftershock=lastSight=nextAllowed=-60;previous=Away;stopped=false;
            // A single DSP instant also aligns these stems on slow machines.
            double start=AudioSettings.dspTime+.23;
            int offset=FloorToInt(Repeat(story.Clock+.23f,music[0].length)*music[0].frequency);
            offset=Min(offset,music[0].samples-1);
            for(int j=0;j<3;j++){
                beds[j].timeSamples=offset;beds[j].PlayScheduled(start);
            }
        }
        void OnDisable(){
            foreach(var v in voices)if(v)v.Stop();
            foreach(var b in beds)if(b)b.Stop();
            round=-1;
        }
        float Near(float min,float max,float value)=>1-InverseLerp(min,max,value);
        void LateUpdate(){
            if(!story||!game.Local||!view.enabled)return;
            if(round!=story.Round)ResetScore();
            float t=story.Clock,dt=Min(.15f,Time.deltaTime);
            var frame=director.Current;
            if(story.Ending){
                float elapsed=t-story.EndingAt;
                if(elapsed>=0)Close(elapsed);
            }else if(!game.Surveying)World(t,frame);
            float read=game.PausedForReading?.66f:1;
            float duck=game.Local.Speaking?.47f:1;
            float distance=Vector3.Distance(frame.feet,transform.position);
            // Silence is part of the arrangement. Establish the motif late,
            // leave gaps in the drone, and only score a pursuit within earshot.
            float drift=SmoothStep(0,1,InverseLerp(.24f,.72f,PerlinNoise(t*.031f,17.32f)));
            float rise=SmoothStep(0,1,InverseLerp(9,29,t));
            float shock=Near(.1f,4.8f,t-aftershock);
            float local=frame.Visible?Near(12,37,distance):0;
            float danger=director.InPursuit?local:0;
            focus=Lerp(focus,danger,1-Exp(-dt*(danger>focus?2.12f:.69f)));
            float pulse=Max(Near(1.2f,9,t-lastSight)*.72f,focus);
            float energy=director.Pressure;
            float calm=Clamp01(1-.87f*shock);
            float river=(.122f+.183f*drift)*rise*(1-.67f*focus)*calm;
            float carbon=(.096f+.186f*energy)*Max(pulse,drift)*rise*(.5f+.5f*energy)*calm;
            float chase=.42f*focus*calm;
            float gain=read*duck*scoreLevel*(game.Surveying?.33f:1);
            if(story.Ending)gain=0;
            float follow=1-Exp(-dt*(story.Ending?6:shock>.6f?7:.94f));
            Mix=Vector3.Lerp(Mix,new Vector3(river,carbon,chase)*gain,follow);
            beds[0].volume=Mix.x;beds[1].volume=Mix.y;beds[2].volume=Mix.z;
            if(story.Ending&&t-story.EndingAt>8&&!stopped){
                for(int i=0;i<3;i++)beds[i].Stop();stopped=true;
            }
            // Position the tails in the valley even while walking.
            for(int j=0;j<voices.Length;j++)
                if(voices[j].isPlaying)voices[j].transform.position=origins[j];
        }
        readonly Vector3[] origins=new Vector3[12];
        void World(float t,EncounterFrame f){
            if(f.sound!=Echo.Quiet&&f.sounded>lastSound){
                lastSound=f.sounded;
                if(t-lastSound<1.23f){
                    float volume=f.sound switch{Echo.Clutch=>.47f,Echo.Bracken=>.44f,Echo.Reeds=>.47f,
                        Echo.Glass=>.64f,Echo.Exhale=>.45f,Echo.Bough=>.53f,_=>.49f};
                    bool hit=f.sound==Echo.Clutch;
                    Speak((int)f.sound,f.soundAt,volume,f.sound is Echo.Glass or Echo.Lock?1:0);
                    if(hit&&(f.soundAt-transform.position).sqrMagnitude<72)aftershock=t;
                }
            }
            if(!f.Visible){previous=Away;return;}
            if(serial!=f.serial){
                serial=f.serial;lastFoot=director.Step;previous=Away;nextAllowed=t+.13f;
            }
            float distance=Vector3.Distance(f.feet,transform.position);
            if(distance<36){
                if(f.move==Withdraw&&previous!=Withdraw)Speak(Rustle,f.feet+Vector3.up,.32f);
                if(f.move==Search&&previous!=Search&&serial%3==0)Speak(Call,f.feet+Vector3.up*2,.37f);
                if(f.move is Rush or Reach || f.move==Still&&distance<18)lastSight=t;
                int half=director.Step<.5f?0:1;
                if(f.pace>.59f&&t>nextAllowed&&half!=(lastFoot<.5f?0:1)){
                    float weight=InverseLerp(.55f,5.9f,f.pace);
                    var point=f.feet+Quaternion.Euler(0,f.heading,0)*new Vector3(half==0?-.176f:.176f,.16f,.22f);
                    Speak(FirstStep+facing++%3,point,Lerp(.26f,.5f,weight));
                    nextAllowed=t+.128f;
                }
            }
            lastFoot=director.Step;previous=f.move;
        }
        void Close(float elapsed){
            bool pickup=story.Progress.Ending==1;
            Vector3 at=story.sites[(int)(pickup?Leaf.ShelterSignal:Leaf.TallySlot)].Aim;
            if((EndCues&1)==0){
                EndCues|=1;
                if(elapsed<1.25f)Speak((int)(pickup?Echo.Crossing:Echo.Lock),at,pickup?.71f:.65f,1);
            }
            if(!pickup&&elapsed>=1.32f&&(EndCues&2)==0){
                EndCues|=2;
                if(elapsed<2.3f)Speak((int)Echo.Glass,GetComponent<DarkHours>().lastService.window,.64f,1);
            }
            if(elapsed>=5.21f&&(EndCues&4)==0){
                EndCues|=4;
                float age=elapsed-5.21f;
                if(age<music[3].length-.25f){
                    beds[3].volume=.56f*scoreLevel;
                    beds[3].time=age;beds[3].Play();
                }
            }
        }
        void Speak(int index,Vector3 at,float volume,float pitch=0){
            var ray=at-transform.position;
            float d=ray.magnitude;
            if(d>72||index>=foley.Length||!foley[index])return;
            int n=lead++%voices.Length;
            var src=voices[n];src.Stop();src.clip=foley[index];
            bool closed=d>1.25f&&!StalkerPath.Clear(transform.position,at);
            src.transform.position=origins[n]=at;
            src.pitch=pitch>0?pitch:.94f+.113f*Repeat(lead*.382f,1);
            src.spread=index==(int)Echo.Crossing?133:18;
            src.reverbZoneMix=sound?Lerp(.44f,.84f,sound.Enclosure):.52f;
            filter[n].cutoffFrequency=closed?1240:Lerp(16400,3510,InverseLerp(2,36,d));
            src.volume=volume*worldLevel*Near(48,72,d)*(closed?.52f:1)*(game.Local.Speaking?.62f:1);
            src.Play();Actions++;
        }
    }
}