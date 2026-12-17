using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Alder
{
    /// <summary>Bakes a sparse set of paired banks from the actual displaced surface.
    /// Call once after RiverBuilder.Build, with the storm's persistent scene parent.</summary>
    public static class SoundscapeBuilder
    {
        public const string Folder = "Assets/AlderReach/Storm/Soundscape/";

        static AudioClip Clip(string name)
        {
            string path = Folder + name + ".wav";
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (!importer) throw new InvalidOperationException("Missing soundscape source " + path);
            var settings = importer.defaultSampleSettings;
            if (settings.compressionFormat != AudioCompressionFormat.PCM ||
                settings.loadType != AudioClipLoadType.DecompressOnLoad ||
                settings.sampleRateSetting != AudioSampleRateSetting.PreserveSampleRate ||
                importer.forceToMono)
            {
                settings.compressionFormat = AudioCompressionFormat.PCM;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                importer.forceToMono = false;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            int expected = name=="Rainfall" || name=="Boughs" ? 2 : 1;
            if (!clip || clip.samples==0 || clip.frequency!=24000 || clip.channels!=expected)
                throw new InvalidOperationException("Invalid storm clip configuration " + path);
            return clip;
        }

        static AudioClip[] Takes(string key)
        {
            var clips = new AudioClip[5];
            for (int i=0;i<clips.Length;i++) clips[i]=Clip(key+(i+1));
            return clips;
        }

        static Soundscape.Course Bake(RiverFlow flow)
        {
            bool creek = flow.name.Contains("Fern Creek");
            bool pump = flow.name.Contains("Pump channel");
            var course = new Soundscape.Course
            {
                flow=flow, rush=Clip(creek ? "FernCreek" : pump ? "Tailrace" : "AlderRiver"),
                depth=creek ? 9.5f : pump ? 7f : 19f,
                reach=creek ? 49 : pump ? 42 : 96,
                tune=creek ? 1.062f : pump ? .914f : 1
            };
            var rows = new List<Vector4>();
            var vertices = new List<Vector3>();
            foreach (var tile in flow.tiles)
            {
                if (!tile.filter || !tile.filter.sharedMesh || tile.rows<1 || tile.cols<1)
                    throw new InvalidOperationException("Missing flow mesh for "+flow.name);
                tile.filter.sharedMesh.GetVertices(vertices);
                int stride=tile.cols+1;
                int step=Mathf.Max(1,Mathf.RoundToInt(tile.rows*(creek || pump ? .68f : 2.4f)/(tile.end-tile.start)));
                if (vertices.Count != stride*(tile.rows+1))
                    throw new InvalidOperationException("Unexpected bank topology for "+flow.name);
                for (int i=0; i<=tile.rows; i=Mathf.Min(i+step,tile.rows))
                {
                    var left=vertices[i*stride];
                    var right=vertices[i*stride+tile.cols];
                    var center=vertices[i*stride+tile.cols/2];
                    float inset = tile.margin + (creek ? .38f : pump ? .72f : 1.7f);
                    if (rows.Count==0 || center.x>rows[rows.Count-1].x+.001f)
                        rows.Add(new Vector4(center.x,center.y,left.z+inset,right.z-inset));
                    if (i==tile.rows) break;
                }
            }
            course.banks=rows.ToArray();
            if (course.banks.Length<2) throw new InvalidOperationException("No river banks for "+flow.name);
            return course;
        }

        public static void Build(Transform parent)
        {
            var weather=Object.FindAnyObjectByType<AlderWeather>();
            if (!weather || !weather.TryGetComponent<Camera>(out var camera))
                throw new InvalidOperationException("The valley needs an active weather camera.");
            var clippedRain=Clip("Rainfall");
            var wind=Clip("Boughs");
            var impact=Clip("UnderRoof");
            var white=Clip("BreakingWater");
            var drips=Takes("Drip");
            var steps=Takes("Wade");
            var channels=new List<Soundscape.Course>();
            foreach (var river in Object.FindObjectsByType<RiverFlow>())
                if (river.gameObject.scene==parent.gameObject.scene && river.isActiveAndEnabled) channels.Add(Bake(river));
            if (channels.Count==0) throw new InvalidOperationException("Build the moving water before the soundscape.");
            var sound=parent.GetComponentInChildren<Soundscape>(true);
            if (!sound)
            {
                var go=new GameObject("Storm  /  weather, shelter and moving water");
                go.transform.SetParent(parent,false);
                go.transform.position=Vector3.zero;
                sound=go.AddComponent<Soundscape>();
            }
            sound.weather=weather;
            sound.game=weather.GetComponent<AlderGame>();
            sound.observer=camera;
            sound.rainfall=clippedRain;
            sound.boughs=wind;
            sound.roof=impact;
            sound.breakers=white;
            sound.drops=drips;
            sound.wading=steps;
            sound.courses=channels.ToArray();
            EditorUtility.SetDirty(sound);
            Debug.Log("Storm acoustics bound to "+channels.Count+" waterways, the weather camera and 17 PCM clips.");
        }
    }
}

