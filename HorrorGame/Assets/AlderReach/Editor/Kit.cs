using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using Object = UnityEngine.Object;

namespace Alder
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Kit
    {
        public static string path;
        public static Transform parent;
        public static Matrix4x4 local = Matrix4x4.identity;
        static int part, num;
        static long texturePixels;
        static string dest;
        static void Next()
        {
            path = dest + "/Mesh bank " + (++part).ToString("00") + ".asset";
            num = 0;
            texturePixels = 0;
            var obj = ScriptableObject.CreateInstance<AlderBank>();
            obj.name = "Mesh bank";
            AssetDatabase.CreateAsset(obj, path);
        }

        static Stack<Matrix4x4> stack = new Stack<Matrix4x4>();
        public static Dictionary<string, Material> mats = new Dictionary<string, Material>();
        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        public static void Push(Vector3 offset, Vector3 euler = default)
        {
            stack.Push(local);
            local *= Matrix4x4.TRS(offset, Quaternion.Euler(euler), Vector3.one);
        }

        public static void Pop()
        {
            local = stack.Pop();
        }

        public static Color C(string hex)
        {
            return ColorUtility.TryParseHtmlString("#" + hex.TrimStart('#'), out var v) ? v : Color.gray;
        }

        public static void Start(string folder)
        {
            dest = folder;
            num = part = 0;
            mats.Clear();
            stack.Clear();
            local = Matrix4x4.identity;
            Clear();
            Next();
        }

        public static void Save(Object o)
        {
            if (o is Mesh mesh)
            {
                if (num + mesh.vertexCount > 176000 && num > 0)
                    Next();
                num += mesh.vertexCount;
            }

            // The furniture palette writes many mipmapped RGBA textures before
            // the next mesh. Bound those banks independently of vertex counts.
            if (o is Texture2D texture && texture.format == TextureFormat.RGBA32)
            {
                const long maxPixels = 12L * 1024 * 1024; // 64 MiB with a full mip chain
                long pixels = (long)texture.width * texture.height;
                if (texturePixels > 0 && texturePixels + pixels > maxPixels)
                    Next();
                texturePixels += pixels;
            }

            AssetDatabase.AddObjectToAsset(o, path);
        }

        static Texture2D T(string key) => AssetDatabase.LoadAssetAtPath<Texture2D>(Pack.Art + key);
        public static Material M(string hex, string surface = "paint", float smooth = .42f, float metal = 0)
        {
            string id = surface + " " + hex + " " + smooth + " " + metal;
            if (mats.TryGetValue(id, out var cached))
                return cached;
            var m = new Material(Shader.Find("HDRP/Lit"))
            {
                name = id,
                enableInstancing = true
            };
            mats[id] = m;
            Color color = C(hex);
            bool cut = surface.StartsWith("Fir") || surface == "fern" || surface == "twig" || surface == "Type";
            bool glass = surface == "glass";
            bool water = surface == "water";
            if (water)
                surface = "plain";
            var tex = T(surface + ".png");
            if (tex)
            {
                m.SetTexture("_BaseColorMap", tex);
                if (!cut && surface != "Map")
                {
                    for (int i = 0; i < 3; i++)
                        color[i] = Mathf.Min(1.25f, color[i] * 1.29f);
                    m.SetTexture("_NormalMap", T(surface + "_n.jpg"));
                    m.SetFloat("_NormalScale", surface == "paint" ? .14f : surface == "wood" ? .55f : surface == "metal" ? .46f : surface == "asphalt" ? .61f : .85f);
                    m.SetTexture("_MaskMap", T(surface + "_m.png"));
                    m.SetFloat("_SmoothnessRemapMin", Mathf.Clamp01(smooth - .27f));
                    m.SetFloat("_SmoothnessRemapMax", Mathf.Clamp01(smooth + .20f));
                    m.SetFloat("_MetallicRemapMin", metal);
                    m.SetFloat("_MetallicRemapMax", metal);
                }
            }

            if (glass)
            {
                color.a = metal;
                metal = 0;
                m.SetFloat("_SurfaceType", 1);
                m.SetFloat("_BlendMode", 0);
                m.SetFloat("_TransparentZWrite", 0);
                m.renderQueue = 3000;
            }

            if (cut)
            {
                m.SetFloat("_AlphaCutoffEnable", 1);
                m.SetFloat("_AlphaCutoff", surface == "Type" ? .42f : .29f);
                m.renderQueue = 2450;
            }

            if (surface == "glow")
            {
                m.SetColor("_EmissiveColor", color.linear * metal);
                metal = 0;
            }

            if (surface == "Map")
                m.SetColor("_EmissiveColor", new Color(.02f, .016f, .012f));
            m.SetFloat("_DoubleSidedEnable", 1);
            m.SetFloat("_DoubleSidedNormalMode", 1);
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Metallic", metal);
            m.SetFloat("_Smoothness", smooth);
            if (water)
            {
                m.SetTexture("_NormalMap", T("asphalt_n.jpg"));
                m.SetFloat("_NormalScale", .33f);
            }

            HDMaterial.ValidateMaterial(m);
            Save(m);
            return m;
        }

        public static Material Glass(string hex = "87a7a0", float alpha = .24f) => M(hex, "glass", .88f, alpha);
        public static Material Glow(string hex, float nits = 12f) => M(hex, "glow", .43f, nits);
        public static void Lamp(Vector3 pos, string hex, float lumens, float range)
        {
            var ob = new GameObject("Practical " + hex);
            ob.transform.SetParent(parent, false);
            ob.transform.localPosition = local.MultiplyPoint3x4(pos);
            var l = ob.AddComponent<Light>();
            l.type = LightType.Point;
            var hd = ob.AddComponent<HDAdditionalLightData>();
            if (parent.name.Contains("Route 6"))
                hd.affectSpecular = false;
            l.lightUnit = LightUnit.Lumen;
            l.intensity = lumens * (parent.name.Contains("Community Hall") ? .62f : parent.name.Contains("Ranger Office") ? .65f : parent.name.Contains("Pump House") ? .76f : 1);
            l.range = range * 1.11f;
            l.color = C(hex);
            l.shadows = LightShadows.None;
        }

        static List<Vector3> verts = new List<Vector3>();
        static List<Vector2> uv = new List<Vector2>();
        static Dictionary<Material, List<int>> tris = new Dictionary<Material, List<int>>();
        static string label = "Structure";
        static void Clear()
        {
            verts.Clear();
            uv.Clear();
            tris.Clear();
        }

        public static GameObject Flush(bool collider = true)
        {
            if (verts.Count == 0)
                return null;
            var mesh = new Mesh
            {
                name = label,
                indexFormat = verts.Count > 65530 ? IndexFormat.UInt32 : IndexFormat.UInt16
            };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uv);
            mesh.subMeshCount = tris.Count;
            int j = 0;
            foreach (var kv in tris)
                mesh.SetTriangles(kv.Value, j++, false);
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            Save(mesh);
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var rd = go.AddComponent<MeshRenderer>();
            rd.sharedMaterials = tris.Keys.ToArray();
            if (collider && mesh.vertexCount < 180000)
                go.AddComponent<MeshCollider>().sharedMesh = mesh;
            Clear();
            return go;
        }

        public static void Group(string name)
        {
            Flush();
            label = name;
        }

        static List<int> Sub(Material m)
        {
            if (!tris.TryGetValue(m, out var t))
                tris[m] = t = new List<int>();
            return t;
        }

        public static void Panel(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Material m, float u, float v, float w, float h)
        {
            int i = verts.Count;
            var t = Sub(m);
            verts.Add(local.MultiplyPoint3x4(a));
            verts.Add(local.MultiplyPoint3x4(b));
            verts.Add(local.MultiplyPoint3x4(c));
            verts.Add(local.MultiplyPoint3x4(d));
            uv.Add(new Vector2(u, v));
            uv.Add(new Vector2(u + w, v));
            uv.Add(new Vector2(u + w, v + h));
            uv.Add(new Vector2(u, v + h));
            t.Add(i);
            t.Add(i + 1);
            t.Add(i + 2);
            t.Add(i);
            t.Add(i + 2);
            t.Add(i + 3);
        }

        public static void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Material mat)
        {
            float scale = mat.name.StartsWith("asphalt") ? .12f : mat.name.StartsWith("wood") ? .65f : .42f;
            Panel(a, b, c, d, mat, Mathf.Repeat(a.x * .4f + a.z * .357f, 1), Mathf.Repeat(a.y * .5f + a.z * .22f, 1), (a - b).magnitude * scale, (d - a).magnitude * scale);
        }

        static void Face(Vector3 p, Vector3 x, Vector3 y, Material m) => Quad(p - x - y, p + x - y, p + x + y, p - x + y, m);
        static void Cube(Vector3 o, Vector3 x, Vector3 y, Vector3 z, Material m)
        {
            Face(o + z, x, y, m);
            Face(o - z, x, -y, m);
            Face(o + x, y, z, m);
            Face(o - x, z, y, m);
            Face(o + y, x, -z, m);
            Face(o - y, x, z, m);
        }

        public static void Box(Vector3 center, Vector3 size, Material mat, Vector3 euler = default)
        {
            var q = Quaternion.Euler(euler);
            Cube(center, q * Vector3.right * size.x * .5f, q * Vector3.up * size.y * .5f, q * Vector3.forward * size.z * .5f, mat);
        }

        static Vector3 Side(Vector3 v) => Vector3.Cross(v, Mathf.Abs(v.y) > .999f ? Vector3.forward : Vector3.up).normalized;
        public static void Beam(Vector3 a, Vector3 b, float width, float depth, Material mat)
        {
            var x = (b - a).normalized;
            var z = Side(x);
            Cube((a + b) * .5f, (b - a) * .5f, Vector3.Cross(z, x) * width * .5f, z * depth * .5f, mat);
        }

        public static void Rod(Vector3 a, Vector3 b, float radius, Material mat, int sides = 10) => Cone(a, b, radius, radius, mat, sides);
        public static void Cone(Vector3 a, Vector3 b, float r, float r2, Material m, int sides)
        {
            var y = (b - a).normalized;
            var x = Side(y);
            var z = Vector3.Cross(y, x);
            var prev = x;
            for (int j = 1; j <= sides; j++)
            {
                float k = j * Mathf.PI * 2 / sides;
                var p = x * Mathf.Cos(k) + z * Mathf.Sin(k);
                Panel(a + prev * r, a + p * r, b + p * r2, b + prev * r2, m, (j - 1) * r * 3 / sides, 0, r * 3 / sides, (b - a).magnitude * .38f);
                if (j > 1 && j < sides)
                {
                    Tri(a + x * r, a + p * r, a + prev * r, m);
                    Tri(b + x * r2, b + prev * r2, b + p * r2, m);
                }

                prev = p;
            }
        }

        public static void Tri(Vector3 a, Vector3 b, Vector3 c, Material m)
        {
            int i = verts.Count;
            var t = Sub(m);
            verts.Add(local.MultiplyPoint3x4(a));
            verts.Add(local.MultiplyPoint3x4(b));
            verts.Add(local.MultiplyPoint3x4(c));
            uv.Add(Vector2.zero);
            uv.Add(Vector2.right);
            uv.Add(Vector2.up);
            t.Add(i);
            t.Add(i + 1);
            t.Add(i + 2);
        }

        public static void Ball(Vector3 center, Vector3 size, Material mat, Vector3 euler = default)
        {
            Quaternion q = Quaternion.Euler(euler);
            if (mat.name.StartsWith("rock "))
            {
                // Project by the main axis of each face, keeping moss and fissures at world scale.
                float salt = center.x * 1.87f + center.y * .8f;
                Vector3 Rock(int lat, int lon)
                {
                    float t = lat * Mathf.PI * .2f, h = (lon % 8) * Mathf.PI * .25f;
                    var dir = V(Mathf.Sin(t) * Mathf.Cos(h), Mathf.Cos(t), Mathf.Sin(t) * Mathf.Sin(h));
                    float scale = .83f + .34f * Mathf.PerlinNoise(dir.x * 3 + salt, dir.y + dir.z * 2 + 52);
                    return center + q * Vector3.Scale(size * .48f, dir) * scale;
                }

                for (int ix = 0; ix < 8; ix++)
                    for (int iy = 0; iy < 5; iy++)
                    {
                        var a = Rock(iy, ix);
                        var b = Rock(iy, ix + 1);
                        var c = Rock(iy + 1, ix + 1);
                        var d = Rock(iy + 1, ix);
                        var normal = Vector3.Cross(c - a, d - b).normalized;
                        float nx = Mathf.Abs(normal.x), ny = Mathf.Abs(normal.y), nz = Mathf.Abs(normal.z);
                        Vector2 UV(Vector3 p) => .415f * (ny > nx && ny > nz ? new Vector2(p.x, p.z) : nz > nx ? new Vector2(p.x, p.y) : new Vector2(p.z, p.y));
                        int id = verts.Count;
                        Panel(a, b, c, d, mat, 0, 0, 1, 1);
                        uv[id] = UV(a);
                        uv[id + 1] = UV(b);
                        uv[id + 2] = UV(c);
                        uv[id + 3] = UV(d);
                    }

                return;
            }

            Vector3 P(int i, int j)
            {
                float t = i * Mathf.PI * .2f, h = j * Mathf.PI * .25f;
                return center + q * Vector3.Scale(size * .5f, V(Mathf.Sin(t) * Mathf.Cos(h), Mathf.Cos(t), Mathf.Sin(t) * Mathf.Sin(h)));
            }

            for (int j = 0; j < 8; j++)
                for (int i = 0; i < 5; i++)
                    Quad(P(i, j), P(i, j + 1), P(i + 1, j + 1), P(i + 1, j), mat);
        }

        public static void Text(string text, Vector3 pos, float height, Material mat, float yaw = 0)
        {
            string hex = ColorUtility.ToHtmlStringRGB(mat.GetColor("_BaseColor"));
            var m = M(hex, "Type", .32f);
            float x = 0;
            float W(char c) => ("I1il.,: !'".Contains(c) ? .38f : "MW".Contains(c) ? 1f : .76f) * height;
            x = -text.Sum(c => W(c)) * .5f;
            var q = Quaternion.Euler(0, yaw, 0);
            foreach (char ch in text)
            {
                int i = ch >= 32 && ch < 128 ? ch : 45;
                float w = W(ch);
                x += w * .5f;
                if (ch != ' ')
                {
                    var p = pos + q * V(x, 0, 0);
                    var a = q * V(height * .8f, 0, 0);
                    var b = V(0, height * .8f, 0);
                    Panel(p - a - b, p + a - b, p + a + b, p - a + b, m, i % 16 / 16f, 1 - (i / 16 + 1) / 16f, 1 / 16f, 1 / 16f);
                }

                x += w * .5f;
            }
        }
    }
}
