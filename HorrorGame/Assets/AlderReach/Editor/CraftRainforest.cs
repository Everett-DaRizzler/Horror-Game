using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class CraftBuilder
    {
        static void Pail()
        {
            Cone(V(0,-.073f,0),V(0,.323f,0),.126f,.173f,zinc,22);
            Bar(0,.312f,.334f,0,.178f,iron,24);
            Bar(0,.334f,.336f,0,.162f,M("343D3C","plain",.95f,.31f),24);
            foreach(float y in new[]{.024f,.146f,.168f})Bar(0,y,y+.011f,0,.14f+y*.12f,iron,22);
            Vector3 grip(float a)=>V(.178f*Cos(a),.255f+.134f*Sin(a),-.125f*Sin(a));
            for(int i=0;i<16;i++)Rod(grip(PI*i/16),grip(PI*(i+1)/16),i>=6&&i<10?.011f:.004f,i>=6&&i<10?black:iron,6);
            foreach(int s in signs)Nut(V(.166f*s,.255f,0),X*s,.013f,iron);
        }
        static void Bush(Vector3 p,float scale)
        {
            // Pinnate fronds follow separate, rain-loaded arcs. Each inner crown
            // is darker and more upright, with older stems bent toward the mulch.
            var young=M("B9D29E","fern",.58f); var old=M("97B88B","fern",.63f);
            float spin=R(0,2*PI);
            for(int i=0;i<11;i++){
                float a=spin+2.39996f*i;
                var forward=V(Cos(a),0,Sin(a));var lateral=V(-Sin(a),0,Cos(a));
                float w=scale*R(.074f,.127f),reach=scale*R(.46f,.843f);
                float up=scale*R(.25f,.54f),fall=scale*R(.079f,.27f);
                if(i<3){reach*=.62f;up*=1.17f;fall*=2.01f;}
                Vector3 point(float t)=>p+forward*(reach*t*(.59f+.41f*t))+Y*(up*Sin(t*2.92f)+fall*t);
                Vector3 edge(float t)=>lateral*w+Y*(w*.33f*Sin(t*3.78f+i));
                for(int j=0;j<5;j++){
                    float t=j*.2f,b=t+.2f;
                    Panel(point(t)-edge(t),point(t)+edge(t),point(b)+edge(b),point(b)-edge(b),
                        i%3==0?old:young,.071f,.047f+t*.864f,.178f,.1728f);
                }
            }
            for(int i=0;i<19;i++){
                float a=R(0,PI*2);
                var f=V(Cos(a),0,Sin(a));var s=V(-Sin(a),0,Cos(a))*scale*R(.008f,.022f);
                var start=p+f*R(.029f,.16f)*scale;
                var mid=start+Y*scale*R(.144f,.377f)+f*(.119f*scale);
                var end=mid+f*R(.044f,.233f)*scale+Y*R(-.144f,.142f)*scale;
                Quad(start-s,start+s,mid+s*.75f,mid-s*.75f,leaf);
                Tri(mid-s*.75f,mid+s*.75f,end,i%5==0?moss:leaf);
            }
        }
        static void Foliage(Vector3 center,float width,float depth,int count)
        {
            // Curled alder leaves with a raised wet midrib and a slender petiole.
            for(int i=0;i<count;i++){
                Vector3 p=center+V(R(-.5f,.5f)*width,R(.001f,.006f),R(-.5f,.5f)*depth);
                float a=R(0,PI*2),len=R(.057f,.148f);
                Vector3 d=V(Cos(a),0,Sin(a))*len,s=V(-Sin(a),0,Cos(a))*len*R(.208f,.33f);
                var material=i%5==0?moss:i%4==0?ochre:i%3==0?drift:cedar;
                var tip=p+d+Y*R(.001f,.011f);var joint=p+d*.48f+Y*.007f;
                foreach(int direction in signs){
                    var a0=p+.218f*d+s*(.6f*direction);
                    var a1=p+.51f*d+s*direction+Y*R(.002f,.012f);
                    var a2=p+.721f*d+s*(.657f*direction);
                    Tri(p,a0,joint,material);Quad(a0,a1,a2,joint,material);Tri(joint,a2,tip,material);
                }
                Tri(p-d*.27f,p+s*.049f,joint+Y*.001f,stain);
            }
        }
        static void Lichen(Vector3 p,float rx,float rz,int count)
        {
            var greenGrey=M("6F784F","grass",.68f);
            for(int i=0;i<count;i++){
                float a=R(0,PI*2),t=R(.18f,.89f);
                var c=p+V(Cos(a)*t*rx,.002f,Sin(a)*t*rz);
                float w=R(.043f,.318f)*rx, d=R(.133f,.422f)*rz;
                var m=i%3==0?leaf:i%4==0?greenGrey:moss;
                var mid=c+Y*R(.005f,.018f);
                Vector3 point(float angle)=>c+V(Cos(angle)*w,0,Sin(angle)*d)*R(.78f,1.31f);
                var first=point(0);var prev=first;
                for(int j=1;j<=7;j++){
                    var next=j==7?first:point(PI*2*j/7);
                    Tri(prev,mid,next,m);prev=next;
                }
            }
        }
        static void Fern()
        {
            Part("05 • Fern Creek / splice plates, wedges and checking");
            foreach(int s in signs){
                float x=.928f*s;
                for(int i=0;i<9;i++){
                    float z=-6+i*1.5f;
                    // Splice plate on the outside face. Gussets seat against the
                    // bottom joist and never intrude between the original rails.
                    B(x+s*.077f,.056f,z,.017f,.538f,.123f,iron);
                    foreach(float y in new[]{-.156f,.227f})
                        Nut(V(x+s*.087f,y,z),X*s,.023f,i%2==0?rust:zinc);
                    if(i%2==0){
                        foreach(float y in new[]{.508f,1.012f}){
                            B(.869f*s,y,z,.017f,.108f,.442f,iron);
                            foreach(int t in signs){
                                B(.797f*s,y,z+t*.154f,.012f,.071f,.089f,iron);
                                Nut(V(.789f*s,y,z+t*.152f),-X*s,.014f,rust);
                            }
                        }
                    }
                    for(int k=0;k<4;k++){
                        float a=R(-.058f,.053f),b=R(-.057f,.055f);
                        var p=V(x+a,1.129f,z+b);
                        Tri(p,p+V(.004f,.001f,.001f),p+V(.007f,.001f,-b*.93f),black);
                    }
                    if(i%3!=0){
                        float angle=s>0?90:-90;
                        Push(V(.852f*s,0,z),V(0,angle,0));
                        Face(0,.828f,0,.136f,.443f,runoff);
                        Face(0,.29f,0,.134f,.38f,runoff);
                        Pop();
                    }
                    if(i%3==0){
                        for(int k=0;k<2;k++){
                            int t=k==0?-1:1;
                            if(i==0&&t==-1||i==8&&t==1)continue;
                            Beam(V(s*.93f,-1.137f,z),V(s*.885f,-.214f,z+t*.804f),.117f,.098f,drift);
                            Nut(V(s*1.027f,-1.081f,z),X*s,.029f,zinc);
                        }
                    }
                }
            }
            Part("05 • Fern Creek / soaked hemlock, moss fringe and sorrel");
            foreach(int s in signs)for(int j=0;j<16;j++){
                float z=-5.78f+j*.751f+R(-.188f,.144f);
                if(j%3==0||s<0&&j==5)continue;
                float len=R(.086f,.362f);
                Lichen(V(.81f*s,1.111f,z),.072f,len,18);
                if(j%2==0)Foliage(V(.794f*s,1.117f,z),.053f,len,3);
                Lichen(V(.822f*s,.591f,z),.044f,len*.86f,9);
                for(int k=0;k<7;k++){
                    float zz=z+R(-len,len)*.47f;
                    var top=V(.721f*s,1.108f,zz);
                    var mid=top+V(-.007f*s,-.043f,R(-.01f,.01f));
                    var tip=mid+V(.003f*s,R(-.102f,-.014f),R(-.021f,.021f));
                    float r=R(.003f,.011f);
                    Quad(top-r*Z,top+r*Z,mid+r*Z,mid-r*Z,moss);
                    Tri(mid-r*Z,mid+r*Z,tip,k%3==0?leaf:moss);
                }
                Foliage(V(.676f*s,.022f,z),.135f,len*2,9);
            }
            // The two service tags are deliberately asymmetrical, leaving both
            // the trail marker and the marked old-growth trunk fully visible.
            Push(V(.777f,.781f,-5.946f),V(0,90,0));
            B(0,0,.032f,.301f,.223f,.042f,stain);
            Plaque("FC-04",V(0,.023f,.01f),.266f,.129f,green,enamel,.049f);
            Text("FERN CREEK",V(0,-.074f,.006f),.026f,enamel);
            Pop();
            Push(V(-.928f,.734f,-6.081f));
            B(0,0,0,.163f,.243f,.017f,iron);
            B(0,0,-.013f,.122f,.191f,.012f,ochre);
            foreach(int s in signs)Nut(V(0,.096f*s,-.022f),-Z,.009f,iron);
            Pop();
        }
    }
}
