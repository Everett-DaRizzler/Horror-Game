using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    public static partial class BanksBuilder
    {
        // HDRP's top layers take priority. RGBA = layers 1, 2, 3, opaque.
        // With RGB sum <= 1, layer 0 simply gets the remaining weight.
        public static Material Layered(string label, params Material[] layers)
        {
            if (layers == null || layers.Length < 2 || layers.Length > 4)
                throw new ArgumentException("Layered Lit takes two to four surface materials.", nameof(layers));
            var shader = Shader.Find("HDRP/LayeredLit");
            if (!shader || !shader.isSupported)
            {
                Debug.LogWarning("Layered Lit is unavailable while building " + label + ". Using the base surface.");
                return layers[0];
            }
            var result = new Material(shader) { name = label, enableInstancing = true };
            result.SetFloat("_LayerCount", layers.Length);
            result.SetFloat("_VertexColorMode", 1);
            result.SetFloat("_DoubleSidedEnable", 1);
            result.SetFloat("_DoubleSidedNormalMode", 1);
            for (int i = 0; i < layers.Length; i++)
            {
                var source = layers[i];
                result.SetColor("_BaseColor" + i, source.GetColor("_BaseColor"));
                foreach (string key in new[] { "_BaseColorMap", "_NormalMap", "_MaskMap" })
                {
                    var map = source.GetTexture(key);
                    if (!map) continue;
                    result.SetTexture(key + i, map);
                    result.SetTextureScale(key + i, source.GetTextureScale(key));
                    result.SetTextureOffset(key + i, source.GetTextureOffset(key));
                }
                foreach (string key in new[] {
                    "_Metallic", "_MetallicRemapMin", "_MetallicRemapMax", "_Smoothness", "_NormalScale",
                    "_SmoothnessRemapMin", "_SmoothnessRemapMax", "_AORemapMin", "_AORemapMax"
                })
                    result.SetFloat(key + i, source.GetFloat(key));
            }
            HDMaterial.ValidateMaterial(result);
            Kit.Save(result);
            return result;
        }
    }
}
