using UnityEngine;
using static Alder.Kit;

namespace Alder
{
    // Finishing pass for the 14 by 10 metre side-street shells in Landscape.
    // Frames use local -Z as the street side. No global RNG is touched here.
    public static class Neighborhood
    {
        static int Index(int block, int side, int row) => (block + 3) * 7 + (side < 0 ? 1 : 5) + row * 5;
        public static int Entry(int block, int side, int row) => (Index(block, side, row) % 3) - 1;
        static void B(float x, float y, float z, float w, float h, float d, Material m) => Box(V(x, y, z), V(w, h, d), m);
        public static void Finish(int block, int side, int row)
        {
            int n = Index(block, side, row);
            int bay = Entry(block, side, row);
            int drive = bay == 0 ? (n % 2 == 0 ? 1 : -1) : -bay;
            float road = row == 0 ? 8.5f : 11.5f;
            float door = bay * 2.45f;
            Material fascia = M("dedacd", "paint"), slate = M("56575a", "roof"), zinc = M("798482", "metal", .54f, .65f);
            Material tin = M("3e4745", "metal", .5f, .48f), jamb = M("232d36", "plain"), brick = M("925841", "brick");
            Material ash = M("8e785c", "wood", .3f), cement = M("bfb8a2", "concrete", .29f), gravel = M("887767", "gravel", .51f);
            Material accent = n % 4 == 0 ? M("913e2e", "paint", .39f) : n % 4 == 1 ? M("286053", "metal", .49f, .33f) : n % 4 == 2 ? tin : ash;
            Material board = n % 5 == 0 ? M("9eaaa9", "wood") : n % 5 == 1 ? M("c8bd96", "wood") : n % 5 == 2 ? M("a3aca7", "wood") : M(row == 0 ? "b2a891" : "99a398", "wood");
            Material garden = M("c3d3b4", "fern", .39f), spring = M("e6d583", "fern", .39f);
            Material warm = Glow("ffcd86", 890);
            // Tapered clapboard courses. Each lap is two quads so side light catches its reveal.
            void Courses(float span, float inset, bool gable)
            {
                int ct = gable ? 32 : 20;
                for (int j = 0; j < ct; j++)
                {
                    float a = .38f + j * .182f, b = Mathf.Min(a + .182f, 6.11f);
                    float w = j < 20 ? span : Mathf.Max(.02f, (6.112f - a) / .422f);
                    float w2 = j < 19 ? span : Mathf.Max(.02f, (6.112f - b) / .422f);
                    if (!gable)
                        w2 = span;
                    float u = -inset - .038f, v = -inset - .009f;
                    Quad(V(w, a, u), V(-w, a, u), V(-w2, b, v), V(w2, b, v), board);
                    Quad(V(-w, a, u), V(w, a, u), V(w, a, v), V(-w, a, v), ash);
                }
            }

            // Exterior trim stands proud of the boards and the existing front glass.
            void Window(float x, float z, float y, bool lit, bool shutter)
            {
                B(x, y, z - .058f, 1.45f, 1.488f, .092f, fascia);
                B(x, y, z - .123f, 1.293f, 1.322f, .062f, lit ? warm : jamb);
                B(x, y, z - .161f, .046f, 1.332f, .034f, fascia);
                B(x, y + .13f, z - .161f, 1.318f, .045f, .034f, fascia);
                B(x, y - .736f, z - .11f, 1.614f, .075f, .219f, fascia);
                if (shutter)
                    foreach (int q in new[]
                    {
                        -1,
                        1
                    }

                    )
                    {
                        B(x + .914f * q, y, z - .068f, .316f, 1.421f, .081f, accent);
                        B(x + .914f * q, y + .474f, z - .116f, .304f, .064f, .042f, tin);
                        B(x + .914f * q, y - .474f, z - .116f, .304f, .064f, .042f, tin);
                    }
            }

            B(0, .105f, 0, 14.096f, .558f, 10.096f, cement);
            B(0, 6.112f, 0, 15.068f, .145f, .289f, slate);
            for (int s = -1; s <= 1; s += 2)
            {
                Push(V(0, 0, 0), V(0, s == 1 ? 0 : 180, 0));
                Courses(7, 5, false);
                B(0, 3.85f, -5.255f, 14.98f, .105f, .498f, fascia);
                B(0, 3.894f, -5.382f, 15.082f, .203f, .08f, fascia);
                B(0, 3.794f, -5.452f, 14.981f, .111f, .121f, zinc);
                B(0, 3.849f, -5.514f, 15, .037f, .029f, tin);
                Rod(V(6.833f, 3.784f, -5.449f), V(6.833f, 3.393f, -5.109f), .062f, zinc, 6);
                Rod(V(6.833f, 3.393f, -5.109f), V(6.833f, .197f, -5.109f), .062f, zinc, 6);
                Rod(V(6.833f, .197f, -5.109f), V(6.833f, .093f, -5.453f), .062f, zinc, 6);
                foreach (float y in new[]
                {
                    .672f,
                    2.887f
                }

                )
                    B(6.833f, y, -5.096f, .154f, .052f, .17f, tin);
                foreach (float x in new[]
                {
                    -7f,
                    7f
                }

                )
                    B(x, 2.051f, -5.016f, .159f, 3.789f, .144f, fascia);
                for (int j = -2; j <= 2; j++)
                {
                    float x = 2.45f * j;
                    if (s == 1)
                    {
                        if (j == bay)
                            continue;
                        B(x, 2, -5.154f, .042f, 1.353f, .042f, fascia);
                        B(x, 2.185f, -5.154f, 1.29f, .047f, .042f, fascia);
                        B(x, 1.213f, -5.111f, 1.633f, .084f, .221f, fascia);
                        if ((j + n) % 2 == 0)
                            foreach (int k in new[]
                            {
                                -1,
                                1
                            }

                            )
                                B(x + k * .915f, 2, -5.082f, .268f, 1.533f, .074f, accent);
                    }
                    else if (j != 0 && (j != 1 || n % 2 != 0))
                        Window(x, -5, 1.94f, j > 0 && n % 4 == 2, false);
                }

                Pop();
                Push(V(0, 0, 0), V(0, 90 * s, 0));
                Courses(5, 7, true);
                foreach (int q in new[]
                {
                    -1,
                    1
                }

                )
                {
                    Beam(V(0, 6.102f, -7.49f), V(5.416f * q, 3.915f, -7.49f), .186f, .087f, fascia);
                    Beam(V(0, 5.988f, -7.201f), V(5.329f * q, 3.828f, -7.201f), .098f, .478f, ash);
                    Window(q * 2.25f, -7, 1.925f, n % 6 == 0 && q == 1, n % 3 == 2);
                }

                B(0, 4.944f, -7.045f, .934f, .657f, .056f, fascia);
                B(0, 4.944f, -7.085f, .773f, .53f, .038f, jamb);
                for (int j = 0; j < 5; j++)
                    B(0, 4.718f + j * .106f, -7.128f, .808f, .047f, .077f, ash);
                Pop();
            }

            float flue = (n % 2 == 0 ? -1 : 1) * (3.05f + n % 4 * .752f);
            B(flue, 5.93f, 1.916f, .587f, 2.118f, .781f, brick);
            B(flue, 6.961f, 1.916f, .707f, .143f, .879f, cement);
            Rod(V(flue, 6.99f, 1.916f), V(flue, 7.28f, 1.916f), .174f, tin, 8);
            // Small covered porch. Front stoop meets the walk in 15 cm rises.
            Push(V(door, 0, -5));
            B(0, 1.583f, -.084f, 1.292f, 2.269f, .141f, fascia);
            B(0, 1.554f, -.174f, 1.089f, 2.172f, .105f, accent);
            B(0, 2.119f, -.234f, .832f, .701f, .04f, fascia);
            B(0, 2.119f, -.261f, .725f, .593f, .025f, n % 3 == 0 ? warm : jamb);
            B(0, 2.119f, -.283f, .032f, .6f, .019f, fascia);
            B(0, 2.119f, -.283f, .724f, .035f, .019f, fascia);
            B(0, 1.49f, -.229f, .414f, .086f, .039f, tin);
            Rod(V(.397f, 1.415f, -.227f), V(.397f, 1.415f, -.313f), .049f, zinc, 8);
            B(0, .169f, -.792f, 2.556f, .58f, 1.579f, cement);
            B(0, .456f, -.847f, 2.664f, .054f, 1.62f, ash);
            B(0, .124f, -1.776f, 1.676f, .411f, .394f, cement);
            B(0, .033f, -2.112f, 1.738f, .307f, .379f, cement);
            B(0, .486f, -.597f, .893f, .024f, .49f, tin);
            for (int q = -1; q <= 1; q += 2)
            {
                B(q * 1.103f, 1.746f, -1.338f, .124f, 2.56f, .124f, fascia);
                B(q * 1.103f, .62f, -1.338f, .196f, .275f, .196f, accent);
                B(q * 1.103f, 1.357f, -.74f, .106f, .073f, 1.266f, fascia);
                B(q * 1.103f, 1.001f, -.748f, .059f, .811f, .063f, fascia);
                if (n % 2 == 0 || q == 1)
                {
                    B(q * .806f, .535f, -2.105f, .058f, .88f, .056f, fascia);
                    Beam(V(q * .806f, 1.351f, -1.403f), V(q * .806f, .959f, -2.112f), .072f, .067f, fascia);
                    B(q * .806f, .918f, -1.438f, .065f, .911f, .065f, fascia);
                }
            }

            if (n % 2 == 0)
            {
                foreach (int q in new[]
                {
                    -1,
                    1
                }

                )
                {
                    Box(V(q * .744f, 3.21f, -.878f), V(1.657f, .125f, 1.898f), slate, V(0, 0, -q * 21));
                    Beam(V(0, 3.471f, -1.854f), V(q * 1.528f, 2.918f, -1.854f), .142f, .071f, fascia);
                }

                Tri(V(-1.5f, 2.949f, -1.785f), V(0, 3.46f, -1.785f), V(1.5f, 2.949f, -1.785f), board);
            }
            else
            {
                Box(V(0, 3.131f, -.892f), V(3.128f, .138f, 1.943f), slate, V(-12, 0, 0));
                B(0, 2.935f, -1.847f, 3.174f, .148f, .096f, fascia);
            }

            B(-.824f, 2.087f, -.128f, .175f, .292f, .161f, tin);
            B(-.824f, 2.111f, -.214f, .124f, .193f, .105f, warm);
            Pop();
            // Back entry, paving, parking pad and street-side post.
            B(0, 1.404f, 5.093f, 1.172f, 2.287f, .141f, fascia);
            B(0, 1.37f, 5.178f, .991f, 2.175f, .08f, accent);
            B(0, 1.871f, 5.221f, .597f, .691f, .043f, jamb);
            B(0, .076f, 5.661f, 1.61f, .393f, 1.341f, cement);
            B(0, -.002f, 6.461f, 1.651f, .239f, .312f, cement);
            // Rear service entry. The meter and conduit sit on the unused wall between bays.
            float service = -1.173f;
            B(service, 1.68f, 5.162f, .343f, .531f, .221f, tin);
            Rod(V(service, 1.77f, 5.27f), V(service, 1.77f, 5.38f), .117f, zinc, 8);
            Rod(V(service, 1.449f, 5.15f), V(service, .099f, 5.15f), .033f, zinc, 5);
            if (n % 3 != 0)
            {
                float unit = (n % 2 == 0 ? -1 : 1) * 4.104f;
                B(unit, .017f, 5.617f, 1.187f, .274f, 1.011f, cement);
                B(unit, .589f, 5.615f, 1.039f, .87f, .837f, zinc);
                B(unit, .595f, 6.035f, .914f, .703f, .026f, tin);
                for (int j = 0; j < 8; j++)
                    B(unit, .317f + j * .081f, 6.059f, .916f, .018f, .041f, zinc);
                Rod(V(unit, 1.019f, 5.607f), V(unit, 1.041f, 5.607f), .344f, tin, 12);
                foreach (int q in new[]
                {
                    -1,
                    1
                }

                )
                    Beam(V(unit - .247f, 1.051f, 5.607f - q * .247f), V(unit + .247f, 1.051f, 5.607f + q * .247f), .017f, .023f, zinc);
            }

            float len = road - 7.29f;
            B(door, -.033f, -7.29f - len * .5f, 1.529f, .137f, len + .013f, cement);
            B(4.971f * drive, -.038f, -(road + 5.43f) * .5f, 3.813f, .13f, road - 5.411f, n % 2 == 0 ? gravel : cement);
            for (int s = -1; s <= 1; s += 2)
                B(4.971f * drive + s * 1.071f, .028f, -(road + 5.6f) * .5f, .264f, .009f, road - 5.694f, M("69655d", "asphalt", .384f));
            float mail = drive * 2.474f;
            B(mail, .492f, -road + .431f, .106f, 1.227f, .106f, ash);
            B(mail, 1.097f, -road + .373f, .266f, .248f, .478f, accent);
            B(mail + .143f, 1.227f, -road + .34f, .032f, .171f, .068f, brick);
            // Shallow planting bed against the side without a parking pad.
            float bed = drive * -4.953f;
            B(bed, -.034f, -5.612f, 3.15f, .17f, 1.04f, ash);
            B(bed, .043f, -6.157f, 3.154f, .327f, .076f, board);
            for (int j = 0; j < 11; j++)
            {
                var foot = V(bed - 1.319f + .261f * j, .069f, -5.693f + .13f * Mathf.Sin(j * 2));
                float h = .389f + Mathf.Abs(Mathf.Sin((j + n) * 2.16f)) * .413f;
                for (int k = 0; k < 8; k++)
                {
                    float a = k * 2.4f + j * .61f + n * .42f;
                    var width = V(-Mathf.Sin(a), 0, Mathf.Cos(a)) * (h * .183f);
                    var top = foot + V(Mathf.Cos(a) * .58f, .35f + .39f * Mathf.Abs(Mathf.Sin(a * 3)), Mathf.Sin(a) * .58f) * h;
                    var mid = (foot + top) * .5f + V(0, .281f * h, 0);
                    var m = (j + k + n) % 5 == 0 ? spring : garden;
                    Panel(foot - width, foot + width, mid + width, mid - width, m, .069f, .097f, .217f, .43f);
                    Panel(mid - width, mid + width, top + width, top - width, m, .069f, .527f, .217f, .43f);
                }
            }
        }
    }
}
