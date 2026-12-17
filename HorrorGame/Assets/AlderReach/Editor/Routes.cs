using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.Builder;

namespace Alder
{
    public static partial class Landscape
    {
        struct Sample
        {
            public Vector3 p;
            public float width;
        }

        static Dictionary<Vector2Int, List<Sample>> traces;
        static Vector2Int Cell(float x, float z) => new Vector2Int(FloorToInt(x / 16), FloorToInt(z / 16));
        static float Height(float x, float z)
        {
            float h = Natural(x, z);
            if (!traces.TryGetValue(Cell(x, z), out var list))
                return h;
            float sum = 0, y = 0, k = 0;
            foreach (var s in list)
            {
                float dx = x - s.p.x, dz = z - s.p.z, d2 = dx * dx + dz * dz;
                if (d2 > 196)
                    continue;
                float d = Sqrt(d2), w = 1 / (1 + d2 * d2 * .032f);
                sum += w;
                y += w * s.p.y;
                k = Max(k, S(s.width + 9, s.width + 2.1f, d));
            }

            return sum > 0 ? Lerp(h, y / sum - .175f, k) : h;
        }

        static bool OnTrail(float x, float z)
        {
            if (!traces.TryGetValue(Cell(x, z), out var list))
                return false;
            foreach (var s in list)
                if ((s.p - V(x, s.p.y, z)).sqrMagnitude < (s.width + 1) * (s.width + 1))
                    return true;
            return false;
        }

        static void Trace(string name, float width, Material mat, params Vector3[] keys)
        {
            Group(name);
            var path = new List<Vector3>();
            for (int j = 1; j < keys.Length; j++)
            {
                var a = keys[Max(0, j - 2)];
                var b = keys[j - 1];
                var c = keys[j];
                var d = keys[Min(j + 1, keys.Length - 1)];
                int count = CeilToInt(Vector3.Distance(b, c) / 1.5f);
                for (int k = 0; k < count; k++)
                {
                    float u = k / (float)count;
                    var p = .5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u);
                    path.Add(p);
                    if (k % 2 != 0)
                        continue;
                    var index = Cell(p.x, p.z);
                    for (int x = -1; x <= 1; x++)
                        for (int z = -1; z <= 1; z++)
                        {
                            var id = index + new Vector2Int(x, z);
                            if (!traces.TryGetValue(id, out var list))
                                traces[id] = list = new List<Sample>();
                            list.Add(new Sample { p = p, width = width });
                        }
                }
            }

            path.Add(keys[keys.Length - 1]);
            Vector3 left = default, right = default;
            float v = 0;
            for (int i = 0; i < path.Count; i++)
            {
                var p = path[i];
                var side = Vector3.Cross(Vector3.up, path[Min(i + 1, path.Count - 1)] - path[Max(0, i - 1)]).normalized;
                float r = width * (1 + (N(p.x * .21f, p.z * .21f) - .5f) * .11f);
                var l = p - side * r;
                var b = p + side * r;
                if (i > 0)
                {
                    float len = Vector3.Distance(p, path[i - 1]);
                    Panel(left, l, b, right, mat, v, 0, len * .33f, r * .66f);
                    Panel(left - Vector3.up * 1.5f, l - Vector3.up * 1.5f, l, left, mat, v, 0, len * .33f, .5f);
                    Panel(right, b, b - Vector3.up * 1.5f, right - Vector3.up * 1.5f, mat, v, 0, len * .33f, .5f);
                    v += len * .33f;
                }

                left = l;
                right = b;
            }

            Flush();
        }

        static void Routes()
        {
            traces = new Dictionary<Vector2Int, List<Sample>>();
            var grit = M("867766", "gravel", .56f);
            var trail = M("6b543a", "dirt", .49f);
            Trace("Hall drive", 2.8f, grit, V(-32, .032f, -78), V(-79, .025f, -78), V(-111, 2, -92), V(-142, 7, -121), V(-171, 11.02f, -132));
            Trace("Fern Creek approach", 1.18f, trail, V(-185, 11.026f, -120), V(-214, 13, -106), V(-235, 16, -108), V(-264, 22, -133), V(-303.1f, 27.05f, -148));
            Trace("Hemlock trail", 1.05f, trail, V(-354.85f, 27.04f, -145.6f), V(-390, 38, -162), V(-413, 43, -237), V(-476, 50, -286), V(-499, 66, -338), V(-575, 79, -365), V(-660, 91, -394), V(-721, 113, -466), V(-712, 132, -551), V(-662, 149, -591), V(-624, 149, -580), World(5, V(3, -.25f, -3)));
            Trace("Logging spur", 3.2f, grit, World(6, V(.5f, .02f, -12)), V(-43, 1, 427), V(-13, .6f, 431), V(RoadX(432), .08f, 432));
            Trace("North Spur access", 2.16f, grit, V(RoadX(589), .07f, 589), V(-182, 14, 596), V(-277, 23, 622), V(-357, 46, 628), V(-478, 65, 588), V(-563, 86, 543), V(-669, 104, 512), V(-752, 120, 560), V(-774, 141, 687), V(-725, 158, 764), V(-654, 177, 747), World(7, V(0, .01f, -8)));
            Trace("Pump service trail", 1.42f, grit, V(RoadX(498), .1f, 498), V(63, 10, 502), V(146, 20, 530), V(223, 23, 572), V(320, 28, 642), V(390, 26, 731), V(473, 21, 760), V(484, 11, 725), World(8, V(0, .03f, -2)));
            Trace("Forest service road", 3.85f, M("625f58", "asphalt", .63f), V(RoadX(-286), .07f, -286), V(161, 4, -286), V(226, 11, -302), V(322, 19, -280), V(397, 26, -314), V(449, 31, -357), World(9, V(RangerX(50), 0, 50)));
            Trace("South approach", 3.85f, M("625f58", "asphalt", .63f), World(9, V(RangerX(-22), 0, -22)), V(605, 31, -405), V(686, 42, -475), V(762, 56, -498), V(813, 77, -556), V(833, 98, -657));
        }

        static void Banks()
        {
            var stone = M("73766d", "rock", .48f);
            var moss = M("49503b", "rock", .34f);
            for (int j = -1; j <= 1; j += 2)
            {
                for (int k = -4; k < 4; k++)
                {
                    Group("Alder River / bank " + j + " · " + k);
                    for (int i = 0; i < 98; i++)
                    {
                        float x = k * 100 + R(0, 100), z = River(x) + j * R(37, 58);
                        if (Abs(x) < 8)
                            continue;
                        float y = Height(x, z);
                        float sz = R(1.1f, 3.9f);
                        var p = V(x, y - .22f, z);
                        if (y < -7.9f)
                            continue;
                        Ball(p, V(sz * 1.45f, sz * .8f, sz), i % 3 == 0 ? stone : moss, V(R(-30, 30), R(0, 360), R(-30, 30)));
                        if (y > -5.95f && i % 3 == 1)
                            Fern(p + V(0, .4f * sz, 0), R(.55f, 2.45f));
                        if (y > -1 && i % 3 == 1 && Abs(x) > 23)
                            Tree(p, R(6, 16), 1);
                    }

                    Flush(false);
                }
            }
        }
    }
}
