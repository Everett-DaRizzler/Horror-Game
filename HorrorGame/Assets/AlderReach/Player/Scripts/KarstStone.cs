using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        // A surveyed section has two independently eroded shoulders and an
        // offset ridge. Its high side changes gradually down the valley.
        // The asymmetric section also provides the attachment surface for
        // suspended slabs. It never depends on when a band was streamed in.
        readonly struct Section
        {
            public readonly float z,x,y,rise,width,left,right,west,east;
            readonly float crease,slope,low,iron,top,style;
            public Section(float z)
            {
                this.z=z;
                x=Centre(z);y=Level(z);width=Width(z);rise=Crown(z);
                iron=Sector(z)==9?Iron(z):0;
                float bias=Sin(z*.104f)+.59f*Sin(z*.221f+.37f);
                float drift=.164f*width*(.77f*Sin(.17f*z)+.29f*Cos(.381f*z));
                float pinch=.41f*Cos(z*.47f)+.22f*Sin(z*.981f);
                left=Max(3.96f,width-drift+.78f*pinch);
                right=Max(3.96f,width+drift-.89f*pinch);
                west=Max(4.07f,rise*(.57f-.113f*bias));
                east=Max(4.07f,rise*(.639f+.138f*bias));
                crease=width*(.263f*Sin(z*.106f)+.15f*Sin(z*.219f+6));
                slope=.153f*Sin(z*.098f+.55f);
                low=6.17f+.44f*Sin(z*.159f);
                top=rise*(1.071f+.089f*Sin(z*.138f+.78f));
                style=.49f+.43f*Sin(z*.087f);
            }

            public float Roof(float offset)
            {
                bool towardEast=offset>crease;
                float far=towardEast?right:-left;
                float t=Clamp01((offset-crease)/(far-crease));
                float side=towardEast?east:west;
                // Angular fracture line, offset pocket and dissolved fluting.
                float s=offset+.283f*z;
                float seam=Abs(Repeat(s*.231f+.16f*Sin(z*.255f),1)-.5f);
                float gouge=1.46f*Max(0,1-9*seam);
                float rock=(PerlinNoise(80+s*.52f,72+.327f*z)-.46f)*1.57f;
                float block=.42f*Sin(s*2.16f-z*.31f)+.19f*Sin(z*3.23f+offset);
                float profile=Lerp(t,t*t*t,style);
                float height=Lerp(top,side,profile)+(1-t*t)*(gouge+rock+block+slope*offset);
                return y+Max(Lerp(4.03f,low,1-Blend(1.12f,3.83f,Abs(offset)))+.35f*iron,height);
            }
        }

        // The floor and both walls share physical edges. Each turn gets a
        // separate UV chart so a high arch cannot stretch the side textures.
        MeshRenderer Hull(Transform root,int zone)
        {
            const int bed=20,side=10,roof=24;
            const int stride=bed+2*side+roof+4;
            int begin=zone==0?-19:zone*(int)Length;
            int finish=(zone+1)*(int)Length+(zone==9?76:0);
            var shell=new Cut(stride*(finish-begin+1)+stride*3);
            for(int row=begin;row<=finish;row++){
                float z=row;
                var profile=new Section(z);
                float x=profile.x,y=profile.y,width=profile.width;
                float pit=Riven(zone)?Blend(75,76,z-begin)*(1-Blend(100,101,z-begin)):0;
                float rFloor=y-pit*Drop;
                int rowStart=shell.points.Count;
                void Stitch(Vector3 p,FinishType k,int column,float u,float v,bool cut=false)
                {
                    int i=shell.Add(p,u,v);
                    if(row==begin||column==0||cut)return;
                    shell.Quad(k,i-1-stride,i-1,i,i-stride);
                }
                for(int i=0;i<=bed;i++){
                    float h=2f*i/bed-1;
                    float localX=h*width;
                    float rough=Blend(2.38f,4.8f,Abs(localX))*(1-pit);
                    float drape=rough*(.19f+Abs(h)*.54f+.21f*Sin(localX*3+.62f*z));
                    if(i==0||i==bed)drape=0;
                    Stitch(V(x+localX,rFloor+drape,z),Scree,i,(x+localX)*.32f,z*.36f);
                }
                void Flank(int sign)
                {
                    float extent=sign==1?profile.right:profile.left;
                    float shoulder=profile.Roof(extent*sign);
                    float dip=.373f*z+1.38f*Sin(z*.121f);
                    float seam=.94f*Sin(z*.367f+sign*3.48f);
                    for(int j=0;j<=side;j++){
                        float t=sign==1?j/(float)side:(side-j)/(float)side;
                        float f=t*(1-t)*4;
                        float yp=Lerp(rFloor,shoulder,t);
                        float joint=yp+sign*dip;
                        float ledge=Repeat(.515f*joint,1)-.28f;
                        float cut=PerlinNoise(z*.43f+sign*173,yp*.627f+91)-.49f;
                        float inner=Lerp(width,extent,t);
                        float off=inner+f*(.93f*ledge+.596f*Cos(joint*1.28f)+.64f*seam+1.55f*cut);
                        yp+=f*.143f*Sin(j*27.31f+.68f*z);
                        var p=V(x+sign*Max(3.87f,off),yp,z);
                        if(t>0&&t<1)p=BesideOpening(p,sign);
                        Stitch(p,Bedrock,j,.382f*yp,.32f*z+sign*.109f*yp);
                    }
                }
                Flank(1);
                for(int j=0;j<=roof;j++){
                    float t=1-2*j/(float)roof;
                    float d=t*(t>0?profile.right:profile.left);
                    bool bore=Abs(row)<=2&&Abs(j-12)<=1;
                    if(bore)d=(12-j)*(Abs(row)==2?1.39f:2.06f);
                    float top=bore?20:profile.Roof(d);
                    // Real opening right through the lining.
                    bool hole=row> -2&&row<=2&&(j==12||j==13);
                    Stitch(V(x+d,top,z),Bedrock,j,(x+d)*.352f,z*.345f,hole);
                }
                Flank(-1);
                if((zone==0&&row==begin)||(zone==9&&row==finish)){
                    // Cap vertices are appended after all sections below.
                    capRows[zone==0?0:1]=rowStart;
                }
            }
            if(zone==0||zone==9){
                int rowStart=capRows[zone==0?0:1];
                float z=zone==0?begin:finish;
                var middle=Path(z)+Y*(.32f*Crown(z));
                for(int j=0;j<stride-1;j++){
                    if(j==bed||j==bed+side+1||j==bed+side+roof+2)continue;
                    var a=shell.points[rowStart+j];var b=shell.points[rowStart+j+1];
                    int s=shell.Add(a,a.x*.38f,a.y*.38f);
                    shell.Add(b,b.x*.38f,b.y*.38f);shell.Add(middle,middle.x*.38f,middle.y*.38f);
                    if(zone==0)shell.Tri(Bedrock,s,s+1,s+2);else shell.Tri(Bedrock,s+1,s,s+2);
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
                Stop(root,jamb-.09f*Z,V(.31f,3.58f,1.54f));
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
            // The wheel projects half a metre into the player's view. It
            // travels with the moving leaf, clear of the open doorway.
            Stop(leaf,hub-.09f*Z,V(.85f,.85f,.49f));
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
                    Stop(root,pillar-2.67f*Y,V(.54f,4.66f,.54f));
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
