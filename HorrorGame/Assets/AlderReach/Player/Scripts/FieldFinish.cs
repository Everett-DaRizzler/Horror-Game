using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class FieldInventory
    {
        Texture2D wearRamp;

        // A second UV coordinate encodes the amount of dye left at each point.
        // One reusable two-pixel linear ramp drives HDRP's existing detail layer.
        // The cloth weave stays continuous across highlights and recessed seams.
        void Wash(Material material)
        {
            if (!wearRamp)
            {
                wearRamp = Own(new Texture2D(2, 2, TextureFormat.RGBA32, false, true)
                {
                    name = "Garments / dye variation",
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                });
                var low = new Color32(0,128,128,128);
                var high = new Color32(255,128,128,128);
                wearRamp.SetPixels32(new[] {low, high, low, high});
                wearRamp.Apply(false, true);
            }
            material.SetTexture("_DetailMap", wearRamp);
            material.SetFloat("_DetailAlbedoScale", 1);
            material.SetFloat("_DetailNormalScale", 0);
            material.SetFloat("_DetailSmoothnessScale", 0);
            material.SetFloat("_LinkDetailsWithBase", 0);
            material.SetFloat("_UVDetail", 1);
            material.SetVector("_UVDetailsMappingMask", new Vector4(0,1,0,0));
            HDMaterial.ValidateMaterial(material);
        }

        // Openings, underarm and collar collect water. Worn ridges retain
        // less dye than folds in the same garment, even in broad overcast light.
        static Vector2 PanelWear(Piece piece, Vector3 p, Vector3 normal, bool pocket)
        {
            float x = p.x, y = p.y, z = p.z;
            float side = Sign(x), width = Abs(x);
            float high = Max(0,normal.y);
            float ridge = Fade(.05f,.6f,high);
            float front = Fade(.032f,.086f,z);
            float value;
            if (piece == Piece.Hood)
            {
                float lip = Bell(y-1.485f,.059f);
                float arm = Bell(width-.172f,.046f)*Bell(y-1.281f,.09f);
                float mouth = .129f-.42f*(y-1.03f);
                float opening = Bell(width-mouth,.01f)*Fade(1.028f,1.069f,y)*Fade(1.169f,1.14f,y)*front;
                float edge = Bell(width-mouth+.006f,.008f)*Fade(1.028f,1.059f,y)*Fade(1.169f,1.15f,y)*front;
                value = .056f+.044f*front + ridge*(.075f+.046f*lip) - .29f*arm;
                value += .038f*Bell(y-1.34f,.14f)*Cos(50*x - 8*y + Sin(6*z));
                value -= .31f*front*Bell(y-1.395f,.043f)*Bell(width-.077f,.076f);
                if (pocket) value += .085f*edge;
                else value -= .52f*opening+.38f*front*Bell(y-1.024f,.009f)*Bell(x,.121f);
                value -= .19f*Bell(y-1.01f,.013f);
            }
            else if (piece == Piece.Arm)
            {
                float shoulder = Bell(y-1.417f,.078f);
                value = .046f+shoulder*.066f+ridge*.092f;
                value -= .255f*Bell(y-1.28f,.09f)*Fade(.264f,.157f,width);
                value -= .19f*Bell(y-.989f,.012f);
                value += .036f*Sin(93*y+61*z+8*side)*Bell(y-1.104f,.084f);
            }
            else if (piece == Piece.Denim)
            {
                float knee = Bell(y-.525f,.079f);
                float thigh = Bell(y-.69f,.152f)*Bell(width-.105f,.077f);
                float seam = Bell(y-.177f,.009f);
                float upper = Bell(y-.807f,.055f);
                float pleats = Sin(y*164f+width*37f+side*.85f+Sin(width*56f));
                float opening = FrontLine(width);
                value = .031f+.063f*ridge+.125f*front*thigh+.067f*knee*front;
                value += front*upper*(.022f+.089f*pleats);
                value -= .137f*Bell(y-.206f,.038f)+.142f*seam;
                value -= .42f*front*Bell(y-opening-.007f,.007f)*Fade(.061f,.086f,width);
                value += .06f*front*Bell(y-opening+.008f,.011f)*Fade(.062f,.093f,width);
                if (pocket) value += .062f*Bell(y-.909f,.014f);
                else value -= .258f*Fade(-.042f,-.12f,z)*Bell(y-.915f,.018f)*Bell(width-.102f,.054f);
            }
            else
            {
                float toe = Fade(.132f,.198f,z);
                value = .063f+.082f*toe*high-.205f*Bell(y-.035f,.016f);
                value += .068f*Bell(z-.131f,.033f)*Sin(289*z+67*x);
            }
            return new Vector2(.5f+.25f*Clamp(value,-.57f,.217f), .5f);
        }

        static float FrontLine(float x)
        {
            float u = InverseLerp(.063f,.181f,x);
            return .965f-.038f*Sin(u*PI*.72f)-.018f*u;
        }

        // The pouch and its bindings are generated together between the torso
        // and hood panels. Resolve their range from the original index buffer.
        static Vector2Int Pocket(int[] panel, Piece piece, List<Vector3> points)
        {
            bool hood = piece == Piece.Hood;
            if (!hood && piece != Piece.Denim) return default;
            int start = (hood ? 88*86 : 56*131) * 6;
            int end = start + (hood ? 37*29 : 31*26) * 6;
            if (panel.Length <= end) return default;
            int a = panel[start], b = panel[end];
            if (a < 0 || a >= b || b > points.Count) return default;
            var p = points[a];
            if (hood ? p.y < 1 || p.y > 1.075f || p.z < .043f : p.x > 0 || p.z > -.025f)
                return default;
            return new Vector2Int(a, b);
        }

        static Vector3 Drape(Vector3 p, Piece piece, bool pocket)
        {
            float x = Abs(p.x), y = p.y;
            if (piece == Piece.Hood && pocket)
            {
                float t = InverseLerp(1.024f,1.168f,y);
                float center = Bell(x,.092f);
                float lip = Bell(x-(.127f-.05f*t),.025f);
                p.y -= .0054f*center*(1.1f-.63f*t) + .0019f*Sin(26*p.x);
                p.z += (.0034f*center+.0097f*lip)*Sin(PI*t);
                p.z += .0016f*Sin(89*p.x+36*y)*Sin(PI*t);
            }
            else if (piece == Piece.Denim)
            {
                if (p.z > 0)
                {
                    float front = Fade(.012f,.071f,p.z);
                    float gap = y-FrontLine(x);
                    float transition = Fade(.054f,.091f,x)*Fade(.195f,.166f,x);
                    p.y -= .011f*front*transition*Bell(gap,.028f);
                    p.z += .0036f*transition*front*Bell(gap+.005f,.013f);
                    p.z += .0014f*front*Bell(y-.815f,.063f)*Sin(y*168+x*42+.75f*Sign(p.x));
                }
                else if (pocket)
                {
                    float pull = Bell(x-.105f,.042f)*Fade(.795f,.865f,y);
                    p.y -= .0048f*pull;
                    p.z -= .0026f*pull;
                }
            }
            return p;
        }

        static void UnloadPocket(Mesh jeans, List<Vector3> points, Vector2Int span, int panelSize)
        {
            if (span.y <= span.x) return;
            var fold = new Vector3[points.Count];
            for (int i = span.x; i < points.Count; i++)
            {
                if (i >= span.y && i < panelSize) continue;
                var p = points[i];
                if (p.z > -.128f || p.x > -.043f || p.x < -.174f || p.y > .93f) continue;
                float lift = Fade(.797f,.865f,p.y)*Bell(p.x+.104f,.048f);
                float depth = Clamp(-.134f-p.z,0,.024f);
                fold[i] = new Vector3(0,.0046f,depth) * lift;
            }
            jeans.AddBlendShapeFrame("Radio removed",100,fold,null,null);
        }
    }
}
