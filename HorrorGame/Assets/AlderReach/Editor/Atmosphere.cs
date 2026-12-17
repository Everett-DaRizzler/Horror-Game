using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static class Atmosphere
    {
        static float F(float x, float y)
        {
            float a = 0, w = .5f;
            for (int i = 0; i < 6; i++)
            {
                a += PerlinNoise(x, y) * w;
                x = x * 2.13f + 55;
                y = y * 2.13f + 35;
                w *= .51f;
            }

            return a;
        }

        static Material Veil(string key, Texture2D tex, Color col)
        {
            var m = new Material(Shader.Find("HDRP/Unlit"))
            {
                name = key,
                renderQueue = 3000
            };
            m.SetColor("_UnlitColor", col);
            m.SetTexture("_UnlitColorMap", tex);
            m.SetFloat("_SurfaceType", 1);
            m.SetFloat("_BlendMode", 0);
            m.SetFloat("_DoubleSidedEnable", 1);
            m.SetFloat("_TransparentZWrite", 0);
            m.SetFloat("_EnableFogOnTransparent", 1);
            HDMaterial.ValidateMaterial(m);
            Save(m);
            return m;
        }

        public static GameObject Sun(Camera cam)
        {
            var old = parent;
            parent = cam.transform.parent;
            Group("Sun · morning glare");
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, true)
            {
                name = "Forward scattering",
                wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < 256; y++)
                for (int x = 0; x < 256; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(128, 128)) / 128;
                    float l = Exp(-d * 5.65f) * .5f + Exp(-d * 24) * .72f + SmoothStep(1, 0, InverseLerp(.025f, .038f, d));
                    t.SetPixel(x, y, new Color(1, .84f, .55f, Clamp01(l)));
                }

            t.Apply();
            Save(t);
            var glare = Veil("Sun · amber aureole", t, new Color(1, .86f, .71f, 1));
            glare.SetFloat("_EnableFogOnTransparent", 0);
            glare.SetFloat("_BlendMode", 1);
            HDMaterial.ValidateMaterial(glare);
            var p = Builder.origins[0] + V(-5, 1.57f, -3.2f);
            var dir = -(Quaternion.Euler(20.1f, 172, 0) * Vector3.forward);
            var center = p + dir * 2650;
            var right = Vector3.Cross(Vector3.up, dir).normalized * 358;
            var up = Vector3.Cross(dir, right);
            Panel(center - right - up, center + right - up, center + right + up, center - right + up, glare, 0, 0, 1, 1);
            Ball(center, V(28.65f, 28.65f, 28.65f), Glow("ffe4b3", 1340000));
            var g = Flush(false);
            g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            parent = old;
            return g;
        }

        public static Material Rain()
        {
            var t = new Texture2D(16, 64, TextureFormat.RGBA32, true)
            {
                name = "Falloff",
                wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 16; x++)
                {
                    float v = Sin((x + .5f) * PI / 16), u = Sin((y + .5f) * PI / 64);
                    t.SetPixel(x, y, new Color(1, 1, 1, v * v * u));
                }

            t.Apply();
            Save(t);
            return Veil("Wind streaks", t, new Color(.795f, .85f, .93f, .41f));
        }

        public static void Mist()
        {
            var t = new Texture2D(512, 128, TextureFormat.RGBA32, true)
            {
                name = "Valley mist",
                wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 512; x++)
                {
                    float u = x / 511f, v = y / 127f;
                    float w = Sin(u * PI) * Sin(v * PI), density = Clamp01((F(1 + u * 7, v * 2.35f + 47) - .22f) * 2.5f);
                    t.SetPixel(x, y, new Color(1, 1, 1, w * w * density * density));
                }

            t.Apply();
            Save(t);
            var m = Veil("Orographic cloud", t, new Color(.64f, .71f, .76f, .34f));
            var r = new System.Random(3981);
            float R(float a, float b) => Lerp(a, b, (float)r.NextDouble());
            Group("Mist · valley inversions");
            for (int i = 0; i < 185; i++)
            {
                float x = R(-940, 940), z = R(-860, 1020);
                float y = R(27, 95), angle = R(-PI, PI), s = R(68, 259);
                Vector3 p = V(x, y, z), half = V(Cos(angle), 0, Sin(angle)) * s, h = V(0, R(14, 53), 0);
                Panel(p - half - h, p + half - h, p + half + h, p - half + h, m, 0, 0, 1, 1);
            }

            for (int j = 0; j < 225; j++)
            {
                float angle = R(-PI, PI), distance = R(840, 1800);
                var p = V(Cos(angle) * distance, R(128, 276), Sin(angle) * distance);
                var half = V(Sin(angle), 0, -Cos(angle)) * R(210, 530);
                var h = V(0, R(42, 115), 0);
                Panel(p - half - h, p + half - h, p + half + h, p - half + h, m, 0, 0, 1, 1);
            }

            var g = Flush(false);
            g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var low = Veil("Mist in timber", t, new Color(.47f, .55f, .6f, .205f));
            for (int n = 2; n < 10; n++)
            {
                if (n == 5 || n == 7)
                    continue;
                var o = Builder.origins[n];
                Group("Ground mist " + n);
                for (int j = 0; j < 13; j++)
                {
                    float angle = R(0, 2 * PI);
                    var p = o + V(Sin(angle), 0, Cos(angle)) * R(n == 4 ? 16 : 30, 76) + Vector3.up * R(2, 9);
                    var half = V(-Cos(angle), 0, Sin(angle)) * R(13, 38);
                    var h = Vector3.up * R(4, 14);
                    Panel(p - half - h, p + half - h, p + half + h, p - half + h, low, 0, 0, 1, 1);
                }

                Flush(false).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }
}
