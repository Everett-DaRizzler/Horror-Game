using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    internal sealed partial class WoodMeshes
    {
        // A waterlogged, hollow remnant of a snapped cedar. One side lost
        // its bark and a narrow shard survives on the opposite side. Existing
        // per-plant rotation and scale expose different sides in each clump.
        static float RotLip(float a)
        {
            float spine=Pow(Max(0,Cos(a-.48f)),7);
            float broken=Max(0,-Cos(a*3+.83f));
            return .576f+.122f*Cos(a+.143f)+.236f*spine+.081f*Sin(5*a+.42f)
                -.143f*broken+.047f*Sin(8*a+1.11f);
        }
        static Vector3 LeanBole(float y)=>V(.053f+.138f*(y-.44f),y,.03f-.091f*(y-.44f));

        void Fungus(Vector3 point,float theta,float radius,Material top,Material lower)
        {
            var front=Dir(theta);var side=Vector3.Cross(up,front);
            int a=Add(point,.58f,.59f),b=Add(point-up*radius*.236f,.58f,.59f);
            int previous=0;
            for(int i=0;i<=9;i++){
                float angle=Lerp(-1.471f,1.471f,i/9f);
                var q=point+(front*Cos(angle)*.87f+side*Sin(angle))*radius*R(.914f,1.192f)
                    +up*radius*(.116f*Cos(angle*3)+.068f);
                int v=Add(q,.58f+.46f*Sin(angle),.59f+.37f*Cos(angle));
                Add(q-up*radius*R(.075f,.115f),.58f+.46f*Sin(angle),.59f+.37f*Cos(angle));
                if(i>0){
                    Tri(a,previous,v,top);Tri(b,v+1,previous+1,lower);
                    Panel(previous,previous+1,v+1,v,lower);
                }
                previous=v;
            }
        }
        void BrokenBole(int model,int level)
        {
            bool near=level==0;
            var source=models[model];
            BeginExisting(source);
            dice=new System.Random(7314673+level);
            // WoodGarden's original three rings use a shared seam. Remove
            // only the old cap and pin-like splinters. Keep the foot, lower
            // trunk and offshoot contact geometry at the surveyed positions.
            int n=near?16:7;
            int crown=(n+1)*2,cap=3*(n+1),remaining=cap+1+(near?14*2*5:0);
            if(pos.Count<remaining||Abs(pos[cap].y-.87f)>.006f)
                throw new InvalidOperationException("Unexpected original stump topology.");
            var colour=faces.Keys.ToArray();
            Material Match(string name,Material otherwise)=>colour.FirstOrDefault(m=>m.name.StartsWith(name,StringComparison.Ordinal))??otherwise;
            var moist=Match("bark 403632",colour[0]);var exposed=Match("wood ",moist);
            var rough=Match("bark 664939",moist);
            var velvet=Match("grass ",rough);var ochre=Match("bark 75533f",rough);
            int skip=remaining-cap;
            foreach(var mat in colour){
                var triangles=faces[mat];int write=0;
                for(int i=0;i<triangles.Count;i+=3){
                    int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                    if(a>=cap&&a<remaining||b>=cap&&b<remaining||c>=cap&&c<remaining)continue;
                    triangles[write++]=a>=remaining?a-skip:a;
                    triangles[write++]=b>=remaining?b-skip:b;
                    triangles[write++]=c>=remaining?c-skip:c;
                }
                triangles.RemoveRange(write,triangles.Count-write);
                if(triangles.Count==0)faces.Remove(mat);
            }
            pos.RemoveRange(cap,skip);tex.RemoveRange(cap,skip);
            // The old flared buttress originally rose as high as 1.6 m,
            // appropriate for a standing cedar but taller than a snapped one.
            for(int i=cap;i<pos.Count;i++){
                var p=pos[i];
                if(p.y<=.207f)continue;
                float theta=Atan2(p.z,p.x);
                float t=InverseLerp(.207f,1.71f,p.y);
                float height=Lerp(.207f,RotLip(theta)*.817f,t);
                var offset=LeanBole(height);
                pos[i]=V(p.x+offset.x*t,height,p.z+offset.z*t);
            }
            var inner=new int[n+1];var bottom=new int[n+1];var wall=new int[n+1];
            for(int i=0;i<=n;i++){
                var p=pos[crown+i]-V(.053f,.87f,.03f);
                p.y=0;
                float a=Atan2(p.z,p.x);
                float h=RotLip(a);
                var outcrop=LeanBole(h)+p*(.994f+.062f*Cos(a*3.1f));
                pos[crown+i]=outcrop;
                var rim=LeanBole(h-.024f)+p*(.738f+.064f*Sin(a*3));
                var pit=V(.031f,.244f+.016f*Sin(a*4),.038f)+p*.558f;
                float along=i/(float)n;
                wall[i]=Add(outcrop,along,1);
                inner[i]=Add(rim,along,.84f);
                bottom[i]=Add(pit,along,.14f);
                if(i==0)continue;
                Panel(wall[i-1],wall[i],inner[i],inner[i-1],i%5==0?ochre:exposed);
                Panel(inner[i-1],inner[i],bottom[i],bottom[i-1],i%4==0?rough:moist);
            }
            int centre=Add(V(.033f,.214f,.026f),.4f,.4f);
            for(int i=0;i<n;i++)Tri(bottom[i],bottom[i+1],centre,moist);

            if(level<2){
                int splints=near?14:5;
                for(int i=0;i<splints;i++){
                    float a=i==0?.47f:2*PI*(i+R(-.24f,.23f))/splints;
                    float h=RotLip(a);
                    var axis=Dir(a);var across=Vector3.Cross(axis,up);
                    var knot=LeanBole(h-.109f)+axis*R(.182f,.224f);
                    float length=i==0?.389f:R(.097f,.289f);
                    var tip=knot+V(length*.29f,length,-length*.216f)+axis*R(-.081f,.073f);
                    var flank=across*R(.013f,.052f);
                    int a1=Add(knot-flank,.067f,.1f),a2=Add(knot+flank,.91f,.1f);
                    int a3=Add(tip,.463f,.94f),a4=Add(knot-axis*.059f,.211f,.093f);
                    Tri(a1,a2,a3,rough);Tri(a2,a4,a3,i%3==0?ochre:exposed);
                    Tri(a4,a1,a3,i%4==1?rough:exposed);
                }
                // Loose bark lifts on the exposed side of the stump.
                for(int i=0;i<(near?9:3);i++){
                    float a=.163f+i*2.397f;
                    var d=Dir(a);var s=Vector3.Cross(d,up);
                    var high=LeanBole(RotLip(a)-.083f)+d*.211f;
                    var low=d*R(.308f,.389f)+up*.117f;
                    var belly=Vector3.Lerp(high,low,.53f)+d*R(.024f,.072f);
                    float w=R(.018f,.048f);
                    Card(high-s*w,high+s*w,belly+s*w*1.16f,belly-s*w,rough,.1f,.1f,.11f,.36f);
                    Card(belly-s*w,belly+s*w*1.16f,low+s*w*.6f,low-s*w*.27f,i%3==0?velvet:moist,.1f,.46f,.11f,.36f);
                }
            }
            if(near){
                foreach(float angle in new[]{1.43f,1.91f,2.32f,3.1f}){
                    float h=R(.183f,.32f);
                    Fungus(LeanBole(h)+Dir(angle)*.251f,angle,R(.075f,.147f),ochre,exposed);
                }
                var snag=LeanBole(.417f)+Dir(.72f)*.191f;
                var torn=snag+V(.294f,.148f,.186f);
                Tube(new[]{snag,Vector3.Lerp(snag,torn,.56f)-up*.019f,torn},
                    new[]{.054f,.035f,.016f},rough,7,.12f);
                Shoot(torn-up*.018f,torn+V(.061f,.047f,0),.017f,.004f,exposed,4);
            }
            ReplaceExisting(model,"Rain-hollowed wind snap • "+level);
            stumpForms++;
        }
    }
}
