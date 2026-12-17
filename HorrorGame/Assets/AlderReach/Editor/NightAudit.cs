using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class NightAudit
    {
        static void Require(bool valid,string part){
            if(!valid)throw new InvalidOperationException("Check the equipped Valley scene / "+part);
        }
        static readonly int[] SmallRooms={232,264,296,320,352};

        public static void Finish(Transform root){
            var g=Object.FindAnyObjectByType<AlderGame>();
            // In the narrow plan, the edge of the open leaf was too close to the bed.
            foreach(var i in SmallRooms){
                var door=g.access[i];Require(door.label.EndsWith("bedroom")&&door.kind==AccessPoint.Kind.Door,door.label);
                door.swing=Mathf.Sign(door.swing)*101;
                EditorUtility.SetDirty(door);
            }
            var lamp=g.GetComponent<DarkHours>().lastService.sill;
            var hd=lamp.GetComponent<HDAdditionalLightData>();
            hd.affectSpecular=false;
            EditorUtility.SetDirty(hd);
            Check();
        }

        // Batch-only entry point for a fresh import. Test the same scene a player will start in.
        public static void VerifyStartup(){
            Require(Application.isBatchMode && !Application.isPlaying,"batch Edit Mode required");
            var first=EditorBuildSettings.scenes.FirstOrDefault(s=>s.enabled);
            Require(first!=null && first.path=="Assets/AlderReach/Valley/Alder Reach.unity","startup scene");
            var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(first.path);
            Require(scene.isLoaded && scene.path==first.path,"load "+first.path);
            Check();
            StormAudit.Validate();
            Require(EditorApplication.ExecuteMenuItem("Alder Reach/Check scene references"),"scene references");
            Require(EditorApplication.ExecuteMenuItem("Alder Reach/Player/Check player references"),"player references");
            Require(!scene.isDirty,"unexpected scene change");
            Debug.Log("Startup verification passed / "+scene.path);
        }


        [MenuItem("Alder Reach/Player/Check investigation and night")]
        public static void Check(){
            if(Application.isPlaying)throw new InvalidOperationException("Run this check before entering Play mode.");
            EntryAudit.Check();
            var g=Object.FindAnyObjectByType<AlderGame>();
            var book=g.GetComponent<NightShift>();
            var light=g.GetComponent<DarkHours>();
            var shapes=g.GetComponent<NightPresence>();
            var score=g.GetComponent<NightScore>();
            Require(book&&light&&shapes&&score,"camera components");
            Require(book.sites.Length==(int)Leaf.Count&&book.paper,"registry and stationery");
            for(int i=0;i<book.sites.Length;i++){
                var site=book.sites[i];
                Require(site.anchor&&site.anchor.gameObject.scene==g.gameObject.scene&&site.radius>.01f&&
                    (int)site.id==i,"evidence "+i);
            }
            Require(book.sites.Select(s=>s.anchor).Distinct().Count()==book.sites.Length,"anchor collision");
            Require(book.homes.Count(h=>h)>=41,"street directory");
            foreach(var i in new[]{253,254,47,48,317,318,349,350,285,286,19})
                Require(g.access[i].locked,"initial key "+i);
            foreach(var i in SmallRooms)Require(Mathf.Abs(g.access[i].swing)>=100,g.access[i].label);
            for(int i=257;i<=260;i++)
                Require(!g.access[i].fault&&g.access[i].fixture&&light.circuits.Any(c=>c.source==g.access[i].fixture&&!c.unstable&&!c.failed),"window circuit "+i);
            var l=light.circuits;
            Require(l.Length>0&&l.All(a=>a.source)&&l.Select(a=>a.source).Distinct().Count()==l.Length,"lamp references");
            Require(l.Any(c=>c.street&&c.unstable)&&l.Any(c=>c.home&&c.unstable)&&l.Any(c=>c.failed),"faults");
            var end=light.lastService;
            Require(end&&end.sill&&end.glass.Length==18&&end.glass.All(r=>r)&&end.lamps&&
                  end.beams.Length==2&&end.beams.All(r=>r),"terminal fixtures");
            Require(shapes.actors.Length==2&&shapes.crossings.Length>=6,"encounter staging");
            foreach(var a in shapes.actors){
                Require(a&&!a.gameObject.activeSelf,"initial visibility");
                var skin=a.GetComponentInChildren<SkinnedMeshRenderer>(true);
                Require(skin&&skin.sharedMesh&&skin.bones.Length>=48&&skin.bones.All(b=>b)&&
                    skin.sharedMaterials.All(m=>m),"creature rig and surfaces");
            }
            Require(score.music.Length==4&&score.music.All(c=>c&&c.channels==2)&&
                score.music.Take(3).All(c=>c.samples==3175200),"aligned score");
            Require(score.foley.Length==15&&score.foley.Skip(1).All(c=>c&&c.frequency==48000),"spatial audio");
            string result=$"Night check passed / {book.sites.Length} sites, {l.Length} lights, {shapes.crossings.Length} crossings, 2 rigs, 4 score tracks, 14 spatial clips";
            Debug.Log(result);Builder.Status(result);
        }
    }
}
