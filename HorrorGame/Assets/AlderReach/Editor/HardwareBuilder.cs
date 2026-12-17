using System;
using UnityEditor;
using UnityEngine;
using Cue=Alder.EntryAudio.Cue;

namespace Alder
{
    public static class HardwareBuilder
    {
        const string Folder="Assets/AlderReach/Storm/Hardware/";
        const int WorldCount=EntryAudio.Takes*(int)Cue.Count;

        static string Name(int n)
        {
            if(n<WorldCount)return ((Cue)(n/EntryAudio.Takes)).ToString()+(n%EntryAudio.Takes+1);
            return (n-WorldCount) switch {
                0=>"on_torch01",1=>"on_torch02",2=>"off_torch01",3=>"off_torch02",
                _=>throw new ArgumentOutOfRangeException(nameof(n))
            };
        }

        static AudioClip Load(int index)
        {
            string path=Folder+Name(index)+".wav";
            var importer=AssetImporter.GetAtPath(path) as AudioImporter;
            if(!importer)throw new InvalidOperationException("Missing hardware recording "+path);
            var settings=importer.defaultSampleSettings;
            if(settings.compressionFormat!=AudioCompressionFormat.PCM ||
               settings.loadType!=AudioClipLoadType.DecompressOnLoad ||
               settings.sampleRateSetting!=AudioSampleRateSetting.PreserveSampleRate ||
               !settings.preloadAudioData || importer.forceToMono)
            {
                settings.compressionFormat=AudioCompressionFormat.PCM;
                settings.loadType=AudioClipLoadType.DecompressOnLoad;
                settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                settings.preloadAudioData=true;
                importer.forceToMono=false;
                importer.defaultSampleSettings=settings;
                importer.SaveAndReimport();
            }
            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            Require(clip,index);
            return clip;
        }

        static void Require(AudioClip clip,int index)
        {
            if(!clip || clip.channels!=1 || clip.frequency!=48000 || clip.samples<4096 ||
               clip.loadType!=AudioClipLoadType.DecompressOnLoad ||
               AssetDatabase.GetAssetPath(clip)!=Folder+Name(index)+".wav")
                throw new InvalidOperationException("Invalid hardware take "+Name(index));
        }

        public static int Check(EntryAudio fx)
        {
            if(!fx || fx.sounds==null || fx.sounds.Length!=WorldCount || fx.torch==null || fx.torch.Length!=4)
                throw new InvalidOperationException("Incomplete hardware sounds.");
            for(int i=0;i<WorldCount;i++)Require(fx.sounds[i],i);
            for(int i=0;i<4;i++)Require(fx.torch[i],WorldCount+i);
            AudioClip First(Cue cue)=>fx.sounds[(int)cue*EntryAudio.Takes];
            if(fx.woodOpen!=First(Cue.OakOpen)||fx.woodShut!=First(Cue.OakShut)||
               fx.steelOpen!=First(Cue.SteelOpen)||fx.steelShut!=First(Cue.SteelShut)||
               fx.locked!=First(Cue.Locked)||fx.snap!=First(Cue.SwitchOn)||fx.cabin!=First(Cue.Sit))
                throw new InvalidOperationException("A legacy hardware slot still points outside this bank.");
            return WorldCount+4;
        }

        public static void Build(Transform root)
        {
            var game=UnityEngine.Object.FindAnyObjectByType<AlderGame>();
            if(!game || !root || root.gameObject.scene!=game.gameObject.scene)
                throw new InvalidOperationException("Open the equipped valley before assigning hardware sounds.");
            var sounds=new AudioClip[WorldCount];
            var torch=new AudioClip[4];
            for(int i=0;i<sounds.Length;i++)sounds[i]=Load(i);
            for(int i=0;i<torch.Length;i++)torch[i]=Load(WorldCount+i);
            var fx=game.GetComponent<EntryAudio>();
            if(!fx)fx=game.gameObject.AddComponent<EntryAudio>();
            fx.sounds=sounds;
            fx.torch=torch;
            AudioClip First(Cue cue)=>sounds[(int)cue*EntryAudio.Takes];
            fx.woodOpen=First(Cue.OakOpen);fx.woodShut=First(Cue.OakShut);
            fx.steelOpen=First(Cue.SteelOpen);fx.steelShut=First(Cue.SteelShut);
            fx.locked=First(Cue.Locked);fx.snap=First(Cue.SwitchOn);fx.cabin=First(Cue.Sit);
            EditorUtility.SetDirty(fx);
            Builder.Status("Hardware and handling • "+Check(fx)+" mono takes");
        }
    }
}
