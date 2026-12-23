using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class FieldInventory
    {
        enum Piece { Hood, Arm, Denim, Shoe }

        Material Textile(Material source)
        {
            string label = source.name;
            string key = "Downpour / " + label;
            Color color = source.GetColor("_BaseColor");
            if (label == "Bound knit seams") color = new Color(1.14f,1.13f,1.09f);
            if (label == "Indigo seams") color = new Color(.889f,.857f,.804f);
            if (label == "Worn selvedge") color = new Color(1.13f,1.087f,1.025f);
            if (label == "Washed ochre thread")
                return Plain(key,new Color(.702f,.527f,.326f), .027f,.329f);
            if (label.StartsWith("Washed spruce") || label == "Bound knit seams" || label == "Hood lining")
                return Weave(source, key, "Fleece", .86f, color);
            if (label.StartsWith("Bottle green"))
                return Weave(source, key, "Rib", .87f, color);
            if (label.StartsWith("Indigo") || label == "Worn selvedge")
                return Weave(source, key, "Denim", .79f, color);
            if (label.StartsWith("Timber"))
                return Weave(source, key, "Hide", 1.02f, color);
            if (label == "Waxed cotton cord")
                return Weave(source, key, "Rib", .68f, new Color(2.29f, 1.935f, 1.661f));
            if (label == "Oxidized eyelets")
                return Plain(key, new Color(.756f, .635f, .446f), .74f, .68f);
            if (label == "Round boot laces")
                return Weave(source, key, "Hide", .69f, new Color(.58f, .6f, .6f));
            if (label.StartsWith("Tread"))
                return Weave(source, key, "Shell", .48f, new Color(.202f, .175f, .145f), .01f, .08f, .64f);
            return source;
        }

        internal void Tailor(SkinnedMeshRenderer garment)
        {
            var source = garment.sharedMesh;
            if (!source || !source.isReadable) return;
            var label = garment.name;
            Piece piece = label == "Pullover" ? Piece.Hood : label == "Jeans" ? Piece.Denim :
                label.StartsWith("Boot") ? Piece.Shoe : Piece.Arm;
            bool mud = piece == Piece.Shoe || piece == Piece.Denim;
            var slots = new List<Material>(garment.sharedMaterials);
            int main = 0, cord = -1, edge = -1;
            for (int i = 0; i < slots.Count; i++)
            {
                string name = slots[i].name;
                if (name == "Waxed cotton cord") cord = i;
                if (name == "Bound knit seams") edge = i;
                if (name.StartsWith("Washed spruce") || name.StartsWith("Indigo ·") || name.StartsWith("Timber")) main = i;
                slots[i] = Textile(slots[i]);
            }
            if (!fitted.TryGetValue(source, out var mesh))
            {
                int seed = 1277 + (int)piece * 537 + (label.EndsWith("R") ? 379 : 0);
                fitted[source] = mesh = TailorMesh(source, piece, main, seed, mud, cord, edge);
            }
            slots.Add(Plain("Cold rain / " + piece,
                piece == Piece.Shoe ? new Color(.425f,.318f,.216f) :
                piece == Piece.Denim ? new Color(.302f,.367f,.447f) : new Color(.36f,.42f,.437f), .089f, .921f));
            if (mud) slots.Add(Plain("Silt / road spray", new Color(.254f,.196f,.142f), .012f, .434f));
            garment.sharedMesh = mesh;
            garment.sharedMaterials = slots.ToArray();
        }

        static float Fade(float a, float b, float p) => SmoothStep(0, 1, InverseLerp(a, b, p));
        static float Bell(float offset, float radius)
        {
            float t = offset / radius;
            return Exp(-t*t);
        }

        // The curved upper has steep sides at the eyelets. Measure distance
        // along each cross section, instead of treating it like a flat panel.
        static void UnwrapShoe(List<Vector3> points, List<Vector2> uv)
        {
            const int half = 17, across = 35, runs = 63;
            if (uv.Count < across * runs) return;
            const float repeat = .182f;
            float length = 0;
            for (int row = 0; row < runs; row++)
            {
                int mid = row * across + half;
                if (row > 0)
                    length += Vector3.Distance(points[mid - across], points[mid]);
                uv[mid] = new Vector2(.47f, length / repeat);
                for (int side = -1; side <= 1; side += 2)
                {
                    float width = 0;
                    for (int k = 1; k <= half; k++)
                    {
                        int i = mid + side * k;
                        width += Vector3.Distance(points[i], points[i - side]);
                        uv[i] = new Vector2(.47f + side * width / repeat, length / repeat);
                    }
                }
            }
        }

        // Rest-space offsets apply to all panels, welt rolls and stitching
        // together. The original bind poses and four joint influences survive.
        static Vector3 Ease(Vector3 p, Piece piece)
        {
            float x = p.x, y = p.y, z = p.z, side = Sign(x), across = Abs(x);
            if (piece == Piece.Hood)
            {
                float throat = Fade(.044f, .127f, z) * Fade(.174f, .068f, across) * Fade(1.326f, 1.451f, y);
                float roll = Fade(1.412f, 1.516f, y) * Bell(across - .115f, .052f);
                float yoke = Bell(y - (1.392f - .36f * across), .071f);
                float ease = Bell(y - 1.084f + .114f * x, .077f);
                float relief = .0024f * yoke * Sin(134 * y + 61 * across + 5 * z + side * .84f)
                    + .0039f * ease * Sin(157 * y + 24 * x + .84f * Sin(37 * x + 15 * z))
                    + .0022f * Bell(y - 1.26f, .15f) * Sin(63 * x - 17 * y + 1.53f * Sin(y * 18 + x * 4))
                    + .0015f * roll * Sin(103 * z + x * 34) + .0026f * throat * Sin(67 * x + 30 * y);
                p.x += .005f * throat + .006f * side * roll + x * 5.1f * relief;
                p.y += (.015f + .0028f * Sin(62 * x + .5f)) * throat + .0028f * roll;
                p.z += z * 6.36f * relief - .004f * throat;
            }
            else if (piece == Piece.Arm)
            {
                float center = .361f - (y - .926f) * .216f - .043f * Fade(1.15f, 1.378f, y);
                float front = .044f - (y - .926f) * .202f + .046f * Fade(1.17f, 1.38f, y);
                float a = Atan2(across - center, z - front);
                float fore = Bell(y - 1.085f, .093f);
                float bend = Bell(y - 1.177f, .058f);
                float shoulder = Bell(y - 1.355f, .088f);
                float cuff = Fade(1.009f, .943f, y);
                float f = .0028f * fore * Sin(175 * y - 1.8f * Sin(a) + side * .74f)
                    + .0032f * bend * Cos(133 * y + 2.4f * Cos(2*a + side * .57f))
                    + .0028f * shoulder * Sin(6 * a + 15 * y + .82f * Cos(53*y - a)) - .0027f * cuff;
                p.x += side * f * Sin(a);
                p.z += f * Cos(a);
                p.y -= .005f * cuff;
            }
            else if (piece == Piece.Denim)
            {
                float a = Atan2(across - .104f, z - .015f);
                float tension = Bell(y - .536f + side*.011f, .084f);
                float ankle = Bell(y - .214f, .065f);
                float hip = Bell(y - .732f, .086f) * Fade(-.016f, .054f, z);
                float f = .0042f * tension * Sin(152*y - 4 * Sin(a + side*.54f) + .51f*Sin(48*y))
                    + .0043f * ankle * Sin(140*y + 2*Sin(2*a + side) + .6f*Sin(5*a))
                    + .0026f * hip * Sin(156*y - 43*across + 2*Sin(25*x))
                    + .0021f * Bell(y - .39f, .225f) * Sin(7*a + 12*y + side*.93f);
                p.x += side * f * Sin(a);
                p.z += f * Cos(a);
            }
            else
            {
                float vamp = Bell(z - .123f, .044f) * Fade(.047f, .088f, y);
                p.y += .00176f * vamp * Sin(315 * z + 54 * across + 15 * y + side * .79f);
            }
            return p;
        }

        Mesh TailorMesh(Mesh source, Piece piece, int main, int seed, bool mud, int cord, int edge)
        {
            Mesh result = Own(new Mesh { name = "Storm / " + source.name, indexFormat = IndexFormat.UInt32 });
            var rng = new System.Random(seed);
            float Unit() => (float)rng.NextDouble();
            int count = source.vertexCount, n = source.subMeshCount;
            var v = new List<Vector3>(count + 5500);
            var uv = new List<Vector2>(count + 5500);
            var skin = new List<BoneWeight>(count + 5500);
            source.GetVertices(v);
            source.GetUVs(0, uv);
            if (piece == Piece.Shoe) UnwrapShoe(v, uv);
            skin.AddRange(source.boneWeights);
            var ns = source.normals;
            var before = new Vector3[count];
            var after = new Vector3[count];
            var old = v.ToArray();
            int[][] sections = new int[n][];
            for (int sub = 0; sub < n; sub++) sections[sub] = source.GetTriangles(sub);
            Vector2Int pocket = Pocket(sections[main], piece, v);
            bool InPocket(int i) => i >= pocket.x && i < pocket.y;
            for (int i = 0; i < count; i++)
                v[i] = Drape(Ease(v[i], piece), piece, InPocket(i));
            for (int sub = 0; sub < n; sub++)
            {
                var tris = sections[sub];
                for (int t = 0; t < tris.Length; t += 3)
                {
                    int a = tris[t], b = tris[t+1], c = tris[t+2];
                    Vector3 b0 = Vector3.Cross(old[b]-old[a], old[c]-old[a]);
                    Vector3 b1 = Vector3.Cross(v[b]-v[a], v[c]-v[a]);
                    before[a] += b0; before[b] += b0; before[c] += b0;
                    after[a] += b1; after[b] += b1; after[c] += b1;
                }
            }
            // Carry the deformation into the shading normals without opening
            // the welded UV seams of the original garment.
            for (int i = 0; i < count; i++)
                ns[i] = (ns[i] + after[i].normalized - before[i].normalized).normalized;
            var normals = new List<Vector3>(ns);
            var drops = new List<int>();
            var grit = new List<int>();
            var panel = sections[main];
            int budget = piece == Piece.Hood ? 438 : piece == Piece.Denim ? 170 : piece == Piece.Arm ? 205 : 60;
            void Deposit(bool dirt, int goal, List<int> indices)
            {
                for (int trial = 0, hits = 0; trial < goal * 44 && hits < goal; trial++)
                {
                    int f = rng.Next(panel.Length / 3) * 3;
                    int ia = panel[f], ib = panel[f+1], ic = panel[f+2];
                    float wa = Unit(), wb = Unit();
                    if (wa + wb > 1) { wa = 1 - wa; wb = 1 - wb; }
                    float wc = 1 - wa - wb;
                    var p = v[ia] * wa + v[ib] * wb + v[ic] * wc;
                    var normal = (ns[ia] * wa + ns[ib] * wb + ns[ic] * wc).normalized;
                    if (normal.sqrMagnitude < .8f) continue;
                    if (dirt)
                    {
                        if (piece == Piece.Denim && p.y > .217f + .194f * Pow(Unit(), 3)) continue;
                        if (piece == Piece.Shoe && p.y > .046f + .076f * Unit()) continue;
                    }
                    else
                    {
                        float catchment = Clamp01(.27f + .93f * normal.y);
                        if (piece == Piece.Hood && p.y < 1.332f) catchment *= .23f;
                        if (piece == Piece.Arm && p.y < 1.228f) catchment *= .62f;
                        if (Unit() > catchment) continue;
                    }
                    hits++;
                    int root = v.Count, edges = dirt ? 7 : 6;
                    float size = dirt ? .00083f + .00352f * Pow(Unit(), 2) : .00061f + .00134f * Pow(Unit(), 2);
                    Vector3 right = Vector3.Cross(Abs(normal.y) > .92f ? Vector3.forward : Vector3.up, normal).normalized;
                    Vector3 up = Vector3.Cross(normal, right);
                    float stretch = 1 + (1 - Abs(normal.y)) * Unit() * (dirt ? .52f : .88f);
                    float angle = Unit() * PI;
                    var weight = skin[wa > wb && wa > wc ? ia : wb > wc ? ib : ic];
                    void Point(Vector3 point, Vector3 dir, Vector2 tex)
                    {
                        v.Add(point); normals.Add(dir); uv.Add(tex); skin.Add(weight);
                    }
                    Point(p + normal * (size * (dirt ? .14f : .59f)), normal, new Vector2(.5f,.5f));
                    for (int j = 0; j < edges; j++)
                    {
                        float t = 2 * PI * j / edges + angle;
                        float x = Cos(t), y = Sin(t);
                        float r = size * (dirt ? .38f + Unit() * .87f : 1f);
                        var offset = (right * x + up * (y * stretch)) * r;
                        Point(p + offset + normal * (dirt ? .00013f : -.00008f),
                            (normal + offset.normalized * (dirt ? .32f : 1.49f)).normalized,
                            new Vector2(.5f+.5f*x,.5f+.5f*y));
                        indices.Add(root); indices.Add(root+1+j); indices.Add(root+1+(j+1)%edges);
                    }
                }
            }
            Deposit(false, budget, drops);
            if (mud) Deposit(true, piece == Piece.Shoe ? 104 : 288, grit);

            result.SetVertices(v);
            result.SetNormals(normals);
            result.SetUVs(0, uv);
            var detail = new Vector2[v.Count];
            for (int i = 0; i < count; i++)
                detail[i] = PanelWear(piece, old[i], ns[i], InPocket(i));
            result.SetUVs(1, detail);
            result.bindposes = source.bindposes;
            result.boneWeights = skin.ToArray();
            result.subMeshCount = n + (mud ? 2 : 1);
            for (int i = 0; i < n; i++) result.SetTriangles(sections[i], i, false);
            result.SetTriangles(drops, n, false);
            if (mud) result.SetTriangles(grit, n + 1, false);
            result.RecalculateTangents();
            result.RecalculateBounds();
            if (piece == Piece.Hood && cord >= 0 && edge >= 0)
                FieldCords.Stitch(result, v, sections[cord], sections[edge]);
            if (piece == Piece.Denim) UnloadPocket(result, v, pocket, count);
            return result;
        }
    }
}
