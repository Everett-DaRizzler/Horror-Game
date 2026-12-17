using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static Alder.Kit;
namespace Alder
{
    public static class HighMist
    {
        public static void Build(Transform parent)
        {
            var go=new GameObject("Orographic cloud • upper ridgeline");
            go.transform.SetParent(parent,false);go.transform.position=V(0,885,0);
            var trigger=go.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=V(5780,990,5780);
            // Keep the exposed outlooks under the 390 m ceiling. Traversing
            // into the high country gradually enters the lower cloud deck.
            var bank=go.AddComponent<Volume>();bank.isGlobal=false;
            bank.priority=14;bank.blendDistance=214;bank.weight=1;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();profile.name="Ridge fog • upslope";
            Save(profile);var fog=profile.Add<Fog>(false);Save(fog);
            fog.baseHeight.Override(496);fog.maximumHeight.Override(1140);
            fog.meanFreePath.Override(89);fog.tint.Override(C("879dae"));
            fog.albedo.Override(new Color(.61f,.66f,.725f));
            UnityEditor.EditorUtility.SetDirty(profile);UnityEditor.EditorUtility.SetDirty(fog);
            bank.sharedProfile=profile;
        }
    }
}