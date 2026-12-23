using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class ReachPlayer
    {
        FieldKit fieldKit;

        // The same draw is evaluated on the local rig and every remote replica.
        // All effects are cosmetic. The existing transforms remain authoritative.
        void UpdateFieldKit(float dt)
        {
            if (!fieldKit)
            {
                fieldKit = gameObject.AddComponent<FieldKit>();
                fieldKit.Fit(this);
            }
            fieldKit.Show(game ? game.Wetness : .85f, dt, pistol);
        }
    }

    [DisallowMultipleComponent, Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class FieldKit : MonoBehaviour
    {
        struct Finish
        {
            public Renderer surface;
            public int index;
            public Color dye;
            public float dry, wet, depth;
            public bool skin;
        }

        // Mesh and texture resources are shared by the party. Dampness, contact
        // with river water, buttons and lights belong to the individual wearer.
        static FieldInventory shared;
        FieldInventory kit;
        ReachPlayer player;
        SkinnedMeshRenderer right, left, trousers;
        Renderer receiver, endCap;
        FieldCords cords;
        Transform leftCuff, rightCuff;

        static Transform Link(SkinnedMeshRenderer hand)
        {
            if (!hand) return null;
            var bone = hand.bones[0];
            var cuff = new GameObject("Skin under cuff").transform;
            cuff.SetParent(bone, false);
            hand.bones = new[] {bone, cuff};
            return cuff;
        }

        static void Flex(Transform cuff, Vector3 palm)
        {
            if (!cuff) return;
            var wrist = cuff.parent;
            var fore = wrist.parent;
            if (!fore) return;
            var axis = wrist.position - fore.position;
            cuff.rotation = Quaternion.FromToRotation(wrist.TransformDirection(palm), axis) * wrist.rotation;
        }
        readonly List<Finish> finishes = new List<Finish>(22);
        MaterialPropertyBlock block;
        bool gunFitted, transmitting, lightOn;
        float wetness = -1, nextCheck, immersion = -1, applied = -1;
        bool sheltered;

        internal void Fit(ReachPlayer owner)
        {
            block = new MaterialPropertyBlock();
            player = owner;
            kit = shared ??= new FieldInventory();
            kit.users++;
            left = player.fingers;
            Transform chest = null;
            foreach (var bone in player.body.joints)
            {
                if (bone && bone.name == "RHand")
                    right = bone.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (bone && bone.name == "Chest") chest = bone;
            }

            foreach (var garment in owner.garments)
            {
                if (!garment) continue;
                kit.Tailor(garment);
                if (garment.name == "Pullover" && garment.sharedMesh && garment.sharedMesh.blendShapeCount == 6)
                    cords = new FieldCords(garment, chest);
                if (garment.name == "Jeans" && garment.sharedMesh && garment.sharedMesh.blendShapeCount == 1)
                    trousers = garment;
                Remember(garment, false, garment.name.StartsWith("Boot") ? .06f :
                    garment.name == "Jeans" ? .29f : 1.1f);
            }
            if (left && kit.Hand(left, true)) Remember(left, true, 1f);
            else left = null;
            if (right && kit.Hand(right, false)) Remember(right, true, 1f);
            else right = null;

            leftCuff = Link(left);
            rightCuff = Link(right);
            receiver = kit.Device(owner.body.radio, true);
            endCap = kit.Device(owner.body.torch, false);
            if (endCap) endCap = kit.Tail(owner.body.torch);
            lightOn = !owner.BeamOn;
            transmitting = !(owner.Draw > .82f);
        }

        void Remember(SkinnedMeshRenderer target, bool skin, float depth)
        {
            var materials = target.sharedMaterials;
            for (int k = 0; k < materials.Length; k++)
            {
                var material = materials[k];
                if (!material || !material.HasProperty("_MaskMap") || !material.GetTexture("_MaskMap")) continue;
                bool hard = skin || depth < .15f;
                finishes.Add(new Finish
                {
                    surface = target, index = k, skin = skin, depth = depth,
                    dye = material.GetColor("_BaseColor"),
                    dry = skin ? .015f : .01f,
                    wet = hard ? .14f : depth < .5f ? .172f : .146f
                });
            }
        }

        internal void Show(float rain, float dt, SignalPistol flare)
        {
            cords?.Tick(dt);
            Flex(rightCuff, Vector3.forward);
            Flex(leftCuff, Vector3.Slerp(Vector3.down, Vector3.forward, player.body.leftGrip));
            if (trousers)
                trousers.SetBlendShapeWeight(0, 100 * SmoothStep(0, 1, InverseLerp(.32f, .496f, player.Draw)));
            if (right) right.SetBlendShapeWeight(0, player.FlareSelected ? 100 : 0);
            if (left) left.SetBlendShapeWeight(0, player.body.leftGrip * 100);
            if (!gunFitted && flare)
            {
                kit.Breech(flare);
                gunFitted = true;
            }
            if (endCap)
            {
                endCap.enabled = !player.FlareSelected;
                if (lightOn != player.BeamOn)
                {
                    lightOn = player.BeamOn;
                    Emit(endCap, 4, lightOn ? new Color(.88f,.769f,.594f) : new Color(.23f,.297f,.36f));
                    Emit(endCap, 2, lightOn ? new Color(.24f,.257f,.26f) : new Color(.074f,.091f,.107f));
                    Emit(endCap, 3, lightOn ? new Color(.95f, .66f, .18f) * 3.25f : Color.black);
                }
            }
            if (receiver && transmitting != (player.Draw > .82f))
            {
                transmitting = player.Draw > .82f;
                kit.Channel(receiver, transmitting);
                Emit(receiver, 7, transmitting ? new Color(15f, .56f, .13f) : Color.black);
                Emit(receiver, 1, new Color(.50f, .63f, .46f) * (transmitting ? 1.34f : .08f));
            }

            // Rain is local to the wearer. Retain damp cloth after stepping
            // under a roof. Wading wets the boots and lower denim first.
            if (wetness < 0 || Time.time >= nextCheck)
            {
                nextCheck = Time.time + .53f;
                sheltered = Physics.Raycast(transform.position + Vector3.up * 1.86f, Vector3.up,
                    10f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            }
            rain = Clamp01(rain);
            float target = sheltered ? rain * .36f : rain;
            wetness = wetness < 0 ? rain :
                MoveTowards(wetness, target, dt * (target > wetness ? .24f : .021f));
            float river = player.WaterDepth;
            immersion = immersion < 0 ? river : Max(river, immersion - dt * .018f);
            float band = Round(immersion * 20f) * 2f + Round(wetness * 40f) * .025f;
            if (Abs(applied - band) < .001f) return;
            applied = band;
            foreach (var f in finishes)
            {
                if (!f.surface) continue;
                float soak = SmoothStep(0, 1, (immersion - f.depth + .06f) / .25f);
                float damp = Max(wetness, soak);
                Color dye = f.skin ? new Color(.98f, .973f, .97f) :
                    Color.Lerp(new Color(.846f, .87f, .873f), new Color(.65f, .7f, .72f), soak);
                block.Clear();
                block.SetFloat("_SmoothnessRemapMin", Lerp(f.dry, f.wet, damp));
                block.SetFloat("_SmoothnessRemapMax", Lerp(f.skin ? .94f : .88f, .985f, damp));
                block.SetFloat("_CoatMask", (.11f + .78f * damp) * (f.skin ? .66f : 1));
                block.SetColor("_BaseColor", f.dye * Color.Lerp(Color.white, dye, damp));
                f.surface.SetPropertyBlock(block, f.index);
            }
        }

        void Emit(Renderer surface, int slot, Color color)
        {
            block.Clear();
            block.SetColor("_EmissiveColor", color);
            surface.SetPropertyBlock(block, slot);
        }

        void OnDestroy()
        {
            if (kit == null || --kit.users > 0) return;
            kit.Release();
            if (shared == kit) shared = null;
        }
    }

    internal sealed partial class FieldInventory
    {
        internal int users;
        readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        readonly Dictionary<Mesh, Mesh> fitted = new Dictionary<Mesh, Mesh>();
        readonly List<Object> created = new List<Object>();
        readonly Dictionary<string, Texture2D> maps = new Dictionary<string, Texture2D>();
        Mesh leftGrip, rightGrip, cap;

        T Own<T>(T asset) where T : Object
        {
            asset.hideFlags = HideFlags.DontSave;
            created.Add(asset);
            return asset;
        }
        internal void Release()
        {
            foreach (var asset in created)
                if (asset) Object.Destroy(asset);
            created.Clear();
            fitted.Clear();
            materials.Clear();
            maps.Clear();
        }

        Texture2D Map(string name)
        {
            if (!maps.TryGetValue(name, out var value))
                maps[name] = value = Resources.Load<Texture2D>("Fieldkit/" + name);
            return value;
        }

        Material Weave(Material source, string key, string set, float strength,
            Color tint, float metal = 0, float roughFloor = 0, float gloss = 1)
        {
            if (materials.TryGetValue(key, out var cached)) return cached;
            Material m = Own(new Material(source) { name = key });
            if (set != "Skin" && Map(set)) m.SetTexture("_BaseColorMap", Map(set));
            m.SetColor("_BaseColor", tint);
            m.SetTexture("_NormalMap", Map(set + "N"));
            m.SetTexture("_MaskMap", Map(set + "M"));
            // On non-metal materials the otherwise unused red channel carries
            // the coverage of water lenses and the clear coat under them.
            if (set == "Fleece" || set == "Rib" || set == "Denim" || set == "Hide" || set == "Skin")
            {
                m.SetTexture("_CoatMaskMap", Map(set + "M"));
                m.SetFloat("_CoatMask", .71f);
            }
            m.SetFloat("_MetallicRemapMin", metal);
            m.SetFloat("_MetallicRemapMax", metal);
            m.SetFloat("_NormalScale", strength);
            m.SetFloat("_SmoothnessRemapMin", roughFloor);
            m.SetFloat("_SmoothnessRemapMax", gloss);
            HDMaterial.ValidateMaterial(m);
            if (set == "Fleece" || set == "Rib" || set == "Denim" || set == "Hide") Wash(m);
            materials[key] = m;
            return m;
        }

        Material Plain(string name, Color tint, float metal, float gloss)
        {
            if (materials.TryGetValue(name, out var cached)) return cached;
            Material m = Own(new Material(Shader.Find("HDRP/Lit")) { name = name });
            m.SetColor("_BaseColor", tint);
            m.SetFloat("_Metallic", metal);
            m.SetFloat("_Smoothness", gloss);
            HDMaterial.ValidateMaterial(m);
            materials[name] = m;
            return m;
        }
    }
}
