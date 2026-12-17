using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.Builder;

namespace Alder
{
    public static partial class Landscape
    {
        static void GroundCover()
        {
            // Keep separate seeds and meshes so a planting change never moves architecture.
            random = new System.Random(17411);
            var blades = new[]
            {
                M("48582b", "plain", .28f),
                M("677143", "plain", .41f),
                M("334a24", "plain", .46f),
                M("9e8747", "plain", .39f)
            };
            void Tuft(Vector3 p, float scale)
            {
                for (int j = 0; j < 9; j++)
                {
                    float a = j * 2.39996f;
                    var dir = V(Cos(a), 0, Sin(a));
                    var side = Vector3.Cross(dir, Vector3.up) * scale * R(.024f, .061f);
                    var root = p + dir * (R(.035f, .36f) * scale) - V(0, .05f, 0);
                    var tip = root + dir * (R(.23f, .78f) * scale) + V(0, R(.47f, 1.1f) * scale, 0);
                    var knee = (root + tip) * .5f + V(0, scale * .108f, 0);
                    var m = blades[random.Next(j == 2 ? 4 : 3)];
                    Quad(root - side, root + side, knee + side * .63f, knee - side * .63f, m);
                    Tri(knee - side * .63f, knee + side * .63f, tip, m);
                }
            }

            foreach (int i in new[]
            {
                0,
                2,
                3,
                5,
                6,
                7,
                8,
                9
            }

            )
            {
                Group("Verge and bank grass · " + (i + 1));
                for (int n = 0; n < 392; n++)
                {
                    int s = n % 2 == 0 ? -1 : 1;
                    float u = 0, v = 0;
                    switch (i)
                    {
                        case 0:
                            u = s * R(7.55f, 8.85f);
                            v = R(-51, 146);
                            if (s > 0 && v > -8 && v < 25 || Abs(v + 31) < 4 || Abs(v + 77) < 4)
                                continue;
                            break;
                        case 2:
                            u = s * R(13, 69);
                            v = R(43, 56);
                            break;
                        case 3:
                            u = s > 0 ? R(9.62f, 17.3f) : R(-19, -13.6f);
                            v = R(-20, 14);
                            break;
                        case 5:
                            u = s * R(2.8f, 13.3f);
                            v = R(-6.5f, 5.7f);
                            break;
                        case 6:
                            u = s > 0 ? R(29, 34) : R(-27, -23.1f);
                            v = R(-11, 66);
                            break;
                        case 7:
                            u = R(-4.68f, -2.13f);
                            v = R(-6, 24);
                            break;
                        case 8:
                            u = R(-18, 5);
                            v = R(-24, 21);
                            break;
                        default:
                            v = R(1, 46);
                            u = RangerX(v) + s * R(4.1f, 7.75f);
                            if (v < 4 && Abs(u) < 3)
                                continue;
                            break;
                    }

                    var p = World(i, V(u, 0, v));
                    if (OnTrail(p.x, p.z))
                        continue;
                    p.y = Height(p.x, p.z) + .037f;
                    if (i == 2 && p.y < -6.2f || i == 8 && p.y < 8)
                        continue;
                    Tuft(p, R(.14f, .53f));
                    if (n % 9 == 2)
                        Fern(p, R(.44f, 1.19f));
                }

                Flush(false);
            }

            // Secondary deciduous growth and young conifers fill the canopy between the cleared plots.
            for (int k = -2; k <= 1; k++)
                for (int zc = -2; zc <= 1; zc++)
                {
                    Group("Valley margins " + k + " / " + zc);
                    for (int j = 0; j < 415; j++)
                    {
                        float x = R(0, 210) + k * 210, z = R(0, 210) + zc * 210;
                        if (Clear(x, z) || Abs(x) < 83 && z < 172 && z > -131 || Abs(x) < 34 && z < 40 && z > -101 || N(x * .018f, z * .018f) < .338f)
                            continue;
                        float ht = R(5, 17);
                        if (x < 0 && x > -318 && z > -247 && z < 130)
                            ht *= .54f;
                        Tree(V(x, Height(x, z), z), ht, 0);
                    }

                    var trees = Flush(false);
                    if (trees)
                        trees.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }

            Group("Cedar Avenue · hedges and yards");
            var timber = M("755b41", "wood", .33f);
            foreach (int sign in new[]
            {
                -1,
                1
            }

            )
            {
                for (int block = -3; block <= 2; block++)
                {
                    float z = 46 * block + 36.5f;
                    Group("Rear property lines · " + sign + " · " + block);
                    for (int j = 0; j <= 13; j++)
                    {
                        float x = sign * (36.2f + j * 2.46f);
                        Box(V(x, .51f, z), V(.121f, 1.28f, .121f), timber);
                        if (j == 13)
                            break;
                        foreach (float y in new[]
                        {
                            .414f,
                            .925f
                        }

                        )
                            Box(V(x + sign * 1.23f, y, z), V(2.46f, .11f, .068f), timber);
                        if (j % 4 == 0)
                        {
                            Tree(V(x, -.09f, z - .91f), R(4.12f, 8.17f), 1);
                        }

                        Fern(V(x + sign * .681f, -.09f, z - .28f), R(.61f, 1.42f));
                    }

                    for (int n = 0; n < 28; n++)
                    {
                        float x = sign * (n % 2 == 0 ? 36.3f : 67.2f), v = z + R(-17, 17);
                        if (n < 3)
                            Tree(V(x, -.11f, v), R(3.85f, 11), 1);
                        Tuft(V(x + R(-.78f, .71f), -.06f, v), R(.18f, .53f));
                    }

                    Flush(false);
                }
            }

            Group("Ranger road · corrugated guard");
            Push(origins[9], V(0, headings[9], 0));
            var iron = M("8e9089", "metal", .6f, .52f);
            var post = M("665f4e", "wood", .58f);
            var concrete = M("66635a", "concrete", .57f);
            Box(V(.18f, -.166f, -2.31f), V(4.92f, .296f, 4.715f), concrete);
            Box(V(-1.263f, -.069f, .611f), V(1.654f, .164f, 1.076f), concrete);
            for (int j = 0; j < 5; j++)
            {
                float a = j * .23f;
                var p = V(-1.27f + .522f * j, -.065f, 1.255f + a);
                Box(p, V(.599f, .055f, 1.055f), M("776c5c", "gravel", .71f), V(0, -22, 0));
            }

            var gutter = M("564a3c", "metal", .46f, .3f);
            Rod(V(-2.466f, 2.627f, .507f), V(2.795f, 2.627f, .507f), .062f, gutter);
            Rod(V(-2.405f, 2.627f, .507f), V(-2.405f, 2.298f, .186f), .049f, gutter);
            Rod(V(-2.405f, 2.298f, .186f), V(-2.405f, .17f, .186f), .049f, gutter);
            for (int n = 0; n < 7; n++)
                Box(V(-2.25f + n * .813f, 2.631f, .488f), V(.037f, .133f, .14f), iron);
            Vector3 Guard(float z) => V(RangerX(z) + 4.14f, 0, z);
            for (int n = 1; n < 33; n++)
            {
                float z = n * 1.21f;
                var p = Guard(z);
                var b = Guard(z + 1.21f);
                if (n % 2 == 1)
                {
                    Box(p + V(.066f, .363f, 0), V(.14f, .872f, .19f), post);
                    Box(p + V(-.076f, .762f, 0), V(.027f, .081f, .093f), M("ddc698", "paint", .6f));
                }

                Beam(p + V(0, .589f, 0), b + V(0, .589f, 0), .16f, .043f, iron);
                foreach (float dy in new[]
                {
                    .505f,
                    .668f
                }

                )
                    Beam(p + V(-.029f, dy, 0), b + V(-.029f, dy, 0), .056f, .085f, iron);
            }

            Pop();
            Flush();
        }
    }
}
