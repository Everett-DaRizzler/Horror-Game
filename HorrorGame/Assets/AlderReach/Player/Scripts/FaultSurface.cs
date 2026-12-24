using UnityEngine;

namespace Alder
{
    // Each family bundles a tiled albedo, a tangent normal and a linear
    // HDRP mask packed from the same scan. Keep valley materials untouched.
    internal static class FaultSurface
    {
        internal static void Bind(Material m,string rock)
        {
            string path="Creation/Stone/"+rock;
            var color=Resources.Load<Texture2D>(path);
            var normal=Resources.Load<Texture2D>(path+"N");
            var mask=Resources.Load<Texture2D>(path+"M");
            if(!color||!normal||!mask){
                Debug.LogWarning("Missing stone maps for "+rock);
                return;
            }
            m.SetTexture("_BaseColorMap",color);
            m.SetTexture("_NormalMap",normal);
            m.SetTexture("_MaskMap",mask);
            // Blend the scan across X, Y and Z on folded rock. Steep
            // undercuts and thin end caps must not smear a top-down UV.
            // The original mesh UVs remain available to reduced Lit variants.
            float scale=rock=="Face"?.326f:rock=="Ledge"?.266f:.442f;
            m.SetFloat("_UVBase",5f);
            m.SetFloat("_TexWorldScale",scale);
            m.SetFloat("_InvTilingScale",1/scale);
            m.SetFloat("_ObjectSpaceUVMapping",0f);
        }
    }
}
