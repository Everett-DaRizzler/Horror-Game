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
        AudioSource playback;
        AudioClip rescue,intake,tape;
        public void PlayMill(){
            if(!playback||!tape||story.Ending)return;
            playback.Stop();playback.clip=tape;
            playback.volume=.96f*scoreLevel;playback.time=0;playback.Play();
        }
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
            playback=Source("Search party / receiver",true);
            playback.priority=24;
            rescue=Resources.Load<AudioClip>("Imitation/Recovery");
            intake=Resources.Load<AudioClip>("Imitation/Pump");
            tape=Resources.Load<AudioClip>("Imitation/Mill");
            PrepareWatch();
            PrepareSignal();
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
            if(playback)playback.Stop();
            foreach(var v in voices)if(v)v.Stop();
            foreach(var b in beds)if(b){b.Stop();b.volume=0;}
            Actions=lead=serial=facing=EndCues=0;
            focus=lastFoot=0;lastSound=aftershock=lastSight=nextAllowed=-60;previous=Away;stopped=false;
            // A single DSP instant also aligns these stems on slow machines.
            double start=AudioSettings.dspTime+.23;
            int offset=FloorToInt(Repeat(story.Clock+.23f,music[0].length)*music[0].frequency);
            offset=Min(offset,music[0].samples-1);
            StartWatch(start,offset);
            StartSignal(start,offset);
            for(int j=0;j<3;j++){
                beds[j].timeSamples=offset;beds[j].PlayScheduled(start);
            }
        }
        void OnDisable(){
            SilenceRound();
        }
        void SilenceRound(){
            StopWatch();StopSignal();
            foreach(var v in voices)if(v)v.Stop();
            foreach(var b in beds)if(b)b.Stop();
            if(playback)playback.Stop();
            round=-1;
        }
        float Near(float min,float max,float value)=>1-InverseLerp(min,max,value);
        void LateUpdate(){
            if(!story||!view.enabled)return;
            if(!game.Local){
                if(round!=-1)SilenceRound();
                return;
            }
            if(round!=story.Round)ResetScore();
            float t=story.Clock,dt=Min(.15f,Time.deltaTime);
            var frame=director.Current;
            var actor=game.Local;
            float incoming=actor.voice?InverseLerp(.01f,.18f,actor.voice.PartnerLevel):0;
            float activity=actor.Speaking?1:incoming;
            conversation=Lerp(conversation,activity,1-Exp(-dt*(activity>conversation?17f:2.7f)));
            if(story.Ending){
                float elapsed=t-story.EndingAt;
                if(elapsed>=0)Close(elapsed);
            }else if(!game.Surveying&&!actor.Incapacitated)World(t,frame);
            else if(actor.Incapacitated)lastSound=Max(lastSound,frame.sounded);
            float read=game.PausedForReading?.66f:1;
            bool down=actor.Incapacitated;
            // Recovery includes the killer and the victim's own death count.
            // The shared pose can already be chasing somebody else on receipt.
            if(down&&actor.Deaths!=heardDeaths&&!story.Ending){
                heardDeaths=actor.Deaths;
                if(actor.HitAge<.85f)Death(t);
            }
            fallen=down;
            float duck=(1-.53f*conversation)*(down?.06f:1);
            float distance=Vector3.Distance(frame.feet,transform.position);
            Heart(t,dt,actor,frame,distance);
            // Silence is part of the arrangement. Establish the motif late,
            // leave gaps in the drone, and only score a pursuit within earshot.
            float drift=SmoothStep(0,1,InverseLerp(.24f,.72f,PerlinNoise(t*.031f,17.32f)));
            float rise=SmoothStep(0,1,InverseLerp(9,29,t));
            float shock=Near(.1f,4.8f,t-aftershock);
            float local=frame.Visible?Near(12,37,distance):0;
            // When either player holds the watcher in sight its running score
            // should stop too. Let the unresolved pulse carry the held pose.
            float danger=director.InPursuit&&!frame.frozen?local:0;
            focus=Lerp(focus,danger,1-Exp(-dt*(frame.frozen?6f:danger>focus?2.12f:.69f)));
            float pulse=Max(Near(1.2f,9,t-lastSight)*.72f,focus);
            float energy=director.Pressure;
            float calm=Clamp01(1-.87f*shock);
            float river=(.122f+.183f*drift)*rise*(1-.67f*focus)*calm;
            float carbon=(.096f+.186f*energy)*Max(pulse,drift)*rise*(.5f+.5f*energy)*calm;
            float chase=.47f*focus*calm;
            float gain=read*duck*scoreLevel*(game.Surveying?.33f:1);
            if(story.Ending)gain=0;
            float follow=1-Exp(-dt*(story.Ending||down||frame.frozen?8:shock>.6f||activity>.4f?7:danger>.1f?3.2f:.94f));
            Mix=Vector3.Lerp(Mix,new Vector3(river,carbon,chase)*gain,follow);
            Arrange(t,dt,gain,local,frame);
            if(story.Ending&&t-story.EndingAt>8&&!stopped){
                for(int i=0;i<3;i++)beds[i].Stop();
                StopWatch();StopSignal();stopped=true;
            }
            // Position the tails in the valley even while walking.
            for(int j=0;j<voices.Length;j++)
                if(voices[j].isPlaying)voices[j].transform.position=origins[j];
        }
        // Six 21-bar movements run in step at 70 BPM. The shorter hunt ostinato
        // is seven bars, so it also returns to the downbeat at each handoff.
        readonly AudioSource[] underscoring=new AudioSource[3];
        readonly AudioSource[] accents=new AudioSource[3];
        readonly AudioClip[] calls=new AudioClip[4];
        AudioClip pursuit,surprise,contact,loss,safetyGlass;
        int accent;
        float lastAccent,lastLoss,lastCall,hunting,conversation;
        bool fallen;

        AudioClip Track(string title){
            var clip=Resources.Load<AudioClip>("LastWatch/"+title);
            if(!clip)Debug.LogError("Missing Last Watch sound: "+title,this);
            return clip;
        }
        void PrepareWatch(){
            string[] loops={"Window Salt","The Wheelhouse","Quarry"};
            for(int j=0;j<loops.Length;j++){
                var s=underscoring[j]=Source("Last Watch / "+loops[j],true);
                s.clip=Track(loops[j]);s.loop=true;s.reverbZoneMix=0;
            }
            for(int j=0;j<accents.Length;j++){
                var s=accents[j]=Source("Last Watch / accent "+j,true);
                s.reverbZoneMix=0;s.priority=55;
            }
            calls[0]=Track("Rasp");calls[1]=Track("China");calls[2]=Track("Scuttle");calls[3]=Track("Backspin");
            pursuit=Track("Downstroke");surprise=Track("Threshold");contact=Track("Snare");
            loss=Track("Curtain");safetyGlass=Track("Safety Glass");
        }
        void StopWatch(){
            foreach(var s in underscoring)if(s){s.Stop();s.volume=0;}
            foreach(var s in accents)if(s)s.Stop();
        }
        void StartWatch(double start,int offset){
            StopWatch();
            accent=0;lastAccent=lastLoss=lastCall=-60f;fallen=false;
            Mix=Vector3.zero;hunting=conversation=0;
            foreach(var s in underscoring){
                if(!s||!s.clip)continue;
                s.timeSamples=offset%s.clip.samples;
                s.PlayScheduled(start);
            }
        }
        public float HeartLevel {get;private set;}
        public float HeartBpm {get;private set;}
        public int Heartbeats {get;private set;}
        public int KillHits {get;private set;}
        public bool HeartTargeted {get;private set;}
        public string CurrentTheme {get;private set;}

        readonly AudioSource[] pieces=new AudioSource[3];
        readonly AudioClip[] valves=new AudioClip[3], strikes=new AudioClip[4];
        readonly AudioSource[] pulseSources=new AudioSource[2];
        readonly AudioSource[] sequence=new AudioSource[6];
        AudioSource strike;
        float heartPhase;
        int heardDeaths;
        AudioClip SignalClip(string title){
            var clip=Resources.Load<AudioClip>("RedSignal/"+title);
            if(!clip)Debug.LogWarning("Missing Red Signal audio "+title,this);
            return clip;
        }
        void PrepareSignal(){
            string[] names={"Half of a Bell","Under the Sluice","Ledger of Ice"};
            for(int j=0;j<3;j++){
                var s=pieces[j]=Source("Red Signal / "+names[j],true);
                s.clip=SignalClip(names[j]);s.loop=true;s.reverbZoneMix=0;
                valves[j]=SignalClip("Valve "+(j+1));
            }
            for(int j=0;j<2;j++){
                var s=pulseSources[j]=Source("Red Signal / pulse "+j,true);
                s.priority=44;s.reverbZoneMix=0;
            }
            strike=Source("Red Signal / catch",true);
            strike.priority=21;strike.reverbZoneMix=0;
            string[] impact={"Bite","Glaze","Maw","Friction"};
            for(int j=0;j<4;j++)strikes[j]=SignalClip(impact[j]);
        }
        void StopSignal(){
            foreach(var s in pieces)if(s){s.volume=0;s.Stop();}
            foreach(var s in pulseSources)if(s){s.volume=0;s.Stop();}
            if(strike)strike.Stop();
            HeartTargeted=false;
            HeartLevel=HeartBpm=heartPhase=0;
        }
        void StartSignal(double start,int offset){
            StopSignal();
            Heartbeats=heardDeaths=KillHits=0;
            for(int i=0;i<3;i++){
                var s=pieces[i];
                var original=i==0?beds[0]:underscoring[i-1];
                sequence[i*2]=s&&s.clip?s:beds[0];
                sequence[i*2+1]=original&&original.clip?original:beds[0];
                if(!s||!s.clip)continue;
                s.timeSamples=offset%s.clip.samples;
                s.PlayScheduled(start);
            }
        }
        void Heart(float t,float dt,ReachPlayer actor,EncounterFrame f,float distance){
            bool wanted=!story.Ending&&!game.Surveying&&!fallen&&f.Visible&&
                (director.Threatens(actor)||f.Targets(actor)&&f.move!=Withdraw);
            float closeness=Near(1.6f,31,distance);
            closeness=SmoothStep(0,1,closeness);
            float intensity=director.InPursuit&&!f.frozen?1f:.74f;
            float level=wanted?Lerp(.047f,.169f,closeness)*intensity*scoreLevel*(1-.36f*conversation):0;
            if(wanted&&!HeartTargeted){
                heartPhase=1;
                HeartLevel=level*.54f;
            }
            HeartTargeted=wanted;
            HeartLevel=Lerp(HeartLevel,level,1-Exp(-dt*(wanted?6f:20f)));
            if(HeartLevel<.0002f)HeartLevel=0;
            HeartBpm=wanted?Lerp(69,128,closeness*intensity):0;
            if(fallen||story.Ending)HeartLevel=0;
            foreach(var s in pulseSources)if(s)s.volume=HeartLevel;
            if(!wanted)return;
            // Integrate against local frame time. A late join or a long stall
            // must never play a burst of historical beats.
            heartPhase+=dt*HeartBpm/60;
            if(heartPhase<1)return;
            heartPhase-=1;
            var clip=valves[Heartbeats%3];
            var src=pulseSources[Heartbeats%2];
            if(!src||!clip)return;
            src.clip=clip;src.pitch=.965f+.075f*closeness+.021f*Sin(Heartbeats*2.793f);
            src.Play();Heartbeats++;
        }
        // Equal-power crossfade over the last two and a half bars of each movement.
        void Arrange(float t,float dt,float gain,float local,EncounterFrame f){
            float cycle=Repeat(t,72*sequence.Length);
            int section=Min(sequence.Length-1,FloorToInt(cycle/72f));
            float blend=SmoothStep(0,1,InverseLerp(72f-60f/7f,72f,cycle-section*72f))*PI*.5f;
            float a=Max(0,Cos(blend)),b=Max(0,Sin(blend));
            var current=sequence[section];var next=sequence[(section+1)%sequence.Length];
            CurrentTheme=(a>=b?current:next).clip.name;
            foreach(var s in sequence)if(s)s.volume=0;
            current.volume=Mix.x*(current==next?1:a);
            if(current!=next)next.volume=Mix.x*b;
            beds[1].volume=Mix.y*(.49f+.51f*(current==beds[0]?a:next==beds[0]?b:0));
            beds[2].volume=Mix.z;
            // Bring out a close, irregular pulse while the shape is listening
            // or tracking. Fade back under the running strings or a shock.
            float attention=f.frozen?.58f:f.move switch{
                Shadow=>1f,Search=>1f,Still=>.76f,Cross=>.63f,Rush=>.31f,_=>0};
            float hunt=director.Stage>=2&&f.Visible?attention*local:0;
            float depth=director.Stage==3?.31f:.235f;
            float target=hunt*gain*depth*(1-Near(.06f,1.97f,t-aftershock));
            float rate=story.Ending||fallen?9f:target>hunting?1.76f:.85f;
            hunting=Lerp(hunting,target,1-Exp(-dt*rate));
            underscoring[2].volume=hunting;
        }
        void Accent(AudioClip clip,float level){
            if(!clip||level<=.001f)return;
            var src=accents[accent++%accents.Length];
            src.Stop();src.clip=clip;src.volume=level*scoreLevel*(1-.3f*conversation);
            src.Play();Actions++;
        }
        void Signature(float t,EncounterFrame f,float distance,float level){
            if(t-lastCall<2.4f||distance>47)return;
            lastCall=t;
            var at=f.feet+Vector3.up*(f.variant==2?.58f:1.66f);
            Emit(calls[f.variant%calls.Length],at,level,0,34);
        }
        void Death(float t){
            if(t-lastLoss<1.65f)return;
            lastLoss=aftershock=t;
            Mix=Vector3.zero;hunting=0;
            foreach(var s in accents)if(s)s.volume*=.06f;
            foreach(var s in voices)if(s)s.volume*=.09f;
            var clip=strikes[game.Local.Attacker%strikes.Length];
            if(!clip)clip=loss;
            if(!strike||!clip)return;
            strike.Stop();
            strike.clip=clip;
            strike.volume=.96f*scoreLevel;
            strike.Play();
            KillHits++;Actions++;
        }
        void Hit(float t,EncounterFrame f){
            float d=Vector3.Distance(f.soundAt,transform.position);
            switch(f.sound){
                case Echo.DoorShock:
                    Accent(surprise,.61f*Near(3,12,d));
                    Signature(t,f,d,.56f);
                    if(d<10){aftershock=t;lastAccent=t;}
                    break;
                case Echo.Window:
                    Emit(safetyGlass,f.soundAt,.74f,1,38);
                    Signature(t,f,d,.49f);
                    if(d<7){aftershock=t;lastAccent=t;}
                    break;
                case Echo.Death:
                    if(!game.Local.Incapacitated&&d<27)Emit(loss,f.soundAt,.47f,1,24);
                    break;
                case Echo.Clutch:
                    Speak((int)Echo.Clutch,f.soundAt,.41f);
                    if(d<8.5f){
                        Accent(contact,(t-lastAccent<.46f?.22f:.47f)*Near(2,8.5f,d));
                        aftershock=t;lastAccent=t;
                    }
                    break;
                default:
                    float volume=f.sound switch{Echo.Bracken=>.44f,Echo.Reeds=>.47f,
                        Echo.Glass=>.64f,Echo.Exhale=>.45f,Echo.Bough=>.53f,_=>.49f};
                    Speak((int)f.sound,f.soundAt,volume*1.12f,f.sound is Echo.Glass or Echo.Lock?1:0);
                    break;
            }
        }
        readonly Vector3[] origins=new Vector3[12];
        void World(float t,EncounterFrame f){
            if(f.sound!=Echo.Quiet&&f.sounded>lastSound){
                lastSound=f.sounded;
                if(t-lastSound<1.23f)Hit(t,f);
            }
            if(!f.Visible){previous=Away;return;}
            if(serial!=f.serial){
                serial=f.serial;lastFoot=director.Step;previous=Away;nextAllowed=t+.13f;
            }
            if(f.frozen){lastFoot=director.Step;previous=f.move;return;}
            float distance=Vector3.Distance(f.feet,transform.position);
            if(distance<49){
                if(f.move==Rush&&previous!=Rush){
                    // The motion transition survives even if an ambush cue
                    // and the start of pursuit share a network snapshot.
                    if(t-lastAccent>.72f)Accent(pursuit,.47f*Near(8,31,distance));
                    Signature(t,f,distance,.67f);
                }else if(director.Stage>=2&&((f.move==Shadow&&previous!=Shadow)||
                         (f.move==Search&&previous!=Search)||(f.move==Still&&previous!=Still))){
                    Signature(t,f,distance,.49f);
                }
                // Long pursuits need recurring direction cues, including when
                // the opening rush started too far away to be audible.
                if(f.move==Rush&&t-lastCall>5.2f+2.8f*Repeat(f.serial*.34f+lastCall*.27f,1))
                    Signature(t,f,distance,.58f);
                if(f.move==Withdraw&&previous!=Withdraw)Speak(Rustle,f.feet+Vector3.up,.41f);
                if(f.move==Search&&previous!=Search&&serial%3==0)Speak(Call,f.feet+Vector3.up*2,.49f);
                if(f.move is Rush or Reach || f.move==Still&&distance<18)lastSight=t;
                int half=director.Step<.5f?0:1;
                if(f.pace>.59f&&t>nextAllowed&&half!=(lastFoot<.5f?0:1)){
                    float weight=InverseLerp(.55f,5.9f,f.pace);
                    var point=f.feet+Quaternion.Euler(0,f.heading,0)*new Vector3(half==0?-.176f:.176f,.16f,.22f);
                    Speak(FirstStep+facing++%3,point,Lerp(.36f,.62f,weight));
                    nextAllowed=t+.128f;
                }
            }
            lastFoot=director.Step;previous=f.move;
        }
        void Close(float elapsed){
            bool radio=story.Progress.Ending==3;
            if((EndCues&1)==0){
                EndCues|=1;
                foreach(var v in voices)if(v)v.Stop();
                StopWatch();StopSignal();playback.Stop();
                if(story.Progress.Ending==1){
                    if(elapsed<1.25f)Speak((int)Echo.Crossing,story.sites[(int)Leaf.ShelterSignal].Aim,.71f,1);
                }else{
                    var clip=radio?rescue:intake;
                    if(clip&&elapsed<clip.length-.04f){
                        playback.clip=clip;playback.volume=.88f*scoreLevel;playback.time=elapsed;
                        playback.Play();
                    }
                }
            }
            // The sprint ends in silence, including for a guest joining after the cut.
            if(radio)return;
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
            if(index>=foley.Length)return;
            Emit(foley[index],at,volume,pitch,index==(int)Echo.Crossing?133:18);
        }
        void Emit(AudioClip clip,Vector3 at,float volume,float pitch,float spread){
            float d=Vector3.Distance(at,transform.position);
            if(d>72||!clip)return;
            int n=lead++%voices.Length;
            var src=voices[n];src.Stop();src.clip=clip;
            bool closed=d>1.25f&&!StalkerPath.Clear(transform.position,at);
            src.transform.position=origins[n]=at;
            src.pitch=pitch>0?pitch:.94f+.113f*Repeat(lead*.382f,1);
            src.spread=spread;
            // Extend the audible near field of footsteps and calls only. Leave
            // the ending mechanisms at their original scale.
            bool creature=!story.Ending&&spread<100;
            src.minDistance=creature?5.75f:3.25f;
            src.priority=creature?66:93;
            src.reverbZoneMix=sound?Lerp(.44f,.84f,sound.Enclosure):.52f;
            filter[n].cutoffFrequency=closed?(creature?1840:1240):Lerp(16400,3510,InverseLerp(2,creature?47:36,d));
            src.volume=volume*worldLevel*Near(48,72,d)*(closed?(creature?.69f:.52f):1)*(1-.38f*conversation);
            src.Play();Actions++;
        }
    }
}
