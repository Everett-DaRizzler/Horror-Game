// Forest and civic architecture. All coordinates in metres, Y up, local front toward -Z.
using UnityEngine;
using static Alder.Kit;

namespace Alder
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class ForestSites
    {
        static System.Random seed;
        static float R(float a, float b) => a + (b - a) * (float)seed.NextDouble();
        static float S(float a) => Mathf.Sin(a);
        static float C(float a) => Mathf.Cos(a);
        const float tau = Mathf.PI * 2;
        static readonly int[] Both =
        {
            -1,
            1
        };
        static Material wood, dark, redwood, cedar, wet, moss, leaf, green, black, steel, cast, brass, concrete, ivory, rust, pane, paper, gold;
        static void Materials(int n)
        {
            seed = new System.Random(6007 + n);
            wood = M("835B3A", "wood", .53f);
            dark = M("4D3627", "wood", .54f);
            redwood = M("75452C", "wood", .4f);
            cedar = M("AA7951", "wood", .55f);
            wet = M("513D2A", "wood", .84f);
            moss = M("60652F", "grass", .48f);
            leaf = M("3E512B", "leaf", .53f);
            green = M("284038", "paint", .51f);
            black = M("211F1A", "rubber", .42f);
            steel = M("9A9C91", "metal", .63f, .73f);
            cast = M("403F36", "metal", .54f, .58f);
            brass = M("A47C47", "metal", .62f, .78f);
            concrete = M("888374", "concrete", .52f);
            ivory = M("DEC59C", "paint", .38f);
            rust = M("875233", "metal", .39f, .35f);
            pane = Glass("81A9B2", .12f);
            paper = M("DED3B5", "plain", .31f);
            gold = M("C78B25", "paint", .45f);
        }

        static void B(float x, float y, float z, float w, float h, float d, Material m) => Box(V(x, y, z), V(w, h, d), m);
        static void O(float x, float y, float z, float w, float h, float d, Material m) => Ball(V(x, y, z), V(w, h, d), m);
        static void Y(float x, float z, float y0, float y1, float r, Material m, int sides = 10) => Rod(V(x, y0, z), V(x, y1, z), r, m, sides);
        static Material Pick(Material[] mats) => mats[seed.Next(mats.Length)];
        // Lathed fixture between two concentric profiles. Used by the period pendants, banker lamp and cup.
        static void Ring(float x, float z, float y0, float y1, float r0, float r1, Material m, int count = 24)
        {
            for (int i = 0; i < count; i++)
            {
                float a = i * tau / count, b = (i + 1) * tau / count;
                Quad(V(x + r0 * C(a), y0, z + r0 * S(a)), V(x + r1 * C(a), y1, z + r1 * S(a)), V(x + r1 * C(b), y1, z + r1 * S(b)), V(x + r0 * C(b), y0, z + r0 * S(b)), m);
            }
        }

        static void Planks(float x, float z, float y0, float y1, float span, float pitch, Material[] palette, float thick = .04f)
        {
            int count = Mathf.CeilToInt((y1 - y0) / pitch);
            pitch = (y1 - y0) / count;
            var reveal = M("484639", "wood", .46f);
            for (int i = 0; i < count; i++)
            {
                float y = y0 + pitch * i;
                Box(V(x, y + pitch * .5f, z + R(-.002f, .002f)), V(span, pitch - .002f, thick), Pick(palette), V(5, 0, 0));
                B(x, y + .002f, z - .52f * thick - .006f, span, .0106f, .006f, reveal);
                if (span > 1.13f)
                    foreach (int s in Both)
                    {
                        float u = x + s * (span * .5f - .048f);
                        Rod(V(u, y + .049f, z - .027f), V(u, y + .049f, z - .032f), .0058f, cast, 6);
                    }
            }
        }

        static void FoldingChair(float x, float z, float yaw, Material enamel)
        {
            Push(V(x, .48f, z), V(0, yaw, 0));
            B(0, .449f, 0, .418f, .035f, .398f, enamel);
            B(0, .432f, 0, .411f, .018f, .398f, cast);
            B(0, .766f, .238f, .41f, .184f, .03f, enamel);
            foreach (int sign in Both)
            {
                float u = .219f * sign;
                Rod(V(u, .012f, -.217f), V(u, .8f, .253f), .013f, steel, 7);
                Rod(V(u, .015f, .224f), V(u, .49f, -.137f), .013f, steel, 7);
                Rod(V(u, .8f, .253f), V(.17f * sign, .863f, .274f), .013f, steel, 7);
                Rod(V(u, .426f, -.179f), V(u, .426f, .17f), .013f, steel, 7);
                O(u, .296f, -.044f, .035f, .035f, .035f, cast);
                foreach (int k in Both)
                    B(u, .014f, .221f * k, .031f, .027f, .035f, black);
            }

            Rod(V(-.17f, .863f, .274f), V(.17f, .863f, .274f), .013f, steel, 7);
            Rod(V(-.22f, .182f, .1f), V(.22f, .182f, .1f), .011f, steel, 7);
            Pop();
        }

        static void Pendant(float x, float y, float z, float top, float size, bool lit = true)
        {
            Material shade = lit ? Glow("FFB663", 3950f) : ivory;
            Y(x, z, y, top, .01f, black);
            Y(x, z, top - .04f, top, .082f, cast);
            Y(x, z, y, y + .08f, size * .21f, cast);
            Ring(x, z, y, y - .08f, size * .22f, size, cast);
            Y(x, z, y - .097f, y - .08f, size * 1.02f, brass, 20);
            O(x, y - .093f, z, size * 1.9f, .27f, size * 1.9f, shade);
            for (int i = 0; i < 6; i++)
            {
                float t = i * tau / 6;
                Rod(V(x + size * C(t), y - .08f, z + size * S(t)), V(x + size * .52f * C(t), y - .214f, z + size * .52f * S(t)), .006f, cast, 5);
            }

            Y(x, z, y - .224f, y - .207f, .52f * size, brass, 16);
            if (lit)
                Lamp(V(x, y - .28f, z), "FFAA57", 18400, 8);
        }

        public static void Hall()
        {
            Materials(4);
            vergeTemplates = new GameObject[4];
            Group("04 · Community hall / foundation and cladding");
            Material[] sage =
            {
                M("879487", "wood"),
                M("99A08D", "wood"),
                M("919D8C", "wood"),
                M("91A08F", "wood")
            };
            Material[] inner =
            {
                wood,
                dark,
                redwood
            };
            Material[] floor =
            {
                cedar,
                wood,
                M("976942", "wood", .67f)
            };
            Material[] shingles =
            {
                M("353F3C", "roof", .76f),
                M("3D4847", "roof", .8f)
            };
            Material trim = M("273C35", "wood", .64f);
            B(0, .18f, 7, 16.2f, .56f, 14.2f, concrete);
            for (int i = 0; i < 79; i++)
                B(0, .467f, .09f + i * .177f, 15.95f, .025f, .1755f, Pick(floor));
            // Front wall including projecting vestibule to the left.
            // Stop both the weatherboards AND their structural backing at the jambs.
            B(-7.493f, 2.14f, .102f, 1.014f, 3.34f, .2f, trim);
            B(-4.002f, 2.14f, .102f, 1.1f, 3.34f, .2f, trim);
            B(-5.77f, 3.254f, .102f, 2.47f, 1.118f, .2f, trim);
            B(-5.77f, 2.736f, -.066f, 2.628f, .097f, .156f, trim);
            B(-5.125f, 3.904f, .048f, 5.79f, .261f, .151f, trim);
            B(7.12f, 3.904f, .048f, 1.859f, .261f, .151f, trim);
            B(-2.85f, 2.14f, .1f, 1.31f, 3.34f, .2f, dark);
            B(7.13f, 2.14f, .1f, 1.75f, 3.34f, .2f, dark);
            Planks(-7.63f, -.02f, .46f, 3.97f, .74f, .184f, sage);
            Planks(-3.36f, -.02f, .46f, 3.97f, 2.34f, .184f, sage);
            Planks(-5.89f, -.02f, 2.77f, 3.97f, 2.75f, .184f, sage);
            Planks(7.1f, -.02f, .46f, 3.97f, 1.8f, .184f, sage);
            Planks(2, -.02f, .46f, .635f, 8.39f, .184f, sage);
            B(2, .552f, .081f, 8.4f, .163f, .15f, redwood);
            B(0, 2.1f, 13.98f, 16, 3.8f, .18f, dark);
            Planks(0, 13.857f, .48f, 4.2f, 16, .193f, inner);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Push(V(8 * sign, 0, 7), V(0, -90 * sign, 0));
                B(0, 2, .08f, 14, 3.96f, .15f, dark);
                Planks(0, -.024f, .44f, 4, 14, .18f, sage);
                for (int i = 0; i < 6; i++)
                {
                    float x = -5.3f + i * 2.12f;
                    B(x, 2.32f, -.082f, 1.36f, 1.91f, .102f, trim);
                    B(x, 2.32f, -.14f, 1.21f, 1.76f, .02f, M("354846", "metal", .92f, .3f));
                    B(x, 2.32f, -.151f, .05f, 1.76f, .033f, trim);
                    B(x, 2.3f, -.151f, 1.24f, .06f, .033f, trim);
                    B(x, 1.35f, -.15f, 1.48f, .06f, .21f, trim);
                }

                B(0, .63f, .184f, 14, .31f, .064f, wood);
                Pop();
            }

            Group("04 · Clear span timber trusses");
            const float apex = 6.49f, pitch = .306f;
            // Triangular gable cladding and stepped window head.
            for (int i = 0; i < 80; i++)
            {
                float x = -7.9f + .2f * i, top = apex - pitch * Mathf.Abs(x);
                B(x, (top + 3.8f) / 2, 13.98f, .197f, top - 3.8f, .14f, Pick(inner));
                if (x < -2.2f || x > 6.2f)
                    B(x, (top + 3.8f) / 2, .051f, .201f, top - 3.8f, .125f, Pick(sage));
            }

            // Cut the upper courses to the pitch of each rake.
            foreach (int sign in Both)
            {
                float edge = sign == -1 ? 2.2f : 6.2f;
                for (int row = 0; row < 11; row++)
                {
                    float bottom = 3.97f + row * .172f;
                    float top = Mathf.Min(bottom + .172f, apex - pitch * edge);
                    if (top <= bottom + .004f)
                        continue;
                    float b = Mathf.Min(8, (apex - bottom) / pitch), t = Mathf.Min(8, (apex - top) / pitch);
                    Quad(V(edge * sign, bottom, -.048f), V(b * sign, bottom, -.048f), V(t * sign, top, -.029f), V(edge * sign, top, -.029f), sage[(row + 2 + sign) % sage.Length]);
                    Beam(V(edge * sign, bottom, -.048f), V(b * sign, bottom, -.048f), .011f, .009f, M("484639", "wood", .46f));
                }

                for (int i = 0; i < 43; i++)
                {
                    float x = (i + .5f) * .205f * sign;
                    Box(V(x, apex + .12f - pitch * Mathf.Abs(x), 7), V(.22f, .153f, 15.8f), Pick(shingles), V(0, 0, -sign * 17f));
                    Box(V(x, apex + .013f - pitch * Mathf.Abs(x), 7), V(.213f, .063f, 15.75f), Pick(inner), V(0, 0, -sign * 17f));
                }

                for (int i = 0; i <= 11; i++)
                {
                    float z = -.4f + i * 1.32f;
                    Beam(V(0, apex - .12f, z), V(8.77f * sign, apex - 2.81f, z), .195f, .12f, Pick(inner));
                    if (i % 3 == 1)
                    {
                        B(4 * sign, 3.903f, z, 8, .206f, .16f, wood);
                        Beam(V(3.9f * sign, 3.965f, z), V(1.49f * sign, 5.81f, z), .152f, .112f, redwood);
                        B(7.785f * sign, 2.11f, z, .18f, 3.76f, .18f, redwood);
                    }
                }

                foreach (float z in new[]
                {
                    -.91f,
                    14.91f
                }

                )
                {
                    Beam(V(0, apex + .064f, z), V(8.88f * sign, apex - 2.662f, z), .266f, .147f, trim);
                    Beam(V(0, apex + .188f, z - .01f), V(8.89f * sign, apex - 2.53f, z - .01f), .065f, .18f, steel);
                }

                B(8.76f * sign, 3.78f, 7, .12f, .3f, 15.9f, trim);
                Rod(V(8.87f * sign, 3.85f, -.95f), V(8.87f * sign, 3.85f, 14.95f), .073f, cast);
                for (int i = 0; i < 21; i++)
                    B(8.87f * sign, 3.83f, i * .765f - .7f, .197f, .165f, .022f, trim);
                foreach (float z in new[]
                {
                    .22f,
                    13.72f
                }

                )
                {
                    Rod(V(8.87f * sign, 3.84f, z), V(8.13f * sign, 3.34f, z), .062f, cast);
                    Y(8.13f * sign, z, .33f, 3.34f, .06f, cast);
                    Rod(V(8.13f * sign, .33f, z), V(8.36f * sign, .15f, z), .063f, cast);
                }
            }

            Quad(V(-8, 3.9f, .133f), V(-2.2f, 3.9f, .133f), V(-2.2f, 5.79f, .133f), V(-8, 4.031f, .133f), dark);
            B(0, apex + .194f, 7, .16f, .094f, 15.99f, cast);
            B(0, apex - .157f, 7, .23f, .31f, 15.48f, dark);
            Y(-4.3f, 3.7f, 4.7f, 6.62f, .165f, cast);
            Y(-4.3f, 3.7f, 6.49f, 6.62f, .197f, rust);
            Y(-4.3f, 3.7f, 6.68f, 6.74f, .255f, cast);
            Group("04 · Clerestory and assembly room");
            B(2, .653f, -.034f, 8.58f, .125f, .34f, trim);
            B(2, 3.68f, -.034f, 8.56f, .19f, .26f, trim);
            for (int i = 0; i <= 6; i++)
            {
                float x = -2.2f + i * 1.4f, top = apex - pitch * Mathf.Abs(x);
                B(x, (top + .653f) / 2, -.006f, .124f, top - .653f, .219f, trim);
                if (i == 6)
                    continue;
                B(x + .7f, 2.11f, .033f, 1.325f, 2.992f, .009f, pane);
                float end = apex - pitch * Mathf.Abs(x + 1.4f);
                Quad(V(x, 3.68f, .033f), V(x + 1.4f, 3.68f, .033f), V(x + 1.4f, end, .033f), V(x, top, .033f), pane);
                for (int k = 0; k < 3; k++)
                    B(x + .05f, k + 1.43f, -.117f, .016f, .017f, .006f, brass);
            }

            for (int side = 0; side < 2; side++)
            {
                float x = side == 0 ? -2.14f : 5.65f;
                for (int i = 0; i < 15; i++)
                {
                    float z = .242f + .029f * S(i * 2.5f);
                    Box(V(x + i * .035f, 2.113f, z), V(.06f, 2.91f, .038f), i % 2 == 0 ? ivory : M("B3A68D", "paint"), V(0, i % 2 == 0 ? 51 : -51, 0));
                }
            }

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    float x = -3.95f + i * 4.28f, z = 1.465f + j * 4.37f;
                    Pendant(x, 4.65f - .24f * Mathf.Abs(i - 1) - j * .427f, z, apex - pitch * Mathf.Abs(x), .344f, j < 2);
                }

            var enamel = M("DDCFAB", "paint", .43f, .12f);
            Lamp(V(2.4f, 2.4f, 2.4f), "FFBE7D", 6600, 5.3f);
            for (int row = 0; row < 7; row++)
                for (int i = 0; i < 10; i++)
                {
                    float x = -2.77f + i * .588f + (i >= 5 ? .57f : 0);
                    if (row == 3 && i == 0) Group("04 · Assembly room / upper rows");
                    FoldingChair(x, 1.436f + row * 1.067f + R(-.02f, .02f), 180 + R(-2, 2), enamel);
                }

            FoldingChair(5.126f, 1.08f, 70, enamel);
            for (int i = 0; i < 99; i++)
            {
                float x = R(-2.08f, 6.07f);
                if (Mathf.Abs(x - 1.8f) < .2f)
                    continue;
                float h = R(.744f, 3.7f);
                B(x, h, .025f, .004f, R(.057f, .167f), .003f, Glass("6F8F93", .22f));
            }

            for (int i = 0; i < 38; i++)
            {
                float x = R(-4.15f, -2.38f), y = R(1.07f, 3.87f);
                Chip(V(x, y, -.051f), V(R(.016f, .083f), .002f, 0), V(.006f, R(.002f, .011f), 0), i % 2 == 1 ? dark : moss);
            }

            B(-7.995f, 2.15f, -.035f, .124f, 3.825f, .114f, trim);
            B(7.975f, 2.15f, -.035f, .124f, 3.825f, .114f, trim);
            B(-3.347f, .464f, -.081f, 2.376f, .106f, .133f, trim);
            B(7.072f, .464f, -.081f, 1.764f, .106f, .133f, trim);
            // An empty permanent stage with velvet curtains.
            B(.4f, .745f, 11.92f, 13, .55f, 3.57f, redwood);
            B(.4f, 1.04f, 11.92f, 13.09f, .082f, 3.72f, cedar);
            for (int i = 0; i < 50; i++)
                B(-5.89f + i * .256f, 2.62f, 13.42f + .052f * C(i * 2.7f), .295f, 3.28f, .12f, M("522E25", "paint", .14f));
            Group("04 · Entrance and accessible approach");
            B(-5.77f, .225f, -1.23f, 3.35f, .5f, 2.59f, concrete);
            B(-5.77f, 3.13f, -1.26f, 3.79f, .174f, 2.91f, trim);
            B(-5.77f, 3.234f, -1.26f, 3.93f, .05f, 2.99f, cast);
            for (int i = 0; i < 19; i++)
                B(-5.77f, 3.03f, -.041f - .147f * i, 3.74f, .046f, .144f, Pick(inner));
            foreach (int sign in Both)
            {
                float x = -5.77f + sign * 1.54f;
                B(x, 1.75f, -2.32f, .183f, 2.65f, .179f, trim);
                B(x, .572f, -2.32f, .22f, .213f, .22f, cast);
                B(x, 2.933f, -2.32f, .241f, .174f, .245f, trim);
                B(x, 2.91f, -1.138f, .17f, .161f, 2.46f, trim);
                x = -5.77f + sign * .951f;
                B(x, 1.59f, -.049f, .087f, 2.22f, .223f, trim);
                AccessBuilder.Door("Community Hall", V(-5.77f + sign * .454f, .49f, -.057f), .908f, 2.196f, 0, false, 2, sign > 0);
                x = -5.77f + sign * 1.091f;
                B(x, 1.59f, -.08f, .269f, 2.22f, .07f, trim);
                B(x, 1.59f, -.122f, .217f, 2.11f, .024f, Glass("EAB572", .55f));
                B(x, 1.59f, -.193f, .245f, .052f, .031f, trim);
                float h = -5.77f + 1.23f * sign;
                Y(h, -3.4f, .03f, 1.07f, .022f, green);
                for (int i = 0; i < 2; i++)
                    Rod(V(h, 1.064f - .43f * i, -3.41f), V(h, 1.43f - .43f * i, -2.3f), .023f, green);
            }

            B(-5.77f, .483f, -.723f, 1.99f, .014f, .983f, black);
            for (int i = 0; i < 26; i++)
                B(-5.77f, .493f, -.276f - .035f * i, 1.945f, .009f, .019f, M("353731", "rubber", .54f));
            Pendant(-5.77f, 2.972f, -1.558f, 3.1f, .205f);
            Lamp(V(-5.77f, 2.24f, -1.86f), "FFB664", 2950, 5.4f);
            for (int i = 0; i < 3; i++)
            {
                float h = .119f * (3 - i);
                B(-5.77f, h * .5f, -2.694f - i * .33f, 2.82f, h, .335f, concrete);
                B(-5.77f, h + .005f, -2.819f - i * .33f, 2.8f, .008f, .045f, gold);
            }

            // Concrete ramp and two uninterrupted tubular handrails.
            Beam(V(-4.1f, .42f, -1.47f), V(3.58f, -.045f, -1.47f), .107f, 1.33f, concrete);
            for (int i = 0; i < 40; i++)
            {
                float y = .415f * (1 - i / 40f);
                B(-4.01f + i * .191f, y / 2, -1.47f, .192f, y, 1.282f, concrete);
            }

            foreach (float z in new[]
            {
                -2.102f,
                -.844f
            }

            )
            {
                for (int i = 0; i <= 6; i++)
                {
                    float x = -4.11f + i * 1.275f, y = .469f - i * .0775f;
                    Y(x, z, y, y + .964f, .023f, green);
                    Y(x, z, y, y + .064f, .041f, cast);
                }

                for (int i = 0; i < 2; i++)
                    Rod(V(-4.18f, 1.42f - i * .427f, z), V(3.61f, .955f - i * .427f, z), .025f, green);
            }

            var paint = M("BEBEB1", "concrete", .47f);
            for (int i = 0; i < 4; i++)
            {
                float x = -2.5f + 2.67f * i;
                B(x, .014f, -6.09f, .09f, .008f, 5.31f, paint);
                for (int j = 0; j < 133; j++)
                {
                    float t = 2.92f * i + 7.033f * j + .139f * j * j;
                    float z = -6.09f + 2.6f * C(t);
                    Chip(V(x + .041f * S(t * 23.617f), .0186f, z), V(.013f + .007f * C(t), 0, .003f), V(.004f, 0, .024f + .016f * S(2 * t)), M("444543", "asphalt", .74f));
                }

                B(x + 1.34f, .071f, -3.99f, 1.69f, .147f, .209f, concrete);
                B(x + 1.34f, .15f, -3.99f, 1.59f, .023f, .134f, concrete);
                foreach (int sign in Both)
                    Y(x + 1.34f + sign * .54f, -3.99f, .16f, .173f, .024f, cast);
            }

            TrailMarker(10.01f, 0, .22f);
            Drips(-7.84f, -3.81f, 3.185f, -2.73f, 35);
            for (int i = 0; i < 22; i++)
            {
                float x = R(-3.84f, 7.94f);
                Crawl(x, .039f, -.224f, .2f, .023f, .146f, 7);
            }

            Group("04 · Windfall");
            FallenLeaves(0, -6.1f, 21, 10, 394, .023f);
            HallGarden();
            WoodlandEdges(3);
            new LandmarkRooms().Hall();
        }

        static void TrailMarker(float x, float y, float z)
        {
            B(x, y + .956f, z, .103f, 2.02f, .095f, wood);
            Box(V(x, y + 1.822f, z - .067f), V(.561f, .561f, .041f), black, V(0, 0, 45));
            Box(V(x, y + 1.822f, z - .094f), V(.51f, .51f, .024f), gold, V(0, 0, 45));
            for (int i = 0; i < 2; i++)
            {
                float h = y + 1.948f - i * .166f;
                foreach (int sign in Both)
                    Beam(V(x, h, z - .111f), V(x + .136f * sign, h - .129f, z - .111f), .035f, .009f, black);
            }

            foreach (int s in Both)
                O(x, y + 1.82f + s * .307f, z - .11f, .03f, .03f, .015f, steel);
        }

        static void FallenLeaves(float x, float z, float width, float depth, int count, float y)
        {
            Material[] litter =
            {
                M("9C5326", "leaf", .57f),
                M("B78838", "leaf", .69f),
                M("6D472B", "leaf", .76f),
                M("B99E55", "leaf", .48f)
            };
            for (int i = 0; i < count; i++)
            {
                float a = R(0, tau), r = R(.027f, .073f);
                Vector3 center = V(x + R(-.5f, .5f) * width, y + R(.0003f, .003f), z + R(-.5f, .5f) * depth);
                Vector3 f = V(C(a) * r, .002f, S(a) * r), u = V(-S(a) * r * .5f, .003f, C(a) * r * .5f);
                Quad(center - f, center + u, center + f, center - u, Pick(litter));
            }
        }

        // Taut diamond mesh follows the length of the footway. Clip each wire to its frame.
        static void MeshTread(float z, Material galvanized)
        {
            const float half = .761f, len = 1.287f;
            foreach (int s in Both)
            {
                for (float u = -.761f - len; u < half; u += .072f)
                {
                    float a = Mathf.Max(0, -half - u), b = Mathf.Min(len, half - u);
                    if (b - a < .001f)
                        continue;
                    float f = .0025f, y = .011f + s * .0007f;
                    Quad(V(s * (u + a) - f, y, z + a), V(s * (u + a) + f, y, z + a), V(s * (u + b) + f, y, z + b), V(s * (u + b) - f, y, z + b), galvanized);
                }
            }

            B(0, .011f, z, 1.54f, .01f, .029f, cast);
        }

        // Anisotropic chips follow the grain. Adjacent lobes share the exact same edge,
        // so a weathered surface holds up through the close foreground shots.
        static void Chip(Vector3 p, Vector3 u, Vector3 v, Material mat)
        {
            float phase = p.x * 23.38f + p.y * 31.27f + p.z * 12.97f;
            Vector3 Rim(int i)
            {
                float a = tau * i / 13;
                float m = .83f + .147f * S(a * 3 + phase) + .114f * C(a * 5 + phase * 2.6f) + .103f * S(a * 7 - phase * .84f);
                return p + m * (C(a) * u + S(a) * v) + .134f * S(a * 2.7f + phase) * v;
            }

            var prev = Rim(0);
            for (int k = 1; k <= 13; k++)
            {
                var end = Rim(k % 13);
                Tri(p, prev, end, mat);
                prev = end;
            }
        }

        static void Crawl(float x, float y, float z, float w, float h, float d, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float r = R(.0068f, .032f);
                Vector3 p = V(x + R(-w, w), y + R(-h, h), z + R(-d, d));
                bool facade = h > w;
                if (facade && Mathf.Abs(x + .958f) < .01f)
                {
                    p.x = -.9614f;
                    r *= .72f;
                }
                else if (!facade)
                    p.y = y + .16f * (p.y - y);
                Vector3 u = facade ? V(0, 0, r * .64f) : V(r, 0, 0);
                Vector3 v = facade ? V(0, r, 0) : V(0, 0, r * .68f);
                Vector3 normal = facade ? V(.0021f, 0, 0) : V(0, .0023f, 0);
                Vector3 first = Vector3.zero, previous = Vector3.zero;
                for (int j = 0; j <= 18; j++)
                {
                    float a = j * tau / 18;
                    var q = j == 18 ? first : p + (S(a) * u + C(a) * v) * R(.51f, 1.17f);
                    if (j == 0)
                        first = q;
                    else
                        Tri(p + normal, previous, q, i % 3 == 0 ? leaf : moss);
                    previous = q;
                }
            }
        }

        static void FernTrunk()
        {
            Push(V(1.75f, .28f, 8), Vector3.zero);
            Material bark = M("403425", "bark", .66f), mid = M("534632", "bark", .62f), deep = M("31281C", "bark", .72f);
            Material[] barkset =
            {
                bark,
                bark,
                mid,
                deep,
                wet
            };
            Y(0, 0, -.27f, 16, .858f, bark, 28);
            for (int i = 0; i < 35; i++)
            {
                float a = i * tau / 35f, t = C(a), u = S(a);
                float rr = R(1.05f, 1.41f), r = R(.071f, .145f);
                Vector3 heel = V(t * rr, -.11f, u * rr);
                Vector3 knee = V(t * .946f, .68f, u * .946f);
                Vector3 elbow = V(t * .817f, R(1.62f, 2.59f), u * .82f);
                Rod(heel, knee, r * 1.4f, Pick(barkset), 8);
                Rod(knee, elbow, r, Pick(barkset), 7);
                Rod(elbow, V(t * .803f, 8, u * .83f), r * .7f, Pick(barkset), 6);
                if (i % 3 == 0)
                {
                    Vector3 end = V(t * 1.65f, .012f, u * 1.64f), tip = V(t * 2.05f + .22f, .029f, u * 2.08f);
                    Rod(knee, end, .088f, Pick(barkset));
                    Rod(end, tip, .05f, wet);
                    Rod(knee + V(0, .041f, 0), end + V(0, .032f, 0), .073f, moss);
                }

                if (i % 4 == 1)
                    Crawl(t * .99f, .48f, u * .99f, .03f, .395f, .03f, 12);
            }

            Push(V(-.486f, 1.42f, -.982f), V(0, 27, -3));
            Box(V(0, 0, 0), V(.348f, .348f, .029f), black, V(0, 0, 45));
            Box(V(0, 0, -.018f), V(.312f, .312f, .021f), gold, V(0, 0, 45));
            foreach (int s in Both)
                O(0, .164f * s, -.034f, .026f, .026f, .015f, steel);
            for (int i = 0; i < 23; i++)
            {
                float x = R(-.125f, .125f), y = R(-.18f + Mathf.Abs(x), .18f - Mathf.Abs(x));
                O(x, y, -.029f, R(.009f, .026f), R(.005f, .024f), .003f, i % 2 == 1 ? dark : moss);
            }

            Pop();
            // Only three hooked tips are visible past bark, never a visible figure.
            for (int i = 0; i < 3; i++)
            {
                float y = 1.74f - i * .159f, l = 1.184f - i * .023f;
                Vector3 a = V(.682f, y + .02f, .267f), b = V(l - .085f, y, .102f), c = V(l, y - .052f, .04f);
                Rod(a, b, .045f, black);
                Rod(b, c, .031f, black);
                Rod(c, V(l + .023f, y - .127f, -.004f), .018f, black);
                O(b.x, b.y, b.z, .084f, .083f, .07f, black);
            }

            Pop();
        }

        // Longitudinal checking, worn silver fibres, knot whorls and wet lichen.
        // Use an explicit UV run down the long axis for the rails seen at arm's length.
        static Material RailGrain()
        {
            const string title = "Cedar - checks and lichen";
            var mat = M("C7C5C3", "wood", .759f);
            var source = mat.GetTexture("_BaseColorMap");
            if (source && source.name == title)
                return mat;
            const int width = 1536, height = 192;
            var pixels = new Color32[width * height];
            Color heart = new Color32(58, 39, 28, 255), sap = new Color32(130, 96, 66, 255);
            Color grey = new Color32(133, 126, 111, 255), crack = new Color32(28, 24, 19, 255);
            Color mildew = new Color32(77, 87, 43, 255), lichen = new Color32(136, 138, 84, 255);
            for (int j = 0; j < height; j++)
                for (int i = 0; i < width; i++)
                {
                    float u = (i + .5f) / width, v = (j + .5f) / height;
                    float dx = (u - .372f) * 21, dy = (v - .635f) * 3.74f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float slope = v + .047f * Noise(u * 5, v * 2) + .084f * dy / (.33f + distance * distance);
                    float field = Noise(u * 7.3f, slope * 17);
                    float wet = Noise(u * 14.23f, slope * 5.46f);
                    float fibre = Noise(u * 13.67f, slope * 91.63f + field * 2);
                    float whisker = Noise(u * 43.8f, slope * 181f + field * 3.46f);
                    float grain = .37f * field + .42f * fibre + .21f * whisker + .164f * C(slope * 351 + field * 3);
                    float pool = Ease((wet + .397f * field - .798f) * 3.27f);
                    Color col = Color.Lerp(heart, sap, T(grain * .92f));
                    col = Color.Lerp(col, grey, pool * .84f);
                    float checks = Ease((.273f - fibre + .074f * S(u * 67)) * 8.74f);
                    col = Color.Lerp(col, crack, checks * .86f);
                    col = Color.Lerp(col, crack, Mathf.Max(Ease(1 - distance * 3.55f), Ease(1 - Mathf.Abs(distance - .47f) * 21) * .6f));
                    float islands = Noise(u * 24.34f, v * 2.73f) + .31f * Noise(u * 114.76f, v * 19.46f) + .188f * whisker;
                    float edge = T(1 - Mathf.Min(v, 1 - v) * 4.2f);
                    float colonies = Ease((islands + .102f * edge - .989f) * 9.1f);
                    pixels[j * width + i] = Color.Lerp(col, Color.Lerp(mildew, lichen, whisker), colonies * .94f);
                }

            SurfaceMap(mat, title, width, height, pixels);
            return mat;
        }

        public static void Footbridge()
        {
            Materials(5);
            Group("05 · Fern Creek / sawn deck and joists");
            Material[] timber =
            {
                wet,
                M("61482F", "wood", .81f),
                M("4B3729", "wood", .85f),
                M("77553A", "wood", .79f)
            };
            Material wire = M("807D70", "metal", .77f, .62f);
            var rail = RailGrain();
            for (int i = 0; i < 5; i++)
            {
                float x = (i - 2) * .417f;
                Beam(V(x, -.216f, -6.1f), V(x, -.216f, 6.1f), .272f, .15f, wet);
            }

            for (int i = 0; i < 66; i++)
            {
                float z = -5.913f + i * .182f;
                B(R(-.018f, .018f), R(-.041f, -.036f), z, 1.924f, .074f, .177f, Pick(timber));
                if (i % 2 == 0)
                    foreach (int s in Both)
                        Y(.834f * s, z, -.003f, .006f, .011f, rust, 7);
            }

            for (int i = 0; i < 9; i++)
                MeshTread(-5.79f + i * 1.297f, wire);
            FallenLeaves(0, .66f, 1.62f, 10.3f, 104, .016f);
            foreach (int s in Both)
            {
                float x = .928f * s;
                for (int i = 0; i <= 8; i++)
                {
                    float z = -6 + i * 1.5f;
                    B(x, .418f, z, .143f, 1.396f, .151f, Pick(timber));
                    B(x, 1.119f, z, .152f, .017f, .169f, wet);
                    if (i % 3 == 0)
                        B(x, -1.27f, z, .198f, 2.1f, .202f, wet);
                    if (i % 2 == 0)
                        Crawl(x, 1.13f, z, .04f, .004f, .054f, 4);
                    foreach (float y in new[]
                    {
                        .512f,
                        1.008f
                    }

                    )
                    {
                        Rod(V(s * .801f, y, z), V(s * 1.032f, y, z), .013f, rust, 8);
                        Rod(V(s * .79f, y, z), V(s * .805f, y, z), .043f, cast, 12);
                        Rod(V(s * .775f, y, z), V(s * .811f, y, z), .025f, rust, 6);
                    }
                }

                for (int i = 0; i < 4; i++)
                {
                    float z = -4.5f + i * 3;
                    foreach (float y in new[]
                    {
                        .512f,
                        1.008f
                    }

                    )
                        Beam(V(s * .835f, y, z - 1.492f), V(s * .835f, y, z + 1.492f), .149f, .064f, Pick(timber));
                    B(.81f * s, 1.084f, z, .175f, .052f, 2.992f, Pick(timber));
                    float va = i % 2 == 0 ? 0 : 1;
                    float ua = s > 0 ? 0 : 1;
                    Panel(V(.723f * s, 1.1105f, z - 1.494f), V(.723f * s, 1.1105f, z + 1.494f), V(.897f * s, 1.1105f, z + 1.494f), V(.897f * s, 1.1105f, z - 1.494f), rail, ua, va, 1 - ua * 2, 1 - va * 2);
                    Panel(V(.7219f * s, 1.058f, z - 1.494f), V(.7219f * s, 1.058f, z + 1.494f), V(.7219f * s, 1.11f, z + 1.494f), V(.7219f * s, 1.11f, z - 1.494f), rail, 1 - ua, .135f + .14f * i, ua * 2 - 1, .27f);
                    Panel(V(.8024f * s, .934f, z - 1.49f), V(.8024f * s, .934f, z + 1.49f), V(.8024f * s, 1.058f, z + 1.49f), V(.8024f * s, 1.058f, z - 1.49f), rail, ua, va, 1 - ua * 2, 1 - va * 2);
                    for (int k = 0; k < 55; k++)
                    {
                        float zz = z + R(-1.351f, 1.39f);
                        float xx = s * R(.73f, .894f);
                        Chip(V(xx, 1.111f, zz), V(R(.0007f, .0025f), 0, 0), V(.0008f, 0, R(.007f, .116f)), k % 2 == 0 ? dark : wet);
                        if (k % 3 == 0)
                            Chip(V(s * .7217f, 1.082f, zz), V(0, R(.0019f, .011f), 0), V(0, .0027f, R(.009f, .048f)), k % 2 == 0 ? leaf : moss);
                    }
                }

                // Rivulets, metal cladding wear, lichens concentrated on top of each cap.
                for (int i = 0; i < 63; i++)
                {
                    float z = R(-3, 5.96f), y = R(.967f, 1.094f);
                    if (i % 4 == 0)
                        Crawl(.865f * s, 1.112f, z, .04f, .005f, .114f, 5);
                    Chip(V(.8024f * s, y, z), V(0, R(.002f, .016f), 0), V(0, .004f, R(.009f, .053f)), i % 2 == 0 ? moss : dark);
                    float y0 = R(.846f, .94f);
                    Cone(V(.801f * s, y0, z + .007f * C(i)), V(.802f * s, .977f, z), .0019f, .0036f, i % 2 == 0 ? dark : moss, 4);
                    if (i % 5 == 2)
                        O(.801f * s, y0, z + .007f * C(i), .009f, .019f, .009f, pane);
                }
            }

            for (int i = 0; i < 9; i++)
            {
                float z = 1.42f + i * .033f;
                Beam(V(-.801f, .965f, z), V(-.798f, 1.044f, z + .192f), .014f, .011f, i % 2 == 1 ? dark : cedar);
            }

            Ravine();
            Group("05 · Marked old growth");
            Lamp(V(.043f, .414f, 3.326f), "FFC08B", 77f, 1.16f);
            FernTrunk();
        }

        // The local ravine is a complete patch. Both the trail and the water grade are driven by
        // these functions to keep roots, gravel, spray, and understory attached to the same surface.
        static float T(float x) => Mathf.Clamp01(x);
        static float Ease(float x)
        {
            x = T(x);
            return x * x * (3 - 2 * x);
        }

        static float Course(float x)
        {
            float u = Mathf.Max(0, -x - 1.4f);
            return Mathf.Min(u * 1.03f, 20) + (.44f * S(x * .96f) + .167f * S(x * 2.1f)) * T(Mathf.Abs(x) * .48f) - Mathf.Max(0, x - 1.6f) * .36f;
        }

        static float WaterLevel(float x) => -1.65f - x * .052f + .066f * S(-x * 1.87f) + .029f * S(x * 3.10f);
        static float Trail(float z) => .65f * S((z - 6) * .58f) * Ease((z - 6) * .26f) + .129f * Mathf.Max(0, z - 8);
        static float CreekGrade(float x, float z)
        {
            float d = Mathf.Abs(z - Course(x)), w = 2.44f + .29f * S(x * 1.73f);
            float trail = Mathf.Abs(x - Trail(z));
            float width = 1.08f + .135f * S(z * 1.44f);
            float far = Ease((trail - width) * .646f);
            float pool = WaterLevel(x) - .68f + .12f * S(x * 2.4f) * C(z * 1.22f);
            float ground = .22f * Mathf.Max(0, z - 6.18f) + .059f * Mathf.Max(0, -z - 5.75f);
            float grade = ground + .045f * S(z * 2.9f) * C(x * 3.28f) + far * (.42f + .182f * S(z * 1.337f + x) + .12f * C(x * 3 + z) + Mathf.Abs(x) * .079f + .42f * S(x * .53f - z * .33f));
            float v = Mathf.Lerp(pool, grade, Ease((d - w + 1.1f) / 4.13f));
            if (Mathf.Abs(x) < 1.3f)
                v = Mathf.Lerp(v, ground - .011f, Ease((Mathf.Abs(z) - 5.14f) * 1.24f) * (1 - Ease((Mathf.Abs(z) - 6.2f) * .95f)));
            float rootdist = Mathf.Sqrt((x - 1.75f) * (x - 1.75f) + (z - 8) * (z - 8));
            v = Mathf.Lerp(v, .305f + .085f * (z - 8), Ease((2.92f - rootdist) * .82f));
            return v * Ease((26 - Mathf.Max(Mathf.Abs(x), Mathf.Abs(z))) * .25f);
        }

        static Vector3 LandPoint(float x, float z) => V(x, CreekGrade(x, z), z);
        // Bake the current and the lee of each boulder into a continuous colour field.
        // Width runs across the banks. Length follows the creek instead of world Z.
        static void SurfaceMap(Material mat, string title, int width, int height, Color32[] pixels)
        {
            var map = new Texture2D(width, height, TextureFormat.RGBA32, true, false)
            {
                name = title,
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 6,
                filterMode = FilterMode.Trilinear
            };
            map.SetPixels32(pixels);
            map.Apply(true, false);
            Save(map);
            mat.SetTexture("_BaseColorMap", map);
            UnityEditor.EditorUtility.SetDirty(mat);
        }

        static float Noise(float x, float z) => Mathf.PerlinNoise(x + 73.14f, z + 97.724f);
        static void Whitewater(Material water, System.Collections.Generic.List<Vector3> breaks)
        {
            const int width = 384, height = 2048;
            var wake = new float[width * height];
            var collar = new float[width * height];
            var colors = new Color32[width * height];
            // Foam drifts around each stone in two thin tails that narrow and disperse.
            foreach (var stone in breaks)
            {
                float r = stone.y, length = .39f + 2.06f * r;
                float stoneZ = Course(stone.x), exposed = Ease((r - .119f) * 7.3f);
                int start = Mathf.Max(0, Mathf.FloorToInt((stone.x - 1.29f * r + 25.2f) * height / 50.4f));
                int stop = Mathf.Min(height, Mathf.CeilToInt((stone.x + length + 25.2f) * height / 50.4f));
                int left = Mathf.Max(0, Mathf.FloorToInt((stone.z - r * 2.08f + 3.5f) * width / 7));
                int right = Mathf.Min(width, Mathf.CeilToInt((stone.z + r * 2.08f + 3.5f) * width / 7));
                for (int j = start; j < stop; j++)
                {
                    float x = (j + .5f) * 50.4f / height - 25.2f - stone.x;
                    float tail = T(x / length);
                    float curve = Course(stone.x + x) - stoneZ;
                    float curl = r * .703f * (1 - tail * tail) + .026f * S(x * 19 + stone.z);
                    float run = Ease(1 + x / r) * (1 - Ease(tail));
                    float along = x / (r * .862f);
                    for (int i = left; i < right; i++)
                    {
                        float d = (i + .5f) * 7 / width - 3.5f - stone.z;
                        float eddy = Noise((stone.x + x) * 5.7f, (stone.z + d) * 7.8f) - .5f;
                        float side = Mathf.Abs(Mathf.Abs(d + eddy * (.051f + .136f * tail) + .033f * S(tail * 11 + stone.x)) - curl);
                        float value = run * Ease(1 - side / (r * .48f + .062f + tail * .15f));
                        int k = j * width + i;
                        wake[k] = Mathf.Max(value, wake[k]);
                        if (exposed > .001f)
                        {
                            // Measure the upstream collar in world space so it still hugs
                            // the rock as the stream turns across the gully.
                            float cross = (d + curve) / (r * .649f);
                            float dist = Mathf.Sqrt(along * along + cross * cross);
                            float ring = Ease(1 - Mathf.Abs(dist - 1.11f + .38f * eddy) / .526f);
                            float front = 1 - .42f * Ease(.39f + x / (r * 1.84f));
                            collar[k] = Mathf.Max(collar[k], exposed * ring * front);
                        }
                    }
                }
            }

            Color deep = new Color32(24, 41, 46, 255), churn = new Color32(82, 107, 111, 255), froth = new Color32(222, 232, 226, 255);
            for (int j = 0; j < height; j++)
            {
                float x = (j + .5f) * 50.4f / height - 25.2f;
                float lip = Ease(.35f + .37f * C(x * 1.87f) - .31f * C(x * 3.1f));
                for (int i = 0; i < width; i++)
                {
                    int k = j * width + i;
                    float d = (i + .5f) * 7 / width - 3.5f;
                    float meander = Noise(x * 1.1f, d * 1.31f);
                    float curl = d + .245f * meander + .041f * S(5.2f * x + d * 4.46f);
                    float a = Noise(x * 2.78f, curl * 6.1f);
                    float b = Noise(x * 7.22f + .36f * a, curl * 18.7f);
                    float c = Noise(x * 14.69f, curl * 29.8f + .64f * b);
                    float riffle = .39f * a + .36f * b + .25f * c;
                    float turbulence = .34f * lip + .925f * wake[k] + .24f * meander;
                    float strand = Ease(1 - Mathf.Abs(.493f - b + .25f * (c - .5f)) * 10.6f);
                    float bubbles = Ease((riffle + .223f * turbulence - .673f) * 6.8f);
                    float scour = collar[k] * T(.33f + .48f * c + .43f * strand + .31f * b);
                    float foam = Mathf.Max(scour, bubbles * T(.226f + turbulence * .794f));
                    float halo = T(collar[k] * .81f + wake[k] * .59f);
                    foam = T(foam + .21f * strand * halo + .063f * lip * strand);
                    var dye = Color.Lerp(deep, churn, T(.067f + riffle * .29f + turbulence * .39f + .135f * halo));
                    colors[k] = Color.Lerp(dye, froth, foam);
                }
            }

            SurfaceMap(water, "Fern Creek - broken water and stone wakes", width, height, colors);
        }

        static void Ravine()
        {
            Group("05 · Graded ravine / 52 m");
            var trail = M("543D2D", "dirt", .54f);
            var grass = M("364229", "grass", .35f);
            var gravel = M("514840", "gravel", .77f);
            var water = M("FEFEF9", "water", .61f);
            const int n = 160;
            const float pitch = 52f / n;
            Vector3[, ] points = new Vector3[n + 1, n + 1];
            for (int j = 0; j <= n; j++)
                for (int i = 0; i <= n; i++)
                    points[i, j] = LandPoint(-26 + i * pitch, -26 + j * pitch);
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    float x = -26 + (i + .5f) * pitch, z = -26 + (j + .5f) * pitch;
                    float distance = Mathf.Abs(z - Course(x));
                    Material mat = distance < 3.04f + R(-.23f, .23f) ? gravel : Mathf.Abs(x - Trail(z)) < 1.09f + R(-.22f, .25f) ? trail : grass;
                    Panel(points[i, j], points[i, j + 1], points[i + 1, j + 1], points[i + 1, j], mat, z * .42f, x * .42f, pitch * .42f, pitch * .42f);
                }

            Group("05 · Fast water / creek");
            Vector3 Flow(float x, float d)
            {
                float z = Course(x) + d;
                return V(x, WaterLevel(x) + .018f * C(d * 5 + x * 3) + .014f * S(z * 1.71f + x * 3) + .028f * (Noise(x * 3.6f, d * 2.8f) - .5f), z);
            }

            const int across = 48, along = 392;
            const float du = 7f / across, dv = 50.4f / along;
            for (int j = 0; j < across; j++)
                for (int i = 0; i < along; i++)
                {
                    float x = -25.2f + dv * i, d = -3.5f + du * j;
                    Panel(Flow(x, d), Flow(x, d + du), Flow(x + dv, d + du), Flow(x + dv, d), water, j / (float)across, i / (float)along, 1f / across, 1f / along);
                }

            Flush(false);
            Group("05 · River stones and moss");
            var breaks = new System.Collections.Generic.List<Vector3>();
            var rocks = new[]
            {
                M("62615B", "rock", .78f),
                M("4A4F4F", "rock", .71f),
                M("928E83", "rock", .6f),
                M("363734", "rock", .88f)
            };
            for (int k = 0; k < 640; k++)
            {
                float x = R(-22, 22), d = R(-3.5f, 3.5f);
                if (Mathf.Abs(d) < 1.23f && k % 5 != 0)
                    continue;
                float r = R(.12f, .62f), z = Course(x) + d;
                if (k % 9 == 1)
                    r *= 1.75f;
                float y = Mathf.Max(CreekGrade(x, z), WaterLevel(x)) - .207f * r;
                if (CreekGrade(x, z) < WaterLevel(x) + .117f)
                    breaks.Add(V(x, r, d));
                Ball(V(x, y, z), V(r * 1.7f, r, r * 1.22f), Pick(rocks), V(R(-28, 28), R(-92, 92), R(-20, 20)));
                if (k % 4 == 0)
                    O(x, y + r * .413f, z, r * .84f, r * .18f, r * .79f, moss);
            }

            // Smaller submerged stones seed short irregular eddies across shallow water.
            for (int i = 0; i < 1275; i++)
            {
                float x = R(-18.1f, 4.6f), d = R(-2.65f, 2.65f), r = R(.041f, .143f), offset = R(-.13f, .13f), level = R(.28f, .81f);
                if (Noise(x * 1.6f, d * 2.47f) > level)
                    breaks.Add(V(x, r, d + offset));
            }

            Whitewater(water, breaks);
            Flush(false);
            Group("05 · Salal, ferns and root systems");
            var fern = M("BDCCA2", "fern", .51f);
            var fern2 = M("9BBC9F", "fern", .56f);
            for (int i = 0; i < 575; i++)
            {
                float x = R(-21, 21), z = R(-22, 22);
                if (i < 205)
                {
                    x = R(-12, 5);
                    z = Course(x) + (i % 2 == 0 ? 1 : -1) * R(3.08f, 5.72f);
                }

                if (i >= 205 && i < 300)
                {
                    z = R(6.08f, 16);
                    x = Trail(z) + (i % 2 == 0 ? 1 : -1) * R(1.22f, 2.84f);
                }

                if (Mathf.Abs(x - Trail(z)) < 1.06f || Mathf.Abs(z - Course(x)) < 2.78f)
                    continue;
                Vector3 center = LandPoint(x, z) - V(0, .082f, 0);
                float h = R(.39f, 1.12f);
                int count = i < 300 ? 13 : 7;
                for (int j = 0; j < count; j++)
                {
                    float a = R(-.27f, .27f) + tau * j / count, r = R(.32f, .74f) * h;
                    Vector3 flat = V(C(a) * r, 0, S(a) * r), side = V(-S(a), 0, C(a)) * h * .119f;
                    float end = R(.09f, .47f) * h;
                    var mat = j % 2 == 0 ? fern : fern2;
                    var p = center;
                    for (int k = 0; k < 3; k++)
                    {
                        float t = (k + 1) / 3f;
                        Vector3 q = center + t * flat + V(0, 1.17f * h * t * (1 - t) + end * t, 0);
                        Panel(p - side, p + side, q + side, q - side, mat, .063f, .04f + k * .288f, .206f, .288f);
                        p = q;
                    }
                }
            }

            for (int j = 0; j < 296; j++)
            {
                float x = R(-10f, 4.9f), z = Course(x) + R(3.22f, 6.66f);
                if (Mathf.Abs(x - Trail(z)) < 1.09f || Mathf.Abs(x) < 1 && z < 6.5f)
                    continue;
                float h = R(.31f, 1.039f);
                Bush(LandPoint(x, z) - V(0, .056f, 0), h, j % 3 == 0 ? fern2 : fern);
            }

            for (int j = 0; j < 32; j++)
            {
                float x = R(-9, 1), z = Course(x) + R(3.16f, 4.56f);
                if (Mathf.Abs(x) < 1.31f)
                    continue;
                float h = R(.47f, 1.317f);
                Ball(LandPoint(x, z), V(h * 1.3f, h, .88f * h), Pick(rocks), V(R(-37, 37), R(-90, 90), R(-16, 16)));
            }

            // Exposed roots and fine gravel break up the walking line just beyond the deck.
            for (int j = 0; j < 21; j++)
            {
                float z = R(6.31f, 14.14f), x = Trail(z);
                int s = j % 2 == 0 ? -1 : 1;
                Vector3 prev = LandPoint(x + s * 1.28f, z) + V(0, .028f, 0);
                for (int k = 0; k < 7; k++)
                {
                    z += R(-.118f, .174f);
                    Vector3 next = LandPoint(x + s * (1.28f - (k + 1) * .16f), z) + V(0, .017f, 0);
                    Cone(prev, next, .049f - k * .005f, .042f - k * .005f, wet, 6);
                    prev = next;
                }
            }

            for (int j = 0; j < 127; j++)
            {
                float z = R(6.044f, 13.11f), x = Trail(z) + R(-1.18f, 1.18f);
                float h = R(.022f, .137f);
                Ball(LandPoint(x, z), V(h * 1.34f, h * .55f, h), Pick(rocks), V(0, R(0, 178), 0));
            }

            Flush(false);
            Group("05 · Douglas fir grove / near field");
            Material trunk = M("504432", "bark", .61f), fir0 = M("C6DEC7", "Fir0", .27f), fir1 = M("AFC7B4", "Fir1", .27f);
            Material twig = M("AEC4A7", "twig", .38f);
            for (int i = 0; i < 169; i++)
            {
                float x = R(-22, 22), z = R(-22, 22);
                if (Mathf.Abs(x - Trail(z)) < 2.25f || Mathf.Abs(z - Course(x)) < 3.4f || Mathf.Abs(z) < 6 && Mathf.Abs(x) < 3.5f)
                    continue;
                if (Mathf.Abs(x - 1.75f) < 2 && Mathf.Abs(z - 8) < 2.4f)
                    continue;
                Vector3 p = LandPoint(x, z) - V(0, .57f, 0);
                float h = R(12, 24), radius = R(.131f, .416f);
                if (i % 3 != 0)
                {
                    Cone(p, p + V(0, h, 0), radius, .036f, trunk, 11);
                    for (int j = 0; j < 4; j++)
                    {
                        float angle = j * tau / 4 + .133f * x;
                        Vector3 a = V(C(angle), 0, S(angle));
                        Cone(p + V(0, 1.5f, 0), p + a * radius * 2.42f, .133f, .048f, trunk, 7);
                    }
                }

                for (int j = 0; j < 2; j++)
                {
                    float a = x * .6f + j * Mathf.PI * .5f;
                    Vector3 e = V(C(a), 0, S(a)) * .245f * h, t = p + V(0, h, 0);
                    Panel(p - e, p + e, t + e, t - e, i % 2 == 0 ? fir0 : fir1, 0, 0, 1, 1);
                }

                for (int j = 0; j < 5; j++)
                {
                    float a = x + tau * j / 5;
                    Vector3 e = V(C(a), 0, S(a)), w = V(-S(a), 0, C(a)) * .44f;
                    Vector3 basePoint = p + V(0, R(3.5f, 8.86f), 0);
                    Vector3 bend = basePoint + e * R(.68f, 1.7f) - V(0, R(.04f, .48f), 0);
                    Cone(basePoint, bend, .044f, .02f, trunk, 6);
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 mid = Vector3.Lerp(basePoint, bend, .47f + k * .25f);
                        Vector3 tip = mid + e * .74f + V(0, R(-.73f, .09f), 0) + w * (k - 1) * .7f;
                        Panel(mid - w, mid + w, tip + w, tip - w, twig, .194f, .656f, .24f, .331f);
                    }
                }
            }

            Flush(false);
            Group("05 · Bank-side sword ferns");
            for (int j = 0; j < 13; j++)
            {
                float x = -1.36f - j * .341f;
                float z = Course(x) + 4.32f + .472f * C(j * 3.93f);
                SwordFern(LandPoint(x, z) - V(0, .021f, 0), R(.973f, 1.442f));
            }

            for (int j = 0; j < 7; j++)
            {
                float z = 3.24f + .436f * j, x = 1.25f + R(.07f, .407f);
                SwordFern(LandPoint(x, z) - V(0, .016f, 0), R(.778f, 1.28f));
            }

            Flush(false);
        }

        // The broad clumps further from the trail use arched portions of the botanical
        // atlas. Keep the tip and rachis on a single curved strip to avoid folded corners.
        static void Bush(Vector3 center, float height, Material frond)
        {
            float turn = R(0, tau);
            for (int i = 0; i < 14; i++)
            {
                float a = turn + 2.4f * i;
                float reach = height * R(.44f, .81f), w = height * .092f;
                var u = V(C(a), 0, S(a));
                var side = V(-S(a) * w, 0, C(a) * w);
                float lift = height * R(.32f, .54f), end = height * R(.075f, .397f);
                float roll = .57f * C(2.42f * i);
                var p = center;
                var left = side;
                for (int j = 1; j <= 6; j++)
                {
                    float k = j / 6f;
                    var q = center + u * (reach * k * (.6f + .4f * k)) + V(0, lift * S(k * 2.95f) + end * k, 0);
                    var edge = Quaternion.AngleAxis(roll * 50 * k, u) * side;
                    Panel(p - left, p + left, q + edge, q - edge, frond, .071f, .047f + (j - 1) * .144f, .178f, .144f);
                    p = q;
                    left = edge;
                }
            }
        }

        // Individual sword fern pinnae have a raised ridge and a tip curving toward
        // the end of the frond. Near-ground outer fronds droop under their rain load.
        static void SwordFern(Vector3 center, float size)
        {
            var stem = M("82915B", "leaf", .55f);
            var colors = new[]
            {
                M("445F38", "leaf", .57f),
                M("5D7946", "leaf", .57f),
                M("668051", "leaf", .62f),
                M("3D5D42", "leaf", .58f)
            };
            float angle = R(0, tau);
            for (int i = 0; i < 9; i++)
            {
                float a = angle + i * 2.397f + R(-.16f, .16f);
                float n = i / 8f, span = size * R(.78f, 1.09f), rim = (.96f - .51f * n) * span;
                float peak = span * (.362f + .064f * n), rise = span * (.068f + .65f * n);
                Vector3 forward = V(C(a), 0, S(a)), lateral = V(-S(a), 0, C(a));
                float lean = R(-.089f, .089f) * span, twist = R(-26, 26);
                Vector3 Along(float t) => center + forward * (rim * t * (.577f + .423f * t)) + lateral * lean * S(t * 3.27f) + V(0, peak * S(t * 2.97f) + rise * t, 0);
                Material low = Pick(colors), high = Pick(colors);
                var p = center;
                for (int j = 1; j <= 23; j++)
                {
                    float t = j / 23f;
                    var q = Along(t);
                    var tangent = (q - p).normalized;
                    var side = Quaternion.AngleAxis(t * twist, tangent) * lateral;
                    var up = Vector3.Cross(side, tangent).normalized;
                    float s0 = span * (.0038f - .0027f * t);
                    Quad(p - side * s0, p + side * s0, q + side * s0, q - side * s0, stem);
                    if (j >= 4)
                        foreach (int sign in Both)
                        {
                            float f = (j - .47f + sign * .145f) / 23;
                            float width = span * (.0123f - .0046f * t) * R(.84f, 1.14f);
                            float length = span * R(.067f, .097f) * Mathf.Pow(Mathf.Max(.001f, S((t - .063f) * 3.34f)), .62f);
                            var foot = Along(f);
                            var dir = side * sign + tangent * (.32f + .9f * t * t);
                            var curl = up * length * R(.091f, .33f);
                            var mid = foot + dir * length * .47f + curl;
                            var a0 = foot - tangent * width * .31f;
                            var b0 = foot + tangent * width * .72f;
                            var lower = mid - tangent * width - up * (.071f * length);
                            var upper = mid + tangent * width - up * (.087f * length);
                            var tip = foot + dir * length + tangent * (.174f * length) + curl * .12f;
                            Quad(a0, lower, mid, foot, low);
                            Quad(foot, mid, upper, b0, high);
                            Tri(lower, tip, mid, low);
                            Tri(mid, tip, upper, high);
                        }

                    p = q;
                }
            }
        }

        // Irregular water margins and a few expanding ripples catch the lamps on the apron.
        static void Puddle(float x, float z, float rx, float rz, float level)
        {
            const int n = 36;
            Material reflection = M("60696C", "water", .975f, .215f), margin = M("464849", "asphalt", .865f, .04f), ring = M("7A858B", "water", .85f, .11f);
            Vector3 p = V(x, level, z);
            float a = R(0, tau), b = R(0, tau);
            Vector3 Edge(float t)
            {
                float f = 1 + .118f * S(t * 3 + a) + .173f * C(t * 5 + b) + .052f * S(t * 11 + a);
                return V(rx * f * C(t), 0, rz * f * S(t));
            }

            for (int i = 0; i < n; i++)
            {
                Vector3 v = Edge(tau * i / n), u = Edge(tau * (i + 1) / n);
                Tri(p, p + u, p + v, reflection);
                var fall = V(0, -.002f, 0);
                Quad(p + u, p + u * 1.056f + fall, p + v * 1.056f + fall, p + v, margin);
            }

            if (rx < .7f)
                return;
            for (int j = 0; j < 16; j++)
            {
                var center = p + V(R(-.64f, .64f) * rx, .0019f, R(-.56f, .56f) * rz);
                float r = R(.023f, .116f);
                for (int i = 0; i < 15; i++)
                {
                    float t = i * tau / 15;
                    var q = V(C(t), 0, S(t));
                    var end = V(C(t + tau / 15), 0, S(t + tau / 15));
                    Quad(center + q * r, center + end * r, center + end * (r + .003f) + V(0, .002f, 0), center + q * (r + .003f) + V(0, .002f, 0), ring);
                }
            }
        }

        static void Branch(Vector3 basePt, Vector3 tip, float size)
        {
            Vector3 axis = tip - basePt;
            Vector3 across = Vector3.Cross(axis, Vector3.up).normalized;
            Material branch = M("423327", "bark", .72f);
            var needles = M("8D9E77", "twig", .51f);
            Vector3 prev = basePt;
            for (int i = 0; i < 11; i++)
            {
                float k = (i + 1) / 11f;
                Vector3 next = basePt + axis * k - V(0, .113f * size * S(k * Mathf.PI), 0);
                Cone(prev, next, size * (.031f - .029f * i / 11), size * (.031f - .029f * k), branch, 7);
                foreach (int sign in Both)
                {
                    var end = next + axis * .132f + across * sign * R(.183f, .456f) * size + V(0, -R(.117f, .482f) * size, 0);
                    Cone(next, end, .008f * size, .0025f * size, branch, 5);
                    for (int j = 0; j < 6; j++)
                    {
                        var root = Vector3.Lerp(next, end, j * .17f);
                        var side = (axis.normalized * .112f + across * R(-.07f, .07f)) * size;
                        var point = root + V(0, -R(.17f, .34f) * size, 0) + axis * .058f + across * R(-.117f, .117f) * size;
                        Panel(root - side, root + side, point + side, point - side, needles, .281f, .225f, .377f, .416f);
                    }
                }

                prev = next;
            }
        }

        // Exposed boughs close enough to silhouette against the sky. The limbs curve,
        // fork at unequal intervals and support pendulous sprays of tapered needles.
        static void FirBough(Vector3 start, Vector3 end, float size)
        {
            var bark = M("453928", "bark", .67f);
            var young = M("52663E", "leaf", .53f);
            var old = M("2D4539", "leaf", .49f);
            var cut = M("B7C8AB", "twig", .41f);
            Vector3 run = end - start, forward = run.normalized;
            Vector3 side = Vector3.Cross(Vector3.up, forward).normalized;
            float bend = R(-.19f, .17f);
            Vector3 Wood(float t) => start + run * t + side * (bend * S(3.14159f * t) + .044f * S(11 * t)) + Vector3.up * size * (-.263f * S(t * 2.99f) + .044f * S(t * 13.6f));
            Vector3 last = start;
            for (int i = 1; i <= 13; i++)
            {
                float t = i / 13f;
                var node = Wood(t);
                Cone(last, node, size * (.043f - .04f * (t - 1f / 13)), size * (.043f - .04f * t), bark, 7);
                last = node;
                if (i < 2)
                    continue;
                foreach (int sign in Both)
                {
                    float station = (i - R(0, .72f)) / 13f;
                    var basePoint = Wood(station);
                    float spread = R(.19f, .535f) * size * (1.23f - t * .655f);
                    var offset = side * sign * spread + forward * size * R(.162f, .481f) + V(0, -size * R(.078f, .327f), 0);
                    Vector3 root = basePoint;
                    for (int j = 0; j < 5; j++)
                    {
                        float a = (j + 1) * .2f;
                        Vector3 tip = basePoint + offset * a + V(0, .063f * S(3.14f * a), 0);
                        Cone(root, tip, (.009f - j * .0015f) * size, (.0077f - j * .0015f) * size, bark, 5);
                        var dir = (offset.normalized * .53f + forward * R(.03f, .69f) + side * R(-.46f, .46f) + Vector3.down * R(.22f, 1.32f)).normalized;
                        var cross = Vector3.Cross(dir, side).normalized;
                        var width = Vector3.Cross(cross, dir).normalized;
                        float length = R(.102f, .293f) * size;
                        var top = tip + dir * length;
                        var left = width * length * .431f;
                        if ((i + j) % 2 == 0)
                            Panel(tip - left, tip + left, top + left, top - left, cut, .302f, .223f, .342f, .379f);
                        var stem = dir * length;
                        Quad(tip - cross * .002f, tip + cross * .002f, top + cross * .0006f, top - cross * .0006f, bark);
                        for (int k = 0; k < 15; k++)
                        {
                            float f = (k + .48f) / 15;
                            var p = tip + stem * f;
                            var aside = Quaternion.AngleAxis((k % 2 == 0 ? 0 : 176) + R(-31, 31), dir) * width;
                            float q = R(.029f, .072f) * size * (1 - .58f * f * f);
                            Tri(p - dir * .0051f, p + aside * q + dir * q * (.55f + f * .51f), p + dir * .0051f, k > 11 ? young : old);
                        }

                        root = tip;
                    }
                }
            }
        }

        static void BluffFir()
        {
            Group("06 · Windfall bluff / hemlock at the rail");
            var p = V(4.46f, 0, 5.93f);
            var bark = M("443728", "bark", .67f);
            var split = M("312E23", "bark", .72f);
            Cone(p - V(0, 6, 0), p + V(-.273f, 15, .151f), .418f, .103f, bark, 22);
            for (int i = 0; i < 27; i++)
            {
                float a = i * tau / 27;
                var radial = V(C(a), 0, S(a));
                float r = R(.019f, .053f);
                var q = p + radial * .352f - V(0, 3, 0);
                for (int j = 0; j < 6; j++)
                {
                    var next = p + radial * R(.962f, 1.033f) * (.327f - .018f * j) + V(-.021f * (j + 1), -1.85f + 1.15f * j, .013f * j);
                    Cone(q, next, r, r * .91f, i % 4 == 0 ? split : bark, 6);
                    r *= .926f;
                    q = next;
                }
            }

            FirBough(p + V(0, 3.91f, 0), V(1.76f, 3.446f, 5.16f), 1.09f);
            FirBough(p + V(0, 3.29f, 0), V(2.994f, 2.688f, 4.726f), .874f);
            FirBough(p + V(0, 2.648f, 0), V(3.71f, 2.382f, 5.089f), .69f);
            FirBough(p + V(0, 1.734f, 0), V(3.837f, 1.611f, 5.48f), .607f);
            FirBough(p + V(0, 1.144f, 0), V(3.021f, .762f, 5.024f), .83f);
            FirBough(p + V(0, .364f, 0), V(2.562f, .126f, 5.281f), .842f);
            FirBough(p + V(0, 2.987f, 0), V(5.928f, 2.057f, 5.28f), 1.18f);
            Flush(false);
        }

        static void HallGarden()
        {
            Group("04 · Rain garden and verge");
            var fern = M("C8D6AE", "fern", .51f);
            var shade = M("A3BC9C", "fern", .56f);
            var soil = M("463726", "dirt", .69f);
            var rock = M("716D5F", "rock", .58f);
            // Low retaining boards against the hall and an open gravel path into the trees.
            B(6.5f, .072f, -1.49f, 4.904f, .14f, 2.66f, soil);
            B(6.5f, .103f, -2.845f, 4.99f, .191f, .119f, wet);
            foreach (int k in Both)
                B(6.5f + 2.43f * k, .088f, -1.48f, .112f, .221f, 2.72f, wet);
            for (int i = 0; i < 54; i++)
            {
                float x = R(4.16f, 8.78f), z = R(-2.74f, -.39f);
                if (i % 3 == 0)
                    Ball(V(x, .151f, z), V(R(.26f, .69f), R(.211f, .458f), R(.16f, .578f)), rock, V(R(-23, 23), R(2, 176), 0));
                Bush(V(x, .072f, z), R(.41f, 1.32f), i % 3 == 0 ? fern : shade);
            }

            for (int i = 0; i < 42; i++)
            {
                float x = R(-9.73f, -7.72f), z = R(-3.12f, 9.71f);
                Bush(V(x, -.017f, z), R(.47f, 1.43f), i % 2 == 0 ? fern : shade);
            }

            for (int i = 0; i < 97; i++)
            {
                float z = R(.164f, 14.93f), x = R(8.44f, 12.06f);
                if (Mathf.Abs(x - (10.32f + .47f * C(z * .43f))) < .951f)
                    continue;
                Bush(V(x, -.023f, z), R(.46f, 1.529f), i % 2 == 0 ? fern : shade);
            }

            for (int i = 0; i < 4; i++)
                Branch(V(-15, 6.16f, -9.6f + i), V(-10.01f + R(-.51f, 1.183f), R(3.97f, 4.41f), -6.16f + i * .48f), R(.74f, 1.2f));
            // Small shielded path lights. Their glass is dark during the day.
            for (int i = 0; i < 3; i++)
            {
                float x = 4.64f + 1.87f * i;
                Y(x, -2.628f, .17f, .516f, .021f, cast);
                Y(x, -2.628f, .426f, .513f, .046f, Glass("CBB388", .61f));
                Ring(x, -2.628f, .515f, .568f, .093f, .04f, cast, 13);
                Y(x, -2.628f, .566f, .588f, .04f, cast);
            }

            Flush(false);
            Group("04 · Storm drainage");
            Puddle(-6.12f, -6.063f, 2.123f, .935f, .008f);
            Puddle(-3.14f, -8.328f, 1.92f, .841f, .0094f);
            Puddle(-1.51f, -4.921f, .843f, .48f, .0069f);
            Puddle(1.55f, -5.134f, 1.074f, .569f, .007f);
            Puddle(-7.72f, -9.13f, 1.404f, .561f, .007f);
            for (int i = 0; i < 18; i++)
                Puddle(R(-11, 6), R(-11, -3.97f), R(.12f, .63f), R(.12f, .378f), .004f + i * .00012f);
            B(-4.29f, .012f, -6.39f, .681f, .015f, .421f, cast);
            B(-4.29f, .021f, -6.39f, .602f, .008f, .356f, black);
            for (int i = 0; i < 13; i++)
                B(-4.574f + i * .047f, .028f, -6.39f, .022f, .013f, .357f, cast);
            B(-4.29f, .028f, -6.39f, .608f, .013f, .018f, cast);
            FallenLeaves(-3.74f, -7.28f, 10.41f, 4.73f, 241, .028f);
            Flush(false);
            Group("04 · Fern beds at the entrance");
            for (int j = 0; j < 5; j++)
                SwordFern(V(-7.826f - j * .389f, .017f, -2.817f + .232f * S(j * 4.51f)), R(.63f, 1.055f));
            for (int j = 0; j < 6; j++)
                SwordFern(V(4.37f + j * .799f, .158f, -2.61f + .098f * S(j)), R(.731f, 1.133f));
            Flush(false);
        }

        static void PorchDetail()
        {
            Group("06 · Storm clips, shingle checks and runoff");
            var pewter = M("77786E", "metal", .67f, .53f);
            var grey = M("5B5344", "wood", .66f);
            var lichen = M("525C37", "grass", .53f);
            foreach (float x in new[]
            {
                -1.025f,
                -.036f,
                .953f,
                1.942f,
                2.931f
            }

            )
            {
                B(x, .911f, 1.833f, .168f, .109f, .006f, pewter);
                foreach (int sign in Both)
                    Rod(V(x + sign * .051f, .918f, 1.816f), V(x + sign * .051f, .918f, 1.841f), .011f, rust, 6);
            }

            for (int i = 0; i < 126; i++)
            {
                float x = R(-1.04f, 2.82f), z = R(1.84f, 2.002f);
                Chip(V(x, 1.0307f, z), V(R(.008f, .082f), 0, R(-.0016f, .0016f)), V(0, 0, R(.0007f, .0023f)), i % 3 == 1 ? dark : grey);
                if (i % 3 == 0)
                {
                    float y = R(.926f, 1.029f);
                    Chip(V(x, y, y > .978f ? 1.837f : 1.873f), V(R(.003f, .017f), -.001f, 0), V(0, R(.001f, .0031f), 0), i % 2 == 0 ? lichen : grey);
                }
            }

            Drips(-1.033f, 2.74f, .908f, 1.882f, 34);
            Drips(-.58f, -.34f, 2.427f, 2.876f, 11, -.374f);
            for (int i = 0; i < 58; i++)
            {
                float z = R(.85f, 2.02f), y = R(.879f, 2.11f);
                if (i % 2 == 0)
                    Chip(V(-.9689f, 1.49f + R(-.027f, .026f), z), V(0, .0009f, R(.002f, .018f)), V(0, R(.0007f, .0021f), 0), grey);
                else
                    Chip(V(-.9697f, y, 1.434f + R(-.028f, .028f)), V(0, R(.003f, .021f), .0009f), V(0, 0, R(.0006f, .0027f)), i % 3 == 0 ? lichen : grey);
            }

            Bush(V(-.942f, .176f, 1.78f), .611f, M("C8C475", "fern", .5f));
            Flush(false);
            BluffFir();
        }

        // Native wooded margins. Four shared, non-colliding meshes can be rotated and
        // scaled at each site without duplicating their modeled leaves in the mesh bank.
        static GameObject[] vergeTemplates;
        static void ForestBerry(Vector3 p, float r, Material fruit)
        {
            var h = V(0, r, 0);
            var x = V(r, 0, 0);
            var z = V(0, 0, r);
            foreach (int sign in Both)
            {
                var tip = p + h * sign;
                Tri(tip, p + x, p + z, fruit);
                Tri(tip, p + z, p - x, fruit);
                Tri(tip, p - x, p - z, fruit);
                Tri(tip, p - z, p + x, fruit);
            }
        }

        // Salal grows in low arching sprays. Red huckleberry is more upright, with
        // thinner shoots and small fruit hanging individually below the leaf blades.
        static void BerrySpray(Vector3 root, float height, bool red)
        {
            var stem = red ? M("695634", "leaf", .44f) : M("704A36", "leaf", .42f);
            var deep = M("284632", "leaf", .57f);
            var wax = M("49643B", "leaf", .58f);
            var newLeaf = M("74864C", "leaf", .52f);
            var fruit = red ? M("8B2920", "leaf", .66f) : M("292032", "leaf", .51f);
            var angle = R(0, tau);
            for (int j = 0; j < 7; j++)
            {
                float a = angle + j * 2.4f + R(-.21f, .21f), h = height * R(.62f, 1.13f);
                var f = V(C(a), 0, S(a));
                var side = V(-S(a), 0, C(a));
                float reach = height * (red ? .44f : .65f) * R(.55f, 1.17f);
                float lift = red ? .066f : .187f;
                Vector3 Cane(float t) => root + f * (reach * t * (.31f + .69f * t)) + side * (.051f * S(6.5f * t + j) * t) + V(0, h * (t + lift * S(3.9f * t)), 0);
                Vector3 prev = root;
                for (int k = 1; k <= 5; k++)
                {
                    float t = k / 5f;
                    var pt = Cane(t);
                    Cone(prev, pt, .0098f - .00151f * k, .0081f - .00146f * k, stem, 4);
                    prev = pt;
                }

                for (int k = 0; k < 3; k++)
                {
                    float t = .288f + k * .215f;
                    Vector3 origin = Cane(t);
                    float sign = (k + j) % 2 == 0 ? 1 : -1;
                    var axis = (f * R(.22f, .76f) + side * sign * R(.48f, .84f) + Vector3.up * (red ? .94f : .51f)).normalized;
                    float run = h * R(.23f, .43f);
                    var end = origin + axis * run;
                    Cone(origin, end, .0047f, .0015f, stem, 4);
                    var across = Vector3.Cross(axis, Vector3.up).normalized;
                    for (int m = 0; m < 7; m++)
                    {
                        float q = (m + 1) / 7f;
                        Vector3 start = origin + axis * (q * run);
                        var toward = (axis * .5f + across * (m % 2 == 0 ? -.94f : .94f) + V(0, R(-.49f, .24f), 0)).normalized;
                        var cross = Vector3.Cross(toward, Vector3.up).normalized;
                        float length = (red ? .063f : .107f) * R(.69f, 1.22f) * (.781f + .359f * height);
                        float w = length * (red ? .246f : .323f);
                        var ridge = start + toward * length * .47f + V(0, .147f * length, 0);
                        var left = ridge - cross * w - Vector3.up * (.113f * length);
                        var right = ridge + cross * w - Vector3.up * (.089f * length);
                        var tip = start + toward * length - V(0, .067f * length, 0);
                        Material m0 = (m == 6 && k > 0) ? newLeaf : (k == 0 ? deep : wax);
                        var basePoint = start + toward * .185f * length + V(0, .043f * length, 0);
                        var lip = start + toward * .779f * length - V(0, .009f * length, 0);
                        var bl = basePoint - cross * w * .59f;
                        var br = basePoint + cross * w * .62f;
                        var tl = lip - cross * w * .727f;
                        var tr = lip + cross * w * .70f;
                        Tri(start, bl, ridge, m0);
                        Tri(start, ridge, br, m0);
                        Tri(bl, left, ridge, m0);
                        Tri(br, ridge, right, m0);
                        Tri(left, tl, ridge, m0);
                        Tri(right, ridge, tr, m0);
                        Tri(tl, tip, ridge, m0);
                        Tri(ridge, tip, tr, m0);
                        if (m == 4 && (j + 2 * k) % 3 == 1)
                        {
                            Vector3 berry = start + V(0, -.029f, 0);
                            Quad(start - cross * .001f, start + cross * .001f, berry + cross * .001f, berry - cross * .001f, stem);
                            ForestBerry(berry, red ? .0068f : .0064f, fruit);
                            if (!red)
                                ForestBerry(berry + V(.008f, .005f, .004f), .0062f, fruit);
                        }
                    }
                }
            }
        }

        static void Cover(int type, Vector3 point, float scale, float yaw, float grade = 0)
        {
            if (vergeTemplates == null)
                vergeTemplates = new GameObject[4];
            var source = vergeTemplates[type];
            GameObject patch;
            if (!source)
            {
                var state = seed;
                seed = new System.Random(98027 + 1301 * type);
                Group(new[] { "Sword fern and salal", "Salal thicket", "Red huckleberry", "Sword fern bank" }[type]);
                var fern = M("C2D7A6", "fern", .58f);
                int n = type == 3 ? 5 : 3;
                for (int j = 0; j < n; j++)
                {
                    float a = tau * (j + .27f) / n;
                    Bush(V(C(a) * .482f, -.013f, S(a) * .294f), R(.48f, .897f), fern);
                }

                if (type == 0 || type == 3)
                    SwordFern(V(-.158f, 0, .036f), type == 3 ? 1.073f : .766f);
                if (type != 3)
                    BerrySpray(V(.237f, -.029f, .059f), type == 2 ? 1.073f : .743f, type == 2);
                if (type == 1)
                    BerrySpray(V(-.337f, -.038f, -.046f), .51f, false);
                patch = Flush(false);
                vergeTemplates[type] = patch;
                seed = state;
            }
            else
            {
                patch = UnityEngine.Object.Instantiate(source, parent, false);
                patch.name = source.name;
            }

            patch.transform.localPosition = point;
            patch.transform.localScale = Vector3.one * scale;
            patch.transform.localRotation = Quaternion.FromToRotation(Vector3.up, V(0, 1, -grade).normalized) * Quaternion.Euler(0, yaw, 0);
        }

        static void WoodlandEdges(int site)
        {
            // Keep layout variations isolated from all structural and prop random streams.
            Flush();
            seed = new System.Random(30011 + site);
            if (site == 3)
            {
                // 23 m by 38 m asphalt pad. Leave an opening towards the marker and trail.
                for (int j = 0; j < 15; j++)
                {
                    float z = -20.64f + j * 2.371f + R(-.47f, .47f);
                    float x = -14.01f - R(.07f, 1.028f) + .26f * S(z * .641f);
                    Cover(j % 4, V(x, -.302f, z), R(.97f, 1.55f), R(-37, 42));
                    if (j % 3 == 1)
                        Cover(1, V(x - 1.316f, -.299f, z + .44f), R(1.16f, 1.48f), R(-90, 90));
                }

                foreach (float z in new[]
                {
                    -18.1f,
                    -16.67f,
                    -15.01f,
                    -10.928f,
                    -9.67f,
                    -7.977f,
                    -6.285f,
                    -4.839f,
                    -3.54f
                }

                )
                {
                    float x = 10.148f + R(.087f, .694f);
                    Cover(z < -10 ? 2 : 0, V(x, -.293f, z), R(.868f, 1.183f), R(26, 157));
                }

                foreach (float z in new[]
                {
                    1.88f,
                    3.68f,
                    4.897f,
                    6.172f,
                    7.73f,
                    11.42f,
                    12.97f,
                    14.03f
                }

                )
                {
                    float x = 12.69f + R(-.147f, 1.29f);
                    float slope = .15f * Ease((x - 10) / 16);
                    Cover(seed.Next(4), V(x, -.292f + z * slope, z), R(.876f, 1.283f), R(-144, 140), slope);
                }
            }
            else if (site == 5)
            {
                // Grow against the downhill edge and the sides of the cabin. Keep the
                // eastern sightline above the rail and the walk around the porch free.
                for (int j = 0; j < 8; j++)
                {
                    float x = -6.16f + j * 1.435f, z = 2.87f + R(.11f, .514f);
                    Cover(j % 4, V(x, -.456f - (z - 2) * .86f, z), R(.877f, 1.21f), R(-74, 74), -.86f);
                }

                for (int j = 0; j < 5; j++)
                {
                    float z = -3.771f + j * 1.198f;
                    Cover(1 + j % 3, V(-6.913f + R(-.437f, .287f), -.458f, z), R(.82f, 1.07f), R(-63, 74));
                    if (j < 4)
                        Cover(j % 4, V(3.924f + R(-.13f, .38f), -.46f, z + .41f), R(.758f, 1.04f), R(-81, 53));
                }
            }
            else if (site == 9)
            {
                float Shoulder(float z) => 6.3f - .56f * z + 7 * S((z - 3) * .114f) * Ease((z - 5) / 29);
                // The outer shoulder is visible in the wet glass below the pole lamps.
                // Preserve both travel lanes, the egress at the doorway and the turn-in.
                for (int j = 0; j < 18; j++)
                {
                    float z = -3.31f + 1.82f * j + R(-.286f, .291f);
                    float x = Shoulder(z) + 5.09f + R(.01f, .83f);
                    Cover(j % 4, V(x, -.147f, z), R(.753f, 1.136f), R(9, 153));
                }

                foreach (float z in new[]
                {
                    -9.43f,
                    -7.92f,
                    -6.54f,
                    -4.21f,
                    -3.057f,
                    7.962f,
                    9.547f,
                    10.93f,
                    14.52f,
                    15.97f
                }

                )
                {
                    float x = Shoulder(z) - R(5.227f, 5.693f);
                    if (z < 0 && x < 3.167f)
                        continue;
                    Cover(z > 0 ? 0 : 1, V(x, -.151f, z), R(.73f, 1.126f), R(-81, 32));
                }

                for (int j = 0; j < 4; j++)
                    Cover(j % 3, V(-3.13f - R(.015f, .52f), -.152f, -4.517f + 1.418f * j), R(.816f, 1.023f), R(-133, 152));
            }
        }

        static void Drips(float x0, float x1, float y, float z, int count, float rake = 0)
        {
            Material water = Glass("95B0B7", .39f);
            for (int i = 0; i < count; i++)
            {
                float x = R(x0, x1), length = R(.009f, .048f), start = y + (x - x0) * rake;
                Y(x, z, start - length, start, R(.0009f, .0022f), water, 5);
                O(x, start - length, z, .006f, .011f, .006f, water);
                if (i % 3 == 0)
                    O(x, start - length - R(.029f, .23f), z, .005f, .012f, .005f, water);
            }
        }

        static void WetPane(float x1, float x2, float y1, float y2, float z, int count)
        {
            Material water = Glass("718F93", .36f);
            for (int i = 0; i < count; i++)
            {
                float x = R(x1, x2), y = R(y1, y2), r = R(.001f, .0046f), d = R(.0001f, .023f);
                if (i % 6 == 1)
                {
                    d = R(.05f, .23f);
                    r *= .52f;
                }

                d = Mathf.Min(d, y2 - y);
                Quad(V(x - r, y, z), V(x + r, y, z), V(x + r * .41f, y + d, z), V(x - r * .71f, y + d, z), water);
                if (i % 12 == 0)
                    O(x, y, z, .006f, .009f, .004f, water);
            }
        }

        static void LookoutEntry(Material[] siding)
        {
            Group("06 · Lookout / side door, stoop and rake vents");
            var seasoned = M("695342", "wood", .65f);
            Push(V(-1.115f, 0, -1.626f), V(0, -90, 0));
            foreach (int s in Both)
            {
                B(s * .539f, 1.074f, .089f, .078f, 2.148f, .243f, wet);
                B(s * .565f, 1.073f, -.064f, .13f, 2.145f, .066f, seasoned);
                B(s * .513f, 1.064f, -.104f, .027f, 2.124f, .035f, wet);
            }
            B(0, 2.134f, -.029f, 1.268f, .133f, .178f, seasoned);
            B(0, 2.218f, -.048f, 1.316f, .049f, .237f, cast);
            B(0, .017f, -.053f, 1.028f, .041f, .216f, steel);
            AccessBuilder.Door("Hemlock Lookout", V(0, .038f, .044f), 1f, 2.029f, 0, false, 2);
            B(0, .008f, -.594f, 1.06f, .013f, .674f, black);
            for (int i = 0; i < 19; i++)
                B(0, .019f, -.295f - i * .034f, 1.027f, .012f, .016f, M("443E31", "rubber", .64f));
            Pop();
            // Side trim, slatted vent and rake at the inland end of the cabin.
            for (int i = 0; i < 16; i++)
                B(-3.559f, .078f + i * .164f, -3.614f, 4.893f, .158f, .036f, Pick(siding));
            for (int s = -1; s <= 1; s += 2)
            {
                float z = s < 0 ? -3.603f : 2.223f;
                Tri(V(-6.087f, 2.613f, z), V(-1.032f, 2.613f, z), V(-3.55f, 3.652f, z), dark);
                for (int i = 0; i < 7; i++)
                {
                    float y = 2.625f + i * .141f;
                    float half = Mathf.Max(.025f, (3.638f - y - .042f) / .381f);
                    B(-3.55f, y + .067f, z + s * .018f, 2 * half, .131f, .028f, Pick(siding));
                }

                B(-3.55f, 2.609f, z + s * .042f, 5.117f, .106f, .072f, wet);
                B(-3.55f, 3.005f, z + s * .047f, .653f, .356f, .041f, cast);
                for (int k = 0; k < 6; k++)
                    Box(V(-3.55f, 2.873f + k * .051f, z + s * .078f), V(.601f, .033f, .044f), seasoned, V(-29 * s, 0, 0));
                Beam(V(-3.55f, 3.649f, -4.189f), V(-3.55f + s * 3.29f, 2.426f, -4.189f), .198f, .092f, wet);
            }

            B(-3.55f, 3.708f, -.639f, .133f, .097f, 7.197f, cast);
            // Continuous fascia conceals joists, with anchored steps meeting the trail.
            B(.955f, -.123f, -3.705f, 4.205f, .251f, .095f, wet);
            for (int i = 0; i < 3; i++)
            {
                float x = 1.02f + i * .841f;
                Beam(V(x, -.102f, -3.688f), V(x, -.398f, -4.463f), .154f, .082f, dark);
                B(x, -.298f, -3.771f, .096f, .316f, .105f, wet);
            }

            for (int j = 0; j < 2; j++)
            {
                float y = -.131f - .132f * j, z = -3.924f - .355f * j;
                B(1.859f, y - .069f, z - .115f, 2.033f, .137f, .062f, wet);
                foreach (int s in Both)
                {
                    B(1.859f, y - .027f, z + .088f * s, 2.139f, .055f, .172f, seasoned);
                    foreach (float x in new[]
                    {
                        1.02f,
                        1.861f,
                        2.702f
                    }

                    )
                        Y(x, z + .088f * s, y - .003f, y + .002f, .0087f, cast, 7);
                }

                B(1.859f, y + .001f, z - .14f, 2.063f, .004f, .038f, cast);
            }

            for (int i = 0; i < 3; i++)
            {
                float z = -3.489f + i * 1.813f;
                B(2.935f, .518f, z, .132f, 1.04f, .139f, wet);
                B(2.935f, 1.054f, z, .161f, .048f, .165f, seasoned);
                foreach (float h in new[]
                {
                    .149f,
                    .941f
                }

                )
                    Rod(V(2.99f, h, z), V(3.022f, h, z), .017f, rust, 7);
            }
        }

        public static void Lookout()
        {
            Materials(6);
            Group("06 · Lookout / cedar-shingled cabin");
            Material[] siding =
            {
                M("604E3E", "wood", .68f),
                M("665340", "wood", .68f),
                M("675646", "wood", .69f),
                M("625142", "wood", .68f)
            };
            Material[] boards =
            {
                M("6B4F38", "wood", .75f),
                M("604732", "wood", .76f),
                M("654B37", "wood", .76f)
            };
            Material roof = M("383735", "roof", .72f);
            // Cabin wraps around the west wall. Side window facing the camera opens onto an oil lamp.
            B(-3.59f, -.086f, -.67f, 5, .174f, 5.74f, dark);
            B(-6.03f, 1.32f, -.67f, .14f, 2.64f, 5.74f, wood);
            B(-3.58f, 1.32f, -3.53f, 4.98f, 2.64f, .14f, dark);
            // A real storm sash overlooking the valley. CraftOutpost mirrors the cut in the siding.
            B(-5.441f, 1.32f, 2.15f, 1.258f, 2.64f, .14f, dark);
            B(-1.416f, 1.32f, 2.15f, .652f, 2.64f, .14f, dark);
            B(-3.277f, .42f, 2.15f, 3.07f, .84f, .14f, dark);
            B(-3.277f, 2.425f, 2.15f, 3.07f, .43f, .14f, dark);
            B(-3.277f, 1.524f, 2.163f, 3.07f, 1.38f, .009f, pane);
            foreach(float y in new[]{.84f, 1.763f, 2.21f})
                B(-3.277f, y, 2.15f, 3.266f, .079f, .284f, green);
            for (int j = 0; j <= 4; j++)
                B(-4.812f + .7675f * j, 1.525f, 2.15f, .071f, 1.426f, .269f, green);
            B(-3.277f, .794f, 2.144f, 3.337f, .061f, .342f, cedar);
            B(-1.222f, 1.3f, -2.8405f, .19f, 2.6f, 1.409f, dark);
            B(-1.222f, 1.3f, -.1155f, .19f, 2.6f, 2.001f, dark);
            B(-1.222f, 2.37f, -1.626f, .19f, .46f, 1.021f, dark);
            B(-1.222f, .436f, 1.49f, .19f, .872f, 1.34f, dark);
            B(-1.222f, 2.41f, 1.49f, .19f, .477f, 1.34f, dark);
            for (int j = 0; j < 16; j++)
            {
                float y = .08f + j * .164f;
                for (int i = 0; i < 25; i++)
                {
                    float z = 2.107f - i * .227f - (j % 2) * .106f;
                    if (z > .695f && z < 2.188f && y > .755f && y < 2.243f)
                        continue;
                    var shake = Pick(siding);
                    if (y < 2.132f && Mathf.Abs(z + 1.626f) < .583f)
                        continue;
                    Box(V(-1.121f, y, z), V(.031f, .18f, .226f), shake, V(0, 0, 6.5f));
                }
            }

            B(-1.192f, 1.477f, 2.093f, .246f, 1.414f, .078f, redwood);
            B(-1.182f, 1.477f, .824f, .239f, 1.414f, .077f, redwood);
            B(-1.068f, 1.491f, 1.455f, .009f, 1.26f, 1.255f, pane);
            foreach (float z in new[]
            {
                .81f,
                1.434f,
                2.065f
            }

            )
                B(-1.04f, 1.525f, z, .139f, .83f * 1.68f, .069f, green);
            foreach (float y in new[]
            {
                .845f,
                1.49f,
                2.159f
            }

            )
                B(-1.04f, y, 1.448f, .141f, .063f, 1.349f, green);
            B(-.983f, .777f, 1.45f, .29f, .079f, 1.51f, wet);
            B(-1.18f, .826f, 1.45f, .48f, .044f, 1.32f, wood);
            // Rotated drips on the weather face of glass.
            Push(V(-1.055f, 0, 0), V(0, -90, 0));
            WetPane(.86f, 1.986f, .916f, 2.089f, -.004f, 180);
            Pop();
            // Narrow shelf and an oil lamp just below the sash.
            B(-1.468f, 1.059f, 1.762f, .789f, .051f, .496f, wood);
            Push(V(-1.177f, 1.085f, 1.963f));
            Y(0, 0, 0, .018f, .089f, cast, 26);
            Ring(0, 0, .018f, .048f, .089f, .073f, brass);
            Y(0, 0, .048f, .062f, .073f, cast, 24);
            Ring(0, 0, .062f, .076f, .073f, .048f, brass);
            O(0, .155f, 0, .115f, .18f, .115f, Glow("FFAD55", 844));
            var amber = Glass("F5C487", .31f);
            Ring(0, 0, .068f, .127f, .051f, .081f, amber);
            Ring(0, 0, .127f, .251f, .081f, .051f, amber);
            Y(0, 0, .246f, .263f, .079f, cast, 22);
            Ring(0, 0, .263f, .288f, .079f, .043f, brass);
            Y(0, 0, .288f, .316f, .043f, cast, 16);
            Ring(0, 0, .316f, .335f, .056f, .022f, cast, 20);
            for (int j = 0; j < 6; j++)
            {
                float a = j * tau / 6;
                var mid = V(.084f * C(a), .127f, .084f * S(a));
                Rod(V(.061f * C(a), .058f, .061f * S(a)), mid, .0037f, brass, 5);
                Rod(mid, V(.068f * C(a), .25f, .068f * S(a)), .0037f, cast, 5);
            }

            Pop();
            Lamp(V(-1.39f, 1.369f, 1.73f), "FFAE61", 876, 3.4f);
            for (int k = -1; k <= 1; k += 2)
            {
                float x = k == 1 ? -1.058f : -5.967f;
                B(x, 1.27f, 2.196f, .191f, 2.7f, .184f, wet);
                B(x, 1.26f, -3.53f, .194f, 2.68f, .182f, wet);
                for (int i = 0; i < 27; i++)
                {
                    float off = (i + .5f) * .12f;
                    Box(V(-3.55f + k * off, 3.675f - off * .375f, -.639f), V(.133f, .139f, 7.07f), roof, V(0, 0, -20.55f * k));
                }

                for (int j = 0; j < 10; j++)
                    Beam(V(-3.55f, 3.56f, 2.78f - j * .746f), V(-3.55f + k * 3.279f, 2.33f, 2.78f - j * .746f), .192f, .125f, Pick(siding));
                Beam(V(-3.55f, 3.65f, 2.909f), V(-3.55f + k * 3.35f, 2.398f, 2.909f), .28f, .112f, wet);
            }

            B(-.314f, 2.42f, -.65f, .124f, .263f, 7.17f, wet);
            Beam(V(-1.02f, 1.979f, 2.194f), V(-.481f, 2.43f, 2.196f), .105f, .112f, dark);
            Drips(-1.11f, -.259f, 2.624f, 2.891f, 26, -.374f);
            Drips(-.326f, -.28f, 2.297f, 2.2f, 6);
            for (int i = 0; i < 6; i++)
                Crawl(-.958f, .43f + .324f * i, 2.174f, .002f, .126f, .073f, 7);
            Group("06 · Overlook / weathered timber balustrade");
            var rail = RailGrain();
            for (int i = 0; i < 35; i++)
                B(.948f, -.052f, -3.638f + i * .162f, 4.15f, .105f, .159f, Pick(boards));
            for (int j = 0; j <= 4; j++)
            {
                float x = -1.025f + j * .989f;
                B(x, -1.26f, 1.92f, .162f, 4.53f, .164f, wet);
                B(x, -.182f, -.85f, .126f, .197f, 5.67f, dark);
                B(x, 1.018f, 1.926f, .186f, .098f, .186f, wet);
                if (j == 4)
                    continue;
                for (int i = 0; i < 5; i++)
                    B(x + (i + 1) * .1646f, .533f, 1.94f, .063f, .805f, .053f, Pick(boards));
                foreach (float y in new[]
                {
                    .15f,
                    .939f
                }

                )
                    B(x + .494f, y, 1.93f, .987f, .086f, .112f, wet);
                B(x + .494f, 1.004f, 1.93f, .989f, .052f, .185f, wet);
                float offset = j * .191f;
                Panel(V(x, 1.0305f, 1.8378f), V(x + .989f, 1.0305f, 1.8378f), V(x + .989f, 1.0305f, 2.022f), V(x, 1.0305f, 2.022f), rail, offset, .02f, .406f, .96f);
                Panel(V(x, .978f, 1.8369f), V(x + .989f, .978f, 1.8369f), V(x + .989f, 1.03f, 1.8369f), V(x, 1.03f, 1.8369f), rail, .565f - offset, .328f, .427f, .263f);
                foreach (float y in new[]
                {
                    .17f,
                    .94f
                }

                )
                    Rod(V(x, y, 1.826f), V(x, y, 1.86f), .017f, rust, 8);
                for (int i = 0; i < 3; i++)
                    Crawl(x + R(.124f, .874f), 1.0314f, 1.926f, .055f, .002f, .051f, 4);
            }

            foreach (float y in new[]
            {
                .15f,
                .94f
            }

            )
                B(2.939f, y, -.81f, .141f, .106f, 5.52f, wet);
            for (int i = 0; i < 33; i++)
                B(2.939f, .53f, -3.41f + i * .165f, .064f, .87f, .065f, Pick(boards));
            FallenLeaves(.79f, 1.41f, 3.88f, .87f, 51, .014f);
            PorchDetail();
            LookoutEntry(siding);
            WoodlandEdges(5);
            new LandmarkRooms().Lookout();
        }

        static void Anglepoise(float x, float y, float z)
        {
            Push(V(x, y, z));
            Material shade = Glow("FFA43A", 152);
            Y(0, 0, 0, .013f, .122f, cast, 32);
            Ring(0, 0, .013f, .028f, .122f, .111f, brass);
            Y(0, 0, .028f, .036f, .11f, brass, 32);
            Ring(0, 0, .036f, .066f, .111f, .035f, brass);
            Y(0, 0, .065f, .26f, .023f, brass);
            foreach (float h in new[]
            {
                .071f,
                .087f,
                .209f,
                .221f,
                .264f,
                .289f
            }

            )
                Y(0, 0, h, h + .009f, .036f, brass, 16);
            Y(0, 0, .257f, .323f, .039f, cast);
            Ring(0, 0, .317f, .396f, .206f, .153f, shade);
            Ring(0, 0, .396f, .451f, .153f, .058f, Glow("FFAB4E", 102));
            Ring(0, 0, .307f, .317f, .206f, .206f, brass);
            Ring(0, 0, .451f, .468f, .069f, .038f, cast);
            Y(0, 0, .468f, .478f, .043f, brass);
            O(0, .48f, 0, .022f, .028f, .022f, brass);
            O(0, .331f, 0, .078f, .085f, .078f, Glow("FFF3C3", 610));
            for (int i = 0; i < 10; i++)
            {
                float t = tau * i / 10;
                Vector3 top = V(.059f * C(t), .453f, .059f * S(t)), mid = V(.154f * C(t), .397f, .154f * S(t)), bottom = V(.207f * C(t), .314f, .207f * S(t));
                Rod(top, mid, .0029f, brass, 5);
                Rod(mid, bottom, .0029f, brass, 5);
            }

            Lamp(V(0, .292f, -.035f), "FFAE57", 138, 2.74f);
            Pop();
        }

        static void Handset(float x, float y, float z)
        {
            Push(V(x, y, z), V(0, 19, 0));
            B(0, .079f, 0, .076f, .155f, .049f, black);
            B(0, .079f, -.024f, .068f, .138f, .009f, cast);
            B(0, .115f, -.028f, .058f, .031f, .004f, black);
            B(0, .116f, -.031f, .048f, .019f, .004f, M("57624A", "paint", .74f));
            B(0, .015f, 0, .079f, .03f, .054f, black);
            for (int j = 0; j < 9; j++)
                B(0, .032f + j * .005f, -.029f, .05f, .003f, .006f, black);
            B(0, .047f, -.032f, .005f, .05f, .002f, cast);
            for (int j = 0; j < 3; j++)
                B((j - 1) * .019f, .087f, -.031f, .016f, .009f, .007f, black);
            Y(-.023f, 0, .145f, .183f, .009f, cast);
            Y(-.023f, 0, .183f, .311f, .005f, black);
            Y(.021f, 0, .15f, .171f, .012f, cast);
            O(.019f, .144f, -.029f, .009f, .009f, .009f, Glow("FF2605", 2980));
            Lamp(V(.02f, .143f, -.042f), "EF2306", .17f, .13f);
            Pop();
        }

        static void RangerDesk()
        {
            Material top = M("715138", "wood", .62f), paint = M("3E433D", "metal", .41f, .17f);
            B(.48f, .775f, -.588f, 2.192f, .076f, .961f, top);
            B(.48f, .779f, -1.071f, 2.196f, .057f, .017f, dark);
            B(.48f, .736f, -.588f, 2.14f, .016f, .935f, cast);
            for (int k = 0; k < 2; k++)
            {
                float x = k == 0 ? -.327f : 1.296f;
                B(x, .37f, -.577f, .499f, .739f, .86f, paint);
                for (int j = 0; j < 3; j++)
                {
                    float y = .185f + j * .216f;
                    B(x, y, -1.012f, .463f, .202f, .026f, paint);
                    foreach (int sign in Both)
                        B(x + sign * .073f, y + .041f, -1.044f, .016f, .017f, .047f, steel);
                    Rod(V(x - .076f, y + .041f, -1.064f), V(x + .076f, y + .041f, -1.064f), .009f, steel);
                    B(x, y - .029f, -1.034f, .107f, .036f, .009f, brass);
                    B(x, y - .029f, -1.04f, .091f, .024f, .005f, paper);
                }
            }

            // Sheet registration is shared with the project topographic map material.
            B(.27f, .818f, -.68f, .853f, .009f, .577f, paper);
            for (int i = 0; i < 5; i++)
                B(-.142f + i * .209f, .821f, -.68f, .004f, .003f, .571f, ivory);
            // Stacked correspondence, clips and a half used tape dispenser.
            B(-.365f, .824f, -.333f, .36f, .022f, .284f, cast);
            foreach (int sign in Both)
                B(-.365f + sign * .178f, .872f, -.334f, .012f, .118f, .281f, cast);
            for (int i = 0; i < 9; i++)
                Box(V(-.365f, .838f + i * .006f, -.334f), V(.316f, .0057f, .22f), i % 3 == 1 ? ivory : paper, V(0, R(-4, 5), 0));
            for (int i = 0; i < 6; i++)
                B(-.378f, .8898f, -.374f + i * .015f, .189f, .001f, .002f, cast);
            B(-.073f, .829f, -.275f, .163f, .031f, .083f, cast);
            Rod(V(-.103f, .863f, -.299f), V(-.103f, .863f, -.249f), .033f, ivory, 18);
            Rod(V(-.103f, .863f, -.304f), V(-.103f, .863f, -.244f), .012f, dark, 16);
            B(-.003f, .85f, -.276f, .014f, .044f, .077f, cast);
            B(-.003f, .875f, -.276f, .009f, .01f, .072f, steel);
            // The radio and pencil remain where they were left.
            Handset(.681f, .813f, -.274f);
            Rod(V(.417f, .831f, -.694f), V(.58f, .831f, -.784f), .0051f, gold, 6);
            Rod(V(.577f, .831f, -.782f), V(.592f, .831f, -.791f), .0055f, brass, 9);
            Rod(V(.592f, .831f, -.791f), V(.606f, .831f, -.799f), .0054f, rust, 10);
            Rod(V(.417f, .831f, -.694f), V(.402f, .831f, -.685f), .0038f, cedar, 7);
            Rod(V(.402f, .831f, -.685f), V(.396f, .831f, -.682f), .0015f, black, 6);
            // Speckled enamel camp mug.
            Push(V(.803f, .813f, -.52f));
            Ring(0, 0, .006f, .125f, .055f, .062f, ivory);
            Y(0, 0, .001f, .007f, .056f, cast, 24);
            Y(0, 0, .117f, .119f, .061f, dark, 24);
            Ring(0, 0, .119f, .126f, .063f, .063f, black);
            for (int i = 0; i < 13; i++)
            {
                float a = (i / 13f - .5f) * Mathf.PI, b = ((i + 1) / 13f - .5f) * Mathf.PI;
                Rod(V(.055f + .046f * C(a), .07f + .041f * S(a), 0), V(.055f + .046f * C(b), .07f + .041f * S(b), 0), .0078f, ivory, 8);
            }

            for (int i = 0; i < 61; i++)
            {
                float a = R(0, tau), h = R(.014f, .117f), radius = .055f + .057f * h;
                O(radius * C(a), h, radius * S(a), .002f, .003f, .003f, cast);
            }

            Pop();
            Anglepoise(.982f, .813f, -.304f);
            Y(1.174f, -.522f, .813f, .965f, .062f, brass, 16);
            Y(1.174f, -.522f, .965f, .967f, .059f, black);
            for (int i = 0; i < 11; i++)
            {
                float a = tau * i / 11;
                Rod(V(1.174f + .031f * C(a), .941f, -.522f + .03f * S(a)), V(1.174f + .083f * C(a), R(1.016f, 1.102f), -.522f + .076f * S(a)), .0059f, i % 2 == 0 ? black : gold, 6);
            }

            Push(V(1.03f, .813f, -.838f), V(0, -7, 0));
            B(0, .017f, 0, .272f, .03f, .187f, paper);
            foreach (float y in new[]
            {
                .002f,
                .034f
            }

            )
                B(0, y, 0, .289f, .006f, .196f, dark);
            B(-.142f, .018f, 0, .012f, .032f, .196f, redwood);
            B(.087f, .038f, 0, .016f, .004f, .2f, black);
            Pop();
            // Tubular framed visitor's chair.
            Push(V(-.125f, 0, -1.504f), V(0, 190, 0));
            B(0, .461f, 0, .476f, .076f, .423f, black);
            B(0, .852f, .223f, .461f, .367f, .057f, paint);
            foreach (int s in Both)
            {
                Y(.244f * s, .216f, .002f, .1f + .944f, .014f, steel);
                Y(.244f * s, -.182f, .001f, .416f, .014f, steel);
                Rod(V(.244f * s, .42f, .224f), V(.244f * s, .42f, -.182f), .017f, steel);
            }

            Rod(V(-.243f, 1.045f, .216f), V(.243f, 1.045f, .216f), .015f, steel, 14);
            Pop();
        }

        static void OfficeShelves()
        {
            Material[] covers =
            {
                M("323E40", "paint"),
                green,
                black,
                dark,
                M("5C675D", "paint"),
                M("95927F", "paint")
            };
            Push(V(-2.012f, .017f, -1.921f), V(0, -90, 0));
            foreach (int side in Both)
                B(.318f * side, 1.13f, 0, .039f, 2.25f, .354f, wood);
            B(0, 1.13f, .16f, .64f, 2.25f, .027f, dark);
            for (int i = 0; i < 6; i++)
            {
                float y = .066f + .393f * i;
                B(0, y, 0, .649f, .033f, .37f, wood);
                if (i < 2)
                {
                    B(0, y + .17f, -.011f, .56f, .301f, .34f, i == 1 ? cast : green);
                    B(0, y + .303f, -.011f, .577f, .045f, .356f, i == 1 ? steel : dark);
                    B(0, y + .174f, -.188f, .126f, .044f, .024f, steel);
                    foreach (int l in Both)
                        B(l * .17f, y + .262f, -.2f, .04f, .087f, .019f, brass);
                }
                else if (i == 3 || i == 4)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        float x = -.25f + j * .071f, h = R(.259f, .335f);
                        B(x, y + .016f + h / 2, -.016f, .067f, h, .323f, Pick(covers));
                        B(x, y + h - .056f, -.18f, .049f, .081f, .003f, paper);
                        for (int k = 0; k < 3; k++)
                            B(x, y + h - .036f - .009f * k, -.182f, .033f, .002f, .002f, dark);
                        Rod(V(x, y + .066f, -.179f), V(x, y + .066f, -.183f), .014f, steel, 9);
                        Rod(V(x, y + .066f, -.179f), V(x, y + .066f, -.185f), .009f, black, 9);
                    }
                }
                else if (i == 2)
                    for (int j = 0; j < 6; j++)
                    {
                        Box(V(-.079f, y + .041f + j * .044f, -.021f), V(.365f, .042f, .308f), Pick(covers), V(0, R(-4, 4), 0));
                    }
            }

            Ring(.042f, -.011f, 2.052f, 2.287f, .106f, .152f, redwood);
            for (int j = 0; j < 9; j++)
            {
                float a = j * tau / 9;
                Vector3 p = V(.042f, 2.188f, 0), t = V(.044f + .23f * C(a), 2.5f + .11f * C(a), .21f * S(a));
                Rod(p, t, .0053f, leaf, 5);
                Ball(t, V(.108f, .27f, .018f), j % 2 == 0 ? moss : leaf, V(36, a * 57, 24));
            }

            Pop();
        }

        // A contact mark in the mist, modeled in metres. The pads are separate from the
        // heel and thumb, with less pressure at the joints and faint trails running down.
        static float Contact(float u, float v)
        {
            float x = (u - .17f * v) * .988f, y = (v + .17f * u) * .988f;
            float Pad(float cx, float cy, float rx, float ry)
            {
                float sx = (x - cx) / rx, sy = (y - cy) / ry;
                return Ease((1.04f - sx * sx - sy * sy) * 2.5f);
            }

            float Press(float ax, float ay, float bx, float by, float r, float drift)
            {
                float dx = bx - ax, dy = by - ay;
                float t = T(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy));
                float sx = (x - ax - t * dx - drift * S(Mathf.PI * t)) / r;
                float sy = (y - ay - t * dy) / r;
                float width = .82f + .14f * C(12.45f * t) + .17f * (1 - t);
                float pressure = 1 - .31f * Ease(1 - Mathf.Abs(t - .43f) * 23) - .2f * Ease(1 - Mathf.Abs(t - .8f) * 28);
                return Ease((width * width - sx * sx - sy * sy) * 2.62f) * pressure;
            }

            float hit = Pad(-.029f, -.016f, .044f, .052f);
            hit = Mathf.Max(hit, Pad(.029f, -.023f, .032f, .053f) * .83f);
            hit = Mathf.Max(hit, Pad(.002f, .037f, .072f, .036f));
            hit = Mathf.Max(hit, Pad(.004f, -.054f, .043f, .025f) * .79f);
            hit = Mathf.Max(hit, Press(-.052f, .001f, -.136f, .091f, .0165f, -.009f)); // thumb
            hit = Mathf.Max(hit, Press(-.049f, .059f, -.081f, .211f, .0126f, -.006f));
            hit = Mathf.Max(hit, Press(-.013f, .066f, -.008f, .236f, .0134f, -.0034f));
            hit = Mathf.Max(hit, Press(.021f, .056f, .058f, .203f, .0119f, .0041f));
            hit = Mathf.Max(hit, Press(.051f, .045f, .109f, .155f, .0108f, .0032f));
            return T(hit);
        }

        // Droplets are baked into the same transmissive pane. Coordinates come from a
        // spatial hash, independent of the scene RNG and the prop placement sequence.
        static void WindowRunoff(Color32[] pixels, int width, int height)
        {
            float At(int i, int lane)
            {
                unchecked
                {
                    uint a = (uint)i * 0x9e3779b9u + (uint)lane * 0x85ebca6bu + 0x165667b1u;
                    a ^= a >> 15;
                    a *= 0xd168aaadu;
                    a ^= a >> 13;
                    a *= 0xaf723597u;
                    a ^= a >> 16;
                    return (a & 65535) / 65535f;
                }
            }

            Color gleam = new Color32(218, 234, 231, 218), shade = new Color32(52, 75, 78, 131);
            void Blend(int x, int y, Color color, float amount)
            {
                if (x < 0 || x >= width || y < 0 || y >= height)
                    return;
                int p = x + y * width;
                pixels[p] = Color.Lerp(pixels[p], color, T(amount));
            }

            for (int k = 0; k < 2176; k++)
            {
                float x = At(k, 0) * width, y = At(k, 1) * height;
                float size = At(k, 2), radius = .64f + 1.84f * size * size * size;
                float length = At(k, 3);
                int drop = (int)(length * length * radius * 5);
                if (size > .71f && length > .734f)
                    drop += (int)(At(k, 4) * 83);
                float phase = At(k, 5) * tau;
                for (int n = 2; n < drop; n++)
                {
                    float t = n / (float)drop;
                    float path = x + .74f * (S(phase + n * .117f) - S(phase)) + .48f * S(t * 12) * t;
                    float fade = (1 - t * t) * (.19f + .29f * size) * (.78f + .22f * S(phase + n * .39f));
                    int cx = Mathf.RoundToInt(path), cy = (int)y + n;
                    Blend(cx, cy, shade, fade);
                    Blend(cx + 1, cy, gleam, fade * .47f);
                    if (radius > 1.7f)
                        Blend(cx - 1, cy, shade, fade * .35f);
                }

                for (int j = -4; j <= 5; j++)
                    for (int i = -3; i <= 3; i++)
                    {
                        int cx = (int)x + i, cy = (int)y + j;
                        float u = (cx + .5f - x) / radius, v = (cy + .5f - y) / (radius * (1.11f + .49f * length));
                        float r = u * u + v * v;
                        if (r > 1.12f)
                            continue;
                        float edge = Ease((1.12f - r) * 3.8f);
                        float glint = Ease(1.29f - 3.7f * ((u + .28f) * (u + .28f) + (v + .42f) * (v + .42f)));
                        Blend(cx, cy, shade, edge * (.46f + .21f * v));
                        Blend(cx, cy, gleam, edge * (.083f + .811f * glint));
                    }
            }
        }

        static void Condensation()
        {
            const int w = 1024, h = 512;
            var data = new Color32[w * h];
            Color light = new Color32(181, 201, 200, 255), shadow = new Color32(39, 55, 58, 255);
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = -.443f + 2.746f * (i + .5f) / w, y = .977f + 1.342f * (j + .5f) / h;
                    float u = x - 1.397f, v = y - 1.897f;
                    float blotch = Noise(x * 3.4f, y * 3.4f), bead = Noise(x * 106, y * 95);
                    float drop = Noise(x * 67 + .087f * S(y * 34 + x * 58), y * 5.8f);
                    float wet = Ease((drop - .67f) * 6.4f);
                    float dist = Ease(1 - 1.82f * (u * u * 2.8f + (v - .066f) * (v - .066f) * 1.7f));
                    float mist = Ease(1 - 4.81f * (u * u + (v - .056f) * (v - .056f)));
                    float cloud = .012f + .077f * blotch + .127f * dist + .057f * bead + .097f * wet + .108f * mist;
                    float mark = 0;
                    if (Mathf.Abs(u) < .23f && v > -.35f && v < .289f)
                    {
                        float ox = (bead - .5f) * .009f, oy = (drop - .5f) * .007f;
                        mark = Contact(u + ox, v + oy) * (.452f + .319f * bead + .229f * drop);
                        if (v < -.045f)
                        {
                            for (int k = 0; k < 4; k++)
                            {
                                float r = u - .021f * (k - 1.69f) + .0017f * S(58 * v + k) + .0021f * S(26 * v + 3.1f * k);
                                float tail = .112f + .143f * (1 + S(k * 4.86f)) * .5f;
                                float stain = Ease(1 - Mathf.Abs(r) * 169f) * Ease(1 + (v + .058f) / tail);
                                mark = Mathf.Max(mark, stain * .74f);
                            }
                        }
                    }

                    float beadEdge = Ease((bead - .733f) * 9.8f);
                    Color ink = Color.Lerp(light, shadow, T(mark * 1.39f + .43f * wet));
                    ink.a = T(Mathf.Lerp(cloud, .757f, mark) + .259f * beadEdge);
                    data[j * w + i] = ink;
                }

            WindowRunoff(data, w, h);
            var material = M("E4EFF0", "glass", .27f, .76f);
            SurfaceMap(material, "North station - condensation and pressure trace", w, h, data);
            Panel(V(-.443f, .977f, -.059f), V(2.303f, .977f, -.059f), V(2.303f, 2.319f, -.059f), V(-.443f, 2.319f, -.059f), material, 0, 0, 1, 1);
            WetPane(-.437f, 2.303f, 1.009f, 2.295f, -.064f, 1148);
        }

        static void RangerWindow()
        {
            B(.935f, 1.642f, -.048f, 2.842f, 1.418f, .009f, M("73959F", "glass", .09f, .112f));
            foreach (float y in new[]
            {
                .92f,
                2.372f
            }

            )
            {
                B(.925f, y, -.06f, 2.982f, .118f, .144f, wood);
                B(.925f, y - .011f, -.135f, 2.965f, .046f, .028f, cedar);
            }

            B(.932f, .866f, -.105f, 3.032f, .056f, .28f, wood);
            foreach (float x in new[]
            {
                -.505f,
                2.342f
            }

            )
            {
                B(x, 1.622f, -.074f, .101f, 1.49f, .108f, dark);
                B(x - .023f, 1.646f, -.139f, .037f, 1.47f, .042f, wood);
            }

            Condensation();
        }

        static void Keybox()
        {
            B(-.698f, 1.849f, -.135f, .286f, .089f, .05f, dark);
            for (int i = 0; i < 4; i++)
            {
                float x = -.793f + i * .062f;
                Rod(V(x, 1.839f, -.147f), V(x, 1.839f, -.19f), .006f, brass);
                if (i == 2)
                    continue;
                Y(x, -.19f, 1.747f, 1.837f, .0048f, brass);
                B(x + .009f, 1.755f, -.195f, .015f, .009f, .011f, brass);
                O(x, 1.817f, -.19f, .027f, .033f, .01f, brass);
                B(x + .011f, 1.8f, -.19f, .023f, .035f, .008f, ivory);
            }

            B(-.698f, 1.483f, -.132f, .237f, .338f, .017f, wood);
            B(-.698f, 1.48f, -.143f, .209f, .296f, .006f, paper);
            B(-.698f, 1.628f, -.15f, .112f, .029f, .012f, steel);
            for (int i = 0; i < 14; i++)
                B(-.698f, 1.576f - i * .017f, -.147f, .186f, .0011f, .001f, dark);
            for (int i = 0; i < 4; i++)
                B(-.789f + i * .06f, 1.464f, -.147f, .0011f, .225f, .001f, dark);
        }

        public static void Ranger()
        {
            Materials(10);
            Group("10 · Ranger station / pine paneling and open door");
            Material[] boards =
            {
                wood,
                redwood,
                dark,
                M("795538", "wood", .39f)
            };
            for (int i = 0; i < 31; i++)
                B(.188f, 0, -.077f - i * .151f, 4.9f, .036f, .148f, Pick(boards));
            B(.18f, 2.64f, -2.31f, 5.43f, .122f, 5.66f, dark);
            B(.18f, 2.711f, -2.31f, 5.49f, .071f, 5.74f, M("394039", "roof", .64f));
            B(.18f, 2.69f, .46f, 5.47f, .239f, .092f, redwood);
            B(.18f, 1.27f, -4.646f, 4.88f, 2.59f, .156f, dark);
            foreach (float x in new[]
            {
                -2.281f,
                2.6f
            }

            )
            {
                for (int j = 0; j < 23; j++)
                    B(x, 1.302f, -.098f - j * .202f, .162f, 2.65f, .2f, Pick(boards));
                for (int j = 0; j < 5; j++)
                    B(x, 2.384f, -.384f - j * .934f, .233f, .39f, .221f, wood);
            }

            for (int j = 0; j < 6; j++)
                B(.166f, 2.493f, .322f - j * .984f, 5.3f, .182f, .143f, wood);
            for (int j = 0; j < 33; j++)
            {
                float x = -2.23f + j * .15f;
                if (x > -.49f && x < 2.35f)
                {
                    B(x, .451f, 0, .148f, .92f, .136f, Pick(boards));
                    B(x, 2.489f, 0, .148f, .267f, .136f, Pick(boards));
                }
                else if (x > -1.91f && x < -.78f)
                {
                    B(x, 2.412f, 0, .148f, .444f, .136f, Pick(boards));
                }
                else
                    B(x, 1.299f, 0, .149f, 2.59f, .14f, Pick(boards));
            }

            B(-1.33f, 2.181f, -.029f, 1.243f, .106f, .218f, dark);
            B(-1.33f, .033f, -.05f, 1.185f, .044f, .294f, steel);
            foreach (float x in new[] { -1.844f, -.816f })
                B(x, 1.068f, -.021f, .093f, 2.156f, .228f, dark);
            AccessBuilder.Door("Ranger Office", V(-1.33f, .055f, .016f), .935f, 2.073f, 180, false, 2, true);
            Group("10 · Condensation and key rack");
            RangerWindow();
            Keybox();
            Lamp(V(-.873f, 1.27f, -.783f), "FFD196", 111, 2.17f);
            Group("10 · Field office / records and hand tools");
            RangerDesk();
            OfficeShelves();
            Lamp(V(-1.404f, 2.052f, -1.976f), "FFD3A7", 425, 4.2f);
            WoodlandEdges(9);
            new LandmarkRooms().Ranger();
        }
    }
}
