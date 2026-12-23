using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class FieldInventory
    {
        Mesh receive, transmit;

        // The equipment meshes predate the cloth UVs. Project a continuous
        // oblique chart through the housing to keep wear aligned at the seams.
        internal Renderer Device(Transform socket, bool radio)
        {
            if (!socket) return null;
            var surface = socket.GetComponent<MeshRenderer>();
            var filter = socket.GetComponent<MeshFilter>();
            if (!surface || !filter || !filter.sharedMesh || !filter.sharedMesh.isReadable) return null;
            Mesh source = filter.sharedMesh;
            if (!fitted.TryGetValue(source, out Mesh finished))
            {
                fitted[source] = finished = Own(Object.Instantiate(source));
                finished.name = source.name + " / in service";
                var points = finished.vertices;
                var uv = new Vector2[points.Length];
                for (int i = 0; i < uv.Length; i++)
                {
                    Vector3 p = points[i] * (radio ? 11.7f : 14.1f);
                    uv[i] = new Vector2(p.x + .73f * p.z, p.y + .54f * p.z);
                }
                finished.uv = uv;
                finished.RecalculateTangents();
                if (radio)
                {
                    receive = finished;
                    transmit = TransmitLetter(finished);
                }
            }
            filter.sharedMesh = finished;
            var slots = surface.sharedMaterials;
            for (int i = 0; i < slots.Length; i++)
            {
                if (radio ? i > 5 : i > 3) continue;
                if (radio && i == 1)
                {
                    // Polarized LCD beneath the outer case, protected from the weather.
                    slots[i] = Plain("Receiver / LCD", new Color(.652f,.725f,.625f), 0, .46f);
                    continue;
                }
                Material original = slots[i];
                float metal = original.GetFloat("_Metallic");
                float bias = metal > .25f ? .21f : .026f;
                Color tint = original.GetColor("_BaseColor") * 1.15f;
                if (radio && i == 2) tint = new Color(.276f,.322f,.306f);
                if (radio && i == 0) tint = new Color(.226f,.239f,.245f);
                if (!radio && i == 0) tint = new Color(.293f,.312f,.314f);
                tint.a = 1;
                slots[i] = Weave(original, (radio ? "Receiver / " : "Torch / ") + i,
                    "Shell", .61f, tint, metal, bias, metal > .25f ? .996f : .795f);
            }
            surface.sharedMaterials = slots;
            return surface;
        }

        // The original LCD has a recessed RX legend. Replace just the R
        // segments with a T during transmission, preserving the channel number.
        Mesh TransmitLetter(Mesh source)
        {
            if (source.subMeshCount < 9) return source;
            var result = Own(Object.Instantiate(source));
            result.name = "Receiver / transmitting";
            var v = new List<Vector3>(source.vertices);
            var uv = new List<Vector2>(source.uv);
            var normal = new List<Vector3>(source.normals);
            for (int j = 0; j < v.Count; j++)
            {
                var p = v[j] * 1000;
                if (p.x > 5 && p.x < 7.3f && p.y > 34.8f && p.y < 37.2f && p.z < -24.11f)
                    v[j] += Vector3.forward * .00069f;
            }
            var index = new List<int>(source.GetTriangles(8));
            void Segment(float x0, float x1, float y0, float y1)
            {
                int start = v.Count;
                void Point(float x, float y)
                {
                    v.Add(new Vector3(x,y,-24.24f) * .001f);
                    normal.Add(Vector3.back);
                    uv.Add(new Vector2(x,y) * .01f);
                }
                Point(x0,y0); Point(x0,y1); Point(x1,y1); Point(x1,y0);
                index.Add(start); index.Add(start+1); index.Add(start+2);
                index.Add(start); index.Add(start+2); index.Add(start+3);
            }
            Segment(5.28f,7.13f,36.72f,37.03f);
            Segment(6.036f,6.374f,35.04f,36.72f);
            result.SetVertices(v);
            result.SetNormals(normal);
            result.SetUVs(0,uv);
            result.SetTriangles(index,8,false);
            result.RecalculateTangents();
            return result;
        }

        internal void Channel(Renderer target, bool tx)
        {
            if (receive && transmit) target.GetComponent<MeshFilter>().sharedMesh = tx ? transmit : receive;
        }

        internal void Breech(SignalPistol pistol)
        {
            foreach (var renderer in pistol.GetComponentsInChildren<MeshRenderer>(true))
            {
                var surfaces = renderer.sharedMaterials;
                for (int i = 0; i < surfaces.Length; i++)
                {
                    var original = surfaces[i];
                    if (i > 4 || !original) continue;
                    var tint = original.GetColor("_BaseColor") * (i == 0 ? 1.043f : 1.106f);
                    tint.a = 1;
                    surfaces[i] = Weave(original, "Signal / " + original.name, "Shell",
                        i == 4 ? .884f : .588f, tint, original.GetFloat("_Metallic"),
                        i == 4 ? .011f : .149f, i == 4 ? .621f : .956f);
                }
                renderer.sharedMaterials = surfaces;
            }
        }

        // The rear face is closest to the camera. Recessed rubber, a knurled
        // collar and a bank of amber charge windows identify the switch end.
        internal Renderer Tail(Transform torch)
        {
            if (!cap) cap = TurnedCap();
            var go = new GameObject("Torch / end switch and charge windows");
            go.transform.SetParent(torch, false);
            go.AddComponent<MeshFilter>().sharedMesh = cap;
            var renderer = go.AddComponent<MeshRenderer>();
            Material alloy = Plain("Blued alloy", new Color(.206f,.231f,.239f), .66f, .587f);
            Material rubber = Plain("Switch / EPDM", new Color(.148f,.154f,.148f), .012f, .405f);
            renderer.sharedMaterials = new[]
            {
                Weave(alloy,"Battery cap","Shell",.71f,new Color(.285f,.315f,.327f),.64f,.175f,.921f),
                Weave(rubber,"Rubber membrane","Shell",.621f,new Color(.183f,.195f,.193f),.021f,.08f,.647f),
                Plain("Nickel / exposed edges",new Color(.517f,.505f,.438f),.73f,.683f),
                Plain("Amber / charge",new Color(.416f,.286f,.106f),.012f,.714f),
                Plain("Torch / polished bezel",new Color(.653f,.682f,.674f),.69f,.722f)
            };
            return renderer;
        }

        Mesh TurnedCap()
        {
            var v = new List<Vector3>();
            var uv = new List<Vector2>();
            var idx = new[] {new List<int>(),new List<int>(),new List<int>(),new List<int>(),new List<int>()};
            void Ring(int slot, float x, float y, int n, float teeth, params (float depth, float radius)[] shape)
            {
                for (int row = 0; row < shape.Length; row++)
                    for (int i = 0; i < n; i++)
                    {
                        float a = 2 * PI * i / n;
                        float r = shape[row].radius + (i % 2 == 0 ? teeth : 0);
                        var p = new Vector3(x + r*Cos(a), y + r*Sin(a), -shape[row].depth);
                        int b = v.Count;
                        v.Add(p * .001f);
                        uv.Add(new Vector2(p.x + p.z * .34f, p.y - p.z * .48f) * .034f);
                        if (row == 0) continue;
                        int c = i == n - 1 ? b - n + 1 : b + 1;
                        var list = idx[slot];
                        list.Add(b-n); list.Add(b); list.Add(c);
                        list.Add(b-n); list.Add(c); list.Add(c-n);
                    }
            }
            // Narrow rolled lip around the reflector. A low reflection floor
            // keeps a readable edge when the bezel faces away from the sky.
            Ring(4,0,0,80,0,(-101.13f,23.32f),(-101.27f,23.94f),(-101f,24.78f),
                (-100.47f,24.96f),(-99.53f,24.93f),(-99.23f,24.45f));
            Ring(4,0,0,76,0,(-66.64f,21.74f),(-66.33f,22.05f),(-65.9f,22.06f),(-65.6f,21.64f));
            Ring(0,0,0,96,.18f,(53.6f,16.46f),(54.43f,16.13f),(54.75f,15.61f),(54.75f,14.9f));
            Ring(2,0,0,56,0,(54.4f,15.1f),(54.82f,14.88f),(54.84f,14.5f),(54.22f,14.4f));
            Ring(0,0,0,56,0,(54.2f,14.65f),(54.61f,14.32f),(54.65f,10.4f),(55.1f,9.74f),(54.34f,9.24f));
            Ring(1,0,0,56,0,(54.18f,9.6f),(55.4f,8.97f),(56.15f,7.8f),(56.24f,6.5f),(56.24f,.002f));
            for (int i = 0; i < 3; i++)
            {
                float a = .143f * (i - 1);
                Ring(3, 12.23f * Sin(a), 12.23f * Cos(a), 12, 0, (54.63f,.574f),(54.91f,.51f),(54.92f,.003f));
                float x = 12.47f*Cos(.54f + i*2*PI/3f), y = 12.47f*Sin(.54f + i*2*PI/3f);
                Ring(2,x,y,15,0,(54.59f,1.11f),(54.86f,1.08f),(55.01f,.916f),(55.01f,.58f));
                Ring(1,x,y,6,0,(54.7f,.78f),(55.03f,.61f),(55.03f,.002f));
            }
            for (int i = 0; i < 3; i++)
            {
                float r = 2.77f + 1.29f*i;
                Ring(1,0,0,34,0,(56.16f,r+.31f),(56.59f,r+.09f),(56.55f,r-.15f),(56.16f,r-.34f));
            }
            var mesh = Own(new Mesh {name = "Turned and knurled tailpiece"});
            mesh.SetVertices(v); mesh.SetUVs(0,uv); mesh.subMeshCount = idx.Length;
            for (int i = 0; i < idx.Length; i++) mesh.SetTriangles(idx[i],i,false);
            mesh.RecalculateBounds(); mesh.RecalculateNormals(); mesh.RecalculateTangents();
            return mesh;
        }
    }
}
