using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;

namespace Alder
{
    public static partial class BanksBuilder
    {
        // Parallel-transport a frame down the branch so bark runs with the
        // grain even at the elbow of a root. A flared butt grows into the bank.
        static void Stem(Geo g, Material wood, Material cut, float radius, float tip, int sides, params Vector3[] path)
        {
            int start = g.points.Count, stride = sides + 1;
            Vector3 axis = (path[1] - path[0]).normalized;
            var edge = Vector3.Cross(axis, Abs(axis.y) > .9f ? Vector3.forward : Vector3.up).normalized;
            float run = 0;
            for (int j = 0; j < path.Length; j++)
            {
                float t = j / (path.Length - 1f);
                if (j > 0) run += Vector3.Distance(path[j], path[j - 1]);
                var nextAxis = (path[Min(path.Length - 1, j + 1)] - path[Max(0, j - 1)]).normalized;
                edge = Quaternion.FromToRotation(axis, nextAxis) * edge;
                axis = nextAxis;
                var across = Vector3.Cross(axis, edge);
                float r = Lerp(radius, tip, Pow(t, .77f));
                for (int i = 0; i <= sides; i++)
                {
                    float a = Tau * i / sides;
                    float rib = 1 + .064f * Sin(a * 3 + .35f * j) + .095f * Sin(a * 5 - .23f * j) * (1 - t);
                    var p = path[j] + (edge * Cos(a) + across * Sin(a)) * (r * rib);
                    if (cut && j == path.Length - 1) p += axis * (.32f * r * Sin(a * 4 + .6f));
                    int k = g.P(p, i / (float)sides, run * .71f);
                    if (i > 0 && j > 0) g.Q(k - stride - 1, k - stride, k, k - 1, wood);
                }
            }
            if (!cut) return;
            for (int j = 0; j < 2; j++)
            {
                int root = start + (j == 0 ? 0 : (path.Length - 1) * stride);
                int center = g.P(j == 0 ? path[0] : path[path.Length - 1], .43f, .51f);
                for (int k = 0; k <= sides; k++)
                {
                    float a = Tau * k / sides;
                    int id = g.P(g.points[root + k], .43f + Cos(a) * .24f, .51f + Sin(a) * .22f);
                    if (k == 0) continue;
                    if (j == 0) g.T(center, id, id - 1, cut);
                    else g.T(center, id - 1, id, cut);
                }
            }
        }

        static void Leaf(Geo g, Material leaf, Vector3 p, Vector3 reach, float width, float fold)
        {
            var across = Vector3.Cross(Vector3.up, reach).normalized * width;
            var mid = p + reach * .46f + Vector3.up * fold;
            var nod = Vector3.up * (width * .23f);
            int a = g.P(p, .45f, .17f), b = g.P(mid - across, .18f, .47f);
            int rib = g.P(mid + nod, .45f, .47f), c = g.P(mid + across, .72f, .47f);
            int d = g.P(p + reach * .78f - across * .68f + nod, .25f, .69f);
            int e = g.P(p + reach * .78f + across * .68f + nod, .65f, .69f);
            int end = g.P(p + reach, .45f, .88f);
            g.T(a, b, rib, leaf); g.T(a, rib, c, leaf);
            g.Q(b, d, end, rib, leaf); g.Q(rib, end, e, c, leaf);
        }

        sealed partial class Library
        {
            public readonly Shape[] woodfall = new Shape[6], undergrowth = new Shape[7], alder = new Shape[5], fir = new Shape[3];
            public readonly Material spray = M("a1bcaa", "twig", .42f);

            void MakeFlora()
            {
                var rng = new Random(1809215);
                for (int n = 0; n < woodfall.Length; n++) woodfall[n] = Fallen(rng, n);
                for (int n = 0; n < undergrowth.Length; n++) undergrowth[n] = Verge(rng, n);
                for (int n = 0; n < alder.Length; n++) alder[n] = Alder(rng, n);
                for (int n = 0; n < fir.Length; n++) fir[n] = Fir(rng, n);
            }

            Shape Fallen(Random rng, int id)
            {
                var g = new Geo();
                float r = R(rng, .143f, .239f), tilt = R(rng, -.087f, .11f);
                var a = V(-2.14f, r * .69f, 0);
                var b = V(-.68f, r * .84f, .093f);
                var c = V(.71f, r * .76f, -.017f);
                var d = V(2.06f, r * .51f, tilt);
                Stem(g, id % 3 == 0 ? wood : bark, heart, r, r * .58f, 13, a, b, c, d);
                // Weathered crown, snapped branch pegs, growth flare and an
                // asymmetric root fan. Drift is oriented with the local flow.
                for (int j = 0; j < 9; j++)
                {
                    var p = Vector3.Lerp(a, d, R(rng, .06f, .95f));
                    p.z += .04f;
                    float angle = R(rng, -1.24f, 1.34f);
                    var outwards = V(R(rng, .13f, .39f), Cos(angle) * .38f, Sin(angle) * .49f);
                    var elbow = p + outwards * R(rng, .43f, 1.13f);
                    var point = elbow + outwards * .4f + V(.06f, -.13f, .05f);
                    Stem(g, bark, heart, r * .29f, r * .116f, 6, p, elbow, point);
                    if (j % 3 == 1)
                        Stem(g, wood, null, .026f, .008f, 4, elbow, point + V(.13f, .074f, -.21f), point + V(.31f, -.035f, -.34f));
                }
                int roots = id % 2 == 0 ? 9 : 4;
                for (int j = 0; j < roots; j++)
                {
                    float angle = j * Tau / roots;
                    var spread = V(R(rng, -.41f, -.26f), Cos(angle) * .38f, Sin(angle) * .52f);
                    Vector3 p = a + spread * .78f, q = a + spread * 1.46f + V(.051f, -.061f, .094f);
                    Stem(g, bark, heart, .094f, .022f, 7, a, p, q, q + V(-.197f, .116f, .101f));
                    Stem(g, wood, null, .035f, .006f, 4, p, q + V(.018f, -.175f, -.201f), q + V(.17f, -.234f, -.21f));
                }
                for (int j = 0; j < 11; j++)
                {
                    float angle = R(rng, 0, Tau);
                    var p = V(R(rng, -1.88f, 1.53f), .008f, R(rng, -.44f, .62f));
                    Leaf(g, j % 3 == 0 ? reed : litter, p, Dir(angle) * R(rng, .09f, .228f), .051f, .021f);
                }
                return g.Make("Cedar wrack • broken crown " + (id + 1));
            }

            void Rosette(Geo g, Random rng, Vector3 center, float height, int count)
            {
                for (int j = 0; j < count; j++)
                {
                    float a = j * Tau / count + R(rng, -.17f, .19f);
                    float len = R(rng, .49f, .94f) * height, bow = R(rng, .98f, 1.62f);
                    float end = R(rng, .17f, .69f);
                    var reach = Dir(a) * len;
                    var side = Dir(a + PI * .5f) * (height * .097f);
                    int last = 0;
                    for (int k = 0; k <= 5; k++)
                    {
                        float t = k * .2f;
                        var p = center + reach * t + Vector3.up * (height * t * (bow * (1 - t) + end));
                        var skew = side + Vector3.up * (side.magnitude * .33f * Sin(t * PI + j));
                        int l = g.P(p - skew, .069f, .041f + .882f * t);
                        int r = g.P(p + skew, .253f, .041f + .882f * t);
                        if (k > 0) g.Q(last, last + 1, r, l, fern);
                        last = l;
                    }
                }
            }

            Shape Verge(Random rng, int id)
            {
                var g = new Geo();
                for (int j = 0; j < 5; j++)
                {
                    var root = V(R(rng, -1.61f, 1.61f), -.121f, R(rng, -.51f, .65f));
                    float size = R(rng, .36f, 1.13f);
                    if (j == 0 || (j < 3 && id % 2 == 0)) Rosette(g, rng, root, size * 1.21f, 12);
                    for (int i = 0; i < 19; i++)
                    {
                        float a = R(rng, 0, Tau);
                        var h = Dir(a) * R(rng, .08f, .39f) * size;
                        var p = root + h * .41f;
                        var span = Dir(a + PI * .5f) * R(rng, .011f, .029f);
                        var knee = p + h * .32f + Vector3.up * (.416f * size);
                        var q = p + h + Vector3.up * R(rng, .26f, .84f) * size;
                        int v0 = g.P(p - span, 0, 0), v1 = g.P(p + span, .31f, 0);
                        int v2 = g.P(knee + span * .53f, .25f, .49f), v3 = g.P(knee - span * .53f, .07f, .49f);
                        int v4 = g.P(q, .152f, .93f);
                        var material = i % 7 == 0 ? reed : grass;
                        g.Q(v0, v1, v2, v3, material);
                        g.T(v2, v4, v3, material);
                    }
                    for (int i = 0; i < 9; i++)
                    {
                        var p = root + Vector3.up * .116f + Dir(i * 2.4f) * R(rng, .11f, .63f);
                        float h = R(rng, .08f, .41f);
                        Leaf(g, i % 4 == 0 ? litter : foliage, p,
                            Dir(i * 2.4f) * R(rng, .118f, .29f) + Vector3.up * h, .069f, h * .34f);
                    }
                }
                return g.Make("Sword fern, sedge and salal • mat " + (id + 1));
            }

            void Flare(Geo g, Random rng, int count, float scale)
            {
                for (int j = 0; j < count; j++)
                {
                    float a = Tau * j / count + R(rng, -.26f, .26f);
                    var dir = Dir(a) * scale;
                    var root = Vector3.up * (scale * .57f);
                    var foot = dir * .38f + Vector3.up * (.113f * scale);
                    var reach = dir * R(rng, .68f, 1.08f) + Dir(a + .95f) * .21f;
                    var hook = reach + Dir(a - .45f) * (.36f * scale) - Vector3.up * .24f;
                    Stem(g, bark, null, .162f * scale, .018f * scale, 7, root, foot, reach, hook);
                    Stem(g, bark, null, .061f * scale, .009f * scale, 5, foot, reach + Dir(a + 1.62f) * .24f,
                        reach + Dir(a + .91f) * .53f - Vector3.up * .159f);
                }
            }

            Shape Alder(Random rng, int id)
            {
                var g = new Geo();
                Flare(g, rng, 6, .72f);
                for (int j = 0; j < 3; j++)
                {
                    float a = j * Tau / 3 + R(rng, -.53f, .53f), h = R(rng, 2.13f, 3.41f);
                    var splay = Dir(a) * R(rng, .42f, 1.37f);
                    var basePt = V(0, -.45f, 0);
                    var tip = splay + Vector3.up * h;
                    var bend = splay * .37f + Vector3.up * (.61f * h);
                    Stem(g, bark, null, .098f, .012f, 7, basePt, splay * .12f + Vector3.up * .38f, bend, tip);
                    for (int k = 0; k < 8; k++)
                    {
                        var twig = Vector3.Lerp(bend, tip, k / 7f);
                        var dir = Dir(k * 2.39996f + a);
                        var end = twig + dir * R(rng, .46f, 1.19f) + Vector3.up * R(rng, .01f, .59f);
                        var elbow = Vector3.Lerp(twig, end, .45f) + Vector3.up * .135f;
                        Stem(g, bark, null, .024f, .005f, 4, twig, elbow, end);
                        for (int l = 0; l < 13; l++)
                        {
                            float u = .13f + .87f * l / 12;
                            var start = u < .45f ? Vector3.Lerp(twig, elbow, u / .45f) : Vector3.Lerp(elbow, end, (u - .45f) / .55f);
                            float b = k * 2.39996f + a + (l % 2 == 0 ? 1 : -1) * R(rng, .44f, 1.47f);
                            var span = Dir(b) * R(rng, .14f, .32f) + Vector3.up * R(rng, -.13f, .083f);
                            Leaf(g, id == 4 && l % 3 == 0 ? reed : l % 3 == 0 ? grass : foliage, start, span,
                                R(rng, .049f, .095f), R(rng, .031f, .096f));
                        }
                    }
                }
                Rosette(g, rng, V(.26f, -.09f, -.18f), .84f, 9);
                return g.Make("Red alder • coppice and roots " + (id + 1));
            }

            void Fan(Geo g, Vector3 root, Vector3 reach, Vector3 side, bool narrow)
            {
                float u = narrow ? .182f : .604f;
                float v = narrow ? .678f : .161f;
                float width = narrow ? .254f : .391f;
                float height = narrow ? .312f : .424f;
                var elbow = root + reach * .5f + Vector3.up * (.057f * reach.magnitude);
                int a = g.P(root - side, u, v), b = g.P(root + side, u + width, v);
                int c = g.P(elbow + side, u + width, v + height * .5f), d = g.P(elbow - side, u, v + height * .5f);
                int e = g.P(root + reach - side, u, v + height), f = g.P(root + reach + side, u + width, v + height);
                g.Q(a, b, c, d, spray); g.Q(d, c, f, e, spray);
            }

            Shape Fir(Random rng, int id)
            {
                var g = new Geo();
                float h = R(rng, 9.9f, 13.19f);
                var tilt = Dir(id * 2.23f) * R(rng, .27f, .84f);
                var path = new Vector3[10];
                for (int j = 0; j < path.Length; j++)
                {
                    float t = j / (path.Length - 1f);
                    path[j] = Vector3.up * Lerp(-1.51f, h, t) + tilt * (t * t);
                }
                Stem(g, bark, null, .452f, .034f, 15, path);
                Flare(g, rng, 10, 1.33f);
                for (int j = 0; j < 49; j++)
                {
                    float t = (j + .39f) / 49;
                    float angle = j * 2.39996f + R(rng, -.32f, .31f);
                    var dir = Dir(angle);
                    var side = Dir(angle + PI * .5f);
                    float length = Lerp(3.04f, .34f, t * t) * R(rng, .72f, 1.14f);
                    float y = Lerp(1.99f, h, t);
                    var p = Vector3.up * y + tilt * Pow((y + 1.51f) / (h + 1.51f), 2);
                    var q = p + dir * (.5f * length) + Vector3.down * (.13f * length);
                    var tip = p + dir * length + Vector3.down * (.34f * length);
                    Stem(g, bark, null, .047f * (1.29f - .64f * t), .009f, 5, p, q, tip);
                    for (int k = 0; k < 8; k++)
                    {
                        float u = .13f + k * .112f;
                        var branch = u < .5f ? Vector3.Lerp(p, q, u * 2) : Vector3.Lerp(q, tip, 2 * u - 1);
                        var spread = side * (k % 2 == 0 ? 1 : -1);
                        var reach = (dir * .49f + spread * (.45f - u * .22f) - Vector3.up * R(rng, .23f, .59f))
                            * Lerp(.53f, 1.39f, length / 3);
                        var cross = Vector3.Cross(Vector3.up, reach).normalized;
                        float size = .43f * reach.magnitude;
                        Fan(g, branch, reach, cross * size, k % 2 == 0);
                        Fan(g, branch + reach * .12f, reach * .86f + Vector3.down * .136f,
                            (cross * .52f + Vector3.up * .63f) * size, k % 2 == 1);
                    }
                }
                return g.Make("Douglas fir • storm-bent river fringe " + (id + 1));
            }
        }

        static void Conifer(Cell c, Library lib, Random rng, Vector3 p, float size)
        {
            var tree = c.Plant(Pick(rng, lib.fir), p, Quaternion.Euler(0, R(rng, 0, 360), 0), Vector3.one * size);
            var trunk = tree.gameObject.AddComponent<CapsuleCollider>();
            trunk.center = V(0, 2.34f, 0); trunk.radius = .277f; trunk.height = 5.96f;
        }

        static void Dress(Cell c, Library lib, Strip strip, int x0, Random rng)
        {
            bool south = strip.side < 0;
            bool Clear(float x) => Abs(x) < 10.9f || (south && (Abs(x + 18) < 3.1f || Abs(x - 35) < 3.5f));
            for (int i = 0; i < 3; i++)
            {
                float x = x0 + R(rng, 1, Patch - 1);
                if (Clear(x)) continue;
                float d = i == 0 ? R(rng, 1.05f, 2.1f) : R(rng, 2.9f, 9.47f);
                var p = strip.AtMargin(x, d, out var n);
                if (n.y < .59f) continue;
                float scale = R(rng, .57f, 1.31f);
                c.Plant(Pick(rng, lib.woodfall), p - .053f * n, Follow(strip, x, n, R(rng, -29.2f, 22)),
                    Vector3.one * scale, true);
            }
            for (int i = 0; i < 10; i++)
            {
                float x = x0 + R(rng, 0, Patch);
                float d = R(rng, 2.34f, 13.5f);
                if (Abs(x) < 8 && d > 6.4f) continue;
                var p = strip.AtMargin(x, d, out var n);
                float s = R(rng, .8f, 1.51f);
                c.Plant(Pick(rng, lib.undergrowth), p - .037f * n, Follow(strip, x, n, R(rng, -34, 32)),
                    Vector3.one * s, false, true);
            }
            for (int i = 0; i < 5; i++)
            {
                float x = x0 + R(rng, 0, Patch);
                if (Clear(x)) continue;
                var p = strip.AtMargin(x, R(rng, 4.1f, 15.6f), out var n);
                if (n.y < .36f) continue;
                float s = R(rng, .76f, 1.41f);
                c.Plant(Pick(rng, lib.alder), p - .082f * n,
                    Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, n, .31f)) * Quaternion.Euler(0, R(rng, 0, 360), 0),
                    Vector3.one * s);
            }
            for (int i = 0; i < 3; i++)
            {
                float x = x0 + R(rng, 0, Patch);
                if (Clear(x) || south && Abs(x - 39.4f) < 3.25f) continue;
                float z = River(x) + strip.side * R(rng, 42.3f, 52.15f);
                var p = strip.At(x, z, out var n);
                if (n.y < .42f) continue;
                Conifer(c, lib, rng, p, R(rng, .69f, 1.35f));
            }
            if (south && x0 == 0)
            {
                // A young fir rooted on the lip frames the east-bank view.
                var p = strip.At(39.21f, 170.72f, out var n);
                Conifer(c, lib, rng, p, 1.09f);
                c.Plant(lib.undergrowth[2], strip.At(38.85f, 171.48f, out n),
                    Follow(strip, 38.85f, n, -9), Vector3.one * 1.16f, false, true);
            }
        }
    }
}
