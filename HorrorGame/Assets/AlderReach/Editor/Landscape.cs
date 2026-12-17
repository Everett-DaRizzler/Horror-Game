using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.Builder;

namespace Alder
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Landscape
    {
        static System.Random random;
        static float R(float a, float b) => a + (float)random.NextDouble() * (b - a);
        static void Road(float z0, float z1)
        {
            float z = (z0 + z1) * .5f, l = z1 - z0;
            var asphalt = M("575655", "asphalt", .285f);
            var curb = M("928b7f", "concrete", .36f);
            var cement = M("797568", "concrete", .28f);
            var paint = M("b18234", "paint", .44f);
            Box(V(0, -.12f, z), V(9, .24f, l), asphalt);
            foreach (int j in new[]
            {
                -1,
                1
            }

            )
            {
                Box(V(j * .114f, .004f, z), V(.106f, .005f, l), paint);
                Box(V(j * 4.21f, .003f, z), V(.09f, .005f, l), curb);
                for (float t = z0; t < z1; t += 2.5f)
                {
                    if (Abs(t + 1.25f + 77) < 3.45f || Abs(t + 1.25f + 31) < 3.45f)
                        continue;
                    Box(V(j * 6, -.04f, t + 1.25f), V(3, .31f, 2.5f), cement);
                    Box(V(j * 4.59f, .08f, t + 1.25f), V(.18f, .14f, 2.485f), curb);
                    Box(V(j * 6.09f, .13f, t + 1.25f), V(2.815f, .02f, 2.476f), curb);
                }
            }
        }

        static Quaternion[] inv;
        static Vector3 Loc(int i, float x, float z) => inv[i] * (V(x, 0, z) - origins[i]);
        static float N(float x, float z) => PerlinNoise(x + 431.425f, z + 211.872f);
        static float S(float min, float max, float x) => SmoothStep(0, 1, InverseLerp(min, max, x));
        static float Hill(float x, float z, float w) => Exp(-(x * x + z * z) / (w * w));
        static float River(float x) => 220 + Sin(x * .009f) * 68 * S(30, 245, Abs(x)) + Sin(x * .026f) * 13 * S(150, 450, Abs(x));
        static float RoadX(float z) => 20 * S(310, 430, z) - 98 * S(430, 618, z) + 76 * S(-100, -290, z);
        static float RangerX(float z) => 6.3f + 1.37f * S(5, 0, z) - .56f * z + 7 * Sin((z - 3) * .114f) * S(5, 34, z);
        static float Natural(float x, float z)
        {
            float d = Max(Abs(x), Abs(z)), r = Abs(z - River(x));
            float noise = N(x * .004f, z * .004f), fine = N(x * .025f, z * .025f);
            float h = 4 + Abs(x) * .017f + noise * 16 + fine * 2 + 132 * Hill(x + 627, z + 548, 175) + 159 * Hill(x + 645, z - 692, 180) + 34 * Hill(x - 582, z + 400, 205) + 32 * Hill(x + 360, z + 160, 130);
            h += S(305, 780, d) * (noise * 48 + N(x * .002f, z * .002f) * 70 - 27);
            h += S(660, 1410, d) * (35 + N(x * .0014f, z * .0014f) * 252 + noise * 64 + fine * 9) + S(1220, 2160, d) * 165;
            h = Lerp(-.065f, h, S(0, 125, Max(Abs(x) - 74, Abs(z) - 182)));
            h = Lerp(h, -.05f, S(105, 10, Abs(x - RoadX(z))) * S(-670, -385, z) * S(1100, 585, z));
            h = Lerp(h, Min(h, 2 + fine * 2), S(312, 85, Abs(x)) * S(371, 160, Abs(z - 30)));
            h = Lerp(h, -9 + fine, S(52 + 9 * fine, 34 + 8 * noise, r));
            for (int i = 3; i < 10; i++)
            {
                if (Abs(x - origins[i].x) > 206 || Abs(z - origins[i].z) > 206)
                    continue;
                Vector3 p = Loc(i, x, z);
                float u = p.x, v = p.z, b = Max(Abs(u), Abs(v)), ht = 0, blend = 1;
                switch (i)
                {
                    case 3:
                        ht = -.28f + Max(0, v) * S(10, 26, u) * .15f;
                        blend = S(23, 77, b);
                        break;
                    case 4:
                        ht = -.12f - 3.2f * S(26, 22, b);
                        blend = S(30, 74, b);
                        break;
                    case 5:
                        ht = -.43f - Max(0, v - 2) * .86f;
                        blend = S(70, 200, b);
                        break;
                    case 6:
                        ht = -.08f;
                        blend = S(40, 90, Max(Abs(u), Abs(v - 28) * .72f));
                        break;
                    case 7:
                        ht = -.11f - Min(123, Sqrt(Pow(Max(0, -u - 2) * 1.17f, 2) + Pow(Max(0, v - 20) * .89f, 2)));
                        blend = S(64, 190, b);
                        break;
                    case 8:
                        ht = -2.6f + S(1, 14, Max(u - 1, -16 - u, v - 10, -v - 18)) * (14 + fine * 7);
                        blend = S(24, 81, b);
                        break;
                    case 9:
                        ht = -.13f;
                        blend = S(51, 112, b);
                        break;
                }

                h = Lerp(origins[i].y + ht, h, Max(blend, S(148, 202, Max(Abs(x - origins[i].x), Abs(z - origins[i].z)))));
            }

            return h;
        }

        static void Tile(float x, float z, float size, int n, Material m, int site = -1)
        {
            int stride = n + 1;
            var pts = new Vector3[stride * stride];
            var uv = new Vector2[pts.Length];
            var tr = new int[n * n * 6];
            int k = 0;
            for (int j = 0; j <= n; j++)
                for (int i = 0; i <= n; i++)
                {
                    float u = x + i * size / n, v = z + j * size / n;
                    var p = site < 0 ? V(u, 0, v) : World(site, V(u, 0, v));
                    float h = Height(p.x, p.z);
                    if (site >= 0)
                        h += .035f + .028f * N(u * .63f, v * .73f) - S(36, 50, Max(Abs(u), Abs(v))) * .39f;
                    int id = i + j * stride;
                    pts[id] = V(p.x, h, p.z);
                    uv[id] = new Vector2(p.x, p.z) / (site >= 0 ? 3.4f : 14);
                    if (i < n && j < n)
                    {
                        tr[k++] = id;
                        tr[k++] = id + stride;
                        tr[k++] = id + 1;
                        tr[k++] = id + 1;
                        tr[k++] = id + stride;
                        tr[k++] = id + stride + 1;
                    }
                }

            var mesh = new Mesh
            {
                name = "Valley floor " + x + " • " + z
            };
            mesh.vertices = pts;
            mesh.uv = uv;
            mesh.triangles = tr;
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            Save(mesh);
            var go = new GameObject(mesh.name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            if (site >= 0 || Max(Abs(x), Abs(z)) <= 1024)
                go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        static void Slopes()
        {
            var land = M("273932", "grass", .17f);
            var soil = M("324132", "grass", .285f);
            for (int x = -4; x < 4; x++)
                for (int z = -4; z < 4; z++)
                    Tile(x * 512, z * 512, 512, (x >= -2 && x <= 1 && z >= -2 && z <= 1) ? 128 : 32, land);
            foreach (int i in new[]
            {
                3,
                5,
                6,
                7,
                8,
                9
            }

            )
                Tile(-50, -50, 100, 100, soil, i);
            var river = M("687879", "water", .855f, .09f);
            Group("Alder River · wind chop");
            for (int i = -160; i < 160; i++)
            {
                float x = i * 10;
                float a = River(x), b = River(x + 10);
                Panel(V(x, -6.5f, a - 43), V(x, -6.5f, a + 43), V(x + 10, -6.5f, b + 43), V(x + 10, -6.5f, b - 43), river, 0, x * .45f, 6.5f, 4.5f);
            }

            Flush(false);
            Group("River Road");
            Road(-115, 170);
            Road(270, 309);
            Flush();
            Group("Approaches");
            for (int side = -1; side <= 1; side += 2)
            {
                float a = side < 0 ? -115 : 309;
                for (int j = 0; j < 55; j++)
                {
                    float z = a + side * j * 6, z2 = z + side * 6;
                    float x = RoadX(z), x2 = RoadX(z2);
                    float y = Height(x, z) + .075f, y2 = Height(x2, z2) + .075f;
                    Quad(V(x - 4.5f, y, z), V(x + 4.5f, y, z), V(x2 + 4.5f, y2, z2), V(x2 - 4.5f, y2, z2), M("605e57", "asphalt", .55f));
                    for (int q = -1; q < 2; q += 2)
                        Beam(V(x + .12f * q, y + .012f, z), V(x2 + .12f * q, y2 + .012f, z2), .012f, .095f, M("dea143", "paint"));
                }
            }

            Flush();
        }

        static Material[] fir, twigs;
        static Material bark, frond;
        static void Tree(Vector3 p, float h, int lod)
        {
            float angle = R(0, PI), w = h * R(.19f, .32f);
            var m = fir[random.Next(fir.Length)];
            p.y -= h * (lod == 0 ? .137f : .046f);
            for (int j = 0; j < (lod == 0 ? 2 : 3); j++)
            {
                float a = angle + j * PI / (lod == 0 ? 2 : 3);
                var edge = V(Cos(a), 0, Sin(a)) * w;
                var top = p + Vector3.up * h;
                Panel(p - edge, p + edge, top + edge, top - edge, m, 0, 0, 1, 1);
            }

            if (lod < 1)
                return;
            float rad = h * R(.009f, .016f);
            Cone(p, p + Vector3.up * (h * .86f), rad, .055f, bark, lod == 2 ? 12 : 6);
            if (lod < 2)
                return;
            for (int b = 0; b < 9; b++)
            {
                float a = b * .7f;
                var v = V(Cos(a), 0, Sin(a));
                Cone(p + V(0, h * .085f, 0), p + v * (rad * R(2, 4)) + V(0, h * .028f, 0), rad * .5f, .04f, bark, 5);
            }

            for (int i = 0; i < 64; i++)
            {
                float t = R(.14f, .88f), a = i * 2.39996f;
                var axis = V(Cos(a), 0, Sin(a));
                Vector3 root = p + Vector3.up * h * t;
                float len = R(.075f, .195f) * h * (1 - t * .72f);
                var tip = root + axis * len + V(0, R(-.4f, .09f) * len, 0);
                Cone(root, tip, rad * .21f, .015f, bark, 5);
                if (t < .22f && R(0, 1) > .4f)
                    continue;
                for (int j = 0; j < 3; j++)
                {
                    var dir = Vector3.Lerp(root, tip, .19f + .23f * j);
                    var half = Vector3.Cross(axis, Vector3.up) * len * .33f + V(0, R(-.29f, .24f) * len, 0);
                    var end = dir + axis * (len * .61f) - V(0, len * R(.06f, .3f), 0);
                    Panel(dir - half, dir + half, end + half, end - half, twigs[i % 2], .292f, .22f, .357f, .415f);
                }
            }
        }

        static void Fern(Vector3 p, float radius)
        {
            for (int j = 0; j < 10; j++)
            {
                float a = j * 2.39996f;
                var dir = V(Cos(a), 0, Sin(a));
                var side = Vector3.Cross(dir, Vector3.up) * radius * .17f;
                var tip = p + dir * radius * R(.48f, 1.1f) + V(0, R(.18f, .87f) * radius, 0);
                var mid = (p + tip) * .5f + V(0, radius * .34f, 0);
                Panel(p - side, p + side, mid + side, mid - side, frond, .069f, .097f, .217f, .43f);
                Panel(mid - side, mid + side, tip + side, tip - side, frond, .069f, .527f, .217f, .43f);
            }
        }

        static bool Clear(float x, float z)
        {
            if (Abs(x) < 76 && z > -138 && z < 158 || OnTrail(x, z) || Abs(z - River(x)) < 43 || Abs(x - RoadX(z)) < 9 && z > -445 && z < 630 || Abs(x) < 28 && z > -120 && z < 175)
                return true;
            for (int i = 3; i < 10; i++)
            {
                if (Abs(x - origins[i].x) > 105 || Abs(z - origins[i].z) > 105)
                    continue;
                var p = Loc(i, x, z);
                float u = p.x, v = p.z;
                if (i == 3 && Abs(u) < 12 && v > -23 && v < 17 || i == 4 && Max(Abs(u), Abs(v)) < 24 || i == 5 && Abs(u) < 15 + v * .94f && v > -9 && v < 160 || i == 6 && Abs(u) < 26 && v > -15 && v < 75 || i == 7 && u > -135 && u < 13 && v > -15 && v < 135 || i == 8 && u > -17 && u < 4 && Abs(v) < 16 || i == 9 && ((Abs(u) < 5 && v < 8 && v > -7) || Abs(u - v * .023f) < 8 + v * .45f && v > 0 && v < 41 || Abs(u - RangerX(v)) < 5.6f))
                    return true;
            }

            return false;
        }

        static float Canopy(float x, float z)
        {
            float c = S(146, 357, Abs(x)) + .9f * S(155, 415, Abs(z - 36));
            if (x < 0 && x > -404 && z > -318 && z < 152)
                c *= .51f;
            if (x > 0 && z > 90 && z < 265)
                c = .42f;
            if (x < 0 && x > -285 && z > -246 && z < 177)
                c *= .55f;
            return Lerp(.145f, 1, Clamp01(c));
        }

        static void Forest()
        {
            fir = new[]
            {
                M("b8c7d1", "Fir0", .2f),
                M("d4d8cd", "Fir1", .25f),
                M("b5c6c7", "Fir1", .21f),
                M("b2bfb2", "Fir0", .21f)
            };
            bark = M("594839", "bark", .38f);
            frond = M("c3d3b4", "fern", .39f);
            twigs = new[]
            {
                M("889e8b", "twig", .23f),
                M("a9b9ab", "twig", .18f)
            };
            for (int xi = -8; xi < 8; xi++)
                for (int zi = -8; zi < 8; zi++)
                {
                    Group("Fir stand  " + xi + " / " + zi);
                    for (int j = 0; j < (Max(Abs(xi), Abs(zi)) >= 5 ? 104 : 310); j++)
                    {
                        float x = xi * 200 + R(0, 200), z = zi * 200 + R(0, 200);
                        if (Clear(x, z) || Abs(x) < 76 && z > -147 && z < 177)
                            continue;
                        float h = Canopy(x, z) * R(14, 39);
                        Tree(V(x, Height(x, z), z), h, 0);
                    }

                    var g = Flush(false);
                    if (g)
                        g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                }

            for (int i = 0; i < 10; i++)
            {
                if (i == 1)
                    continue;
                Group("Understory  " + (i + 1));
                for (int j = 0; j < 380; j++)
                {
                    Vector3 p = World(i, V(R(-77, 77), 0, R(-67, 98)));
                    if (Clear(p.x, p.z))
                        continue;
                    float dist = Vector3.Distance(p, V(origins[i].x, 0, origins[i].z));
                    p.y = Height(p.x, p.z);
                    if (j < 220)
                        Tree(p, Canopy(p.x, p.z) * R(14, 38), dist < 25 && j % 6 == 0 ? 2 : 1);
                    if (dist < 43)
                        Fern(p, R(.5f, 1.6f));
                }

                Flush(false);
            }

            Group("Boundary evergreens");
            foreach (int j in new[]
            {
                -1,
                1
            }

            )
                for (int n = -2; n < 24; n++)
                {
                    float z = n * 7.4f + R(-2, 2);
                    var x = j * R(10.5f, 12.5f);
                    if (j == 1 && z < 31 || n > 2 && n % 3 != 0)
                        continue;
                    Tree(V(x, -.05f, z), R(15, 24), n < 5 ? 2 : 1);
                }

            Flush(false);
        }

        static void PinePatch(Vector3 p, float h, int n)
        {
            p.y -= .86f;
            float a = n * 2.397f;
            Cone(p, p + Vector3.up * h * .80f, .275f, .076f, bark, 6);
            for (int k = 0; k < 3; k++)
            {
                var edge = V(Cos(a), 0, Sin(a)) * h * .208f;
                var top = p + Vector3.up * h;
                Panel(p - edge, p + edge, top + edge, top - edge, fir[n % 4], 0, 0, 1, 1);
                a += PI / 3;
            }
        }

        static void LocalDetails()
        {
            var earth = M("685c49", "dirt", .51f);
            var gravel = M("887767", "gravel", .51f);
            var stone = M("5e625a", "rock", .62f);
            var water = M("314d52", "water", .82f, .27f);
            Group("Town parcels");
            // Secondary streets and residential blocks behind the frontages.
            for (int i = -1; i <= 1; i += 2)
            {
                for (int j = -3; j < 4; j++)
                {
                    float z = 46 * j + 15;
                    float x = i * 52;
                    Group("Side street " + i + " / " + j);
                    var tarmac = M("69655d", "asphalt", .384f);
                    Box(V(x, -.015f, z), V(45, .08f, 5), tarmac);
                    if (j == -2 || j == -1)
                    {
                        Box(V(i * 17, -.023f, z), V(25, .08f, 5.8f), tarmac);
                        for (int q = -3; q <= 3; q++)
                            Box(V(i * 6, .023f, z + q * .69f), V(2.65f, .008f, .295f), M("b9b1a3", "paint"));
                    }

                    Flush();
                    for (int k = 0; k < 2; k++)
                    {
                        var pt = V(x + R(-6, 6), 0, z + 11 + 21 * k);
                        if (j == 3)
                            continue;
                        Group("Cedar Avenue · " + (i < 0 ? "north " : "south ") + (j * 2 + 7 + k));
                        Push(pt, V(0, k == 0 ? 0 : 180, 0));
                        var siding = M(k == 0 ? "b2a891" : "99a398", "wood");
                        var tile = M("56575a", "roof");
                        Box(V(0, 2, 0), V(14, 4, 10), siding);
                        for (int q = -1; q <= 1; q += 2)
                            Box(V(0, 5, 2.64f * q), V(15, .21f, 5.87f), tile, V(q * 22, 0, 0));
                        for (int q = -1; q <= 1; q += 2)
                            Tri(V(7 * q, 4, -5), V(7 * q, 6.11f, 0), V(7 * q, 4, 5), siding);
                        for (int q = -2; q < 3; q++)
                        {
                            if (q == Neighborhood.Entry(j, i, k))
                                continue;
                            Box(V(q * 2.45f, 2, -5.04f), V(1.5f, 1.56f, .1f), M("dedacd", "paint"));
                            Box(V(q * 2.45f, 2, -5.11f), V(1.26f, 1.34f, .05f), q % 2 == 0 ? Glow("ffcd86", 890) : M("232d36", "plain"));
                        }

                        Neighborhood.Finish(j, i, k);
                        Pop();
                        Flush();
                    }
                }

                Group("Cedar Avenue · return");
                foreach (int axis in new[]
                {
                    32,
                    72
                }

                )
                    Box(V(i * axis, -.025f, 15), V(5, .09f, 281), M("736c65", "asphalt", .41f));
            }

            Flush();
            Group("Civic grounds");
            Push(origins[3], V(0, headings[3], 0));
            Box(V(-2, -.171f, -4), V(23, .342f, 38), M("746e64", "asphalt", .77f));
            for (int j = 0; j < 190; j++)
            {
                var p = V(R(10.5f, 19), 0, R(-17, 21));
                p.y = Height(World(3, p).x, World(3, p).z) - origins[3].y;
                if (j < 10 && p.x > 13)
                    Tree(p, R(22, 36), 2);
                else if (p.x > 12)
                    Fern(p, R(.45f, 1.2f));
            }

            for (int j = 0; j < 54; j++)
            {
                float x = R(-12, 8), z = R(15, 20);
                Tree(V(x, -.05f, z), R(19, 41), 1);
            }

            Pop();
            Flush(false);
            Group("Hall slope · understory");
            for (int j = 0; j < 140; j++)
            {
                float x = 14 + N(j, .6f) * 24, z = -5 + N(32, j * .33f) * 54;
                var g = World(3, V(x, 0, z));
                g.y = Height(g.x, g.z);
                if (OnTrail(g.x, g.z))
                    continue;
                if (j % 4 == 0)
                    PinePatch(g, 16 + 10 * N(j * .31f, 2), j);
            }

            Flush(false);
            Group("Lookout bluff");
            Push(origins[5], V(0, headings[5], 0));
            Box(V(-1.77f, -.402f, -.82f), V(8.85f, .566f, 6.11f), stone);
            for (int j = 0; j < 24; j++)
            {
                float x = R(15, 22) * (j % 2 == 0 ? 1 : -1), z = R(4, 10);
                Tree(V(x, -.4f - (z - 2) * .74f, z), R(10, 28), j < 5 ? 2 : 1);
            }

            Pop();
            Flush(false);
            Group("Mill apron");
            Push(origins[6], V(0, headings[6], 0));
            Box(V(3, -.11f, 26), V(52, .22f, 86), M("746757", "gravel", .71f));
            Pop();
            Flush();
            Group("Relay verge");
            Push(origins[7], V(0, headings[7], 0));
            Box(V(6, -.16f, 7), V(17.4f, .32f, 33), M("797666", "gravel", .76f));
            SurfaceWeather.RelayLane();
            for (int j = 0; j < 125; j++)
            {
                float z = R(-4, 29), x = R(-5, -2.19f) + .14f * Sin(z * .54f);
                float h = -Max(0, -x - 2.75f) * .62f - Max(0, z - 23) * .48f;
                Ball(V(x, h, z), V(R(.55f, 2), R(.5f, 2), R(.75f, 2)), stone, V(R(-40, 40), R(0, 90), 0));
                if (j % 2 == 0)
                    Fern(V(x, h + .45f, z), R(.5f, 1.4f));
            }

            Pop();
            Flush(false);
            Group("Pump cut • riprap");
            Push(origins[8], V(0, headings[8], 0));
            Box(V(-7, -1.22f, 0), V(23, .15f, 44), water);
            for (int j = 0; j < 340; j++)
            {
                float x = R(-16, 3), z = R(-18, 17);
                var size = R(.35f, 2.4f);
                bool high = x < -14.3f || x > 2.6f || z > 13;
                if ((high || x < -8 && j % 6 == 0) && !(x > -1 && z > -4 && z < 7))
                {
                    var p = V(x, high ? R(-1, 2) : -1.58f, z);
                    Ball(p, V(size * 1.55f, size * 1.27f, size * 1.69f), stone, V(R(-28, 30), R(0, 90), R(-30, 30)));
                    if (high)
                        Fern(p + Vector3.up * size * .52f, R(.6f, 1.7f));
                }
            }

            for (int j = 0; j < 24; j++)
                Tree(V(R(-17, -14), 0, R(2, 20)), R(20, 32), j < 4 ? 2 : 1);
            for (int j = 0; j < 30; j++)
                Tree(V(R(-14, 2), 1, R(15, 19)), R(19, 37), 1);
            Pop();
            Flush(false);
            Group("Ranger bend");
            Push(origins[9], V(0, headings[9], 0));
            for (int j = -22; j < 50; j++)
            {
                float x = RangerX(j), x2 = RangerX(j + 1);
                Quad(V(x - 4, 0, j), V(x - 4 + .0f + (x2 - x), 0, j + 1), V(x2 + 4, 0, j + 1), V(x + 4, 0, j), M("62615d", "asphalt", .82f));
                foreach (float q in new[]
                {
                    -.12f,
                    .12f,
                    -3.77f,
                    3.77f
                }

                )
                    Beam(V(x + q, .009f, j), V(x2 + q, .009f, j + 1), .01f, .098f, M(Abs(q) > 2 ? "cbc6b8" : "e8a130", "paint", .7f));
            }

            for (int j = 0; j < 4; j++)
            {
                float z = 16 + 12 * j, x = RangerX(z) + (j == 0 ? 4.3f : -4.35f);
                Rod(V(x, 0, z), V(x, 5.71f, z), .116f, bark);
                Rod(V(x, 5.3f, z), V(x + 2.1f, 5.71f, z), .045f, stone);
                Box(V(x + 2, 5.66f, z), V(.69f, .2f, .45f), Glow("ffe6bc", 5000));
                Lamp(V(x + 2, 5.54f, z), "ffe1b9", 5840, 14);
            }

            for (int j = 0; j < 110; j++)
            {
                float z = R(.5f, 45), x = RangerX(z) + R(5.8f, 14) * (j % 2 == 0 ? 1 : -1);
                if (Abs(x) < 8 && z > 0 && z < 23 || Abs(x) < 8 + z * .24f && z >= 23 && z < 40)
                    continue;
                if (j % 3 == 0)
                    Tree(V(x, -.04f, z), R(13, 27), j % 5 == 0 ? 2 : 1);
                else
                    Fern(V(x, -.04f, z), R(.65f, 1.7f));
            }

            Pop();
            Flush();
        }

        public static void Build()
        {
            random = new System.Random(842);
            parent = new GameObject("Alder Valley").transform;
            inv = Array.ConvertAll(headings, a => Quaternion.Euler(0, -a, 0));
            Routes();
            Slopes();
            Status("Landscape formed");
            Forest();
            Status("Forest planted");
            LocalDetails();
            Banks();
            Riparian();
            Windward();
            Street();
            GroundCover();
            Atmosphere.Mist();
            CurrentMaps.Setup(M("687879", "water", .855f, .09f), M("314d52", "water", .82f, .27f));
            Status("Grounded");
        }
    }
}
