using UnityEngine;
using System.Linq;
using static Alder.Landscape;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public static partial class StormHardware
    {
        static Vector3 At(Vector3 p,float off=0) => V(p.x,Ground(p.x,p.z)+off,p.z);

        static void Delineator(Finish f,Vector3 station, float yaw,float lean,int i)
        {
            Push(station,V(0,yaw,lean));
            float high=.86f+.08f*Sin(i*7.2f);
            Box(V(0,.291f,0),V(.097f,1.08f,.043f),f.rot);
            Box(V(0,high-.344f,0),V(.11f,.716f,.054f),f.white);
            Box(V(0,high+.02f,0),V(.116f,.032f,.059f),f.zinc,V(-11,0,0));
            for(int j=-1;j<=1;j+=2){
                Box(V(0,high-.142f,j*.028f),V(.109f,.242f,.01f),f.black);
                Box(V(0,high-.145f,j*.036f),V(.067f,.164f,.01f),j<0?f.reflector:f.redGlass);
                foreach(float v in new[]{.281f,.529f})Rod(V(0,high-v,j*.023f),V(0,high-v,j*.035f),.0091f,f.iron,6);
            }
            Pop();
        }

        static void WBeam(Finish f, Vector3 a,Vector3 b,float outward)
        {
            float[] profile={-.164f,-.143f,-.075f,-.039f,0,.039f,.075f,.143f,.164f};
            float[] depth={0,.011f,.082f,.082f,.032f,.082f,.082f,.011f,0};
            var n=Vector3.Cross(Vector3.up,b-a).normalized*outward;
            float length=Vector3.Distance(a,b);
            for(int j=0;j<8;j++){
                var u=V(0,profile[j],0)-n*depth[j];
                var v=V(0,profile[j+1],0)-n*depth[j+1];
                Panel(a+u,a+v,b+v,b+u,j%5==1?f.tin:f.zinc,j*.067f,0,.067f,length*.53f);
            }
            for(int side=-1;side<=1;side+=2) {
                var mount=Vector3.Lerp(a,b,.046f)+V(0,side*.063f,0);
                Rod(mount,mount-.10f*n,.014f,f.iron,6);
                Rod(mount-n*.080f,mount-n*.095f,.027f,f.tin,12);
            }
            var center=a+n*.139f;
            var ground=At(center,-.32f);ground.y=Max(ground.y,a.y-2.1f);
            Beam(ground,center+V(0,.121f,0),.181f,.163f,f.rot);
            Box(center,V(.148f,.21f,.204f),f.timber,V(0,Atan2(n.x,n.z)*Rad2Deg,0));
            Rod(a-n*.084f,center+.101f*n,.021f,f.iron,8);
            Rod(a-n*.073f,a-n*.094f,.042f,f.rust,12);
        }

        static void PostGuard(Finish f, Way way,int first, int last, int side)
        {
            Group(way.name+" • guard, "+first+" / "+side);
            var path=way.points;
            float stride=0;Vector3 prev=default;
            for(int i=first;i<=last;i++){
                if(i>first)stride+=Vector3.Distance(path[i],path[i-1]);
                if(i>first&&i<last&&stride<2.7f)continue;
                stride=0;
                var r=Vector3.Cross(Vector3.up,path[Min(i+1,path.Count-1)]-path[Max(i-1,0)]).normalized;
                var p=path[i]+r*(side*(way.width+.8f))+V(0,.686f,0);
                if(i==first||i==last)p+=r*(side*.48f)-V(0,.246f,0);
                if(i>first)WBeam(f,prev,p,side);
                prev=p;
            }
            Flush();
        }

        static void Hazard(Finish f,float x,float z,int sign)
        {
            Push(V(x,0,z),V(0,sign>0?0:180,0));
            float s=Sign(x)*sign;
            Box(V(0,1.39f,0),V(.477f,1.196f,.04f),f.iron);
            Box(V(0,1.39f,-.027f),V(.45f,1.17f,.025f),f.amber);
            for (int j=0;j<3;j++){
                float y=.813f+.323f*j;
                Panel(V(-.224f*s,y+.26f,-.044f),V(.224f*s,y,-.044f),V(.224f*s,y+.144f,-.044f),
                    V(-.224f*s,y+.404f,-.044f),f.black,0,0,.46f,.178f);
            }
            foreach (float h in new[]{.887f,1.908f})Rod(V(0,h,-.04f),V(0,h,-.059f),.022f,f.zinc,6);
            Box(V(.012f,1.368f,.087f),V(.095f,1.22f,.122f),f.iron);
            Rod(V(0,-.164f,.089f),V(0,1.303f,.089f),.048f,f.iron,10);Pop();
        }
        static void BridgeHeads(Finish f)
        {
            foreach(int s in new[]{1,-1}){
                Group(s>0?"River bridge • south shoulder":"River bridge • north shoulder");
                foreach(int side in new[]{-1,1}){
                    float z=s>0?170:270;
                    Hazard(f,side*4.884f,z-.473f*s,s);
                    for(int j=1;j<=5;j++) {
                        var p=V(side*(6.856f+.41f*j/5f),.821f,z-(j-1)*2.8f*s);
                        var q=V(side*(6.856f+.41f*(j+1)/5f),j==5?.585f:.821f,z-j*2.8f*s);
                        WBeam(f,p,q,-side*s);
                        Box(V(p.x,.169f,p.z),V(.38f,.055f,.419f),f.iron);
                        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                            Rod(V(p.x+a*.137f,.193f,p.z+b*.164f),V(p.x+a*.137f,.22f,p.z+b*.164f),.017f,f.tin,6);
                    }
                }
                Flush();
            }
        }
        static void Finger(Finish f,Vector3 world,float yaw,string line,string lower)
        {
            Group("Roadside • "+line);
            Push(world,V(0,yaw,0));
            var green=M("25443a","paint",.52f);var pale=M("ebdec2","paint",.55f);
            foreach(float x in new[]{-.737f,.737f}){
                Box(V(x,.94f,.099f),V(.094f,2.713f,.097f),f.timber);
                Box(V(x,2.32f,.099f),V(.114f,.054f,.116f),f.zinc,V(-12,0,0));
                Box(V(x,.307f,.099f),V(.128f,.693f,.129f),f.rot);
            }
            Box(V(0,1.879f,.02f),V(2.318f,.823f,.086f),f.rot);
            Box(V(0,1.879f,-.03f),V(2.302f,.813f,.021f),pale);
            Box(V(0,1.879f,-.046f),V(2.26f,.765f,.016f),green);
            foreach(float u in new[]{-.74f,.74f})foreach(float h in new[]{1.547f,2.218f})
                Rod(V(u,h,-.049f),V(u,h,-.072f),.018f,f.zinc,8);
            Text(line,V(0,2.038f,-.064f),Min(.182f,2.72f/line.Length),pale);
            Text(lower,V(0,1.729f,-.064f),.131f,pale);
            Pop();Flush();
        }

        public static void Build(Transform parent)
        {
            Landscape.Prepare();var f=new Finish();
            var south=Ways.First(w=>w.name=="Route 6 south");
            var north=Ways.First(w=>w.name=="Route 6 north");
            var spur=Ways.First(w=>w.name=="Forest service road");
            var bend=Ways.First(w=>w.name=="South approach");
            Closure(f,south,true,0);Closure(f,north,false,1);Closure(f,bend,false,2);
            BridgeHeads(f);
            PostGuard(f,north,183,207,1);
            PostGuard(f,north,267,314,1);
            PostGuard(f,south,30,90,-1);
            PostGuard(f,south,347,392,1);
            PostGuard(f,spur,96,137,1);
            PostGuard(f,spur,168,206,-1);
            PostGuard(f,bend,106,169,-1);
            PostGuard(f,bend,242,277,1);
            foreach(var way in new[]{south,north,spur,bend}){
                Group(way.name+" • enamel markers");
                float length=15;var p=way.points;
                for(int j=1;j<p.Count-4;j++){
                    length+=Vector3.Distance(p[j-1],p[j]);
                    if(length<33)continue;
                    if(way.bed==Bed.Highway&&p[j].z> -125&&p[j].z<319)continue;
                    length=0;
                    Vector3 d=(p[j+1]-p[j-1]).normalized;var side=Vector3.Cross(Vector3.up,d).normalized;
                    for(int sign=-1;sign<=1;sign+=2){
                        var x=At(p[j]+side*((way.width+.93f+.058f*Cos(j*11))*sign));
                        if(RoadMargin(x.x,x.z,out _,out _)<.58f)continue;
                        Delineator(f,x,Atan2(d.x,d.z)*Rad2Deg+(sign>0?0:180),2.6f*Sin(j*.29f)+sign*1.6f,j);
                    }
                }
                Flush(false);
            }
            Finger(f,At(V(MainX(420)-6.64f,0,420)),-8,"MILL YARD","WEST  /  ACCESS");
            Finger(f,At(V(MainX(489)+7.13f,0,489)),-24,"PUMP HOUSE","SERVICE ROAD");
            Finger(f,At(V(MainX(575)-7.4f,0,575)),-18,"NORTH SPUR","RELAY");
            Finger(f,At(V(MainX(-271)+6.37f,0,-271)),178,"RANGER OFFICE","FOREST ROAD");
            Finger(f,At(V(-82,0,-84)),-84,"COMMUNITY HALL","HEMLOCK TRAIL");
        }
    }
}