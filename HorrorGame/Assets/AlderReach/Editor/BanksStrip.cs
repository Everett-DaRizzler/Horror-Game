using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class BanksBuilder
    {
        // Each profile contains a submerged toe, a gravel runnel, a depositional
        // shelf, a cut bank and a buried join. Compute the whole strand first.
        // Adjacent cells then have identical positions, UVs and vertex normals.
        sealed class Strip
        {
            const int Steps = 23;
            const int Pitch = 1;
            readonly Vector3[] p;
            readonly Vector2[] uv;
            readonly Color32[] ink;
            readonly float[] shore;
            public readonly int side;
            readonly int count;
            public readonly int extent;
            static float Offset(int j, float width)
            {
                switch (j)
                {
                    case 0: return -6.5f;
                    case 1: return -3.8f;
                    case 2: return -1.71f;
                    case 3: return -.65f;
                    case 4: return 0;
                    case 5: return .46f;
                    case 6: return 1.08f;
                    case 7: return 1.89f;
                    case 8: return 2.94f;
                    case 9: return 4.09f;
                    case 10: return 5.53f;
                    default: return Lerp(5.53f, width, (j - 10) / (Steps - 11f));
                }
            }

            public Strip(int side, int extent = HalfSpan)
            {
                this.side = side;
                this.extent = extent;
                count = 2 * extent / Pitch + 1;
                p = new Vector3[count * Steps];
                ink = new Color32[p.Length];
                uv = new Vector2[p.Length];
                shore = new float[count];
                for (int i = 0; i < count; i++)
                {
                    float x = i * Pitch - extent;
                    float mid = River(x), edge = Edge(x, side);
                    shore[i] = mid + side * edge;
                    float rough = N(x * .038f, 192 * side), wash = N(x * .141f, 41 * side);
                    float start = 2.78f + 1.32f * rough + .55f * wash + Max(0, 31 - edge) * .55f;
                    float lip = 53.3f + 1.8f * rough + 1.06f * N(x * .064f, 78 * side);
                    float join = 59.6f + .84f * rough;
                    float upland = Landscape.Ground(x, mid + side * 57.5f);
                    float top = Min(upland, 21.4f);
                    float slope = .156f + .041f * wash;
                    float v = 0;
                    for (int j = 0; j < Steps; j++)
                    {
                        int id = i * Steps + j;
                        float d = Offset(j, join - edge), r = d + edge;
                        float z = mid + side * r;
                        float silt = N(x * .29f, z * .419f), slump = N(x * .103f, z * .217f);
                        float fissure = N(.349f * x + .22f * z, .583f * z);
                        float grade = Landscape.Ground(x, z);
                        float run = Ease(start, lip - edge, d);
                        float ledge = .50f * Ease(.16f, .36f, run) + .50f * Ease(.37f, .84f, run);
                        float terracing = .126f + .10f * rough;
                        float terrace = Lerp(run, ledge, terracing);
                        float toe = Water + d * (d < 0 ? .315f : slope) + .061f * silt;
                        float low = Water + slope * Min(d, start + .8f);
                        float erosion = (.69f * slump + .31f * silt + .113f * fissure) * Ease(0, 3.5f, d)
                            * (1 - Ease(lip - edge - 6, lip - edge, d));
                        float y = Lerp(low, top + .17f, terrace) + erosion;
                        y = Lerp(toe, y, Ease(.06f, 2.71f, d));
                        // The coarse valley mesh remains a backstop on the
                        // steep outer canyon. The apron rolls underneath it.
                        y = Max(y, grade + .118f + .06f * silt);
                        y = Lerp(y, grade - .64f, Ease(lip, join, r));
                        if (j == 0) y = Min(y, grade - .27f);
                        // Keep the bank below the existing bridge deck and the
                        // paved shoulders on the two highway landings.
                        if (Abs(x) < 11.6f && r > 42)
                            y = Lerp(y, Min(y, grade - .17f), Ease(42, 47, r) * (1 - Ease(7.9f, 11.6f, Abs(x))));
                        p[id] = V(x, y, z);
                        if (j > 0)
                        {
                            float arc = Vector3.Distance(p[id], p[id - 1]);
                            v += Min(arc, (r - Abs(p[id - 1].z - mid)) * 2.4f);
                        }
                        // Keep the grain continuous at cell boundaries and
                        // stretch less texture over steep banks than a flat UV.
                        uv[id] = new Vector2(x * .373f + z * .029f, (v + edge + .12f * x) * .385f);
                        float moss = Ease(1.35f, 8.2f, d + slump * 2.1f + rough * 1.39f);
                        float pebble = (1 - moss) * Clamp01(.7f + .24f * silt + .18f * wash - .19f * fissure);
                        ink[id] = new Color(pebble, moss, 0, 1);
                    }
                }
            }

            public void Surface(Cell cell, Material material, int x0, int length = Patch)
            {
                int len = length / Pitch + 1, start = (x0 + extent) / Pitch * Steps;
                var pts = new Vector3[len * Steps];
                var normals = new Vector3[pts.Length];
                var tex = new Vector2[pts.Length];
                var col = new Color32[pts.Length];
                var tri = new int[6 * (len - 1) * (Steps - 1)];
                int index = 0;
                for (int i = 0; i < len; i++)
                    for (int j = 0; j < Steps; j++)
                    {
                        int id = i * Steps + j, k = id + start;
                        pts[id] = p[k];
                        tex[id] = uv[k];
                        col[id] = ink[k];
                        Vector3 cross = p[j == Steps - 1 ? k : k + 1] - p[j == 0 ? k : k - 1];
                        Vector3 along = p[k >= p.Length - Steps ? k : k + Steps] - p[k < Steps ? k : k - Steps];
                        normals[id] = (Vector3.Cross(cross, along) * side).normalized;
                        if (i == len - 1 || j == Steps - 1) continue;
                        int b = side > 0 ? id + 1 : id + Steps;
                        int c = side > 0 ? id + Steps : id + 1;
                        tri[index++] = id; tri[index++] = b; tri[index++] = c;
                        tri[index++] = c; tri[index++] = b; tri[index++] = id + Steps + 1;
                    }
                var mesh = new Mesh
                {
                    name = "Flood terrace • wet shingle and cut bank",
                    vertices = pts, normals = normals, uv = tex, colors32 = col, triangles = tri
                };
                mesh.RecalculateTangents();
                new Shape(mesh, material).Place(cell.parent, Vector3.zero, Quaternion.identity, Vector3.one, true, true);
            }

            int Column(float x, out float t)
            {
                float i = Clamp((x + extent) / Pitch, 0, count - 1);
                int k = Min(FloorToInt(i), count - 2);
                t = i - k;
                return k;
            }

            public float Margin(float x)
            {
                int i = Column(x, out float t);
                return Lerp(shore[i], shore[i + 1], t);
            }

            // Barycentric contact with the exact triangulated surface, including
            // the diagonal across each sloping quad. Avoids suspended stones and
            // floating roots on steep cut banks without a scene raycast.
            public Vector3 At(float x, float z, out Vector3 normal)
            {
                int k = Column(x, out float t) * Steps;
                for (int j = 0; j < Steps - 1; j++, k++)
                {
                    var a = p[k];
                    var b = p[k + 1];
                    var c = p[k + Steps];
                    var d = p[k + Steps + 1];
                    float high = Lerp(b.z, d.z, t);
                    if (side * (z - high) > 0 && j < Steps - 2) continue;
                    bool left = side * (z - Lerp(b.z, c.z, t)) <= 0;
                    normal = left ? Vector3.Cross(b - a, c - a) : Vector3.Cross(b - c, d - c);
                    normal = (normal * side).normalized;
                    var origin = left ? a : d;
                    float y = origin.y - ((x - origin.x) * normal.x + (z - origin.z) * normal.z) / Max(.001f, normal.y);
                    return V(x, y, z);
                }
                normal = Vector3.up;
                return V(x, Water, z);
            }

            public Vector3 AtMargin(float x, float distance, out Vector3 normal) =>
                At(x, Margin(x) + distance * side, out normal);
        }
    }
}
