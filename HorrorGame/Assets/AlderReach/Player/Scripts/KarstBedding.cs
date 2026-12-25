using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;
using Rand=System.Random;

namespace Alder
{
    public sealed partial class Karst
    {
        // The rock wall and the crawlway are generated in separate batches.
        // Keep the wall behind each bend, even if the rest of the gallery
        // curves across it. The same points feed the art and solid hulls.
        static readonly List<Vector3>[] openings=SurveyOpenings();
        static List<Vector3>[] SurveyOpenings(){
            // Two refuges share the west wall of Storm Overflow.
            var banks=new List<Vector3>[Zones*2];
            for(int i=0;i<banks.Length;i++)banks[i]=new List<Vector3>(2);
            foreach(var (zone,metres,side,_) in CreationPassage.refuges)
                banks[zone*2+(side>0?1:0)].Add(Path(zone*Length+metres));
            return banks;
        }
        static Vector3 BesideOpening(Vector3 point,int side){
            foreach(var centre in openings[Sector(point.z)*2+(side>0?1:0)]){
                float along=(point.z-centre.z)*side;
                if(along< -3.6f||along>6.6f)continue;
                float h=point.y-centre.y;
                if(h<.12f||h>5.9f)continue;
                float reach=side*(point.x-centre.x);
                float recess=Max(0,DenDepth+3.68f-reach);
                float weight=Blend(-3.6f,-1.9f,along)*(1-Blend(4.95f,6.6f,along))
                    *Blend(.12f,1.23f,h)*(1-Blend(3.78f,5.9f,h));
                point.x+=side*weight*recess;
            }
            return point;
        }

        readonly List<(MeshRenderer draw,float z)> beds=new List<(MeshRenderer,float)>();
        // Every shelf follows the same sloping bedding and is cut by a second
        // family of steeper joints. The bituminous seams are recessed, so the
        // flashlight catches a chipped silver lip before it finds the next ledge.
        static void Bench(Cut c,FinishType k,Vector3 p,int sign,float half,float h,
                          float depth,float inclination,float pitch,float seed)
        {
            const int rows=6;
            float joint=.369f*Cos(seed*7.39f);
            float bite=.5f+.42f*Sin(seed);
            int cols=Clamp(CeilToInt(half*2.6f),5,10);
            int start=c.points.Count;
            bool reachable=false;
            for(int i=0;i<=cols;i++){
                float v=i/(float)cols;
                float length=half*(v*2-1);
                float ramp=inclination*length;
                float flaw=.71f*Sin(7.73f*i+seed)+.29f*Cos(4.34f*seed+2.76f*i);
                float turn=i==0||i==cols?.334f+.21f*flaw:1-.356f*Max(0,1-Abs(v-bite)*6);
                float width=depth*turn*(1+.16f*flaw+.08f*Cos(seed*15+i*3.18f));
                float warp=.128f*flaw+.156f*Cos(v*5.83f+seed);
                int region=Sector(p.z);
                float span=region==9?4.16f:3.03f;
                if(region==3&&sign>0&&ByPump(p.z+length-region*Length,2.71f))span=4.85f;
                if(sign<0&&Abs(p.z+length-(region*Length+(region==4||region==7?38:36)))<2.39f)span=3.81f;
                for(int j=0;j<rows;j++){
                    float lift=j switch{0=>-.58f,1=>-.52f,2=>-.35f,3=>.21f,4=>.38f,_=>.64f};
                    float notch=j switch{0=>-.82f,1=>.58f,2=>1.01f,3=>1.07f,4=>.64f,_=>-.77f};
                    float face=notch+pitch*lift*(j is 0 or 5?0:.74f)+.159f*Sin(seed+i*3.051f+j*7.67f);
                    // Splay the exposed end of each joint so upper and lower
                    // edges fracture at different depths along the wall.
                    float splay=(v-.5f)*Min(.74f,half*.31f);
                    float line=length+lift*joint*h+.09f*Sin(seed+7*i+3*j)+splay*(.74f-Abs(notch));
                    float y=ramp+h*(lift+warp+.067f*Cos(seed+3*i+2.58f*j));
                    float x=-face*width+.038f*Sin(seed+i+j*7);
                    Vector3 point=p+V(sign*x,y,line);
                    // Keep exposed joints behind the playable shoulders where
                    // a sharp bend cuts obliquely across a split stone.
                    float above=point.y-Level(point.z);
                    reachable|=above<5;
                    if(above<3.91f){
                        float off=Centre(point.z);
                        point.x=off+sign*Max(span,sign*(point.x-off));
                    }
                    // Length and height cancel on the underside if projected
                    // onto one plane. Unroll around the fracture instead. Row 2
                    // stays registered even when the shelf grows several metres.
                    int b=c.Add(BesideOpening(point,sign),line*.36f+seed*.167f,0);
                    if(j==0||i==0)continue;
                    var paint=j==1&&flaw>.26f?Scour:j==4&&Sin(seed*7+i*1.5f)>.89f?Flowstone:k;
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
                var nose=Vector3.zero;
                for(int j=0;j<rows;j++)nose+=c.points[start+q*rows+j];
                nose=nose*(1f/rows)+V(0,0,(q==0?-1:1)*(.056f+.22f*Abs(Sin(seed+q))));
                c.Add(nose,nose.x*.371f,nose.y*.371f);
                for(int j=0;j<=rows;j++){
                    var v=c.points[start+q*rows+j%rows];
                    c.Add(v,v.x*.371f,v.y*.371f);
                    if(j<1)continue;
                    if(outward)c.Tri(k,begin,begin+j,begin+j+1);
                    else c.Tri(k,begin,begin+j+1,begin+j);
                }
            }
            for(int i=0;i<cols;i++){
                int a=start+i*rows;
                if(sign>0)c.Quad(Bedrock,a,a+rows-1,a+2*rows-1,a+rows);
                else c.Quad(Bedrock,a,a+rows,a+2*rows-1,a+rows-1);
            }
            if(reachable)c.Block(start);
        }

        static bool ByPump(float t,float radius)=>
            Abs(t-22)<radius||Abs(t-51)<radius||Abs(t-65)<radius||Abs(t-114)<radius||Abs(t-144)<radius;

        // Anchor curtains to the actual lower edge of their shelf. Working
        // from the source triangle keeps the root buried on a steep joint.
        static Vector3 UnderLip(Cut c,int start,float half,float dz,float depth)
        {
            int cols=Clamp(CeilToInt(half*2.6f),5,10);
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
            int sides=length>1.3f?9:7;
            for(int j=0;j<=5;j++){
                float radius=j switch{0=>1.42f,1=>.76f,2=>.49f+.113f*Sin(seed),3=>.3f,4=>.121f,_=>.022f};
                float y=j switch{0=>-.26f,1=>.25f,2=>.41f,3=>.67f,4=>.89f,_=>1};
                for(int i=0;i<=sides;i++){
                    float theta=i*2*PI/sides;
                    float ripple=1+.286f*Sin(theta*3+seed)+.212f*Sin(j*3.66f+seed*3+theta*2);
                    float d=breadth*radius*ripple;
                    var v=crown+V(d*Cos(theta)+y*breadth*.29f*Cos(seed),-length*y,-d*Sin(theta));
                    int b=rock.Add(v,theta*breadth*.45f,y*.53f*length);
                    if(i==0||j==0)continue;
                    rock.Quad(j>=4?Calcite:j<2?Shale:Flowstone,b-sides-2,b-1,b,b-sides-1);
                }
            }
        }

        // Grounded spalls have a broad buried foot, rounded weathered
        // arrises and a fresh, flatter top. Give the broken face its own UVs.
        static void Talus(Cut c,FinishType k,Vector3 p,Vector3 half,float seed,float dip)
        {
            const int n=9;
            int start=c.points.Count;
            float skew=.237f*Cos(7.33f*seed);
            for(int i=0;i<=n;i++){
                float a=2*PI*i/n+seed;
                float rx=Cos(a),rz=-Sin(a);
                float r=.807f+.128f*Cos(seed*4.36f+a*3)+.079f*Sin(5*a-2*seed);
                for(int j=0;j<4;j++){
                    float width=j switch{0=>.86f,1=>1,2=>.79f,_=>.486f};
                    float lift=j switch{0=>-.86f,1=>.013f,2=>.583f,_=>.817f};
                    width*=r+.087f*Sin(3.57f*j+a*4);
                    float x=half.x*(width*rx+lift*skew);
                    float z=half.z*width*rz;
                    float y=half.y*(lift+.115f*Sin(3*a+j+seed))+z*dip*.56f;
                    int id=c.Add(p+V(x,y,z),seed+.409f*a*half.x,.356f*y);
                    if(i!=0&&j!=0)c.Quad(k,id-5,id-1,id,id-4);
                }
            }
            int apex=c.Add(p+Y*(.97f*half.y),.5f,.5f);
            for(int i=0;i<=n;i++){
                var point=c.points[start+4*i+3];
                int id=c.Add(point,.5f+.46f*(point.x-p.x),.5f+.46f*(point.z-p.z));
                if(i!=0)c.Tri(k,apex,id-1,id);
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
            var jointSet=new RoofJoints();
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
                    float toe=span?2.69f:zone==9&&t>145?4.25f:3.49f;
                    float depth=Min(wide-toe,R(1.17f,3.94f));
                    if(depth<.41f)continue;
                    float pitch=.54f*Sin(.212f*z+1.41f*sign)+R(-.175f,.175f);
                    float joint=PerlinNoise(57+z*.062f,19f+sign*7.79f);
                    float dip=sign*(.496f*Sin(z*.076f+zone)+.184f*Cos(.046f*z)+R(-.169f,.169f));
                    var baseP=Path(z,wide*sign);
                    float low=span?-2.16f:-.74f;
                    float height=R(.54f,1.13f)*high;
                    var tint=joint<.28f?Ironstone:joint>.553f?Bedrock:Shale;
                    // Massive beds grade into thin laminated shale. Opposing
                    // banks are cut by different joints, with a sharp step
                    // in both elevation and strike where the two sets meet.
                    float thickness=Clamp(.23f+joint*1.79f,.6f,1.8f);
                    float offset=R(-1.17f,1.17f);
                    int fault=random.Next(1,6);
                    for(int j=0;j<10&&low<height;j++){
                        if(j==fault){dip=R(-.78f,.86f);offset+=R(-1.16f,1.16f);}
                        float h=R(.94f,2.68f)*thickness;
                        if(j==fault-1||random.Next(6)==0)h*=.39f;
                        float length=R(1.51f,4.17f);
                        float overhang=R(.627f,1.154f)*depth;
                        offset=Clamp(offset+R(-.674f,.674f),-1.66f,1.66f);
                        var middle=baseP+V(.381f*Sin(j*7.53f),low+.43f*h+offset*dip,offset);
                        if(low>3)overhang+=.47f*Sin(j*3.76f);
                        var material=j==fault?Flowstone:random.Next(4)==0?Bedrock:tint;
                        int anchor=rock.points.Count;
                        Bench(rock,material,middle,sign,length,h,overhang,dip,pitch,R(1,272));
                        if(low>2.73f&&j==fault){
                            for(int i=0;i<5;i++){
                                float a=R(-.74f,.74f);
                                var lip=UnderLip(rock,anchor,length,a,.88f+.035f*Sin(i));
                                if(lip.y<baseP.y+2.1f)continue;
                                int tip=rock.points.Count;
                                Dripstone(rock,lip,R(.042f,.19f),R(.196f,1.032f),i*1.27f+t);
                                if(lip.y<baseP.y+5)rock.Block(tip);
                            }
                        }
                        low+=h*R(.747f,1.082f);
                    }
                    if(span)continue;
                    float broken=R(.58f,1.48f);
                    for(int j=0;j<12;j++){
                        float zz=z+R(-1.94f,1.94f);
                        float size=(j<3?R(.54f,1.06f):R(.09f,.47f))*broken;
                        float x=sign*Max(2.97f+size,Min(Width(zz)-.32f,wide-R(.19f,1.67f)*depth));
                        if(zone==3&&sign>0&&ByPump(zz-z0,3.42f+size))x=Max(4.61f+size,Abs(x));
                        if(zone==9&&t>146)x=sign*Max(3.71f+size,Abs(x));
                        if(sign<0&&Abs(t-(zone==4||zone==7?38:36))<4.51f)x=-Max(3.94f+size,Abs(x));
                        var p=Path(zz,x)+Y*(Foot(zz,x)-size*.177f);
                        var kind=j%4==0?Flowstone:tint;
                        var half=V(size,size*R(.54f,1.31f),size*R(.72f,1.31f));
                        int first=rock.points.Count;
                        if(j<4)Talus(rock,kind,p,half,R(1,327),dip);
                        else rock.Chip(kind,p,half,R(1,329),7,dip*.43f+.32f*Cos(j*9),true);
                        // On a bend, the long axis of a spall can project well
                        // past its foot. Keep both the art and its collider
                        // clear of the main aisle and the hunters' den doors.
                        for(int i=first;i<rock.points.Count;i++){
                            var vertex=rock.points[i];
                            float off=Centre(vertex.z);
                            vertex.x=off+sign*Max(2.55f,sign*(vertex.x-off));
                            rock.points[i]=BesideOpening(vertex,sign);
                        }
                        if(half.y>=.13f)rock.Block(first,kind);
                    }
                }
                foreach(var step in jointSet.Place(rock,z0+lower,z0+upper))yield return step;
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
