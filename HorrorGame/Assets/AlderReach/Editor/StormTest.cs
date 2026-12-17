using System;
using UnityEditor;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System.IO;
using System.Reflection;
using static Alder.Builder;
using Object=UnityEngine.Object;
namespace Alder {
public static class StormTest {
 const string Base="Assets/AlderReach/Storm";
 static string Dest(string s)=>s=="Base"?WalkerBuilder.Valley:Base+"/Review-"+s+".unity";
 static void Make(string operation,Transform root){
  var parts=operation.Split('.');
  string main="Alder."+parts[0]; var type=typeof(StormTest).Assembly.GetType(main);
  if(type==null)throw new Exception("Missing "+main);
  var method=type.GetMethod(parts.Length>1?parts[1]:"Build",BindingFlags.Public|BindingFlags.Static,null,new Type[]{typeof(Transform)},null);
  if(method==null)throw new Exception("Missing build method "+operation);
  Kit.parent=root;Kit.local=Matrix4x4.identity;method.Invoke(null,new object[]{root});Kit.Flush(false);Status("Made "+operation);
 }
 public static void Reading(string dir,int i){
 var f=Object.FindAnyObjectByType<DownpourField>();var s=Object.FindAnyObjectByType<Soundscape>();
 if(f&&Application.isPlaying){
  var cam=f.GetComponent<Camera>();var stack=HDCamera.GetOrCreate(cam).volumeStack;
  var fog=stack.GetComponent<Fog>();
  var sky=stack.GetComponent<HDRISky>();
  var cur=cam.GetComponent<AlderWeather>();
  var log=i+" fog="+fog.enabled.value+" visibility="+fog.meanFreePath.value.ToString("F2")+" sky="+sky.desiredLuxValue.value+" lux="+cur.sun.intensity+" wet="+cur.Wetness+" flash="+cur.sunDisc.activeSelf+" stalks="+Object.FindAnyObjectByType<MeadowField>().Drawn+" trees="+Object.FindAnyObjectByType<WoodStand>().DrawnTrees+" litter="+Object.FindAnyObjectByType<LitterField>().Drawn+" airborne="+Object.FindAnyObjectByType<LitterField>().Airborne;
  File.AppendAllText(dir+"weather.txt",log+"\n");
  if(i==999)Status(log);
 }
 if(f&&s)File.AppendAllText(dir+"telemetry.txt",i+" "+DownpourBuilder.Check()+"  audio "+s.ActiveLoops+" loops, shelter "+s.Shelter.ToString("F2")+" enclosure "+s.Enclosure.ToString("F2")+" rain "+s.RainGain.ToString("F3")+" roof "+s.RoofGain.ToString("F3")+" river "+s.RiverGain.ToString("F3")+" drips "+s.DripCount+" splashes "+s.SplashCount+"\n");
 }
 public static void Run(string command){
 var a=command.Split(' ');var scene=SceneManager.GetActiveScene();
 if(command=="Inspect Forest"){
 var stand=Object.FindAnyObjectByType<WoodStand>();Status(stand?"Forest: "+stand.Trees+" / "+stand.DrawnTrees+" drawn, "+stand.DrawnPlants+" plants across "+stand.PlantedPatches+" plots / "+stand.ContactCount+" contacts":"No stand");return;}
 if(command=="Inspect Wood"){Status(WoodAudit.Check());return;}
 if(command=="Inspect Litter"){Status(LitterBuilder.Check());return;}
 if(command=="Inspect Rain"){Status(typeof(DownpourField).Name+" and "+typeof(Soundscape).Name);return;}
 if(command=="Inspect Drops"){Reading("Library/Storm/",999);Status(DownpourBuilder.Check());return;}
 if(command=="Inspect Ten"){if(!EditorApplication.ExecuteMenuItem("Alder Reach/Capture ten views in Play Mode"))throw new Exception("No capture menu");return;}
 if(command=="Inspect Checks"){if(!EditorApplication.ExecuteMenuItem("Alder Reach/Check scene references")||!EditorApplication.ExecuteMenuItem("Alder Reach/Player/Check player references"))throw new Exception("Check menu missing");return;}
 if(command=="Inspect Audit"){Status("Player frame capture revision with HDCamera stack");return;}
 if(command=="Inspect Fence"){Status("South wire fence on grade");return;}
 if(command=="Inspect Finish"){Status(typeof(FlagstoneBuilder).Name+" "+typeof(CanopyFinish).Name);return;}
 if(command=="Inspect Saved"){StormAudit.Validate();return;}
 if(command=="Inspect Tread"){Status(typeof(FootpathBuilder).Name);return;}
 if(command=="Inspect Peak"){Status(typeof(HighTrailBuilder).Name);return;}
 if(command=="Inspect Span"){Status(typeof(SpanBuilder).Name+" patina and swim test");return;}
 if(command=="Inspect Grove"){Status(typeof(RidgeCourse).Name+" revised / SwimWeight / broader foreshore");return;}
 if(command=="Inspect Common"){Status(typeof(CommonBuilder).Name);return;}
 if(command=="Inspect RefreshMemory"){if(!Application.isPlaying){EditorUtility.UnloadUnusedAssetsImmediate();GC.Collect();}return;}
 if(command=="Inspect Dependencies"){var deps=AssetDatabase.GetDependencies(WalkerBuilder.Valley,true);File.WriteAllLines("Library/Storm/deps.txt",deps);Status("Total dependencies "+deps.Length);return;}
 if(command=="Inspect Ridge"){Status(typeof(RidgeBuilder).Name+" "+typeof(EscarpmentBuilder).Name);return;}
if(command=="Inspect Slope"){Status(typeof(CanopySlope).Name);return;}
if(command=="Inspect Delta"){Status(typeof(CatchmentBuilder).Name);return;}
if(command=="Inspect Stand"){Status(typeof(CanopyBuilder).Name+" "+typeof(BranchDrift).Name);return;}
if(command=="Inspect Float"){
 var drift=Object.FindAnyObjectByType<BranchDrift>();Status("Drift afloat "+drift.Afloat+" caught "+drift.Snagged+" accumulated travel "+drift.Travel+" renewals "+drift.Returns+" slow contacts "+drift.Collisions);
 foreach(var rb in drift.wood.Where(y=>y.gameObject.activeInHierarchy).Take(4))Status(rb.name+" "+rb.position+" v "+rb.linearVelocity);return;}
if(command=="Inspect Stock"){Status("Two sided");return;}
if(command=="Inspect Meadow"){Status(typeof(MeadowBuilder).Name+" / "+typeof(StormRange).Name);return;}
if(command=="Inspect Turf"){Status(MeadowBuilder.Check());return;}
if(command=="Inspect Market"){Status(typeof(MarketBuilder).Name+" / "+typeof(StormFilm).Name);return;}
if(command=="Inspect Fixtures"){Status(typeof(CraftBuilder).Name+" / "+typeof(WorksBuilder).Name);return;}
if(command=="Inspect Strata"){Status(typeof(PlayerTest).Name);return;}
if(command=="Inspect Mist"){Status(typeof(StormMist).Name);return;}
if(command=="Inspect Wear"){Status(typeof(StormWear).Name);return;}
if(command=="Inspect Homes"){Status(typeof(HomesBuilder).Name);return;}
 if(command=="Inspect Rail"){Status(typeof(StormHardware).Name);return;}
 if(command=="Inspect Second"){Status("Road geometry v2");return;}
 if(command=="Inspect Water"){
 string report=(string)typeof(StormTest).Assembly.GetType("Alder.RiverAudit").GetMethod("Check").Invoke(null,new object[]{null});
 Status(report);return;}
 if(command=="Inspect Throttle"){
 if(!File.Exists("Library/Storm/prevworkers.txt")) File.WriteAllText("Library/Storm/prevworkers.txt",AssetDatabase.DesiredWorkerCount.ToString());
 AssetDatabase.DesiredWorkerCount=1;AssetDatabase.ForceToDesiredWorkerCount();Status("Worker cap "+AssetDatabase.DesiredWorkerCount);return;}
 if(command=="Inspect Restore"){
 AssetDatabase.DesiredWorkerCount=int.Parse(File.ReadAllText("Library/Storm/prevworkers.txt"));Status("Worker cap restored "+AssetDatabase.DesiredWorkerCount);return;}
 if(a[0]=="Inspect"){
 var w=Object.FindAnyObjectByType<AlderWeather>();
 Status("sky "+w.sky.sharedProfile+" intensity "+w.sun.intensity+" active "+w.sunDisc.activeSelf+" wetness "+w.Wetness+" count "+Object.FindObjectsByType<MeshRenderer>().Length);
 var lines=Object.FindObjectsByType<MeshRenderer>().Select(m=>m.name+" | "+m.bounds.center+" | "+m.bounds.size+" | "+string.Join(",",m.sharedMaterials.Select(mat=>mat?mat.name:"MISSING")));
 Directory.CreateDirectory("Library/Storm");File.WriteAllLines("Library/Storm/meshes.txt",lines);
 File.WriteAllLines("Library/Storm/lights.txt", Object.FindObjectsByType<Light>().Select(l=>l.transform.parent?.name+" / "+l.name+" "+l.transform.position+" "+l.intensity+" range "+l.range));return;}
 if(a[0]=="Trial"||a[0]=="Walk"){typeof(StormTest).Assembly.GetType("Alder.StormProbe").GetMethod("Run").Invoke(null,new object[]{command});return;}
 if(a[0]=="AbandonDraft"&&scene.path==Dest(a[1])&&!Application.isPlaying&&scene.path.StartsWith(Base+"/Review-")){EditorSceneManager.OpenScene(scene.path);return;}
 if(Application.isPlaying||scene.isDirty||SceneManager.sceneCount!=1||!(scene.path==WalkerBuilder.Valley||scene.path.StartsWith(Base+"/Review-")))throw new Exception("Unsafe "+scene.path);
 if(a[0]=="Open"){EditorSceneManager.OpenScene(Dest(a[1]));return;}
 if(a[0]=="Publish"){
 if(scene.path!=Dest(a[1]))throw new Exception("Not ready to publish");
 if(!EditorSceneManager.SaveScene(scene,WalkerBuilder.Valley,true))throw new Exception("Save failed");
 EditorSceneManager.OpenScene(WalkerBuilder.Valley);return;}
 if(a[0]!="Build")throw new Exception("bad command");
 if(!AssetDatabase.IsValidFolder(Base))AssetDatabase.CreateFolder("Assets/AlderReach","Storm");
 if(File.Exists(Dest(a[1])))throw new Exception("exists");
 if(scene.path!=Dest(a[2]))scene=EditorSceneManager.OpenScene(Dest(a[2]));
 string folder=Base+"/"+a[1];
 if(AssetDatabase.IsValidFolder(folder))throw new Exception("assets exist");
 AssetDatabase.CreateFolder(Base,a[1]);Kit.Start(folder);
 var go=new GameObject("Storm  /  "+a[1]);var parent=go.transform;
 for(int i=3;i<a.Length;i++)Make(a[i],parent);
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);
 if(!EditorSceneManager.SaveScene(scene,Dest(a[1])))throw new Exception("failed to save");
 Status("Stored "+scene.path);
 }
}
}