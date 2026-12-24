using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        // Cross sections close around +Z. Their inner faces are visible from
        // below and form a continuous non-convex collider through every portal.
        MeshRenderer Hull(Transform root,int zone)
        {
            var shell=new Cut(16400);
            const int bed=20,side=10,roof=24,perimeter=bed+2*side+roof;
            int begin=zone==0?-19:zone*(int)Length;
            int finish=(zone+1)*(int)Length+(zone==9?76:0);
            for(int row=begin;row<=finish;row++){
                float z=row;
                float x=Centre(z);
                float width=Width(z),rise=Crown(z);
                float y=Level(z);
                float pit=Riven(zone)?Blend(75,76,z-begin)*(1-Blend(100,101,z-begin)):0;
                float rFloor=y-pit*Drop;
                int rowStart=shell.points.Count;
                void Stitch(Vector3 v,FinishType finishType,int column)
                {
                    // The old arc-length unwrap stretched a limestone crack into a
                    // metre-wide diagonal when a boulder on the same ring moved.
                    // Use the fixed survey frame for the bed, wall and crown.
                    bool east=column>bed&&column<=bed+side;
                    bool west=column>bed+side+roof;
                    bool wall=east||west;
                    float u=wall?(east?v.y:-v.y):v.x;
                    float skew=wall?(.21f*z+.16f*Sin(.13f*z)):0;
                    int j=shell.Add(v,(u+skew)*(wall?.48f:.32f),z*(wall?.268f:.36f));
                    if(row==begin||column==0)return;
                    // The viewing shaft cuts right through the crown. There is
                    // no sky card sitting below the ceiling to hide the seam.
                    if(row> -2&&row<=2&&column>bed+side+11&&column<=bed+side+13)return;
                    shell.Quad(finishType,j-2-perimeter,j-1,j,j-1-perimeter);
                }
                for(int i=0;i<=bed;i++){
                    float h=2f*i/bed-1;
                    float localX=h*width;
                    float rough=Blend(2.38f,4.8f,Abs(localX))*(1-pit);
                    float drape=rough*(.19f+Abs(h)*.54f+.21f*Sin(localX*3+.62f*z));
                    if(i==0||i==bed)drape=0;
                    Stitch(V(x+localX,rFloor+drape,z),Scree,i);
                }
                // Smooth shoulders meet ledged, displaced stratigraphy. Avoid
                // lateral drift at both the crown seam and the pit floor.
                Vector3 Shoulder(float sign,int j)
                {
                    float t=j/(float)side;
                    float yp=Lerp(rFloor,y+rise*.61f,t);
                    float f=t*(1-t)*4;
                    float joint=yp+sign*(.347f*z+1.3f*Sin(.053f*z));
                    float layer=Repeat(joint*.71f,1);
                    float facet=PerlinNoise(z*.523f+sign*157,yp*.84f+32);
                    float bulge=f*(.73f*layer+.41f*Cos(joint*.98f)+1.31f*(facet-.5f));
                    yp+=f*.261f*Sin(24.38f*j+z*.79f);
                    return V(x+sign*(width+bulge),yp,z);
                }
                for(int j=1;j<=side;j++)
                    Stitch(Shoulder(1,j),Shale,bed+j);
                for(int j=1;j<=roof;j++){
                    float a=j*PI/roof;
                    float span=width*Cos(a);
                    if(row>=-2&&row<=2&&Abs(j-12)<=1){
                        float extent=Abs(row)==2?1.39f:2.06f;
                        span=(12-j)*extent;
                    }
                    float grain=span+.28f*z+.46f*Sin(.62f*z);
                    float noise=Sin(a)*(.62f*Cos(grain*1.54f)+.31f*Sin(grain*3.69f)
                                      +.76f*(PerlinNoise(grain*.83f,z*.39f)-.53f));
                    float top=y+rise*(.61f+.39f*Sin(a))+noise;
                    if(row>=-2&&row<=2&&Abs(j-12)<=1)top=20;
                    Stitch(V(x+span,top,z),Shale,bed+side+j);
                }
                for(int j=1;j<=side;j++)
                    Stitch(Shoulder(-1,side-j),Shale,bed+side+roof+j);
                if((zone==0&&row==begin)||(zone==9&&row==finish)){
                    // Place the cap after the last row to keep row strides fixed.
                    capRows[zone==0?0:1]=rowStart;
                }
            }
            if(zone==0||zone==9)
            {
                int rowStart=capRows[zone==0?0:1];
                float z=zone==0?begin:finish;
                var middle=Path(z)+Y*(.32f*Crown(z));
                for(int j=0;j<perimeter;j++){
                    var a=shell.points[rowStart+j];var b=shell.points[rowStart+j+1];
                    int s=shell.Add(a,a.x*.38f,a.y*.38f);
                    shell.Add(b,b.x*.38f,b.y*.38f);shell.Add(middle,middle.x*.38f,middle.y*.38f);
                    if(zone==0)shell.Tri(Shale,s,s+1,s+2);else shell.Tri(Shale,s+1,s,s+2);
                }
            }
            return Cast(root,shell,"Basin and undercut limestone",true);
        }
        readonly int[] capRows=new int[2];

        void Shaft(Cut stone)
        {
            // Eight edges at the spalled rock opening transition to a bored
            // circular throat. Surface weather remains visible at the top.
            const int n=32;
            for(int h=0;h<=12;h++){
                float y=19.73f+h*1.91f;
                float thickness=1.43f+.063f*Sin(h*7.1f);
                for(int j=0;j<=n;j++){
                    float a=2*PI*j/n;
                    float dx=Cos(a),dz=Sin(a);
                    float d=Lerp(1.875f+.087f*Sin(7*a),thickness,Blend(0,2,h));
                    int i=stone.Add(V(dx*d,y,dz*d),a*.48f,y*.56f);
                    if(j>0&&h>0)stone.Quad(h<4?Flowstone:Concrete,i-n-2,i-n-1,i,i-1);
                }
                if(h>0&&h%3==0)stone.Ring(Steel,Y*y,Y,thickness,.067f,24);
            }
            // Water has scalloped the underside of the rock around the bore.
            for(int j=0;j<31;j++){
                float a=2*PI*j/31;
                float d=2.21f+.12f*Sin(13*a);
                var lip=V(d*Cos(a),20.16f+.23f*Sin(9*a),d*Sin(a));
                stone.Chip(j%5==2?Flowstone:Shale,lip,V(.91f,.79f+.26f*Sin(2.27f*j),1.16f),j,8,.21f,true);
                if(j%3==0)Dripstone(stone,lip,.25f,.75f+Abs(Sin(1.86f*j)),j);
            }
            for(int j=0;j<13;j++){
                var p=V(1.29f,24.6f+j*.58f,-.22f);stone.Pipe(Rust,p,p+.44f*Z,.027f,7);
            }
        }

        // The metal hollow has a 3.68 metre opening. The static cheeks and
        // the leaf are separate so collision and graphics rise together.
        void Bulkhead(Transform root,int i)
        {
            var p=Path((i+1)*Length);
            var wall=new Cut();
            var door=new Cut();
            var leaf=shutters[i]=Child(root,"Counterbalanced flood leaf");
            foreach(int side in new[]{-1,1}){
                Vector3 right=X*side;
                var cheek=p+right*(Sill+3.1f)+Y*1.5f;
                wall.Box(Concrete,cheek,V(6.2f,5.4f,1.02f));
                Stop(root,cheek,V(6.2f,5.4f,1.02f));
                var jamb=p+right*(Sill+.16f)+1.58f*Y;
                wall.Box(Steel,jamb,V(.31f,3.58f,1.36f));
                wall.Box(Rust,jamb-.706f*Z,V(.21f,3.39f,.086f));
                wall.Box(Ochre,jamb-.756f*Z,V(.084f,3.19f,.023f));
                for(int j=0;j<6;j++){
                    var bolt=jamb+Y*(j*.52f-1.28f)-Z*.787f;
                    wall.Pipe(Steel,bolt,bolt-Z*.058f,.058f,6);
                }
                for(int j=0;j<4;j++){
                    var stripe=jamb+Y*(j*.20f-.3f)-Z*.81f;
                    wall.Box(Coal,stripe,V(.243f,.084f,.016f),Quaternion.Euler(0,0,-side*32));
                }
            }
            var lintel=p+Y*10.86f;
            wall.Box(Concrete,lintel,V(16,15.46f,1.04f));
            Stop(root,lintel,V(16,15.46f,1.04f));
            wall.Box(Rust,p+3.2f*Y,V(4.84f,.28f,1.44f));
            wall.Box(Coal,p+3.62f*Y-.57f*Z,V(2.9f,.59f,.15f));
            // A punched scale above every gate shows depth without a HUD.
            for(int j=0;j<10;j++)
                wall.Box(j<=i?Amber:Steel,p+3.62f*Y-.67f*Z+X*((j-4.5f)*.268f),V(.088f,.263f,.059f));
            var centre=p+1.5f*Y;
            door.Box(Steel,centre,V(Sill*2+.045f,3.29f,.236f));
            Stop(leaf,centre,V(Sill*2+.045f,3.29f,.236f));
            for(int j=0;j<8;j++){
                var beam=centre+(j-3.5f)*.389f*Y;
                door.Box(Rust,beam,V(3.73f,.081f,.354f));
                for(int k=-1;k<=1;k++)
                    door.Pipe(Steel,beam+X*k*1.7f-Z*.182f,beam+X*k*1.7f-Z*.226f,.042f,6);
            }
            for(int j=-1;j<=1;j+=2)
                door.Beam(Steel,p+Y*.09f+X*j*1.64f-Z*.22f,p+Y*3.03f-X*j*1.64f-Z*.22f,.153f,.068f);
            var hub=centre-.28f*Z;
            door.Pipe(Rust,hub,hub-.26f*Z,.141f,12);
            door.Ring(Ochre,hub-.29f*Z,Z,.41f,.039f,24);
            for(int j=0;j<5;j++){
                float a=j*PI*.4f;
                door.Pipe(Ochre,hub-Z*.24f,hub-Z*.29f+.41f*(X*Cos(a)+Y*Sin(a)),.023f,7);
            }
            // Both sides share the same anchor pattern and lengthwise drain.
            for(int s=-1;s<=1;s+=2){
                var side=p+X*s*2.79f-Z*.57f;
                wall.Box(Scour,side+Y*.246f,V(1.29f,.66f,.16f));
                wall.Box(Rust,side+X*s*.39f+Y*2.39f,V(.126f,5.42f,.151f));
                for(int k=0;k<4;k++){
                    var stud=side+Y*(.63f+k*.91f);
                    wall.Box(Steel,stud+X*s*.39f,V(.26f,.13f,.244f));
                    wall.Pipe(Copper,stud+X*s*.39f,stud+X*s*.39f-Z*.164f,.047f,6);
                }
                wall.Pipe(Rust,side+Y*.23f,side+3.48f*Y,.081f,9);
                wall.Pipe(Steel,side+Y*3.48f,side+Y*3.48f-X*s*1.12f,.086f,9);
                wall.Box(Rust,side+Y*1.6f,V(.43f,.64f,.31f));
                for(int k=0;k<7;k++)
                    wall.Box(Coal,side+Y*(1.4f+.061f*k)-Z*.17f,V(.27f,.022f,.027f));
                for(int k=0;k<9;k++){
                    var scar=p+X*s*(2.29f+.221f*k)-Z*.53f;
                    float height=.13f+.11f*Sin(11*k+i);
                    wall.Box(Scour,scar+Y*(3.08f-height),V(.063f,height*2,.036f));
                }
            }
            // Runoff from leaking bearings has stained each gate differently.
            var rust=new System.Random(i*217+124);
            for(int n=0;n<59;n++){
                float cross=(n%2==0?1:-1)*(2.05f+(float)rust.NextDouble()*2.85f);
                var seam=p+X*cross+Y*(3.8f+(float)rust.NextDouble())-Z*.526f;
                float run=.21f+3.66f*Pow((float)rust.NextDouble(),2);
                var edge=X*(.016f+.18f*(float)rust.NextDouble());
                wall.Face(n%4==1?Scour:Wash,seam-edge,seam+edge,seam+edge*.3f-run*Y,seam-edge*.07f-run*Y);
            }
            Cast(root,wall,"Concrete springers and bore indicators");
            Cast(leaf,door,"Dogged steel plate");
        }

        // Fore and aft aprons overlap their rock lips by a metre. The gaps are
        // shorter than a full stride jump and long enough to require takeoff.
        public static float GapStart(int zone,int jump)=>zone*Length+78+jump*7;
        public static float GapWidth(int zone,int jump)=>1.62f+.112f*jump+.025f*zone;
        void BrokenSpan(Transform root,int zone)
        {
            var span=new Cut();
            float z0=zone*Length;
            float start=z0+74;
            for(int j=0;j<4;j++){
                float stop=j==3?z0+102:GapStart(zone,j);
                var centre=Path((start+stop)*.5f);
                float deckWidth=zone==1?3.2f:zone==3?3.7f:zone==6?2.96f:3.08f;
                float half=deckWidth*.5f;
                var apron=centre-Y*.12f;
                Stop(root,apron,V(deckWidth,.28f,stop-start));
                var material=zone==1?Oak:zone==6?Shale:Pitch;
                int boards=CeilToInt((stop-start)/(zone==1?.29f:.74f));
                float pitch=(stop-start)/boards;
                for(int k=0;k<boards;k++){
                    var beam=Path(start+pitch*(k+.5f));
                    span.Box(material,beam-Y*.071f,V(deckWidth+.037f*Sin(k*24),.178f,pitch-.017f));
                    for(int flake=0;flake<6;flake++){
                        float seed=zone*127+j*48+k*11+flake;
                        var fleck=beam+V((half-.118f)*Sin(41.89f*seed),.02f,.26f*pitch*Cos(seed*2.41f));
                        span.Chip(flake%2==1?Scour:Rust,fleck,V(.039f,.013f,.042f),seed,4);
                    }
                    for(int sign=-1;sign<=1;sign+=2){
                        var nail=beam+sign*X*(half-.18f);
                        span.Pipe(k%4==0?Copper:Steel,nail,nail+Y*.034f,.029f,6);
                    }
                }
                for(int sign=-1;sign<=1;sign+=2){
                    var end=centre+sign*Z*((stop-start)*.5f-.099f);
                    span.Box(Ochre,end+Y*.028f,V(deckWidth,.014f,.163f));
                    for(int patch=0;patch<39;patch++){
                        float seed=j*572+patch*2.41f+sign*37;
                        float x=(half-.06f)*Sin(seed*14),z=.069f*Cos(seed*13);
                        var mark=end+V(x,.036f,z);
                        float w=.015f+.031f*Abs(Sin(seed*7));
                        span.Face(patch%3==0?Rust:Pitch,mark-X*w,mark+w*Z,mark+X*w*.84f,mark-Z*w*.34f);
                    }
                    var girder=centre+sign*X*(half-.33f)-Y*.261f;
                    span.Box(Rust,girder,V(.12f,.21f,stop-start));
                    var pillar=centre+X*sign*(half-.41f);
                    span.Pipe(Concrete,pillar-5*Y,pillar-.38f*Y,.27f,12);
                    span.Pipe(Rust,pillar-Y*.59f,pillar-Y*.33f,.37f,12);
                }
                start=stop+GapWidth(zone,j);
            }
            // Three intermediate jumps. Leave deck edges completely open.
            Cast(root,span,"Broken inspection walk");
            var water=Path(zone*Length+88)-Y*(Drop-.68f);
            Water(art[zone],water,11,26);
        }
    }
}
