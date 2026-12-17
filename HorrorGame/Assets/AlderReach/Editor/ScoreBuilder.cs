using System;
using UnityEditor;
using UnityEngine;
namespace Alder
{
    public static class ScoreBuilder
    {
        static AudioClip Sound(string key,bool stereo){
            string file="Assets/AlderReach/Storm/"+(stereo?"Score/":"Woods/")+key+".wav";
            var importer=AssetImporter.GetAtPath(file) as AudioImporter;
            if(!importer)throw new InvalidOperationException(file);
            var s=importer.defaultSampleSettings;
            if(s.compressionFormat!=AudioCompressionFormat.PCM||s.loadType!=AudioClipLoadType.DecompressOnLoad||
                !s.preloadAudioData||s.sampleRateSetting!=AudioSampleRateSetting.PreserveSampleRate||importer.forceToMono){
                s.compressionFormat=AudioCompressionFormat.PCM;
                s.loadType=AudioClipLoadType.DecompressOnLoad;
                s.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                s.preloadAudioData=true;importer.forceToMono=false;importer.defaultSampleSettings=s;
                importer.SaveAndReimport();
            }
            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(file);
            if(!clip||clip.channels!=(stereo?2:1)||clip.frequency!=(stereo?44100:48000))
                 throw new InvalidOperationException(file);
            return clip;
        }
        public static void Build(Transform root){
            var game=UnityEngine.Object.FindAnyObjectByType<AlderGame>();
            if(!game.GetComponent<NightPresence>()||game.GetComponent<NightScore>())
                throw new InvalidOperationException("Expected the valley with active encounters");
            var n=game.gameObject.AddComponent<NightScore>();
            n.music=Array.ConvertAll(new[]{"River","Carbon","Extra","Seat14"},name=>Sound(name,true));
            n.foley=new AudioClip[15];
            for(int j=1;j<=9;j++)n.foley[j]=Sound(((Echo)j).ToString(),false);
            int k=NightScore.FirstStep;
            foreach(string name in new[]{"Foot1","Foot2","Foot3","Rustle","Call"})n.foley[k++]=Sound(name,false);
            for(int j=0;j<3;j++)if(n.music[j].samples!=3175200)
                throw new InvalidOperationException("Score stems must loop precisely after 72 seconds.");
            EditorUtility.SetDirty(n);
            Builder.Status("Two Suns / 3 x 72 s phase-locked stems, 23 s coda + 14 spatial clips");
        }
    }
}