using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    // Fine condensation at the lips of nearby walkers. The same audio sources
    // and pose drive this on every client. No microphone or network message.
    internal sealed class ColdAir
    {
        const int Capacity = 48;
        struct Puff
        {
            public Vector3 origin, velocity;
            public float birth, strength, swirl;
        }
        readonly Puff[] puffs = new Puff[Capacity];
        readonly Vector3[] positions = new Vector3[Capacity * 4];
        readonly Vector4[] shape = new Vector4[Capacity * 4];
        readonly Vector2[] light = new Vector2[Capacity * 4];
        readonly int[] indices = new int[Capacity * 6];
        readonly Camera camera;
        readonly Mesh mesh;
        readonly Material vapor;
        int next;
        internal int Visible { get; private set; }

        internal ColdAir(Camera view)
        {
            camera = view;
            var shader = Resources.Load<Shader>("Downpour/Exhale");
            if (!shader || !shader.isSupported) return;
            vapor = new Material(shader) { name = "Cold air", hideFlags = HideFlags.HideAndDontSave };
            mesh = new Mesh { name = "Breath / short plumes", hideFlags = HideFlags.HideAndDontSave };
            mesh.MarkDynamic();
            for (int n = 0; n < Capacity; n++)
            {
                int k = n * 6, i = n * 4;
                indices[k] = i;
                indices[k + 1] = indices[k + 5] = i + 1;
                indices[k + 2] = indices[k + 3] = i + 2;
                indices[k + 4] = i + 3;
            }
        }

        internal void Release(ReachPlayer player, Transform head, float phase, ref float due)
        {
            float now = Time.time;
            if (!vapor || now < due || !player.foley || player.InHouse || player.Seated ||
                player.Incapacitated || player.WaterDepth > 1.34f) return;
            float pressure = player.foley.Exhale;
            if (pressure < .07f) return;
            // Each pulse detaches in world space. Its initial speed includes
            // the walker's horizontal motion before the air slows it down.
            var travel = player.Travel;
            float b = phase + now * 11.67f;
            var mouth = head.TransformPoint(0, -.069f, .118f);
            Vector3 speed = head.TransformDirection(.064f * Sin(b), -.162f, .78f + .51f * pressure);
            speed += new Vector3(travel.x, 0, travel.y) * .93f;
            puffs[next] = new Puff
            {
                birth = now, origin = mouth, velocity = speed, strength = pressure, swirl = 4.2f * Sin(b)
            };
            next = (next + 1) % Capacity;
            due = now + .092f;
        }

        internal void Render(float night)
        {
            Visible = 0;
            if (!vapor || !camera || !camera.enabled) return;
            var t = camera.transform;
            var eye = t.position;
            float now = Time.time;
            for (int i = 0; i < Capacity; i++)
            {
                var p = puffs[i];
                float age = now - p.birth;
                if (p.strength <= 0 || age < 0 || age >= .84f) continue;
                float u = age / .84f;
                var drift = new Vector3(.086f + .04f * Sin(p.swirl), .142f, -.05f);
                var mid = p.origin + p.velocity * (.291f * (1 - Exp(-3.43f * age))) + drift * (age * u);
                float d = Vector3.Dot(mid - eye, t.forward);
                float fade = InverseLerp(.25f, .5f, d) * InverseLerp(5.38f, 3.7f, d);
                if (fade <= 0) continue;
                float radius = .032f + .158f * u;
                var right = t.right * (radius * 1.22f);
                var up = t.up * radius;
                float a = p.strength * .28f * fade * SmoothStep(0, 1, Clamp01(age * 8)) * (1 - u);
                int q = Visible++ * 4;
                for (int j = 0; j < 4; j++)
                {
                    int k = q + j;
                    float x = (j & 1) == 0 ? -1 : 1, y = j < 2 ? -1 : 1;
                    positions[k] = mid + x * right + y * up;
                    shape[k] = new Vector4(x, y, p.swirl, age);
                    light[k] = new Vector2(a, night);
                }
            }
            if (Visible == 0) return;
            int n = Visible * 4;
            mesh.Clear(true);
            mesh.SetVertices(positions, 0, n);
            mesh.SetUVs(0, shape, 0, n);
            mesh.SetUVs(1, light, 0, n);
            mesh.SetIndices(indices, 0, Visible * 6, MeshTopology.Triangles, 0, true);
        }
        // Match the exposure of the other wet-air glints after the temporal
        // resolve. Geometry is already in world space and uses camera depth.
        internal void Submit(CommandBuffer cmd)
        {
            if (Visible > 0 && vapor) cmd.DrawMesh(mesh, Matrix4x4.identity, vapor, 0, 0);
        }
        internal void Reset()
        {
            Visible = next = 0;
            System.Array.Clear(puffs, 0, puffs.Length);
        }
        internal void Dispose()
        {
            CoreUtils.Destroy(mesh);
            CoreUtils.Destroy(vapor);
        }
    }
}
