using UnityEngine;
using static Alder.Kit;

namespace Alder
{
    // East down River Road is +Z. Measurements in metres.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Town
    {
        static Material enamel, zinc, trim, coal, chrome, ochre, cedar, honey, faded, leaf, moss, red, putty, cream, buff, pane, brass, tea, ink, rubber, siding, soil, bark, slate, warm, ice, paper;
        static System.Random rng;
        static float F(float lo, float hi) => lo + (float)rng.NextDouble() * (hi - lo);
        static void B(float x, float y, float z, float w, float h, float d, Material m, float pitch = 0, float yaw = 0, float roll = 0) => Box(V(x, y, z), V(w, h, d), m, V(pitch, yaw, roll));
        static void R(float x, float y, float z, float a, float b, float c, float r, Material m, int sides = 8) => Rod(V(x, y, z), V(a, b, c), r, m, sides);
        static void Label(string value, float x, float y, float z, float height, Material m, float yaw = 0) => Text(value, V(x, y, z), height, m, yaw);
        static void N(float x, float y, float z, float radius, Material m) => Ball(V(x, y, z), V(radius * 2, radius * 2, radius * 2), m);
        public static void Build()
        {
            rng = new System.Random(6219);
            enamel = M("286053", "metal", .49f, .33f);
            zinc = M("798482", "metal", .54f, .65f);
            trim = M("3e4745", "metal", .5f, .48f);
            chrome = M("b2b8b5", "metal", .69f, .73f);
            coal = M("222726", "paint", .34f);
            ink = M("121a1b", "plain", .27f);
            ochre = M("dda532", "plain", .47f);
            honey = M("c28954", "wood", .44f);
            cedar = M("89512c", "wood", .4f);
            faded = M("8e785c", "wood", .3f);
            leaf = M("536638", "leaf", .24f);
            moss = M("738343", "leaf", .24f);
            red = M("913e2e", "paint", .39f);
            putty = M("aa9b7f", "paint", .45f);
            cream = M("d8c9aa", "paint", .4f);
            buff = M("bfb8a2", "concrete", .29f);
            pane = Glass("728c88", .067f);
            brass = M("c19956", "metal", .6f, .63f);
            tea = M("704d33", "wood", .38f);
            rubber = M("171c1c", "rubber", .28f);
            siding = M("ddd8c6", "wood", .25f);
            soil = M("413b30", "dirt", .23f);
            bark = M("614835", "bark", .27f);
            slate = M("545b5c", "roof", .35f);
            warm = Glow("ffdb99", 1700);
            ice = Glow("fff4cf", 2400);
            paper = M("e8debf", "plain", .27f);
            Shelter();
            Market();
            ShopInterior();
            Estate();
            ForSale();
            Street();
            Understory();
            WindowDetail();
            Verges();
        }

        static void Shelter()
        {
            Group("River Road | Route 6 glass shelter");
            Push(V(-6.60f, .14f, 0), V(0, -90, 0));
            // Column shoes, visible fasteners and a warm galvanized underside.
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    float a = x * 1.53f, b = z * .588f;
                    B(a, 1.147f, b, .073f, 2.294f, .073f, enamel);
                    B(a, .011f, b, .157f, .022f, .155f, trim);
                    B(a, .072f, b, .089f, .112f, .089f, enamel);
                    for (int j = -1; j <= 1; j += 2)
                        for (int k = -1; k <= 1; k += 2)
                            R(a + j * .054f, .021f, b + k * .054f, a + j * .054f, .033f, b + k * .054f, .008f, zinc, 6);
                    for (int j = 0; j < 4; ++j)
                        R(a, .29f + j * .598f, b - .036f, a, .29f + j * .598f, b - .041f, .0068f, zinc, 8);
                    // Small chips at knee height expose primer.
                    for (int j = 0; j < 12; j++)
                        B(a + F(-.033f, .033f), F(.09f, 1.89f), b - .0369f, F(.001f, .006f), F(.004f, .027f), .001f, j % 4 == 0 ? faded : zinc);
                }

            foreach (float h in new[]
            {
                .139f,
                .82f,
                2.17f
            }

            )
            {
                B(0, h, .588f, 3.07f, .054f, .053f, enamel);
                foreach (float x in new[]
                {
                    -1.53f,
                    1.53f
                }

                )
                    B(x, h, 0, .052f, .054f, 1.16f, enamel);
            }

            foreach (float x in new[]
            {
                -.50f,
                .50f
            }

            )
                B(x, 1.154f, .588f, .046f, 2.035f, .051f, enamel);
            foreach (float x in new[]
            {
                -1.021f,
                0,
                1.021f
            }

            )
                B(x, 1.15f, .588f, .997f, 2.01f, .01f, pane);
            foreach (float x in new[]
            {
                -1.53f,
                1.53f
            }

            )
                B(x, 1.15f, 0, .012f, 2.015f, 1.115f, pane);
            foreach (float x in new[]
            {
                -1.54f,
                0,
                1.54f
            }

            )
                B(x, 2.245f, 0, .067f, .112f, 1.535f, enamel, 4.5f);
            foreach (float z in new[]
            {
                -.721f,
                .721f
            }

            )
                B(0, 2.29f - z * .078f, z, 3.43f, .119f, .078f, enamel);
            B(0, 2.325f, 0, 3.51f, .017f, 1.62f, zinc, 4.5f);
            for (int j = 0; j < 43; ++j)
            {
                float x = -1.722f + .082f * j;
                B(x, 2.339f, 0, .022f, .037f, 1.614f, trim, 4.5f);
                B(x, 2.311f, 0, .032f, .016f, 1.588f, putty, 4.5f);
            }

            for (int i = -1; i <= 1; i++)
            {
                var x = -.085f + 1.066f * i;
                B(x, .212f, .144f, .061f, .424f, .068f, enamel);
                B(x, .018f, .148f, .099f, .036f, .468f, trim);
                B(x, .407f, .144f, .055f, .053f, .519f, enamel);
                B(x, .662f, .375f, .046f, .46f, .041f, enamel, 7);
                R(x, .402f, .354f, x, .258f, .151f, .018f, enamel);
            }

            Material sunbleach = M("e1b67d", "wood", .51f);
            for (int j = 0; j < 5; j++)
            {
                float z = -.057f + j * .094f;
                B(-.085f, .455f, z, 2.546f, .042f, .086f, j % 3 == 1 ? honey : sunbleach);
                B(-.085f, .475f, z - .042f, 2.54f, .002f, .003f, cream);
                B(-.085f, .471f, z - .042f, 2.543f, .006f, .004f, faded);
                for (int n = 0; n < 7; n++)
                    B(-1.11f + .313f * n + .04f * Mathf.Sin(n * 4 + j), .4768f, z + .008f * Mathf.Sin(j + n), .09f + n % 3 * .064f, .0007f, .0017f, n % 3 == 0 ? faded : cream);
                for (int i = -1; i <= 1; i++)
                    R(-.085f + i * 1.066f, .475f, z, -.085f + i * 1.066f, .479f, z, .007f, zinc);
            }

            for (int j = 0; j < 3; j++)
            {
                float y = .632f + j * .106f, z = .312f + j * .013f;
                B(-.085f, y, z, 2.546f, .094f, .031f, j == 1 ? honey : sunbleach, 7);
                B(-.085f, y + .044f, z - .011f, 2.541f, .003f, .003f, cream, 7);
                for (int i = -1; i <= 1; i++)
                    R(-.085f + i * 1.066f, y, z - .016f, -.085f + i * 1.066f, y, z - .021f, .007f, zinc);
            }

            // Number plate with black bus symbol facing the oncoming traveller.
            Push(V(1.539f, 2.044f, -.765f), V(0, 90, 0));
            B(-.136f, 0, 0, .29f, .029f, .024f, enamel);
            B(0, 0, 0, .286f, .495f, .021f, trim);
            B(0, 0, -.012f, .274f, .479f, .006f, ochre);
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                B(s * .124f, 0, -.016f, .005f, .455f, .001f, coal);
                B(0, s * .226f, -.016f, .253f, .005f, .001f, coal);
            }

            B(0, .117f, -.018f, .158f, .122f, .006f, ink);
            B(0, .184f, -.018f, .134f, .018f, .006f, ink);
            B(0, .175f, -.022f, .07f, .01f, .003f, ochre);
            B(0, .134f, -.0218f, .131f, .063f, .002f, ochre);
            B(0, .134f, -.024f, .009f, .066f, .002f, ink);
            B(0, .014f, -.018f, .242f, .004f, .002f, tea);
            for (int i = -1; i <= 1; i += 2)
            {
                B(i * .052f, .049f, -.018f, .021f, .029f, .006f, ink);
                R(i * .052f, .078f, -.022f, i * .052f, .078f, -.024f, .011f, ochre);
                for (int j = -1; j <= 1; j += 2)
                    R(i * .115f, j * .209f, -.015f, i * .115f, j * .209f, -.021f, .007f, zinc);
            }

            Label("6", 0, -.098f, -.022f, .17f, ink);
            Pop();
            Push(V(1.5f, 1.458f, .04f), V(0, 90, 0));
            B(0, 0, 0, .354f, .601f, .028f, trim);
            B(0, 0, -.016f, .334f, .576f, .005f, paper);
            B(0, .249f, -.02f, .322f, .052f, .002f, enamel);
            Label("ALDER TRANSIT", 0, .249f, -.023f, .023f, cream);
            Label("Route  6", 0, .187f, -.021f, .023f, ink);
            for (int i = 0; i < 14; ++i)
                B(0, .151f - i * .0295f, -.02f, .306f, .0014f, .002f, putty);
            for (int i = 0; i < 5; ++i)
                B(-.153f + i * .0765f, -.04f, -.02f, .0018f, .39f, .002f, putty);
            for (int i = 0; i < 12; i++)
                Label((6 + i).ToString("00") + " : 04     " + (6 + i).ToString("00") + " : 24     " + (6 + i).ToString("00") + " : 48", 0, .136f - i * .0295f, -.022f, .012f, trim);
            Pop();
            // Street-facing route plaque is legible from the opposite shop window.
            B(1.292f, 1.731f, .548f, .292f, .448f, .024f, trim);
            B(1.292f, 1.731f, .534f, .279f, .432f, .008f, ochre);
            Label("ROUTE", 1.292f, 1.86f, .525f, .043f, ink);
            Label("6", 1.292f, 1.673f, .524f, .168f, ink);
            foreach (float x in new[]
            {
                -1.25f,
                .21f,
                1.25f
            }

            )
                B(x, .192f, .572f, .034f, .108f, .049f, zinc);
            Pop();
        }

        static void Market()
        {
            Group("River Road | Alder Market masonry and storefront");
            B(8.745f, .055f, 14, 2.49f, .17f, 24.8f, buff);
            for (int i = 0; i < 10; i++)
                B(8.744f, .141f, 2.4f + 2.49f * i, 2.49f, .002f, .012f, trim);
            B(15.78f, 1.998f, 2.04f, 11.74f, 3.828f, .212f, buff);
            B(15.78f, 1.998f, 25.96f, 11.74f, 3.828f, .212f, buff);
            B(21.523f, 1.998f, 14, .243f, 3.828f, 24, buff);
            B(15.799f, 3.81f, 14, 11.772f, .25f, 24.28f, slate);
            B(15.801f, 3.09f, 14, 11.686f, .294f, 23.95f, cream);
            B(15.8f, .099f, 14, 11.675f, .16f, 23.985f, putty);
            B(9.995f, 3.279f, 14, .204f, .795f, 24.12f, buff);
            for (int i = 0; i < 4; i++)
            {
                float a = new[]
                {
                    1.95f,
                    8.61f,
                    15.121f,
                    22.7f
                }[i], b = new[]
                {
                    3.41f,
                    9.043f,
                    15.61f,
                    26.085f
                }[i];
                B(10, 1.572f, (a + b) / 2, .205f, 2.964f, b - a, buff);
                for (int j = 0; j < 13; j++)
                {
                    float h = .385f + j * .214f;
                    B(9.893f, h, (a + b) / 2, .008f, .007f, b - a, putty);
                    for (float z = a + .191f * (1 + j % 2); z < b; z += .45f)
                        B(9.893f, h - .107f, z, .008f, .207f, .006f, putty);
                }
            }

            B(9.867f, 3.665f, 14, .149f, .904f, 24.393f, red);
            for (int i = 0; i < 132; i++)
                B(9.785f, 3.664f, 1.923f + i * .183f, .018f, .84f, .012f, tea);
            B(9.861f, 4.114f, 14, .301f, .066f, 24.542f, zinc);
            B(9.781f, 3.228f, 14, .11f, .064f, 24.516f, tea);
            B(15.691f, 3.666f, 1.845f, 11.751f, .924f, .14f, red);
            B(15.691f, 4.114f, 1.835f, 11.89f, .066f, .302f, zinc);
            Label("A L D E R   M A R K E T", 9.756f, 3.637f, 15.338f, .534f, tea, 90);
            Label("A L D E R   M A R K E T", 9.719f, 3.68f, 15.38f, .534f, paper, 90);
            // Window frames / dark seals and sill cladding. Entry door opens into the store.
            for (int j = 0; j < 3; j++)
            {
                float a = new[]
                {
                    3.405f,
                    9.043f,
                    15.61f
                }[j], b = new[]
                {
                    7.498f,
                    15.121f,
                    22.705f
                }[j];
                B(10, .423f, (a + b) * .5f, .168f, .579f, b - a, M("b7a788", "wood", .28f));
                B(10, .2f, (a + b) * .5f, .209f, .13f, b - a, enamel);
                B(10, 1.83f, (a + b) * .5f, .013f, 2.24f, b - a, pane);
                foreach (float h in new[]
                {
                    .722f,
                    2.906f
                }

                )
                    B(10, h, (a + b) * .5f, .17f, .075f, b - a, zinc);
                for (float z = a; z < b; z += .139f)
                    B(10.087f, .462f, z, .004f, .453f, .005f, tea);
                int n = j == 0 ? 2 : 3;
                for (int p = 0; p <= n; p++)
                {
                    float z = a + (b - a) * p / n;
                    B(10, 1.837f, z, .095f, 2.175f, .055f, trim);
                    B(10, 1.837f, z, .136f, 2.179f, .041f, zinc);
                }
            }

            B(10, 2.629f, 8.055f, .022f, .605f, 1.102f, pane);
            B(10, 2.406f, 8.054f, .153f, .089f, 1.13f, trim);
            B(10, 1.289f, 8.612f, .153f, 2.29f, .068f, zinc);
            B(10.02f, .173f, 8.052f, .207f, .039f, 1.114f, zinc);
            Push(V(10, .192f, 8.57f), V(0, -55, 0));
            B(0, 1.201f, -.515f, .013f, 1.85f, .94f, pane);
            foreach (float z in new[]
            {
                -.035f,
                -.995f
            }

            )
                B(0, 1.079f, z, .067f, 2.145f, .065f, zinc);
            B(0, .164f, -.515f, .061f, .322f, 1.026f, zinc);
            B(0, 2.101f, -.515f, .068f, .086f, 1.026f, trim);
            B(0, 1.041f, -.516f, .092f, .061f, .971f, zinc);
            B(.039f, .218f, -.512f, .014f, .396f, .893f, trim);
            B(.047f, .22f, -.512f, .006f, .364f, .862f, zinc);
            foreach (float z in new[]
            {
                -.107f,
                -.917f
            }

            )
            {
                B(.014f, 1.192f, z, .009f, 1.864f, .019f, rubber);
                foreach (float y in new[]
                {
                    .061f,
                    .371f
                }

                )
                    R(.049f, y, z, .054f, y, z, .009f, chrome);
            }

            B(.049f, 1.03f, -.515f, .073f, .034f, .824f, chrome);
            B(.047f, .946f, -.976f, .024f, .19f, .072f, brass);
            R(-.082f, .946f, -.985f, .082f, .946f, -.985f, .022f, chrome);
            N(.078f, .946f, -.985f, .039f, brass);
            N(-.078f, .946f, -.985f, .039f, brass);
            Pop();
            B(10.61f, .19f, 8.042f, 1.08f, .017f, 1.154f, rubber);
            for (int i = 0; i < 29; i++)
                B(10.117f + i * .035f, .2f, 8.042f, .011f, .005f, 1.118f, trim);
            // Striped awning, rolled steel support tube and scalloped hem.
            Material canvas = M("35615b", "paint", .26f);
            for (int j = 0; j < 100; ++j)
            {
                float z = 3.192f + j * .199f;
                var m = j % 2 == 0 ? canvas : paper;
                B(9.174f, 2.938f, z, 1.591f, .025f, .199f, m, 0, 0, 15.4f);
                B(8.411f, 2.649f, z, .023f, .174f, .199f, m);
                Quad(V(8.399f, 2.564f, z - .099f), V(8.399f, 2.564f, z + .099f), V(8.399f, 2.518f, z + .066f), V(8.399f, 2.518f, z - .066f), m);
            }

            R(8.435f, 2.698f, 3.06f, 8.435f, 2.698f, 23.038f, .027f, zinc);
            for (float z = 3.16f; z < 23.52f; z += 3.3f)
            {
                R(8.435f, 2.698f, z, 9.971f, 2.671f, z, .016f, trim);
                R(8.435f, 2.698f, z, 9.932f, 3.101f, z, .016f, trim);
            }

            foreach (float z in new[]
            {
                7.976f,
                17.431f
            }

            )
            {
                B(9.471f, 2.789f, z, .174f, .06f, 1.259f, trim);
                B(9.471f, 2.751f, z, .128f, .033f, 1.18f, warm);
                Lamp(V(9.47f, 2.703f, z), "ffd094", 780, 3.82f);
            }

            // Coin-operated newspaper rack and battered ice locker.
            B(9.51f, .708f, 2.651f, .701f, 1.107f, 1.092f, cream);
            B(9.521f, 1.279f, 2.651f, .754f, .057f, 1.129f, zinc);
            for (int j = 0; j < 2; j++)
            {
                float z = 2.388f + .519f * j;
                B(9.151f, .697f, z, .031f, 1.026f, .511f, putty);
                B(9.13f, .732f, z, .02f, .927f, .498f, paper);
                B(9.081f, .868f, 2.613f + .076f * j, .061f, .215f, .033f, trim);
                for (int i = 0; i < 6; i++)
                    B(9.117f, .34f + .016f * i, z, .008f, .008f, .29f, zinc);
            }

            Label("I C E", 9.109f, 1.052f, 2.647f, .148f, enamel, 90);
            for (int j = 0; j < 2; j++)
            {
                float z = 21.25f + j * .587f;
                var m = j == 0 ? enamel : red;
                B(8.591f, .415f, z, .298f, .526f, .382f, m);
                B(8.581f, .885f, z, .392f, .53f, .489f, m);
                B(8.383f, .873f, z, .016f, .403f, .404f, rubber);
                B(8.371f, .859f, z, .011f, .341f, .332f, paper);
                Label("LOCAL", 8.36f, .958f, z, .054f, enamel, 90);
                for (int t = 0; t < 5; t++)
                    B(8.361f, .907f - .039f * t, z, .01f, .009f, .281f, trim);
            }

            for (int j = 0; j < 4; ++j)
            {
                float z = 17.56f + j * 1.031f;
                for (int k = 0; k < 4; k++)
                    B(9.382f, .203f + k * .106f, z, .648f, .09f, .982f, j % 2 == 0 ? cedar : honey);
                for (int k = -1; k <= 1; k += 2)
                    B(9.048f, .365f, z + .419f * k, .04f, .45f, .066f, tea);
                for (int k = 0; k < 19; k++)
                    N(F(9.181f, 9.604f), F(.578f, .64f), z + F(-.429f, .429f), F(.046f, .078f), j % 2 == 0 ? ochre : red);
            }

            // Low profile rooftop refrigeration, conduit and drains.
            B(16, 4.41f, 20, 2.2f, .928f, 2.427f, zinc);
            for (int j = 0; j < 9; j++)
                B(14.87f, 4.1f + .08f * j, 20, .097f, .035f, 2.26f, trim);
            foreach (float z in new[]
            {
                2.009f,
                25.94f
            }

            )
                R(9.786f, .148f, z, 9.786f, 3.219f, z, .052f, zinc);
        }

        static void ShopInterior()
        {
            Group("Alder Market | checkout, till and stock");
            // Local linoleum tiles and stippled suspended ceiling.
            var lino = M("c5baa2", "concrete", .48f);
            var darkTile = M("53695f", "concrete", .5f);
            for (int i = 0; i < 14; i++)
                for (int j = 0; j < 21; j++)
                    B(10.229f + i * .349f, .179f, 2.34f + j * .349f, .346f, .008f, .346f, (i % 4 == 1 && j % 4 == 2) ? darkTile : lino);
            for (int i = 0; i < 6; i++)
                B(10.25f + i * .639f, 2.935f, 12, .023f, .023f, 19.61f, zinc);
            for (int i = 0; i < 21; i++)
                B(12.023f, 2.935f, 2.25f + i * 1.2f, 3.931f, .022f, .023f, zinc);
            for (int j = 0; j < 8; j++)
            {
                float z = 4.59f + 2.62f * j;
                B(10.64f, 2.887f, z, .18f, .099f, 1.33f, trim);
                B(10.64f, 2.852f, z, .164f, .059f, 1.305f, cream);
                foreach (float x in new[]
                {
                    10.594f,
                    10.686f
                }

                )
                    R(x, 2.821f, z - .612f, x, 2.821f, z + .612f, .02f, ice, 10);
                if (j < 2 || j == 4)
                    Lamp(V(10.83f, 2.683f, z), "ffda98", 1740, 5);
            }

            var worn = M("b7956e", "wood", .43f);
            var laminate = M("9d8165", "wood", .58f);
            var linen = M("d4bb92", "wood", .3f);
            var inlay = M("a48b6c", "metal", .52f, .37f);
            B(11.728f, .59f, 5.151f, 2.241f, .798f, 1.674f, laminate);
            B(11.728f, 1.014f, 5.151f, 2.267f, .067f, 1.686f, worn);
            B(11.728f, 1.05f, 5.151f, 2.364f, .034f, 1.716f, laminate);
            B(11.728f, 1.067f, 5.151f, 2.347f, .01f, 1.709f, worn);
            R(10.567f, 1.058f, 6.008f, 12.889f, 1.058f, 6.008f, .012f, inlay, 12);
            B(11.73f, 1.041f, 6.011f, 2.328f, .009f, .013f, trim);
            B(11.73f, .958f, 5.999f, 2.249f, .042f, .025f, linen);
            B(11.73f, .671f, 6.007f, 2.247f, .046f, .032f, linen);
            for (int i = 0; i < 4; i++)
            {
                float x = 10.93f + i * .531f;
                B(x, .446f, 5.998f, .498f, .39f, .019f, linen);
                B(x, .447f, 6.011f, .405f, .294f, .01f, worn);
                B(x, .811f, 5.994f, .51f, .234f, .011f, tea);
                B(x, .81f, 6.007f, .495f, .215f, .017f, i == 1 ? worn : linen);
                B(x, .811f, 6.019f, .448f, .161f, .008f, worn);
                B(x, .887f, 6.024f, .445f, .007f, .003f, cream);
                B(x, .791f, 6.026f, .233f, .041f, .003f, laminate);
                B(x, .855f, 6.025f, .091f, .034f, .004f, inlay);
                B(x, .855f, 6.028f, .078f, .026f, .003f, paper);
                Label(new[] { "BAGS", "ROLLS", "CHANGE", "SPARES" }[i], x, .856f, 6.031f, .012f, tea, 180);
                R(x - .085f, .793f, 6.062f, x + .085f, .793f, 6.062f, .0073f, chrome, 12);
                foreach (float v in new[]
                {
                    -.085f,
                    .085f
                }

                )
                {
                    R(x + v, .793f, 6.024f, x + v, .793f, 6.03f, .016f, inlay, 12);
                    R(x + v, .793f, 6.03f, x + v, .793f, 6.062f, .007f, chrome);
                }

                foreach (float v in new[]
                {
                    -.235f,
                    .235f
                }

                )
                    foreach (float h in new[]
                    {
                        .722f,
                        .896f
                    }

                    )
                        R(x + v, h, 6.016f, x + v, h, 6.019f, .003f, brass);
            }

            // Wear concentrates along the brass rail, at the till and beside the bell.
            var aged = new System.Random(9834);
            for (int i = 0; i < 144; i++)
            {
                float x = 10.65f + (float)aged.NextDouble() * 2.16f;
                float z = 6.001f - (float)aged.NextDouble() * (i % 2 == 0 ? .083f : .562f);
                var len = .012f + (float)aged.NextDouble() * .051f;
                Tri(V(x, 1.073f, z), V(x, 1.073f, z + .003f), V(x + len, 1.073f, z + .021f * Mathf.Sin(i)), i % 3 == 0 ? linen : laminate);
            }

            // A receipt, one corner curled against the bell.
            Push(V(11.285f, 1.073f, 5.843f), V(0, -16, 0));
            B(0, .001f, 0, .083f, .001f, .169f, paper);
            for (int i = 0; i < 11; i++)
                B(.002f, .002f, -.066f + .012f * i, i % 4 == 1 ? .024f : .059f, .001f, .002f, putty);
            B(0, .008f, .094f, .083f, .001f, .024f, paper, -31);
            Pop();
            // Curved cash register hood and individually angled keyboard rows.
            Push(V(11.822f, 1.072f, 5.621f), V(0, 27, 0));
            B(0, .02f, 0, .465f, .04f, .445f, rubber);
            B(0, .08f, 0, .454f, .117f, .445f, zinc);
            B(0, .081f, .221f, .422f, .098f, .016f, inlay);
            B(0, .121f, .231f, .397f, .006f, .006f, tea);
            B(0, .046f, .231f, .395f, .004f, .003f, chrome);
            for (int k = -1; k <= 1; k += 2)
                R(.194f * k, .082f, .229f, .194f * k, .082f, .232f, .004f, brass);
            R(0, .082f, .225f, 0, .082f, .239f, .014f, chrome);
            B(0, .082f, .24f, .003f, .012f, .002f, ink);
            var resin = M("c0ad85", "plain", .422f);
            Pressing(V(0, 0, -.013f), resin, .019f, V(.214f, .141f, .194f), V(.211f, .197f, .19f), V(.209f, .21f, .187f));
            Pressing(V(0, 0, -.163f), resin, .017f, V(.21f, .161f, .056f), V(.208f, .328f, .056f), V(.199f, .365f, .054f), V(.192f, .371f, .048f));
            B(0, .332f, -.098f, .279f, .076f, .031f, tea, -9);
            B(0, .334f, -.078f, .251f, .056f, .007f, ink, -9);
            Label("0.00", .066f, .333f, -.072f, .029f, leaf, 180);
            B(0, .249f, .037f, .416f, .021f, .306f, resin, 20);
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * .207f;
                Quad(V(x, .18f, -.128f), V(x, .18f, .181f), V(x, .208f, .181f), V(x, .315f, -.128f), resin);
                Rod(V(x, .313f, -.116f), V(x, .208f, .176f), .007f, resin);
                for (int j = 0; j < 8; j++)
                    B(.212f * s, .25f, -.143f - .008f * j, .003f, .053f, .003f, trim);
            }

            for (int i = 0; i < 10; ++i)
                for (int j = 0; j < 5; ++j)
                {
                    float z = -.028f + j * .036f, y = .288f - j * .0131f;
                    float x = -.132f + i * .031f + (i > 6 ? .013f : 0);
                    B(x, y, z, .027f, .021f, .03f, i > 8 ? red : i <= 2 ? tea : cream, 20);
                    B(x, y + .012f, z + .004f, .0093f, .002f, .004f, i > 8 || i <= 2 ? cream : trim, 20);
                }

            B(-.145f, .365f, -.164f, .095f, .012f, .013f, coal);
            B(-.145f, .397f, -.173f, .078f, .061f, .002f, paper, -15);
            Pop();
            Push(V(11.049f, 1.071f, 5.80f));
            R(0, 0, 0, 0, .013f, 0, .068f, rubber, 20);
            R(0, .013f, 0, 0, .025f, 0, .062f, trim, 20);
            Cone(V(0, .024f, 0), V(0, .036f, 0), .06f, .054f, brass, 28);
            Cone(V(0, .036f, 0), V(0, .057f, 0), .054f, .047f, brass, 28);
            Cone(V(0, .057f, 0), V(0, .068f, 0), .047f, .029f, brass, 28);
            Cone(V(0, .068f, 0), V(0, .071f, 0), .029f, .012f, brass, 28);
            R(0, .069f, 0, 0, .086f, 0, .009f, chrome);
            R(0, .085f, 0, 0, .089f, 0, .017f, chrome, 16);
            Pop();
            for (int i = 0; i < 7; ++i)
            {
                float x = 11.784f + i * .036f;
                B(x, 1.27f, 4.982f, .035f, .389f, .273f, putty, 0, 0, 2.4f * i);
                B(x - .005f * i, 1.338f, 5.101f, .022f, .288f, .015f, tea, 0, 0, 2.4f * i);
            }

            for (int i = 0; i < 4; i++)
                R(11.71f + i * .102f, 1.075f, 5.14f, 11.71f + i * .102f, 1.312f, 5.14f, .005f, chrome);
            R(11.71f, 1.311f, 5.14f, 12.015f, 1.311f, 5.14f, .005f, chrome);
            // Folded kraft bags in a wire caddy, next to the scale shelf.
            var kraft = M("ba925c", "plain", .18f);
            for (int i = 0; i < 3; i++)
            {
                float x = 12.027f + i * .106f;
                float y = 1.071f + .36f + i * .027f;
                B(x, 1.264f, 5.223f, .097f, .386f, .018f, kraft);
                foreach (float s in new[]
                {
                    -1,
                    1
                }

                )
                {
                    Quad(V(x + s * .049f, 1.071f, 5.222f), V(x + s * .049f, 1.071f, 5.003f), V(x + s * .064f, y, 5.002f), V(x + s * .058f, y + .004f, 5.218f), kraft);
                    Quad(V(x + s * .055f, y, 5.005f), V(x + s * .058f, y, 5.211f), V(x + s * .039f, y - .057f, 5.226f), V(x + s * .041f, y - .06f, 5.02f), tea);
                }

                B(x, 1.263f, 5.011f, .105f, .384f, .016f, kraft);
            }

            for (int j = 0; j < 3; j++)
                R(12.153f, 1.107f + .078f * j, 5.267f, 12.312f, 1.107f + .078f * j, 5.267f, .005f, zinc);
            foreach (float x in new[]
            {
                12.153f,
                12.312f
            }

            )
                R(x, 1.073f, 5.267f, x, 1.293f, 5.267f, .005f, zinc);
            Group("Alder Market | shelf stock and tins");
            for (int i = 0; i < 6; ++i)
                Jar(12.459f + (i % 2) * .113f, 1.071f, 5.55f + (i / 2) * .128f, i, true);
            for (int j = 0; j < 6; j++)
            {
                float z = j == 0 ? 3.41f : 9.566f + (j - 1) * 2.904f;
                float x = j == 0 ? 10.934f : 12.501f;
                B(x, 1.18f, z, .063f, 2.011f, 1.84f, putty);
                for (int i = 0; i < 5; i++)
                {
                    float y = .426f + i * .364f;
                    B(x + .018f, y, z, .688f, .048f, 1.845f, cream);
                    B(x + .357f, y, z, .021f, .075f, 1.846f, tea);
                    B(x - .327f, y, z, .021f, .075f, 1.846f, tea);
                    for (int k = 0; k < 10; k++)
                    {
                        if ((k + i * j) % 9 == 4)
                            continue;
                        float a = x + (j == 0 ? .23f : -.227f), b = z - .827f + k * .18f;
                        if (j == 0 || (j == 1 && i % 2 == 0))
                            Jar(a, y + .024f, b, i + k / 4, j == 0);
                        else
                            B(a, y + .148f, b, .136f, .25f, .152f, (k / 3 + i) % 3 == 0 ? ochre : (k / 3 + i) % 3 == 1 ? red : paper);
                        if (k % 2 == 1)
                        {
                            B(x + (j == 0 ? .373f : -.341f), y, z - .828f + k * .181f, .013f, .045f, .092f, paper);
                            if (j == 0)
                                Label(k % 3 == 1 ? "1.79" : "2.19", x + .382f, y, z - .828f + k * .181f, .022f, tea, -90);
                        }
                    }
                }
            }
        }

        static void Jar(float x, float y, float z, int i, bool near)
        {
            Material m = i % 3 == 0 ? red : i % 3 == 1 ? leaf : ochre;
            float h = i % 2 == 1 ? .13f : .166f;
            R(x, y, z, x, y + h, z, .051f, m, 12);
            R(x, y + h - .005f, z, x, y + h + .005f, z, .052f, zinc, 12);
            var wrapping = i % 2 == 0 ? M("cfbd98", "plain", .35f) : M("eae0cd", "plain", .36f);
            R(x, y + .048f, z, x, y + .109f, z, .0515f, wrapping, 16);
            if (!near)
                return;
            R(x, y, z, x, y + .005f, z, .052f, zinc, 12);
            for (int j = 0; j < (x > 12 ? 3 : 1); j++)
            {
                float r = .047f - .0115f * j, sy = y + h + .0055f + j * .0008f;
                R(x, sy, z, x, sy + .0005f, z, r, chrome, 24);
                R(x, sy + .0005f, z, x, sy + .0008f, z, r - .002f, zinc, 24);
            }

            if (x > 12)
                for (int j = 0; j < 3; j++)
                    R(x, y + .008f + j * .009f, z, x, y + .01f + j * .009f, z, .052f, m, 16);
            R(x, y + .113f, z, x, y + .117f, z, .052f, brass, 16);
            R(x, y + .052f, z, x, y + .055f, z, .052f, tea, 12);
            R(x, y + .1f, z, x, y + .104f, z, .052f, tea, 12);
            Push(V(x, y, z), V(0, 225, 0));
            Label(i % 3 == 0 ? "PLUM" : i % 3 == 1 ? "PEAS" : "CORN", 0, .086f, -.053f, .013f, trim);
            Label("FARM", 0, .066f, -.053f, .009f, red);
            Pop();
        }

        // Rounded pressings defined by horizontal half-width / height / front & back cross sections.
        static void Pressing(Vector3 offset, Material paint, float radius, params Vector3[] profiles)
        {
            Vector3 Rim(Vector3 station, int i)
            {
                int q = (i / 5) % 4;
                float a = (q + (i % 5) * .25f) * Mathf.PI * .5f;
                return offset + V((station.x - radius) * (q == 0 || q == 3 ? 1 : -1) + radius * Mathf.Cos(a), station.y, (station.z - radius) * (q < 2 ? 1 : -1) + radius * Mathf.Sin(a));
            }

            for (int i = 0; i < 20; ++i)
            {
                for (int j = 1; j < profiles.Length; j++)
                    Quad(Rim(profiles[j - 1], i), Rim(profiles[j - 1], i + 1), Rim(profiles[j], i + 1), Rim(profiles[j], i), paint);
                var top = profiles[profiles.Length - 1];
                Tri(offset + V(0, top.y, 0), Rim(top, i + 1), Rim(top, i), paint);
                Tri(offset + V(0, profiles[0].y, 0), Rim(profiles[0], i), Rim(profiles[0], i + 1), paint);
            }
        }

        static void Tyre(int s, float z, Material blue)
        {
            var metallic = M("c1bca9", "metal", .68f, .78f);
            float[] radius =
            {
                .19f,
                .274f,
                .312f,
                .329f,
                .329f,
                .318f,
                .29f,
                .263f,
                .215f,
                .19f
            };
            float[] width =
            {
                .692f,
                .702f,
                .72f,
                .746f,
                .872f,
                .901f,
                .923f,
                .929f,
                .924f,
                .903f
            };
            Vector3 P(float x, float r, float a) => V(s * x, .326f + r * Mathf.Sin(a), z + r * Mathf.Cos(a));
            for (int j = 0; j < 40; j++)
            {
                float a = j * Mathf.PI * .05f, b = (j + 1) * Mathf.PI * .05f;
                for (int k = 1; k < radius.Length; k++)
                    Quad(P(width[k - 1], radius[k - 1], a), P(width[k], radius[k], a), P(width[k], radius[k], b), P(width[k - 1], radius[k - 1], b), rubber);
                if (j < 20)
                {
                    Quad(P(.921f, .364f, a), P(.95f, .372f, a), P(.95f, .372f, b), P(.921f, .364f, b), trim);
                    Quad(P(.95f, .372f, a), P(.934f, .406f, a), P(.934f, .406f, b), P(.95f, .372f, b), blue);
                    Quad(P(.934f, .406f, a), P(.907f, .432f, a), P(.907f, .432f, b), P(.934f, .406f, b), blue);
                }
            }

            R(.705f * s, .326f, z, .933f * s, .326f, z, .21f, chrome, 32);
            R(.933f * s, .326f, z, .939f * s, .326f, z, .188f, trim, 32);
            Cone(V(.94f * s, .326f, z), V(.96f * s, .326f, z), .177f, .128f, zinc, 32);
            R(.959f * s, .326f, z, .972f * s, .326f, z, .112f, metallic, 20);
            R(.971f * s, .326f, z, .979f * s, .326f, z, .068f, trim, 20);
            for (int i = 0; i < 15; i++)
            {
                float a = i * Mathf.PI * 2 / 15;
                Rod(P(.946f, .15f, a), P(.961f, .15f, a), .019f, coal, 9);
                if (i % 3 == 0)
                    Rod(P(.968f, .095f, a), P(.985f, .095f, a), .011f, chrome, 6);
            }
        }

        static void Estate()
        {
            Group("River Road | blue estate wagon");
            Push(V(3.372f, 0, 9.319f), V(0, -1.52f, 0));
            var blue = M("7597ad", "plain", .68f, .27f);
            var panel = M("516b7b", "metal", .59f, .32f);
            var smoked = Glass("375565", .58f);
            var brake = M("ae2b18", "plain", .73f);
            B(0, .452f, 0, 1.526f, .363f, 4.382f, coal);
            Pressing(V(0, 0, 0), blue, .135f, V(.863f, .54f, 2.194f), V(.893f, .591f, 2.252f), V(.916f, .679f, 2.266f), V(.921f, .758f, 2.27f), V(.917f, .818f, 2.269f), V(.901f, .869f, 2.256f), V(.86f, .891f, 2.227f));
            Pressing(V(0, 0, 1.747f), blue, .107f, V(.843f, .869f, .472f), V(.818f, .909f, .451f), V(.747f, .918f, .43f));
            // Windscreen and rear hatch, roof seams, chrome and side windows.
            Pressing(V(0, 0, -.584f), blue, .116f, V(.756f, 1.435f, 1.448f), V(.775f, 1.473f, 1.457f), V(.751f, 1.497f, 1.424f), V(.695f, 1.519f, 1.376f), V(.601f, 1.533f, 1.332f));
            Quad(V(-.853f, .908f, 1.429f), V(.853f, .908f, 1.429f), V(.737f, 1.467f, .842f), V(-.737f, 1.467f, .842f), smoked);
            Quad(V(-.853f, .888f, -2.267f), V(.853f, .888f, -2.267f), V(.737f, 1.469f, -2.002f), V(-.737f, 1.469f, -2.002f), smoked);
            B(0, .88f, -2.257f, 1.76f, .04f, .042f, chrome);
            R(-.812f, .919f, -2.259f, .812f, .919f, -2.259f, .012f, rubber);
            R(-.706f, 1.42f, -2.043f, .706f, 1.42f, -2.043f, .011f, chrome);
            for (int j = 0; j < 8; j++)
            {
                float y = .961f + .051f * j;
                R(-.72f, y, -2.268f + (y - .888f) * .456f, .72f, y, -2.268f + (y - .888f) * .456f, .0022f, tea, 4);
            }

            R(.07f, .896f, -2.296f, .514f, 1.022f, -2.241f, .009f, trim);
            R(.291f, 1.014f, -2.242f, .705f, 1.067f, -2.209f, .009f, rubber);
            R(-.243f, .784f, -2.286f, .243f, .784f, -2.286f, .022f, chrome, 10);
            B(0, .799f, -2.275f, 1.316f, .044f, .025f, trim);
            B(0, .642f, -2.28f, .418f, .192f, .021f, paper);
            Label("763  KJ", 0, .649f, -2.294f, .064f, trim);
            B(0, .643f, 2.275f, 1.459f, .213f, .036f, ink);
            for (int i = 0; i < 6; i++)
                B(0, .552f + .032f * i, 2.296f, .886f, .012f, .019f, chrome);
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                Pressing(V(0, 0, 2.224f * s), chrome, .087f, V(.879f, .355f, .115f), V(.942f, .397f, .143f), V(.94f, .465f, .144f), V(.918f, .497f, .118f));
                B(0, .436f, 2.365f * s, 1.711f, .045f, .026f, rubber);
                B(.895f * s, .335f, 0, .042f, .11f, 1.994f, panel);
                foreach (float z in new[]
                {
                    -2.056f,
                    0,
                    2.056f
                }

                )
                    B(.822f * s, .44f, z, .153f, .331f, z == 0 ? 1.974f : .391f, blue);
                foreach (float z in new[]
                {
                    -1.735f,
                    -.688f,
                    .697f
                }

                )
                {
                    B(.922f * s, .718f, z, .012f, .313f, .009f, trim);
                    if (z > -1.7f)
                        B(.932f * s, .822f, z - .133f, .05f, .025f, .157f, chrome);
                }

                B(.917f * s, .575f, 0, .027f, .031f, 4.514f, chrome);
                B(.912f * s, .89f, -.306f, .048f, .037f, 3.812f, chrome);
                B(.761f * s, 1.469f, -.59f, .039f, .029f, 2.911f, chrome);
                B(.681f * s, .733f, -2.271f, .283f, .209f, .055f, trim);
                B(.681f * s, .768f, -2.303f, .257f, .096f, .031f, brake);
                B(.681f * s, .672f, -2.303f, .257f, .071f, .03f, ochre);
                B(.858f * s, .746f, -2.198f, .094f, .143f, .129f, brake);
                B(.915f * s, .705f, -2.088f, .032f, .236f, .19f, trim);
                B(.936f * s, .773f, -2.088f, .02f, .089f, .174f, ochre);
                B(.936f * s, .656f, -2.088f, .02f, .106f, .174f, brake);
                B(.845f * s, .74f, -2.221f, .115f, .173f, .112f, brake);
                B(.628f * s, .725f, 2.303f, .32f, .178f, .04f, paper);
                B(.832f * s, .632f, 2.274f, .128f, .084f, .051f, ochre);
                Quad(V(.859f * s, .904f, -2.224f), V(.859f * s, .904f, 1.396f), V(.744f * s, 1.462f, .847f), V(.744f * s, 1.462f, -1.996f), smoked);
                foreach (var z in new[]
                {
                    -2.237f,
                    -1.09f,
                    -.158f,
                    1.389f
                }

                )
                {
                    float end = z < -2 ? -2 : z > 1 ? .848f : z;
                    Beam(V(.865f * s, .9f, z), V(.744f * s, 1.471f, end), .082f, .084f, blue);
                    R(.898f * s, .9f, z, .778f * s, 1.469f, end, .013f, chrome);
                }

                for (int i = 0; i < 3; i++)
                    B(.623f * s, 1.581f, -1.806f + 1.149f * i, .051f, .123f, .075f, trim);
                R(.622f * s, 1.64f, -1.88f, .622f * s, 1.64f, .561f, .018f, chrome);
                B(.962f * s, 1.037f, 1.156f, .221f, .127f, .109f, panel);
                B(.962f * s, 1.039f, 1.099f, .185f, .1f, .009f, chrome);
                // Upholstery and raised head restraints.
                for (int i = 0; i < 2; i++)
                {
                    B(.39f * s, .807f, -.857f + i * 1.128f, .591f, .648f, .216f, coal, -9);
                    B(.39f * s, 1.195f, -.916f + i * 1.128f, .304f, .203f, .145f, coal);
                }

                foreach (float z in new[]
                {
                    -1.404f,
                    1.404f
                }

                )
                    Tyre(s, z, blue);
            }

            foreach (float z in new[]
            {
                -1.722f,
                .439f
            }

            )
                R(-.634f, 1.633f, z, .634f, 1.633f, z, .016f, chrome);
            B(0, .915f, 1.044f, 1.661f, .128f, .369f, coal);
            B(0, .318f, -2.237f, 1.505f, .145f, .052f, trim);
            R(.628f, .253f, -2.102f, .628f, .253f, -2.374f, .044f, trim);
            Pop();
        }

        static void Home(float x, float z, int k)
        {
            // Houses face their own garden, mirror on the opposite side of the street.
            Push(V(x, .1f, z), V(0, x > 0 ? 90 : -90, 0));
            Material m = k % 4 == 0 ? M("a3aca7", "wood") : k % 4 == 1 ? siding : k % 4 == 2 ? M("c8bd96", "wood") : M("9eaaa9", "wood");
            float w = F(8.2f, 10.5f), d = F(7.1f, 9.4f), e = F(3.132f, 3.516f) + (k % 4 == 3 ? .733f : 0f);
            B(0, .18f, 0, w, .49f, d, buff);
            B(0, e / 2 + .193f, 0, w, e - .386f, d, m);
            bool cross = k % 3 != 0 && !(x < 0 && k == 1);
            float a = cross ? w : d, b = cross ? d : w;
            Push(V(0, e, 0), V(0, cross ? 0 : 90, 0));
            for (int s = -1; s <= 1; s += 2)
            {
                float c = s * b * .5f;
                Quad(V(-a * .5f, 0, c), V(0, a * .203f, c), V(a * .5f, 0, c), V(0, .012f, c), m);
                B(s * (a * .25f + .075f), a * .101f - .071f, 0, a * .547f + .39f, .154f, b + .897f, slate, 0, 0, -22 * s);
                B(s * (a * .5f + .372f), -.16f, 0, .099f, .222f, b + .882f, siding);
                foreach (float zc in new[]
                {
                    b * .5f + .45f,
                    -b * .5f - .45f
                }

                )
                    B(s * (a * .25f + .09f), a * .101f - .066f, zc, a * .557f + .471f, .17f, .062f, siding, 0, 0, -22 * s);
                B(0, .67f, c + s * .022f, .91f, .459f, .095f, putty);
                for (int i = 0; i < 5; i++)
                    B(0, .5f + .079f * i, c + s * .072f, .777f, .033f, .034f, trim);
            }

            Pop();
            for (float y = .46f; y < e; y += .184f)
            {
                B(0, y, -d * .5f - .016f, w, .021f, .025f, putty, 12);
                B(0, y + .041f, -d * .5f - .019f, w, .147f, .031f, m, 6);
            }

            B(w * .23f, e + .629f, .411f, .582f, 3.612f, .757f, M("925841", "brick"));
            B(w * .23f, e + 2.441f, .411f, .686f, .152f, .872f, trim);
            R(w * .23f, e + 2.441f, .411f, w * .23f, e + 2.729f, .411f, .157f, zinc);
            for (int i = -1; i <= 1; i++)
            {
                float xx = i * w * .318f;
                if (i == 0)
                {
                    B(xx, 1.462f, -d * .5f - .069f, 1.114f, 2.177f, .096f, siding);
                    B(xx, 1.441f, -d * .5f - .13f, .994f, 2.071f, .062f, k % 2 == 0 ? red : enamel);
                    B(xx, 1.908f, -d * .5f - .167f, .674f, .642f, .039f, trim);
                    for (int j = 0; j < 3; j++)
                        B(xx, .094f + j * .141f, -d * .5f - .981f + j * .293f, 2.229f, .207f, 1.08f - j * .11f, buff);
                    B(xx, 2.911f, -d * .5f - .791f, 2.729f, .178f, 1.811f, slate, -8);
                    foreach (int s in new[]
                    {
                        -1,
                        1
                    }

                    )
                        B(xx + s * 1.147f, 1.499f, -d * .5f - 1.423f, .127f, 2.8f, .127f, siding);
                    continue;
                }

                B(xx, 1.881f, -d * .5f - .045f, 1.961f, 1.498f, .116f, siding);
                B(xx, 1.88f, -d * .5f - .111f, 1.789f, 1.361f, .042f, k % 3 == 1 ? M("5e6869", "plain", .77f) : trim);
                if (k % 2 == 0)
                    foreach (int s in new[]
                    {
                        -1,
                        1
                    }

                    )
                    {
                        B(xx + s * 1.16f, 1.88f, -d * .5f - .094f, .364f, 1.483f, .095f, enamel);
                        for (int slat = 0; slat < 9; slat++)
                            B(xx + s * 1.16f, 1.244f + .154f * slat, -d * .5f - .152f, .299f, .076f, .022f, trim, 15);
                    }

                for (int j = -1; j <= 1; j++)
                    B(xx + j * .466f, 1.887f, -d * .5f - .152f, .039f, 1.395f, .041f, siding);
                B(xx, 2.079f, -d * .5f - .151f, 1.814f, .052f, .039f, siding);
                B(xx, 1.119f, -d * .5f - .093f, 2.099f, .089f, .224f, cream);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                R(s * (w * .499f), .121f, -d * .5f - .127f, s * (w * .499f), e, -d * .5f - .127f, .044f, putty);
                B(s * (w * .49f), 1.782f, -d * .5f - .048f, .108f, 2.92f, .105f, siding);
            }

            Pop();
        }

        // Fern cards take a single frond out of the shared vegetation atlas.
        static void BankFern(Vector3 p, float size, Material frond)
        {
            for (int j = 0; j < 13; j++)
            {
                float a = j * 2.39996f;
                var forward = V(Mathf.Cos(a), 0, Mathf.Sin(a));
                var side = V(-forward.z, 0, forward.x) * (F(.076f, .149f) * size);
                var knee = p + forward * (size * F(.12f, .23f)) + V(0, F(.31f, .518f) * size, 0);
                var tip = p + forward * (size * F(.33f, .777f)) + V(0, F(.18f, .678f) * size, 0);
                Panel(p - side, p + side, knee + side, knee - side, frond, .069f, .015f, .176f, .442f);
                Panel(knee - side, knee + side, tip + side, tip - side, frond, .069f, .457f, .176f, .459f);
            }
        }

        static void GardenTree(Vector3 foot, float h, Material foliage)
        {
            // Short twisting branches around the fence line, a few orange leaves before autumn.
            var elbow = foot + V(.025f, h * .319f, .06f);
            var baseFork = foot + V(-.087f, h * .487f, .11f);
            Cone(foot, elbow, h * .037f, h * .025f, bark, 8);
            Cone(elbow, baseFork, h * .026f, h * .017f, bark, 7);
            for (int k = 0; k < 12; ++k)
            {
                float t = k * 2.4f;
                var trunk = k < 2 ? elbow : baseFork;
                var fork = trunk + V(h * .136f * Mathf.Cos(t), h * F(.054f, .226f), h * .136f * Mathf.Sin(t));
                Cone(trunk, fork, h * .014f, h * .008f, tea, 6);
                for (int j = 0; j < 4; j++)
                {
                    float a = t + F(-.868f, .868f);
                    var tip = fork + V(h * .213f * Mathf.Cos(a), h * F(.112f, .26f), h * .213f * Mathf.Sin(a));
                    Cone(fork, tip, h * .008f, h * .003f, bark, 5);
                    for (int i = 0; i < 8; i++)
                    {
                        float b = F(0, 6.28f);
                        Vector3 side = V(-Mathf.Sin(b), F(-.6f, .6f), Mathf.Cos(b)) * (.105f * h);
                        var p = tip + V(F(-.085f, .085f), F(-.057f, .057f), F(-.083f, .083f)) * h;
                        var q = p + V(.141f * Mathf.Cos(b), F(-.024f, .187f), .141f * Mathf.Sin(b)) * h;
                        Panel(p - side, p + side, q + side, q - side, foliage, .335f, .205f, .418f, .405f);
                    }
                }
            }
        }

        static void Understory()
        {
            Group("River Road | sword ferns and garden shrubs");
            Material frond = M("cae6a5", "fern", .32f), frondB = M("f7d683", "fern", .38f);
            Material newGrowth = M("d7e991", "twig", .36f), fallLeaf = M("df7749", "twig", .35f);
            foreach (float z in new[]
            {
                -4.4f,
                2.6f,
                4.02f,
                6.55f,
                11.64f,
                17.73f,
                22.89f,
                27.31f,
                33.04f,
                39.16f
            }

            )
            {
                for (int i = 0; i < 7; i++)
                    BankFern(V(F(-8.1f, -7.615f), .09f, z + F(-1.48f, 1.48f)), F(.506f, 1.27f), i == 0 ? frondB : frond);
            }

            for (int i = 0; i < 37; i++)
                BankFern(V(F(7.714f, 8.16f), .04f, F(26.44f, 62f)), F(.724f, 1.329f), frond);
            GardenTree(V(-10.471f, -.051f, -4.427f), 4.31f, fallLeaf);
            GardenTree(V(-9.575f, -.051f, 3.366f), 4.76f, newGrowth);
            GardenTree(V(10.108f, -.051f, 31.53f), 4.24f, fallLeaf);
            GardenTree(V(11.387f, -.051f, 41.01f), 5.428f, newGrowth);
            GardenTree(V(-8.899f, -.058f, 7.464f), 5.565f, newGrowth);
            GardenTree(V(-10.243f, -.05f, 23.676f), 4.591f, fallLeaf);
            GardenTree(V(-9.02f, -.051f, 31.879f), 6.843f, newGrowth);
            GardenTree(V(8.78f, -.041f, 52.812f), 5.79f, newGrowth);
            // Break up the straight property lines with volunteer growth.
            for (int j = 0; j < 50; j++)
            {
                float x = j < 30 ? -F(7.37f, 8.8f) : F(7.731f, 8.94f);
                float z = j < 30 ? F(-2.212f, 32.083f) : F(26.487f, 67.31f);
                var p = V(x, .17f, z);
                float w = F(.274f, .623f);
                for (int a = 0; a < 10; a++)
                {
                    var q = p + V(F(-.221f, .221f), F(.47f, 1.35f), F(-.229f, .229f)) * w * 2;
                    var side = V(Mathf.Cos(a), 0, Mathf.Sin(a)) * w;
                    Panel(p - side, p + side, q + side, q - side, j % 4 == 0 ? fallLeaf : newGrowth, .335f, .205f, .418f, .405f);
                }
            }

            for (int i = 0; i < 40; i++)
            {
                var p = V(F(-8.46f, -7.955f), .07f, F(-8.4f, -5.97f));
                var q = p + V(F(-.254f, .382f), F(.655f, 1.049f), F(-.23f, .32f));
                R(p.x, p.y, p.z, q.x, q.y, q.z, .004f, leaf, 5);
                for (int j = 0; j < 6; j++)
                    N(q.x + F(-.04f, .04f), q.y + F(-.023f, .036f), q.z + F(-.046f, .036f), .02f, j % 3 == 0 ? cream : paper);
            }

            Flush(false);
        }

        static void WindowDetail()
        {
            Group("Alder Market | insulated window beads");
            Material glint = Glass("d4e1dd", .38f), deep = Glass("40504b", .47f);
            var reflected = Glass("ffecc3", .24f);
            for (int n = 0; n < 2760; ++n)
            {
                float x = 10.01f;
                float z = F(3.473f, 7.436f), y = F(.771f, 2.853f);
                float w = F(.0014f, .0076f);
                float l = w * F(1, 2.36f);
                Quad(V(x, y - l, z), V(x, y, z - w), V(x, y + l, z), V(x, y, z + w), deep);
                Quad(V(x + .002f, y - l * .7f, z), V(x + .002f, y - l * .2f, z - w * .83f), V(x + .002f, y + l * .16f, z - w * .62f), V(x + .002f, y, z + w * .173f), glint);
                if (n % 19 == 0)
                {
                    var start = V(x, y, z);
                    var h = Mathf.Min(2.84f - y, F(.036f, .314f));
                    for (int step = 0; step < 4; step++)
                    {
                        var end = start + V(0, h * .25f, F(-.005f, .005f));
                        var strip = V(0, 0, .0031f - step * .00043f);
                        Quad(start - strip, start + strip, end + strip, end - strip, deep);
                        start = end;
                    }
                }
            }

            // The lit strips reflect against the window near the fascia.
            for (int i = 0; i < 2; i++)
            {
                float z = 3.985f + i * 2.165f;
                B(10.012f, 2.304f, z, .002f, .02f, .644f, reflected, 1.25f);
            }

            Flush(false);
        }

        static void Verges()
        {
            Group("River Road | expansion joints, sand and windfall");
            var crack = M("564d40", "plain", .15f);
            var tawny = M("c9853a", "plain", .23f);
            var dry = M("ae6530", "plain", .34f);
            var russet = M("894423", "plain", .29f);
            var straw = M("b3a16a", "plain", .23f);
            var ivy = M("677345", "plain", .28f);
            // Recessed seams and occasional broken slab corners.
            foreach (float s in new[]
            {
                -1f,
                1f
            }

            )
            {
                B(4.677f * s, .15f, 24.8f, .012f, .008f, 65f, crack);
                for (int j = -2; j < 24; j++)
                {
                    float z = j * 2.5f;
                    B(6.088f * s, .1413f, z, 2.814f, .002f, .012f, crack);
                    B(4.59f * s, .151f, z, .18f, .003f, .016f, crack);
                    B(6.088f * s, .1415f, z + .009f, 2.814f, .001f, .004f, buff);
                    if (j % 3 == 0 || j == 1)
                    {
                        var p = V(4.688f * s, .143f, z + F(.19f, 1.9f));
                        for (int q = 0; q < 7; q++)
                        {
                            var b = p + V(s * F(.036f, .18f), 0, F(-.18f, .114f));
                            var d = V(0, 0, .0035f);
                            Quad(p - d, p + d, b + d, b - d, crack);
                            if (q % 3 == 0)
                                Tri(p - d, p + d, p + V(.205f * s, 0, -.161f), tea);
                            p = b;
                        }
                    }
                }
            }

            for (int j = 0; j < 83; j++)
            {
                float s = j % 3 == 0 ? 1 : -1;
                var z = j < 51 ? F(-1.44f, 10.04f) : F(10, 55);
                float edge = j % 3 == 1 ? 4.415f : j % 7 == 0 ? 4.762f : 7.388f;
                for (int k = 0; k < 13; k++)
                {
                    float x = s * (edge + F(-.38f, .14f));
                    float a = Mathf.Abs(x), y = a < 4.5f ? .012f : a < 4.686f ? .153f : .143f;
                    float zf = z + F(-.438f, .694f);
                    if (a > 7.479f || (a < 4.471f && Mathf.Abs(zf - 1.909f) < .35f))
                        continue;
                    float w = F(.013f, .076f), l = F(1.26f, 2.31f) * w;
                    Material m = k % 5 == 0 ? russet : k % 4 == 0 ? tawny : k % 7 == 0 ? ivy : k % 3 == 0 ? straw : dry;
                    Push(V(x, y, zf), V(0, F(0, 360), 0));
                    var tip = V(0, F(.006f, .024f), l * .635f);
                    var root = V(0, .001f, -l * .44f);
                    var mid = V(0, w * .174f, 0);
                    foreach (int t in new[]
                    {
                        -1,
                        1
                    }

                    )
                    {
                        var a1 = V(w * .45f * t, .003f, -l * .31f);
                        var a2 = V(w * .883f * t, .008f, l * .105f);
                        var a3 = V(w * .315f * t, .004f, l * .166f);
                        Tri(root, a1, mid, m);
                        Tri(mid, a1, a2, m);
                        Tri(mid, a2, a3, m);
                        Tri(mid, a3, tip, m);
                    }

                    if (k % 3 == 1)
                        Tri(V(-.003f, .007f, -l * .811f), root + V(.007f, .002f, 0), mid, tea);
                    Pop();
                }
            }

            for (int i = 0; i < 76; i++)
            {
                float x = -F(4.26f, 4.472f), z = F(-1.37f, 36.5f);
                var v = V(x, .012f, z);
                var end = v + V(F(-.028f, .057f), .012f, F(.105f, .381f));
                Rod(v, end, .004f, bark, 4);
                Rod(Vector3.Lerp(v, end, .72f), end + V(.077f, -.007f, -.026f), .003f, faded, 4);
            }

            Flush(false);
            Group("River Road | willowherb and shoulder grasses");
            for (int i = 0; i < 69; i++)
            {
                float s = i % 4 == 3 ? 1 : -1;
                float z = s < 0 ? F(1.48f, 17.811f) : F(26.4f, 48.04f);
                var foot = V(s * F(7.461f, 7.78f), .096f, z);
                float h = F(.32f, .914f);
                for (int j = 0; j < 29; j++)
                {
                    float a = F(0, 6.28f);
                    var v = V(Mathf.Cos(a), 0, Mathf.Sin(a));
                    var d = V(v.z, 0, -v.x) * F(.006f, .026f);
                    var p = foot + v * F(.001f, .08f);
                    var mid = p + h * (v * .12f + V(0, F(.18f, .411f), 0));
                    var tip = p + h * (v * F(.182f, .394f) + V(0, F(.238f, .622f), 0));
                    var m = j % 7 == 1 ? straw : j % 3 == 2 ? moss : leaf;
                    Quad(p - d, p + d, mid + d, mid - d, m);
                    Tri(mid - d, mid + d, tip, m);
                }

                if (i % 2 == 0)
                {
                    var head = foot + V(F(-.139f, .13f), h, F(-.13f, .13f));
                    Rod(foot, head, .006f, ivy, 5);
                    for (int n = 0; n < 10; n++)
                    {
                        var p = Vector3.Lerp(foot, head, .707f + n * .031f);
                        float a = n * 2.413f;
                        var arm = V(Mathf.Cos(a), 0, Mathf.Sin(a)) * .072f;
                        Tri(p, p + arm + V(.018f, .031f, .021f), p + arm + V(-.021f, .066f, -.019f), n % 3 == 0 ? cream : straw);
                    }
                }
            }

            Flush(false);
        }

        static void ForSale()
        {
            Group("River Road | clapboard homes and private gardens");
            for (int i = 0; i < 8; i++)
                Home(F(16.78f, 21.54f), 38 + i * 17f + (i % 3 - 1) * 1.23f, i);
            for (int i = 0; i < 9; i++)
                Home(-F(16.46f, 20.883f), -10 + i * 20 + (i % 3 - 1) * 1.55f, i + 1);
            Material paling = M("77604a", "wood", .29f);
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                for (int i = 0; i < 8; i++)
                {
                    float z = s > 0 ? 38 + i * 17f : -10 + i * 20;
                    float length = s > 0 ? 17 : 20;
                    float px = s * (8.84f + .571f * Mathf.Sin(i * 3.986f));
                    float h = F(1.005f, 1.475f);
                    if (i % 3 == 0 && s > 0)
                        h = .896f;
                    B(s * 11.3f, .085f, z, 6.018f, .077f, 1.362f, buff);
                    if (i >= 4)
                    {
                        B(px, h * .5f, z, .098f, h, length - .5f, paling);
                        continue;
                    }

                    for (int a = -1; a <= 1; a += 2)
                    {
                        B(px, .428f, z + a * (length * .25f + .382f), .085f, .071f, length * .5f - .764f, paling);
                        B(px, h - .194f, z + a * (length * .25f + .382f), .085f, .071f, length * .5f - .764f, paling);
                        for (float t = .84f; t < length * .5f; t += .154f)
                            B(px - .061f * s, h * .5f, z + a * t, .039f, h + F(-.05f, .05f), .146f, rng.Next(4) == 0 ? faded : paling, 0, 0, F(-1, 1));
                        for (float t = .86f; t < length * .5f; t += 2.081f)
                            B(px - .098f * s, h * .5f, z + a * t, .105f, h + .107f, .115f, tea);
                        for (int n = 0; n < 8; n++)
                        {
                            float t = z + F(1.435f, length * .431f) * a;
                            float x = s * F(8.027f, 8.647f);
                            float r = F(.156f, .628f);
                            Ball(V(x, r * .46f, t), V(r * 1.8f, r * 1.45f, r * 1.93f), rng.Next(3) == 0 ? moss : leaf, V(F(-7, 7), F(0, 90), 0));
                            if (i < 2)
                            {
                                for (int k = 0; k < 16; k++)
                                {
                                    float angle = F(0, 6.28f), radius = F(.3f, .9f) * r;
                                    float lx = x + Mathf.Sin(angle) * radius, lz = t + Mathf.Cos(angle) * radius;
                                    float y = .41f * r + Mathf.Sqrt(r * r - radius * radius) * .677f;
                                    Quad(V(lx - .07f, y, lz), V(lx, y + .122f, lz + .09f), V(lx + .07f, y + .09f, lz + .19f), V(lx + .121f, y + .01f, lz + .085f), rng.Next(2) == 0 ? moss : leaf);
                                }
                            }
                        }
                    }

                    if (i % 2 == 0)
                    {
                        B(s * 7.74f, .53f, z - 1.683f, .084f, 1.079f, .089f, faded);
                        B(s * 7.736f, 1.079f, z - 1.683f, .497f, .207f, .205f, zinc);
                        R(s * 7.48f, 1.18f, z - 1.683f, s * 7.982f, 1.18f, z - 1.683f, .106f, zinc, 12);
                        B(s * 7.675f, 1.218f, z - 1.79f, .05f, .166f, .021f, red);
                    }
                }
            }
        }

        static void Wire(Vector3 from, Vector3 to, float sag, float r)
        {
            Vector3 last = from;
            for (int i = 1; i <= 16; ++i)
            {
                float t = i / 16f;
                Vector3 point = Vector3.Lerp(from, to, t) + Vector3.down * (4 * t * (1 - t) * sag);
                Rod(last, point, r, rubber, 5);
                last = point;
            }
        }

        static void Street()
        {
            Group("River Road | timber distribution run and luminaires");
            // Utility poles on street edge. +Z is down the block towards the truss.
            for (int i = -1; i < 5; i++)
            {
                float x = 5.013f, z = 17.488f + i * 32.155f;
                R(x, -.25f, z, x, 10.016f, z, .126f, bark, 12);
                R(x, .01f, z, x, .81f, z, .137f, tea, 12);
                B(x, 9.612f, z, 3.063f, .153f, .132f, tea);
                foreach (int a in new[]
                {
                    -1,
                    1
                }

                )
                {
                    R(x, 8.677f, z, x + a * 1.072f, 9.607f, z, .022f, trim);
                    R(x + a * .239f, 7.04f, z, x + a * .239f, 7.693f, z, .167f, zinc, 12);
                    R(x + a * .239f, 7.683f, z, x + a * .239f, 7.728f, z, .182f, chrome, 12);
                    R(x + a * .239f, 7.715f, z, x + a * .239f, 7.909f, z, .033f, trim);
                    R(x, 7.181f, z, x + a * .233f, 7.181f, z, .069f, trim);
                    Wire(V(x + a * .236f, 7.908f, z), V(x + a * .451f, 9.869f, z), .432f, .013f);
                }

                for (int j = 0; j < 4; j++)
                {
                    float cx = x - 1.317f + j * .866f;
                    R(cx, 9.681f, z, cx, 9.892f, z, .044f, zinc);
                    for (int k = 0; k < 3; k++)
                        R(cx, 9.714f + .047f * k, z, cx, 9.742f + .047f * k, z, .067f, putty);
                    if (i < 4)
                        Wire(V(cx, 9.888f, z), V(cx, 9.888f, z + 32.155f), 1.102f + j * .051f, .012f);
                }

                for (int j = 0; j < 3; j++)
                {
                    float h = 5.663f + j * .394f;
                    R(x, h, z, x - .319f, h, z, .022f, zinc);
                    R(x, h - .037f, z, x, h + .037f, z, .137f, trim, 12);
                    if (i < 4)
                        Wire(V(x - .296f, h, z), V(x - .296f, h, z + 32.155f), .731f + j * .049f, .018f);
                }

                if (i > 0)
                    Wire(V(x - .296f, 5.638f, z), V(13.48f, 3.322f, z + 2.055f), .261f, .013f);
                R(x, 6.337f, z, x - 1.419f, 6.698f, z, .044f, zinc);
                R(x - 1.409f, 6.698f, z, x - 2.377f, 6.762f, z, .044f, zinc);
                R(x, 5.976f, z, x - 1.831f, 6.721f, z, .018f, zinc);
                Ball(V(x - 2.402f, 6.726f, z), V(.765f, .174f, .346f), zinc);
                Ball(V(x - 2.402f, 6.664f, z), V(.59f, .106f, .254f), cream);
                B(x - .127f, 2.142f, z, .024f, .313f, .162f, ochre);
                B(x - .145f, 2.148f, z, .017f, .176f, .136f, coal);
                if (i == 0)
                    Wire(V(x - .268f, 5.691f, z), V(9.894f, 4.122f, z + .36f), .269f, .013f);
            }

            Group("River Road | stormwater inlets, leaf fall and litter");
            foreach (float z in new[]
            {
                1.909f,
                25.92f,
                56.91f,
                85.19f,
                120.78f
            }

            )
            {
                foreach (float x in new[]
                {
                    -4.202f,
                    4.202f
                }

                )
                {
                    B(x, .008f, z, .481f, .012f, .777f, trim);
                    B(x, .016f, z, .414f, .007f, .705f, ink);
                    for (int i = 0; i < 6; i++)
                        B(x - .177f + i * .071f, .022f, z, .017f, .017f, .709f, zinc);
                    for (int i = -1; i <= 1; i++)
                        B(x, .026f, z + i * .269f, .433f, .017f, .022f, trim);
                }
            }

            for (int j = 0; j < 960; ++j)
            {
                float x = F(3.527f, 7.394f);
                if (x < 4.244f && j % 4 > 0)
                    x = F(4.223f, 4.457f);
                if (rng.Next(3) != 0)
                    x = -x;
                float z = j < 620 ? F(-3, 28) : F(28, 108);
                float y = Mathf.Abs(x) > 4.5f ? .144f : .006f;
                if (Mathf.Abs(x + 6.551f) < .75f && Mathf.Abs(z) < 1.47f)
                    continue;
                Material m = j % 7 == 0 ? ochre : j % 3 == 0 ? cedar : j % 4 == 0 ? leaf : faded;
                float r = F(.021f, .083f);
                Push(V(x, y, z), V(0, F(0, 360), 0));
                Quad(V(0, .001f, -r), V(-r * .68f, .008f, -r * .44f), V(-r * .78f, .002f, r * .233f), V(0, .007f, r), m);
                Quad(V(0, .001f, -r), V(r * .517f, .002f, -r * .34f), V(r * .776f, .006f, r * .425f), V(0, .007f, r), m);
                if (j < 260)
                    R(0, .002f, -r * 1.314f, 0, .008f, 0, .0015f, tea, 4);
                Pop();
            }
        }
    }
}
