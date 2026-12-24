using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        System.Collections.IEnumerable Dress(int zone)
        {
            var root=art[zone];
            float z0=zone*Length;
            var rock=new Cut(zone==4?20096:4608);
            var fixtures=new Cut(34568);
            for(int j=0;j<4;j++){
                yield return null;
                float z=StationZ(zone,j);
                var station=Path(z-1.3f,-1.93f);
                bool lampDead=j!=(zone*3+1)%4&&!(zone==0&&j==0);
                Cage(fixtures,root,station,zone%2!=0,false,lampDead);
                Glow(root,Path(z-.79f,1.24f)+Y*1.87f,new Color(.44f,.72f,.69f),134,3.7f);
                // An old survey peg opposite each stand catches a raking beam.
                var peg=Path(z+1.45f,1.93f);
                fixtures.Box(Oak,peg+Y*.33f,V(.071f,1.12f,.071f));
                for(int k=0;k<=j;k++)fixtures.Box(Ochre,peg+Y*(.82f-k*.123f),V(.076f,.062f,.076f));
            }
            for(int j=0;j<5;j++){
                yield return null;
                float t=j switch{0=>6,1=>45,2=>88,3=>127,_=>164};
                if(j==0&&zone==0)continue;
                if(Riven(zone)&&j==2){
                    foreach(int lip in new[]{75,84,95,101})
                        Cage(fixtures,root,Path(z0+lip,(lip%2==0?-1:1)*1.33f),false,lip==84,lip==95,true);
                    continue;
                }
                float offset=(j==2&&zone==9?1:-1)*2.09f;
                bool dark=j==1||j==3||(j==0&&zone%2==0)||(j==2&&zone!=0);
                Cage(fixtures,root,Path(z0+t,offset),j%3!=0,j==4,dark);
            }
            // A low hand-built spoil rim marks the dry checkpoint.
            float checkpoint=z0+(zone==0?19:6);
            var cairn=Path(checkpoint,2);
            for(int j=0;j<4;j++)rock.Nodule(j==3?Salt:Shale,cairn+Y*(.13f+.237f*j),
                V(.43f-.063f*j,.184f,.46f-.047f*j),61+5.37f*j,8,.18f);
            fixtures.Pipe(Rust,cairn+.81f*Y,cairn+1.5f*Y,.026f);
            fixtures.Box(Guide,cairn+1.43f*Y,V(.15f,.095f,.084f));
            Stop(root,cairn+.45f*Y,V(.68f,.87f,.69f));

            yield return null;
            Vapour(root,Path(z0+112)+Y*.93f,V(29,3.47f,66),zone==7?18:31);
            if(zone==0){
                Shaft(rock);
                yield return null;
                Haul(fixtures,root);
                yield return null;
                Water(root,Vector3.zero,42,38);
                Vapour(root,Y*.55f,V(38,4.7f,38),19);
                Glow(root,Y*19,new Color(.49f,.68f,.91f),23210,32,-1,true);
                Glow(root,Y*24,new Color(.4f,.68f,1),7240,16);
                Glow(root,Y*39,new Color(.33f,.59f,.91f),5410,13);
                Glow(root,V(0,.7f,5),new Color(.32f,.61f,.78f),2180,18);
                Glow(root,V(-3.14f,9.12f,2.74f),new Color(.374f,.679f,.936f),6140,26);
                Glow(root,V(8,4.86f,10.81f),new Color(.49f,.683f,.753f),3620,17);
                // A partly collapsed timber catch basin under the old shaft.
                for(int k=-1;k<=1;k+=2){
                    var post=V(k*3.71f,-1.77f,9);
                    for(int j=0;j<4;j++){
                        var p=post+Z*j*1.91f;
                        fixtures.Pipe(Oak,p,p+Y*(3.27f+.16f*k*Cos(j*2)),.146f,9,.125f);
                        fixtures.Pipe(Rust,p+Y*2.73f,p+Y*2.94f,.152f);
                        if(j<3)fixtures.Beam(Oak,p+Y*2.65f,p+Z*1.91f+Y*2.3f,.132f,.15f);
                    }
                    Cage(fixtures,root,V(k*2.47f,.1f,12),false,false,false,true);
                }
                for(int j=0;j<11;j++)Bloom(rock,Path(38+11.4f*j,((j&1)==0?-1:1)*3.55f),j,Algae);
            }
            yield return null;
            Evidence(fixtures,root,zone);
            yield return null;
            // Broken roof joints admit isolated pools of blue scattered light.
            Glow(root,SampleBase(zone)+V(.48f,3.71f,-.55f),new Color(.47f,.64f,.841f),916,8.3f);
            Glow(root,Path(z0+55.5f,1.93f)+Y*4.47f,new Color(.47f,.63f,.704f),1480,12.8f);
            Glow(root,Path(z0+137+6.81f*Cos(zone*17.19f),-1.4f)+Y*4.13f,new Color(.48f,.647f,.737f),1208,11);
            if(Riven(zone))Lifelines(fixtures,root,zone);
            if(zone==1)foreach(var step in Survey(fixtures,root,z0))yield return step;
            if(zone==2)foreach(var step in Belfry(fixtures,root,z0))yield return step;
            if(zone==3)foreach(var step in Sumps(fixtures,root,z0))yield return step;
            if(zone==4)foreach(var step in Garden(rock,fixtures,root,z0))yield return step;
            if(zone==5)foreach(var step in Cables(fixtures,root,z0))yield return step;
            if(zone==6)foreach(var step in Lode(rock,fixtures,root,z0))yield return step;
            if(zone==7)foreach(var step in Cradles(fixtures,root,z0))yield return step;
            if(zone==8)foreach(var step in Ward(fixtures,root,z0))yield return step;
            if(zone==9)foreach(var step in Outfall(fixtures,root,z0))yield return step;
            if(rock.points.Count>0)
                foreach(var step in Bake(root,rock,"Remnants of the survey"))yield return step;
            foreach(var step in Bake(root,fixtures,Title(zone)+"   /   surviving machinery"))yield return step;
        }


        // Surviving haul gear beneath the well. The snapped lead line climbs to
        // the stone lining and reappears as slack between the immersion posts.
        void Haul(Cut m,Transform root)
        {
            var basePoint=V(-4.81f,.43f,11.78f);
            var axis=basePoint+Y*.57f;
            m.Box(Oak,basePoint-Y*.53f,V(2.7f,1.07f,1.49f));
            for(int sign=-1;sign<=1;sign+=2){
                var cheek=basePoint+X*sign*.95f;
                m.Box(Oak,cheek+Y*.272f,V(.243f,1.63f,.24f));
                m.Beam(Oak,cheek-Z*.69f-Y*.03f,cheek+Y*.673f,.142f,.112f);
                m.Box(Rust,cheek+Y*.568f,V(.319f,.44f,.51f));
                m.Pipe(Steel,axis+.74f*sign*X,axis+.809f*sign*X,.589f,21);
                for(int i=0;i<9;i++){
                    float a=i*2*PI/9;
                    var bolt=axis+X*sign*.78f+.503f*(Cos(a)*Y+Sin(a)*Z);
                    m.Pipe(Copper,bolt,bolt+X*sign*.092f,.049f,6);
                }
            }
            m.Pipe(Rust,axis-1.42f*X,axis+1.42f*X,.112f,14);
            m.Pipe(Oak,axis-.72f*X,axis+.72f*X,.37f,18);
            for(int i=0;i<19;i++)
                m.Ring(i%5==0?Copper:Rust,axis+X*((i-9)*.074f),X,.402f,.039f,15);
            m.Ring(Rust,axis+1.32f*X,X,.401f,.047f,19);
            for(int i=0;i<5;i++){
                float theta=2*PI*i/5;
                m.Pipe(Rust,axis+1.32f*X,axis+1.32f*X+.401f*(Cos(theta)*Y+Sin(theta)*Z),.02f,7);
            }
            m.Pipe(Oak,axis+1.32f*X-.401f*Z,axis+1.69f*X-.401f*Z,.059f);
            Stop(root,basePoint,V(2.8f,1.85f,1.46f));
            var head=V(-1.16f,20.41f,1.64f);
            var prev=axis+Y*.415f;
            for(int i=1;i<=24;i++){
                float t=i/24f;
                var next=Vector3.Lerp(axis+.415f*Y,head,t)-Z*Sin(t*PI)*1.17f;
                m.Pipe(Coal,prev,next,.032f,7,-1,false);
                prev=next;
            }
            m.Pipe(Steel,head+Z*.4f,head+2.4f*X+Z*.4f,.091f,8);
            // Wet, weighted line above the water; the tails do not cross the path.
            for(int sign=-1;sign<=1;sign+=2)
            for(int i=0;i<3;i++){
                var p=V(sign*3.71f,.86f,9+i*1.91f);
                var last=p;
                for(int n=1;n<=7;n++){
                    float t=n/7f;
                    var next=p+Z*1.91f*t-Y*(.38f*Sin(t*PI));
                    m.Pipe(Oak,last,next,.031f,7,-1,false);
                    last=next;
                }
            }
        }

        void Lifelines(Cut m,Transform root,int zone)
        {
            float z0=zone*Length;
            for(int sign=-1;sign<=1;sign+=2){
                float reach=zone==6?1.48f:zone==1?1.6f:zone==3?1.85f:1.54f;
                for(int i=0;i<4;i++){
                    float z=z0+76.6f+i*7;
                    var p=Path(z,sign*(reach-.07f));
                    m.Pipe(Rust,p-Y*.19f,p+Y*1.08f,.038f,8);
                    m.Pipe(Ochre,p+Y*.87f,p+Y*1.11f,.055f,8);
                    m.Box(Steel,p+Y*.06f,V(.23f,.079f,.23f));
                    Stop(root,p+Y*.52f,V(.089f,1.14f,.089f));
                    if(i>=3)continue;
                    bool torn=i==zone%3&&sign==1;
                    var last=p+Y*.94f;
                    for(int j=1;j<=12;j++){
                        float t=j/12f;
                        var next=p+Z*(7*t)+Y*(.94f-Sin(PI*t)*(torn?3.54f:.42f));
                        if(!torn||j<5||j>8)m.Pipe(Coal,last,next,.021f,6,-1,false);
                        if(j==4||j==9){
                            var tail=next+V(sign*.062f,-.24f,.087f);
                            m.Beam(Ochre,next,tail,.064f,.012f);
                            m.Beam(Ochre,tail,tail+V(.014f,-.2f,-.1f),.064f,.012f);
                        }
                        last=next;
                    }
                }
            }
            Glow(root,Path(z0+87)-Y*2.47f,new Color(.28f,.57f,.59f),829,9.72f);
        }

        static void Bloom(Cut cut,Vector3 p,int seed,FinishType skin)
        {
            // The submerged colony branches along bedding planes. At the
            // waterline the fine fingers darken and the thicker roots whiten.
            for(int j=0;j<9;j++){
                float a=(j+seed)*2.39996f;
                float r=.21f*Sqrt(j);
                var foot=p+V(Cos(a)*r,-.143f,Sin(a)*r);
                float h=.88f-.039f*j+.37f*Sin(149*a);
                var bend=foot+V(Cos(a)*.092f,h*.68f,Sin(a)*.072f);
                cut.Pipe(Flowstone,foot,bend,.148f,7,.061f);
                var stem=bend+V(Cos(a)*.071f,h*.273f,Sin(a)*.16f);
                cut.Pipe(skin,bend,stem,.063f,6,.034f);
                for(int k=-1;k<=1;k++){
                    var tip=stem+V(.063f*Cos(a),.057f+h*(.076f+.112f*Sin(k*6.59f+a)),.093f*k);
                    cut.Pipe(k==0?Calcite:skin,stem,tip,.026f,6,.006f);
                }
            }
        }
    }
}
