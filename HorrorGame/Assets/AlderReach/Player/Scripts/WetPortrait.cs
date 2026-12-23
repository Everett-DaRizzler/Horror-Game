using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // One bank per local view, shared across all of its network actors. The existing exterior
    // renderers stay on the prefab so SetExterior, the head rig, lip sync and shadows still agree.
    [DefaultExecutionOrder(880), DisallowMultipleComponent]
    public sealed class WetPortrait : MonoBehaviour
    {
        const int Parts = 7;
        const string Folder = "Portrait/";
        readonly Mesh[] meshes = new Mesh[Parts * 2];
        readonly Material[][] surfaces = new Material[Parts * 2][];
        readonly List<Actor> actors = new List<Actor>(5);
        Material[] palette;
        Camera view;
        DarkHours hours;
        NightPresence presence;
        bool available;
        ColdAir air;
        internal void Mist(CommandBuffer cmd) => air?.Submit(cmd);
        internal int Condensation => air?.Visible ?? 0;

        sealed class Actor
        {
            internal ReachPlayer player;
            internal Transform head;
            internal SkinnedMeshRenderer skin;
            internal readonly MeshFilter[] filters = new MeshFilter[Parts - 1];
            internal readonly MeshRenderer[] renderers = new MeshRenderer[Parts - 1];
            internal int offset = -1;
            internal Light sky, rim;
            internal float adaptation = 1;
            internal float lastYaw, glance, alarm, phase, due;
        }

        public static void Install(ReachPlayer player, AlderGame game)
        {
            if (!player || !player.expression || !player.expression.rootBone || !game) return;
            if (!game.TryGetComponent(out WetPortrait bank))
                bank = game.gameObject.AddComponent<WetPortrait>();
            if (!bank.view) bank.LoadBank(player.expression.sharedMaterial);
            if (bank.available) bank.Dress(player);
        }

        void LoadBank(Material original)
        {
            view = GetComponent<Camera>();
            hours = GetComponent<DarkHours>();
            presence = GetComponent<NightPresence>();
            var data = Resources.Load<TextAsset>(Folder + "Portrait");
            if (!data || !original || !view)
            {
                Debug.LogWarning("Missing portrait resources. Using the original walker.", this);
                return;
            }
            using var stream = new MemoryStream(data.bytes, false);
            using var input = new BinaryReader(stream);
            if (input.ReadUInt32() != 0x33465241) // ARF3
            {
                Debug.LogWarning("Unsupported portrait mesh version. Using the original walker.", this);
                return;
            }
            BuildPalette(original);
            for (int i = 0; i < meshes.Length; i++) ReadPart(i, input);
            air = new ColdAir(view);
            available = true;
        }

        // Preserve the double-sided settings and the approved, project-owned portrait albedo
        // from the source HDRP material. All additional maps are authored in its UV space.
        void BuildPalette(Material original)
        {
            var albedo = original.GetTexture("_BaseColorMap");
            var white = Texture2D.whiteTexture;
            var fiber = Resources.Load<Texture2D>(Folder + "Fiber");
            var locks = Resources.Load<Texture2D>(Folder + "FiberTone");
            Material Surface(string title, Texture map, Color tint, float gloss,
                Texture relief = null, float amplitude = 1)
            {
                var m = new Material(original) { name = title, hideFlags = HideFlags.DontSave };
                m.SetTexture("_BaseColorMap", map);
                m.SetColor("_BaseColor", tint);
                m.SetFloat("_Smoothness", gloss);
                if (relief)
                {
                    m.SetTexture("_NormalMap", relief);
                    m.SetFloat("_NormalScale", amplitude);
                    m.EnableKeyword("_NORMALMAP_TANGENT_SPACE");
                    m.EnableKeyword("_NORMALMAP");
                }
                return m;
            }

            var face = Surface("Walker / rain on skin", albedo, new Color(1.025f, .975f, .96f), .42f,
                Resources.Load<Texture2D>(Folder + "Pores"), .93f);
            var mask = Resources.Load<Texture2D>(Folder + "SkinMask");
            if (mask)
            {
                face.SetTexture("_MaskMap", mask);
                face.EnableKeyword("_MASKMAP");
                face.SetFloat("_SmoothnessRemapMin", .057f);
                face.SetFloat("_SmoothnessRemapMax", .991f);
                face.SetFloat("_AORemapMin", .18f);
                face.SetFloat("_AORemapMax", 1);
            }
            palette = new[]
            {
                face,
                Surface("Walker / cornea", albedo, new Color(1.215f, 1.196f, 1.174f), .8f),
                Surface("Walker / mouth", white, new Color(.083f, .036f, .032f), .24f),
                Surface("Walker / teeth in shade", white, new Color(.357f, .313f, .263f), .21f),
                Surface("Walker / stubble and lashes", white, new Color(.137f, .104f, .088f), .28f),
                Surface("Walker / throat", Resources.Load<Texture2D>(Folder + "Throat"), Color.white,
                    .375f, Resources.Load<Texture2D>(Folder + "NeckNormal"), .9f),
                Surface("Walker / roots", locks, new Color(.145f, .12f, .112f), .43f, fiber, .82f),
                Surface("Walker / undercut", locks, new Color(.207f, .182f, .159f), .51f, fiber, .87f),
                Surface("Walker / wet edges", locks, new Color(.251f, .225f, .196f), .60f, fiber, .93f),
                Surface("Walker / fringe", locks, new Color(.197f, .174f, .166f), .55f, fiber, .86f)
            };
        }

        static Vector3 ReadVector(BinaryReader input, float scale)
        {
            return new Vector3(input.ReadInt16() * scale, input.ReadInt16() * scale, input.ReadInt16() * scale);
        }

        void ReadPart(int slot, BinaryReader input)
        {
            // Vertex positions are signed in 1/120 mm. Expression offsets use 1/1024 mm
            // to keep the lashes attached to the eyelids even during a slow blink.
            int count = input.ReadUInt16();
            int sections = input.ReadByte();
            bool animated = slot % Parts == 0;
            var vertices = new Vector3[count];
            var uv = new Vector2[count];
            var blink = animated ? new Vector3[count] : null;
            var speech = animated ? new Vector3[count] : null;
            for (int i = 0; i < count; i++)
            {
                vertices[i] = ReadVector(input, 1f / 120000);
                uv[i] = new Vector2(input.ReadUInt16() / 65535f, input.ReadUInt16() / 65535f);
                if (!animated) continue;
                blink[i] = ReadVector(input, 1f / 1024000);
                speech[i] = ReadVector(input, 1f / 1024000);
            }
            var mesh = meshes[slot] = new Mesh
            {
                name = "Walker / portrait " + slot,
                hideFlags = HideFlags.DontSave,
                vertices = vertices,
                uv = uv,
                subMeshCount = sections
            };
            surfaces[slot] = new Material[sections];
            for (int s = 0; s < sections; s++)
            {
                surfaces[slot][s] = palette[input.ReadByte()];
                var indices = new ushort[input.ReadInt32()];
                for (int i = 0; i < indices.Length; i++) indices[i] = input.ReadUInt16();
                mesh.SetIndices(indices, MeshTopology.Triangles, s, false);
            }
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            if (!animated)
            {
                mesh.UploadMeshData(true);
                return;
            }
            mesh.bindposes = new[] { Matrix4x4.identity };
            var weights = new BoneWeight[count];
            for (int i = 0; i < count; i++) weights[i].weight0 = 1;
            mesh.boneWeights = weights;
            var neutral = mesh.normals;
            var posed = new Vector3[count];
            Vector3[] NormalDelta(Vector3[] deltas)
            {
                for (int i = 0; i < count; i++) posed[i] = vertices[i] + deltas[i];
                mesh.vertices = posed;
                mesh.RecalculateNormals();
                var change = mesh.normals;
                for (int i = 0; i < count; i++) change[i] -= neutral[i];
                return change;
            }
            Vector3[] ReadSparsePose()
            {
                var delta = new Vector3[count];
                int moving = input.ReadUInt16();
                for (int i = 0; i < moving; i++)
                    delta[input.ReadUInt16()] = ReadVector(input, 1f / 1024000);
                return delta;
            }
            // The two distant expression channels match the original binder. Additional
            // close-up movement is stored sparsely to avoid duplicating all nonfacial vertices.
            var glance = slot == 0 ? ReadSparsePose() : null;
            var alarm = slot == 0 ? ReadSparsePose() : null;
            var glanceNormals = slot == 0 ? NormalDelta(glance) : null;
            var alarmNormals = slot == 0 ? NormalDelta(alarm) : null;
            var blinkNormals = NormalDelta(blink);
            var speechNormals = NormalDelta(speech);
            mesh.vertices = vertices;
            mesh.normals = neutral;
            mesh.RecalculateBounds();
            mesh.AddBlendShapeFrame("Eyelids", 100, blink, blinkNormals, null);
            mesh.AddBlendShapeFrame("Jaw", 100, speech, speechNormals, null);
            if (slot == 0)
            {
                mesh.AddBlendShapeFrame("Glance right", 100, glance, glanceNormals, null);
                for (int i = 0; i < count; i++)
                {
                    glance[i] = -glance[i];
                    glanceNormals[i] = -glanceNormals[i];
                }
                mesh.AddBlendShapeFrame("Glance left", 100, glance, glanceNormals, null);
                mesh.AddBlendShapeFrame("Alarm", 100, alarm, alarmNormals, null);
            }
        }

        void Dress(ReachPlayer player)
        {
            foreach (var actor in actors) if (actor.player == player) return;
            var root = player.expression.rootBone;
            if (!root.parent || !root.parent.parent) return;
            var a = new Actor { player = player, head = root, skin = player.expression };
            for (int i = 0; i < Parts - 1; i++)
            {
                var node = i == 0 ? root.Find("Pinnae") :
                    i == 1 ? root.parent.parent.Find("Throat") : root.Find("Wet curls " + (i - 2));
                if (!node || !node.TryGetComponent(out a.filters[i]) || !node.TryGetComponent(out a.renderers[i]))
                {
                    Debug.LogWarning("Walker rig has changed. Keeping the original portrait.", player);
                    return;
                }
            }
            // Only the visible portrait drops into the collar. The POV, radio and animation
            // bones keep their existing positions in the networked prefab.
            root.localPosition = new Vector3(0, .078f, -.032f);
            a.phase = player.IsSpawned ? (player.OwnerClientId % 97) * 7.41f : actors.Count * 7.41f;
            actors.Add(a);
            Detail(a, player.Local ? Parts : 0);
        }

        void Detail(Actor a, int offset)
        {
            if (a.offset == offset) return;
            a.offset = offset;
            a.lastYaw = a.player.Yaw;
            a.glance = a.alarm = 0;
            float lids = a.skin.GetBlendShapeWeight(0), jaw = a.skin.GetBlendShapeWeight(1);
            a.skin.sharedMesh = meshes[offset];
            a.skin.sharedMaterials = surfaces[offset];
            a.skin.SetBlendShapeWeight(0, lids);
            a.skin.SetBlendShapeWeight(1, jaw);
            for (int i = 0; i < Parts - 1; i++)
            {
                a.filters[i].sharedMesh = meshes[offset + 1 + i];
                a.renderers[i].sharedMaterial = surfaces[offset + 1 + i][0];
            }
        }

        // Small shadowless catchlights model the reflected overcast sky and warm street light.
        // These short cones never light fog, and never run inside the local first-person head.
        static Light Catch(Transform root, string name, Vector3 source, Vector3 target,
            Color color, float range, float outside, float inside)
        {
            var node = new GameObject(name);
            node.transform.SetParent(root, false);
            node.transform.localPosition = source;
            node.transform.localRotation = Quaternion.LookRotation(target - source);
            var light = node.AddComponent<Light>();
            light.type = LightType.Spot;
            var data = node.AddComponent<HDAdditionalLightData>();
            data.volumetricDimmer = 0;
            light.shadows = LightShadows.None;
            light.lightUnit = LightUnit.Candela;
            light.range = range;
            light.shapeRadius = .033f;
            light.spotAngle = outside;
            light.innerSpotAngle = inside;
            light.color = color;
            light.enabled = false;
            return light;
        }

        static void SwitchOff(Actor a)
        {
            if (a.sky && a.sky.enabled) a.sky.enabled = false;
            if (a.rim && a.rim.enabled) a.rim.enabled = false;
        }

        void Act(Actor a)
        {
            // A short coordinated eye dart leads a turn, then settles back to the aim.
            // Tiny irregular fixations use an independent phase for each teammate.
            float dt = Min(.1f, Time.deltaTime);
            float turn = DeltaAngle(a.lastYaw, a.player.Yaw);
            a.lastYaw = a.player.Yaw;
            float beat = Time.time * .74f + a.phase;
            float n = Floor(beat);
            float idle = SmoothStep(PerlinNoise(n, 4.18f), PerlinNoise(n + 1, 4.18f),
                Clamp01((beat - n) * 14)) - .5f;
            float target = Clamp(turn / Max(.24f, 173 * dt) + .51f * idle, -.87f, .87f);
            a.glance = Lerp(a.glance, target, 1 - Exp(-dt * 24));

            // Only react to the existing replicated, active chase. Never reveal a hidden sighting.
            bool sprinting = a.player.Speed > ReachPlayer.WalkSpeed + .75f;
            bool chased = presence && presence.InPursuit && presence.Threatens(a.player);
            float intensity = chased ? .98f : sprinting ? .20f : 0;
            a.alarm = MoveTowards(a.alarm, intensity, dt * (chased ? 5.8f : .62f));
            float lids = a.skin.GetBlendShapeWeight(0) * .01f;
            float open = Clamp01(1 - lids);
            float look = 100 * open * a.glance;
            a.skin.SetBlendShapeWeight(2, Max(0, look));
            a.skin.SetBlendShapeWeight(3, Max(0, -look));
            a.skin.SetBlendShapeWeight(4, 100 * open * a.alarm);
            if (a.alarm > 0)
            {
                float breath = (15.5f + 4.2f * Sin(Time.time * 8 + a.phase)) * a.alarm;
                a.skin.SetBlendShapeWeight(1, Max(a.skin.GetBlendShapeWeight(1), breath));
            }
        }

        void LateUpdate()
        {
            if (!available || !view) return;
            var eye = view.transform.position;
            var forward = view.transform.forward;
            float dusk = hours ? hours.Darkness : 0;
            for (int i = actors.Count - 1; i >= 0; i--)
            {
                var a = actors[i];
                if (!a.player || !a.skin || !a.head)
                {
                    SwitchOff(a);
                    actors.RemoveAt(i);
                    continue;
                }
                bool exterior = a.skin.enabled && a.skin.gameObject.activeInHierarchy && a.skin.shadowCastingMode != ShadowCastingMode.ShadowsOnly;
                var delta = a.head.position - eye;
                float distance = delta.magnitude;
                // Distant teammates and first-person shadows use the same silhouette at
                // about three percent of the geometry cost. Hysteresis prevents rapid swaps.
                Detail(a, exterior && distance < (a.offset == 0 ? 6.5f : 5.7f) ? 0 : Parts);
                if (a.offset == 0) Act(a);
                if (a.offset != 0 || distance >= 5.4f || !view.enabled || Vector3.Dot(forward, delta) < -.18f)
                {
                    SwitchOff(a);
                    continue;
                }
                air.Release(a.player, a.head, a.phase, ref a.due);
                bool indoors = a.player.Seated || a.player.InHouse;
                if (!a.sky)
                {
                    a.adaptation = indoors ? .11f : 1;
                    a.sky = Catch(a.head, "Eyes / reflected sky", new Vector3(.184f, .134f, .36f),
                        new Vector3(0, -.042f, .103f), new Color(.846f, .916f, 1f), .61f, 66, 29);
                    a.rim = Catch(a.head, "Hair / street reflection", new Vector3(-.15f, .243f, -.196f),
                        new Vector3(0, .068f, .028f), new Color(1, .838f, .692f), .59f, 47, 21);
                }
                a.adaptation = MoveTowards(a.adaptation, indoors ? .11f : 1, Time.deltaTime * 3.8f);
                float power = a.adaptation * SmoothStep(1, 0, InverseLerp(2.5f, 5.4f, distance));
                a.sky.intensity = power * Lerp(21.6f, 3.18f, dusk);
                a.rim.intensity = power * Lerp(23.45f, 4.02f, dusk);
                if (!a.sky.enabled) a.sky.enabled = true;
                if (!a.rim.enabled) a.rim.enabled = true;
            }
            air.Render(dusk);
        }

        void OnDisable()
        {
            air?.Reset();
            foreach (var a in actors) SwitchOff(a);
        }

        void OnDestroy()
        {
            foreach (var a in actors)
            {
                if (a.sky) Destroy(a.sky.gameObject);
                if (a.rim) Destroy(a.rim.gameObject);
            }
            air?.Dispose();
            foreach (var mesh in meshes) if (mesh) Destroy(mesh);
            if (palette != null) foreach (var m in palette) if (m) Destroy(m);
        }
    }
}
