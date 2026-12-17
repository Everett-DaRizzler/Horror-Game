using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

namespace Alder
{
    public static class SurfaceWeather
    {
        // Periodic broad depressions and fine grading. The originals remain unchanged.
        static float Periodic(float u, float v, float f)
        {
            float x = u * f + 87.2f, y = v * f + 11.04f;
            float a = SmoothStep(0, 1, u), b = SmoothStep(0, 1, v);
            return Lerp(Lerp(PerlinNoise(x, y), PerlinNoise(x - f, y), a), Lerp(PerlinNoise(x, y - f), PerlinNoise(x - f, y - f), a), b);
        }

        static Texture2D Field(Texture source, string key)
        {
            const int n = 768;
            var image = new Texture2D(n, n, TextureFormat.RGBA32, true, true)
            {
                name = key + " · pooled runoff",
                anisoLevel = 8
            };
            var old = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(n, n, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            try
            {
                Graphics.Blit(source, rt);
                RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, n, n), 0, 0, false);
            }
            finally
            {
                RenderTexture.active = old;
                RenderTexture.ReleaseTemporary(rt);
            }

            var pixels = image.GetPixels32();
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    int idx = j * n + i;
                    float u = (float)i / n, v = (float)j / n;
                    float oldGloss = pixels[idx].a / 255f;
                    float channel = Periodic(u, v, 3.74f) * .55f + Periodic(u, v, 10.6f) * .23f + Periodic(u, v, 24.5f) * .154f + Periodic(u, v, 58.3f) * .066f;
                    float puddle = SmoothStep(0, 1, InverseLerp(.523f, .622f, channel + oldGloss * .041f));
                    float gloss = Lerp(.34f * oldGloss + .39f * channel, .928f + .072f * oldGloss, puddle);
                    pixels[idx] = new Color32(255, (byte)(255 - 17 * puddle), 255, (byte)(255 * Clamp01(gloss)));
                }

            image.SetPixels32(pixels);
            image.Apply(true, true);
            Kit.Save(image);
            return image;
        }

        public static void RelayLane()
        {
            // Water collects in the twin depressions left by vehicles on the curve.
            // The same continuous field controls colour, microfacets and the physical rut depth.
            const int w = 512, h = 1536;
            var baseMat = Kit.M("797666", "gravel", .76f);
            var lane = new Material(baseMat)
            {
                name = "North Spur · storm runoff"
            };
            float Wet(float x, float z)
            {
                float dx = x - .43f * Sin(.29f * z + 1.4f) + .16f;
                float d = Abs(Abs(dx) - .94f) + .091f * Sin(z * 1.23f) + .21f * (PerlinNoise(x * 2.9f + 130, z * 1.62f + 30) - .48f);
                float loss = .3f * PerlinNoise(37 + x * 2.28f, 284 + z * 1.55f) + .13f * PerlinNoise(77 + x * 5f, 58 + z * 4.87f) + .043f * PerlinNoise(50 + x * 17, 63 + z * 18);
                float water = Exp(-Max(.0f, d) * Max(.0f, d) / .176f) * .62f + .68f * PerlinNoise(93 + x * .8f, 121 + z * .38f) - loss;
                return SmoothStep(0, 1, InverseLerp(.41f, .686f, water));
            }

            var mask = new Texture2D(w, h, TextureFormat.RGBA32, true, true)
            {
                name = "Spur · depth and roughness",
                anisoLevel = 8
            };
            var finish = new Texture2D(w, h, TextureFormat.RGBA32, true, true)
            {
                name = "Spur · shallow ripples",
                anisoLevel = 8
            };
            var pixels = new Color32[h * w];
            var normals = new Color32[h * w];
            var rng = new System.Random(10928);
            for (int row = 0; row < h; row++)
                for (int col = 0; col < w; col++)
                {
                    float x = -2.698f + 6.5f * col / (w - 1f), z = -6.25f + 28.5f * row / (h - 1f);
                    float wet = Wet(x, z);
                    float grit = (float)rng.NextDouble();
                    float tex = PerlinNoise(x * 11 + 120, z * 13 + 40);
                    float level = Lerp(.135f + .376f * tex + .135f * grit, .937f + .049f * tex, wet);
                    int i = row * w + col;
                    float tilt = Lerp(.32f, .024f, wet);
                    float large = PerlinNoise(x * 4.37f + 123, z * 3.07f + 44);
                    float nx = tilt * (.83f * (PerlinNoise(x * 23.3f + 52, z * 26.92f + 31) - .5f) + grit - .5f + .42f * (large - .48f));
                    float ny = tilt * (.93f * (PerlinNoise(x * 17.5f + 26, z * 22.51f + 15) - .5f) + (float)rng.NextDouble() - .5f + .41f * (tex - .5f));
                    if (wet > .67f)
                    {
                        nx *= .28f;
                        ny *= .28f;
                    }

                    normals[i] = new Color32((byte)(127 + nx * 131), (byte)(127 + ny * 131), 255, 255);
                    pixels[i] = new Color32(0, (byte)(246 - 51 * wet), 255, (byte)(level * 255));
                }

            mask.SetPixels32(pixels);
            mask.Apply(true, true);
            Kit.Save(mask);
            finish.SetPixels32(normals);
            finish.Apply(true, true);
            Kit.Save(finish);
            lane.SetTexture("_MaskMap", mask);
            lane.SetTexture("_NormalMap", finish);
            lane.SetFloat("_SmoothnessRemapMin", .29f);
            lane.SetFloat("_SmoothnessRemapMax", .995f);
            lane.SetColor("_BaseColor", Kit.C("636360"));
            lane.SetFloat("_NormalScale", 1.15f);
            // Correlate damp albedo with the gravel instead of projecting separate patch meshes.
            var key = baseMat.GetTexture("_BaseColorMap");
            var colormap = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "Spur · wet aggregate",
                anisoLevel = 8
            };
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active;
            try
            {
                Graphics.Blit(key, rt, new Vector2(2.6f, 11.4f), Vector2.zero);
                RenderTexture.active = rt;
                colormap.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
            }
            finally
            {
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
            }

            var colors = colormap.GetPixels32();
            for (int i = 0; i < colors.Length; i++)
            {
                float wet = (246 - pixels[i].g) / 51f;
                colors[i] = Color.Lerp(colors[i], new Color(.39f, .413f, .42f, 1), wet * .85f);
            }

            colormap.SetPixels32(colors);
            colormap.Apply(true, true);
            Kit.Save(colormap);
            lane.SetTexture("_BaseColorMap", colormap);
            UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(lane);
            Kit.Save(lane);
            Vector3 P(int i, int j)
            {
                float x = -2.698f + 6.5f * i / 52, z = -6.25f + 28.5f * j / 228;
                return Kit.V(x, .0032f + .012f * (1 - Wet(x, z)), z);
            }

            for (int j = 0; j < 228; j++)
                for (int i = 0; i < 52; i++)
                    Kit.Panel(P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1), lane, i / 52f, j / 228f, 1 / 52f, 1 / 228f);
        }

        public static void Fit(Material[] surfaces)
        {
            Texture2D gravel = null, tar = null;
            foreach (var m in surfaces)
            {
                var original = m.GetTexture("_MaskMap");
                if (original == null)
                    continue;
                if (m.name.StartsWith("gravel"))
                {
                    if (!gravel)
                        gravel = Field(original, "Gravel");
                    m.SetTexture("_MaskMap", gravel);
                }
                else
                {
                    if (!tar)
                        tar = Field(original, "Asphalt");
                    m.SetTexture("_MaskMap", tar);
                }

                EditorUtility.SetDirty(m);
            }
        }
    }
}
