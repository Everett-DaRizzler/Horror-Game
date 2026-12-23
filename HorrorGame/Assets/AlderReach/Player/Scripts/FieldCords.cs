using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // Two damped pendulums, constrained by the chest. Derive acceleration
    // from the actual chest joint so gait, landings, yaw and recoil all feed
    // the cords, including when the pose comes from a network snapshot.
    internal sealed class FieldCords
    {
        readonly SkinnedMeshRenderer shirt;
        readonly Transform chest;
        readonly Vector2[] offset = new Vector2[2];
        readonly Vector2[] speed = new Vector2[2];
        Vector3 position, velocity;
        bool initialized;

        internal FieldCords(SkinnedMeshRenderer renderer, Transform bone)
        {
            shirt = renderer;
            chest = bone;
        }

        internal static void Stitch(Mesh shirt, List<Vector3> vertices, int[] cord, int[] edging)
        {
            // Include the tucked aglets and knots, excluding the pocket
            // stitching and the rolled lip around the top of the hood.
            int total = vertices.Count;
            var tie = new bool[total];
            foreach (int i in cord) tie[i] = true;
            foreach (int i in edging)
                if (vertices[i].y < 1.31f) tie[i] = true;
            var delta = new Vector3[total];
            for (int index = 0; index < 2; index++)
            {
                int side = 2*index - 1;
                string label = side < 0 ? "Left cord" : "Right cord";
                for (int axis = 0; axis < 3; axis++)
                {
                    for (int i = 0; i < total; i++)
                    {
                        delta[i] = Vector3.zero;
                        if (!tie[i]) continue;
                        Vector3 p = vertices[i];
                        if (p.z < .124f || p.y < 1.219f || p.y > 1.474f || p.x*side < .018f || p.x*side > .069f) continue;
                        float u = Clamp01((1.472f - p.y) / (side == 1 ? .207f : .227f));
                        float weight = u * (.57f + .43f * u);
                        Vector3 motion = axis == 2 ?
                            new Vector3(side * .0031f, .0021f, .026f) :
                            new Vector3(axis == 0 ? -.022f : .022f, .00134f, .0022f);
                        delta[i] = motion * weight;
                    }
                    shirt.AddBlendShapeFrame(label + (axis == 0 ? " left" : axis == 1 ? " right" : " lift"),
                        100, delta, null, null);
                }
            }
        }

        internal void Tick(float dt)
        {
            if (!shirt || !chest || dt <= .0001f) return;
            Vector3 pivot = chest.TransformPoint(0, .117f, .14f);
            Vector3 displacement = pivot - position;
            position = pivot;
            if (!initialized || displacement.sqrMagnitude > 1.5f || dt > .15f)
            {
                initialized = true;
                velocity = Vector3.zero;
                for (int j = 0; j < 2; j++) speed[j] = offset[j] = Vector2.zero;
                for (int j = 0; j < 6; j++) shirt.SetBlendShapeWeight(j, 0);
                return;
            }
            Vector3 previous = velocity;
            velocity = Vector3.Lerp(velocity, displacement / dt, 1 - Exp(-15 * dt));
            Vector3 apparent = chest.InverseTransformDirection(Physics.gravity - (velocity - previous)/dt);
            var drive = new Vector2(Clamp(apparent.x, -4f, 4f), Clamp(apparent.z, -3f, 5f));
            int steps = 1 + FloorToInt(dt * 60f);
            float h = dt / steps;
            for (int j = 0; j < 2; j++)
            {
                float stiffness = 9.81f / (j == 0 ? .213f : .193f);
                for (int i = 0; i < steps; i++)
                {
                    speed[j] += h * (drive * .53f - offset[j] * stiffness - speed[j] * 6.5f);
                    offset[j] += h * speed[j];
                    if (offset[j].y < 0)
                    {
                        offset[j].y = 0;
                        speed[j].y = Max(0, -speed[j].y * .13f);
                    }
                    offset[j] = Vector2.ClampMagnitude(offset[j], .022f);
                }
                float lateral = offset[j].x * (100 / .022f);
                shirt.SetBlendShapeWeight(j * 3, Max(0, -lateral));
                shirt.SetBlendShapeWeight(j * 3 + 1, Max(0, lateral));
                shirt.SetBlendShapeWeight(j * 3 + 2, offset[j].y * (100 / .026f));
            }
        }
    }
}
