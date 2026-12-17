using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Alder
{
    // Inspects the scene on disk and its active systems without building or replacing it.
    public static class StormAudit
    {
        [MenuItem("Alder Reach/Storm/Check active valley")]
        public static void Validate()
        {
            var scene=SceneManager.GetActiveScene();
            var actor=Object.FindAnyObjectByType<AlderGame>();
            if(!scene.isLoaded||!actor||actor.gameObject.scene!=scene)
                throw new InvalidOperationException("Open the equipped Alder Reach scene first.");
            var report=new StringBuilder();
            var faults=new List<string>();
            void Require(bool valid,string info){if(!valid)faults.Add(info);}
            var objects=scene.GetRootGameObjects().SelectMany(t=>t.GetComponentsInChildren<Transform>(true)).ToArray();
            int missing=objects.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
            Require(missing==0,"Missing scripts "+missing);
            var filters=objects.Select(t=>t.GetComponent<MeshFilter>()).Where(f=>f&&f.TryGetComponent<MeshRenderer>(out _)).ToArray();
            var materials=new HashSet<Material>();
            long triangles=0;
            foreach(var f in filters)
            {
                var mesh=f.sharedMesh;
                if(!mesh){faults.Add(f.name+" lacks a mesh");continue;}
                var slots=f.GetComponent<MeshRenderer>().sharedMaterials;
                Require(mesh.subMeshCount==slots.Length,"Material slot mismatch on "+f.name);
                foreach(var mat in slots)materials.Add(mat);
                for(int i=0;i<mesh.subMeshCount;i++)
                    if(mesh.GetTopology(i)==MeshTopology.Triangles)triangles+=mesh.GetIndexCount(i)/3;
            }
            foreach(var m in materials)Require(m&&m.shader&&m.shader.isSupported&&m.shader.name!="Hidden/InternalErrorShader",
                "Material or shader unavailable on "+(m?m.name:"empty slot"));
            var colliders=Object.FindObjectsByType<MeshCollider>().Where(c=>c.enabled&&c.gameObject.scene==scene).ToArray();
            Require(colliders.All(c=>c.sharedMesh),"Empty collider mesh");
            var tiles=colliders.Count(c=>c.name.StartsWith("Watershed ",StringComparison.Ordinal));
            var ways=colliders.Count(c=>c.name.EndsWith(" • wearing course",StringComparison.Ordinal));
            Require(tiles>=112&&ways>=29,"Incomplete walking surface "+tiles+" tiles / "+ways+" ways");
            var weather=actor.GetComponent<AlderWeather>();
            Require(weather&&weather.storm&&weather.sky&&weather.sky.sharedProfile==weather.storm&&weather.Wetness>=.99f&&
                weather.sun&&!weather.sunDisc.activeSelf&&weather.storm.TryGet<Fog>(out var fog)&&fog.active&&fog.enabled.value,
                "The shared wet-weather profile or fog is missing.");
            var sound=Object.FindAnyObjectByType<Soundscape>();
            Require(sound&&sound.rainfall&&sound.boughs&&sound.roof&&sound.breakers&&
                sound.courses!=null&&sound.courses.Length>=3&&sound.courses.All(c=>c.flow&&c.rush&&c.banks.Length>1)&&
                sound.drops.Length>0&&sound.drops.All(c=>c)&&sound.wading.Length>0&&sound.wading.All(c=>c),"Incomplete storm audio.");
            Require(actor.chart&&actor.player&&actor.marketDoor,"Missing player, map or market door.");
            var deps=AssetDatabase.GetDependencies(scene.path,true);
            Require(!deps.Any(p=>p!=scene.path&&p.StartsWith("Assets/AlderReach/Storm/Review-",StringComparison.Ordinal)),
                "Dependency on a review scene");
            report.AppendLine("Valley • "+scene.path+" • "+filters.Length+" mesh renderers, "+materials.Count+
                " distinct materials, "+triangles+" triangles before culling, "+colliders.Length+" active mesh colliders, "+
                tiles+" ground tiles, "+ways+" roads and trails, "+deps.Length+" dependencies, "+missing+" missing scripts.");
            report.AppendLine(DownpourBuilder.Check());
            report.AppendLine(WoodAudit.Check());
            report.AppendLine(MeadowBuilder.Check());
            report.AppendLine(LitterBuilder.Check());
            report.AppendLine(RiverAudit.Check());
            if(faults.Count>0){
                report.AppendLine(string.Join(Environment.NewLine,faults.Take(12)));
                Builder.Status(report.ToString());
                throw new InvalidOperationException(faults.Count+" issues. "+report);
            }
            Builder.Status(report+"Storm audit passed");
            Debug.Log(report+"Storm audit passed");
        }
    }
}
