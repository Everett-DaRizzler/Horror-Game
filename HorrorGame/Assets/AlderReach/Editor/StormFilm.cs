using System;
using System.IO;
using System.Linq;
using UnityEngine;
using Unity.Collections;
using UnityEditor;
using UnityEngine.Rendering;
using static Alder.Builder;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Alder {
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class StormFilm {
 static Camera cam; static AlderGame g;static ReachPlayer actor;
 static Texture2D image; static RenderTexture rt,old;static string dir;static int[] ids;
 static int count,frames,take,n,last,discarded,oldFps;static bool sound;static FileStream pcm;
 static Vector3 start;static Quaternion initial;static float yaw,pitch;static int rate;
 static void Shoot(){
    var id=ids[take];bool walk=(id>=101&&id<=110)||id==301||id==302||id==303;
    if(actor.Seated)actor.Use(actor.Car,actor.Side);
    actor.gameObject.SetActive(false);
    bool scripted=id>=414&&id<=419;
    if(scripted){
        actor.gameObject.SetActive(true);actor.SetExterior(false);actor.Equip(false,false);
        var target=Target(id);if(id!=415)target.Apply(false,true);var eye=target.Centre;
        if(id==415)eye=target.transform.TransformPoint(-.742f,.78f,.23f);
        var f=target.transform.forward;var pos=target.Centre-f*(id==416?.79f:id==414?2.35f:id==417?.92f:1.51f)-Vector3.up*(id==416?1.14f:.97f);
        if(id==415)pos=target.transform.TransformPoint(-1.76f,.14f,.25f);
        if(id!=415)target.Apply(false,true);
        Physics.SyncTransforms();
        actor.Place(pos,id==415?target.transform.eulerAngles.y+90:target.transform.eulerAngles.y);
        for(int j=0;j<42;j++)actor.Drive(Vector2.zero,false,false,1f/60);
        g.Follow(actor);cam.transform.LookAt(eye);
        yaw=cam.transform.eulerAngles.y;pitch=DeltaAngle(0,cam.transform.eulerAngles.x);
        actor.SetAim(yaw,pitch);g.Follow(actor);cam.fieldOfView=67;
    }else StormReview.Frame(cam,id==301?45:id==302?1:id==303?3:walk?id-100:id);
    if(walk){
        var p=cam.transform.position-Vector3.up*1.27f;
        actor.gameObject.SetActive(true);actor.SetExterior(false);
        yaw=cam.transform.eulerAngles.y;pitch=DeltaAngle(0,cam.transform.eulerAngles.x);
        if(id==301){p=new Vector3(-24,-6.23f,197.5f);yaw=19;pitch=14;}
        if(id==302){p=new Vector3(-5.41f,.3f,-2.6f);yaw=21;pitch=3;}
        if(id==303){p=new Vector3(-5.776f,.28f,217);yaw=0;pitch=6;}
        actor.Place(p,yaw,pitch);
        for(int j=0;j<45;j++)actor.Drive(Vector2.zero,false,false,1f/60);
        actor.Equip(id!=301,false);g.Follow(actor);cam.fieldOfView=67;
    }
    start=cam.transform.position;initial=cam.transform.rotation;
    n=-35;last=Time.frameCount;
    Status("Film "+take+" id="+id+" at "+start);
 }
 static AccessPoint Target(int id) {
    if(id==415)return g.access.First(x=>x.kind==AccessPoint.Kind.Car);
    string name=id==414?"155 River Road":id==416?"153 River Road sitting room":id==417?"153 River Road bedroom":id==418?"Mill tally office":"Pump House";
    return g.access.First(a=>a.label==name&&a.kind==(id==416?AccessPoint.Kind.Lamp:AccessPoint.Kind.Door));
 }
 public static void Run(string[] a){
   if(!EditorApplication.isPlaying||rt)throw new Exception("Need free play");
   dir="Library/Storm/film-"+a[2]+"/";Directory.CreateDirectory(dir);
   count=int.Parse(a[3]);ids=a.Skip(4).Select(int.Parse).ToArray();
   g=Object.FindAnyObjectByType<AlderGame>();cam=g.GetComponent<Camera>();actor=g.Local;g.enabled=false;
   Application.runInBackground=true;
   // Release the native recorder left open when the editor reloaded mid-take.
   bool closed=false;
   if(closed)Status("Released previous audio capture");
   oldFps=0;Time.captureFramerate=30;
   old=cam.targetTexture;rt=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
   rt.Create();cam.targetTexture=rt;image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
   take=frames=discarded=0;rate=AudioSettings.outputSampleRate;
   sound=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
   if(!sound)throw new Exception("Stereo renderer not started");
   pcm=File.Create(dir+"monitor.raw");
   File.WriteAllText(dir+"take.txt","30 fps, "+count+" frames/shot, "+rate+" Hz stereo capture="+sound+" views "+string.Join(" ",ids));
   Shoot();EditorApplication.update-=Tick;EditorApplication.update+=Tick;
 }
 static void Close(){
   EditorApplication.update-=Tick;
   if(sound){Status("Audio capture stopped "+AudioRenderer.Stop());sound=false;}
   if(pcm!=null){pcm.Dispose();pcm=null;}
   if(cam)cam.targetTexture=old;
   if(rt){rt.Release();Object.DestroyImmediate(rt);}rt=null;
   if(image)Object.DestroyImmediate(image);image=null;
   Time.captureFramerate=oldFps;
   Status("Reel done "+frames+" frames, "+discarded+" skipped calls, "+dir);
 }
 static void Tick(){
   if(!EditorApplication.isPlaying){Close();return;}
   if(Time.frameCount<=last){EditorApplication.QueuePlayerLoopUpdate();return;}
   try{
   discarded+=Time.frameCount-last-1;last=Time.frameCount;
   if(sound){
      int len=AudioRenderer.GetSampleCountForCaptureFrame()*2;
      if(len>0){
       using(var samples=new NativeArray<float>(len,Allocator.Temp)){
       if(AudioRenderer.Render(samples)&&n>=0){
          byte[] b=new byte[len*4];Buffer.BlockCopy(samples.ToArray(),0,b,0,b.Length);pcm.Write(b,0,b.Length);
       }}
      }
   }
   if(n>=0){
      var prev=RenderTexture.active;
      try{
         RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);
         File.WriteAllBytes(dir+(frames++).ToString("00000")+".jpg",image.EncodeToJPG(94));
      }finally{RenderTexture.active=prev;}
   }
   if(++n>=count){
      Status("Take "+ids[take]+" from "+start+" to "+cam.transform.position);
      if(++take==ids.Length){Close();return;}
      Shoot();return;
   }
   float progress=Clamp01(n/(float)(count-1));
   float offset=SmoothStep(0,1,progress);
   int id=ids[take];
   if(id>=414&&id<=419){
      var target=Target(id);float t=n/30f;
      if(n==(id==414?22:17)){Status("Film interaction "+id+" "+g.Inspect(true));}
      if(id==415){
         if(actor.Seated)actor.SetAim(target.transform.eulerAngles.y+Lerp(-13,35,SmoothStep(0,1,InverseLerp(.8f,3.9f,t))),14-7*offset);
      }else if(id==416){
         actor.SetAim(yaw+Lerp(0,-103,SmoothStep(0,1,InverseLerp(.9f,3.9f,t))),Lerp(pitch,11,offset));
      }else{
         float move=0;
         if(id==414&&t>=0&&t<.61f)move=.75f;
         if(t>1.28f&&t<(id==419?2.64f:id==417?2.13f:2.58f))move=.99f;
         var spin=SmoothStep(0,1,InverseLerp(2.52f,4.2f,t));
         float turn=id==418?42:id==419?-49:id==417?55:-68;
         actor.SetAim(yaw+turn*spin,Lerp(pitch,9,SmoothStep(0,1,InverseLerp(.65f,2.25f,t))));
         actor.Drive(new Vector2(0,move),false,false,1f/30);
      }
      g.Follow(actor);
   }else if(actor.gameObject.activeSelf && id!=452 && id!=455){
      actor.SetAim(yaw+(id==301?23:id==302?29:id==303?31:5)*offset,pitch+(id==301?-9:id==303?8:1)*offset);
      float advance=n<0?0:id==301?.92f:id==302?.98f:id==303?.85f:id==105?.55f:id==107?.62f:id==101?.38f:0;
      if(id==302)actor.Equip(true,progress>.22f&&progress<.73f);
      actor.Drive(new Vector2(0,advance),false,false,1f/30);g.Follow(actor);
   }else{
      var right=initial*Vector3.right;right.y=0;
      float d=id==44?.043f:id==13?.18f:id==6?.33f:id==2?.29f:.63f;
      cam.transform.SetPositionAndRotation(start+right*((offset-.5f)*d),initial*Quaternion.Euler(0,(offset-.5f)*(id==13||id==44?-6:5),0));
   }
   EditorApplication.QueuePlayerLoopUpdate();
   }catch(Exception ex){Status("Film exception "+ex);Close();}
 }
}
}