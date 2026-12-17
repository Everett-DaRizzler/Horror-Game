using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // Editor bake. Four shared mipmapped RGBA textures, approximately 2.5 MiB.
    public static class CurrentMaps
    {
        const int N = 384, Fine = 192;
        const float Tau = 2 * PI;
        static float Hash(int x, int y)
        {
            unchecked
            {
                uint v = (uint)x * 0x529a1ea5u + (uint)y * 0x68e31da4u + 0x24fc336fu;
                v ^= v >> 16;
                v *= 0x7feb352du;
                v ^= v >> 15;
                v *= 0x846ca68bu;
                v ^= v >> 16;
                return (v & 65535) / 32767.5f - 1f;
            }
        }

        // Periodic value noise with independently selected transverse and
        // longitudinal frequencies. All harmonics repeat at the tile edge.
        static float Field(float u, float v, int sx, int sy)
        {
            u *= sx;
            v *= sy;
            int i = FloorToInt(u), j = FloorToInt(v);
            float x = u - i, y = v - j;
            x = x * x * (3 - 2 * x);
            y = y * y * (3 - 2 * y);
            i = (i % sx + sx) % sx;
            j = (j % sy + sy) % sy;
            int a = (i + 1) % sx, b = (j + 1) % sy;
            float p = Hash(i, j), q = Hash(i, b);
            return (p + (Hash(a, j) - p) * x) * (1 - y) + (q + (Hash(a, b) - q) * x) * y;
        }

        static byte Byte(float x) => (byte)(Clamp01(x) * 255f + .5f);
        static Texture2D Bake(string name, int n, Color32[] data, bool linear = true)
        {
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true, linear)
            {
                name = "Current · " + name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 5
            };
            tex.SetPixels32(data);
            tex.Apply(true, false);
            Kit.Save(tex);
            return tex;
        }

        static Color32 Slope(float[] field, int i, int j, int n, float gain)
        {
            int row = j * n;
            float x = gain * (field[row + (i + n - 1) % n] - field[row + (i + 1) % n]);
            float y = gain * (field[((j + n - 1) % n) * n + i] - field[((j + 1) % n) * n + i]);
            float t = .5f / Sqrt(1 + x * x + y * y);
            return new Color32(Byte(.5f + t * x), Byte(.5f + t * y), Byte(.5f + t), 255);
        }

        public static void Setup(Material river, Material basin)
        {
            if (!Kit.parent || !river || !basin || river == basin)
                throw new System.ArgumentException("Water setup requires a landscape and distinct river and basin materials.");
            float[] swell = new float[N * N], ripple = new float[Fine * Fine];
            var albedo = new Color32[N * N];
            var normal = new Color32[N * N];
            var mask = new Color32[N * N];
            var detail = new Color32[Fine * Fine];
            for (int j = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                {
                    int k = j * N + i;
                    float u = (float)i / N, v = (float)j / N;
                    float curl = Field(u + .23f, v, 4, 3), pass = Field(u, v + .29f, 5, 6);
                    float x = u + .034f * curl + .011f * Field(u, v, 11, 8);
                    float y = v + .042f * pass + .014f * Field(u, v, 13, 9);
                    float wake = Field(x, y, 18, 28), facet = Field(x, y, 44, 76);
                    float wave = Sin(Tau * (x * 4 + y * 19) + 2.1f * curl) + .62f * Sin(Tau * (-x * 12 + y * 29) - 1.5f * pass);
                    float rough = Field(u, v, 106, 126);
                    swell[k] = .67f * wake + .172f * wave + .16f * facet + .045f * rough;
                    float strand = Abs(Field(x + .003f * rough, y, 23, 11));
                    float foam = Clamp01(1 - strand * 8.1f) * Clamp01((wake + .49f * facet + .21f * rough - .08f) * 1.45f);
                    foam = Clamp01(foam + .6f * Clamp01((facet + .41f * rough - .87f) * 4) * Clamp01(wake + .28f));
                    float h = .045f * pass + .042f * wake + .021f * rough;
                    albedo[k] = new Color32(Byte(.223f + h + .48f * foam), Byte(.312f + h + .43f * foam), Byte(.318f + h + .435f * foam), 255);
                    mask[k] = new Color32(0, 255, Byte(.86f + .1f * curl), Byte(.89f + .078f * facet - .54f * foam));
                }

            for (int j = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                    normal[j * N + i] = Slope(swell, i, j, N, .52f);
            for (int j = 0; j < Fine; j++)
                for (int i = 0; i < Fine; i++)
                {
                    float u = (float)i / Fine, v = (float)j / Fine;
                    float drift = .016f * Field(u, v, 7, 5);
                    ripple[j * Fine + i] = .62f * Field(u + drift, v - drift, 34, 53) + .38f * Field(u, v, 64, 71);
                }

            for (int j = 0; j < Fine; j++)
                for (int i = 0; i < Fine; i++)
                {
                    int k = j * Fine + i;
                    var n = Slope(ripple, i, j, Fine, .35f);
                    // HDRP Lit detail packing: albedo, tangent Y, smoothness, tangent X.
                    detail[k] = new Color32(Byte(.5f + .043f * ripple[k]), n.g, Byte(.5f - .11f * ripple[k]), n.r);
                }

            var colorTex = Bake("ripples and breaking crests", N, albedo, false);
            var normalTex = Bake("gravity waves", N, normal);
            var maskTex = Bake("foam roughness", N, mask);
            var detailTex = Bake("wind riffles", Fine, detail);
            var channels = new List<AlderCurrent.Channel>();
            var targets = Kit.parent.GetComponentsInChildren<MeshRenderer>(true);
            foreach (Material mat in new[]
            {
                river,
                basin
            }

            )
            {
                bool rapid = mat == basin;
                // Main channel UVs run 6.5 tiles over 86 m across and 4.5/10 m downstream.
                // The top face of the basin has .42 UV units per metre on both axes.
                Vector2 metres = rapid ? new Vector2(1 / .42f, 1 / .42f) : new Vector2(86 / 6.5f, 10 / 4.5f);
                float period = rapid ? 5.84f : 13.57f, secondary = rapid ? 1.72f : 2.86f;
                Vector2 main = metres / period, fine = metres / secondary;
                mat.SetTexture("_BaseColorMap", colorTex);
                mat.SetTexture("_NormalMap", normalTex);
                mat.SetTexture("_MaskMap", maskTex);
                mat.SetTexture("_DetailMap", detailTex);
                mat.SetTextureScale("_BaseColorMap", main);
                mat.SetTextureScale("_DetailMap", fine);
                mat.SetColor("_BaseColor", rapid ? new Color(.82f, .89f, .96f) : Color.white);
                mat.SetFloat("_Metallic", 0);
                mat.SetFloat("_MetallicRemapMin", 0);
                mat.SetFloat("_MetallicRemapMax", 0);
                mat.SetFloat("_SmoothnessRemapMin", .41f);
                mat.SetFloat("_SmoothnessRemapMax", .954f);
                mat.SetFloat("_LinkDetailsWithBase", 0);
                mat.SetFloat("_NormalScale", rapid ? 1.57f : 1.07f);
                mat.SetFloat("_DetailNormalScale", rapid ? .87f : .59f);
                mat.SetFloat("_DetailSmoothnessScale", .46f);
                mat.SetFloat("_DetailAlbedoScale", .23f);
                HDMaterial.ValidateMaterial(mat);
                UnityEditor.EditorUtility.SetDirty(mat);
                foreach (var target in targets)
                {
                    var list = target.sharedMaterials;
                    for (int k = 0; k < list.Length; k++)
                        if (list[k] == mat)
                            channels.Add(new AlderCurrent.Channel { target = target, slot = k, mainScale = main, capillaryScale = fine, mainSpeed = new Vector2(.028f, rapid ? -.83f : -1.23f) / period, capillarySpeed = new Vector2(rapid ? -.141f : .139f, rapid ? -.54f : -.84f) / secondary });
                }
            }

            // Leave the fixed whitewater map registered to the rocks and move only the small waves.
            var creek = Kit.M("FEFEF9", "water", .61f);
            creek.SetTexture("_DetailMap", detailTex);
            creek.SetFloat("_LinkDetailsWithBase", 0);
            creek.SetTextureScale("_DetailMap", new Vector2(3.9f, 31.5f));
            creek.SetFloat("_DetailNormalScale", 1.28f);
            creek.SetFloat("_DetailAlbedoScale", .63f);
            creek.SetFloat("_DetailSmoothnessScale", .53f);
            HDMaterial.ValidateMaterial(creek);
            UnityEditor.EditorUtility.SetDirty(creek);
            foreach (var target in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
            {
                var list = target.sharedMaterials;
                for (int i = 0; i < list.Length; i++)
                    if (list[i] == creek)
                        channels.Add(new AlderCurrent.Channel { target = target, slot = i, mainScale = Vector2.one, capillaryScale = new Vector2(3.9f, 31.5f), capillarySpeed = new Vector2(.013f, -.63f) });
            }

            if (channels.Count < 3)
                throw new System.InvalidOperationException("Build river, creek and basin geometry before assigning currents.");
            var motion = Kit.parent.gameObject.GetComponent<AlderCurrent>();
            if (!motion)
                motion = Kit.parent.gameObject.AddComponent<AlderCurrent>();
            motion.channels = channels.ToArray();
        }
    }
}
