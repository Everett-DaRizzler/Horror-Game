using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        // Side-by-side narrow gauge rails stop at the missing sections.
        System.Collections.IEnumerable Survey(Cut m,Transform root,float z)
        {
            for(int j=5;j<163;j++){
                if((j&15)==0)yield return null;
                if(j>=73&&j<=103)continue;
                var p=Path(z+j);
                var q=Path(z+j+1);
                var yaw=Quaternion.Euler(0,Atan2(q.x-p.x,1)*Rad2Deg,0);
                m.Box(Oak,p+.035f*Y,V(2.43f,.119f,.215f),yaw);
                for(int side=-1;side<=1;side+=2){
                    var a=p+X*side*.73f+Y*.13f;
                    var b=q+X*side*.73f+Y*.13f;
                    m.Beam(Rust,a,b,.093f,.084f);
                    m.Beam(Steel,a+.052f*Y,b+.052f*Y,.13f,.031f);
                    m.Box(Coal,a-.031f*Y,V(.28f,.041f,.167f),yaw);
                }
                if(j%9!=0)continue;
                foreach(int sign in new[]{-1,1}){
                    var jamb=p+sign*X*(j==36&&sign<0?3.37f:2.91f);
                    m.Box(Oak,jamb+Y*1.94f,V(.23f,5.4f,.23f));
                    m.Beam(Oak,jamb+Y*2.75f,jamb+Y*4.49f-sign*X*1.39f,.19f,.21f);
                    m.Box(Rust,jamb+Y*4.27f,V(.28f,.29f,.28f));
                    // Old iron straps lap the upper brace and the cap.
                    var joint=jamb-X*(sign*1.26f)+Y*4.49f;
                    var bracket=joint-Z*.165f;
                    m.Box(j%4==0?Steel:Rust,bracket,V(.306f,.348f,.033f));
                    m.Box(Rust,joint-.182f*Y,V(.31f,.039f,.343f));
                    for(int stud=0;stud<3;stud++){
                        var bolt=bracket+X*((stud-1)*.092f)+Y*(stud==1?-.081f:.065f);
                        m.Pipe(Coal,bolt-.015f*Z,bolt-.025f*Z,.037f,10);
                        m.Pipe(Steel,bolt-.024f*Z,bolt-.058f*Z,.026f,6);
                    }
                    var strap=p+Y*4.56f+X*sign*(2.78f+.05f*Sin(j));
                    m.Box(Rust,strap,V(.12f,.32f,.349f));
                    m.Pipe(Steel,strap-Z*.17f,strap-Z*.211f,.035f,6);
                    Stop(root,jamb+Y*1.98f,V(.23f,5.29f,.23f));
                }
                m.Box(Oak,p+Y*4.56f,V(7.43f,.29f,.31f));
                // Hairline seasoning splits taper to nothing in the grain.
                for(int k=0;k<4;k++){
                    float t=j*9.365f+k*21.16f;
                    var start=p+Y*(4.56f+.113f*Sin(t))+X*(2.74f*Cos(t*3.3f))-Z*.156f;
                    float span=.22f+.74f*Abs(Sin(1.8f*t));
                    var mid=start+X*(.52f*span)+Y*(.016f*Cos(t));
                    m.Face(Coal,start,mid+.006f*Y,mid-.004f*Y,start-.001f*Y);
                    var tip=start+X*span+Y*(.014f*Sin(t*.4f));
                    m.Face(Coal,mid+.006f*Y,tip,tip-.001f*Y,mid-.004f*Y);
                }
            }
            foreach(int at in new[]{29,56,112,137}){
                var centre=Path(z+at,(at%2==0?-1:1)*3.13f);
                m.Box(Steel,centre+.58f*Y,V(1.12f,.165f,1.93f));
                m.Box(Coal,centre+.674f*Y,V(.95f,.049f,1.76f));
                for(int s=-1;s<=1;s+=2){
                    m.Box(Rust,centre+X*s*.523f+Y*.992f,V(.067f,.76f,1.89f));
                    m.Box(Rust,centre+Z*s*.917f+Y*.992f,V(1.06f,.76f,.064f));
                    for(int t=-1;t<=1;t+=2){
                        var wheel=centre+X*s*.543f+Y*.274f+Z*t*.598f;
                        m.Pipe(Steel,wheel-X*.061f,wheel+X*.061f,.264f,14);
                        m.Pipe(Rust,wheel-X*.071f,wheel+X*.071f,.161f,12);
                        m.Box(Copper,centre+X*s*.563f+Z*t*.823f+Y*.963f,V(.073f,.72f,.054f));
                    }
                }
                for(int n=0;n<12;n++)m.Nodule(Scree,centre+V(.22f*(n%3-1),1.264f+.093f*Sin(11*n),.44f*(n/3-1.5f)),V(.21f,.19f,.264f),n,6);
                Stop(root,centre+.71f*Y,V(1.19f,1.28f,1.93f));
            }
        }

        System.Collections.IEnumerable Belfry(Cut m,Transform root,float z)
        {
            for(int i=0;i<9;i++){
                yield return null;
                float t=16+i*17;
                var p=Path(z+t);
                float loft=Crown(z+t);
                float y=Min(7.49f,loft-.8f);
                m.Box(Oak,p+Y*y,V(8.43f,.34f,.32f));
                foreach(int sign in new[]{-1,1}){
                    var foot=p+sign*X*3.36f;
                    m.Pipe(Oak,foot-Y*.6f,foot+Y*y,.156f,9);
                    Stop(root,foot+Y*y*.5f,V(.31f,y,.31f));
                    m.Beam(Steel,foot+Y*(y-1.8f),foot+Y*y-X*1.63f*sign,.18f,.15f);
                    if(i%3==0&&sign==1)continue;
                    var top=foot+Y*(y-.64f)-sign*X*(i%3==0?3.36f:.74f);
                    float radius=i%3==0?1.34f:.68f+.23f*Sin(8*i);
                    var lip=top-Y*1.72f*radius;
                    m.Pipe(Steel,top,top+Y*.82f,.082f);
                    m.Pipe(Copper,top,top-Y*.24f*radius,.42f*radius,24,.57f*radius);
                    m.Pipe(Copper,top-Y*.24f*radius,top-Y*1.36f*radius,.57f*radius,24,.74f*radius,false);
                    m.Pipe(Copper,top-Y*1.36f*radius,lip,.74f*radius,24,radius,false);
                    m.Pipe(Rust,lip,top-Y*.19f*radius,.91f*radius,24,.48f*radius,false);
                    m.Ring(Copper,lip,Y,radius,.044f*radius,24);
                    m.Ring(Rust,lip+Y*.35f*radius,Y,.745f*radius,.027f,21);
                    m.Pipe(Coal,top,lip-Y*.23f*radius,.038f,8);
                    m.Nodule(Steel,lip-Y*.14f*radius,V(.156f,.249f,.156f)*radius,i,9,.015f);
                }
                if(i%3==0)Glow(root,p+2.89f*Y,new Color(.86f,.55f,.31f),1510,10);
            }
        }

        static void Valve(Cut m,Vector3 p,Vector3 axis)
        {
            m.Pipe(Rust,p,p+axis*.55f,.12f,12);
            m.Pipe(Copper,p+.49f*axis,p+.73f*axis,.073f,8);
            p+=.71f*axis;
            var u=Vector3.Cross(axis,Y).normalized;
            m.Ring(Red,p,axis,.48f,.049f,20);
            for(int i=0;i<5;i++){
                float a=i*2*PI/5;
                m.Pipe(Red,p,p+.47f*(Cos(a)*u+Sin(a)*Y),.022f,6);
            }
            m.Pipe(Steel,p,p+axis*.071f,.081f,6);
        }
        static void Flange(Cut m,Vector3 p,float r)
        {
            m.Pipe(Steel,p-Z*.081f,p+Z*.081f,r*1.36f,16);
            for(int i=0;i<10;i++){
                float a=2*PI*i/10;
                var stud=p+r*1.17f*(Cos(a)*Y+Sin(a)*X);
                m.Pipe(Rust,stud-.116f*Z,stud+.116f*Z,r*.098f,6);
            }
        }

        System.Collections.IEnumerable Sumps(Cut m,Transform root,float z)
        {
            for(int j=0;j<40;j++){
                if((j&3)==0)yield return null;
                float t=3+j*4;
                var a=Path(z+t,-3.52f)+Y*1.56f;
                var b=Path(z+t+4,-3.52f)+Y*1.56f;
                if(j==17){
                    m.Pipe(Rust,a,b-Y*2.43f,.42f,16,-1,false);
                    m.Ring(Steel,b-2.43f*Y,Z+.6f*Y,.437f,.048f);
                    continue;
                }
                if(j==18)continue;
                m.Pipe(Rust,a,b,.42f,16,-1,false);
                Flange(m,a,.42f);
                if(j%6==0)Valve(m,a+.32f*X,X);
                Stop(root,(a+b)*.5f,V(.82f,.78f,4));
                if(j%3==0){
                    m.Box(Concrete,a-1.23f*Y,V(.98f,1.42f,.63f));
                    m.Box(Steel,a-.48f*Y,V(1.13f,.16f,.49f));
                }
            }
            foreach(int t in new[]{22,51,65,114,144}){
                yield return null;
                var p=Path(z+t,3.36f);
                m.Box(Concrete,p+.185f*Y,V(1.89f,.924f,3.19f));
                // Oil bleed below the bearing, rust staining under anchor
                // bolts, and a few loose chips of cement where the pour failed.
                for(int i=0;i<13;i++){
                    float drip=.17f+.127f*Cos(i*19.1f+t);
                    float x=.128f*(i-6)+.039f*Cos(i*3.1f*t);
                    var head=p+V(x,.64f,-1.598f);
                    var tail=head+V(.018f*Sin(i),-drip,0);
                    m.Pipe(i%3==1?Wash:Rust,head,tail,.008f+.0031f*(i%4),5,.002f);
                    var chip=Path(p.z-1.71f-.32f*Sin(i),3.37f+x);
                    m.Chip(i%3==0?Scree:Concrete,chip,V(.081f,.039f,.102f),t+7.19f*i);
                }
                m.Box(Rust,p+.654f*Y,V(1.48f,.036f,2.53f));
                m.Box(Pitch,p+.675f*Y,V(.617f,.012f,2.34f));
                var hub=p+1.43f*Y;
                m.Pipe(Steel,hub-1.21f*Z,hub+1.27f*Z,.61f,20);
                for(int i=0;i<16;i++){
                    float a=i*PI*.125f;
                    var fin=hub+.607f*(X*Cos(a)+Y*Sin(a));
                    m.Box(Rust,fin,V(.143f,.041f,1.75f),Quaternion.Euler(0,0,a*Rad2Deg));
                }
                Flange(m,hub-1.18f*Z,.61f);
                Valve(m,hub-1.22f*Z,-Z);
                m.Ring(Pitch,hub-1.263f*Z,Z,.693f,.019f,26);
                m.Ring(Copper,hub-1.27f*Z,Z,.32f,.016f,21);
                m.Pipe(Steel,hub-1.279f*Z,hub-1.331f*Z,.271f,16);
                for(int k=0;k<8;k++){
                    float a=k*PI*.25f;
                    var nut=hub+.214f*(X*Sin(a)+Y*Cos(a))-1.326f*Z;
                    m.Pipe(Rust,nut,nut-.029f*Z,.026f,6);
                }
                var service=p+V(-1.04f,-.063f,-1.328f);
                m.Pipe(Rust,service,service+Y*1.47f,.031f,7);
                m.Pipe(Copper,service+Y*1.47f,hub-1.294f*Z,.032f,9);
                m.Box(Coal,service+Y*.968f,V(.223f,.338f,.153f));
                m.Box(Steel,service+Y*.968f-Z*.079f,V(.172f,.283f,.017f));
                for(int i=-1;i<=1;i++){
                    var switchFoot=service+Y*(.96f+i*.083f)-Z*.089f;
                    m.Pipe(i==1?Ochre:Red,switchFoot,switchFoot-.027f*Z,.026f,9);
                }
                if(t==22||t==65||t==114){
                    Cage(m,root,Path(z+t-2.73f,1.93f),false,t==114);
                }
                m.Pipe(Copper,hub,hub+1.17f*Y,.06f);
                var dial=hub+1.17f*Y;
                m.Pipe(Rust,dial,dial-.12f*Z,.223f,20);
                m.Pipe(Salt,dial-.12f*Z,dial-.142f*Z,.198f,20);
                m.Ring(Copper,dial-.143f*Z,Z,.201f,.015f,24);
                m.Pipe(Steel,dial-.144f*Z,dial-.177f*Z,.037f,12);
                m.Pipe(Red,dial-.15f*Z,dial+V(-.12f,.09f,-.15f),.012f,5);
                for(int k=0;k<23;k++){
                    float a=PI*(-.68f+1.36f*k/22f);
                    var mark=Sin(a)*X+Cos(a)*Y;
                    m.Pipe(k>17?Red:Coal,dial+.19f*mark-.147f*Z,dial+(k%4==0?.135f:.158f)*mark-.147f*Z,.006f,5);
                }
                for(int side=-1;side<=1;side+=2){
                    var skid=p+X*(.409f*side)+Y*.73f;
                    m.Box(Rust,skid,V(.192f,.217f,1.94f));
                    for(int k=-1;k<=1;k+=2){
                        var bolt=skid+Z*(1.128f*k);
                        m.Pipe(Steel,bolt-.132f*Y,bolt+.016f*Y,.066f,6);
                    }
                    var clamp=p+X*(.766f*side);
                    m.Box(Scour,clamp,V(.116f,1.46f,3.17f));
                    m.Box(Rust,clamp+.68f*Y,V(.167f,.059f,3.24f));
                }
                var outlet=hub+Z*1.45f;
                m.Pipe(Steel,hub+Z*1.19f,outlet,.306f,16);
                m.Pipe(Rust,outlet,outlet+X*2.43f,.266f,15);
                m.Pipe(Rust,outlet+X*2.43f,outlet+X*2.43f-Y*1.91f,.266f,15);
                Stop(root,hub-Y*.43f,V(1.78f,2.23f,3.16f));
            }
            Vapour(root,Path(z+81)+Y*.46f,V(10,2.84f,17),19);
        }

        System.Collections.IEnumerable Cables(Cut m,Transform root,float z)
        {
            for(int h=0;h<13;h++){
                yield return null;
                float t=5+h*12;
                var p=Path(z+t);
                var q=Path(z+t+12);
                m.Box(Steel,p+Y*4.63f,V(7.49f,.21f,.18f));
                for(int s=-1;s<=1;s+=2){
                    var hanger=p+s*3.31f*X;
                    m.Pipe(Rust,hanger+Y*4.46f,hanger+Y*(Crown(p.z)+.84f),.07f,9);
                    m.Beam(Steel,hanger+Y*5.64f,hanger+Y*4.64f-X*s*1.11f,.082f,.087f);
                    m.Pipe(Copper,hanger+Y*4.38f,hanger+Y*4.53f,.123f,8);
                }
                for(int i=0;i<8;i++){
                    var offset=V((i-3.5f)*.486f,4.73f,0);
                    Vector3 last=p+offset;
                    for(int j=1;j<=8;j++){
                        float a=j/8f;
                        var next=Vector3.Lerp(p,q,a)+offset-Y*Sin(a*PI)*(.42f+.48f*Abs(Sin(h*14.93f+i*1.73f)));
                        m.Pipe(i%3==0?Copper:Coal,last,next,i%3==0?.042f:.073f,6,-1,false);last=next;
                    }
                    m.Pipe(Salt,p+offset-Y*.12f,p+offset+Y*.23f,.119f,8);
                }
                if(h%3==1)continue;
                int sign=h%2==0?1:-1;
                var box=p+X*3.26f*sign+Y*1.48f;
                m.Box(Steel,box,V(.92f,3.14f,1.83f));
                Stop(root,box,V(.95f,3.14f,1.83f));
                for(int k=0;k<6;k++){
                    var row=box+Y*((k-2.5f)*.346f)-X*sign*.478f;
                    m.Box(Coal,row,V(.087f,.273f,1.59f));
                    for(int j=0;j<5;j++){
                        var peg=row+Z*((j-2)*.298f);
                        m.Pipe(Copper,peg,peg-.159f*sign*X,.041f,8);
                        if((j+3*k+h)%7==0)m.Box(j==1?Warning:Guide,peg+.074f*Y-.078f*sign*X,V(.049f,.039f,.087f));
                    }
                }
                m.Pipe(Rust,box,box+Y*3.21f,.064f,9);
            }
        }
    }
}
