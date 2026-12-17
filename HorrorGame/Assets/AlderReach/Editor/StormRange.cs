using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using static Alder.Builder;
using static Alder.Landscape;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Alder {
 public static class StormRange {
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 public static float Land(float x,float z){
    var hits=Physics.RaycastAll(V(x,1250,z),Vector3.down,1800,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
    float h=-999;
    foreach(var hit in hits){
       string name=hit.collider.name;
       if(name.Contains("Graded ravine")||name.Contains("River erratic")||name.Contains("River stones")||name.Contains("Creek stone")||name.Contains("Landing stone")||name.Contains("boulder")||name.Contains("Rock choke")||name.StartsWith("Watershed")||name.StartsWith("Flood terrace")||name.Contains("wearing course")||name.Contains("Fern Creek / sawn deck")||name.Contains("Creek")&&name.Contains("terrace"))h=Max(h,hit.point.y);
    }
    return h;
 }
 public static void Frame(Camera cam,int n){
    Vector3 p=default,aim=default;float pitch=13,heading=0;int key=n-200;
    if(key>=100){int a=key-100;int side=a/8;float along=-1750+(a%8)*494;var spin=Quaternion.Euler(0,90*side,0);p=spin*V(along,0,1985);p.y=Land(p.x,p.z)+1.71f;cam.transform.SetPositionAndRotation(p,Quaternion.Euler(-5,side*90-9+(a%3)*9,0));cam.fieldOfView=65;return;}
    if(key<20){
        var id=key%10;p=World(id,V(key<10?-36:31,0,key<10?-21:39));aim=origins[id]+V(0,1.15f,0);
    }else if(key<50){
        float x=new float[]{-1930,-1675,-1594,-1424,-1050,-765,-431,-285,-165,136,316,582,984,1540,1698}[(key-20)%15];
        int side=key<35?-1:1;
        p=V(x,0,BanksBuilder.River(x)+side*(BanksBuilder.Edge(x,side)+2.4f));aim=V(x+17,-6.53f,BanksBuilder.River(x+17));
    }else if(key<70){
        int j=key-50;int q=j/5;
        float radius=j%5==0?2004:Max(680,(j%5)*408);
        p=Quaternion.Euler(0,90*q,0)*V(-371+154*(j%5),0,radius);
        aim=p+Quaternion.Euler(0,90*q+14,0)*V(0,0,35);
    }else if(key<79){
        int j=key-70;
        p=World(4,V(-6+j%3*6,0,6+j/3*10));aim=World(4,V(-4,0,-3));
    }else if(key<90){
        int j=key-79;float t=j*2.125f;
        p=V(Sin(t)*(114+j*62),0,Cos(t)*(98+j*76));aim=p+V(18*Cos(1.6f*t),0,18*Sin(1.6f*t));
    }else{
        int j=key-90;
        p=V(j%2==0?9.6f:-9.7f,0,-127+j*31);
        aim=p+V(2.5f,0,14);
    }
    p.y=Land(p.x,p.z)+1.69f;
    foreach(var river in Object.FindObjectsByType<RiverFlow>())if(river.TryGetSurface(p,out var surface)&&p.y<surface.y+.45f)p.y=surface.y+.45f;
    if(key>=50&&key<70&&key%5==0){aim.y=p.y+1.2f;}
    if(aim.y==0)aim.y=Land(aim.x,aim.z)+.45f;
    pitch=Clamp(-Atan2(aim.y-p.y,new Vector2(aim.x-p.x,aim.z-p.z).magnitude)*Rad2Deg,-22,39);
    heading=Atan2(aim.x-p.x,aim.z-p.z)*Rad2Deg;
    cam.transform.SetPositionAndRotation(p,Quaternion.Euler(pitch,heading,0));cam.fieldOfView=63;
 }
 public static void Inspect(string tag){
    Physics.SyncTransforms();var lines=new List<string>();int tests=0,miss=0;float min=9999,max=-9999;
    for(int i=-128;i<128;i++)for(int k=-128;k<128;k++){
       float x=16*i+2.363f,z=16*k+6.581f;
       float y=Land(x,z);tests++;
       if(y< -700){if(miss<15)lines.Add("Miss "+x+","+z);miss++;}else{min=Min(y,min);max=Max(y,max);}
    }
    var flow=Object.FindObjectsByType<RiverFlow>().First(f=>f.name.StartsWith("Alder River"));
    foreach(int x in new[]{-2045,-2020,-1980,-1780,-1602,-1599,-1550,-800,0,800,1550,1599,1602,1780,1980,2020,2045}){
       float z=BanksBuilder.River(x);
       lines.Add("Channel "+x+" bed="+Land(x,z)+" flow="+flow.TryGetSurface(V(x,-6.5f,z),out var p)+" "+p);
    }
    int misses=0,wet=0;
    for(int x=-2047;x<=2047;x+=2)for(int offset=-1;offset<=1;offset++){
        float z=BanksBuilder.River(x)+offset*16;
        if(!flow.TryGetSurface(V(x,-6.41f,z),out var water)||!flow.TryCurrent(water-Vector3.up*.48f,out var immersion,out var current)||float.IsNaN(water.y)||current.magnitude<.1f)misses++;else wet++;
    }
    Status("Flow samples="+(misses+wet)+" dry="+misses);
    lines.Add("Flow samples="+(misses+wet)+" dry="+misses);
    string line="Terrain "+tests+" sampled gaps="+miss+" elevations "+min+" to "+max;
    lines.Add(line);File.WriteAllLines("Library/Storm/"+tag+"-land.txt",lines);Status(line);
 }
 public static void Weather(string s){
   var weather=Object.FindAnyObjectByType<AlderWeather>();var volume=weather.sky;
   if(s=="Base")volume.profile=null;
   else if(int.TryParse(s,out int k)&&volume.profile.TryGet<Fog>(out var fog)){
      fog.colorMode.Override(FogColorMode.ConstantColor);
      fog.color.Override(new Color(k*.435f,k*.662f,k));
   }
   if(volume.sharedProfile.TryGet<Fog>(out var saved)){
      var active=VolumeManager.instance.stack.GetComponent<Fog>();
      var sky=VolumeManager.instance.stack.GetComponent<HDRISky>();
      Status("Fog "+saved.meanFreePath.value+" saved, "+active.meanFreePath.value+" active, "+active.colorMode.value+" "+active.color.value+" sky "+sky.hdriSky.value+" v "+sky.desiredLuxValue.value+" sun "+weather.sun.intensity);
   }
 }
 }
}