using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;

namespace Alder
{
    public static partial class BanksBuilder
    {
        sealed partial class Library
        {
            public readonly Shape[] erratic = new Shape[14], shelf = new Shape[7], shingle = new Shape[9];
            void MakeStoneLibrary()
            {
                var rng = new Random(572791);
                for (int n = 0; n < erratic.Length; n++)
                {
                    var b = new Geo();
                    Boulder(b, rng, stone, Vector3.zero, V(1.07f, 1, R(rng, .76f, 1.06f)), 0, 17, 9);
                    // An offset fracture plane breaks up the crown of some forms.
                    if (n % 3 == 1)
                        Boulder(b, rng, stone, V(.34f, .51f, -.06f), V(.62f, .51f, .60f), -.33f, 12, 6);
                    erratic[n] = b.Make("River erratic • joint set " + (n + 1));
                }
                for (int n = 0; n < shelf.Length; n++)
                {
                    var b = new Geo();
                    float pitch = R(rng, -.2f, .2f);
                    // Bedding planes share an inclination but the faces are
                    // staggered along a fault, including small broken-off slabs.
                    for (int j = 0; j < 4; j++)
                    {
                        float x = R(rng, -.26f, .26f);
                        var p = V(x, -.37f + j * .27f + x * pitch, .051f * j);
                        Boulder(b, rng, stone, p, V(R(rng, 1.22f, 2.1f), R(rng, .24f, .48f), R(rng, .68f, 1.06f)), pitch, 13, 5);
                    }
                    for (int j = 0; j < 6; j++)
                    {
                        float x = R(rng, -2.13f, 2.13f), r = R(rng, .19f, .61f);
                        Boulder(b, rng, stone, V(x, R(rng, -.18f, .04f), R(rng, -.86f, .95f)), V(r, r * .68f, r * .85f), pitch, 8, 4);
                    }
                    shelf[n] = b.Make("Basalt seam • fractured bedding " + (n + 1));
                }
                for (int n = 0; n < shingle.Length; n++)
                {
                    var b = new Geo();
                    for (int j = 0; j < 41; j++)
                    {
                        // Sorting by current puts the largest fragments at
                        // the upstream nose and the finer grit in a taper.
                        float u = R(rng, 0, 1);
                        float r = (.038f + .21f * Pow(R(rng, 0, 1), 2)) * Lerp(1, .45f, u);
                        float x = Lerp(-1.36f, 1.56f, u);
                        float z = .12f * Sin(x * 3.68f) + R(rng, -.61f, .61f) * (1.25f - u * .67f);
                        var p = V(x, -.071f * r, z);
                        Boulder(b, rng, stone, p, V(r, r * R(rng, .43f, .87f), r * R(rng, .56f, .94f)), R(rng, -.2f, .2f), j < 7 ? 7 : 5, 3);
                    }
                    shingle[n] = b.Make("Wet cobbles • graded fragments " + (n + 1));
                }
            }
        }

        // Wind a continuous skin around a superellipsoid, clip it on two
        // oblique joint planes, then add correlated chips and moss by exposure.
        // The deep toe lets the same mesh root into talus or the submerged bed.
        static void Boulder(Geo geo, Random rng, Material material, Vector3 center, Vector3 size, float pitch, int sectors, int rings)
        {
            float phase = R(rng, 0, Tau), seed = R(rng, .2f, 113f);
            float power = R(rng, 2.03f, 4.61f);
            float tilt = R(rng, -.19f, .21f);
            float hue = Pow(R(rng, .045f, .98f), 1.78f);
            float growth = R(rng, -.39f, .85f);
            var joint = Dir(phase + .84f);
            var cleave = Dir(phase + 3.08f);
            var q = Quaternion.Euler(tilt * 28, R(rng, -16, 16), pitch * Rad2Deg);
            Vector3 Map(Vector3 v) => center + q * Vector3.Scale(v, size);
            int first = geo.points.Count;
            for (int j = 0; j < rings; j++)
            {
                float t = j / (rings - 1f);
                float y = Lerp(-.87f, .81f, t);
                float width = 1 - .34f * Pow(Abs(y), 2.6f) - .18f * Ease(.50f, 1, y);
                for (int k = 0; k < sectors; k++)
                {
                    float a = k * Tau / sectors + phase + .045f * Sin(3 * k + seed + 1.24f * j);
                    var dir = Dir(a);
                    float radius = width / Pow(Pow(Abs(dir.x), power) + Pow(Abs(dir.z), power), 1 / power);
                    radius *= 1 + .104f * N(dir.x * 1.73f + seed, dir.z * 1.97f)
                        + .069f * N(dir.x * 3.6f - y + seed, dir.z * 3.1f + 2 * y);
                    radius = Min(radius, (.83f - .21f * y) / Max(.04f, Vector3.Dot(dir, joint)));
                    radius = Min(radius, (.90f + .12f * y) / Max(.04f, Vector3.Dot(dir, cleave)));
                    var v = dir * radius;
                    v.x += .094f * y;
                    v.z -= .081f * y;
                    v.y = y + tilt * v.z + .076f * N(seed + 6.4f * a, y * 1.44f);
                    float moss = Ease(.09f, .93f, v.y + .49f * N(2.3f * v.x + seed, 2.7f * v.z)) * Clamp01(growth + .17f);
                    float value = Clamp01(hue + .26f * N(v.x * 2.5f, 1.8f * v.z + seed) + .086f * v.y);
                    geo.P(Map(v), new Vector2(dir.x + y * .07f, dir.z + y * .09f), (1 - moss) * value, moss);
                    if (j == 0) continue;
                    int a0 = first + (j - 1) * sectors + k, b0 = first + (j - 1) * sectors + (k + 1) % sectors;
                    geo.Q(a0, a0 + sectors, b0 + sectors, b0, material);
                }
            }
            int bottom = geo.P(Map(V(-.08f, -1.28f, .07f)), Vector2.zero, hue);
            int top = geo.P(Map(V(R(rng, -.21f, .21f), R(rng, .93f, 1.058f), R(rng, -.21f, .21f))),
                new Vector2(.035f, .041f), (1 - Clamp01(growth)) * hue, Clamp01(growth));
            int crown = first + (rings - 1) * sectors;
            for (int k = 0; k < sectors; k++)
            {
                int next = (k + 1) % sectors;
                geo.T(bottom, first + k, first + next, material);
                geo.T(top, crown + next, crown + k, material);
            }
        }

        static void ChannelStone(Cell cell, Library library, Random rng, Vector3 p, float radius, bool creek)
        {
            float height = R(rng, .62f, .94f);
            float exposure = R(rng, -.32f, .088f);
            var scale = V(radius, height * radius, radius * R(rng, .83f, 1.07f));
            var center = p + Vector3.up * (exposure * scale.y);
            cell.Plant(Pick(rng, library.erratic), center, Quaternion.Euler(0, R(rng, -84, 82), 0), scale, true);
            var breaks = creek ? CreekRocks : Obstacles;
            breaks.Add(new Vector4(p.x, p.y, p.z, radius * .887f));
        }

        static Quaternion Follow(Strip strip, float x, Vector3 up, float offset)
        {
            float yaw = -Atan2(strip.Margin(x + 1.8f) - strip.Margin(x - 1.8f), 3.6f) * Rad2Deg;
            return Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0, yaw + offset, 0);
        }

        static void Stonework(Cell c, Library lib, Strip strip, int x0, Random rng)
        {
            int side = strip.side;
            // Waterline clusters extend out of bedrock, leaving unbroken
            // reaches between them. Never march rocks down both banks in rows.
            int count = 2 + rng.Next(4);
            for (int k = 0; k < count; k++)
            {
                float x = x0 + R(rng, .6f, Patch - .6f);
                float reach = R(rng, -.32f, 4.91f);
                float radius = R(rng, .54f, 1.97f);
                int size = rng.Next(2, 5);
                for (int j = 0; j < size; j++)
                {
                    float u = x + (j == 0 ? 0 : R(rng, -2.47f, 3.24f) * radius);
                    if (Abs(u) > strip.extent - 1) continue;
                    float z = strip.Margin(u) - side * Max(.15f, reach + R(rng, -1.82f, 1.69f));
                    float r = j == 0 ? radius : R(rng, .31f, .71f) * radius;
                    if (r < .28f || (Abs(u + 18) < 2 && Abs(z - 184) < 2)) continue;
                    ChannelStone(c, lib, rng, V(u, Water, z), r, false);
                }
            }
            // Cross-channel ribs are fragmentary. The main fairway remains open.
            if (N(x0 * .051f, side * 18.68f) > .39f || x0 == (side > 0 ? -Patch : 0))
            {
                float x = x0 == -Patch && side > 0 ? -29 : x0 == 0 && side < 0 ? 26 : x0 + R(rng, 7, Patch - 9);
                float inset = R(rng, 8.5f, 17.8f);
                for (int j = 0; j < 5; j++)
                {
                    float u = x + (j == 0 ? 0 : R(rng, -4.8f, 5.1f));
                    float z = strip.Margin(u) - side * (inset + R(rng, -4.85f, 4.23f));
                    float radius = j == 0 ? R(rng, 1.53f, 2.43f) : R(rng, .42f, 1.26f);
                    ChannelStone(c, lib, rng, V(u, Water, z), radius, false);
                }
            }

            for (int i = 0; i < 5; i++)
            {
                float x = x0 + R(rng, .18f, Patch - .18f);
                float d = i < 2 ? R(rng, 1.09f, 3.6f) : R(rng, 4.2f, 14.1f);
                if (Abs(x) < 8.5f && d > 6.7f || Abs(x + 18) < 2.6f && side == -1) continue;
                var p = strip.AtMargin(x, d, out var n);
                float size = R(rng, .71f, 1.72f);
                var scale = V(size, size * R(rng, .83f, 1.64f), size);
                c.Plant(Pick(rng, lib.shelf), p - n * (.17f * size), Follow(strip, x, n, R(rng, -21, 24)), scale, true);
            }
            for (int i = 0; i < 8; i++)
            {
                float x = x0 + R(rng, 0, Patch);
                float d = .45f + Pow(R(rng, 0, 1), 1.34f) * 3.9f;
                var p = strip.AtMargin(x, d, out var n);
                float size = R(rng, .78f, 1.43f);
                c.Plant(Pick(rng, lib.shingle), p - .026f * n, Follow(strip, x, n, R(rng, -16, 19)), Vector3.one * size, false, true);
            }
        }
    }
}
