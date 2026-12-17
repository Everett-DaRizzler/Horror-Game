using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Visual overlay for Industry.Truss. Positions below are in its local survey frame.
    // No new collision, updates, scripts on scene objects or changes to the river datum.
    public sealed partial class SpanBuilder
    {
        readonly System.Random rng = new System.Random(217608);
        float F(float lo, float hi) => Lerp(lo, hi, (float)rng.NextDouble());
        bool Chance(float p) => rng.NextDouble() < p;
        Material steel, shoe, iron, zinc, jade, plated, scuff, wet, pitch;
        readonly Vector3 X = Vector3.right, Y = Vector3.up, Z = Vector3.forward;
        const string DeckName = "03 / River span · deck, expansion joints and piers";

        public static void Build(Transform parent)
        {
            // Kit names contain literal slashes, so hierarchy path lookup is inappropriate.
            var renderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>();
            var deck = Array.Find(renderers, r=>r.gameObject.scene==parent.gameObject.scene && r.name==DeckName);
            if (!deck) throw new InvalidOperationException("Missing the River span deck from Industry.Truss");
            var oldRoot = Kit.parent;
            var oldLocal = local;
            Flush(false);
            var span = new GameObject("Steelwork • truss, footways and deck").transform;
            span.SetParent(parent, false);
            span.SetPositionAndRotation(deck.transform.position, deck.transform.rotation);
            try
            {
                Kit.parent = span;
                local = Matrix4x4.identity;
                var b = new SpanBuilder();
                b.Finishes(deck,renderers);
                b.Fasteners();
                b.Connections();
                b.StormWater();
                b.Expansion();
            }
            finally
            {
                Flush(false);
                Kit.parent = oldRoot;
                local = oldLocal;
            }
        }

        // Bundle the static work per section. Cull small details by actual screen coverage.
        GameObject End(float threshold = 0)
        {
            var obj = Flush(false);
            var renderer = obj.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            if (threshold > 0) Limit(renderer, threshold);
            return obj;
        }

        void Limit(MeshRenderer renderer, float threshold)
        {
            var lod = renderer.gameObject.AddComponent<LODGroup>();
            lod.fadeMode = LODFadeMode.CrossFade;
            lod.animateCrossFading = false;
            var level = new LOD(threshold, new Renderer[]{renderer}) { fadeTransitionWidth = .20f };
            lod.SetLODs(new[]{level});
            lod.RecalculateBounds();
        }

        void Connections()
        {
            // Shoes and side gussets stay visible beyond the rivet LOD.
            Group("Steelwork • bearing plates, stiffening ribs and chord splices");
            for (int s = -1; s <= 1; s += 2)
            for (int z = -50; z <= 50; z += 10)
            {
                var p = V(s * 4.84f, 0, z);
                Box(p + Y * .376f, V(.798f, .038f, .837f), iron);
                Box(p + Y * .447f, V(.557f, .037f, .432f), shoe);
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 side = Z * sign;
                    // The steel leg bears down on the cap plate, not the sidewalk.
                    for (int edge = -1; edge <= 1; edge += 2)
                    {
                        var a = p + side * .184f + X * (.136f * edge) + .451f * Y;
                        var b = a + .189f * side;
                        var c = a + Y * .382f;
                        var d = X * .013f;
                        Tri(a-d,b-d,c-d,shoe); Tri(a+d,c+d,b+d,shoe);
                        Quad(b-d,b+d,c+d,c-d,jade);
                        Box(a + side * .089f, V(.061f, .024f, .201f), iron);
                    }
                    // Cover straps where the lower sleeve and the upper head lap the web.
                    Box(p + .19f * side + Y * 1.603f, V(.532f, .046f, .022f), shoe);
                    Box(p + .196f * side + Y * .475f, V(.532f, .043f, .019f), iron);
                    if (z == 50) continue;
                    var high = p + .162f * side + Y * 6.993f;
                    var inboard = X * -s;
                    Tri(high, high + inboard * .793f, high - Y * .684f, shoe);
                    Beam(high + inboard * .698f, high - Y * .615f, .045f, .04f, jade);
                    Box(p + X * (.269f * sign) + Y * 7.195f + Z * .63f, V(.037f,.46f,.488f), shoe);
                    Box(p + X * (.209f * sign) + Y * 7.195f + Z * .63f, V(.108f,.414f,.433f), jade);
                    // Tapered V-foot plates and flanged return on each face.
                    var q = p + Z * 5 + X * (.225f * sign);
                    var l = q + Y * .368f;
                    var h = q + Y * 1.226f;
                    Beam(l-Z*.813f,h-Z*.578f,.036f,.033f,jade);
                    Beam(l+Z*.813f,h+Z*.578f,.036f,.033f,jade);
                    Box(h,V(.036f,.046f,1.176f),jade);
                    Box(q + Y * .421f, V(.041f,.075f,1.567f),iron);
                }
            }
            End();
            // The original overhead lateral bracing stops one portal short of the far shore.
            Group("Steelwork • far shore portal tie");
            Box(V(0,7.11f,50),V(9.7f,.36f,.30f),shoe);
            Box(V(0,6.69f,50),V(9.7f,.108f,.154f),jade);
            for (int i=0; i<18; i++)
            {
                float x = -4.72f + .524f*i;
                Beam(V(x,i%2==0?6.687f:7.04f,50),V(x+.524f,i%2==0?7.04f:6.687f,50),.053f,.074f,jade);
            }
            for (int s=-1;s<=1;s+=2)
                Beam(V(s*4.8f,5.7f,50),V(s*3.1f,7,50),.207f,.194f,jade);
            End();
        }
    }
}
