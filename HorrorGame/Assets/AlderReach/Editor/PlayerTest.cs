using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.IO;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using static Alder.Builder;
namespace Alder
{
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
static class PlayerTest
{
    static void Check(bool pass,string what){Status((pass?"PASS ":"FAIL ")+what);}
    public static void Exercise(AlderGame game)
    {
        Application.runInBackground=true;
        var p=game.Local;
        game.enabled=false;
        try{
            float dt=1f/60;Vector3 spawn=game.arrival;
            p.Place(spawn,10.8f);
            for(int i=0;i<20;i++)p.Drive(Vector2.zero,false,false,dt);
            Check(p.Grounded,"spawn grounded "+p.transform.position);
            Vector3 start=p.transform.position;
            for(int i=0;i<60;i++)p.Drive(Vector2.up,false,false,dt);
            float dist=(p.transform.position-start).magnitude;
            Check(dist>1.95f&&dist<2.26f,"one second walking "+dist);
            float y=p.transform.position.y,high=y;
            for(int i=0;i<75;i++){p.Drive(Vector2.zero,false,i==0,dt);high=Mathf.Max(p.transform.position.y,high);}
            Check(high-y>.54f&&p.Grounded,"jump height "+(high-y)+" landed "+p.Grounded);
            p.Place(new Vector3(0,.14f,-6),0);
            float max=0,lowest=100;
            for(int i=0;i<1280;i++){p.Drive(Vector2.up,true,false,dt);max=Mathf.Max(max,p.Speed);if(i>200)lowest=Mathf.Min(lowest,p.Speed);}
            Check(max>5.77f&&lowest>5.69f,"21 s Shift peak="+max+" lowest after first 3s="+lowest+" finish="+p.transform.position);
            for(int i=0;i<35;i++)p.Drive(Vector2.zero,false,false,dt);
            Check(p.Speed<.01f,"slow to stop "+p.Speed);
            game.ShowMap(true);Check(game.MapVisible&&game.chart,"map opens "+game.chart.width+"x"+game.chart.height);
            game.ShowMap(false);Check(!game.MapVisible,"map folds");
            p.Equip(false,true);Check(!p.Lamp&&p.Speaking,"transmit state and light off");
            p.Equip(true,false);Check(p.Lamp&&!p.Speaking,"return radio and light on");
            var bc=game.marketDoor.GetComponent<BoxCollider>();
            var point=bc.transform.TransformPoint(bc.center);
            Vector3 from=point-bc.transform.right*1.32f;
            p.Place(new Vector3(from.x,.21f,from.z),0);game.Follow(p);
            game.transform.LookAt(point);Physics.SyncTransforms();bool open=game.DoorOpen;
            var prompt=game.Inspect(true);Check(game.DoorOpen!=open,"market raycast "+prompt+" from "+game.transform.position+" to "+point);
            game.SetDoor(true);
            game.Survey(true);Check(game.Surveying&&!p.gameObject.activeSelf,"survey handoff");
            game.Survey(false);Check(!game.Surveying&&p.gameObject.activeSelf,"first person restored");
        }finally{game.enabled=true;game.Rescue();game.Follow(p);}
    }
    static AlderGame host,guest;
    static int step,sent;
    static double start,stamp,sendTime;
    static float[] signal=new float[320];
    static ReachPlayer hostView,guestView;
    public static void Pair(AlderGame game)
    {
        host=game;
        Application.runInBackground=true;
        if(!host.Connect(true,"127.0.0.1",true))throw new Exception("Host declined");
        host.enabled=false;
        // Separate client, separate manager, explicit localhost Unity Transport connection.
        var go=Object.Instantiate(host.gameObject);go.name="QA client";go.tag="Untagged";
        guest=go.GetComponent<AlderGame>();
        go.GetComponent<Camera>().enabled=false;go.GetComponent<AudioListener>().enabled=false;
        go.GetComponent<AlderRain>().enabled=false;guest.enabled=false;
        if(!guest.Connect(false,"127.0.0.1"))throw new Exception("Client declined");
        Status("Loopback started, host "+host.Session.GetHashCode()+" guest "+guest.Session.GetHashCode());
        start=stamp=EditorApplication.timeSinceStartup;step=sent=0;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
    }
    static void Tick()
    {
        if(!Application.isPlaying){EditorApplication.update-=Tick;return;}
        double t=EditorApplication.timeSinceStartup,age=t-stamp;
        if(t-start>36){Status("FAIL session timeout "+step+" count="+host.Session.ConnectedClientsIds.Count+" client="+guest.Session.IsConnectedClient);EditorApplication.update-=Tick;return;}
        try{
            if(step==0){
                var players=Object.FindObjectsByType<ReachPlayer>().Where(q=>q.IsSpawned).ToArray();
                if(!host.Local||!guest.Local||players.Length!=4)return;
                hostView=players.Single(q=>q.NetworkManager==host.Session&&!q.IsOwner);
                guestView=players.Single(q=>q.NetworkManager==guest.Session&&!q.IsOwner);
                Check(host.Session.ConnectedClientsIds.Count==2&&guest.Session.ConnectedClientsIds.Count==2,"two peers host "+host.Local.OwnerClientId+" guest "+guest.Local.OwnerClientId+" 4 instantiated copies");
                Check(host.Local.motor.enabled&&guest.Local.motor.enabled&&!hostView.motor.enabled&&!guestView.motor.enabled,"owner-only controllers");
                Check(hostView.hideInside.All(r=>r.shadowCastingMode==ShadowCastingMode.On)&&guest.Local.hideInside.All(r=>r.shadowCastingMode==ShadowCastingMode.ShadowsOnly),"exterior head visible only to partner");
                foreach(var copy in players.Where(q=>q.NetworkManager==guest.Session)){
                    foreach(var r in copy.GetComponentsInChildren<Renderer>())r.forceRenderingOff=true;
                    copy.beam.gameObject.SetActive(false);
                }
                host.Local.Place(new Vector3(-5.2f,.165f,-3.2f),16,10);
                guest.Local.Place(new Vector3(-4.5f,.165f,-.92f),193);
                host.Local.Equip(true,false);guest.Local.Equip(false,true);
                host.GetComponent<AlderWeather>().Apply(1);
                for(int i=0;i<320;i++)signal[i]=.007f*Mathf.Sin(2*Mathf.PI*400*i/16000);
                stamp=sendTime=t;step=1;return;
            }
            if(step==1){
                if(sent<25&&t>=sendTime){host.Local.voice.SendSamples(signal);guest.Local.voice.SendSamples(signal);sent++;sendTime=t+.02;}
                if(age<2.2||sent<25)return;
                Check((hostView.transform.position-guest.Local.transform.position).magnitude<.07f&&(guestView.transform.position-host.Local.transform.position).magnitude<.07f,"bidirectional position sync "+hostView.transform.position+" and "+guestView.transform.position);
                Check(!hostView.Lamp&&hostView.Draw>.97f&&guestView.Lamp&&guestView.Draw<.02f,"partner lamp and radio states "+hostView.Lamp+" "+hostView.Draw+" / "+guestView.Lamp+" "+guestView.Draw);
                Check(hostView.voice.ReceivedPackets>0&&guestView.voice.ReceivedPackets>0,"radio packets received "+hostView.voice.ReceivedPackets+" and "+guestView.voice.ReceivedPackets+" playback samples "+hostView.voice.PlayedSamples+" / "+guestView.voice.PlayedSamples);
                Check(!guest.Local.voice.Capturing&&!host.Local.voice.Capturing,"no microphone opened");
                Capture("Coop",host.GetComponent<Camera>());
                guest.Local.Place(new Vector3(9.3f,.19f,8.03f),90);
                guest.Local.Equip(true,false);host.Local.Equip(false,true);step=2;stamp=t;return;
            }
            if(step==2&&age>.85){
                guest.Local.OperateDoor();step=3;stamp=t;return;
            }
            if(step==3&&age>1.2){
                Check(!host.DoorOpen&&!guest.DoorOpen,"owner interaction accepted on server and propagated to guest");
                Check(hostView.Lamp&&hostView.Draw<.03f&&!guestView.Lamp&&guestView.Draw>.98f,"equipment state reversal");
                Check((hostView.transform.position-guest.Local.transform.position).magnitude<.05f,"movement to shop replicated");
                guest.Local.OperateDoor();step=4;stamp=t;return;
            }
            if(step==4&&age>.75){
                Check(host.DoorOpen&&guest.DoorOpen,"market door reopened on both peers");
                guest.Local.Place(new Vector3(-24,-6.23f,197.5f),14);
                for(int j=0;j<230;j++)guest.Local.Drive(Vector2.zero,false,false,1/60f);
                step=5;stamp=t;return;
            }
            if(step==5&&age>1.54){
                Check(guest.Local.WaterDepth>1.09f&&hostView.WaterDepth>1.09f&&Mathf.Abs(guest.Local.WaterDepth-hostView.WaterDepth)<.047f,"swim depth replicated "+guest.Local.WaterDepth+" -> "+hostView.WaterDepth);
                Check(hostView.body.SwimWeight>.9f&&guest.Local.body.SwimWeight>.9f,"remote swim stroke "+hostView.body.SwimWeight+" guest "+guest.Local.body.SwimWeight);
                guest.Local.Place(new Vector3(-4.5f,.165f,-.92f),193);
                for(int j=0;j<45;j++)guest.Local.Drive(Vector2.zero,false,false,1/60f);
                step=6;stamp=t;return;
            }
            if(step==6&&age>1.48){
                Check(hostView.WaterDepth<.01f&&hostView.body.SwimWeight<.03f&&guest.Local.Grounded,"partner returns to walking "+hostView.body.SwimWeight);
                var front=host.access.First(a=>a.label=="153 River Road");
                guest.Local.Place(front.Centre-front.transform.forward*1.28f-Vector3.up*1.08f,front.transform.eulerAngles.y);
                step=7;stamp=t;return;
            }
            var entry=host.access.First(a=>a.label=="153 River Road");
            var lamp=host.access.First(a=>a.label=="153 River Road sitting room");
            var wagon=host.access.First(a=>a.kind==AccessPoint.Kind.Car);
            if(step==7&&age>.6){
                guest.Local.Use(entry);step=8;stamp=t;return;
            }
            if(step==8&&age>1.1){
                Check(host.Local.IsChanged(entry.index)&&guestView.IsChanged(entry.index)&&entry.On &&
                    Quaternion.Angle(Quaternion.identity,entry.transform.localRotation)>88,"house opened by guest, server and guest agree on hinge");
                guest.Local.Place(lamp.transform.position-lamp.transform.forward*.78f-Vector3.up*1.14f,lamp.transform.eulerAngles.y);
                step=9;stamp=t;return;
            }
            if(step==9&&age>.55){
                guest.Local.Use(lamp);
                step=10;stamp=t;return;
            }
            if(step==10&&age>.75){
                Check(host.Local.IsChanged(lamp.index)&&guestView.IsChanged(lamp.index)&&lamp.fixture.enabled!=lamp.startsOn,"light switch and shared bulb state");
                host.Local.Use(lamp);
                guest.Local.Place(wagon.transform.TransformPoint(-1.65f,.1f,.2f),90);
                step=11;stamp=t;return;
            }
            if(step==11&&age>.6){
                Check(host.Local.IsChanged(lamp.index)&&guestView.IsChanged(lamp.index),"out of range lamp request rejected");
                guest.Local.Use(wagon,-1);step=12;stamp=t;return;
            }
            if(step==12&&age>.85){
                Check(guest.Local.Seated&&hostView.Seated&&!guest.Local.motor.enabled&&
                     Vector3.Distance(hostView.transform.position,wagon.Seat(-1))<.025f,"passenger replication of driver");
                host.Local.Place(wagon.transform.TransformPoint(-1.64f,.1f,.193f),90);
                host.Local.Use(wagon,-1);step=13;stamp=t;return;
            }
            if(step==13&&age>.57){
                Check(!host.Local.Seated&&guest.Local.Car==wagon,"duplicate seat rejected");
                host.Local.Place(wagon.transform.TransformPoint(1.644f,.1f,.216f),270);
                host.Local.Use(wagon,1);step=14;stamp=t;return;
            }
            if(step==14&&age>.89){
                Check(host.Local.Car==wagon&&guestView.Car==wagon&&hostView.Side==-1&&guestView.Side==1,"driver and passenger seated concurrently");
                guest.Local.Use(wagon,-1);step=15;stamp=t;return;
            }
            if(step==15&&age>.72){
                Check(!hostView.Seated&&!guest.Local.Seated&&guest.Local.motor.enabled&&host.Local.Seated,"independent guest dismount");
                host.Local.Use(wagon,1);step=16;stamp=t;return;
            }
            if(step==16&&age>.78){
                Check(!host.Local.Seated&&!guestView.Seated&&host.Local.motor.enabled,"host exit restored walking");
                Status("Pair done");EditorApplication.update-=Tick;guest.Session.Shutdown();return;
            }
        }catch(Exception e){Status("FAIL network test "+e);EditorApplication.update-=Tick;}
    }
    static void Capture(string name,Camera cam)
    {
        var rt=RenderTexture.GetTemporary(1920,1080,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
        var prev=RenderTexture.active;
        try{
            for(int i=0;i<5;i++)RenderPipeline.SubmitRenderRequest(cam,new RenderPipeline.StandardRequest{destination=rt});
            RenderTexture.active=rt;var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();
            Directory.CreateDirectory("Library/PlayerViews");File.WriteAllBytes("Library/PlayerViews/"+name+".png",image.EncodeToPNG());
            Object.DestroyImmediate(image);
        }finally{RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);}
    }
}
}

