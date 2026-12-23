using System;
using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.Mathf;

namespace Alder
{
    /// <summary>Listener-relative storm with world-space water and impact sources.
    /// The observer is the existing gameplay/survey camera. No additional listener.</summary>
    [DisallowMultipleComponent]
    public sealed class Soundscape : MonoBehaviour
    {
        [Serializable]
        public sealed class Course
        {
            public RiverFlow flow;
            public AudioClip rush;
            [Tooltip("Local channel cross sections, upstream to downstream. X, water height, left Z, right Z.")]
            public Vector4[] banks;
            public float reach, depth, tune = 1;
            [NonSerialized] internal Layer body, crests;
            [NonSerialized] internal Vector3 nearPoint, jetPoint;
            [NonSerialized] internal float nearGain, jetGain;
        }

        public AlderWeather weather;
        public Camera observer;
        public AlderGame game;
        public AudioMixerGroup environment;
        public AudioClip rainfall, boughs, roof, breakers;
        public AudioClip[] drops, wading;
        public Course[] courses;

        [Header("Mix at full storm")]
        [Range(0,1)] public float rainLevel = .144f;
        [Range(0,1)] public float windLevel = .102f;
        [Range(0,1)] public float roofLevel = .148f;
        [Range(0,1)] public float flowLevel = .279f;
        [Range(0,1)] public float foamLevel = .148f;
        [Range(0,1)] public float dripLevel = .235f;
        [Range(0,1)] public float wadeLevel = .555f;
        [Range(0,1)] public float cabinLevel = .258f;
        [Range(0,1)] public float sashLevel = .214f;
        public LayerMask solidLayers = Physics.DefaultRaycastLayers;

        public float Shelter { get; private set; }
        public float Enclosure { get; private set; }
        public int SplashCount { get; private set; }
        public int PanelCount { get; private set; }
        public int DripCount { get; private set; }
        public float RainGain => rain != null ? rain.source.volume : 0;
        public float RoofGain => patter != null ? patter.source.volume : 0;
        public float RiverGain { get; private set; }
        public RiverFlow NearestWater { get; private set; }
        public int ActiveLoops { get; private set; }

        // Inaudible loops stop completely. On approach, rejoin at the scene clock phase
        // under a short fade. No source construction or sample decoding in the hot path.
        internal sealed class Layer
        {
            public AudioSource source;
            readonly AudioLowPassFilter filter;
            readonly float offset;
            public Layer(AudioSource output, AudioClip clip, float start, float pitch)
            {
                offset = start;
                source = output;
                filter = output.gameObject.AddComponent<AudioLowPassFilter>();
                filter.lowpassResonanceQ = 1;
                filter.cutoffFrequency = 15500;
                filter.enabled = false;
                source.clip = clip;
                source.loop = true;
                source.pitch = pitch;
            }

            public int Mix(float level, float brightness, float follow, Vector3 location = default)
            {
                var clip = source.clip;
                if (!clip) return 0;
                if (level < .00014f && source.volume < .00045f)
                {
                    if (source.isPlaying) source.Stop();
                    source.volume = 0;
                    return 0;
                }
                if (source.spatialBlend > 0)
                {
                    var t = source.transform;
                    bool skip = !source.isPlaying || (t.position - location).sqrMagnitude > 900;
                    t.position = skip ? location : Vector3.Lerp(t.position, location, follow);
                }
                float cutoff = Lerp(720f, 15800f, brightness * brightness);
                if (cutoff < 14950f)
                {
                    if (!filter.enabled) filter.enabled = true;
                    filter.cutoffFrequency = cutoff;
                }
                else if (filter.enabled) filter.enabled = false;
                if (!source.isPlaying)
                {
                    double at = Time.timeAsDouble * source.pitch * clip.frequency + offset * clip.samples;
                    source.timeSamples = (int)(at % Max(1, clip.samples));
                    source.Play();
                }
                source.volume = Lerp(source.volume, level, follow);
                return 1;
            }

            public void Stop()
            {
                if (!source) return;
                source.Stop();
                source.volume = 0;
            }
        }

        // A single spatial voice accents the existing broad roof layer.
        // The shared encounter state is read, never advanced, from audio.
        sealed class PanelRain
        {
            readonly AudioSource source;
            readonly AudioClip[] roof = Load("Cabin"), glass = Load("Sash");
            readonly Soundscape mix;
            Vector3 centre, lateral, span, strike;
            float level, gain;
            int lastRoof = -1, lastGlass = -1, previous = -1, playing = -1, id = -1;
            bool cabin;

            static AudioClip[] Load(string key)
            {
                var clips = new AudioClip[5];
                for (int i=0; i<clips.Length; i++)
                    clips[i] = Resources.Load<AudioClip>("DownpourAudio/Panel/"+key+"_0"+(i+1));
                return clips;
            }

            public PanelRain(Soundscape parent)
            {
                mix = parent;
                source = mix.Make("Cover  /  close rainfall",.91f,68,190);
            }

            public void Stop()
            {
                if (source) source.Stop();
                previous = playing = id = -1;
                level = 0;
            }

            public void Probe(Vector3 eye)
            {
                level = 0;
                id = -1;
                var game = mix.game;
                if (!game || game.Surveying || !game.Local) return;
                var walker = game.Local;
                var world = game.presence;
                cabin = walker.Seated;
                if (cabin)
                {
                    var car = walker.Car;
                    var body = car.transform;
                    id = car.index;
                    centre = body.TransformPoint(0, car.seatHeight+.31f, -.11f);
                    lateral = body.right*.56f;
                    span = body.forward*.63f;
                    level = mix.cabinLevel;
                    mix.targetCover = 1;
                    // A breach opens the air on the seat side first. A broken
                    // opposite pane also admits weather, with the roof intact.
                    mix.targetRoom = world && world.SideOpen(car,walker.Side) ? .26f :
                        world && world.SideOpen(car,-walker.Side) ? .57f : 1;
                    return;
                }
                var feet = walker.transform.position;
                var house = world ? world.HouseAt(feet) : null;
                var sash = house?.sash;
                if (sash == null || !sash.wall || house.Room(feet)!=0) return;
                centre = sash.At(1.63f,0);
                float near = 1-SmoothStep(0,1,InverseLerp(.86f,4.3f,Vector3.Distance(eye,centre)));
                if (near < .01f) return;
                if (!sash.wall.enabled || (world.Current.panes & sash.bit)!=0)
                {
                    mix.targetRoom *= 1-.75f*near;
                    mix.targetCover *= 1-.29f*near;
                    return;
                }
                id = house.front.index;
                lateral = house.root.right*(sash.half-.16f);
                span = Vector3.up*.42f;
                level = mix.sashLevel*near;
            }

            // Use the stable entry index and scene clock so two listeners hear
            // the same showers. Room changes cannot trigger an extra downbeat.
            static float Grain(uint x)
            {
                unchecked
                {
                    x ^= x >> 16; x *= 0x7feb352du; x ^= x >> 15;
                    x *= 0x846ca68bu; x ^= x >> 16;
                    return (x >> 8)*(1f/16777216f);
                }
            }

            public void Tick(float wet, float dt)
            {
                bool busy = source.isPlaying;
                if (busy)
                {
                    source.transform.position = strike;
                    float desired = playing == id ? level * gain * wet * mix.duck : 0;
                    source.volume = Lerp(source.volume, desired, 1-Exp(-dt*19));
                }

                if (id < 0 || wet*level < .001f || mix.duck < .09f) return;
                var story = mix.game.inquiry;
                if (story && story.IsFinale) return;
                float time = story ? story.Clock : Time.time;
                const float cell = 1.028f;
                int slot = FloorToInt(time/cell);
                uint seed = unchecked((uint)(slot*131 + id*1759 + 173));
                if (slot == previous || time-slot*cell < .08f+.155f*Grain(seed)) return;
                previous = slot;
                if (busy || Grain(seed+1) > (cabin ? .81f : .58f)*wet) return;
                var bank = cabin ? roof : glass;
                int index = FloorToInt(Grain(seed+2)*bank.Length);
                if (index == (cabin ? lastRoof : lastGlass)) index = (index+1)%bank.Length;
                var clip = bank[index];
                if (!clip) return;
                if (cabin) lastRoof = index; else lastGlass = index;
                playing = id;
                strike = centre + lateral*(2*Grain(seed+3)-1) + span*(2*Grain(seed+4)-1);
                source.transform.position = strike;
                source.pitch = Lerp(.923f,1.076f,Grain(seed+5));
                gain = Lerp(.71f,1.16f,Grain(seed+6));
                source.volume = level * gain * wet * mix.duck;
                source.clip = clip;
                source.Play();
                mix.PanelCount++;
            }
        }

        Layer rain, wind, patter;
        PanelRain panels;
        readonly AudioSource[] foot = new AudioSource[AlderGame.PlayerLimit];
        readonly AudioSource[] leak = new AudioSource[2];
        int nextFoot, nextLeak, lastWade = -1, lastDrip = -1;
        float probeTimer, targetCover, targetRoom, ceiling, dropTimer, duck = 1;
        bool doubled;
        // Hot reload drops the managed Layer objects, so rebuild their voices too.
        [NonSerialized] bool prepared;
        Transform voices;
        Vector3 previousEye;
        uint noise = 721933;
        float Dice()
        {
            noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
            return (noise >> 8) * (1f / 16777216f);
        }
        float Between(float a,float b) => Lerp(a,b,Dice());

        AudioSource Make(string label, float spatial, float spread, int priority, bool worldLoop = false)
        {
            var node = new GameObject(label);
            node.transform.SetParent(voices,false);
            var s = node.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.volume = 0;
            s.dopplerLevel = 0;
            s.outputAudioMixerGroup = environment;
            s.spatialBlend = spatial;
            s.spread = spread;
            s.priority = priority;
            s.reverbZoneMix = spatial > 0 ? .52f : .15f;
            s.minDistance = 1.6f;
            s.maxDistance = worldLoop ? 127 : 27;
            // Water distance is measured to the entire ribbon, not the panned point.
            if (worldLoop)
            {
                s.rolloffMode = AudioRolloffMode.Custom;
                s.SetCustomCurve(AudioSourceCurveType.CustomRolloff,AnimationCurve.Linear(0,1,1,1));
            }
            else s.rolloffMode = AudioRolloffMode.Logarithmic;
            return s;
        }

        void OnEnable()
        {
            if (!Application.isPlaying) return;
            if (!prepared)
            {
                if (voices) Destroy(voices.gameObject);
                voices = new GameObject("Weather audio").transform;
                voices.SetParent(transform,false);
                rain = new Layer(Make("Rain  /  needles and wet pavement",0,0,153), rainfall,.18f,1f);
                wind = new Layer(Make("Gusts  /  upper boughs",0,0,175), boughs,.66f,1f);
                patter = new Layer(Make("Cover  /  roof skin",0,0,161), roof,.49f,1f);
                for (int i = 0; i < foot.Length; i++) foot[i] = Make("Contact  /  shoes " + (i+1),.91f,40,115);
                for (int i = 0; i < leak.Length; i++) leak[i] = Make("Cover  /  drip " + (i+1),.8f,35,180);
                panels = new PanelRain(this);
                if (courses == null) courses = Array.Empty<Course>();
                foreach (var c in courses)
                {
                    if (!c.flow) continue;
                    string label = c.flow.name;
                    c.body = new Layer(Make(label + "  /  current",.85f,120,157,true),c.rush,Dice(),1);
                    c.crests = new Layer(Make(label + "  /  broken water",.97f,61,168,true),breakers,Dice(),c.tune);
                }
                prepared = true;
            }
            foreach (var c in courses) if (c.flow) c.flow.FootSplash += FootSplash;
            probeTimer = 0;
            dropTimer = Between(2.1f,5.6f);
            previousEye = Vector3.one * 1e5f;
        }

        void OnDisable()
        {
            if (!prepared) return;
            rain.Stop(); wind.Stop(); patter.Stop();
            panels.Stop();
            foreach (var c in courses)
            {
                if (c.flow) c.flow.FootSplash -= FootSplash;
                c.body?.Stop();
                c.crests?.Stop();
            }
            foreach (var s in foot) if (s) s.Stop();
            foreach (var s in leak) if (s) s.Stop();
        }

        AudioClip Pick(AudioClip[] clips, ref int last)
        {
            int n = clips.Length;
            int index = FloorToInt(Dice() * (last >= 0 && n > 1 ? n-1 : n));
            if (index >= last && last >= 0 && n > 1) index++;
            last = Min(index,n-1);
            return clips[last];
        }

        void FootSplash(Vector3 point, float strength)
        {
            if (!observer || wading == null || wading.Length == 0) return;
            float d = Vector3.Distance(point,observer.transform.position);
            if (d > 23f) return;
            var source = foot[nextFoot++ % foot.Length];
            source.transform.position = point + Vector3.up * .11f;
            source.spatialBlend = Lerp(.25f,1,InverseLerp(1.6f,3.4f,d));
            source.volume = Clamp01(wadeLevel * Lerp(.53f,1.28f,InverseLerp(.45f,1.5f,strength)) *
                (1-SmoothStep(0,1,InverseLerp(15,23,d))) * duck);
            source.pitch = Between(.972f,1.054f) * Lerp(1.08f,.91f,InverseLerp(.45f,1.5f,strength));
            source.clip = Pick(wading,ref lastWade);
            source.Play();
            SplashCount++;
        }

        void Drips(Vector3 eye, float wet, float dt)
        {
            if (wet * Shelter < .39f || drops == null || drops.Length == 0) return;
            dropTimer -= dt * wet;
            if (dropTimer > 0) return;
            float a = Dice()*2*PI, radius = Between(.78f,2.5f);
            var s = leak[nextLeak++ % leak.Length];
            s.transform.position = eye + new Vector3(Cos(a)*radius,Clamp(ceiling-.13f,.44f,3.6f),Sin(a)*radius);
            s.volume = dripLevel * Shelter * Between(.65f,1.17f) * duck;
            s.pitch = Between(.88f,1.14f);
            s.clip = Pick(drops,ref lastDrip);
            s.Play();
            DripCount++;
            doubled = !doubled && Dice() < .19f;
            dropTimer = doubled ? Between(.39f,.79f) : Between(3.9f,10.9f);
        }

        // A solid ceiling can shelter an open bus stop or bridge. Horizontal enclosure
        // distinguishes that case from a room, so crossing a doorway never mutes rain instantly.
        static readonly Vector3[] Cardinal = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        bool Ceiling(Vector3 p, out float distance)
        {
            if (Physics.Raycast(p,Vector3.up,out var hit,11f,solidLayers,QueryTriggerInteraction.Ignore) &&
                hit.normal.y < -.32f)
            {
                distance = hit.distance;
                return true;
            }
            // Thin shell meshes may have only an upward-facing roof.
            if (Physics.Raycast(p+Vector3.up*10.9f,Vector3.down,out hit,10.78f,solidLayers,QueryTriggerInteraction.Ignore)
                && hit.normal.y > .5f)
            {
                distance = 10.9f-hit.distance;
                return true;
            }
            distance = 0;
            return false;
        }

        void ProbeCover(Vector3 eye)
        {
            bool above = Ceiling(eye,out ceiling);
            int roofs = 0, walls = 0;
            foreach (var axis in Cardinal)
                if (Ceiling(eye + axis*.91f,out _)) roofs++;
            targetCover = (above ? .48f : 0) + .13f * roofs;
            if (targetCover > .2f)
            {
                foreach (var axis in Cardinal)
                    if (Physics.Raycast(eye,axis,9.7f,solidLayers,QueryTriggerInteraction.Ignore)) walls++;
            }
            targetRoom = targetCover * SmoothStep(0,1,InverseLerp(.85f,3.4f,walls));
        }

        static float Attenuation(float d, float near, float limit)
        {
            return (1-SmoothStep(0,1,InverseLerp(limit*.52f,limit,d))) / Sqrt(1+d*d/(near*near));
        }


        // Smoothly position one broad emitter on the nearest strip of the actual
        // water mesh and another among nearby spray lips. A bend or a long bridge
        // never has an audible jump between fixed loudspeakers.
        void ProbeWater(Course c, Vector3 eye)
        {
            c.nearGain = c.jetGain = 0;
            if (!c.flow || !c.flow.isActiveAndEnabled || c.banks == null || c.banks.Length == 0) return;
            var t = c.flow.transform;
            Vector3 p = t.InverseTransformPoint(eye);
            int lo = 0, hi = c.banks.Length;
            while (lo < hi)
            {
                int mid = (lo+hi)/2;
                if (c.banks[mid].x < p.x-c.reach) lo = mid+1; else hi = mid;
            }
            float scale = 0, closest = c.reach*c.reach;
            Vector3 sum = default;
            for (int i=lo; i<c.banks.Length; i++)
            {
                Vector4 r = c.banks[i];
                if (r.x > p.x+c.reach) break;
                Vector3 v = new Vector3(r.x,r.y,Clamp(p.z,r.z,r.w));
                float d2 = (v-p).sqrMagnitude;
                if (d2 >= c.reach*c.reach) continue;
                closest = Min(closest,d2);
                float k = 1f / (12f+d2);
                k *= k;
                sum += v*k;
                scale += k;
            }
            if (scale <= 0) return;
            Vector3 near = sum/scale;
            c.nearPoint = t.TransformPoint(near);
            c.nearGain = Attenuation(Sqrt(closest),c.depth,c.reach);
            float edgeReach = Min(34f,c.reach*.70f);
            if (closest >= edgeReach*edgeReach) return;
            var jets = c.flow.spindrift;
            lo=0;hi=jets == null ? 0 : jets.Length;
            while (lo<hi)
            {
                int mid=(lo+hi)/2;
                if (jets[mid].x < p.x-edgeReach) lo=mid+1; else hi=mid;
            }
            float nearestJet = edgeReach*edgeReach;
            scale=0;sum=default;
            if (jets != null)
            {
                for (int i=lo;i<jets.Length;i++)
                {
                    var jet = jets[i];
                    if (jet.x > p.x+edgeReach) break;
                    Vector3 v = new Vector3(jet.x,jet.y,jet.z);
                    float d2=(p-v).sqrMagnitude;
                    if (d2>=edgeReach*edgeReach) continue;
                    nearestJet = Min(nearestJet,d2);
                    float k = jet.w / (6f+d2);
                    k *= k;
                    sum += v*k;
                    scale += k;
                }
            }
            float loud = Attenuation(Sqrt(nearestJet),7.5f,edgeReach);
            float fringe = Attenuation(Sqrt(closest),8,edgeReach);
            Vector3 fallback = near + Vector3.right * 2.5f;
            Vector3 edge = scale > 0 ? Vector3.Lerp(fallback,sum/scale,Clamp01(loud*3.4f)) : fallback;
            c.jetPoint = t.TransformPoint(edge);
            c.jetGain = .24f*fringe + .76f*loud;
        }

        void LateUpdate()
        {
            if (!prepared) return;
            if (!observer) { observer = Camera.main; if (!observer) return; }
            float dt = Min(.15f,Time.deltaTime);
            if (dt <= 0) return;
            Vector3 eye = observer.transform.position;
            bool moved = (eye-previousEye).sqrMagnitude>225;
            if ((probeTimer-=dt)<=0 || moved)
            {
                previousEye=eye;
                probeTimer=.134f;
                ProbeCover(eye);
                panels.Probe(eye);
                NearestWater=null;
                float best=0;
                foreach (var c in courses)
                {
                    ProbeWater(c,eye);
                    if (c.nearGain>best) { best=c.nearGain; NearestWater=c.flow; }
                }
                if (moved) { Shelter=targetCover; Enclosure=targetRoom; }
            }
            var me = game ? game.Local : null;
            // Any audible teammate can lower the rain, including nearby speech.
            bool speaking = me && (me.Speaking || (me.voice && me.voice.PartnerLevel > .01f));
            float target = speaking ? .56f : me && me.Speed > .15f ? .91f : 1;
            if(game&&game.inquiry&&game.inquiry.IsFinale){
                var n=game.inquiry;
                target=n.Progress.Ending==3&&n.Clock-n.EndingAt>=18.75f?0:.23f;
            }
            duck = Lerp(duck,target,1-Exp(-dt*(target<duck ? 14 : 3)));
            float follow = 1-Exp(-dt*7.4f);
            Shelter=Lerp(Shelter,targetCover,follow);
            Enclosure=Lerp(Enclosure,targetRoom,follow);
            float wet = weather ? Clamp01(weather.Wetness) : 1;
            float breeze = PerlinNoise(Time.time*.066f+.61f,1.37f);
            float high = InverseLerp(16,171,eye.y);
            float windGain = windLevel*(.47f+.53f*wet)*(.81f+.38f*breeze)*(1+.20f*high);
            float opening = 1-Clamp01(.36f*Shelter+.64f*Enclosure);
            float airGain = (1-.33f*Shelter)*(1-.53f*Enclosure);
            float rainMix = rainLevel*wet*(.92f+.15f*breeze)*airGain*duck;
            int live = rain.Mix(rainMix,opening,follow);
            live += wind.Mix(windGain*airGain*duck,opening,follow);
            live += patter.Mix(roofLevel*wet*Shelter*(1-.17f*Enclosure)*duck,1-.51f*Enclosure,follow);
            RiverGain=0;
            foreach (var c in courses)
            {
                if (c.body==null) continue;
                float gain = (1-.61f*Enclosure)*duck;
                live += c.body.Mix(c.nearGain*flowLevel*gain,1-.92f*Enclosure,follow,c.nearPoint);
                live += c.crests.Mix(c.jetGain*foamLevel*gain,1-Enclosure,follow,c.jetPoint);
                RiverGain=Max(RiverGain,c.body.source.volume);
            }
            ActiveLoops=live;
            panels.Tick(wet,dt);
            if (!me || !me.Seated) Drips(eye,wet,dt);
        }
    }
}
