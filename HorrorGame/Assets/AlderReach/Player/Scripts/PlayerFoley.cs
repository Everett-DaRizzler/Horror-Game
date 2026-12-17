using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Alder
{
    /// <summary>
    /// One instance per avatar. Contacts come from PlayerPose, never a separate walk timer.
    /// All sound is cosmetic. This component never reads player input or starts a microphone.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerFoley : MonoBehaviour
    {
        [Tooltip("Mono one-shots. Each file name ends in an underscore and take number.")]
        public AudioClip[] clips;
        [Tooltip("Optional bus for all five pooled sources. Unassigned uses the master bus.")]
        public AudioMixerGroup output;
        [Range(0, 1)] public float bootLevel = .76f;
        [Range(0, 1)] public float breathLevel = .63f;
        [Range(0, 1)] public float gearLevel = .62f;
        public LayerMask solids = Physics.DefaultRaycastLayers;

        const int Left = 0, Right = 1, Lung = 2, GearA = 3, GearB = 4;
        readonly AudioSource[] sources = new AudioSource[5];
        readonly AudioLowPassFilter[] filters = new AudioLowPassFilter[5];
        readonly float[] sourceLevels = new float[5];
        readonly Dictionary<string, List<AudioClip>> bank = new Dictionary<string, List<AudioClip>>(StringComparer.OrdinalIgnoreCase);
        readonly List<Material> materials = new List<Material>();
        readonly RaycastHit[] hits = new RaycastHit[12];
        readonly System.Random random = new System.Random(Guid.NewGuid().GetHashCode());

        // The valley combines whole buildings into one mesh collider. Remember the
        // triangle boundaries of the last two touched colliders, including road edges.
        sealed class ContactTable
        {
            public Collider owner;
            public readonly List<int> endings = new List<int>();
            public readonly List<string> surfaces = new List<string>();

            public void Read(Collider collider, List<Material> materials)
            {
                owner = collider;
                endings.Clear();
                surfaces.Clear();
                if (!collider.TryGetComponent<Renderer>(out var renderer))
                {
                    endings.Add(int.MaxValue);
                    surfaces.Add(Classify(collider.name));
                    return;
                }
                renderer.GetSharedMaterials(materials);
                var mesh = collider is MeshCollider mc ? mc.sharedMesh : null;
                int count = mesh ? Mathf.Min(mesh.subMeshCount, materials.Count) : Mathf.Min(1, materials.Count);
                int end = 0;
                for (int i = 0; i < count; i++)
                {
                    end += mesh ? (int)(mesh.GetIndexCount(i) / 3) : int.MaxValue;
                    endings.Add(end);
                    surfaces.Add(Classify(materials[i] ? materials[i].name : string.Empty));
                }
                materials.Clear();
            }

            public string Surface(int triangle)
            {
                for (int i = 0; i < endings.Count; ++i)
                    if (triangle < endings[i]) return surfaces[i];
                return "hard";
            }
        }

        readonly ContactTable[] contacts = { new ContactTable(), new ContactTable() };
        int replace;
        bool initialized, localMix, secondSlot;
        float exertionMix, pause, lastContact, obstruction, checkTimer, targetObstruction, footBlock;
        string lastSurface = "earth";

        static string Classify(string name)
        {
            var s = name.ToLowerInvariant();
            if (s.EndsWith(" / private") || s.StartsWith("river road / ") || s.Contains("wood") || s.Contains("plank") || s.Contains("timber")) return "boards";
            if (s.Contains("metal") || s.Contains("steel") || s.Contains("grate")) return "metal";
            if (s.Contains("gravel") || s.Contains("ballast") || s.Contains("shingle")) return "gravel";
            if (s.Contains("water") || s.Contains("puddle")) return "water";
            if (s.Contains("dirt") || s.Contains("grass") || s.Contains("soil") || s.Contains("leaf") ||
                s.Contains("earth") || s.Contains("bark") || s.Contains("moss")) return "earth";
            return "hard";
        }

        float Range(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

        void IndexClips()
        {
            bank.Clear();
            if (clips == null) return;
            foreach (var clip in clips)
            {
                if (!clip) continue;
                string key = clip.name;
                int i = key.LastIndexOf('_');
                if (i > 0) key = key.Substring(0, i);
                if (!bank.TryGetValue(key, out var takes)) bank[key] = takes = new List<AudioClip>();
                takes.Add(clip);
            }
        }

        void Initialize(bool local)
        {
            if (!initialized)
            {
                IndexClips();
                for (int i = 0; i < sources.Length; i++)
                {
                    var go = new GameObject(i == Left ? "Left boot" : i == Right ? "Right boot" :
                        i == Lung ? "Breath" : i == GearA ? "Kit A" : "Kit B");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = i < Lung ? new Vector3(i == Left ? -.112f : .112f, .12f, .035f) :
                        new Vector3(0, i == Lung ? 1.59f : 1.19f, .12f);
                    var source = sources[i] = go.AddComponent<AudioSource>();
                    source.outputAudioMixerGroup = output;
                    source.playOnAwake = false;
                    source.loop = false;
                    source.dopplerLevel = 0;
                    source.rolloffMode = AudioRolloffMode.Logarithmic;
                    source.minDistance = i == Lung ? .65f : 1.4f;
                    source.maxDistance = i == Lung ? 9 : 29;
                    source.spread = 25;
                    source.priority = i < Lung ? 104 : 117;
                    var filter = filters[i] = go.AddComponent<AudioLowPassFilter>();
                    filter.cutoffFrequency = 19000;
                    filter.lowpassResonanceQ = 1;
                    filter.enabled = false;
                }
                pause = Range(.08f, .58f);
                lastContact = 2f;
                initialized = true;
                localMix = !local;
            }
            if (localMix == local) return;
            localMix = local;
            targetObstruction = obstruction = checkTimer = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                sources[i].spatialBlend = local ? 0 : 1;
                sources[i].panStereo = !local ? 0 : i == Left ? -.09f : i == Right ? .09f : 0;
                sources[i].reverbZoneMix = local ? (i == Lung ? .06f : .27f) : .91f;
                filters[i].enabled = false;
                sources[i].volume = sourceLevels[i];
            }
        }

        string Probe(int foot)
        {
            Vector3 origin = transform.TransformPoint(foot == Left ? -.108f : .108f, .42f, .065f);
            int count = Physics.RaycastNonAlloc(origin, Vector3.down, hits, .92f, solids, QueryTriggerInteraction.Ignore);
            float distance = float.PositiveInfinity;
            int best = -1;
            for (int i = 0; i < count; ++i)
            {
                if (hits[i].distance >= distance || hits[i].normal.y < .38f ||
                    hits[i].collider is CharacterController || hits[i].collider.transform.IsChildOf(transform)) continue;
                distance = hits[i].distance;
                best = i;
            }
            if (best < 0) return lastSurface;
            var hit = hits[best];
            ContactTable table = null;
            for (int j = 0; j < contacts.Length; ++j)
                if (contacts[j].owner == hit.collider) { table = contacts[j]; break; }
            if (table == null)
            {
                table = contacts[replace];
                replace = 1 - replace;
                table.Read(hit.collider, materials);
            }
            return lastSurface = table.Surface(hit.triangleIndex);
        }

        // Never call UnityEngine.Random here. Sound variation must not alter game logic.
        AudioClip Pick(string key)
        {
            if (string.IsNullOrEmpty(key) || !bank.TryGetValue(key, out var takes) || takes.Count == 0) return null;
            int last = takes.Count - 1;
            if (last == 0) return takes[0];
            int pick = random.Next(last);
            var clip = takes[pick];
            takes[pick] = takes[last];
            takes[last] = clip;
            return clip;
        }

        void Play(int slot, string key, float level, float pitch)
        {
            var clip = Pick(key);
            if (!clip && slot < Lung) clip = Pick("hard");
            if (!clip) return;
            AudioSource source = sources[slot];
            source.clip = clip;
            source.pitch = pitch;
            sourceLevels[slot] = Mathf.Clamp01(level);
            source.volume = sourceLevels[slot] * (1 - obstruction * .66f);
            source.Play();
        }

        void Occlusion(float dt)
        {
            if (localMix) return;
            checkTimer -= dt;
            if (checkTimer <= 0)
            {
                checkTimer = .18f;
                targetObstruction = 0;
                var camera = Camera.main;
                if (camera)
                {
                    var start = transform.TransformPoint(0, 1.22f, 0);
                    Vector3 ray = camera.transform.position - start;
                    float distance = ray.magnitude;
                    if (distance > .36f && distance < 31f)
                    {
                        int count = Physics.RaycastNonAlloc(start, ray / distance, hits, distance - .08f,
                            solids, QueryTriggerInteraction.Ignore);
                        for (int i = 0; i < count; i++)
                        {
                            var c = hits[i].collider;
                            if (c is CharacterController || c.transform.IsChildOf(transform)) continue;
                            targetObstruction = 1;
                            break;
                        }
                    }
                }
            }
            float next = Mathf.MoveTowards(obstruction, targetObstruction, dt * 5.5f);
            if (next == obstruction) return;
            obstruction = next;
            float cutoff = Mathf.Lerp(19000, 1250, Mathf.Sqrt(obstruction));
            for (int i = 0; i < sources.Length; i++)
            {
                var filter = filters[i];
                filter.enabled = obstruction > .005f;
                if (filter.enabled) filter.cutoffFrequency = cutoff;
                sources[i].volume = sourceLevels[i] * (1 - obstruction * .66f);
            }
        }

        // Behind a shallow splash the boot can still strike rock or timber.
        // Share its source so both layers follow the same spatial mix and occlusion.
        void FootContact(int foot, float pace, float depth)
        {
            float gain = bootLevel * Mathf.Lerp(.34f, 1f, pace) * Range(.89f, 1f);
            float pitch = Range(.964f, 1.036f) + pace * .036f;
            float bed = 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.04f, .195f, depth));
            float wash = .57f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.04f, .14f, depth)) *
                (1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.22f, .6f, depth)));
            string bottom = bed > 0f ? Probe(foot) : "water";
            if (bottom == "water" || wash <= 0f)
            {
                Play(foot, bottom, gain * Mathf.Max(bed, wash), pitch);
                return;
            }
            bool submerged = wash > bed;
            float louder = Mathf.Max(bed, wash);
            Play(foot, submerged ? "water" : bottom, gain * louder, pitch);
            var layer = Pick(submerged ? bottom : "water");
            if (layer) sources[foot].PlayOneShot(layer, Mathf.Min(bed, wash) / louder);
        }

        /// <summary>Exertion ranges from 0 rested to 1 exhausted. Speed is in m/s, depth in metres.</summary>
        public void Tick(float exertion, float speed, bool grounded, bool leftStep, bool rightStep, bool local, float dt,
            float waterDepth = 0f)
        {
            if (!isActiveAndEnabled || !Application.isPlaying || dt <= 0) return;
            Initialize(local);
            Occlusion(dt);
            lastContact += dt;
            footBlock -= dt;
            if (grounded && waterDepth < .6f && speed > .18f && (leftStep || rightStep) &&
                lastContact > .085f && footBlock <= 0)
            {
                int foot = leftStep ? Left : Right;
                float pace = Mathf.InverseLerp(.25f, 5.8f, speed);
                FootContact(foot, pace, waterDepth);
                lastContact = 0;
            }
            float effort = Mathf.Clamp01(exertion + .09f * Mathf.InverseLerp(1f, 5f, speed));
            exertionMix = Mathf.MoveTowards(exertionMix, effort, dt * (effort > exertionMix ? .78f : .165f));
            // Let each inhalation and exhalation finish. Fatigue lingers during recovery.
            if (sources[Lung].isPlaying) return;
            pause -= dt;
            if (pause > 0 && (pause < .20f || exertionMix < .48f)) return;
            bool hard = exertionMix > .65f;
            bool winded = exertionMix > .22f;
            string kind = hard ? "pant" : winded ? "winded" : "quiet";
            float gain = Mathf.Lerp(.135f, .97f, Mathf.SmoothStep(0, 1, exertionMix));
            Play(Lung, kind, breathLevel * gain * Range(.91f, 1f), Range(.966f, 1.034f));
            pause = hard ? Range(.02f, .13f) : winded ? Range(.1f, .32f) : Range(.55f, 1.46f);
        }

        /// <summary>jump, land, on, off, transmit, release, map or interact. Call once per state edge.</summary>
        public void Cue(string name)
        {
            if (!isActiveAndEnabled || !Application.isPlaying || string.IsNullOrEmpty(name)) return;
            if (!initialized) Initialize(false);
            if (name=="locked")
            {
                Play(GearA,"interact",gearLevel*.61f,1.22f);
                Play(GearB,"off",gearLevel*.46f,.67f);
                return;
            }
            int slot = secondSlot ? GearB : GearA;
            secondSlot = !secondSlot;
            if (name == "land")
            {
                // A surface-dependent transient and one low mass impact, never a second walking contact.
                if (lastContact > .105f)
                    Play(Left, Probe(Left), bootLevel * .82f, Range(.91f, .98f));
                footBlock = .13f;
                lastContact = 0;
            }
            else if (name == "jump") footBlock = .15f;
            Play(slot, name, name == "land" ? bootLevel * .72f : gearLevel, Range(.972f, 1.026f));
        }

        void OnDisable()
        {
            if (!initialized) return;
            foreach (var source in sources) if (source) source.Stop();
            footBlock = exertionMix = 0;
            pause = .3f;
        }
    }
}


