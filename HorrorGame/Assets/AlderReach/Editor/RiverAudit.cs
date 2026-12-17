using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace Alder
{
    // Read-only verification. Call in Edit Mode after generation, then twice in
    // Play Mode after LateUpdate to compare actual shader phases and heights.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class RiverAudit
    {
        sealed class Gauge
        {
            public double time;
            public readonly float[] levels = new float[17];
        }
        static readonly Dictionary<string, Gauge> prior = new Dictionary<string, Gauge>();

        static void Require(bool ok, string m)
        {
            if (!ok) throw new InvalidOperationException("Water audit • " + m);
        }

        public static string Check(Transform parent = null)
        {
            var reaches = parent ? parent.GetComponentsInChildren<RiverFlow>(true) : Object.FindObjectsByType<RiverFlow>();
            Require(reaches.Length == 3, "Expected river, creek and pump channel, got " + reaches.Length);
            var text = new StringBuilder(512);
            var pts = new List<Vector3>();
            var dirs = new List<Vector3>();
            var uv = new List<Vector2>();
            var tint = new List<Color32>();
            if (!Application.isPlaying) prior.Clear();
            foreach (var reach in reaches)
            {
                string name = reach.name;
                var tiles = reach.tiles;
                Require(tiles != null && tiles.Length > 0, name + " lacks surface geometry");
                var mat = tiles[0].filter.GetComponent<MeshRenderer>().sharedMaterial;
                Require(mat && mat.shader && mat.shader.isSupported, name + " unsupported shader");
                Require(mat.IsKeywordEnabled("_VERTEX_DISPLACEMENT") && mat.IsKeywordEnabled("_LAYER_MASK_VERTEX_COLOR_MUL") &&
                        mat.IsKeywordEnabled("_HEIGHTMAP0") && mat.IsKeywordEnabled("_HEIGHTMAP1"), name + " lost displacement keywords");
                Require(mat.GetFloat("_HeightAmplitude0") > .05f && mat.GetFloat("_HeightAmplitude1") > .05f, name + " no vertical movement");
                Require(reach.sprayMaterial && reach.ringMaterial, name + " lacks spray or impact material");

                int count = 0, froth = 0, joins = 0, width = tiles[0].cols + 1;
                var edge = new Vector3[width];
                var normals = new Vector3[width];
                var flow = new Vector2[width];
                var foam = new byte[width];
                float positionError = 0, flowError = 0, normalError = 0;
                for (int i = 0; i < tiles.Length; i++)
                {
                    var tile = tiles[i];
                    Require(tile.filter && tile.filter.sharedMesh, name + " missing surface " + i);
                    var mesh = tile.filter.sharedMesh;
                    var renderer = tile.filter.GetComponent<MeshRenderer>();
                    Require(renderer && renderer.enabled && renderer.sharedMaterial == mat, name + " material mismatch " + i);
                    Require(mesh.vertexCount == (tile.rows + 1) * width &&
                            mesh.GetIndexCount(0) == tile.rows * tile.cols * 6, name + " bad topology " + i);
                    mesh.GetVertices(pts); mesh.GetNormals(dirs); mesh.GetUVs(0, uv); mesh.GetColors(tint);
                    count += pts.Count;
                    for (int k = 0; k < pts.Count; k++)
                    {
                        if (tint[k].r > 111) froth++;
                        if (!float.IsFinite(pts[k].sqrMagnitude + dirs[k].sqrMagnitude + uv[k].sqrMagnitude))
                            throw new InvalidOperationException("Nonfinite surface sample in " + mesh.name);
                    }
                    for (int j = 0; j < width; j++)
                    {
                        if (i > 0)
                        {
                            positionError = Max(positionError, (edge[j] - pts[j]).magnitude);
                            flowError = Max(flowError, (flow[j] - uv[j]).magnitude);
                            normalError = Max(normalError, (normals[j] - dirs[j]).magnitude);
                            if (foam[j] != tint[j].r) throw new InvalidOperationException(name + " foam seam " + i + " / " + j);
                            joins++;
                        }
                        int last = pts.Count - width + j;
                        edge[j] = pts[last]; flow[j] = uv[last]; normals[j] = dirs[last]; foam[j] = tint[last].r;
                    }
                }

                Require(positionError < .0001f && flowError < .0001f && normalError < .0001f, name + " open seam");
                Require(froth > 0, name + " has no discernible areas of whitewater");
                text.Append($"{name} | {count:N0} vertices, {joins:N0} matched boundary samples, " +
                            $"{froth * 100f / count:F2}% active foam, {reach.spindrift.Length} spray points");
                if (Application.isPlaying)
                {
                    var tile = tiles[tiles.Length / 2];
                    tile.filter.sharedMesh.GetVertices(pts);
                    var g = new Gauge { time = Time.timeAsDouble };
                    bool repeat = prior.TryGetValue(name, out var previous) && g.time - previous.time >= .012;
                    float delta = 0;
                    Vector3 test = Vector3.zero;
                    for (int i = 0; i < g.levels.Length; i++)
                    {
                        int row = RoundToInt((.14f + i * .039f) * tile.rows);
                        int col = RoundToInt(tile.cols * (.307f + .019f * i));
                        test = reach.transform.TransformPoint(pts[row * width + col]);
                        Require(reach.TryGetSurface(test, out var point), name + " contact sampling failed");
                        g.levels[i] = point.y;
                        if (repeat) delta = Max(delta, Abs(point.y - previous.levels[i]));
                    }
                    prior[name] = g;
                    if (repeat)
                    {
                        Require(delta > .00001f, name + " heights did not change in play");
                        text.Append($", maximum shift {delta * 1000:F1} mm over {g.time - previous.time:F3}s");
                    }
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    long baseline = GC.GetAllocatedBytesForCurrentThread();
                    for (int i = 0; i < 1024; i++) reach.TryGetSurface(test, out _);
                    long gc = GC.GetAllocatedBytesForCurrentThread() - baseline;
                    watch.Stop();
                    text.Append($", {watch.Elapsed.TotalMilliseconds / 1.024:F2} µs/sample, {gc} B allocated in 1024 cached queries");
                    text.Append($", {reach.ActiveSpray} airborne droplets and {reach.ActiveRings} contact rings");
                    text.Append($", {reach.FootContacts} foot and {reach.BodyContacts} rigidbody splashes");
                }
                text.AppendLine();
            }
            string result = text.ToString();
            Debug.Log(result);
            return result;
        }
    }
}
