using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            struct Opening
            {
                public float x, w, y, h;
                public int mode;
                public bool entry;
                public Opening(float mid,float width,float bottom,float top,int seq,bool door=false)
                {x=mid;w=width*.5f;y=bottom;h=top;mode=seq;entry=door;}
            }
            void Construct(Plan p,int lod)
            {
                bool close=lod==0;
                B(0,.042f,0,p.x*2+.113f,.595f,p.z*2+.118f,concrete);
                if(lod<2)Rooms(p,lod);
                else B(0,(p.rise+.328f)/2,0,p.x*2,p.rise-.328f,p.z*2,body);
                for(int side=0;side<4;side++){
                    int yaw=side*90;
                    float half=side%2==0?p.x:p.z;
                    float offset=side%2==0?p.z:p.x;
                    var q=Quaternion.Euler(0,yaw,0);
                    Push(q*V(0,0,-offset),V(0,yaw,0));
                    var holes=new List<Opening>();
                    if(side%2==0){
                        int count=p.small?1:2;
                        for(int k=-count;k<=count;k++){
                            int seq=13*p.id+side*19+k+4;
                            float center=k*(p.small?2.47f:2.45f);
                            if((side==0&&k==p.bay)||(side==2&&k==0)){
                                holes.Add(new Opening(center,1.093f,.337f,2.523f,seq,true));continue;}
                            if(side==2&&k==1&&seq%3!=0)continue;
                            float width=p.small?1.641f:k==0?1.705f:1.39f;
                            float sill=side==2&&k<0&&seq%2==0?1.47f:1.026f;
                            holes.Add(new Opening(center,width,sill,2.489f,seq));
                        }
                    }else{
                        for(int k=-1;k<=1;k+=2){
                            if((side*7+p.id+k+13)%8==0&&k==1)continue;
                            int seq=13*p.id+side*19+k+4;
                            holes.Add(new Opening(k*half*.48f,seq%3==0?1.68f:1.305f,seq%4==2?1.24f:1.026f,2.489f,seq));
                        }
                    }
                    if(lod!=2){
                        Wall(half,p.rise,holes,lod,side+5*p.id);
                        Lining(half,p.rise,holes,lod);
                    }
                    foreach(var hole in holes){
                        Push(V(hole.x,0,0));
                        if(hole.entry)Door(hole,side==0,lod,p.kind);
                        else Sash(hole,lod,side==0);
                        Pop();
                    }
                    B(half,1.79f,-.037f,.134f,p.rise-.246f,.11f,trim);
                    B(-half,1.79f,-.037f,.134f,p.rise-.246f,.11f,trim);
                    if(lod<2){
                        B(0,.354f,-.042f,2*half+.035f,.124f,.066f,trim);
                        for(int k=-1;k<=1;k+=2){
                            float x=half*.577f*k;
                            B(x,.184f,-.078f,.519f,.173f,.043f,iron);
                            if(close)for(int t=0;t<4;t++)B(x,.125f+.039f*t,-.111f,.478f,.017f,.026f,zinc,V(21,0,0));
                        }
                    }
                    Pop();
                }
                Roof(p,lod);
                Porch(p,lod);
                if(lod<2)Services(p,lod);
            }
            void Wall(float half,float height,List<Opening> gaps,int lod,int seed)
            {
                int n=CeilToInt((height-.32f)/.188f);
                float len=(height-.32f)/n;
                void Run(float x0,float x1,float a,float b,int row){
                    if(x1-x0<.002f||b-a<.0001f)return;
                    float v=(row%4)*.25f;
                    float u=Rand(row,seed+173)*.96f-.27f*x1;
                    float bottom=.046f,top=.017f;
                    Panel(V(x1,a,-bottom),V(x0,a,-bottom),V(x0,b,-top),V(x1,b,-top),
                        body,u,v,(x1-x0)*.293f,.248f*(b-a)/len);
                    if(lod==0)Panel(V(x0,a,-bottom),V(x1,a,-bottom),V(x1,a,-.008f),V(x0,a,-.008f),
                        body,u,v+.212f,(x1-x0)*.293f,.034f);
                }
                for(int row=0;row<n;row++){
                    float a=.32f+row*len,b=a+len,cursor=-half;
                    foreach(var gap in gaps){
                        if(a>=gap.h||b<=gap.y)continue;
                        Run(cursor,gap.x-gap.w,a,b,row);
                        if(gap.y>a)Run(gap.x-gap.w,gap.x+gap.w,a,gap.y,row);
                        if(gap.h<b)Run(gap.x-gap.w,gap.x+gap.w,gap.h,b,row);
                        cursor=gap.x+gap.w;
                    }
                    Run(cursor,half,a,b,row);
                }
            }
            void Sash(Opening hole,int lod,bool front)
            {
                float w=hole.w,h=hole.h-hole.y,y=hole.y;
                int k=hole.mode;
                bool lit=(front?k%5<=1:k%7==2||k%9==4);
                bool blind=k%5==3;
                bool shutters=front&&k%4==0&&w<.79f;
                float depth=lod==2?-.061f:.171f;
                Push(V(0,y,0));
                if(lod==2)B(0,h*.5f,depth,2*w+.055f,h+.064f,.06f,lit?warm:glassBack);
                float mid=h*.523f;
                if(lod==2){
                    B(0,mid,-.132f,w*2,.052f,.039f,trim);
                    B(0,h*.5f,-.132f,.050f,h,.039f,trim);
                    Pop();return;
                }
                // A boxed return creates a deep view at oblique angles, not a painted window.
                for(int s=-1;s<=1;s+=2){
                    B(s*w,h*.5f,depth*.50f,.092f,h+.093f,depth+.036f,lit?soft:flat);
                    B(s*(w+.022f),h*.5f,-.071f,.113f,h+.147f,.101f,trim);
                    if(lod==0){
                        B(s*(w-.06f),h*.5f,-.056f,.065f,h-.03f,.069f,trim);
                        B(s*(w-.015f),mid+.03f,-.115f,.024f,.244f,.026f,iron);
                    }
                    if(shutters){
                        float x=(w+.255f)*s;
                        B(x,h*.5f,-.082f,.308f,h+.085f,.073f,accent);
                        for(int j=0;j<14&&lod==0;j++)
                            B(x,.067f+(h-.112f)*j/13,-.132f,.275f,.073f,.045f,accent,V(21,0,0));
                        B(x,h*.201f,-.137f,.325f,.075f,.039f,iron);
                        B(x,h*.801f,-.137f,.325f,.075f,.039f,iron);
                    }
                }
                B(0,0,depth*.50f,2*w,.063f,depth+.057f,flat);
                B(0,h,depth*.50f,2*w,.059f,depth+.047f,flat);
                B(0,h+.025f,-.082f,2*w+.285f,.144f,.129f,trim);
                B(0,h+.116f,-.084f,2*w+.351f,.042f,.212f,trim,V(-7,0,0));
                B(0,-.027f,-.087f,2*w+.34f,.091f,.272f,trim,V(-7,0,0));
                B(0,-.117f,-.058f,2*w+.118f,.087f,.102f,trim);
                B(0,mid,-.09f,2*w-.109f,.068f,.098f,trim);
                B(0,h*.5f,-.081f,.037f,h,.053f,trim);
                var pane=V(w-.04f,.026f,-.031f);
                Panel(pane,V(-pane.x,.026f,-.031f),V(-pane.x,h-.031f,-.031f),V(pane.x,h-.031f,-.031f),glass,0,0,2*w,h);
                B(0,-.008f,.191f,w*2+.159f,.071f,.33f,trim);
                if(lod==0){
                    for(int j=0;j<(k%3==0?2:1);j++){
                        float at=mid+(j==0?.228f:-.247f)*h;
                        B(0,at,-.076f,w*2-.148f,.029f,.047f,trim);
                    }
                    R(-w-.064f,h+.058f,.192f,w+.064f,h+.058f,.192f,.016f,copper,8);
                    if(blind){
                        int n=RoundToInt(11+h*3);
                        for(int j=0;j<n;j++)B(0,h-.026f-j*.059f,.106f,2*w-.112f,.049f,.018f,cloth,V(22,0,0));
                        foreach(float s in new float[]{-.72f,.72f})
                            R(s*w,h-.011f,.102f,s*w,h-.062f*n-.067f,.103f,.0045f,soft,5);
                    }
                    else for(int s=-1;s<=1;s+=2){
                        float amount=.197f+Rand(k*31,s+671)*.475f;
                        const int folds=16;
                        Vector3 Pleat(int i,bool top){
                            float u=i/(float)folds;
                            float x=w-.038f-w*amount*u*(top?.94f:1);
                            float z=.188f+.048f*Sin(u*25.133f+Rand(k,s+73)*3)+u*.021f;
                            return V(s*x,top?h+.059f:.072f+.018f*Cos(u*18+k),z);
                        }
                        for(int i=0;i<folds;i++)Panel(Pleat(i,false),Pleat(i+1,false),Pleat(i+1,true),Pleat(i,true),lit?soft:cloth,i*.0625f,0,.0625f,1);
                    }
                    if(k%4==1&&front){
                        float x=w*.16f;
                        Cone(V(x,.04f,.231f),V(x,.223f,.231f),.092f,.124f,brick,10);
                        for(int j=0;j<7;j++){
                            float angle=j*2.4f;
                            var a=V(x,.218f,.231f);
                            var b=a+V(Cos(angle)*.164f,.096f+.193f*Rand(k,j),Sin(angle)*.109f);
                            Rod(a,b,.004f,green,4);
                            Leaf(b,a+(b-a)*1.322f,.04f,green);
                        }
                    }
                }else if(lit){
                    B(-w*.658f,h*.5f,.036f,.47f*w,h,.028f,soft);
                    B(w*.642f,h*.5f,.036f,.38f*w,h,.028f,soft);
                }
                Pop();
            }
            void Door(Opening op,bool front,int lod,int variant)
            {
                if(lod==2){
                    B(0,1.45f,-.083f,op.w*2+.062f,2.19f,.073f,accent);
                    B(0,2.014f,-.133f,.652f,.61f,.029f,glassBack);return;
                }
                // The hinged leaf is a separate transform, shared by the player and co-op systems.
                B(0,.383f,-.049f,op.w*2+.184f,.043f,.337f,zinc);
                B(0,op.h+.058f,-.102f,op.w*2+.255f,.138f,.119f,trim);
                B(0,op.h+.036f,.062f,2*op.w+.218f,.082f,.257f,trim);
                for(int j=-1;j<=1;j+=2){
                    B(j*(op.w+.045f),1.451f,.055f,.109f,2.19f,.241f,trim);
                    B(j*(op.w+.047f),1.46f,-.083f,.133f,2.22f,.106f,trim);
                    B(j*(op.w+.033f),1.47f,.166f,.099f,2.17f,.04f,trim);
                }
            }
        }
    }
}
