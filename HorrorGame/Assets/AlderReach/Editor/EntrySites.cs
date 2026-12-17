using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class EntrySites
    {
        // Refit six standard site roots in a staging copy. Retain the original
        // transforms, survey bookmarks, surrounding ground, currents and paths.
        public static void Build(Transform root)
        {
            var scene=SceneManager.GetActiveScene();
            if(Application.isPlaying || !scene.path.StartsWith("Assets/AlderReach/Storm/Review-",StringComparison.Ordinal))
                throw new InvalidOperationException("Only run the refit on a staging copy.");
            void Site(int index,Action draw)
            {
                var key=(index+1).ToString("00")+"   ";
                var site=scene.GetRootGameObjects().Single(o=>o.name.StartsWith(key,StringComparison.Ordinal)).transform;
                parent=site;local=Matrix4x4.identity;
                for(int i=site.childCount-1;i>=0;i--)Object.DestroyImmediate(site.GetChild(i).gameObject);
                Group(site.name);
                draw();
                Flush();
                if(index==3)foreach(var lamp in site.GetComponentsInChildren<Light>())
                    if(lamp.name.StartsWith("Practical ",StringComparison.Ordinal))lamp.intensity*=.52f;
                if(local!=Matrix4x4.identity)throw new InvalidOperationException("Unbalanced site "+key);
            }
            Site(3,ForestSites.Hall);
            Site(5,ForestSites.Lookout);
            Site(6,Industry.Mill);
            Site(7,Industry.Relay);
            Site(8,Industry.Pump);
            Site(9,()=>{ForestSites.Ranger();Builder.Map();});
            parent=root; Physics.SyncTransforms();
        }
    }
}