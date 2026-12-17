using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;

namespace Alder
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class BanksBuilder
    {
        // The water generator reads these after Build. The contact radius is at
        // water level, not the extent of the whole boulder or its root in the bed.
        public static readonly List<Vector4> Obstacles = new List<Vector4>();
        public static readonly List<Vector4> CreekRocks = new List<Vector4>();
        const float Water = -6.5f, Tau = 2 * PI;
        const int HalfSpan = 1600, Patch = 40;

        static float Ease(float a, float b, float x) => SmoothStep(0, 1, InverseLerp(a, b, x));
        // Signed, approximately unit-amplitude noise. Use separate offsets to
        // avoid mirrored shorelines, even along the straight bridge approach.
        static float N(float u, float v) => Clamp((PerlinNoise(u + 131.721f, v + 282.193f) - .5f) * 2.8f, -1, 1);
        static float R(Random rng, float low, float high) => low + (high - low) * (float)rng.NextDouble();
        static Vector3 Dir(float angle) => V(Cos(angle), 0, Sin(angle));
        static T Pick<T>(Random rng, T[] options) => options[rng.Next(options.Length)];
        public static float River(float x) => 220 + Sin(x * .009f) * 68 * Ease(30, 245, Abs(x))
            + Sin(x * .026f) * 13 * Ease(150, 450, Abs(x));

        // Projected half-width along world Z. Low bars deposit on the inside of
        // bends and narrow the channel. Erosion on opposite banks is asymmetric.
        public static float Edge(float x, int side)
        {
            float bend = (River(x - 36) + River(x + 36) - 2 * River(x)) * side;
            float pointBar = 5.6f * Ease(.25f, .91f, N(x * .018f, side * 135 + 21));
            float slope = Ease(300, 930, Abs(x));
            float width = 32.1f - 2.3f * slope - pointBar - Clamp(.38f * bend, -2.1f, 2.9f)
                + 3.15f * N(.031f * x, side * 47) + 1.42f * N(.097f * x, side * 27)
                + .61f * N(.31f * x, side * 11) + .19f * N(.59f * x, side * 119);
            return Clamp(width, 22.8f, 36.2f - 4.2f * slope);
        }

        static Transform Child(Transform owner, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(owner, false);
            return t;
        }

        // Keep sub-assets immutable. The same small library is placed many
        // times and renderers share meshes, materials and cooked colliders.
        sealed class Shape
        {
            public readonly Mesh mesh;
            public readonly Material[] materials;
            public Shape(Mesh mesh, params Material[] materials)
            {
                this.mesh = mesh;
                this.materials = materials;
                Save(mesh);
            }

            public MeshRenderer Place(Transform owner, Vector3 p, Quaternion q, Vector3 scale, bool solid, bool shadow)
            {
                var t = Child(owner, mesh.name);
                t.localPosition = p;
                t.localRotation = q;
                t.localScale = scale;
                var o = t.gameObject;
                o.AddComponent<MeshFilter>().sharedMesh = mesh;
                var rd = o.AddComponent<MeshRenderer>();
                rd.sharedMaterials = materials;
                rd.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
                if (solid) o.AddComponent<MeshCollider>().sharedMesh = mesh;
                return rd;
            }
        }

        sealed class Cell
        {
            public readonly Transform parent;
            readonly List<Renderer> detail = new List<Renderer>();
            public Cell(Transform root, string name) { parent = Child(root, name); }
            public MeshRenderer Plant(Shape shape, Vector3 p, Quaternion rot, Vector3 scale, bool solid = false, bool small = false)
            {
                var r = shape.Place(parent, p, rot, scale, solid, !small);
                if (small) detail.Add(r);
                return r;
            }
            public void Complete()
            {
                if (detail.Count == 0) return;
                var group = parent.gameObject.AddComponent<LODGroup>();
                group.fadeMode = LODFadeMode.CrossFade;
                group.animateCrossFading = false;
                var lod = new LOD(.265f, detail.ToArray()) { fadeTransitionWidth = .22f };
                group.SetLODs(new[] { lod });
                group.RecalculateBounds();
            }
        }

        sealed class Geo
        {
            public readonly List<Vector3> points = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<Color32> colors = new List<Color32>();
            readonly Dictionary<Material, List<int>> surfaces = new Dictionary<Material, List<int>>();
            public int P(Vector3 v, Vector2 tx, float r = 0, float g = 0, float b = 0)
            {
                int index = points.Count;
                points.Add(v);
                uv.Add(tx);
                colors.Add(new Color(r, g, b, 1));
                return index;
            }
            public int P(Vector3 v, float u, float w) => P(v, new Vector2(u, w));
            public void T(int a, int b, int c, Material material)
            {
                if (!surfaces.TryGetValue(material, out var tris))
                    surfaces.Add(material, tris = new List<int>());
                tris.Add(a); tris.Add(b); tris.Add(c);
            }
            public void Q(int a, int b, int c, int d, Material material)
            {
                T(a, b, c, material); T(a, c, d, material);
            }
            public Shape Make(string name)
            {
                var mesh = new Mesh { name = name, indexFormat = points.Count >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(points);
                mesh.SetUVs(0, uv);
                mesh.SetColors(colors);
                mesh.subMeshCount = surfaces.Count;
                var materials = new Material[surfaces.Count];
                int k = 0;
                foreach (var pair in surfaces)
                {
                    mesh.SetTriangles(pair.Value, k, false);
                    materials[k++] = pair.Key;
                }
                mesh.RecalculateBounds();
                mesh.RecalculateNormals();
                mesh.RecalculateTangents();
                return new Shape(mesh, materials);
            }
        }

        sealed partial class Library
        {
            public readonly Material bank, stone, bark, wood, grass, reed, foliage, fern, litter, heart;
            public Library()
            {
                // HDRP Layered Lit blends PBR responses, including normal, AO and
                // rain sheen. No transparent overlapping sheets or sorting edges.
                bank = Layered("Estuary • storm loam, wet shingle and salal duff",
                    M("574739", "dirt", .65f), M("595953", "gravel", .77f), M("36422e", "grass", .46f));
                stone = Layered("Riverstone • water-polished basalt and saxicolous moss",
                    M("384653", "rock", .746f), M("647785", "rock", .635f), M("455035", "grass", .54f));
                if (stone.HasProperty("_LayerCount"))
                {
                    for (int k = 0; k < 3; k++)
                    {
                        stone.SetFloat("_UVBase" + k, 5);
                        stone.SetFloat("_TexWorldScale" + k, k == 0 ? .59f : k == 1 ? .389f : 1.52f);
                    }
                    UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(stone);
                    UnityEditor.EditorUtility.SetDirty(stone);
                }
                bark = M("5a4836", "bark", .62f);
                wood = M("78573b", "wood", .52f);
                heart = M("937458", "wood", .63f);
                grass = M("526034", "grass", .49f);
                reed = M("938947", "grass", .43f);
                foliage = M("496640", "grass", .635f);
                fern = M("b5ccab", "fern", .59f);
                litter = M("a66c30", "dirt", .61f);
                MakeStoneLibrary();
                MakeFlora();
            }
        }

        public static void Build(Transform parent)
        {
            if (!parent) throw new ArgumentNullException(nameof(parent));
            Obstacles.Clear();
            CreekRocks.Clear();
            var root = Child(parent, "River corridor • eroded shelves and flood deposits");
            var library = new Library();
            foreach (int side in new[] { -1, 1 })
            {
                var strand = Child(root, side == 1 ? "North bank" : "South bank");
                var strip = new Strip(side);
                for (int x = -HalfSpan; x < HalfSpan; x += Patch)
                {
                    var cell = new Cell(strand, "Reach " + x + " to " + (x + Patch));
                    var rng = new Random(721790 + side * 30119 + 7 * x);
                    strip.Surface(cell, library.bank, x);
                    Stonework(cell, library, strip, x, rng);
                    Dress(cell, library, strip, x, rng);
                    cell.Complete();
                }
            }
            Creek(root, library);

            // This older decorative batch used free-floating rocks and tree
            // cards on the previous cut. Preserve it in the source scene.
            foreach (var filter in UnityEngine.Object.FindObjectsByType<MeshFilter>())
                if (filter.gameObject.scene == parent.gameObject.scene && filter.name.StartsWith("Alder River / bank ", StringComparison.Ordinal))
                    filter.gameObject.SetActive(false);
        }
    }
}
