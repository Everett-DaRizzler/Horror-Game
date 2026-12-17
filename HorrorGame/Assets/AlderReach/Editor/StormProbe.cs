using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using static Alder.Builder;
using static Alder.Landscape;
using static UnityEngine.Mathf;
namespace Alder{
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class StormProbe{
 static AlderGame g=>Object.FindAnyObjectByType<AlderGame>();
 static ReachPlayer me=>g.Local;
 static string Dir="Library/Storm/";
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 static Way[] Data(){Prepare();return Ways.ToArray();}
 public static void Run(string cmd){
 var a=cmd.Split(' ');Physics.SyncTransforms();
 if(a[1]=="Roads"){Sample(a[2]);return;}
 if(a[1]=="Travel"){Travel(a[2]);return;}
 if(a[1]=="Sites"){Sites(a[2]);return;}
 if(a[1]=="Host"){Status("Host "+g.Connect(true,"127.0.0.1",true));return;}
 if(a[1]=="Land"){StormRange.Inspect(a[2]);return;}
 if(a[1]=="Air"){StormRange.Weather(a[2]);return;}
 if(a[1]=="Film"){StormFilm.Run(a);return;}
 if(a[1]=="Exercise"){PlayerTest.Exercise(g);return;}
 if(a[1]=="Pair"){PlayerTest.Pair(g);return;}
 if(a[1]=="Extended"){Wade(true);return;}
 if(a[1]=="Wade"){Wade();return;}
 if(a[1]=="Water"){Water(a.Length>2?a[2]:"Begin");return;}
 if(a[1]=="Info"){
  Status("Walker "+me.transform.position+" feet grounded "+me.Grounded+" session="+g.Session+" clips "+me.foley.clips.Length+" lamp "+me.beam.enabled+" storm "+g.GetComponent<AlderWeather>().storm);
  var rain=Object.FindObjectsByType<ParticleSystem>().Where(x=>x.name.Contains("Rain"));foreach(var ps in rain)Status(ps.name+" "+ps.particleCount);
  return;}
 throw new Exception(cmd);
 }
 static void Sample(string title){
 var lines=new List<string>();int all=0,bad=0,over=0;
 foreach(var way in Data()){
 var p=way.points;float total=0;int missed=0,other=0,tests=0;string message="";
 for(int i=1;i<p.Count;i++){
 var d=p[i]-p[i-1];float len=d.magnitude;total+=len;int n=CeilToInt(len/.87f);var right=Vector3.Cross(Vector3.up,d).normalized;
 for(int j=0;j<n;j++)foreach(float r in new[]{0,.71f,-.71f}){
 var at=p[i-1]+d*(j/(float)n)+way.width*r*right;tests++;
 var hits=Physics.RaycastAll(at+Vector3.up*2.21f,Vector3.down,3.35f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
 var road=hits.Where(h=>h.collider.name.EndsWith("wearing course")).OrderByDescending(h=>h.point.y).FirstOrDefault();
 var hit=hits.OrderByDescending(h=>h.point.y).FirstOrDefault();
 if(!road.collider||Abs(road.point.y-at.y)>.157f){
  if(missed++<5)message+="   missed "+at.ToString("F2")+" / "+r+" "+hit.collider?.name+"\n";
 }else if(hit.point.y-road.point.y>.091f){
  if(other++<6)message+="   occlusion "+at.ToString("F2")+" / "+r+" "+hit.collider.name+" "+(hit.point.y-road.point.y).ToString("F2")+"\n";
 }
 }}
 lines.Add(way.name+" length="+total.ToString("F0")+" checked="+tests+" missed="+missed+" occluded="+other+"\n"+message);
 all+=tests;bad+=missed;over+=other;
 }
 File.WriteAllLines(Dir+title+"-routes.txt",lines);Status(title+" rays "+all+" missed "+bad+" covered "+over);
 }
 static void Travel(string title){
 if(!Application.isPlaying)throw new Exception("Play first");
 var actor=me;actor.gameObject.SetActive(true);g.enabled=false;actor.SetExterior(true);Physics.SyncTransforms();
 var list=new List<string>();int stuck=0,steps=0;float distance=0;
 foreach(var way in Data()){
 var p=way.points;float len=0;int stalled=0,done=0;
 string detail="";int idle=0;
 actor.Place(p[0]+Vector3.up*.12f,0);
 for(int i=0;i<25;i++)actor.Drive(Vector2.zero,false,false,.035f);
 for(int j=1;j<p.Count;j++){
  var dest=p[j];
  len+=(p[j]-p[j-1]).magnitude;
  for(int i=0;i<6500;i++){
    var initial=actor.transform.position;var d=dest-initial;
    d.y=0;if(d.magnitude<.205f)break;
    actor.SetAim(Atan2(d.x,d.z)*Rad2Deg,0);
    actor.Drive(Vector2.up,false,false,1f/27);steps++;
    var change=actor.transform.position-initial;
    if(Vector3.Dot(change,d.normalized)<.014f)idle++;else idle=0;
    if(idle>15||Abs(actor.transform.position.y-Lerp(p[j-1].y,p[j].y,1-Clamp01(d.magnitude/Max(.01f,(p[j]-p[j-1]).magnitude))))>1.1f){
      if(stalled++<9){
       var near=Physics.OverlapSphere(actor.transform.position+Vector3.up*.71f,.89f).Where(c=>!c.transform.IsChildOf(actor.transform)).Select(c=>c.name).Distinct();
       detail+="   "+initial.ToString("F2")+" -> "+dest.ToString("F2")+" near "+string.Join(", ",near.Take(4))+"\n";
      }
      idle=0;float offset=0;
      while(j<p.Count-1&&offset<2.15f){offset+=Vector3.Distance(p[j],p[j+1]);j++;}
      actor.Place(p[j]+Vector3.up*.12f,0);
      for(int k=0;k<20;k++)actor.Drive(Vector2.zero,false,false,.04f);
      break;
    }
    distance+=change.magnitude;
    done++;
  }
 }
 stuck+=stalled;
 list.Add(way.name+" length "+len.ToString("F0")+" steps "+done+" stalled "+stalled+"\n"+detail);
 }
 File.WriteAllLines(Dir+title+"-walk.txt",list);
 actor.SetExterior(false);g.Rescue();g.enabled=true;
 Status("Travel "+title+" total steps="+steps+" distance="+distance+" stalls="+stuck);
 }
 static void Sites(string title){
 var actor=me;actor.gameObject.SetActive(true);var cam=g.GetComponent<AlderSurvey>();g.enabled=false;
 var result=new List<string>();
 try{
 for(int i=0;i<cam.views.Length;i++){
    var view=cam.views[i];var dest=view.position;dest.y-=1.26f;
    actor.Place(dest,view.eulerAngles.y);
    for(int j=0;j<100;j++)actor.Drive(Vector2.zero,false,false,1f/60);
    Vector3 start=actor.transform.position;
    for(int j=0;j<34;j++)actor.Drive(Vector2.up,false,false,1f/60);
    var delta=actor.transform.position-start;delta.y=0;
    var probe=Physics.RaycastAll(start+Vector3.up*.31f,Vector3.down,.8f).Where(h=>!h.transform.IsChildOf(actor.transform)).OrderBy(h=>h.distance).FirstOrDefault();
    result.Add("Landmark "+(i+1)+" grounded="+actor.Grounded+" y="+start.y.ToString("F3")+" eye difference="+(start.y-view.position.y+1.692f).ToString("F2")+" walk="+delta.magnitude.ToString("F2")+" contact="+probe.transform?.name);
 }
 }finally{g.Rescue();g.enabled=true;}
 File.WriteAllLines(Dir+title+"-feet.txt",result);Status(string.Join("\n",result));
 }
 static void Wade(bool extra=false){
 var actor=me;actor.gameObject.SetActive(true);g.enabled=false;
 var reach=Object.FindObjectsByType<RiverFlow>().First(w=>w.name.StartsWith("Alder River"));
 var result=new List<string>();int dry=0;
 foreach(int x in extra?new[]{-1988,-1800,-1666,-1602,-1276,-969,-420,266,780,1035,1400,1578,1607,1743,1813,1991}:new[]{-85,-62,-37,-20,22,41,69,105}){
  for(int sign=-1;sign<=1;sign+=2) {
   var p=V(x,-6.35f,BanksBuilder.River(x));if(!reach.TryGetSurface(p,out p))throw new Exception("No water");
   actor.Place(p+Vector3.up*.76f,sign>0?0:180);
   for(int j=0;j<230;j++)actor.Drive(Vector2.zero,false,false,1f/60);
   var held=actor.transform.position;
   float depth=actor.WaterDepth,deep=depth,least=held.y;
   for(int j=0;j<85;j++)actor.body.Pose(Vector2.up*1.31f,actor.Grounded,0,0,0,.26f,false,1/60f,depth);
   float pose=actor.body.SwimWeight;
   for(int i=0;i<2100;i++){
    actor.Drive(Vector2.up,false,false,.023f);deep=Max(deep,actor.WaterDepth);least=Min(least,actor.transform.position.y);
    if(actor.Grounded&&actor.WaterDepth<=.04f&&actor.transform.position.y> -6.25f)break;
   }
   bool landed=actor.Grounded&&actor.WaterDepth<.04f&&actor.transform.position.y> -6.25f;
   bool returned=false;
   var straight=actor.transform.position;
   var blocked=string.Join(",",Physics.OverlapSphere(straight+.43f*Vector3.up,.92f).Where(c=>!c.transform.IsChildOf(actor.transform)).Select(c=>c.name).Distinct().Take(4));
   if(!landed){
      for(int j=0;j<960;j++){
         var stick=j<140?new Vector2(sign,.15f):j<480?new Vector2(.65f*sign,1):new Vector2(-sign,.78f);
         actor.Drive(stick,false,j==138||j==580,.024f);
         if(actor.Grounded&&actor.WaterDepth<.04f&&actor.transform.position.y> -6.25f){returned=true;break;}
      }
   }
   if(!landed&&!returned){
      var trapped=actor.transform.position;
      for(int j=0;j<1160;j++){
          // A pocket between rocks sometimes requires swimming back out into
          // the current, traversing the lee of the rock, then landing downstream.
          var stick=j<148?new Vector2(0,-1):j<360?new Vector2(sign,0):new Vector2(.11f*sign,1);
          actor.Drive(stick,false,false,.024f);
          if(actor.Grounded&&actor.WaterDepth<.04f&&actor.transform.position.y> -6.25f){returned=true;break;}
      }
      Status("Retreat from "+trapped+" to "+actor.transform.position+" landed="+returned);
   }
   if(landed||returned)dry++;
   result.Add("River "+x+" / "+sign+" drift "+(held.x-x).ToString("F2")+" depth "+depth.ToString("F3")+" swimWeight "+pose.ToString("F3")+" deepest "+deep.ToString("F2")+" low "+least.ToString("F2")+" landed "+landed+" end "+actor.transform.position+(!landed?" angled exit "+returned+" stuck "+straight+" near "+blocked:""));
  }
 }
 File.WriteAllLines(Dir+(extra?"extra-wade.txt":"wade.txt"),result);Status("Swim landings "+dry+"/"+result.Count);
 g.Rescue();g.enabled=true;
 }
 static Vector3 splash;
 static GameObject sphere;
 static void Water(string state){
 var water=Object.FindObjectsByType<RiverFlow>().First(r=>r.name.StartsWith("Alder River"));
 if(state=="Begin"){
  me.gameObject.SetActive(true);g.enabled=false;me.SetExterior(false);
  if(!water.TryGetSurface(V(-26,-6.44f,208),out splash))throw new Exception("No river");
  me.Place(splash-Vector3.up*.35f,25,18);g.Follow(me);me.Equip(false,false);Application.runInBackground=true;
 }
 if(state=="Foot"){
  for(int j=0;j<7;j++)me.Drive(Vector2.up,false,false,.037f);
  g.Follow(me);
 }
 if(state=="Body"){
   if(sphere)Object.Destroy(sphere);
   sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);
   sphere.transform.position=splash+V(1,.27f,1.75f);sphere.transform.localScale=Vector3.one*.61f;
   var rb=sphere.AddComponent<Rigidbody>();rb.useGravity=false;rb.linearVelocity=V(1.7f,-.14f,.1f);
 }
 if(state=="End"){
   if(sphere)Object.Destroy(sphere);
   g.Rescue();g.enabled=true;
 }
 object Count(string name)=>typeof(RiverFlow).GetProperty(name)?.GetValue(water);
 Status("Water "+state+" foot="+Count("FootContacts")+" bodies="+Count("BodyContacts")+" drops="+water.ActiveSpray+" rings="+water.ActiveRings+" spot="+me.transform.position);
 }
}
}