using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.Builder;

namespace Alder
{
    public static partial class Landscape
    {
        // Use horizontal stationing. The artist's knots were interpolated in 3D
        // with nonuniform spacing, so flat summit landings developed false crests.
        // Grade the alignment once, before either the terrain or the tread reads it.
        static void FairProfile(string name,List<Vector3> line)
        {
            bool reverse=name=="Logging spur";
            if(reverse)line.Reverse();
            int last=line.Count-1;
            bool pump=name=="Pump service trail", summit=name=="Hemlock trail", spur=name=="North Spur access";
            bool junction=spur||pump||reverse||name=="Forest service road";
            float limit=summit?.265f:spur?.246f:pump?.226f:reverse?.069f:
                name=="Hall drive"?.173f:name=="Fern Creek approach"?.16f:name=="South approach"?.253f:.124f;
            float[] chain=new float[line.Count],level=new float[line.Count];
            float first=junction?.009f:line[0].y,finish=line[last].y;
            float lead=junction?5f:0,landing=summit?7f:0;
            // Parabolic vertical curves join the constant crossfall at a junction
            // to the maximum slope. The first and last stations are fixed points.
            float Rise(float length) => length<=0?0:limit*(length<12?length*length/24:length-6);
            level[0]=first;
            for(int i=1;i<=last;i++){
                Vector3 step=line[i]-line[i-1];step.y=0;
                float span=step.magnitude;
                chain[i]=chain[i-1]+span;
                float target=Min(line[i].y,first+Rise(chain[i]-lead));
                if(!pump)target=Clamp(target,level[i-1],finish);
                else target=Max(first,target);
                level[i]=Min(target,level[i-1]+limit*span);
            }
            level[last]=finish;
            for(int i=last-1;i>=0;i--){
                float span=limit*(chain[i+1]-chain[i]),r=Rise(chain[last]-chain[i]-landing);
                level[i]=Clamp(level[i],level[i+1]-span,level[i+1]+span);
                level[i]=Clamp(level[i],finish-r,finish+r);
            }
            if(Abs(level[0]-first)>.001f)
                throw new InvalidOperationException(name+" is too short for both landings.");

            // Compact, distance-weighted smoothing, clipped at each fixed landing.
            float radius=summit?15:spur?17:pump?14:8;
            for(int i=0;i<=last;i++){
                float r=Min(radius,.84f*Min(chain[i]-lead,chain[last]-landing-chain[i]));
                var p=line[i];p.y=level[i];
                if(r>=2){
                    int lo=i;
                    while(lo>1&&chain[lo-1]>chain[i]-r)lo--;
                    double sum=0,weight=0;
                    for(int j=lo;j<last&&chain[j]<chain[i]+r;j++){
                        float t=(chain[j]-chain[i])/r;
                        float a=1-t*t;
                        float w=a*a*(chain[j+1]-chain[j-1]);
                        sum+=level[j]*w;weight+=w;
                    }
                    if(weight>0)p.y=(float)(sum/weight);
                }
                line[i]=p;
            }
            if(reverse)line.Reverse();
        }

        // The nearest centreline switches abruptly on the angle bisector of
        // two roads. Blend competing cuts on the shoulder only, never on a tread.
        static float BlendJunction(float x,float z,float graded,float d,Bed bed,float natural)
        {
            if(d<=0||d>17||Abs(x-MainX(z))>26||
                (Abs(z-432)>24&&Abs(z-498)>24&&Abs(z-589)>24&&Abs(z+286)>24)||
                !grades.TryGetValue(Cell(x,z),out var list))return graded;
            bool primary=bed==Bed.Highway;
            float distance=24,other=0;
            foreach(var e in list){
                if((e.bed==Bed.Highway)==primary)continue;
                float dx=x-e.p.x,dz=z-e.p.z;
                float t=Clamp01((e.d.x*dx+e.d.z*dz)*e.inverse);
                dx-=t*e.d.x;dz-=t*e.d.z;
                float margin=Sqrt(dx*dx+dz*dz)-e.width;
                if(margin>=distance)continue;
                distance=margin;other=e.p.y+t*e.d.y;
            }
            float weight=.5f*S(0,1.55f,d)*S(17,12,d)*S(1.15f+.89f*d,0,distance-d);
            if(weight<=0)return graded;
            float falloff=Clamp(8+Abs(natural-other)*1.08f,8,30);
            float cut=S(1.3f,falloff,distance+S(.95f,6,distance)*(N(x*.24f+17,z*.23f)-.5f)*1.7f);
            float ditch=!primary||z<0?.20f*S(1.3f,2.9f,distance)*S(5.4f,3.1f,distance):0;
            return Lerp(graded,Lerp(other-.094f,natural,cut)-ditch,weight);
        }

        static float SeatSites(float x,float z,float height)
        {
            if(Abs(x-origins[6].x)<70&&Abs(z-origins[6].z)<91){
                var p=Loc(6,x,z);
                float edge=Max(Abs(p.x-3)-26,Abs(p.z-26)-43);
                // Roll fill down to the highway instead of cutting a trench under
                // the mill. Leave the wearing course and drainage gutter clear.
                float fromRoad=MainX(z)-x-4.5f;
                float apron=S(4.5f,.2f,edge)*S(.19f,1.86f,fromRoad);
                height=Lerp(height,Max(height,origins[6].y-.082f),apron);
            }
            if(Abs(x-origins[8].x)<45&&Abs(z-origins[8].z)<45){
                var p=Loc(8,x,z);
                float u=p.x,v=p.z;
                // The channel is 23 m wide. Its former bed was still 1 m below
                // water at the mesh seam. Emergent talus encloses all four seams.
                float toe=Max(Max(-16.1f-u+.69f*Sin(v*.46f)+.33f*Sin(v*1.13f),
                                  u-2.27f+.35f*Sin(v*.58f)),
                              Max(-v-18.9f+.76f*Sin(u*.6f),v-11.8f+.41f*Sin(u*.7f)));
                float rim=Max(Abs(u+7)-11.5f,Abs(v)-22f);
                float shape=S(6f,1.5f,rim);
                float organic=N(.19f*x,.19f*z)-.5f;
                float lip=Lerp(-2.71f,.31f+.95f*organic,S(-1.22f,2.39f,toe+.6f*organic));
                lip=Max(lip,Lerp(-2.62f,.012f,S(-2.02f,-.59f,rim)));
                // Protect the service road and gantry right of the deep channel.
                float apron=S(-4.5f,-1.85f,u)*S(3.48f,2.14f,u)*S(4.5f,.3f,v);
                float paving=RoadMargin(x,z,out _,out _);
                shape*=S(.04f,1.41f,paving)*(1-apron);
                height=Lerp(height,Max(height,origins[8].y+lip),shape);
            }
            return height;
        }
    }
}

