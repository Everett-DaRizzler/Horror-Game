using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;
using Rand=System.Random;

namespace Alder
{
    public sealed partial class Karst
    {
        readonly List<(MeshRenderer draw,float z)> beds=new List<(MeshRenderer,float)>();
        // Every shelf follows the same sloping bedding and is cut by a second
        // family of steeper joints. The bituminous seams are recessed, so the
        // flashlight catches a chipped silver lip before it finds the next ledge.
        static void Bench(Cut c,FinishType k,Vector3 p,int sign,float half,float h,
                          float depth,float inclination,float pitch,float seed,bool vault=false)
        {
            const int rows=6;
            float joint=.15f*Cos(seed*7.39f);
            int cols=Clamp(CeilToInt(half*1.9f),4,7);
            int start=c.points.Count;
            for(int i=0;i<=cols;i++){
                float v=i/(float)cols;
                float length=half*(v*2-1);
                float ramp=inclination*length;
                float flaw=Sin(37.79f*i+seed);
                float turn=i==0||i==cols?.41f+.27f*flaw:1;
                float width=depth*turn*(1+.11f*flaw);
                float warp=.089f*flaw+.065f*Cos(v*4.81f+seed);
                float floor=Level(p.z+length);
                float off=Centre(p.z+length);
                int region=Sector(p.z);
                float span=region==9?4.16f:2.58f;
                if(region==3&&sign>0&&ByPump(p.z+length-region*Length,2.71f))span=4.85f;
                if(sign<0&&Abs(p.z+length-(region*Length+(region==4||region==7?38:36)))<2.39f)span=3.81f;
                for(int j=0;j<rows;j++){
                    float lift=j switch{0=>-.58f,1=>-.52f,2=>-.35f,3=>.21f,4=>.38f,_=>.64f};
                    float notch=j switch{0=>-.82f,1=>.79f,2=>1.05f,3=>1,4=>.91f,_=>-.77f};
                    float face=notch+pitch*lift*(j is 0 or 5?0:.51f);
                    float line=length+lift*joint*h+.048f*Sin(seed+7*i+3*j);
                    float y=ramp+h*(lift+warp);
                    float x=-face*width+.038f*Sin(seed+i+j*7);
                    Vector3 point=p+V(sign*x,y,line);
                    // Keep exposed joints behind the playable shoulders where
                    // a sharp bend cuts obliquely across a split stone.
                    if(vault)point.y=Max(floor+3.67f,point.y);
                    else if(point.y<floor+3.51f){
                        point.x=off+sign*Max(span,sign*(point.x-off));
                    }
                    // Length and height cancel on the underside if projected
                    // onto one plane. Unroll around the fracture instead. Row 2
                    // stays registered even when the shelf grows several metres.
                    int b=c.Add(point,line*.36f+seed*.167f,0);
                    if(j==0||i==0)continue;
                    var paint=j==1?Scour:j==4&&Sin(seed*7)>0?Flowstone:k;
                    if(sign>0)c.Quad(paint,b-rows-1,b-1,b,b-rows);
                    else c.Quad(paint,b-rows-1,b-rows,b,b-1);
                }
                int pivot=start+i*rows+2;
                for(int j=1;j<rows;j++){
                    int id=j<=2?pivot-j:pivot+j-2;
                    int direction=j<=2?-1:1;
                    var uv=c.uv[id];
                    uv.y=c.uv[id-direction].y+direction*.354f*(c.points[id]-c.points[id-direction]).magnitude;
                    c.uv[id]=uv;
                }
            }
            // Joint ends have their own XY projection and sharp broken edges.
            for(int q=0;q<=cols;q+=cols){
                int begin=c.points.Count;
                bool outward=(q==0)==(sign>0);
                for(int j=0;j<rows;j++){
                    var v=c.points[start+q*rows+j];
                    c.Add(v,v.x*.371f,v.y*.371f);
                    if(j<2)continue;
                    if(outward)c.Tri(k,begin,begin+j-1,begin+j);
                    else c.Tri(k,begin,begin+j,begin+j-1);
                }
            }
            for(int i=0;i<cols;i++){
                int a=start+i*rows;
                if(sign>0)c.Quad(Bedrock,a,a+rows-1,a+2*rows-1,a+rows);
                else c.Quad(Bedrock,a,a+rows,a+2*rows-1,a+rows-1);
            }
        }

        static bool ByPump(float t,float radius)=>
            Abs(t-22)<radius||Abs(t-51)<radius||Abs(t-65)<radius||Abs(t-114)<radius||Abs(t-144)<radius;

        // Anchor curtains to the actual lower edge of their shelf. Working
        // from the source triangle keeps the root buried on a steep joint.
        static Vector3 UnderLip(Cut c,int start,float half,float dz,float depth)
        {
            int cols=Clamp(CeilToInt(half*1.9f),4,7);
            float pos=(.5f+.5f*dz/half)*cols;
            int a=start+FloorToInt(pos)*6;
            var x=Vector3.Lerp(c.points[a],c.points[a+1],depth);
            var y=Vector3.Lerp(c.points[a+6],c.points[a+7],depth);
            return Vector3.Lerp(x,y,pos-Floor(pos));
        }

        // A mineral curtain is fed by a shared fissure, leaving an irregular
        // collar, wet apron, several tapered flutes and one pale mineral tip.
        static void Dripstone(Cut rock,Vector3 crown,float breadth,float length,float seed)
        {
            int sides=length>1.6f?9:6;
            for(int j=0;j<=5;j++){
                float radius=j switch{0=>1.25f,1=>.79f,2=>.56f,3=>.32f,4=>.139f,_=>.017f};
                float y=j switch{0=>-.26f,1=>.25f,2=>.41f,3=>.67f,4=>.89f,_=>1};
                for(int i=0;i<=sides;i++){
                    float theta=i*2*PI/sides;
                    float ripple=1+.34f*Sin(theta*3+seed)+.11f*Sin(j*3.66f+seed*3+theta*2);
                    float d=breadth*radius*ripple;
                    var v=crown+V(d*Cos(theta)+y*breadth*.29f*Cos(seed),-length*y,-d*Sin(theta));
                    int b=rock.Add(v,theta*breadth*.45f,y*.53f*length);
                    if(i==0||j==0)continue;
                    rock.Quad(j>=4?Calcite:j<2?Shale:Flowstone,b-sides-2,b-1,b,b-sides-1);
                }
            }
        }

        static float Foot(float z,float offset)
        {
            float h=Clamp01(Abs(offset)/Width(z));
            return Blend(2.38f,4.8f,Abs(offset))*(.19f+h*.54f+.21f*Sin(offset*3+.62f*z));
        }

        static void Rill(Cut rock,float z,float x,float r,float length,float seed)
        {
            // Pool cut to the actual linear slope of each half-metre segment.
            // Avoid the lip of the pressure well, the pit and bridge approaches.
            int n=CeilToInt(length*5);
            for(int j=0;j<=n;j++){
                float v=j/(float)n;
                float chain=z+length*v;
                float spread=.012f+r*Sin(v*PI)*(.71f+.16f*Cos(seed+j*1.13f)+.08f*Sin(34*j));
                float run=x+.12f*Cos(seed+chain*1.32f)+.058f*Sin(chain*2.86f);
                float y=Lerp(Level(Floor(chain)),Level(Floor(chain)+1),Repeat(chain,1))+.004f;
                float middle=Centre(chain)+run;
                for(int i=-2;i<=2;i++){
                    float u=middle+i*spread*(Abs(i)==2?.67f:1);
                    int b=rock.Add(V(u,y,chain),u*.32f,.36f*chain);
                    if(i>-2&&j>0)rock.Quad(i==-1||i==2?Scree:Slip,b-6,b-1,b,b-5);
                }
            }
        }

        static float BandCentre(int zone,int segment)
        {
            float lower=segment==0&&zone==0?-17:segment*Length/4;
            float upper=(segment+1)*Length/4;
            if(zone==9)upper=Min(upper,163);
            return zone*Length+.5f*(lower+upper);
        }

        // An iterator owns its random stream for all four 42.5m sections.
        // Partial sections also keep their scratch storage exclusively until
        // publication, including when a camera jumps between distant zones.
        Cut workspace;
        System.Collections.IEnumerable Fractures(Transform root,int zone)
        {
            var random=new Rand(1345+zone*7919);
            float R(float lo,float hi)=>Lerp(lo,hi,(float)random.NextDouble());
            float z0=zone*Length;
            // Slice detail independently of collision. The direct light falls
            // below the rock's black point before a segment goes out of view.
            for(int segment=0;segment<4;segment++){
                float lower=segment==0&&zone==0?-17:segment*Length/4;
                float upper=(segment+1)*Length/4;
                if(zone==9)upper=Min(upper,163);
                var rock=workspace??new Cut(32768);
                workspace=null;
                rock.Clear();
                for(int sign=-1;sign<=1;sign+=2)
                for(float t=lower+R(.27f,1.84f);t<upper;t+=R(2.84f,5.67f)){
                    if((zone>0&&t<2.86f)||t>166)continue;
                    yield return null;
                    float z=z0+t,wide=Width(z),high=Crown(z);
                    bool span=Riven(zone)&&Abs(88-t)<16;
                    float toe=span?2.49f:zone==9&&t>145?4.25f:3.61f;
                    float depth=Min(wide-toe,R(.93f,3.57f));
                    if(depth<.41f)continue;
                    float pitch=.39f*Sin(2.37f*z);
                    float dip=sign*(.36f*Sin(z*.077f+zone)+.147f*Cos(.046f*z)+R(-.087f,.087f));
                    var baseP=Path(z,wide*sign);
                    float low=span?-2.16f:-.74f;
                    float height=R(.36f,.91f)*high;
                    var tint=random.Next(5)==0?Scour:Shale;
                    for(int j=0;j<12&&low<height;j++){
                        float h=R(.46f,1.53f)*(j%3==0?.56f:1);
                        float length=R(1.93f,3.93f);
                        float overhang=R(.66f,.99f)*depth;
                        float offset=R(-.64f,.64f);
                        var middle=baseP+V(.181f*Sin(j*7.53f),low+.43f*h+offset*dip,offset);
                        if(low>3)overhang+=.37f*Sin(j*3.76f);
                        var material=j%4==0?Bedrock:j%5==0?Flowstone:tint;
                        int anchor=rock.points.Count;
                        Bench(rock,material,middle,sign,length,h,overhang,dip,pitch,R(1,272));
                        if(low>1.8f&&j%4==1){
                            for(int i=0;i<4;i++){
                                float a=R(-.74f,.74f);
                                var lip=UnderLip(rock,anchor,length,a,.88f+.035f*Sin(i));
                                Dripstone(rock,lip,R(.036f,.143f),R(.26f,.925f),i*1.27f+t);
                            }
                        }
                        low+=h*R(.82f,1.12f);
                    }
                    var hook=baseP-sign*X*depth*.37f;
                    // Keep the middle 4.8 metres clear for the regulator, player
                    // and independent landing checks, including in the narrows.
                    Stop(root,hook+Y*(span?0:1.14f),V(depth*.87f,span?4.08f:3.31f,2.74f));
                    if(span)continue;
                    float broken=R(.53f,1.61f);
                    for(int j=0;j<12;j++){
                        float zz=z+R(-1.94f,1.94f);
                        float size=(j<3?R(.54f,1.06f):R(.09f,.47f))*broken;
                        float x=sign*Min(Width(zz)-.48f,Max(2.72f+size,wide-R(.19f,1.67f)*depth));
                        if(zone==3&&sign>0&&ByPump(zz-z0,3.42f+size))x=Max(4.61f+size,Abs(x));
                        if(zone==9&&t>146)x=sign*Max(3.71f+size,Abs(x));
                        if(sign<0&&Abs(t-(zone==4||zone==7?38:36))<4.51f)x=-Max(3.94f+size,Abs(x));
                        var p=Path(zz,x)+Y*(Foot(zz,x)-size*.14f);
                        rock.Chip(j%4==0?Flowstone:tint,p,V(size,size*R(.58f,1.28f),size*R(1,1.49f)),R(1,329),8,dip+.59f*Cos(j*9),true);
                    }
                    if(zone==0&&t<7||zone==9&&t>122)continue;
                    // A slab cut into the ceiling with small teeth at its seam.
                    // Bury the high edge so it cannot float below a higher vault.
                    float across=R(.09f,.84f)*wide;
                    float y=high*(.61f+.39f*Sqrt(1-across*across/(wide*wide)));
                    var crest=Path(z,sign*across)+Y*(y+.409f);
                    float pend=Min(y-4.03f,R(1.33f,2.51f));
                    if(pend<.52f)continue;
                    int edge=rock.points.Count;
                    float band=R(2.2f,4.71f);
                    Bench(rock,tint,crest,sign,band,pend*2.2f,wide*R(.19f,.44f),dip,pitch,t,true);
                    if(random.Next(3)==1)continue;
                    int count=random.Next(4,10);
                    for(int j=0;j<count;j++){
                        float dz=R(-.97f,.97f);
                        float tall=R(.43f,Min(3.91f,y-pend-3.53f));
                        var lip=UnderLip(rock,edge,band,dz,.71f+.126f*Cos(j*7.94f));
                        Dripstone(rock,lip,R(.149f,.357f),Max(.147f,Min(lip.y-baseP.y-3.38f,tall+.49f*pend)),t*10.93f+j);
                    }
                }
                // Wet shattered gravel gathers at the edge of the trodden
                // strip, leaving muddy water in the central shallow depressions.
                for(int j=0;j<132;j++){
                    if((j&31)==0)yield return null;
                    float t=R(lower,upper);
                    if((zone==0&&t<13)||Riven(zone)&&t>71&&t<105)continue;
                    float z=z0+t;
                    int sign=random.Next(2)==1?1:-1;
                    float x=sign*R(.26f,2.76f);
                    float size=R(.055f,.171f)*(.4f+.3f*Abs(x));
                    for(int q=0;q<5;q++){
                        float r=size*(q==0?1:R(.11f,.42f));
                        float xx=x+R(-.19f,.19f),zz=z+R(-.42f,.42f);
                        var p=Path(zz,xx)+Y*(Foot(zz,xx)+.003f);
                        var kind=q==0?Shale:q==2?Flowstone:Scree;
                        rock.Chip(kind,p,V(r,r*R(.184f,.48f),r*R(.74f,1.56f)),R(-11,293),q==0?6:4,.058f);
                    }
                    if(j%9==0&&t<163&&(!Riven(zone)||t<66||t>106))
                        Rill(rock,z,.48f*x,R(.072f,.43f),R(.714f,3.61f),j);
                }
                var label="Joints, washed shingle and calcite "+(segment+1);
                foreach(var step in Bake(root,rock,label,BandCentre(zone,segment)))yield return step;
                workspace=rock;
                rock=null;
                progress[zone]=segment+2;
                yield return null;
            }
        }
    }
}
