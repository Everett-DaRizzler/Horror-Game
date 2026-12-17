using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Indexed patches give curved body panels a continuous normal field. A new patch is a hard seam.
    class MotorSurface
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<Vector2Int> wrap=new List<Vector2Int>();
        readonly List<Material> mats=new List<Material>();
        readonly List<List<int>> triangles=new List<List<int>>();
        protected const float Tau=2*PI;
        protected bool near=true;
        protected static readonly int[] signs={-1,1};
        protected static float Ease(float lo,float hi,float x){float v=Clamp01((x-lo)/(hi-lo));return v*v*(3-2*v);}
        protected static float Bell(float x){return Exp(-x*x);}
        protected static float SqrtSafe(float v)=>Sqrt(Max(v,0));
        protected static float Round(float q,float softness)=>Sign(q)*Pow(Abs(q),softness);
        protected static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        protected MotorPart End(string label){
            var mesh=new Mesh{name=label,indexFormat=vertices.Count>65530?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=mats.Count;
            for(int i=0;i<mats.Count;i++)mesh.SetTriangles(triangles[i],i,false);
            mesh.RecalculateBounds();mesh.RecalculateNormals();
            var normals=mesh.normals;
            foreach(var pair in wrap){
                var t=(normals[pair.x]+normals[pair.y]).normalized;
                normals[pair.x]=normals[pair.y]=t;
            }
            mesh.normals=normals;mesh.RecalculateTangents();Save(mesh);
            var part=new MotorPart(mesh,mats.ToArray());
            vertices.Clear();uv.Clear();triangles.Clear();mats.Clear();wrap.Clear();return part;
        }
        List<int> Triangles(Material m){
            int slot=mats.IndexOf(m);if(slot>=0)return triangles[slot];
            var t=new List<int>();mats.Add(m);triangles.Add(t);return t;
        }
        void Face(List<int> t,int i,int j,int k){
            if(Vector3.Cross(vertices[j]-vertices[i],vertices[k]-vertices[i]).sqrMagnitude<1e-17f)return;
            t.Add(i);t.Add(j);t.Add(k);
        }
        protected void Grid(Material m,int nx,int ny,Func<float,float,Vector3> fn,bool flip=false,bool join=false,float us=1,float vs=1){
            var tri=Triangles(m);
            for(int iy=0;iy<=ny;iy++){
                int start=vertices.Count;
                for(int ix=0;ix<=nx;ix++){
                    float x=(float)ix/nx,y=(float)iy/ny;
                    vertices.Add(fn(x,y));uv.Add(new Vector2(x*us,y*vs));
                    if(ix==0||iy==0)continue;
                    int c=vertices.Count-1,d=c-1,b=c-nx-1,a=b-1;
                    if(flip){int j=b;b=d;d=j;}
                    Face(tri,a,b,c);Face(tri,a,c,d);
                }
                if(join)wrap.Add(new Vector2Int(start,start+nx));
            }
        }
        protected void Quad(Material m,Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            Grid(m,1,1,(u,v)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),v));
        }
        protected void Box(Material m,Vector3 p,Vector3 size,float bevel=0,Vector3 euler=default){
            var q=Quaternion.Euler(euler);var h=size*.5f;
            float r=near?Min(bevel,.92f*Min(h.x,h.y,h.z)):0;
            int n=r>0?3:1;
            float Pos(float t,float w)=>t<.1f?-w:t>.9f?w:t<.5f?r-w:w-r;
            Vector3 Corner(Vector3 v){
                if(r<=0)return p+q*v;
                var b=V(Clamp(v.x,-h.x+r,h.x-r),Clamp(v.y,-h.y+r,h.y-r),Clamp(v.z,-h.z+r,h.z-r));
                return p+q*(b+(v-b).normalized*r);
            }
            foreach(int s in signs){
                float uScale=r>0?2.79f:1f;
                Grid(m,n,n,(u,v)=>Corner(V(Pos(u,h.x),Pos(v,h.y),s*h.z)),s<0,false,uScale,uScale);
                Grid(m,n,n,(u,v)=>Corner(V(s*h.x,Pos(v,h.y),Pos(u,h.z))),s>0,false,uScale,uScale);
                Grid(m,n,n,(u,v)=>Corner(V(Pos(u,h.x),s*h.y,Pos(v,h.z))),s>0,false,uScale,uScale);
            }
        }
        protected void B(Material m,float x,float y,float z,float w,float h,float d,float r=0,float pitch=0,float yaw=0,float roll=0)
            =>Box(m,V(x,y,z),V(w,h,d),r,V(pitch,yaw,roll));
        protected void Rod(Material m,Vector3 a,Vector3 b,float r,int count=8,float end=-1,bool close=true){
            var axis=(b-a).normalized;
            var xx=Vector3.Cross(Abs(axis.y)>.9f?Z:Y,axis).normalized;
            var yy=Vector3.Cross(axis,xx);
            if(end<0)end=r;
            Vector3 Dir(float t)=>xx*Cos(t*Tau)+yy*Sin(t*Tau);
            Grid(m,count,1,(u,v)=>Vector3.Lerp(a,b,v)+Dir(u)*Lerp(r,end,v),false,true);
            if(!close)return;
            Grid(m,count,1,(u,v)=>a+Dir(u)*(r*v),false,true);
            Grid(m,count,1,(u,v)=>b+Dir(u)*(end*v),true,true);
        }
        protected void R(Material m,float x,float y,float z,float a,float b,float c,float r,int n=8)
            =>Rod(m,V(x,y,z),V(a,b,c),r,n);
        protected void Pipe(Material m,Func<float,Vector3> fn,float radius,int steps,int cross=6,bool closed=false){
            var centers=new Vector3[steps+1];var x=new Vector3[steps+1];var y=new Vector3[steps+1];
            for(int j=0;j<=steps;j++)centers[j]=fn((float)j/steps);
            for(int j=0;j<=steps;j++){
                var axis=(centers[j==steps?(closed?1:steps):j+1]-centers[j==0?(closed?steps-1:0):j-1]).normalized;
                var basis=j==0?(Abs(axis.y)>.91f?Z:Y):x[j-1];
                y[j]=Vector3.Cross(axis,basis).normalized;x[j]=Vector3.Cross(y[j],axis).normalized;
            }
            if(closed){x[steps]=x[0];y[steps]=y[0];}
            Grid(m,cross,steps,(u,v)=>{
                int j=RoundToInt(steps*v);
                return centers[j]+radius*(x[j]*Cos(u*Tau)+y[j]*Sin(u*Tau));
            },false,true);
            if(!closed&&radius>.009f){
                foreach(int j in new[]{0,steps})Grid(m,cross,1,(u,v)=>
                    centers[j]+radius*v*(x[j]*Cos(u*Tau)+y[j]*Sin(u*Tau)),j==steps,true);
            }
        }
        protected void Rim(Material m,Vector3 center,Vector3 a,Vector3 b,float radius,float bead,int steps=32,int cross=6)
            =>Pipe(m,t=>center+radius*(a*Cos(Tau*t)+b*Sin(Tau*t)),bead,steps,cross,true);
        protected void Line(Material m,Vector3 a,Vector3 b,float w,float h){
            var x=(b-a).normalized;
            var z=Vector3.Cross(x,Abs(x.y)>.995f?Z:Y).normalized;
            Box(m,(a+b)*.5f,V((b-a).magnitude,h,w),0,Quaternion.LookRotation(z,Vector3.Cross(z,x)).eulerAngles);
        }
        protected void Label(Material m,string value,Vector3 center,Vector3 right,Vector3 up,float h){
            float W(char c)=>("I1il.,: !'".Contains(c)?.38f:"MW".Contains(c)?1f:.76f)*h;
            float half=0;foreach(char c in value)half+=W(c)*.5f;
            float cursor=-half;
            foreach(char c in value){
                float width=W(c);cursor+=width*.5f;
                if(c!=' '){
                    int i=(int)c;int start=vertices.Count;
                    var p=center+right*cursor;
                    var a=right*h*.8f;var b=up*h*.8f;
                    Quad(m,p-a-b,p+a-b,p+a+b,p-a+b);
                    float u=(i%16)/16f,v=1-(i/16+1)/16f,t=1/16f;
                    uv[start]=new Vector2(u,v);uv[start+1]=new Vector2(u+t,v);
                    uv[start+2]=new Vector2(u,v+t);uv[start+3]=new Vector2(u+t,v+t);
                }
                cursor+=width*.5f;
            }
        }
    }
}
