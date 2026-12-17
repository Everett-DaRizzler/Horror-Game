using UnityEditor;
using System.IO;
using System;
using UnityEngine.SceneManagement;
[InitializeOnLoad, Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static class LocalAudit {
 static LocalAudit(){EditorApplication.update+=Check;}
 static double next;
 static void Log(object s)=>File.AppendAllText("Library/AlderStatus.txt",DateTime.Now+" "+s+"\n");
 static void Check(){
 if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.4;
 string path="Library/AlderTask.txt";if(!File.Exists(path)||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
 string task=File.ReadAllText(path).Trim();File.Delete(path);
 try{var sc=SceneManager.GetActiveScene();
 if(task=="Refresh")AssetDatabase.Refresh();
 else if(task=="Status")Log(sc.path+" dirty="+sc.isDirty+" playing="+EditorApplication.isPlaying);
 else if(task=="Play"&&!sc.isDirty)EditorApplication.isPlaying=true;
 else if(task=="Stop")EditorApplication.isPlaying=false;
 else if(task.StartsWith("Entry "))typeof(LocalAudit).Assembly.GetType("Alder.EntryTest").GetMethod("Run").Invoke(null,new object[]{task});
 else typeof(LocalAudit).Assembly.GetType("Alder.StormReview").GetMethod("Command").Invoke(null,new object[]{task});
 Log(task+" OK");}
 catch(Exception e){Log(e);}
 }
}
