using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace Alder
{
    // Build after BanksBuilder. All surface geometry is in a local stream frame:
    // +X downstream, +Z across, +Y up. The three channels never share MPBs,
    // layers or simulation state with the land, road, or old riprap submeshes.
    public static partial class RiverBuilder
    {
        enum Mode { River, Creek, Cut }

        sealed class Section
        {
            public Mode mode;
            public string name;
            public Vector3 origin;
            public Quaternion rotation;
            public float speed;
            public int columns;
            public Texture2D registration;
            public List<Vector3> obstacles = new List<Vector3>(); // x, radius, z
            public List<Vector4> jets = new List<Vector4>();
            public List<RiverFlow.Tile> tiles = new List<RiverFlow.Tile>();
            public Vector3 Local(Vector3 world) => Quaternion.Inverse(rotation) * (world - origin);
            public float Center(float x) => mode == Mode.River ? BanksBuilder.River(x) : mode == Mode.Creek ? CreekCenter(x) : 0;
            public float Elevation(float x) => mode == Mode.River ? -6.5f : mode == Mode.Creek ? CreekLevel(x) : -1.145f;
            public float Bank(float x, int side) => mode == Mode.River ? BanksBuilder.Edge(x,side) : mode == Mode.Creek ? 3.5f : 11.5f;

            public void Add(Vector3 p, float radius)
            {
                if (radius < .068f || !float.IsFinite(radius)) return;
                float d = p.z - Center(p.x);
                if (Abs(d) > Bank(p.x, d < 0 ? -1 : 1) + radius) return;
                obstacles.Add(new Vector3(p.x, radius, p.z));
            }
            public void AddAll(List<Vector4> world)
            {
                foreach (Vector4 v in world)
                    Add(Local(new Vector3(v.x, v.y, v.z)), v.w);
            }
        }

        static float CreekCenter(float x)
        {
            float u = Max(0, -x - 1.4f);
            return Min(u * 1.03f, 20) + (.44f * Sin(x * .96f) + .167f * Sin(x * 2.1f)) * Clamp01(Abs(x) * .48f) - Max(0,x - 1.6f) * .36f;
        }
        static float CreekLevel(float x) => -1.65f - x * .052f + .066f * Sin(-x * 1.87f) + .029f * Sin(x * 3.10f);

        // Original Kit.Ball rock shells consist of 8x5 separately UV-projected
        // quads. Read each rock's actual extents, ignoring moss, submerged beds
        // and banks above the waterline. This avoids respawning random boulders.
        static void ReadRocks(Section section, Renderer source)
        {
            if (!source || !source.TryGetComponent<MeshFilter>(out var filter)) return;
            Mesh mesh = filter.sharedMesh;
            if (!mesh || !mesh.isReadable) return;
            var verts = mesh.vertices;
            var materials = source.sharedMaterials;
            var toLocal = Matrix4x4.TRS(section.origin, section.rotation, Vector3.one).inverse * source.transform.localToWorldMatrix;
            const int indices = 8 * 5 * 6;
            for (int i = 0; i < materials.Length; i++)
            {
                if (!materials[i] || !materials[i].name.StartsWith("rock ", StringComparison.Ordinal)) continue;
                var ids = mesh.GetTriangles(i);
                if (ids.Length % indices != 0) continue;
                for (int k = 0; k < ids.Length; k += indices)
                {
                    var box = new Bounds(toLocal.MultiplyPoint3x4(verts[ids[k]]), Vector3.zero);
                    for (int j = k + 1; j < k + indices; j++) box.Encapsulate(toLocal.MultiplyPoint3x4(verts[ids[j]]));
                    float h = section.Elevation(box.center.x);
                    if (h < box.min.y - .04f || h > box.max.y + .04f || box.size.sqrMagnitude > 52) continue;
                    float radius = .86f * Sqrt(box.extents.x * box.extents.z);
                    float immersion = (box.center.y - h) / Max(box.extents.y,.05f);
                    section.Add(box.center, radius * Sqrt(Max(.15f, 1 - immersion * immersion)));
                }
            }
        }

        static void Suppress(AlderCurrent.Channel old)
        {
            if (old.target.sharedMaterials.Length == 1) { old.target.enabled = false; return; }
            // Only remove the old flat lid from the shared pumping-station
            // renderer. The source bank asset and all rock faces stay intact.
            var mf = old.target.GetComponent<MeshFilter>();
            var riprap = Object.Instantiate(mf.sharedMesh);
            riprap.name = "Intake • retained riprap without static lid";
            riprap.SetTriangles(Array.Empty<int>(), old.slot);
            Kit.Save(riprap);
            mf.sharedMesh = riprap;
        }

        public static void Build(Transform parent)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var source = Object.FindAnyObjectByType<AlderCurrent>();
            if (!source || source.channels == null) throw new InvalidOperationException("The original Alder channels are missing.");
            AlderCurrent.Channel a = default, b = default, c = default;
            foreach (var channel in source.channels)
            {
                if (!channel.target) continue;
                string key = channel.target.name;
                if (key.Contains("wind chop")) a = channel;
                else if (key.Contains("Fast water")) b = channel;
                else if (key.Contains("Pump cut")) c = channel;
            }
            if (!a.target || !b.target || !c.target)
                throw new InvalidOperationException("Could not register all three water surfaces. No original surface was disabled.");

            var deep = BakeSkin(false);
            var white = BakeSkin(true);
            var detail = a.target.sharedMaterials[a.slot].GetTexture("_DetailMap");
            var spray = SpraySkin(false);
            var sheet = SpraySkin(true);

            var river = new Section { name = "Alder River", mode = Mode.River, speed = 1.64f,
                rotation = Quaternion.identity, columns = 144 };
            var creek = new Section { name = "Fern Creek", mode = Mode.Creek, speed = 2.07f,
                origin = Builder.origins[4], rotation = Quaternion.Euler(0, Builder.headings[4], 0), columns = 88,
                registration = b.target.sharedMaterials[b.slot].GetTexture("_BaseColorMap") as Texture2D };
            var cut = new Section { name = "Pump channel", mode = Mode.Cut, speed = .86f,
                origin = Builder.World(8, new Vector3(-7, 0, 0)), rotation = Quaternion.Euler(0, Builder.headings[8] + 90, 0), columns = 144 };

            river.AddAll(BanksBuilder.Obstacles);
            creek.AddAll(BanksBuilder.CreekRocks);
            foreach (var renderer in Object.FindObjectsByType<MeshRenderer>())
                if (renderer.name.Contains("River stones and moss")) ReadRocks(creek, renderer);
            ReadRocks(cut, c.target);
            // World-transformed abutments land outside the normal river. Test
            // the footprints against the bank before adding a hydraulic wake.
            for (int side = -1; side <= 1; side += 2)
            {
                for (int j = -1; j <= 1; j++)
                    river.Add(Builder.World(2, new Vector3(j * 4.87f, -6.5f, side * 49.2f)), .78f);
                for (int j = 0; j < 8; j += 2)
                    cut.Add(cut.Local(Builder.World(8, new Vector3(side * .993f, -1.145f, -5.883f + j * 1.541f))), .102f);
            }
            foreach (float x in new[] { -6.42f, -3.804f })
                cut.Add(cut.Local(Builder.World(8, new Vector3(x, -1.145f, 5 - 1.64f - .923f))), .432f);

            int total = 0;
            foreach (var section in new[] { river, creek, cut })
            {
                var t = new GameObject(section.name + " • moving surface").transform;
                t.SetParent(parent, false);
                t.SetPositionAndRotation(section.origin, section.rotation);
                var material = Surface(section, deep, white, detail);
                var flow = t.gameObject.AddComponent<RiverFlow>();
                flow.surface = material;
                flow.speed = section.speed;
                flow.sprayMaterial = spray;
                flow.ringMaterial = sheet;
                if (section == river)
                {
                    // Finer along-stream samples at the bridge and landing.
                    for (int i = -50; i < 50; i++)
                    {
                        int rows = (i >= -4 && i < 4) ? 96 : 48;
                        total += Patch(section, t, material, i * 32, (i + 1) * 32, rows);
                    }
                }
                else if (section == creek)
                    for (int i = -2; i < 2; i++) total += Patch(section, t, material, i * 12.6f, (i + 1) * 12.6f, 168);
                else
                    for (int i = -1; i < 1; i++) total += Patch(section, t, material, i * 22, (i + 1) * 22, 144);

                flow.tiles = section.tiles.ToArray();
                section.jets.Sort((l,r) => l.x.CompareTo(r.x));
                flow.spindrift = section.jets.ToArray();
                Debug.Log($"{section.name}: {section.obstacles.Count} surveyed obstructions, {section.jets.Count} spray lips, {flow.tiles.Length} mesh tiles.");
            }

            // Stop old UV offsets after all replacements have succeeded.
            source.enabled = false;
            Suppress(a); Suppress(b); Suppress(c);
            Debug.Log($"Displaced channels • {total:N0} vertices in {watch.Elapsed.TotalSeconds:F1}s.");
        }

        struct Row
        {
            public float x, center, level, left, right;
        }

        struct Sample
        {
            public float lift, foam, chop, curl, shoal;
            public Vector2 drift;
        }

        static float Eddy(float x, float z) => PerlinNoise(x + 103.38f, z + 224.92f) - .5f;
        static float Sq(float v) => v * v;

        static Sample Bed(Section s, Row r, float d)
        {
            float x = r.x;
            float swell = Eddy(x * .19f, d * .283f);
            float rough = Eddy(x * .714f, d * 1.423f);
            float shore = (d < 0 ? r.left + d : r.right - d) - (s.mode == Mode.River ? 4.65f : 0);
            float shoal, phase, lift, foam;
            if (s.mode == Mode.River)
            {
                // Concentrate hydraulic jumps over the submerged shelves just
                // beyond the truss. Elsewhere break up the deep runs with
                // irregular riffles, leaving long lengths of smoother water.
                float shelf = Max(Ease(1 - Sq((x + 25 + d * .33f) / 10) - Sq((d - 8) / 20)),
                                  Ease(1 - Sq((x - 29 + d * .37f) / 12) - Sq((d + 9) / 17)));
                float shelfEdge = Max(Ease(1 - Sq((x + 7 - (d + 24) * .43f) / 13) - Sq((d + 24) / 12)),
                                      Ease(1 - Sq((x - 51 + (d + 17) * .42f) / 18) - Sq((d + 17) / 16)));
                shelf = Max(shelf, shelfEdge);
                float shallows = Ease((5.7f - shore + 2.6f * swell) * .25f);
                float run = Eddy(.037f * x - .012f * d, .061f * d + .013f * x);
                shoal = Max(shelf, .88f * Ease((run + swell * .26f - .034f) * 4.79f));
                shoal = Max(shoal, shallows * .67f);
                // Wind chop, meandering filaments and silt. Local pressure
                // fronts are superimposed separately so there is no common
                // wavelength or direction for the entire submerged shelf.
                float braid = Eddy(.096f * x - .021f * d, .59f * d + .052f * x + swell * .82f);
                float streak = Ease(1 - Abs(braid - .057f + .27f * rough) * 8.8f);
                float curl = Ease((.221f + .97f * swell + rough) * 2.6f);
                lift = (.039f * braid + .061f * rough - .034f) * shoal + .102f * swell + .018f * rough;
                foam = .014f + (.031f + .209f * streak * curl) * (.24f + shoal);
                foam += (.26f + .37f * curl) * Ease(1 - Abs(shore - .43f + swell * .95f + .34f * rough) / 1.46f);
            }
            else if (s.mode == Mode.Creek)
            {
                shoal = Ease(.364f + .39f * Cos(x * 1.87f) - .241f * Cos(x * 3.1f) + .39f * rough);
                phase = x * 6.21f + 1.83f * d + 3.56f * rough;
                float crest = Sq(Max(0, Sin(phase)));
                float dye = 0;
                if (s.registration && s.registration.isReadable)
                {
                    // The original fixed wake map becomes an influence mask:
                    // its fine foam now travels through the marked rapids.
                    float g = s.registration.GetPixelBilinear(.5f + d / 7, .5f + x / 50.4f).g;
                    dye = Ease((g - .194f) * 1.9f);
                }
                lift = .043f * rough + .051f * swell + (.092f * crest - .024f) * shoal;
                float ledge = Ease((Cos(1.87f * x + .46f * d) - .47f) * 1.9f) * Ease(1 - Sq(d / 3.44f));
                lift += ledge * (.077f * Cos(3.8f * x + .69f * d) + .037f * rough);
                foam = .049f + Max(dye * .96f, shoal * (.104f + .71f * crest)) + .24f * ledge;
            }
            else
            {
                // Two separate recirculation boils around the intake pipes.
                float sink = Min(Sq(d - .58f), Sq(d - 3.196f)) + Sq(x + 2.437f);
                shoal = Ease(1 - sink / 15.2f);
                phase = Sqrt(sink) * 7.7f + 1.14f * rough;
                float crest = Sq(Max(0, Sin(phase)));
                lift = .031f * rough + .044f * swell + shoal * (.072f * crest - .024f);
                foam = .033f + shoal * (.083f + .448f * crest);
            }

            // Smooth changes of width, meander and stream speed keep the
            // travelling fields in metres across adjoining mesh boundaries.
            float scale = s.mode == Mode.River ? 1 : .31f;
            float shear = scale * (swell * .46f + .51f * Sin(.18f * d + .073f * x) +
                                   1.78f * Eddy(.041f * x + .029f * d, .132f * d));
            float cross = scale * (.267f * swell + .33f * Sin(.243f * x + .084f * d)
                                   + 1.56f * Eddy(.09f * x, .046f * d + .033f * x));
            return new Sample { lift = lift, foam = foam, chop = rough, curl = swell, shoal = shoal, drift = new Vector2(cross, shear) };
        }

        // Each submerged obstruction generates a finite, oblique pressure jump.
        // Jitter is seeded in absolute channel metres, including a guard band
        // beyond the patch. Adjacent patches see identical crossing fronts.
        static void Riffles(Section s, Row[] rows, Vector3[] points, Sample[] flow, float step)
        {
            const float density = 4.14f, reach = 9.25f;
            int stride = s.columns + 1;
            int first = FloorToInt((rows[0].x - reach) * density);
            int last = CeilToInt((rows[rows.Length - 1].x + reach) * density);
            for (int id = first; id <= last; id++)
            {
                float x0 = (id + Bits(id, 417)) / density;
                float d0 = (Bits(id, 193) - .5f) * 71;
                float span = 1.75f + 3.73f * Bits(id, 82);
                float length = .631f + .826f * Bits(id, 73);
                float angle = (Bits(id, 97) - .5f) * 1.9f;
                float slope = Sin(angle), axis = Cos(angle);
                float bow = (Bits(id, 114) - .316f) * 1.6f;
                float power = .61f + .518f * Bits(id, 15);
                float lee = 1.18f + 1.04f * Bits(id, 632);
                float lean = (Bits(id, 712) - .5f) * .66f;
                int a = Max(0, FloorToInt((x0 - reach - rows[0].x) / step));
                int b = Min(rows.Length - 1, CeilToInt((x0 + reach - rows[0].x) / step));
                for (int i = a; i <= b; i++)
                {
                    Row row = rows[i];
                    float dx = row.x - x0;
                    if (Abs(dx) >= reach) continue;
                    float cols = s.columns / (row.left + row.right);
                    int lo = Max(0, FloorToInt((d0 + row.left - reach) * cols));
                    int hi = Min(s.columns, CeilToInt((d0 + row.left + reach) * cols));
                    for (int j = lo; j <= hi; j++)
                    {
                        int k = i * stride + j;
                        float dz = points[k].z - row.center - d0;
                        float r2 = dx * dx + dz * dz;
                        if (r2 >= reach * reach) continue;
                        ref Sample e = ref flow[k];
                        float v = (dz * axis - dx * slope + .28f * e.curl) / span;
                        if (Abs(v) >= 1) continue;
                        float u = (dx * axis + dz * slope + .64f * e.curl + .23f * e.chop) / length - bow * v * v;
                        if (u < -1.62f || u > 3.65f) continue;
                        float envelope = Ease((1 - Abs(v)) * 2.03f) * Ease((reach * reach - r2) * .082f);
                        // The downstream face tumbles into a hollow. A short
                        // returning eddy folds back at a different angle.
                        float face = Ease(1 - Abs(u) * (u < 0 ? .67f : 1.45f));
                        float backwater = Ease(1 - Abs(u - .94f) * 1.03f);
                        float kick = Ease(1 - Abs(u - lee - lean * v - .39f * e.chop) * 1.58f);
                        float turbulent = Clamp01(.206f + .86f * e.shoal + .19f * e.curl);
                        float gain = power * envelope * turbulent;
                        float h = gain * (.281f * face - .096f * backwater + .097f * kick);
                        e.lift += h * (1 - .57f * Ease(Abs(e.lift) * 3.65f));
                        float fold = Ease(1 - Abs(u - .14f + .37f * e.chop) * 1.98f);
                        float fringe = Ease(1 - Abs(Abs(v) - .59f - .18f * e.curl) * 5.2f);
                        float air = fold * (.83f + .57f * e.chop) + .25f * face + .48f * kick +
                                    .34f * fringe * backwater;
                        e.foam = Max(e.foam, air * gain);
                        e.drift += new Vector2(-slope * h, .38f * axis * h);
                    }
                }
            }
        }

        // A stationary pressure collar, two diverging shear lines and an
        // oscillatory downstream wake. Changes to U bend streamlines around
        // the obstacle. Changes to V compress the current at each shoulder.
        static void Break(Section s, Vector3 stone, Row[] rows, Vector3[] points, Sample[] flow, float step)
        {
            float r = stone.y;
            float eff = Max(r, s.mode == Mode.River ? .39f : .097f);
            float run = eff * 6.92f + (s.mode == Mode.River ? 2.14f : .39f);
            int a = Max(0, FloorToInt((stone.x - 3.36f * eff - rows[0].x) / step));
            int b = Min(rows.Length - 1, CeilToInt((stone.x + run - rows[0].x) / step));
            if (b < a) return;

            float center = s.Center(stone.x);
            float height = Min(s.mode == Mode.River ? .259f : .168f, .037f + .218f * r);
            int stride = s.columns + 1;
            for (int i = a; i <= b; i++)
            {
                Row row = rows[i];
                float dx = row.x - stone.x;
                float u = dx / eff;
                float tail = Clamp01(dx / run);
                float bend = (row.center - center) * Ease(1.4f * tail);
                float z = stone.z + bend;
                int left = i * stride;
                float cols = s.columns / (row.left + row.right);
                float m = (z - points[left].z) * cols;
                int p = Max(0, FloorToInt(m - eff * 3.56f * cols));
                int q = Min(s.columns, CeilToInt(m + eff * 3.56f * cols));
                for (int j = p; j <= q; j++)
                {
                    int k = left + j;
                    ref Sample sample = ref flow[k];
                    float dz = points[k].z - z;
                    float v = dz / eff;
                    float dist2 = u * u + v * v;
                    float dist = Sqrt(dist2);
                    float taper = Ease((3.34f - dist) * .77f);
                    float activity = Ease((r / eff) * 1.18f);
                    float deflect = taper * activity / Max(1, dist2);
                    sample.drift.x -= dz * deflect * .82f;
                    sample.drift.y += dx * deflect * .68f;
                    float ring = Ease(1 - Abs(dist - 1.14f + .37f * sample.chop + .11f * sample.curl) * 1.74f);
                    float bow = ring * (1 - .82f * Ease(.52f + .41f * u));
                    float line = .893f + tail * (1.62f - tail * 1.21f);
                    float wiggle = (.49f * Sin(2.46f * u + .47f * stone.z) + .76f * sample.curl) * tail;
                    float cross = Abs(Abs(v + wiggle + .42f * sample.chop) - line);
                    float shear = Ease(1 - cross / (.483f + .71f * tail));
                    float fade = Ease(.49f + u * .77f) * (1 - Ease(tail));
                    float pulse = .5f + .5f * Sin(4.04f * u + 1.98f * Abs(v) + 2.33f * sample.curl);
                    float wake = shear * fade;
                    float hollow = Ease(1 - Abs(v)) * fade;
                    float push = bow + wake * (.31f + .54f * pulse) - hollow * .31f;
                    sample.lift += height * push * activity;
                    float collar = Ease(1 - Abs(dist - 1.51f + .51f * sample.chop) * 2.28f);
                    float bubbles = Max(1.14f * bow, wake * (.58f + .57f * pulse) + .18f * hollow);
                    sample.foam = Max(sample.foam, bubbles * activity + .13f * ring + .33f * collar * (.54f + sample.curl));
                }
            }
        }

        static int Patch(Section s, Transform owner, Material material, float start, float end, int steps)
        {
            int stride = s.columns + 1, count = (steps + 1) * stride;
            float dx = (end - start) / steps;
            float overlap = s.mode == Mode.River ? 4.65f : 0;
            var rows = new Row[steps + 1];
            var verts = new Vector3[count];
            var colors = new Color32[count];
            var uv = new Vector2[count];
            var samples = new Sample[count];
            var indices = new int[steps * s.columns * 6];
            int t = 0;
            for (int i = 0; i <= steps; i++)
            {
                float x = i == steps ? end : start + i * dx;
                Row r = new Row { x = x, center = s.Center(x), level = s.Elevation(x),
                                  left = s.Bank(x, -1) + overlap, right = s.Bank(x, 1) + overlap };
                rows[i] = r;
                for (int j = 0; j <= s.columns; j++)
                {
                    int k = i * stride + j;
                    float d = LerpUnclamped(-r.left, r.right, j / (float)s.columns);
                    verts[k] = new Vector3(x, r.level, r.center + d);
                    samples[k] = Bed(s, r, d);
                    if (j == s.columns || i == steps) continue;
                    indices[t++] = k; indices[t++] = k + 1; indices[t++] = k + stride;
                    indices[t++] = k + 1; indices[t++] = k + stride + 1; indices[t++] = k + stride;
                }
            }

            if (s.mode == Mode.River) Riffles(s, rows, verts, samples, dx);
            foreach (var rock in s.obstacles) Break(s, rock, rows, verts, samples, dx);
            for (int i = 0; i <= steps; i++)
            {
                Row r = rows[i];
                for (int j = 0; j <= s.columns; j++)
                {
                    int k = i * stride + j;
                    Sample sample = samples[k];
                    float d = verts[k].z - r.center;
                    float cap = s.mode == Mode.River ? .46f : s.mode == Mode.Creek ? .263f : .215f;
                    verts[k].y += Clamp(sample.lift, -cap * .61f, cap);
                    uv[k] = new Vector2(d, r.x) + Vector2.ClampMagnitude(sample.drift, s.mode == Mode.River ? 2.23f : .757f);
                    float froth = Clamp01(sample.foam * (1 + .23f * sample.chop));
                    colors[k] = new Color32(Unit(froth), 0, 0, 255);
                    float shore = (d < 0 ? r.left + d : r.right - d) - overlap;
                    if (i == steps || froth < .59f || shore < .25f || sample.lift < .048f) continue;
                    float probability = s.mode == Mode.River ? .204f : s.mode == Mode.Creek ? .053f : .139f;
                    if (Bits(RoundToInt(r.x * 83.39f), RoundToInt(d * 31.49f)) > probability) continue;
                    s.jets.Add(new Vector4(r.x, verts[k].y, verts[k].z, froth));
                }
            }

            var mesh = new Mesh { name = $"{s.name} • {start:0.#} to {end:0.#} m" };
            mesh.vertices = verts;
            mesh.uv = uv;
            mesh.colors32 = colors;
            mesh.triangles = indices;
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            if (s.tiles.Count > 0)
            {
                // Both patches must displace in precisely the same direction
                // at a joint, including where sample density changes.
                Mesh prev = s.tiles[s.tiles.Count - 1].filter.sharedMesh;
                var normals = mesh.normals; var tangents = mesh.tangents;
                Array.Copy(prev.normals, prev.vertexCount - stride, normals, 0, stride);
                Array.Copy(prev.tangents, prev.vertexCount - stride, tangents, 0, stride);
                mesh.normals = normals;
                mesh.tangents = tangents;
            }
            Bounds volume = mesh.bounds;
            volume.Expand(.97f);
            mesh.bounds = volume;
            Kit.Save(mesh);

            var go = new GameObject(mesh.name);
            go.transform.SetParent(owner, false);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var rd = go.AddComponent<MeshRenderer>();
            rd.sharedMaterial = material;
            rd.shadowCastingMode = ShadowCastingMode.Off;
            rd.lightProbeUsage = LightProbeUsage.BlendProbes;
            rd.reflectionProbeUsage = ReflectionProbeUsage.BlendProbesAndSkybox;
            s.tiles.Add(new RiverFlow.Tile { filter = mf, start = start, end = end,
                rows = steps, cols = s.columns, margin = overlap });
            return count;
        }
    }
}

