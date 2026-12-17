using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace Alder
{
    public static class CatchmentBuilder
    {
        // Extends the already-graded and furnished scene. Reuses the registered
        // river, its original shaders and motion, and its two-way contact sampling.
        public static void Build(Transform root)
        {
            if (Application.isPlaying || !root || root.localToWorldMatrix != Matrix4x4.identity)
                throw new InvalidOperationException("Catchment needs the unscaled valley datum in Edit mode.");
            var river = Object.FindObjectsByType<RiverFlow>().Single(f => f.name.StartsWith("Alder River",StringComparison.Ordinal));
            if (river.tiles == null || river.tiles.Length != 100 || river.tiles[0].start != -1600 ||
                river.tiles[99].end != 1600 || river.tiles.Any(t => !t.filter || t.cols != 144 || t.end - t.start != 32))
                throw new InvalidOperationException("Expected the original 100 surveyed channel patches.");
            Landscape.Prepare();
            Physics.SyncTransforms();
            var contact = BanksBuilder.OuterReaches(root);
            RiverBuilder.ExtendMain(river, contact);
            var audit = RiverAudit.Check();
            if (!audit.Contains("Alder River")) throw new InvalidOperationException("River missing after extension.");
            Builder.Status("Catchment • 4,096 m of displaced flow on " + river.tiles.Length +
                " tiles. " + contact.Count + " new wet obstructions. " + river.spindrift.Length +
                " spray points. Both joins and all interior tile boundaries verified.");
        }
    }

    public static partial class RiverBuilder
    {
        internal static void ExtendMain(RiverFlow river, List<Vector4> obstacles)
        {
            var original = river.tiles;
            var left = OuterSection(river, -64, -50, obstacles);
            var right = OuterSection(river, 50, 64, obstacles);
            // The base scene's wake splines are frozen in mesh data. Transfer
            // position, wave coordinates, blend, tangent and displacement axis
            // exactly, then diffuse the old edge offset into the new run.
            ShoreJoint(original[0],left.tiles[left.tiles.Count-1],false);
            ShoreJoint(original[original.Length-1],right.tiles[0],true);
            var tiles = new List<RiverFlow.Tile>(128);
            tiles.AddRange(left.tiles);
            tiles.AddRange(original);
            tiles.AddRange(right.tiles);
            for (int k=0;k<tiles.Count;k++)
            {
                if(tiles[k].start != -2048+32*k || tiles[k].end != -2016+32*k)
                    throw new InvalidOperationException("Non-uniform main stream patch spacing at "+k);
            }
            var foam = new List<Vector4>(river.spindrift);
            foam.AddRange(left.jets);
            foam.AddRange(right.jets);
            foam.Sort((a,b)=>a.x.CompareTo(b.x));
            river.tiles = tiles.ToArray();
            river.spindrift = foam.ToArray();
            EditorUtility.SetDirty(river);
        }

        static Section OuterSection(RiverFlow river, int begin, int end, List<Vector4> obstacles)
        {
            var s = new Section { name = "Alder River", mode = Mode.River, speed = river.speed,
                rotation = Quaternion.identity, columns = river.tiles[0].cols };
            s.AddAll(obstacles);
            for (int n=begin;n<end;n++)
                Patch(s,river.transform,river.surface,32*n,32*(n+1),48);
            return s;
        }

        static void ShoreJoint(RiverFlow.Tile inner,RiverFlow.Tile outer,bool east)
        {
            var src=inner.filter.sharedMesh;
            var dst=outer.filter.sharedMesh;
            int stride=inner.cols+1;
            var v=dst.vertices; var n=dst.normals; var t=dst.tangents;
            var c=dst.colors32; var u=dst.uv;
            var p=src.vertices; var normal=src.normals; var tangent=src.tangents;
            var tint=src.colors32; var coord=src.uv;
            for(int col=0;col<stride;col++)
            {
                int from=(east ? inner.rows : 0)*stride + col;
                int to=(east ? 0 : outer.rows)*stride + col;
                if (Abs(v[to].x-p[from].x)>.001f ||Abs(v[to].z-p[from].z)>.001f)
                    throw new InvalidOperationException("Displaced outer bank in "+dst.name);
                float dy=p[from].y-v[to].y;
                Vector2 flow=coord[from]-u[to];
                float white=tint[from].r-c[to].r;
                for(int row=1;row<6;row++)
                {
                    int k=to+(east?1:-1)*stride*row;
                    float f=1-SmoothStep(0,1,row/6f);
                    v[k].y+=dy*f;u[k]+=flow*f;
                    c[k].r=(byte)Clamp(RoundToInt(c[k].r+white*f),0,255);
                }
                v[to]=p[from];u[to]=coord[from];c[to]=tint[from];
            }
            dst.vertices=v;dst.uv=u;dst.colors32=c;
            dst.RecalculateNormals();dst.RecalculateTangents();
            var blendedN=dst.normals;var blendedT=dst.tangents;
            // Preserve the inherited normals at the unmodified far end.
            for(int i=0;i<stride;i++)
            {
                int from=(east?inner.rows:0)*stride+i;
                int to=(east?0:outer.rows)*stride+i;
                int far=(east?outer.rows:0)*stride+i;
                blendedN[to]=normal[from];blendedT[to]=tangent[from];
                blendedN[far]=n[far];blendedT[far]=t[far];
            }
            dst.normals=blendedN;dst.tangents=blendedT;
            dst.RecalculateBounds();var b=dst.bounds;b.Expand(.97f);dst.bounds=b;
            EditorUtility.SetDirty(dst);
        }
    }
}
