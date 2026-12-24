using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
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
                Stop(root,rail,V(5.65f,.21f,.38f));
                // Damp white deposits on the floor beneath the line.
                for(int k=0;k<31;k++){
                    var dribble=Path(z+.32f*Sin(k+seed),side*(1.04f+.98f*Cos(17.3f*k)));
                    cut.Nodule(Salt,dribble,V(.064f,.021f,.036f),k+seed,5);
                }
            }else{
                // The aisle side is open. A figure in the recess can be seen
                // around either baffle, or heard as it steps out from behind it.
                for(int j=-1;j<=1;j+=2){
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
                        Stop(root,foot+Y*(height*.45f),V(1.44f,height,.571f));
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
                        Stop(root,foot+Y*(height*.43f),V(1.427f,height+.13f,.228f));
                    }
                }
            }
            return Cast(root,cut,"Mineral-stained blind");
        }
    }
}
