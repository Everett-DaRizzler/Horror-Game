using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using System;
using System.Linq;
using static Alder.Kit;
using Object = UnityEngine.Object;

namespace Alder
{
    public static class StormBuilder
    {
        static T Setting<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (!profile.TryGet<T>(out var settings)) throw new Exception("Missing "+typeof(T).Name);
            return settings;
        }

        // Independent profile and materials let the designers keep the old day studies.
        public static void Lighting(Transform root)
        {
            var weather = Object.FindAnyObjectByType<AlderWeather>();
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "November • coastal low";
            Save(profile);
            foreach (var source in weather.states[8].components)
            {
                var component = Object.Instantiate(source);
                component.name = source.name;
                Save(component);
                profile.components.Add(component);
            }

            var sky = Setting<HDRISky>(profile);
            sky.desiredLuxValue.Override(209);
            sky.rotation.Override(204);
            Setting<Exposure>(profile).fixedExposure.Override(6.16f);
            weather.stormLux = 39;
            var fog = Setting<Fog>(profile);
            fog.meanFreePath.Override(74);
            fog.baseHeight.Override(20);
            fog.maximumHeight.Override(390);
            fog.tint.Override(C("a2b7c1"));
            fog.albedo.Override(new Color(.55f,.62f,.68f));
            fog.anisotropy.Override(.29f);
            fog.depthExtent.Override(104);
            var color = Setting<ColorAdjustments>(profile);
            color.saturation.Override(-13);
            color.contrast.Override(5);
            color.colorFilter.Override(C("e5eff9"));
            Setting<Vignette>(profile).intensity.Override(.198f);
            var bloom = Setting<Bloom>(profile);
            bloom.intensity.Override(.165f);
            bloom.threshold.Override(1.32f);
            Setting<HDShadowSettings>(profile).maxShadowDistance.Override(92);
            Setting<ScreenSpaceAmbientOcclusion>(profile).intensity.Override(2.9f);
            foreach (var c in profile.components) EditorUtility.SetDirty(c);
            EditorUtility.SetDirty(profile);
            weather.storm = profile;
            weather.Apply(0);
            var rain = weather.GetComponent<AlderRain>();
            var veil = Object.Instantiate(rain.rainMaterial);
            veil.name = "Rain • silver against the canopy";
            veil.SetColor("_UnlitColor", new Color(.76f,.87f,.95f,.31f));
            veil.SetColor("_EmissiveColor",new Color(6.3f,7.4f,8.3f,1));
            HDMaterial.ValidateMaterial(veil);
            Save(veil);
            rain.rainMaterial = veil;

            foreach (var light in Object.FindObjectsByType<Light>())
            {
                if (light.type != LightType.Point) continue;
                var pt = light.transform.position;
                if (Mathf.Abs(pt.x) < 90 && Mathf.Abs(pt.z)<180)
                {
                    var hd=light.GetComponent<HDAdditionalLightData>();
                    if(hd) hd.affectSpecular=true;
                    if (pt.y>5) {
                        light.intensity = Mathf.Clamp(light.intensity*1.38f,1700,9200);
                        light.range = Mathf.Max(light.range,18);
                    }
                    else light.intensity = Mathf.Clamp(light.intensity*.98f,52,2800);
                    light.color = Color.Lerp(light.color,C("ffb86e"),.56f);
                }
                else if (light.transform.parent && light.transform.parent.name.Contains("Community Hall"))
                    light.intensity *= .52f;
            }
            Builder.Status("Fitted overcast • "+profile.components.Count+" settings, "+weather.damp.Length+" wet surfaces.");
        }
    }
}