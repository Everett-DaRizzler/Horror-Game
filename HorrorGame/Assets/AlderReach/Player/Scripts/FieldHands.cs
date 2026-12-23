using System.IO;
using UnityEngine;

namespace Alder
{
    internal sealed partial class FieldInventory
    {
        // Both hands use the original wrist bone and the photographic UV chart.
        // Left is a relaxed hand to a radio grip. Right brings the index finger
        // through the trigger guard and fans the other three down the grip.
        internal bool Hand(SkinnedMeshRenderer renderer, bool left)
        {
            if (left && !leftGrip) leftGrip = ReadGrip("HandL", "Grip");
            if (!left && !rightGrip) rightGrip = ReadGrip("HandR", "Trigger");
            Mesh mesh = left ? leftGrip : rightGrip;
            if (!mesh) return false;
            var skin = renderer.sharedMaterial;
            renderer.sharedMesh = mesh;
            renderer.sharedMaterials = new[]
            {
                Weave(skin, "Hands / weathered", "Skin", 1.12f, new Color(1f, .975f, .967f)),
                Weave(skin, "Hands / nail plates", "Nail", .88f, Color.white),
                Plain("Hands / moisture", new Color(.575f, .397f, .307f), .03f, .872f)
            };
            renderer.localBounds = new Bounds(new Vector3(0,-.025f,0), Vector3.one * .445f);
            return true;
        }

        Mesh ReadGrip(string asset, string movement)
        {
            var source = Resources.Load<TextAsset>("Fieldkit/" + asset);
            if (!source) return null;
            using var reader = new BinaryReader(new MemoryStream(source.bytes));
            int count = reader.ReadInt32();
            int[] lengths = {reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()};
            var open = new Vector3[count];
            var closed = new Vector3[count];
            var uv = new Vector2[count];
            var weights = new BoneWeight[count];
            Vector3 Point() => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            for (int i = 0; i < count; i++)
            {
                open[i] = Point();
                closed[i] = Point();
                uv[i] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                // The two poses have a common wrist profile. Carry the base of
                // the palm into the sleeve even at a steep torch angle.
                float along = asset == "HandL" ? -open[i].y : open[i].z;
                float cuff = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.016f, -.024f, along));
                if (open[i].sqrMagnitude > .0025f || closed[i].sqrMagnitude > .0025f) cuff = 0;
                weights[i] = cuff > .5f ?
                    new BoneWeight { boneIndex0 = 1, weight0 = cuff, boneIndex1 = 0, weight1 = 1 - cuff } :
                    new BoneWeight { boneIndex0 = 0, weight0 = 1 - cuff, boneIndex1 = 1, weight1 = cuff };
            }
            Mesh mesh = Own(new Mesh
            {
                name = asset + " / " + movement,
                vertices = closed, uv = uv, subMeshCount = lengths.Length,
                bindposes = new[] { Matrix4x4.identity, Matrix4x4.identity }, boneWeights = weights
            });
            for (int slot = 0; slot < lengths.Length; slot++)
            {
                var indices = new int[lengths[slot]];
                for (int i = 0; i < indices.Length; i++) indices[i] = reader.ReadInt32();
                mesh.SetTriangles(indices, slot, false);
            }
            // The hand turns almost 90 degrees as it closes around a device.
            // Recompute the complete tangent frame at both ends of this motion.
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            var dn = mesh.normals;
            var dt = mesh.tangents;
            mesh.vertices = open;
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            var n = mesh.normals;
            var t = mesh.tangents;
            var tangentDelta = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                closed[i] -= open[i];
                dn[i] -= n[i];
                tangentDelta[i] = dt[i] - t[i];
            }
            mesh.AddBlendShapeFrame(movement, 100, closed, dn, tangentDelta);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
