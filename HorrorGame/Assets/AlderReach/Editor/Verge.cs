using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.Builder;

namespace Alder
{
    public static partial class Landscape
    {
        // Hand-placed wet banks use the same height and centerline as the river mesh.
        static void Riparian()
        {
            var granite = M("6a675d", "rock", .39f);
            var shale = M("465345", "rock", .48f);
            for (int k = 0; k < 5; k++)
            {
                Group("Riparian forest · " + (k + 1));
                for (int i = 0; i < 83; i++)
                {
                    float x = -11.5f - k * 52 - R(0, 52), z = River(x) - R(44, 64);
                    var p = V(x, Height(x, z), z);
                    if (Abs(x + 52) < 15 && z < 173 || Abs(x) < 25 && z < 164 || OnTrail(x, z))
                        continue;
                    if (i % 5 == 0)
                        Tree(p, R(9, 24) * (k == 0 ? .72f : 1f), 1);
                    if (i % 2 == 0)
                        Fern(p, R(.8f, 2.45f));
                    if (i % 6 != 2)
                        continue;
                    var s = R(.65f, 1.52f);
                    for (int q = 0; q < 5; q++)
                    {
                        var v = p + V(R(-2, 2), 0, R(.6f, 6));
                        v.y = Height(v.x, v.z);
                        float l = R(.54f, 2.25f) * s;
                        Ball(v, V(l * 1.6f, l * .78f, l * .98f), q % 2 == 1 ? granite : shale, V(R(-23, 25), R(-63, 89), R(-21, 22)));
                        if (v.y > -5.7f && q % 2 == 0)
                            Fern(v + V(0, l * .32f, 0), R(.42f, 1.44f));
                    }
                }

                Flush(false);
            }

            Group("Receding hills · cedar shelterbelt");
            for (int j = 0; j < 39; j++)
            {
                float x = -17 - N(57, j * .28f) * 69;
                float z = River(x) - 57 + N(15, j * .45f) * 12;
                PinePatch(V(x, Height(x, z), z), 8 + 16 * N(45, j * .72f), j);
            }

            for (int j = 0; j < 240; j++)
            {
                float x = R(-156, -68), z = R(-52, 135);
                if (OnTrail(x, z))
                    continue;
                Tree(V(x, Height(x, z), z), R(7, 24), 0);
            }

            Flush(false);
        }

        static void Windward()
        {
            Group("Relay · ridge line");
            Push(origins[7], V(0, headings[7], 0));
            var cliff = M("656758", "rock", .43f);
            for (int j = 0; j < 200; j++)
            {
                float x = R(-16, -4.5f), z = R(-8, 49);
                var p = World(7, V(x, 0, z));
                float y = Height(p.x, p.z) - origins[7].y;
                if (j % 7 == 1 && z > 13)
                {
                    float sz = R(5, 15) * (j % 5 == 1 ? 1.34f : .65f);
                    Tree(V(x, y - .2f, z), Min(7f, sz), 1);
                }
                else
                    Fern(V(x, y, z), R(.8f, 1.57f));
                if (j % 4 == 0)
                    Ball(V(x, y - .3f, z), V(2.5f, 2, 3), cliff, V(R(-10, 37), R(-78, 99), R(-22, 22)));
            }

            for (int j = 0; j < 8; j++)
            {
                float z = R(22, 49), x = R(1, 18);
                var p = World(7, V(x, 0, z));
                Tree(V(x, Height(p.x, p.z) - origins[7].y - .11f, z), R(9, 18), 1);
            }

            Pop();
            Flush(false);
            Group("Mill windbreak");
            for (int j = 0; j < 100; j++)
            {
                var p = World(6, V(R(-60, 4), 0, R(69, 97)));
                p.y = Height(p.x, p.z);
                if (Abs(River(p.x) - p.z) > 44 && p.x < -30)
                    Tree(p, R(10, 37), 1);
            }

            Flush(false);
        }

        static void Street()
        {
            var charcoal = M("474b49", "metal", .28f, .42f);
            var bulb = Glow("ffdd9e", 4000);
            Group("River Road · lamp standards");
            for (int j = -1; j < 5; j++)
            {
                float z = 17.488f + j * 32.155f;
                Ball(V(2.55f, 6.67f, z), V(.51f, .125f, .29f), bulb);
                Lamp(V(2.55f, 6.49f, z), "ffddb2", 10400, 13);
            }

            for (int k = -1; k <= 1; k += 2)
                for (int j = -3; j <= 3; j++)
                {
                    float z = 46 * j + 15.4f, x = 35 * k;
                    Rod(V(x, -.09f, z), V(x, 6.61f, z), .085f, charcoal, 7);
                    Rod(V(x, 6.11f, z), V(x - 2.6f * k, 6.61f, z), .063f, charcoal, 6);
                    Ball(V(x - 2.6f * k, 6.61f, z), V(.88f, .43f, .8f), bulb);
                    Lamp(V(x - 2.6f * k, 6.42f, z), "ffdc97", 8700, 12.1f);
                }

            Flush(false);
            Group("Market approach · crown silhouette");
            // The lower branches project out past the curb, breaking up sunlight on the road.
            foreach (float z in new[]
            {
                6.5f,
                12.65f,
                26.4f,
                35f,
                57.2f,
                74f
            }

            )
            {
                float x = R(-9.4f, -8.1f);
                Cone(V(x, -.08f, z), V(x + .28f, 19, z + .44f), .52f, .095f, bark, 15);
                for (int b = 0; b < 12; b++)
                {
                    var root = V(x + .1f, 5.7f + b * .83f, z);
                    var tip = root + V(R(2.9f, 7.1f), R(-1.2f, .29f), R(-4.8f, 4.8f));
                    var elbow = Vector3.Lerp(root, tip, .54f) - V(0, .3f, 0);
                    Cone(root, elbow, .11f, .051f, bark, 8);
                    Cone(elbow, tip, .051f, .011f, bark, 6);
                    for (int j = 0; j < 10; j++)
                    {
                        float t = j * .1f;
                        var a = Vector3.Lerp(root, tip, t) - V(0, Sin(t * PI) * .28f, 0);
                        float reach = (1.78f - .92f * t) * R(.82f, 1.33f);
                        var end = a + V(R(.44f, 1.3f), R(-.64f, .27f), reach * (j % 2 == 0 ? 1 : -1));
                        Cone(a, end, .021f, .0035f, bark, 5);
                        for (int q = 0; q < 4; q++)
                        {
                            var p = Vector3.Lerp(a, end, q * .24f);
                            var mid = p + V(R(.14f, .56f), R(-.59f, .14f), Sign(end.z - p.z) * R(.39f, .8f));
                            var half = V(R(.48f, .73f), R(-.22f, .17f), R(-.12f, .12f));
                            Panel(p - half, p + half, mid + half, mid - half, twigs[(b + j) % 2], .292f, .22f, .357f, .415f);
                        }
                    }
                }
            }

            Flush(false);
            Group("Verge · cedar screen");
            for (int k = 0; k < 164; k++)
            {
                float x = R(26.65f, 28.21f) * (k % 2 == 0 ? 1 : -1), z = R(-15, 174);
                if (k % 3 == 0)
                    Tree(V(x, -.11f, z), R(13, 33), 1);
                else
                    Fern(V(x, -.08f, z), R(.8f, 2));
            }

            Flush(false);
        }
    }
}
