using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    public static partial class RiverBuilder
    {
        // Both layers share continuously bent, metre-scaled stream coordinates. The
        // gravity field and faster foam field are sampled in HDRP's vertex stage.
        // Pixel normals derive from those same fields. Independent fine normals
        // come from CurrentMaps and travel across the main current in the wind.
        sealed class WaterSkin
        {
            public Texture2D height, color, normal, mask;
        }

        static float Bits(int x, int y)
        {
            unchecked
            {
                uint v = (uint)x * 0x68e31da4u ^ (uint)y * 0xb5297a4du ^ 0x734621fb;
                v ^= v >> 16; v *= 0x7feb352du; v ^= v >> 15; v *= 0x846ca68bu; v ^= v >> 16;
                return (v & 0x00ffffffu) * (1f / 16777216f);
            }
        }

        // C1-continuous periodic noise, including derivatives at both seams.
        static float Grain(float x, float y, int w, int h)
        {
            x *= w; y *= h;
            int a = FloorToInt(x), b = FloorToInt(y);
            float u = Ease(x - a), v = Ease(y - b);
            a = (a % w + w) % w; b = (b % h + h) % h;
            int c = (a + 1) % w, d = (b + 1) % h;
            return LerpUnclamped(LerpUnclamped(Bits(a,b), Bits(c,b), u), LerpUnclamped(Bits(a,d), Bits(c,d), u), v);
        }

        static float Ease(float v) { v = Clamp01(v); return v * v * (3 - 2 * v); }
        static byte Unit(float v) => (byte)(Clamp01(v) * 255 + .5f);

        static Texture2D Store(string name, int size, Color32[] pixels, bool linear = true, bool clamp = false)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, linear)
            {
                wrapMode = clamp ? TextureWrapMode.Clamp : TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear, anisoLevel = 6, name = name
            };
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            Kit.Save(tex);
            return tex;
        }

        static WaterSkin BakeSkin(bool white)
        {
            const int n = 512;
            const float tau = 2 * PI;
            string label = white ? "Hydraulic foam • " : "Rain-swollen current • ";
            var dye = new Color32[n * n];
            var rough = new Color32[n * n];
            var slope = new Color32[n * n];
            var height = new Color32[n * n];
            var crest = new float[n * n];

            for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float s = (i + .5f) / n, t = (j + .5f) / n;
                int k = j * n + i;
                float side = Grain(s, t, 5, 4) - .5f, run = Grain(s - .45f, t, 4, 5) - .5f;
                float curl = Grain(s, t, 11, 16) - .5f;
                float u = s + .092f * side + .014f * curl;
                float v = t + .074f * run + .014f * curl;
                float surge = Grain(u, v, 7, 9) - .5f;
                float packet = Grain(u + .37f, v, 4, 3);
                float lip = (.48f + .61f * packet) * Sin(tau * (3 * u + 5 * v) + 3.6f * side)
                          + (.81f - .46f * packet) * Sin(tau * (7 * v - 2 * u) + 2.6f * run)
                          + .34f * Sin(tau * (10 * v + 6 * u) + 3.1f * curl)
                          + .27f * Sin(tau * (8 * u - 5 * v) - 4.28f * surge);
                // Broad crests steepen asymmetrically on the downstream face.
                float h = .5f + .111f * lip + .032f * (lip * lip - .67f) + .358f * surge + .061f * side;
                if (white) h += .111f * curl;
                height[k] = new Color32(Unit(h), 0, 0, 255);

                // Two finer bands of wind riffles remain in the pixel normal only.
                float r = Grain(u, v, 29, 47) - .5f;
                float ripple = Grain(u + .009f * r, v, 68, 103) - .5f;
                float fine = Grain(u, v, 176, 194);
                crest[k] = h + .109f * r + .046f * ripple + .024f * fine;
                float warp = .011f * r + .002f * ripple;
                float ligament = 1 - Ease(Abs(Grain(u + warp, v - warp, 29, 9) - .52f) * 10);
                float cell = Grain(u + warp, v, 57, 36);
                float filament = 1 - Ease(Abs(cell - .49f + .12f * ripple) * 10);
                float fizz = Ease((fine + .38f * ripple - .779f) * 5);
                float wisp = Ease(1 - Abs(Grain(u + .014f * r, v + .015f * curl, 13, 17) - .48f
                                               + .119f * ripple + .072f * r) * 13.4f);
                float aeration = Clamp01(.48f + .84f * surge + .41f * curl + .48f * r);
                float foam = Clamp01(.199f * aeration + .55f * ligament * aeration + .39f * filament + .42f * fizz
                                     + .41f * wisp + .58f * Ease((aeration + ripple * .32f - .51f) * 3.69f));
                if (!white)
                {
                    float breaker = Ease((h + r * .26f + .098f * curl - .684f) * 6.18f);
                    foam = Clamp01(foam * (.057f + .63f * breaker) + .279f * wisp * aeration + .099f * ligament * fizz);
                }
                float light = .083f * side + .066f * run + .052f * r + .026f * ripple + .055f * surge;
                Color water = white ? new Color(.19f, .313f, .317f) : new Color(.121f, .221f, .205f);
                water += new Color(light, light, light, 0);
                dye[k] = Color.Lerp(water, new Color(.904f, .928f, .928f), foam);
                rough[k] = new Color32(0, 255, Unit(.8f + .24f * side), Unit(.944f - .588f * foam + .052f * ripple));
            }

            for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float dx = crest[j * n + (i + n - 1) % n] - crest[j * n + (i + 1) % n];
                float dy = crest[((j + n - 1) % n) * n + i] - crest[((j + 1) % n) * n + i];
                Vector3 dir = new Vector3(dx * 2.17f, dy * 2.3f, 1).normalized;
                slope[k] = new Color32(Unit(.5f + .5f * dir.x), Unit(.5f + .5f * dir.y), Unit(.5f + .5f * dir.z), 255);
            }
            return new WaterSkin {
                height = Store(label + "gravity displacement", n, height),
                color = Store(label + "entangled spindrift", n, dye, false),
                normal = Store(label + "cross chop", n, slope),
                mask = Store(label + "surface scattering", n, rough)
            };
        }

        static void Skin(Material m, string slot, WaterSkin skin, Texture detail, float period, float amplitude, float opacity)
        {
            bool white = slot == "1";
            m.SetTexture("_BaseColorMap" + slot, skin.color);
            m.SetColor("_BaseColor" + slot, new Color(1,1,1,opacity));
            m.SetTexture("_NormalMap" + slot, skin.normal);
            m.SetFloat("_NormalScale" + slot, white ? 1.21f : 1.06f);
            m.SetTexture("_MaskMap" + slot, skin.mask);
            m.SetFloat("_Metallic" + slot, 0);
            m.SetFloat("_SmoothnessRemapMin" + slot, white ? .26f : .41f);
            m.SetFloat("_SmoothnessRemapMax" + slot, white ? .9f : .976f);
            m.SetTexture("_HeightMap" + slot, skin.height);
            m.SetFloat("_HeightMapParametrization" + slot, 0);
            m.SetFloat("_HeightMin" + slot, -amplitude * 50);
            m.SetFloat("_HeightMax" + slot, amplitude * 50);
            m.SetFloat("_HeightAmplitude" + slot, amplitude);
            m.SetFloat("_HeightCenter" + slot, .5f);
            m.SetTextureScale("_BaseColorMap" + slot, Vector2.one / period);
            m.SetFloat("_LinkDetailsWithBase" + slot, 0);
            m.SetFloat("_DetailNormalScale" + slot, white ? .97f : .51f);
            m.SetFloat("_DetailAlbedoScale" + slot, white ? 1.06f : .27f);
            m.SetFloat("_DetailSmoothnessScale" + slot, .43f);
            m.SetTexture("_DetailMap" + slot, detail);
            m.SetTextureScale("_DetailMap" + slot, Vector2.one / (white ? 1.18f : 2.43f));
        }

        static Material Surface(Section section, WaterSkin deep, WaterSkin white, Texture detail)
        {
            var m = new Material(Shader.Find("HDRP/LayeredLit")) { name = section.name + " • standing waves & entrained air" };
            m.SetFloat("_LayerCount", 2);
            m.SetFloat("_VertexColorMode", 1); // R is the fraction of aerated water at each point.
            m.SetFloat("_DisplacementMode", 1);
            m.SetFloat("_DisplacementLockTilingScale", 0);
            m.SetFloat("_DisplacementLockObjectScale", 0);
            m.SetFloat("_SupportDecals", 0);
            m.SetFloat("_DoubleSidedEnable", 1);
            m.SetFloat("_DoubleSidedNormalMode", 1);
            m.SetFloat("_ReceivesSSR", 1);
            bool river = section.mode == Mode.River, creek = section.mode == Mode.Creek;
            // Keep the deep, silt-laden channel opaque for reliable depth, SSR
            // and fog. The shallower creek reveals some of its gravel bed.
            if (creek)
            {
                m.SetFloat("_SurfaceType", 1);
                m.SetFloat("_BlendMode", 0);
                m.SetFloat("_EnableFogOnTransparent", 1);
                m.SetFloat("_EnableBlendModePreserveSpecularLighting", 1);
                m.SetFloat("_TransparentZWrite", 1);
                m.renderQueue = (int)RenderQueue.Transparent - 16;
            }
            Skin(m, "0", deep, detail, river ? 15.56f : creek ? 4.98f : 7.45f,
                 river ? .529f : creek ? .171f : .208f, creek ? .777f : 1);
            Skin(m, "1", white, detail, river ? 9.14f : creek ? 3.07f : 4.55f,
                 river ? .608f : creek ? .261f : .268f, 1);
            HDMaterial.ValidateMaterial(m);
            if (!m.IsKeywordEnabled("_VERTEX_DISPLACEMENT") || !m.IsKeywordEnabled("_LAYER_MASK_VERTEX_COLOR_MUL")
                || !m.IsKeywordEnabled("_HEIGHTMAP0") || !m.IsKeywordEnabled("_HEIGHTMAP1"))
                throw new InvalidOperationException("HDRP did not enable the river displacement or foam blend.");
            Kit.Save(m);
            return m;
        }

        static Material SpraySkin(bool sheet)
        {
            const int n = 128;
            var pixels = new Color32[n*n];
            for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float u = (i + .5f) / n, v = (j + .5f) / n;
                float x = u * 2 - 1, y = v * 2 - 1;
                float noise = Grain(u, v, 24, 12) - .5f;
                float a;
                if (sheet)
                {
                    // U across an expanding ripple crest. V tracks its age.
                    float lip = Ease(1 - Abs(x + .16f + noise * .22f) * 2.56f);
                    float tail = .41f * Ease(1 - Abs(x - .39f + noise * .16f) * 2.74f);
                    a = (lip + tail) * (1 - Ease(v)) * Clamp01(.81f + noise);
                }
                else
                {
                    float radius = Sqrt(x*x + y*y);
                    float shell = Ease((1 - radius + noise * .067f) * 3);
                    a = shell * (.26f + .38f * Ease(radius * 1.8f) + .23f * Ease(.6f + y));
                }
                pixels[j*n+i] = new Color32(207, 223, 225, Unit(a));
            }
            string label = sheet ? "Advecting contact crests" : "Cold spindrift";
            var m = new Material(Shader.Find("HDRP/Lit")) { name = label };
            m.SetTexture("_BaseColorMap", Store(label, n, pixels, false, true));
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_SurfaceType", 1);
            m.SetFloat("_Smoothness", sheet ? .45f : .67f);
            m.SetFloat("_BlendMode", 0);
            m.SetFloat("_TransparentZWrite", 0);
            m.SetFloat("_EnableFogOnTransparent", 1);
            m.SetFloat("_EnableBlendModePreserveSpecularLighting", 0);
            m.SetFloat("_DoubleSidedEnable", 1);
            m.SetFloat("_DoubleSidedNormalMode", 1);
            m.renderQueue = (int)RenderQueue.Transparent + (sheet ? 2 : 3);
            HDMaterial.ValidateMaterial(m);
            Kit.Save(m);
            return m;
        }
    }
}
