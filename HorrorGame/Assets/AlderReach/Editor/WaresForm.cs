using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {
        static readonly int[] sides={-1,1};
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        const float Tau=PI*2;
        static float Spow(float x,float p)=>Sign(x)*Pow(Abs(x),p);
        static float Sq(float x)=>x*x;
        static float Bump(float x)=>Exp(-x*x);
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static float Noise(float x,float v)=>PerlinNoise(39.775f+x,96.449f+v)*2-1;
        static Vector3 Arc(float angle)=>V(Cos(angle),0,-Sin(angle));
        static Vector3 Cubic(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t)
        {
            float f=1-t;
            return f*f*f*a+3*f*f*t*b+3*f*t*t*c+t*t*t*d;
        }

        void Tile(Vector3 p,Vector3 x,Vector3 y,Material m)=>Panel(p-x-y,p+x-y,p+x+y,p-x+y,m);
        void Block(float x,float y,float z,float w,float h,float d,Material m,Vector3 angles=default)
        {
            Vector3 p=V(x,y,z);var q=Quaternion.Euler(angles);
            var a=q*X*(w*.5f);var b=q*Y*(h*.5f);var c=q*Z*(d*.5f);
            Tile(p+c,a,b,m);Tile(p-c,a,-b,m);
            Tile(p+a,b,c,m);Tile(p-a,b,-c,m);
            Tile(p+b,c,a,m);Tile(p-b,a,c,m);
        }
        // Follow a bent tube with a parallel-transport frame. Used for metalwork, cords and seam piping.
        void Cord(Func<float,Vector3> path,int steps,float radius,Material m,int rings=5,Func<float,float> taper=null)
        {
            var pts=new Vector3[steps+1];var n=new Vector3[steps+1];var b=new Vector3[steps+1];
            float length=0;
            for(int i=0;i<=steps;i++){
                pts[i]=path(i/(float)steps);
                if(i>0)length+=Vector3.Distance(pts[i-1],pts[i]);
            }
            for(int i=0;i<=steps;i++){
                var t=(pts[Min(steps,i+1)]-pts[Max(i-1,0)]).normalized;
                var old=i==0?(Abs(t.y)>.9f?X:Y):n[i-1];
                b[i]=Vector3.Cross(t,old).normalized;
                n[i]=Vector3.Cross(b[i],t);
            }
            Grid(m,rings,steps,(u,v)=>{
                int j=RoundToInt(v*steps);
                float r=taper==null?radius:radius*taper(v);
                return pts[j]+(n[j]*Cos(Tau*u)+b[j]*Sin(Tau*u))*r;
            },Tau*radius,length,true);
        }
        void Rod(Vector3 a,Vector3 b,float r,Material m,int count=10,float tip=-1)
        {
            var axis=(b-a).normalized;
            if(axis==Vector3.zero)return;
            var side=Vector3.Cross(axis,Abs(axis.y)>.9f?Z:Y).normalized;
            var bit=Vector3.Cross(axis,side);
            if(tip<0)tip=r;
            Vector3 P(float t)=>Cos(Tau*t)*side+Sin(Tau*t)*bit;
            Grid(m,count,1,(u,v)=>Vector3.Lerp(a,b,v)+P(u)*Lerp(r,tip,v),Tau*r,(b-a).magnitude,true);
            var f=Faces(m);
            for(int j=0;j<2;j++){
                var p=j==0?a:b;var radius=j==0?r:tip;
                if(radius<=0)continue;
                int start=Point(p,radius,radius);
                for(int i=0;i<count;i++){
                    float angle=i/(float)count;
                    int id=Point(p+radius*P(angle),radius*(1+Sin(Tau*angle)),radius*(1+Cos(Tau*angle)));
                    int next=(i+1)%count+start+1;
                    if(i+1==count){
                        if(j==0)Face(f,start,next,id);
                        else Face(f,start,id,next);
                    }
                    if(i>0){
                        if(j==0)Face(f,start,id,id-1);
                        else Face(f,start,id-1,id);
                    }
                }
            }
        }
        // Radial coordinates follow the actual brass, enamel and ceramic wall thickness.
        void Turn(float x,float y,float z,Material m,int segments,params (float h,float r)[] outline)
        {
            float max=0,length=0;
            for(int i=0;i<outline.Length;i++){
                max=Max(max,outline[i].r);
                if(i>0)length+=Sqrt(Sq(outline[i].h-outline[i-1].h)+Sq(outline[i].r-outline[i-1].r));
            }
            Grid(m,segments,outline.Length-1,(u,v)=>{
                var station=outline[RoundToInt(v*(outline.Length-1))];
                return V(x,y+station.h,z)+Arc(Tau*u)*station.r;
            },Tau*max,length,true);
        }
        void Ellipsoid(Vector3 p,Vector3 radius,Material m,int nx=16,int ny=9,float vertical=1)
        {
            Grid(m,nx,ny,(u,v)=>{
                float a=v*PI-PI*.5f;
                var d=Arc(Tau*u)*Pow(Max(0,Cos(a)),vertical)+Y*Spow(Sin(a),vertical);
                return p+Vector3.Scale(radius,d);
            },Tau*radius.x,PI*radius.y,true);
        }

        // Rounded square continuous across all four corners. Starts at the centre of the front edge.
        static Vector3 Loop(float width,float depth,float round,float u)
        {
            float r=Min(Min(width,depth)*.5f,round),x=width*.5f-r,z=depth*.5f-r;
            float bend=r*PI*.5f;
            float q=Repeat(u*(4*x+4*z+4*bend)+x,4*x+4*z+4*bend);
            for(int k=0;k<4;k++){
                float len=k%2==0?2*x:2*z;
                var tangent=Arc(-PI+k*PI*.5f);var normal=Arc(PI*.5f+k*PI*.5f);
                if(q<=len)return normal*(k%2==0?depth:width)*.5f+tangent*(q-len*.5f);
                q-=len;
                if(q<=bend)return normal*(k%2==0?z:x)+tangent*(len*.5f)+Arc(PI*.5f+k*PI*.5f+q/r)*r;
                q-=bend;
            }
            return V(0,0,-depth*.5f);
        }
        void Cabinet(Vector3 center,Vector3 size,float round,Material m,int steps=40)
        {
            float r=Min(Min(size.x,size.z),size.y)*.48f;r=Min(r,round);
            float perimeter=2*(size.x+size.z)-1.717f*r;
            Vector3 Edge(float u,float v){
                float a=Clamp01((v<.5f?v:1-v)*7/3)*PI*.5f;
                float cut=r*(1-Sin(a));
                var p=Loop(size.x,size.z,r,u);
                if(cut>0){
                    float x=Clamp(p.x,-size.x*.5f+r,size.x*.5f-r),z=Clamp(p.z,-size.z*.5f+r,size.z*.5f-r);
                    p=Vector3.Lerp(p,V(x,0,z),cut/r);
                }
                return center+p+Y*((v<.5f?-1:1)*(size.y*.5f-r+r*Cos(a)));
            }
            Grid(m,steps,7,Edge,perimeter,size.y,true);
            foreach(int k in sides){
                var f=Faces(m);
                int mid=Point(center+Y*(k*size.y*.5f),0,0);
                int last=-1;
                for(int i=0;i<=steps;i++){
                    Vector3 p=Edge(i/(float)steps,k==1?1:0);
                    int j=Point(p,p.x-center.x,p.z-center.z);
                    if(i>0){
                        if(k==1)Face(f,mid,last,j);
                        else Face(f,mid,j,last);
                    }
                    last=j;
                }
            }
        }
        void Ring(Vector3 center,float radius,float wire,Material m,int segments=22)
        {
            Cord(u=>center+Arc(Tau*u)*radius,segments,wire,m,5);
        }
        void Volume(float x,float y,float z,float w,float d,float h,float angle,Material cover)
        {
            At(V(x,y,z),Y*angle);
            Block(0,h*.5f,0,w-.01f,h-.005f,d-.014f,chalk);
            foreach(int k in sides)Block(0,h*.5f+k*(h*.5f-.002f),0,w,.004f,d,cover);
            Block(-w*.5f+.001f,h*.5f,0,.009f,h,d,cover);
            Block(0,h+.0007f,.029f,w*.56f,.001f,.027f,brass);
            Block(0,h+.0014f,.029f,w*.53f,.001f,.022f,cover);
            for(int j=-1;j<=1;j++)Block(.004f,h+.0022f,.029f+.006f*j,.064f-j*.014f,.0007f,.0016f,chalk);
            Back();
        }
        void FramedPrint(Vector3 p,float angle,int n)
        {
            At(p,V(0,angle,0));
            At(V(0,0,-.018f),X*14);
            Block(0,.091f,0,.245f,.182f,.022f,walnut);
            Block(0,.091f,-.012f,.229f,.165f,.006f,brass);
            Block(0,.091f,-.016f,.222f,.16f,.004f,chalk);
            Panel(V(.092f,.027f,-.0187f),V(-.092f,.027f,-.0187f),V(-.092f,.155f,-.0187f),V(.092f,.155f,-.0187f),Print(n),1,1);
            Back();
            Block(0,.057f,.064f,.032f,.141f,.012f,walnut,V(-34,0,0));Back();
        }
    }
}
