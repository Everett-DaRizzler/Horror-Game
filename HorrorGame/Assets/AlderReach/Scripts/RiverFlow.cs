using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    // Runtime only. Physics and water contact stay local to each client.
    // The baked mesh supplies a static hydrostatic head and boundary flow.
    // HDRP displaces both travelling layers on the GPU, including depth passes.
    [DisallowMultipleComponent]
    public sealed class RiverFlow : MonoBehaviour
    {
        [Serializable]
        public struct Tile
        {
            public MeshFilter filter;
            public float start, end, margin;
            public int rows, cols;
        }

        public Tile[] tiles;
        public Material surface, sprayMaterial, ringMaterial;
        public float speed = 1.6f;
        public Vector4[] spindrift; // x-sorted local crest coordinates, w = turbulence
        public int ActiveSpray => spray ? spray.particleCount : 0;
        public int ActiveRings { get; private set; }
        public event System.Action<Vector3,float> FootSplash;
        public int FootContacts { get; private set; }
        public int BodyContacts { get; private set; }

        // Cache only contact tiles. At most four patches per active body of
        // water, no CPU updates of the river mesh, no texture readback.
        sealed class Patch
        {
            public int id = -1, touched;
            public readonly List<Vector3> p = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<Color32> blend = new List<Color32>();
            public void Read(Mesh mesh, int index)
            {
                mesh.GetVertices(p);
                mesh.GetUVs(0, uv);
                mesh.GetColors(blend);
                id = index;
            }
        }

        struct Trace
        {
            public Vector2 center, drift;
            public float radius, age, lifetime, phase;
        }

        const int MaxTraces = 20, Segments = 48, PerRing = Segments * 2;
        readonly Trace[] rings = new Trace[MaxTraces];
        readonly Vector2[] directions = new Vector2[Segments];
        readonly Vector3[] positions = new Vector3[MaxTraces * PerRing];
        readonly Vector3[] normals = new Vector3[MaxTraces * PerRing];
        readonly Vector2[] texcoords = new Vector2[MaxTraces * PerRing];
        readonly int[] faces = new int[MaxTraces * Segments * 6];
        readonly Patch[] cache = { new Patch(), new Patch(), new Patch(), new Patch() };
        readonly Collider[] contacts = new Collider[96];
        readonly int[] sprayLips = new int[96];
        readonly Transform[] actors = new Transform[AlderGame.PlayerLimit];
        readonly Vector3[] lastFoot = new Vector3[AlderGame.PlayerLimit];
        readonly float[] cadence = new float[AlderGame.PlayerLimit];
        readonly bool[] wet = new bool[AlderGame.PlayerLimit];
        int cursor, lips, stamp;
        float wakeClock, nextCheck, mistClock, rainClock, playerCheck, margin;
        uint seed = 1492279;
        Camera observer;
        Mesh ringsMesh;
        ParticleSystem spray;
        MeshRenderer ringRenderer;
        Material water;
        Texture2D wave0, wave1;
        Vector2 rate0, rate1, scale0, scale1, detail0, detail1;
        float amp0, amp1;
        Bounds volume;
        GameObject effects;
        Vector3 lastEye;
        static readonly int Base0 = Shader.PropertyToID("_BaseColorMap0");
        static readonly int Base1 = Shader.PropertyToID("_BaseColorMap1");
        static readonly int Fine0 = Shader.PropertyToID("_DetailMap0");
        static readonly int Fine1 = Shader.PropertyToID("_DetailMap1");

        float Random01()
        {
            seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
            return (seed >> 8) * (1f / 16777216f);
        }

        void OnEnable()
        {
            if (!Application.isPlaying || !surface || tiles == null || tiles.Length == 0) return;
            water = new Material(surface) { name = surface.name + " (flow)", hideFlags = HideFlags.DontSave };
            wave0 = (Texture2D)water.GetTexture("_HeightMap0");
            wave1 = (Texture2D)water.GetTexture("_HeightMap1");
            scale0 = water.GetTextureScale(Base0);
            scale1 = water.GetTextureScale(Base1);
            detail0 = water.GetTextureScale(Fine0);
            detail1 = water.GetTextureScale(Fine1);
            amp0 = water.GetFloat("_HeightAmplitude0");
            amp1 = water.GetFloat("_HeightAmplitude1");
            volume = tiles[0].filter.sharedMesh.bounds;
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].filter.GetComponent<MeshRenderer>().sharedMaterial = water;
                volume.Encapsulate(tiles[i].filter.sharedMesh.bounds);
            }
            margin = tiles[0].margin;
            for (int i = 0; i < directions.Length; i++)
            {
                float a = 2 * PI * i / Segments;
                directions[i] = new Vector2(Cos(a), Sin(a));
            }
            for (int i = 0; i < faces.Length / 6; i++)
            {
                int k = 6 * i, j = 2 * i;
                int next = i % Segments == Segments - 1 ? j + 2 - PerRing : j + 2;
                faces[k] = j; faces[k + 1] = next; faces[k + 2] = j + 1;
                faces[k + 3] = j + 1; faces[k + 4] = next; faces[k + 5] = next + 1;
                normals[j] = normals[j + 1] = Vector3.up;
            }
            MakeEffects();
            var game = FindAnyObjectByType<AlderGame>();
            observer = game ? game.GetComponent<Camera>() : Camera.main;
            lastEye = new Vector3(1e5f, 0, 0);
            Advance();
        }

        void MakeEffects()
        {
            effects = new GameObject("Whitewater • droplets and contact crests") { hideFlags = HideFlags.DontSave };
            effects.SetActive(false);
            effects.transform.SetParent(transform, false);
            spray = effects.AddComponent<ParticleSystem>();
            spray.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = spray.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.gravityModifier = 1;
            main.maxParticles = 224;
            main.loop = true;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var shape = spray.shape; shape.enabled = false;
            var emission = spray.emission; emission.enabled = false;
            var renderer = spray.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = sprayMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.maxParticleSize = .032f;

            var crests = new GameObject("Waterline impacts") { hideFlags = HideFlags.DontSave };
            crests.transform.SetParent(effects.transform, false);
            ringsMesh = new Mesh { name = "Contact crests", hideFlags = HideFlags.DontSave };
            ringsMesh.MarkDynamic();
            crests.AddComponent<MeshFilter>().sharedMesh = ringsMesh;
            ringRenderer = crests.AddComponent<MeshRenderer>();
            ringRenderer.sharedMaterial = ringMaterial;
            ringRenderer.shadowCastingMode = ShadowCastingMode.Off;
            ringRenderer.enabled = false;
            effects.SetActive(true);
            spray.Play(false);
        }

        void OnDisable()
        {
            if (water && tiles != null)
                foreach (var tile in tiles)
                    if (tile.filter && tile.filter.TryGetComponent<MeshRenderer>(out var r) && r.sharedMaterial == water)
                        r.sharedMaterial = surface;
            if (water) Destroy(water);
            if (effects) Destroy(effects);
            if (ringsMesh) Destroy(ringsMesh);
            water = null;
            ActiveRings = 0;
            Array.Clear(rings, 0, rings.Length);
            Array.Clear(wet, 0, wet.Length);
        }

        static Vector2 Offset(double t, Vector2 scale, float across, float along)
        {
            return new Vector2((float)((across * scale.x * t) % 1.0), (float)((-along * scale.y * t) % 1.0));
        }

        void Advance()
        {
            // Use the common scene clock so wrapping individual texture phases
            // never changes wave spacing or creates seams between water tiles.
            double t = Time.timeAsDouble;
            rate0 = Offset(t, scale0, .047f, speed);
            rate1 = Offset(t, scale1, -.089f, speed * 1.18f);
            water.SetTextureOffset(Base0, rate0);
            water.SetTextureOffset(Base1, rate1);
            water.SetTextureOffset(Fine0, Offset(t, detail0, .17f, speed * .68f));
            water.SetTextureOffset(Fine1, Offset(t, detail1, -.27f, speed * 1.29f));
        }

        Patch Read(int id)
        {
            Patch oldest = cache[0];
            for (int i = 0; i < cache.Length; i++)
            {
                var p = cache[i];
                if (p.id == id) { p.touched = ++stamp; return p; }
                if (p.touched < oldest.touched) oldest = p;
            }
            oldest.Read(tiles[id].filter.sharedMesh, id);
            oldest.touched = ++stamp;
            return oldest;
        }

        float Vertex(Patch p, int k)
        {
            Vector2 uv = p.uv[k];
            float a = (wave0.GetPixelBilinear(uv.x * scale0.x + rate0.x, uv.y * scale0.y + rate0.y).r - .5f) * amp0;
            float b = (wave1.GetPixelBilinear(uv.x * scale1.x + rate1.x, uv.y * scale1.y + rate1.y).r - .5f) * amp1;
            return p.p[k].y + LerpUnclamped(a, b, p.blend[k].r / 255f);
        }

        // Reconstruct the two triangles used by the renderer. Querying the
        // moving surface, rather than a flat plane, keeps spray at the crests.
        bool Sample(float x, float z, out float level)
        {
            level = 0;
            if (x < tiles[0].start || x > tiles[tiles.Length - 1].end) return false;
            int id = Clamp(FloorToInt((x - tiles[0].start) * tiles.Length /
                (tiles[tiles.Length - 1].end - tiles[0].start)), 0, tiles.Length - 1);
            var tile = tiles[id];
            int stride = tile.cols + 1;
            float ri = InverseLerp(tile.start, tile.end, x) * tile.rows;
            int i = Min(FloorToInt(ri), tile.rows - 1);
            float along = ri - i;
            int k = i * stride;
            Patch p = Read(id);
            float left = LerpUnclamped(p.p[k].z, p.p[k + stride].z, along);
            float right = LerpUnclamped(p.p[k + tile.cols].z, p.p[k + stride + tile.cols].z, along);
            if (z < left + margin || z > right - margin) return false;
            float ci = InverseLerp(left, right, z) * tile.cols;
            int j = Min(FloorToInt(ci), tile.cols - 1);
            float cross = ci - j;
            k += j;
            float b = Vertex(p, k + 1), c = Vertex(p, k + stride);
            level = along + cross <= 1
                ? Vertex(p, k) * (1 - along - cross) + b * cross + c * along
                : Vertex(p, k + stride + 1) * (along + cross - 1) + b * (1 - along) + c * (1 - cross);
            return true;
        }

        public bool TryGetSurface(Vector3 world, out Vector3 point)
        {
            point = world;
            if (!water) return false;
            Vector3 local = transform.InverseTransformPoint(world);
            if (!Sample(local.x, local.z, out float y)) return false;
            local.y = y;
            point = transform.TransformPoint(local);
            return true;
        }

        // Return the actual channel direction at this cross section. This rejects
        // dry ground before touching the contact mesh, including elevated bridges.
        public bool TryCurrent(Vector3 world, out float depth, out Vector3 drift)
        {
            depth = 0;
            drift = Vector3.zero;
            if (!water) return false;
            Vector3 local = transform.InverseTransformPoint(world);
            if (volume.SqrDistance(local) > 16 || !Sample(local.x,local.z,out float y)) return false;
            depth = y - local.y;
            if (depth <= 0) return false;
            int index = Clamp(FloorToInt((local.x - tiles[0].start) * tiles.Length /
                (tiles[tiles.Length - 1].end - tiles[0].start)), 0, tiles.Length - 1);
            var tile = tiles[index];
            var patch = Read(index);
            int stride = tile.cols + 1;
            int row = RoundToInt(InverseLerp(tile.start, tile.end, local.x) * tile.rows);
            int near = Max(0,row-3) * stride + tile.cols / 2;
            int far = Min(tile.rows,row+3) * stride + tile.cols / 2;
            var axis = patch.p[far] - patch.p[near];
            axis.y = 0;
            var flow = transform.TransformDirection(axis.normalized);
            drift = flow * speed;
            return true;
        }

        void Burst(Vector3 p, int count, float strength, Vector3 velocity)
        {
            var emit = new ParticleSystem.EmitParams { applyShapeToPosition = false };
            for (int i = 0; i < count; i++)
            {
                float angle = Random01() * 2 * PI;
                float vertical = (.68f + 2.16f * Random01()) * strength;
                float lateral = (.31f + 1.23f * Random01()) * strength;
                var radial = new Vector3(Cos(angle), 0, Sin(angle));
                emit.position = p + radial * (.035f + Random01() * .11f) + Vector3.up * .015f;
                emit.velocity = velocity + radial * lateral + new Vector3(speed * .55f, vertical, 0);
                emit.startLifetime = Clamp((.163f + .047f * Random01()) * vertical, .11f, .65f);
                emit.startSize = (.013f + .045f * Random01()) * strength;
                emit.rotation = Random01() * 360;
                spray.Emit(emit, 1);
            }
        }

        void Ripple(Vector3 p, float radius, float life, Vector3 velocity)
        {
            rings[cursor] = new Trace {
                center = new Vector2(p.x, p.z),
                drift = new Vector2(speed * .55f + velocity.x * .12f, velocity.z * .12f),
                radius = radius, lifetime = life, phase = Random01() * 2 * PI
            };
            cursor = (cursor + 1) % rings.Length;
        }

        void UpdateRings(float dt)
        {
            int n = 0;
            for (int i = 0; i < rings.Length; i++)
            {
                ref Trace ring = ref rings[i];
                if (ring.lifetime <= 0) continue;
                ring.age += dt;
                if (ring.age >= ring.lifetime) { ring.lifetime = 0; continue; }
                float age = ring.age / ring.lifetime;
                Vector2 center = ring.center + ring.drift * ring.age;
                float size = ring.radius * (.149f + .851f * (1 - (1 - age) * (1 - age)));
                float width = Min(size * .48f, ring.radius * (.079f + .041f * age));
                int start = n;
                for (int j = 0; j < Segments; j++)
                {
                    Vector2 dir = directions[j];
                    // Periodic harmonics stay continuous as the crest closes. Shear and
                    // break the leading edge as the current pulls it downstream.
                    float angle = j * (2 * PI / Segments);
                    float swell = Sin(3 * angle + ring.phase + age * 1.8f);
                    float wave = .74f * swell + .31f * Cos(7 * angle - ring.phase - age * 2);
                    Vector2 p = center + dir * (size * (1 + .031f * wave));
                    p.x += size * .123f * age * (dir.y + .4f * dir.x);
                    if (!Sample(p.x, p.y, out float h)) { n = start; break; }
                    float broken = .5f + .5f * Cos(5 * angle + ring.phase + swell + age * 2);
                    float strength = Clamp01(.23f + age * .77f + .09f * wave + .32f * broken * broken);
                    positions[n] = new Vector3(p.x - width * dir.x, h + .018f, p.y - width * dir.y);
                    texcoords[n++] = new Vector2(0, strength);
                    positions[n] = new Vector3(p.x + width * dir.x, h + .012f, p.y + width * dir.y);
                    texcoords[n++] = new Vector2(1, strength);
                }
            }
            ActiveRings = n / PerRing;
            ringRenderer.enabled = n != 0;
            if (n == 0) return;
            ringsMesh.Clear(false);
            ringsMesh.SetVertices(positions, 0, n);
            ringsMesh.SetNormals(normals, 0, n);
            ringsMesh.SetUVs(0, texcoords, 0, n);
            ringsMesh.SetIndices(faces, 0, n * 3, MeshTopology.Triangles, 0, true);
        }

        void CheckActors(Vector3 eye, float dt)
        {
            playerCheck -= dt;
            if (playerCheck <= 0)
            {
                playerCheck = 2.3f;
                var players = ReachPlayer.Walkers;
                var world = observer ? observer.GetComponent<AlderGame>() : null;
                int next = 0;
                for (int i = 0; i < actors.Length; i++)
                {
                    Transform actor = null;
                    while (next < players.Count && !actor)
                    {
                        var walker = players[next++];
                        if (walker && (!world || walker.InWorld(world))) actor = walker.transform;
                    }
                    if (actors[i] == actor) continue;
                    actors[i] = actor;
                    if (actor) lastFoot[i] = transform.InverseTransformPoint(actor.position);
                    wet[i] = false;
                    cadence[i] = 0;
                }
            }
            for (int i = 0; i < actors.Length; i++)
            {
                Transform actor = actors[i];
                if (!actor || !actor.gameObject.activeInHierarchy) continue;
                Vector3 p = transform.InverseTransformPoint(actor.position);
                Vector3 move = p - lastFoot[i];
                lastFoot[i] = p;
                if ((p - eye).sqrMagnitude > 2500 || move.sqrMagnitude > 16 ||
                    !Sample(p.x, p.z, out float h) || p.y > h + .073f || p.y < h - 1.83f)
                {
                    wet[i] = false;
                    continue;
                }
                Vector3 velocity = Vector3.ClampMagnitude(move / Max(dt, .01f), 6.5f);
                float impact = Max(0, -velocity.y);
                velocity.y = 0;
                float pace = velocity.magnitude;
                cadence[i] -= dt;
                if (!wet[i] || (pace > .19f && cadence[i] <= 0))
                {
                    float power = Clamp(.47f + .147f * pace + .158f * impact, .53f, 1.45f);
                    p.y = h;
                    Burst(p, (int)(9 * power) + (wet[i] ? 0 : 5), power, velocity * .23f);
                    FootContacts++;
                    FootSplash?.Invoke(transform.TransformPoint(p),power);
                    Ripple(p, .39f + .36f * power, .63f + .12f * power, velocity);
                    cadence[i] = Clamp(.69f / Max(.05f, pace), .217f, .561f);
                }
                wet[i] = true;
            }
        }

        void CheckBodies(Vector3 eye)
        {
            float y = Clamp(eye.y, volume.min.y, volume.max.y);
            var center = transform.TransformPoint(new Vector3(eye.x, y, eye.z));
            int count = Physics.OverlapBoxNonAlloc(center, new Vector3(14, 2.5f, 14), contacts, transform.rotation,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            int budget = 4;
            for (int i = 0; i < count && budget > 0; i++)
            {
                var col = contacts[i];
                var body = col.attachedRigidbody;
                if (!body || body.isKinematic || body.IsSleeping()) continue;
                Vector3 velocity = transform.InverseTransformDirection(body.linearVelocity);
                if (velocity.sqrMagnitude < .29f) continue;
                Bounds b = col.bounds;
                var p = transform.InverseTransformPoint(b.center);
                if (!Sample(p.x, p.z, out float h) || Abs(p.y - h) > b.extents.y + .043f) continue;
                p.y = h;
                float power = Clamp(.46f + .152f * velocity.magnitude, .43f, 1.31f);
                // Twigs moving with the stream raise quieter, smaller bow waves.
                if (col is CapsuleCollider stem && stem.radius < .087f)
                    power *= Clamp(.26f + Abs(velocity.y) * .36f, .27f, .86f);
                velocity.y = 0;
                Burst(p, (int)(8 * power), power, Vector3.ClampMagnitude(velocity, 6) * .14f);
                BodyContacts++;
                Ripple(p, Clamp(.22f + b.extents.magnitude * .69f, .35f, 1.36f) * Clamp(power * 1.84f, .41f, 1), .79f, velocity);
                budget--;
            }
        }

        // Binary-search the baked crest candidates and keep a bounded random
        // sample of those close enough for individual droplets to be visible.
        void Nearby(Vector3 eye)
        {
            lips = 0;
            if (spindrift == null || spindrift.Length == 0) return;
            int a = 0, b = spindrift.Length;
            while (a < b)
            {
                int m = (a + b) >> 1;
                if (spindrift[m].x < eye.x - 43) a = m + 1;
                else b = m;
            }
            int seen = 0;
            for (int i = a; i < spindrift.Length; i++)
            {
                Vector3 lip = spindrift[i];
                if (lip.x > eye.x + 43) break;
                if ((lip - eye).sqrMagnitude > 43 * 43) continue;
                int pick = seen < sprayLips.Length ? seen : FloorToInt(Random01() * (seen + 1));
                if (pick < sprayLips.Length) sprayLips[pick] = i;
                seen++;
            }
            lips = Min(seen, sprayLips.Length);
        }

        void LateUpdate()
        {
            if (!water) return;
            Advance();
            if (!observer) { observer = Camera.main; if (!observer) return; }
            Vector3 eye = transform.InverseTransformPoint(observer.transform.position);
            float dt = Min(.16f, Time.deltaTime);
            if (dt <= 0) return;
            if (volume.SqrDistance(eye) > 52 * 52)
            {
                if (ringRenderer.enabled)
                {
                    Array.Clear(rings, 0, rings.Length);
                    ActiveRings = 0;
                    ringRenderer.enabled = false;
                }
                return;
            }
            nextCheck -= dt;
            if (nextCheck <= 0 || (eye - lastEye).sqrMagnitude > 64)
            {
                nextCheck = .57f;
                lastEye = eye;
                Nearby(eye);
            }
            if (lips > 0 && (mistClock -= dt) <= 0)
            {
                int idx = sprayLips[FloorToInt(Random01() * lips)];
                Vector4 lip = spindrift[idx];
                if (Sample(lip.x, lip.z, out float h))
                    Burst(new Vector3(lip.x, h, lip.z), 2 + FloorToInt(Random01() * 5), .52f + .5f * lip.w, Vector3.zero);
                mistClock = Lerp(.127f, .037f, Clamp01(lips / 37f)) * (.76f + .54f * Random01());
            }

            if (volume.SqrDistance(eye) < 28 * 28)
            {
                CheckActors(eye, dt);
                if ((wakeClock -= dt) <= 0)
                {
                    wakeClock = .167f;
                    CheckBodies(eye);
                }
                // Nearby wind-driven rain makes short, small impact rings.
                if ((rainClock -= dt) <= 0)
                {
                    rainClock = .033f + .025f * Random01();
                    float x = eye.x + (Random01() - .5f) * 15;
                    float z = eye.z + (Random01() - .5f) * 15;
                    if (Sample(x, z, out float h) && Abs(eye.y - h) < 8.4f)
                    {
                        Vector3 p = new Vector3(x, h, z);
                        Ripple(p, .117f + .092f * Random01(), .341f, Vector3.zero);
                        if (Random01() < .29f) Burst(p, 2, .31f, Vector3.zero);
                    }
                }
            }
            UpdateRings(dt);
        }
    }
}
