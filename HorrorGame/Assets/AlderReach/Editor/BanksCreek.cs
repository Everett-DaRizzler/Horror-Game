using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;

namespace Alder
{
    public static partial class BanksBuilder
    {
        static float CreekCenter(float x) =>
            Min(Max(0, -x - 1.4f) * 1.03f, 20)
            + (.44f * Sin(x * .96f) + .167f * Sin(x * 2.1f)) * Clamp01(Abs(x) * .48f)
            - Max(0, x - 1.6f) * .36f;
        static float CreekLevel(float x) => -1.65f - x * .052f + .066f * Sin(-x * 1.87f) + .029f * Sin(x * 3.1f);
        static float Trail(float z) => .65f * Sin((z - 6) * .58f) * Ease(6, 6 + 1 / .26f, z) + .129f * Max(0, z - 8);

        // Preserve the authored ravine heights, deck landings and grade. The
        // old surface was a soup of flat quads with hard, square material IDs.
        sealed class Ravine
        {
            const int Cells = 160, Row = Cells + 1;
            const float Step = 52f / Cells;
            readonly Vector3[] grid = new Vector3[Row * Row];
            public Ravine(MeshFilter floor, Material mix)
            {
                var source = floor.sharedMesh;
                if (!source || !source.isReadable)
                    throw new InvalidOperationException("The Fern Creek height mesh must be readable.");
                var mark = new bool[grid.Length];
                int populated = 0;
                foreach (var p in source.vertices)
                {
                    int x = RoundToInt((p.x + 26) / Step), z = RoundToInt((p.z + 26) / Step);
                    if (x < 0 || x >= Row || z < 0 || z >= Row) continue;
                    int id = z * Row + x;
                    grid[id] = p;
                    if (!mark[id]) { mark[id] = true; populated++; }
                }
                if (populated != grid.Length)
                    throw new InvalidOperationException("Could not reconcile the authored Fern Creek grid.");
                var colors = new Color32[grid.Length];
                var uv = new Vector2[grid.Length];
                var triangles = new int[Cells * Cells * 6];
                int t = 0;
                for (int j = 0; j < Row; j++)
                    for (int i = 0; i < Row; i++)
                    {
                        int id = j * Row + i;
                        float x = grid[id].x, z = grid[id].z;
                        float fine = N(x * 1.72f, z * 1.27f), broad = N(x * .513f, z * .537f);
                        float d = Abs(z - CreekCenter(x));
                        float trail = 1 - Ease(.71f, 1.69f, Abs(x - Trail(z)) - .23f * broad - .115f * fine);
                        float gravel = (1 - Ease(2.31f, 4.14f, d + .29f * broad + .16f * fine))
                            * Clamp01(.815f + .18f * fine);
                        float duff = (1 - trail) * (1 - gravel) * Clamp01(.89f + .225f * broad + .21f * fine);
                        colors[id] = new Color(gravel, duff, 0, 1);
                        uv[id] = new Vector2(.401f * x + .083f * z, .402f * z - .083f * x);
                        if (i == Cells || j == Cells) continue;
                        triangles[t++] = id; triangles[t++] = id + Row; triangles[t++] = id + Row + 1;
                        triangles[t++] = id; triangles[t++] = id + Row + 1; triangles[t++] = id + 1;
                    }
                var mesh = new Mesh
                {
                    name = "Fern Creek • welded footpath, loose gravel and loam",
                    vertices = grid, uv = uv, colors32 = colors, triangles = triangles
                };
                mesh.RecalculateNormals(); mesh.RecalculateTangents();
                Save(mesh);
                floor.sharedMesh = mesh;
                floor.GetComponent<MeshRenderer>().sharedMaterials = new[] { mix };
                if (floor.TryGetComponent<MeshCollider>(out var collider)) collider.sharedMesh = mesh;
            }
            public Vector3 At(float x, float z, out Vector3 normal)
            {
                float u = Clamp((x + 26) / Step, 0, Cells), v = Clamp((z + 26) / Step, 0, Cells);
                int i = Min(Cells - 1, FloorToInt(u)), j = Min(Cells - 1, FloorToInt(v)), id = j * Row + i;
                var a = grid[id];
                var b = grid[id + Row];
                var c = grid[id + Row + 1];
                var d = grid[id + 1];
                normal = (v - j > u - i ? Vector3.Cross(b - a, c - a) : Vector3.Cross(c - a, d - a)).normalized;
                float y = a.y - ((x - a.x) * normal.x + (z - a.z) * normal.z) / Max(.001f, normal.y);
                return V(x, y, z);
            }
        }

        static void Creek(Transform parent, Library lib)
        {
            MeshFilter floor = null;
            foreach (var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>())
            {
                if (mf.gameObject.scene != parent.gameObject.scene) continue;
                if (mf.name.StartsWith("05 · Graded ravine", StringComparison.Ordinal)) floor = mf;
                bool boulders = mf.name.StartsWith("05 · River stones", StringComparison.Ordinal);
                if (!boulders && !mf.name.StartsWith("05 · Salal", StringComparison.Ordinal)) continue;
                var rd = mf.GetComponent<MeshRenderer>();
                var materials = rd.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    string id = materials[i].name;
                    if (!id.StartsWith("rock ", StringComparison.Ordinal)) continue;
                    // Leave the rock prefix and submesh order intact so the
                    // flow pass can still find the original water contacts.
                    materials[i] = id.Contains("928E83") ? M("576775", "rock", .708f)
                        : id.Contains("363734") ? M("303f46", "rock", .804f)
                        : id.Contains("62615B") ? M("415364", "rock", .739f)
                        : M("394848", "rock", .743f);
                }
                rd.sharedMaterials = materials;
                if (boulders && !mf.TryGetComponent<MeshCollider>(out _))
                    mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
            }
            if (!floor) throw new InvalidOperationException("Could not find Fern Creek's graded ravine.");
            var surface = new Ravine(floor, lib.bank);
            var t = Child(parent, "Fern Creek • flood wrack and roots");
            t.SetPositionAndRotation(floor.transform.position, floor.transform.rotation);
            var cell = new Cell(t, "Flood line");
            var rng = new Random(2156671);

            foreach (int sign in new[] { -1, 1 })
            {
                for (int j = 0; j < 27; j++)
                {
                    float x = R(rng, -20, 20), z = CreekCenter(x) + sign * R(rng, 3.13f, 5.7f);
                    if (Abs(x - Trail(z)) < 1.79f || Abs(z) > 22.4f) continue;
                    var p = surface.At(x, z, out var n);
                    var q = Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(0, R(rng, -55, 51), 0);
                    if (j % 4 == 1)
                        cell.Plant(Pick(rng, lib.erratic), p - .17f * n, q, Vector3.one * R(rng, .49f, 1.28f), true);
                    else
                        cell.Plant(Pick(rng, lib.undergrowth), p - .072f * n, q, Vector3.one * R(rng, .58f, 1.23f), false, true);
                }
                for (int j = 0; j < 6; j++)
                {
                    float x = R(rng, -16.6f, 17.2f), z = CreekCenter(x) + sign * R(rng, 3.59f, 5.2f);
                    if (Abs(x - Trail(z)) < 2.25f || Abs(z) > 22.4f) continue;
                    var p = surface.At(x, z, out var n);
                    cell.Plant(Pick(rng, lib.alder), p - .13f * n, Quaternion.Euler(0, R(rng, -180, 180), 0), Vector3.one * R(rng, .6f, .91f));
                }
            }
            // Additional dark jointed outcrops guide the eye around the first
            // bend. Contact positions passed to the solver must be world space.
            foreach (float x in new[] { -13.6f, -10.45f, -8.72f, -6.1f, -4.88f, -3.1f, 5.93f, 9.1f, 15.6f })
            {
                float z = CreekCenter(x) + (rng.Next(2) == 1 ? 1 : -1) * R(rng, 1.2f, 2.05f);
                var p = V(x, CreekLevel(x), z);
                ChannelStone(cell, lib, rng, p, R(rng, .43f, .82f), true);
                int ix = CreekRocks.Count - 1;
                Vector3 world = t.TransformPoint(p);
                CreekRocks[ix] = new Vector4(world.x, world.y, world.z, CreekRocks[ix].w);
            }
            // A lodged cedar trails into the chute from the outer bank.
            foreach (float x in new[] { -7.38f, 11.64f })
            {
                var a = surface.At(x - 1.76f, CreekCenter(x - 1.76f) - 3.26f, out _);
                var b = V(x, CreekLevel(x) - .042f, CreekCenter(x) - .63f);
                var axis = (b - a).normalized;
                var front = Vector3.Cross(axis, Vector3.up).normalized;
                var rot = Quaternion.LookRotation(front, Vector3.Cross(front, axis));
                cell.Plant(Pick(rng, lib.woodfall), (a + b) * .5f, rot, V((b - a).magnitude * .236f, .71f, .67f), true);
                Vector3 w = t.TransformPoint(b);
                CreekRocks.Add(new Vector4(w.x, w.y, w.z, .143f));
            }
            CreekPath(cell, lib, rng, surface);
            cell.Complete();
        }

        static void CreekPath(Cell cell, Library lib, Random rng, Ravine surface)
        {
            var detail = new Geo();
            for (int i = 0; i < 712; i++)
            {
                float z = R(rng, 6.18f, 25.6f) * (rng.Next(2) == 0 ? 1 : -1);
                float side = rng.Next(2) == 0 ? -1 : 1;
                float x = Trail(z) + side * R(rng, .48f, 1.87f) + .25f * N(z * .61f, 16 + side);
                var p = surface.At(x, z, out var n);
                var reach = Quaternion.FromToRotation(Vector3.up, n) * Dir(R(rng, 0, Tau)) * R(rng, .075f, .19f);
                Leaf(detail, i % 5 == 0 ? lib.reed : i % 3 == 0 ? lib.grass : lib.litter,
                    p + n * .009f, reach, R(rng, .024f, .062f), R(rng, .011f, .033f));
                if (i % 13 == 0)
                {
                    var dir = Dir(R(rng, 0, Tau));
                    var q = surface.At(x + dir.x * .26f, z + dir.z * .26f, out _);
                    var tip = surface.At(x + dir.x * .52f + .041f, z + dir.z * .56f, out _);
                    Stem(detail, lib.bark, lib.heart, .017f, .011f, 5, p + n * .008f, q + n * .021f, tip);
                }
            }
            for (int i = 0; i < 32; i++)
            {
                float z = R(rng, 6.75f, 23.4f) * (i % 2 == 0 ? -1 : 1);
                float x = Trail(z) + (rng.Next(2) == 0 ? -1 : 1) * R(rng, 1.76f, 2.74f);
                if ((x - 1.75f) * (x - 1.75f) + (z - 8) * (z - 8) < 1.84f) continue;
                var p = surface.At(x, z, out var n);
                var rot = Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(0, 90 + R(rng, -11, 11), 0);
                cell.Plant(Pick(rng, lib.undergrowth), p - .029f * n, rot, Vector3.one * R(rng, .56f, .92f), false, true);
            }
            cell.Plant(detail.Make("Trail • cedar twigs and curled alder litter"), Vector3.zero, Quaternion.identity, Vector3.one, false, true);
        }
    }
}
