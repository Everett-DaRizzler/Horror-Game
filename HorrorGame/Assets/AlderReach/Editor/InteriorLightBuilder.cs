using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static Alder.Kit;

namespace Alder
{
    public static class InteriorLightBuilder
    {
        public static void Build(Transform root)
        {
            var weather = Object.FindAnyObjectByType<AlderWeather>();
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "November • weather through glass";
            Save(profile);
            foreach (var source in weather.storm.components)
            {
                var component = Object.Instantiate(source);
                component.name = source.name;
                Save(component);
                profile.components.Add(component);
            }
            if(profile.TryGet<ScreenSpaceAmbientOcclusion>(out var ao)){
                ao.intensity.Override(3.1f);
                ao.directLightingStrength.Override(.78f);
                ao.radius.Override(.66f);
                ao.temporalAccumulation.Override(true);
            }
            if(profile.TryGet<ScreenSpaceReflection>(out var ssr)){
                ssr.minSmoothness=.405f;
                ssr.smoothnessFadeStart=.664f;
                ssr.depthBufferThickness.Override(.022f);
            }
            if(!profile.TryGet<ContactShadows>(out var contacts)){
                contacts=profile.Add<ContactShadows>(false);
                Save(contacts);
            }
            contacts.enable.Override(true);
            contacts.directionalOnly.Override(false);
            contacts.opacity.Override(.66f);
            contacts.length.Override(.21f);
            contacts.maxDistance.Override(15);
            contacts.fadeDistance.Override(5);
            contacts.distanceScaleFactor.Override(.36f);
            foreach (var c in profile.components) EditorUtility.SetDirty(c);
            EditorUtility.SetDirty(profile);
            weather.storm=profile;
            weather.Apply(0);

            var list=new List<PracticalShadows.Practical>();
            foreach(var light in Object.FindObjectsByType<Light>()){
                var hd=light.GetComponent<HDAdditionalLightData>();
                if(!hd||light.type!=LightType.Point)continue;
                string room=light.transform.parent?light.transform.parent.name:"";
                bool top=light.name=="Incandescent";
                bool shed=room.EndsWith("workshop fittings");
                bool table=room.EndsWith("domestic details")||light.name=="Practical ffae65";
                bool hall=room.Contains("Community Hall");
                if(!top && !shed && !table && (!light.name.StartsWith("Practical")||
                   room=="Alder Valley"||room.Contains("Grove")||light.intensity<5))continue;
                if(top){
                    light.range=light.range<3?3.98f:4.65f;
                    light.intensity*=room.StartsWith("washroom")?1.29f:1.46f;
                    light.color=Color.Lerp(light.color,C("ffa656"),.72f);
                }
                else if(table){light.range=2.34f;light.intensity=216;}
                else if(shed){light.range=3.7f;light.intensity=611;light.transform.localPosition+=V(.045f,-.018f,-.174f);}
                else if(hall){light.intensity*=.59f;light.color=Color.Lerp(light.color,C("ffd4a1"),.5f);}
                else if(room.Contains("Lookout")||room.Contains("Ranger"))light.intensity*=1.34f;
                if(room.Contains("Relay")||room.Contains("Pump House")){
                    light.intensity*=1.37f;
                    light.range*=1.095f;
                    light.color=Color.Lerp(light.color,C("ffd9a9"),.51f);
                }
                hd.SetShadowResolutionOverride(true);
                hd.SetShadowResolution(512);
                hd.SetShadowNearPlane(top?.267f:table?.215f:.166f);
                hd.normalBias=.42f;
                hd.slopeBias=.55f;
                hd.softnessScale=1.25f;
                hd.volumetricDimmer=hall?.065f:.11f;
                hd.SetShadowFadeDistance(26f);
                hd.useContactShadow.useOverride=true;
                hd.useContactShadow.@override=true;
                hd.EnableShadows(false);
                list.Add(new PracticalShadows.Practical{source=light,hd=hd,
                    strength=top?.91f:table?.76f:.82f,reach=top?13:table?9:21});
                EditorUtility.SetDirty(hd);
                EditorUtility.SetDirty(light);
            }
            var shadows=weather.gameObject.AddComponent<PracticalShadows>();
            shadows.fixtures=list.ToArray();
            Builder.Status("Local shadows available on "+list.Count+" incandescent and task lights.");
        }
    }
}