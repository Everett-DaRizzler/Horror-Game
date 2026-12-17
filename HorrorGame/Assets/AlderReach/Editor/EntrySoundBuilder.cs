using UnityEngine;
using UnityEditor;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class EntrySoundBuilder
    {
        public static void Build(Transform root)
        {
            var game=Object.FindAnyObjectByType<AlderGame>();
            var fx=game.GetComponent<EntryAudio>();
            if(!fx)fx=game.gameObject.AddComponent<EntryAudio>();
            AudioClip Read(string name)
            {
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/AlderReach/Storm/Entry sounds/"+name+".wav");
                if(!clip||clip.samples<4096)throw new System.Exception("Missing "+name);
                return clip;
            }
            fx.woodOpen=Read("Oak release");fx.woodShut=Read("Oak close");
            fx.steelOpen=Read("Steel release");fx.steelShut=Read("Steel close");
            fx.snap=Read("Bakelite snap");fx.locked=Read("Locked handle");fx.cabin=Read("Cabin latch");
            game.rangerMap=new GameObject("Ranger desk  /  field map").AddComponent<BoxCollider>();
            game.rangerMap.transform.SetParent(root,false);
            game.rangerMap.transform.SetPositionAndRotation(Builder.World(9,V(.27f,.832f,-.68f)),Quaternion.Euler(0,Builder.headings[9],0));
            game.rangerMap.size=V(.844f,.014f,.563f);
            EditorUtility.SetDirty(game);
        }
    }
}