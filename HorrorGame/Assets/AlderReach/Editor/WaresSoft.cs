using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        // The stuffing rounds the faces, holds the box seams taut and puckers at each corner.
        // Build the pad horizontally. A back pillow is the same construction rotated upright.
        void Pad(Vector3 p,Vector3 size,Material m,Vector3 rotation,int seed,
            Material edge=null,float softness=.35f,int steps=48)
        {
            At(p,rotation);
            float w=size.x,d=size.z,h=size.y;
            float r=Min(w,d)*Lerp(.087f,.195f,softness);
            float k=Lerp(.33f,.78f,softness);
            float seam=Lerp(.56f,.42f,softness);
            const int rows=18;
            Vector3 Shell(float u,float v){
                var outLine=Loop(w,d,r,u);
                float rim=Max(0,Sin(PI*v));
                float b=Sign(v-.5f)*Pow(Max(0,1-Pow(rim,2/(k*.62f))),.5f*k);
                var f=outLine*rim;
                float t=f.x/w*2,l=f.z/d*2;
                float corner=Pow(Abs(4*outLine.x*outLine.z/(w*d)),3);
                float wrinkle=Sin(f.x*45+f.z*23+seed+Sin(l*7))*Bump((rim-.935f)/.13f);
                wrinkle+=.76f*Sin(f.z*89+t*6+seed)*Pow(Abs(t),7);
                wrinkle+=.81f*Sin(f.x*77-l*7-seed)*Pow(Abs(l),7);
                float waviness=Noise(f.x*3+seed,f.z*4)*(.07f+.14f*softness);
                float inside=Wobble(t,l,seed);
                float y=h*.5f*b*(1+waviness+softness*inside-.27f*corner*rim*rim+.12f*softness*wrinkle);
                f*=1+.009f*wrinkle+.045f*softness*corner+.014f*Noise(t*3+seed,l*2+b);
                f.y=y+softness*h*(.046f*Noise(l*6,t*8+seed)+.011f*wrinkle);
                return f;
            }
            poles.Add((verts.Count,steps+1));poles.Add((verts.Count+rows*(steps+1),steps+1));
            Grid(m,steps,rows,Shell,w,d,true,uv:(u,v,q)=>new Vector2(q.x,q.z));
            if(edge){
                if(softness>.71f)Cord(u=>Shell(u,.5f),steps,.0037f,edge);
                else foreach(int s in sides)Cord(u=>Shell(u,.5f+Round(9*seam*.6f)/rows*s),steps,.0033f,edge);
            }
            Back();
        }
        static float Wobble(float t,float l,int seed)
        {
            float x=t+.09f*Sin(seed*11),y=l+.05f*Cos(seed);
            float dent=Bump((x-.35f*y)/.26f)*Bump((y+.09f)/.55f);
            return -.126f*dent-.15f*Bump((x-y*.5f)/.19f)*Bump((y-.83f)/.45f)+.08f*Sin(x*5+y*4+seed);
        }
        // Hemmed textile on a shelf or counter. Local origin is on its front lip.
        void Rag(float width,float depth,float hang,int seed,Material m,Material piping,float skew=.12f,bool frayed=false)
        {
            float jitter=.009f+width*.015f;
            float radius=.018f,drop=hang/(hang+depth);
            Vector3 Draped(float u,float v){
                float x=u-.5f;
                float t=(v-drop)*(hang+depth);
                float s=u*Tau*3.52f+seed*1.6f+t*4+Sin(x*7+seed);
                float crinkle=Sin(s)+.46f*Sin(s*1.71f-12*t+.5f*seed)+.21f*Sin(s*3.26f);
                float plait=jitter*(1.42f+.87f*crinkle);
                float bias=skew*width*(x+Sin(u*8)*.14f)+.012f*Sin(u*10+seed);
                if(frayed)bias+=.039f*Sin(u*5+seed)+.023f*Sin(u*11);
                float angle=Clamp01((t+radius)/(2*radius))*PI*.5f;
                float h=radius*Sin(angle)+Min(0,t+radius)+plait*Sin(angle)+bias*Sq(1-v);
                float z=-radius*Cos(angle)+Max(0,t-radius)-plait*Cos(angle)+bias*v*v;
                float dx=width*(x+.022f*Sin(s*.86f))+.028f*Sin(t*9+seed)*v+.15f*t*skew;
                return V(dx,h,z);
            }
            Grid(m,28,19,Draped,width,hang+depth,reverse:true);
            foreach(int j in sides){
                Cord(t=>Draped(j>0?1:0,t),21,.0023f,m);
                Cord(t=>Draped(t,j>0?1:0),28,.0024f,m);
            }
            if(frayed){
                for(int i=0;i<31;i++){
                    var a=Draped(i/30f,0);
                    Rod(a,a+V(.006f*Cos(i),-.016f-.009f*Sin(i*5),-.003f),.0018f,m,4,.00042f);
                }
            }
            Cord(u=>Draped(u,.042f)-Z*.002f,28,.0025f,piping);
            Cord(u=>Draped(u,.062f)-Z*.002f,28,.0016f,piping);
        }
        static Vector3 Spline(Vector3[] path,float t){
            float s=Clamp01(t)*(path.Length-1);
            int i=Min(path.Length-2,FloorToInt(s));
            var a=path[Max(0,i-1)];var b=path[i];var c=path[i+1];var d=path[Min(path.Length-1,i+2)];
            return Cubic(b,b+(c-a)/6,c-(d-b)/6,c,s-i);
        }

        void SofaThrow(int n)
        {
            // Left edge over the rolled arm, right edge gathered onto the seat.
            var left=new[]{
                V(-1.073f,.451f,-.994f),V(-1.067f,.652f,-.991f),V(-1.062f,.747f,-.936f),
                V(-1.051f,.764f,-.745f),V(-1.027f,.767f,-.48f),V(-.999f,.813f,-.341f),
                V(-.967f,.914f,-.284f),V(-.931f,.986f,-.191f),V(-.922f,.937f,-.119f)};
            var right=new[]{
                V(-.634f,.446f,-.968f),V(-.628f,.526f,-.922f),V(-.588f,.534f,-.859f),
                V(-.521f,.551f,-.703f),V(-.528f,.553f,-.515f),V(-.559f,.654f,-.354f),
                V(-.574f,.846f,-.325f),V(-.592f,1.025f,-.232f),V(-.606f,.991f,-.128f)};
            bool shortFold=(n&1)==1;
            Vector3 Shawl(float u,float v){
                if(shortFold)v=.57f+.43f*v;
                var l=Spline(left,v);var r=Spline(right,v);
                float phase=Tau*(u*4.5f+.227f*v)+Sin(11*v+u*3+n)+n*.8f;
                float waving=.016f*Sin(phase)+.011f*Sin(phase*1.61f)+.006f*Sin(phase*2.45f);
                float shift=.014f*Sin(u*18+n)+.016f*Cos(u*7+n*.58f);
                var a=Vector3.Lerp(l,r,u);
                a.x+=.012f*Sin(phase*.47f+v*4)+.015f*Sin(v*9+n);
                float arm=1-Ease(.309f,.69f,u);
                a.y=Lerp(r.y,l.y,Lerp(arm,1-u,Ease(.58f,.89f,v)))+.039f*Bump((u-.49f)*6);
                float side=Ease(.54f,.68f,v)*(1-Ease(.77f,.9f,v))+(1-Ease(.10f,.23f,v));
                a.y+=shift*side+(.026f+waving)*(1-side*.89f);
                a.z-=shift*(1-side)+(.026f+waving)*side;
                if(shortFold)a.z-=.02f*(1-Ease(.59f,.9f,v));
                float crown=Ease(.624f,.87f,v);
                a.y+=.055f*crown;
                a.x+=.06f*Ease(.71f,.94f,v)*(1-u);
                if(v>.553f){
                    float lip=-.341f+.198f*Ease(.782f,.906f,v);
                    a.z-=Max(0,a.z-lip)*Ease(.553f,.716f,v);
                    a.z+=.072f*Ease(.89f,1,v);
                }
                return a;
            }
            var m=n==2||n==4?Waffle(n+1):Towelling;
            Grid(m,40,30,Shawl,.59f,shortFold?.63f:1.36f,reverse:true);
            foreach(int s in sides)Cord(v=>Shawl(s>0?1:0,v),30,.004f,m);
            Cord(u=>Shawl(u,0),40,.004f,m);
            for(int i=0;i<31;i++){
                var a=Shawl((i+.5f)/31,0);
                float length=.059f+.028f*Noise(i,n);
                var b=a+V(.012f*Sin(i*15),-length,-.016f);
                Cord(t=>Vector3.Lerp(a,b,t)+V(.004f*Sin(t*8+i),0,-.005f*Sin(t*PI)),5,.0034f,m,4,t=>1-.52f*t);
            }
        }
    }
}
