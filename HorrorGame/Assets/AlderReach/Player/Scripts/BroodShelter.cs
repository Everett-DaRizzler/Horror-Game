using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        internal const float DenDepth=1.86f,Lip=1.53f;

        // The crawlway turns through a quarter circle. Both the rock and
        // the retreat use the same arc length, measured from the den floor.
        internal static Vector3 Cleft(int side,float run,out float yaw)
        {
            const float start=1.36f,radius=1.04f;
            float bend=Clamp((run-start)/radius,0,PI*.5f);
            float along=Min(run,start)+radius*Sin(bend);
            float across=radius*(1-Cos(bend))+Max(0,run-start-radius*PI*.5f);
            yaw=side*90-bend*Rad2Deg;
            return side*V(along,0,across);
        }

        // Two broken beds share a dipping fault. The split narrows to a
        // hairline at either end, with a missing slab in the upper bed.
        // Keep a flat purchase under both hands on the middle of the sill.
        static Vector2 SplitEdge(int j,float seed)
        {
            int step=8-Abs(16-j);
            int n=Abs(step);
            float sign=step<=0?1:-1;
            float fault=Sin(seed*1.34f)>0?1:-1;
            float grain=Sin(seed*1.61f+17.31f*j);
            float reach=1.36f+.54f*Abs(Cos(seed*3.78f+sign));
            float u=n switch{0=>0,1=>.197f,2=>.37f,3=>.549f,4=>.69f,
                5=>.812f,6=>.986f,7=>Lerp(1,reach,.46f),_=>reach};
            float x=sign*u+grain*(n==0?.053f:.047f);
            float slope=fault*(.37f+.31f*Abs(Sin(seed*1.17f)));
            float shear=slope*x;
            int cleave=RoundToInt(4.18f*Sin(seed*5.63f));
            float y;
            if(n==8)y=shear;
            else if(j<16){
                float chip=Max(0,1-.36f*Abs(step-cleave));
                float rise=.31f+.54f*Abs(Cos(seed*.67f));
                y=n switch{7=>.081f,6=>.21f,5=>.58f,4=>.82f,_=>.981f};
                y+=rise*chip*chip+grain*(n==7?.042f:.107f)+shear*Min(1,n*.206f);
                if(n<=3)y=Max(.924f,y);
            }else{
                y=n switch{7=>-.11f,6=>-.26f,5=>-.67f,4=>-.883f,_=>-.94f};
                y+=shear*Blend(3,6,n)+grain*(n<=3?.027f:.092f);
            }
            return new Vector2(x,y);
        }

        // A broken limestone shelf with a narrow, dogleg opening above it.
        // The back of the bend hides the trailing feet before retirement.
        static void Fissure(Cut cut,Vector3 home,int side,float seed)
        {
            const int facets=32;
            const int end=14;
            int start=cut.points.Count;
            for(int i=0;i<=end;i++){
                float run=i switch{0=>3.68f,1=>1.74f,2=>.96f,3=>.71f,4=>.81f,
                    _=>i==end?5.18f:1.21f+(i-5)*.29f};
                var mid=home+Y*(Lip+.94f);
                float width=.745f,height=.94f,yaw=side*90;
                if(i<4){
                    mid+=side*X*run;
                    width=i switch{0=>4.06f,1=>3.21f,2=>2.24f,_=>1.16f};
                    height=i switch{0=>4.51f,1=>3.71f,2=>3.29f,_=>1.15f};
                    if(i<2)mid+=side*Z*(i==0?1.65f:.76f);
                    if(i<=2)mid-=Y*.39f;
                }else mid+=Cleft(side,run,out yaw);
                var rot=Quaternion.Euler(0,yaw,0);
                for(int j=0;j<facets;j++){
                    float a=j*(2*PI/facets);
                    float grain=Sin(seed+11.31f*j+.617f*i);
                    float radii=1+(i<3?.121f:.052f)*grain;
                    float fracture=(i<4?.139f:.045f)*Cos(seed*.41f+1.27f*j+i);
                    float y=Sin(a);
                    var edge=new Vector2(width*Cos(a)*radii-.078f*y,height*y*radii);
                    if(i is >=2 and <=5){
                        var fault=SplitEdge(j,seed);
                        if(i==2)edge=Vector2.Lerp(edge,fault*1.37f,.43f);
                        if(i==3)edge=fault*(1.11f+.063f*grain);
                        if(i==4)edge=fault;
                        if(i==5)edge=Vector2.Lerp(edge,fault,.48f);
                        if(i==4)fracture+=.072f*grain;
                    }
                    var p=mid+rot*V(-edge.x,edge.y,fracture);
                    cut.Add(p,j*.23f,i*.32f);
                }
            }
            for(int i=1;i<=end;i++)
            for(int j=0;j<facets;j++){
                int k=start+i*facets+j,n=start+i*facets+(j+1)%facets;
                var rock=i>=7?Coal:i>=5?Scour:i==4&&Sin(j*2.71f+seed)>.46f?Flowstone:Shale;
                // Split the normals over the chiselled fracture planes.
                // Further inside, the stone has been smoothed by seepage.
                if(i is >=2 and <=5)
                    cut.Face(rock,cut.points[k-facets],cut.points[n-facets],cut.points[n],cut.points[k]);
                else cut.Quad(rock,k-facets,n-facets,n,k);
            }
            for(int j=1;j<facets-1;j++){
                cut.Tri(Shale,start,start+j+1,start+j);
                int cap=start+end*facets;
                cut.Tri(Coal,cap,cap+j,cap+j+1);
            }
            for(int bed=0;bed<4;bed++)
            for(int j=-4;j<=4;j++){
                float q=seed+bed*8.43f+j*3.71f;
                if(Sin(3.2f*q)<-.48f)continue;
                float offset=j*.24f+.07f*Cos(9*q);
                float dip=.122f*Sin(1.34f*seed);
                float lift=.29f+bed*.328f+.051f*Sin(q)+offset*dip;
                var ridge=home+X*(side*(.806f+.082f*Cos(q)))+Z*offset+Y*lift;
                var size=V(.214f,.103f+.054f*Sin(q*.87f),.293f+.127f*Cos(q*.66f));
                cut.Chip(Cos(5*q)>.73f?Flowstone:Shale,ridge,size,q,7,dip,true);
            }
        }

        // Part of the cave, just like the pump housings. Rail, masonry and
        // shelter colliders stay physical when distant draw calls turn off.
        internal MeshRenderer Blind(int zone,int metres,int side,int kind)
        {
            if(!live)return null;
            var root=Child(transform,"Abandoned service bay");
            var cut=new Cut(1600);
            float z=zone*Length+metres;
            var p=Path(z);
            var outwards=side*X;
            float seed=metres+zone*73;
            Fissure(cut,p+outwards*DenDepth,side,seed);
            if(kind==2){
                // A real drip rail runs from the chain hangers to the aisle.
                // The inverted hunter can traverse the underside to dismount.
                var rail=p+Y*4.39f;
                cut.Box(Rust,rail,V(5.65f,.21f,.38f));
                for(int s=-1;s<=1;s+=2){
                    var hanger=rail+s*2.53f*X;
                    cut.Beam(Steel,hanger,hanger+Y*(Crown(z)-3.2f),.105f,.105f);
                    cut.Beam(Rust,hanger+Y*1.04f,hanger-s*.93f*X,.07f,.083f);
                    cut.Box(Steel,hanger,V(.33f,.42f,.47f));
                    for(int k=-1;k<=1;k+=2){
                        var pin=hanger+Y*.126f*k;
                        cut.Pipe(Steel,pin-Z*.259f,pin+Z*.261f,.041f,7);
                    }
                }
                for(int k=0;k<5;k++){
                    var hook=rail+outwards*(.15f+.437f*k);
                    cut.Box(Steel,hook,V(.085f,.3f,.433f));
                    cut.Ring(Rust,hook-Y*.23f,Z,.113f,.02f,12);
                }
                // Damp white deposits on the floor beneath the line.
                for(int k=0;k<31;k++){
                    var dribble=Path(z+.32f*Sin(k+seed),side*(1.04f+.98f*Cos(17.3f*k)));
                    cut.Nodule(Salt,dribble,V(.064f,.021f,.036f),k+seed,5);
                }
            }else{
                // The aisle side is open. A figure in the recess can be seen
                // around either baffle as it steps out from behind it.
                for(int j=-1;j<=1;j+=2){
                    int first=cut.points.Count;
                    float dz=j*1.18f;
                    var foot=p+1.96f*outwards+Z*dz+Y*(Level(z+dz)-p.y);
                    float height=2.69f+.22f*Sin(seed+j);
                    if(kind==0){
                        // Angled fault scar with a calcite apron and small
                        // drip flutes that split before reaching the floor.
                        cut.Nodule(Shale,foot+Y*(height*.40f)+outwards*.18f,V(.89f,height*.72f,.415f),seed+j,13,.18f,9);
                        for(int k=-3;k<=4;k++){
                            float x=k*.193f;
                            float extent=height*(.68f+.19f*Cos(5*k+seed)+.122f*Sin(k*.63f));
                            var vein=foot+Y*(extent*.374f)+outwards*x+Z*j*(.278f+.082f*Cos(seed+3*k));
                            cut.Nodule(k%3==0?Flowstone:Shale,vein,V(.16f+.054f*Cos(k),extent*.68f,.16f),seed+2.4f*k,9,.19f,7);
                            var drip=vein+Z*.125f*j;
                            cut.Pipe(Flowstone,drip,drip+Y*(.57f*extent),.047f,7,.009f);
                        }
                        for(int k=0;k<23;k++){
                            float size=.035f+.19f*Pow(.5f+.5f*Sin(k*4.1f+seed),3);
                            var chip=foot+outwards*.71f*Sin(3*k)+Z*j*(.43f+.16f*Cos(6.3f+seed+k));
                            cut.Chip(Shale,chip+Y*(size*.1f),V(size,size*.9f,size*.77f),seed+k,7,.1f,true);
                        }
                    }else{
                        // Ragged galvanised screen with a gap beneath the cap.
                        for(int i=-1;i<=1;i+=2){
                            var post=foot+outwards*i*.666f;
                            cut.Beam(Rust,post-Y*.44f,post+Y*(height+.21f),.093f,.093f);
                            cut.Box(Steel,post+Y*.102f,V(.22f,.176f,.23f));
                        }
                        for(int i=0;i<11;i++){
                            var slat=foot+outwards*(i-5)*.118f;
                            var top=slat+Y*(height-.2f+.087f*Cos(i*3+seed))+Z*(.067f*Sin(seed+i)*j);
                            if(i==2||i==7)top-=Y*(.26f+.18f*Sin(seed+i));
                            cut.Beam((i+zone)%3==0?Rust:Steel,slat-Y*.29f,top,.094f,.114f);
                            var bleed=top-Z*(.051f*j)-Y*.14f;
                            cut.Pipe(Rust,bleed,bleed-Y*(.28f+.18f*Cos(seed+i*4.1f)),.012f,5,.002f);
                        }
                        for(int k=0;k<3;k++){
                            var brace=foot+Y*(.26f+k*(height-.24f)*.5f)+Z*.113f*j;
                            cut.Box(Steel,brace,V(1.49f,.096f,.064f));
                            for(int i=-1;i<=1;i+=2){
                                var pin=brace+outwards*i*.662f;
                                cut.Pipe(Rust,pin-Z*.061f,pin+Z*.061f,.031f,6);
                            }
                        }
                        var pad=foot+Z*.081f*j;
                        cut.Beam(Rust,pad+Y*.36f-outwards*.625f,pad+Y*(height-.19f)+outwards*.593f,.058f,.041f);
                        for(int n=0;n<5;n++){
                            var basePoint=foot+outwards*.52f*Cos(n*3.88f)+Z*j*.21f;
                            cut.Nodule(Shale,basePoint,V(.24f,.143f,.22f),seed+8.84f*n,6,.37f);
                        }
                    }
                    // The gallery bends sharply at the sump. Slide this
                    // complete baffle outwards if even its innermost chip
                    // would crowd the centre of the actual curved walk.
                    float shift=0;
                    for(int i=first;i<cut.points.Count;i++){
                        var v=cut.points[i];
                        shift=Max(shift,1.03f-side*(v.x-Centre(v.z)));
                    }
                    if(shift>0)for(int i=first;i<cut.points.Count;i++)
                        cut.points[i]+=outwards*shift;
                }
            }
            return Cast(root,cut,"Mineral-stained blind",true);
        }
    }
}
