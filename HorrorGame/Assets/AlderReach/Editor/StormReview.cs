using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using System.Linq;
using System;
using System.IO;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using static Alder.Builder;
namespace Alder {
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class StormReview {
 static AlderGame g=>Object.FindAnyObjectByType<AlderGame>();
 static ReachPlayer me=>g.Local;
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 static int startFrame; static RenderTexture pending; static int frame;static double wait;static string dir;
 static string[] shots; static int which;
 public static void Frame(Camera cam,int i){
 Vector3 p=default,aim=default;float f=56;
 if((i>=420&&i<1000)||i>=5000){EntryTest.Frame(cam,i);return;} if(i>=200&&i<332){StormRange.Frame(cam,i);return;}
 if(i>=1000){
 if(Landscape.Ways==null)Landscape.Prepare();
 var way=Landscape.Ways[(i-1000)/100];var pts=way.points;
 float percent=(i%100)*.01f; int sample=Mathf.Clamp(Mathf.RoundToInt(percent*(pts.Count-1)),0,pts.Count-1);
 int ahead=Mathf.Clamp(sample+(percent>.92f?-6:6),0,pts.Count-1);
 p=pts[sample];aim=pts[ahead];p.y+=1.69f;aim.y+=.72f;
 cam.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));cam.fieldOfView=62;return;}
 if(i<=10){
 var v=g.GetComponent<AlderSurvey>().views[i-1];cam.transform.SetPositionAndRotation(v.position,v.rotation);cam.fieldOfView=v.localScale.x;return;}
  switch(i){
 case 401:p=World(6,V(-28,.8f,69));aim=World(6,V(-20,0,60));break;
 case 402:p=World(6,V(-12,.7f,76));aim=World(6,V(-20,0,63));break;
 case 403:p=World(8,V(-.4f,1.53f,0));aim=World(8,V(-14,-.45f,1));break;
 case 404:p=V(-9.22f,1.67f,498);aim=V(18,4,498);break;
 case 405:p=V(-71.7f,1.67f,589);aim=V(-98,6,589);break;
 case 406:p=V(-649,151.95f,-590);aim=V(-624,148,-558);break;
 case 407:p=V(-643,180.09f,731);aim=V(-628,175,700);break;
 case 408:p=World(8,V(-12,-1.24f,-6));aim=World(8,V(-3,-.86f,3));break;
 case 409:p=World(6,V(-29,-.2f,54));aim=World(6,V(-20,.09f,59));break;
 case 410:p=World(8,V(-2,1.72f,-9));aim=World(8,V(-12,-1.5f,2));break;
 case 411:p=World(6,V(31,1.46f,47));aim=World(6,V(15,.04f,53));break;
 case 412:p=World(6,V(-21,1.52f,72));aim=World(6,V(-5,.7f,35));break;
 case 131:case 132:case 133:case 134:case 135:case 136:case 137:case 138:{
 int x=(i%2==1?-1:1)*(i<133?1999:i<135?2015:i<137?1580:1640);
 int tx=x+(i%2==1?-1:1)*(i<133?26:17);
 p=V(x,-5.57f,BanksBuilder.River(x));aim=V(tx,i<135?-3f:-6.42f,BanksBuilder.River(tx));break;}
 case 139:p=V(-954.26f,-5.81f,146.3f);aim=V(-954,-6.5f,141);break;
 case 140:p=V(-954.26f,-5.81f,146.3f);aim=V(-950,-6.44f,151);break;
 case 141:p=V(-954,-3.24f,149);aim=V(-953,-6,145);break;
 case 142:p=V(-14.5f,1.73f,-63);aim=V(-5.5f,1.54f,-38);break;
 case 143:p=V(21.5f,1.74f,-84);aim=V(5.4f,1.54f,-120);break;
 case 144:p=V(-11.6f,1.66f,-113);aim=V(-23,1.54f,-155);break;
 case 145:p=V(4.92f,1.8f,-71.1f);aim=V(10,1.1f,-79);break;
 case 146:p=V(5.71f,1.74f,-86);aim=V(22,1.44f,-57);break;
 case 147:p=V(-4.81f,1.78f,-50);aim=V(-27,1.2f,-58);break;
 case 148:p=V(-38.66f,1.5f,-83.2f);aim=V(-17,1.2f,-55);break;
 case 149:p=V(2.24f,1.75f,-110);aim=V(18,1.4f,-152);break;
 case 150:p=V(-6.24f,1.75f,176);aim=V(.82f,1.6f,231);break;
 case 151:p=V(-5.81f,1.80f,262);aim=V(-6.1f,.7f,265);break;
 case 152:p=V(1.54f,1.79f,170.2f);aim=V(0,0,180);break;
 case 153:p=V(-7.61f,1.77f,291);aim=V(-8.9f,1.25f,274);break;
 case 154:p=V(2.51f,1.77f,278);aim=V(7.36f,1.25f,257);break;
 case 160:case 161:case 162:case 163:{float xx=i%2==0?-1:1,zz=i<162?-1:1;p=V(1925*xx,StormRange.Land(1925*xx,1925*zz)+1.69f,1925*zz);aim=p+V(25*xx,3,25*zz);break;}
 case 182:p=V(11.75f,1.68f,-158.50f);aim=V(26.25f,.64f,-158.5f);break;
 case 183:p=V(5.8f,1.69f,-146);aim=V(23.45f,1.08f,-163);break;
 case 184:p=V(21.8f,1.61f,-175.58f);aim=V(13.2f,1.1f,-135.55f);break;
 case 185:p=V(-7.21f,1.7f,-69);aim=V(-4.2f,.26f,-65);break;
 case 175:p=World(7,V(-8,-1.35f,27));aim=World(7,V(-1,-1,20.5f));break;
 case 176:p=World(7,V(11,.2f,30));aim=World(7,V(1,-.5f,18f));break;
 case 177:p=World(5,V(-14,1.85f,-7));aim=World(5,V(0,-.4f,1.5f));break;
 case 178:p=V(-8.34f,1.7f,-56.53f);aim=V(-11.42f,.67f,-56.89f);break;
 case 179:p=V(-8.59f,1.7f,-53.62f);aim=V(-11.11f,1.46f,-53.42f);break;
 case 180:p=V(-6.08f,1.7f,-55.28f);aim=V(-10.7f,-.07f,-54.46f);break;
 case 181:p=V(7.52f,1.83f,-91.5f);aim=V(9.8f,.1f,-91.68f);break;
 case 164:p=V(-6.24f,1.78f,-55.4f);aim=V(-11.43f,1.21f,-53.7f);break;
 case 165:p=V(-6,1.8f,-60.32f);aim=V(-10.8f,.75f,-57.5f);break;
 case 166:p=V(-6.51f,1.79f,-107);aim=V(-9,.62f,-112);break;
 case 167:p=V(5.1f,1.66f,-94.23f);aim=V(10,.82f,-89);break;
 case 168:p=V(-405,-4.5f,290);aim=V(-406,-6.73f,295);break;
 case 169:p=V(-410,-4.74f,293);aim=V(-403,-6.76f,293);break;
 case 155:p=V(-17.21f,1.72f,-108);aim=V(2.36f,1.1f,-81);break;
 case 111:p=V(11.6f,1.7f,7.1f);aim=V(16,1.25f,12);break;
 case 112:p=V(8.35f,1.6f,-2.5f);aim=V(14,1.4f,1.5f);break;
 case 113:p=V(25,1.6f,17);aim=V(21.63f,1.2f,22);break;
 case 114:p=World(3,V(2,1.65f,17.7f));aim=World(3,V(-1,1.65f,14));break;
 case 115:p=World(9,V(5,1.6f,-2));aim=World(9,V(2.65f,1.4f,-1.2f));break;
 case 116:p=World(6,V(26.5f,1.7f,5));aim=World(6,V(21.8f,1.7f,15));break;
 case 117:p=World(6,V(14.8f,1.7f,4));aim=World(6,V(10,1.2f,24));break;
 case 118:p=World(7,V(13.8f,1.65f,3.5f));aim=World(7,V(10,1.4f,8.1f));break;
 case 119:p=V(12,1.61f,19.42f);aim=V(14,1.46f,13);break;
 case 120:p=World(5,V(4.3f,1.68f,4));aim=World(5,V(0,1.6f,-3));break;
 case 121:p=V(35.67f,1.54f,57);aim=V(35.32f,1,65);break;
 case 122:p=V(35.67f,1.54f,11);aim=V(35.32f,1,17);break;
 case 123:p=V(-4.8f,1.61f,-107);aim=V(-5.7f,0,-117);break;
 case 124:p=V(-5.56f,1.61f,311);aim=V(-4.5f,.1f,303);break;
 case 125:p=V(3.4f,1.61f,-60);aim=V(5.5f,0,-64);break;
 case 126:p=V(-38.64f,-4.42f,194);aim=V(-30,-6.5f,220);break;
 case 127:p=V(42,-4.85f,196);aim=V(20,-6.01f,207);break;
 case 128:p=V(-18,-4.82f,245);aim=V(-28,-6.1f,239);break;
 case 129:p=World(5,V(1,2.1f,-4.7f));aim=World(5,V(2.5f,1.4f,3));break;
 case 130:p=World(8,V(4,1.62f,6));aim=World(8,V(-2,1.6f,-1));break;
 case 11:p=V(-.68f,1.43f,4.22f);aim=V(3.37f,.78f,9.27f);f=35;break;
 case 12:p=V(-.27f,1.31f,13.75f);aim=V(3.37f,.77f,9.55f);f=37;break;
 case 13:p=V(1.54f,1.38f,9.45f);aim=V(3.09f,.862f,10.21f);f=50;break;
 case 14:p=V(3.006f,1.222f,9.169f);aim=V(3.27f,.879f,10.29f);f=62;break;
 case 44:p=V(2.995f,1.244f,9.434f);aim=V(3.294f,.905f,10.296f);f=67;break;
 case 15:p=V(-18,-3.7f,184);aim=V(12,-5.3f,198);break;
 case 16:p=V(35,1.75f,169);aim=V(50,-5.6f,194);break;
 case 17:p=V(5.85f,1.64f,203);aim=V(20,-5.5f,217);break;
 case 18:p=V(-146,12,235);aim=V(-169,-5,200);break;
 case 19:p=V(2.5f,1.69f,300);aim=V(.4f,0,329);break;
 case 20:p=V(-1,1.68f,-106);aim=V(1,0,-134);break;
 case 21:p=V(-65,1.72f,-78);aim=V(-89,.32f,-81);break;
 case 22:p=V(30,1.7f,-51);aim=V(35,.86f,-25);break;
 case 23:p=V(-26,1.72f,-28);aim=V(-51,.84f,-38);break;
 case 24:p=V(-71,1.72f,11);aim=V(-73,1,34);break;
 case 25:p=V(74,1.64f,-277);aim=V(78,0,-298);break;
 case 26:p=V(15,2,425);aim=V(-18,1,428);break;
 case 27:p=V(-78,1.8f,627);aim=V(-76,.6f,654);break;
 case 28:p=V(76,1.8f,-430);aim=V(76,.4f,-460);break;
 case 29:p=V(-389,39.7f,-162);aim=V(-408,41,-184);break;
 case 30:p=V(-478,66.7f,588);aim=V(-489,68,580);break;
 case 31:p=V(319.8f,29.7f,642);aim=V(329,28,650);break;
 case 32:p=V(227,12.8f,-302);aim=V(254,13,-298);break;
 case 33:p=V(-2,1.77f,-12);aim=V(11,2,11);break;
 case 34:p=V(2,1.69f,130);aim=V(-3,2,169);break;
 case 35:p=V(-5,1.7f,41);aim=V(-25,2,53);break;
 case 45:p=V(-18,-4.76f,192);aim=V(-3,-6.2f,199);break;
 case 46:p=V(24,-4.82f,240);aim=V(44,-6.01f,251);break;
 case 47:p=V(39,-4.98f,194);aim=V(-15,-6.1f,217);break;
 case 48:p=V(142,-4.08f,232);aim=V(132,-6.1f,263);break;
 case 49:p=V(-100,-4.73f,230);aim=V(-112,-6.56f,201);break;
 case 50:p=V(46,9.71f,-522);aim=V(46,8.2f,-536);break;
 case 51:p=V(-43,10.58f,702);aim=V(-40,9f,722);break;
 case 52:p=V(832,99,-651);aim=V(834,98,-668);break;
 case 53:p=V(-7,1.7f,161);aim=V(2,3,185);break;
 case 54:p=V(4,1.7f,273);aim=V(-4,1,253);break;
 case 55:p=V(-182,12.72f,-117);aim=V(-188,11,-125);break;
 case 56:p=V(474,23,735);aim=V(464,9,706);break;
 case 57:p=V(-33.4f,1.78f,-57);aim=V(-47,1.08f,-47);break;
 case 58:p=V(46,1.67f,60.6f);aim=V(55,1.35f,76);break;
 case 59:p=V(62,1.67f,110);aim=V(51,1.01f,97);break;
 case 60:p=V(-3.4f,1.77f,-40);aim=V(-3.25f,.8f,-49);break;
 case 61:p=V(1,1.71f,-94);aim=V(7,1,-122);break;
 case 62:p=V(-4,1.7f,84);aim=V(-21,1,101);break;
 case 63:p=V(7.1f,1.7f,17);aim=V(10,1,10);break;
 case 64:p=World(4,V(-4,1.75f,10));aim=World(4,V(-5,-1.25f,16));break;
 case 65:p=World(8,V(-5,.67f,-1));aim=World(8,V(-3,-.9f,4));break;
 case 66:p=World(6,V(-6,1.72f,25));aim=World(6,V(2,1,9));break;
 case 67:p=World(7,V(2,1.8f,-7));aim=World(7,V(-3,1,5));break;
 case 68:p=World(5,V(-.48f,1.72f,-7));aim=World(5,V(-2,1.6f,-3));break;
 case 69:p=World(9,V(6,1.72f,6));aim=World(9,V(1,1,-2));break;
 case 70:p=V(12,1.7f,2);aim=V(12.9f,1,8);break;
 case 79:p=V(-6.49f,1.73f,-.2f);aim=V(7,1.5f,7);break;
 case 80:p=V(-3.18f,1.76f,7);aim=V(-1.92f,.57f,9);break;
 case 81:p=V(-3.71f,1.74f,2);aim=V(-7.17f,2,0);break;
 case 82:p=V(10.77f,1.73f,13.8f);aim=V(12,1.65f,20);break;
 case 83:p=V(2.34f,1.69f,25.54f);aim=V(11,2.29f,24.71f);break;
 case 84:p=V(-3.07f,1.8f,-55);aim=V(7,1.54f,-25);break;
 case 85:p=World(3,V(-5.74f,1.81f,-2.84f));aim=World(3,V(-5,1.47f,2));break;
 case 86:p=World(6,V(2,1.49f,5));aim=World(6,V(7,1.26f,12));break;
 case 87:p=World(6,V(-6,1.67f,6));aim=World(6,V(-13,1.47f,24));break;
 case 88:p=World(8,V(-2,1.66f,-7));aim=World(8,V(3,1.84f,-3));break;
 case 89:p=World(5,V(.74f,1.72f,-2.62f));aim=World(5,V(-4,1.57f,-1.65f));break;
 case 90:p=World(9,V(-1.44f,1.72f,-3.74f));aim=World(9,V(.23f,1.19f,-.69f));break;
 case 91:p=V(-46.9f,1.74f,-26.8f);aim=V(-46.9f,1.75f,-20);break;
 case 92:p=V(48,1.74f,80.60f);aim=V(54,1.1f,82.51f);break;
 case 93:p=V(-15,1.74f,24);aim=V(-23,1.3f,36);break;
 case 94:p=V(64,1.76f,-105);aim=V(51,1.3f,-88);break;
 case 95:p=V(-10,1.73f,96);aim=V(-16,2.1f,113);break;
 case 96:p=V(-71.74f,-5.39f,189.83f);aim=V(-72,-6.5f,183);break;
 case 97:p=V(-72.32f,-4.79f,245.29f);aim=V(-72,-6.1f,251);break;
 case 98:p=V(40.41f,-5.71f,187.55f);aim=V(40,-6.6f,182);break;
 case 99:p=V(47,9.75f,-530);aim=V(46,8.97f,-535);break;
 case 100:p=V(-41,10.68f,711);aim=V(-41,9.3f,716);break;
 case 71:p=V(-4.21f,1.82f,4.2f);aim=V(-4.46f,0,6.3f);break;
 case 72:p=V(4.01f,1.76f,-66);aim=V(4.35f,0,-63);break;
 case 73:p=V(-389.25f,39.77f,-162);aim=V(-389,37.85f,-164.24f);break;
 case 74:p=V(1.97f,1.68f,13);aim=V(4.65f,.1f,15.4f);break;
 case 75:p=V(72,1.68f,-57);aim=V(69,0,-56);break;
 case 76:p=V(8,1.72f,3.53f);aim=V(11,.5f,10);break;
 case 77:p=V(-6.32f,1.74f,3.86f);aim=V(-6.51f,.93f,-1);break;
 case 78:p=V(3.31f,1.66f,-1.49f);aim=V(11,2,14);break;
 case 36:p=V(-2,1.7f,34);aim=V(15,2,16);break;
 default:int k=(i-37)%7+3;p=World(k,V(10,2,-17));aim=World(k,V(0,2,6));break;
 }
 cam.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));cam.fieldOfView=f;
 }
 public static void Command(string cmd){
 var scene=SceneManager.GetActiveScene();
 if(cmd.StartsWith("Lab ")){typeof(StormReview).Assembly.GetType("Alder.NightLab").GetMethod("Run").Invoke(null,new object[]{cmd});return;}
 if(cmd=="Reopen"){if(!Application.isPlaying&&!scene.isDirty)EditorSceneManager.OpenScene(WalkerBuilder.Valley);else throw new Exception("dirty/play");return;}
 if(cmd.StartsWith("AbandonDraft")||cmd.StartsWith("Build")||cmd.StartsWith("Inspect")||cmd.StartsWith("Open ")||cmd.StartsWith("Trial")||cmd.StartsWith("Walk")||cmd.StartsWith("Publish")){
 typeof(StormReview).Assembly.GetType("Alder.StormTest").GetMethod("Run").Invoke(null,new object[]{cmd});return;}
 if(!Application.isPlaying||!me)throw new Exception("Enter Play Mode");
 if(cmd.StartsWith("Shots ")){
 Application.runInBackground=true;var parts=cmd.Split(' ');dir="Library/Storm/"+parts[1]+"/";shots=parts.Skip(2).ToArray();frame=which=0;wait=0;
 EditorApplication.update-=Step;EditorApplication.update+=Step;return;}
 throw new Exception("command");
 }
 static void Step(){
 if(!EditorApplication.isPlaying){EditorApplication.update-=Step;return;}
 if(EditorApplication.timeSinceStartup<wait||EditorApplication.isCompiling)return;
 try{
 var actor=me;var cam=g.GetComponent<Camera>();int i=int.Parse(shots[which]);
 if(frame==0){
 g.enabled=false;actor.gameObject.SetActive(false);
 bool inside=i>=101&&i<=110;
 if(i>=170&&i<=174){
 actor.gameObject.SetActive(true);actor.SetExterior(true);
 var pt=new Vector3(-24,-6.23f,197.5f);
 actor.Place(pt,14,0);
 for(int j=0;j<200;j++)actor.Drive(Vector2.zero,false,false,1f/60);
 for(int j=0;j<26;j++)actor.Drive(i==174?Vector2.zero:Vector2.up,false,false,1f/60);
 actor.Equip(i==171||i==173,i==172||i==173);
 var fp=actor.transform.position;
 var pos=fp+new Vector3(i==174?1.48f:i<172?-1.74f:2,1.96f,i==171?-1.36f:1.68f);
 cam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(fp+Vector3.up*1.51f-pos));cam.fieldOfView=33;
 }else Frame(cam,inside?i-100:i);
 if(inside){var pt=cam.transform.position;pt.y-=1.26f;actor.gameObject.SetActive(true);actor.SetExterior(false);
 actor.Place(pt,cam.transform.eulerAngles.y,Mathf.DeltaAngle(0,cam.transform.eulerAngles.x));
 for(int j=0;j<64;j++)actor.Drive(Vector2.zero,false,false,1f/60);
 actor.Equip(true,false);g.Follow(actor);cam.fieldOfView=67;}
 var weather=g.GetComponent<AlderWeather>();if(!weather.storm||weather.sky.sharedProfile!=weather.storm||weather.Wetness<.98f)throw new Exception("Game weather was lost");
 pending=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
 pending.Create();cam.targetTexture=pending;startFrame=Time.frameCount;
 frame++;wait=EditorApplication.timeSinceStartup+.13;EditorApplication.QueuePlayerLoopUpdate();return;}
 int width=1600,height=900;
 if(Time.frameCount-startFrame<15){EditorApplication.QueuePlayerLoopUpdate();return;}
 var rt=pending;
 var prev=RenderTexture.active;
 try{
 if(frame++>=1){
 RenderTexture.active=rt;var image=new Texture2D(width,height,TextureFormat.RGB24,false);
 image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();Directory.CreateDirectory(dir);
 File.WriteAllBytes(dir+i.ToString("00")+".png",image.EncodeToPNG());Object.DestroyImmediate(image);
 if(i>=170&&i<=174)Status("Body depth "+actor.WaterDepth+" pose "+actor.body.SwimWeight);
 Status("Captured "+dir+i+" "+cam.transform.position);
 StormTest.Reading(dir,i);
 frame=0;if(++which>=shots.Length){EditorApplication.update-=Step;Status("Gallery done");}
 }
 }finally{RenderTexture.active=prev;cam.targetTexture=null;rt.Release();Object.DestroyImmediate(rt);pending=null;}
 wait=EditorApplication.timeSinceStartup+.035;EditorApplication.QueuePlayerLoopUpdate();
 }catch(Exception e){EditorApplication.update-=Step;Status(e.ToString());}
 }
}
}

