using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using static Alder.Builder;
using static Alder.Kit;
using Object=UnityEngine.Object;
namespace Alder
{
 [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
 public static class EntryTest
 {
  static AlderGame G=>Object.FindAnyObjectByType<AlderGame>();
  static string path="Library/Storm/";
  static string Pos(Vector3 p)=>p.ToString("F3");
  public static void Run(string arg)
  {
   var words=arg.Split(' ');var g=G;
   if(words[1]=="Audit"){EntryAudit.Check();return;}
   if(words[1]=="List"){
    File.WriteAllLines(path+"places.txt",g.access.Select(p=>p.index+"|"+p.kind+"|"+p.label+"|"+p.locked+"|"+Pos(p.Centre)+"|"+p.transform.eulerAngles.y+"|"+p.startsOn+"|"+Pos(p.transform.root.position)));
    return;
   }
   if(words[1]=="Check"){Check(g,words[2]);return;}
   if(words[1]=="Routes"){Routes(g,words[2]);return;}
   if(words[1]=="Map"){
    var c=g.rangerMap;
    var pos=World(9,V(-.34f,.15f,-1.64f));
    Test(g,pos,Builder.headings[9],35);
    var hit=Click(g,c.bounds.center,out string what);
    Status((g.MapVisible?"PASS ":"FAIL ")+"map at ranger desk "+what+" "+hit);
    g.ShowMap(false);g.Rescue();return;}
   if(words[1]=="Peer"){PlayerTest.Pair(g);return;}
   if(words[1]=="State"){Status($"Avatar {g.Local?.Seated} access {g.access.Length} agents {Object.FindObjectsByType<ReachPlayer>().Length}");return;}
   throw new Exception("Unknown "+arg);
  }
 public static void Frame(Camera cam,int i)
 {
    var game=G;var actor=game.Local;
    if(actor.Seated){actor.gameObject.SetActive(true);actor.Use(actor.Car,actor.Side);actor.gameObject.SetActive(false);}
    Vector3 eye=default,aim=default;
    void Site(int n,Vector3 a,Vector3 b){eye=World(n,a);aim=World(n,b);}
    cam.fieldOfView=68;
    switch(i){
    case 442:Site(3,V(2.51f,2.61f,10.77f),V(.1f,1.58f,4.14f));break;
    case 443:Site(6,V(15.68f,1.69f,11.89f),V(12.66f,1.39f,9.67f));break;
    case 444:Site(7,V(6.19f,1.78f,9.347f),V(9.46f,1.18f,9.14f));break;
    case 445:eye=V(13.83f,1.67f,11.95f);aim=V(10.52f,1.14f,5.31f);break;
    case 446:Site(6,V(16.09f,1.67f,17.74f),V(12.69f,1.44f,9.62f));break;
    case 447:Site(3,V(-3.36f,2.26f,7.63f),V(.46f,1.94f,11.56f));break;
    case 448:Site(5,V(-4.17f,1.72f,2.39f),V(-.27f,1.11f,-1.894f));break;
    case 449:eye=V(11.51f,1.74f,5.74f);aim=V(18.03f,1.35f,4.94f);break;
    case 430:Site(5,V(-1.81f,1.42f,.04f),V(-4.3f,.8f,-2.54f));break;
    case 431:Site(8,V(-2.315f,1.68f,7.6f),V(.12f,1.41f,10.29f));break;
    case 432:Site(9,V(.91f,1.59f,-1.95f),V(-1.54f,1.21f,-3.815f));break;
    case 433:eye=V(-656.22f,150.35f,-592.23f);aim=V(-641.94f,149.32f,-590.07f);break;
    case 434:eye=V(-14.94f,1.94f,10.79f);aim=V(-16.11f,1.15f,6.85f);break;
    case 435:eye=V(-16.72f,1.925f,-11.026f);aim=V(-17.775f,1.303f,-14.56f);break;
    case 436:eye=V(-20.41f,1.99f,-9.84f);aim=V(-21.922f,1.18f,-8.55f);break;
    case 437:eye=V(-50.89f,1.94f,-112.81f);aim=V(-54.452f,1.296f,-114.49f);break;
    case 438:eye=V(-47.945f,1.961f,97.19f);aim=V(-44.02f,1.27f,95.12f);break;
    case 439:Site(6,V(-22f,1.45f,70.5f),V(-13f,.31f,59));break;
    case 440:Site(8,V(-4.72f,1.81f,-1.89f),V(-15,.013f,1.4f));break;
    case 441:Site(6,V(21,1.79f,13),V(16.02f,1.18f,11.5f));break;
    case 420:Site(3,V(-5.3f,2.04f,1.7f),V(0,1.95f,10));break;
    case 421:Site(5,V(-2.42f,1.58f,-1.69f),V(-4.35f,1.15f,.81f));break;
    case 422:Site(6,V(12.54f,1.72f,10.12f),V(14.53f,1.37f,12));break;
    case 423:Site(7,V(5.87f,1.84f,7.08f),V(7.22f,1.54f,10.71f));break;
    case 424:Site(8,V(-1.32f,1.61f,6.24f),V(-4.99f,1.52f,8.6f));break;
    case 425:Site(9,V(-1.32f,1.58f,-1.52f),V(.47f,1.32f,-.55f));break;
    case 426:eye=V(10.77f,1.76f,8.02f);aim=V(14,1.36f,13);break;
    case 427:Site(6,V(12.10f,1.64f,5.81f),V(14.11f,1.3f,9.2f));break;
    case 428:Site(7,V(4.7f,1.62f,2.27f),V(5.8f,1.04f,7.28f));break;
    case 429:Site(8,V(.23f,1.66f,2.28f),V(0,1.24f,6.72f));break;
    default:
      if(i>=450&&i<470){
       var car=game.access.Where(a=>a.kind==AccessPoint.Kind.Car&&!a.locked).ElementAt((i-450)/3);
       int side=i%3==1?1:-1;
       actor.gameObject.SetActive(true);actor.SetExterior(i%3==2);
       Test(game,car.transform.TransformPoint(side*1.59f,.16f,.21f),car.transform.eulerAngles.y-90*side,25);
       Click(game,car.transform.TransformPoint(.71f*side,.76f,.23f),out var hit);
       if(!actor.Seated)throw new Exception("Cannot get into "+car.label+" "+hit);
       actor.Equip(false,false);actor.SetAim(car.transform.eulerAngles.y-12*side,15);
       if(i%3!=2){game.Follow(actor);cam.fieldOfView=67;return;}
       eye=car.transform.TransformPoint(-2.09f,1.28f,.76f);aim=car.transform.TransformPoint(-.38f,1.04f,.065f);cam.fieldOfView=41;break;
      }
      if(i>=5000&&i<5016){
       var t=game.access.Where(a=>a.label.EndsWith(" shed")).ElementAt(i-5000);
       t.Apply(true,true);var frame=t.transform.parent.parent;
       eye=frame.TransformPoint(-1.322f,1.54f,-.612f);aim=frame.TransformPoint(.984f,1.071f,.65f);cam.fieldOfView=61;break;
      }
      if(i>=470&&i<486){
       var t=game.access.Where(a=>a.label.EndsWith(" shed")).ElementAt(i-470);
       t.Apply(true,true);var frame=t.transform.parent;eye=frame.TransformPoint(.63f,1.54f,.193f);aim=frame.TransformPoint(.98f,.975f,2.4f);break;
      }
      bool close=i>=550&&i<600;int j=close?(i-550)%25:i%100,lot=105+2*j;string number=lot+" ";
      var front=game.access.First(a=>a.kind==AccessPoint.Kind.Door&&a.label.StartsWith(number));
      var home=front.transform.parent.parent;bool river=front.label.Contains("River");
      var bed=game.access.Single(a=>a.kind==AccessPoint.Kind.Door&&a.label==front.label+" bedroom");
      int s=home.InverseTransformPoint(bed.Centre).x<0?-1:1;
      var lounge=game.access.Single(a=>a.kind==AccessPoint.Kind.Lamp&&a.label==front.label+" sitting room");
      var cook=game.access.Single(a=>a.kind==AccessPoint.Kind.Lamp&&a.label==front.label+" kitchen");
      float x=Mathf.Abs(home.InverseTransformPoint(lounge.fixture.transform.position).x)+1.926f;
      float mid=home.InverseTransformPoint(lounge.fixture.transform.position).z;
      float o=home.InverseTransformPoint(front.Centre).x;
      void View(Vector3 a,Vector3 b){eye=home.TransformPoint(a);aim=home.TransformPoint(b);}
      foreach(var a in game.access.Where(a=>a.label.StartsWith(number)))
      {
       if(a.kind==AccessPoint.Kind.Lamp)a.Apply((close||i>=600)&&!a.startsOn,true);
       if(a.kind==AccessPoint.Kind.Door)a.Apply(i>=600&&(a==bed||a.label.EndsWith("washroom")||(i>=900&&i<1000)),true);
      }
      if(i>=5400)View(V(-s*(x-1.34f),1.839f,river?3.237f:4.18f),V(-s*1.54f,1.259f,1.464f));
      else if(i>=5300)View(V(s*(x-.887f),1.843f,river?.575f:.85f),V(s*2.157f,1.197f,river?3.125f:3.907f));
      else if(i>=5200)View(V(-s*(x-1.276f),1.78f,mid*1.779f),V(-s*(x-1.97f),1.246f,-1.014f));
      else if(i>=5100)View(V(s*(x-1.378f),1.86f,mid*.228f),V(s*1.253f,1.364f,mid*1.34f));
      else if(close){
        if(i<575)View(V(s*1.68f,1.944f,-1.469f),V(s*3.074f,1.223f,-4.35f));
        else View(V(s*1.695f,1.966f,-.612f),V(s*4.481f,1.259f,-3.664f));
        cam.fieldOfView=i<575?49:64;
      }else if(i<600)View(V(o,2.03f,mid/.517f-2.33f),V(o,1.54f,mid/.517f));
      else if(i<700)View(V(-s*.49f,1.97f,-.39f),V(s*(x-1.1f),1.36f,mid-.2f));
      else if(i<800)View(V(s*.34f,2.03f,-.53f),V(-s*(x-1.06f),1.36f,mid-.26f));
      else if(i<900)View(V(s*1.58f,1.98f,.55f),V(s*(x-.98f),1.04f,river?2.41f:2.68f));
      else View(V(-s*1.67f,1.99f,.558f),V(-s*(x-1.12f),1.08f,river?2.47f:2.78f));
      break;
    }
    cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
 }

  static void Test(AlderGame g,Vector3 feet,float yaw,int steps=18)
  {
   var p=g.Local;p.Place(feet,yaw);
   for(int i=0;i<steps;i++)p.Drive(Vector2.zero,false,false,1f/60);
   g.Follow(p);
  }
  static string Click(AlderGame g,Vector3 point,out string hit)
  {
   g.transform.LookAt(point);Physics.SyncTransforms();
   hit=Physics.Raycast(g.transform.position,g.transform.forward,out var target,2.55f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)?target.transform.name:"out of reach";
   return g.Inspect(true);
  }
  static void Check(AlderGame g,string name)
  {
   var p=g.Local;g.enabled=false;var report=new List<string>();
   Application.runInBackground=true;
   int open=0,locked=0,returning=0,switches=0,riding=0,secure=0;
   try{
    foreach(var t in g.access) t.Apply(false,true);
    Physics.SyncTransforms();
    foreach(var t in g.access)
    {
     if(t.index<0||t.index>=g.access.Length||g.access[t.index]!=t)throw new Exception("Bad index "+t.name);
     if(t.kind==AccessPoint.Kind.Door)
     {
      var f=t.transform.forward;var baseP=t.Centre-Vector3.up*1.08f;
      float r=t.label.Contains("bedroom")||t.label.Contains("washroom")?.78f:1.22f;
      Test(g,baseP-f*r+Vector3.up*.08f,t.transform.eulerAngles.y,34);
      var before=p.transform.position;
      var prompt=Click(g,t.Centre,out var hit);
      bool clicked=!string.IsNullOrEmpty(prompt)&&prompt.Contains(t.label)&&t.Changed!=t.locked;
      t.Apply(t.Changed,true);Physics.SyncTransforms();
      float yaw=p.Yaw;
      for(int j=0;j<84&&Vector3.Dot(p.transform.position-baseP,f)<.63f;j++)p.Drive(Vector2.up,false,false,1f/60);
      float dist=Vector3.Dot(p.transform.position-baseP,f);
      var inside=p.transform.position;
      bool passed=clicked&&(t.locked?dist<-.14f:dist>.39f);
      if(passed&&!t.locked){
       open++;
       p.SetAim(yaw+180,0);
       for(int j=0;j<64&&Vector3.Dot(p.transform.position-baseP,f)>-.63f;j++)p.Drive(Vector2.up,false,false,1f/60);
       if(Vector3.Dot(p.transform.position-baseP,f)<-.39f)returning++;else passed=false;
      }
      if(passed&&t.locked)locked++;
      report.Add((passed?"ok":"FAIL")+" door "+t.index+" "+t.label+" lock="+t.locked+" hit="+hit+" clicked="+clicked+
       " aim="+Pos(baseP)+" yaw="+yaw+" from="+Pos(before)+" to="+Pos(inside)+" past="+dist.ToString("F3")+" out="+Pos(p.transform.position));
      t.Apply(false,true);Physics.SyncTransforms();
     }
     else if(t.kind==AccessPoint.Kind.Lamp)
     {
      var origin=t.transform.position;
      bool pass=false;string info="";
      foreach(float r in new[]{.74f,.41f,1.15f}){
       var test=origin-t.transform.forward*r;
       var start=test-Vector3.up*1.02f;
       Test(g,start,t.transform.eulerAngles.y,30);
       var prev=t.fixture.enabled;
       string desc=Click(g,origin,out var hit);
       info=hit+" "+desc+" at "+Pos(start);
       if(t.fixture.enabled!=prev){Click(g,origin,out hit);pass=t.fixture.enabled==prev;break;}
      }
      if(pass)switches++;
      report.Add((pass?"ok":"FAIL")+" switch "+t.index+" "+t.label+" "+info+" pos="+Pos(origin));
      t.Apply(false,true);
     }
     else foreach(int side in new[]{-1,1}){
      Test(g,t.transform.TransformPoint(side*1.69f,.21f,.285f),t.transform.eulerAngles.y-90*side,30);
      var before=p.transform.position;
      var prompt=Click(g,t.transform.TransformPoint(.745f*side,.775f,.235f),out var hit);
      bool pass=prompt!=null&&prompt.Contains(t.label);
      if(t.locked){pass&=!p.Seated;if(pass)secure++;}
      else{
       pass&=p.Car==t&&p.Side==side&&!p.motor.enabled;
       var at=p.transform.position;p.Drive(Vector2.up,true,true,1f/20);
       pass&=(p.transform.position-at).sqrMagnitude<.0001f;
       if(p.Seated)g.Inspect(true);
       for(int j=0;j<24;j++)p.Drive(Vector2.zero,false,false,1f/60);
       pass&=!p.Seated&&p.Grounded&&p.motor.enabled;
       if(pass)riding++;
      }
      report.Add((pass?"ok":"FAIL")+" car "+t.index+" "+t.label+" side="+side+" clicked="+prompt+" "+hit+" from "+Pos(before)+" returned "+Pos(p.transform.position));
     }
    }
    string summary="Entry results opened "+open+" returned "+returning+" locked "+locked+" switched "+switches+" occupied and left "+riding+" denied "+secure+" failed "+report.Count(x=>x.StartsWith("FAIL"));
    Status(summary); report.Add(summary);
   }finally{
    File.WriteAllLines(path+name+"-entries.txt",report);
    if(p.Seated)g.Inspect(true);
    g.Rescue();g.enabled=true;g.Follow(p);Physics.SyncTransforms();
   }
  }

  static void Routes(AlderGame game,string label)
  {
   var walk=game.Local;game.enabled=false;
   var lines=new List<string>();
   foreach(var t in game.access.Where(a=>a.kind==AccessPoint.Kind.Door&&!a.locked&&!a.label.Contains("shed")&&!a.label.Contains("bedroom")&&!a.label.Contains("washroom")))
   {
    var f=t.transform.forward;
    var feet=t.Centre-Vector3.up*1.08f;
    if(!t.label.Contains("Road")&&!t.label.Contains("Avenue"))continue;
    Test(game,feet-f*2.78f+Vector3.up*.16f,t.transform.eulerAngles.y,44);
    var from=walk.transform.position;
    for(int j=0;j<100&&Vector3.Dot(walk.transform.position-feet,f)<-1.05f;j++)walk.Drive(Vector2.up,false,false,1/60f);
    game.Follow(walk);
    var hitClick=Click(game,t.Centre,out var box);
    t.Apply(t.Changed,true);Physics.SyncTransforms();
    for(int j=0;j<115&&Vector3.Dot(walk.transform.position-feet,f)<.68f;j++)walk.Drive(Vector2.up,false,false,1/60f);
    bool ok=Vector3.Dot(walk.transform.position-feet,f)>.53f;
    lines.Add((ok?"ok":"FAIL")+" "+t.index+" "+t.label+" yaw "+t.transform.eulerAngles.y+" click "+hitClick+" hit "+box+" from "+Pos(from)+" to "+Pos(walk.transform.position));
    t.Apply(false,true);Physics.SyncTransforms();
   }
   game.Rescue();game.enabled=true;File.WriteAllLines(path+label+"-porches.txt",lines);
   Status("Garden approaches "+lines.Count+", failed "+lines.Count(s=>s.StartsWith("FAIL")));
  }
 }
}
