using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        System.Collections.IEnumerable Garden(Cut rock,Cut traces,Transform root,float z)
        {
            for(int i=0;i<39;i++){
                if((i&1)==0)yield return null;
                float t=6+i*4.11f+.68f*Cos(11*i);
                if(Abs(t-38)<2.11f)continue;
                float side=i%2==0?-1:1;
                var p=Path(z+t,side*(3.26f+.36f*Sin(i)));
                Bloom(rock,p,i+17,i%4==0?Wax:Algae);
                if(i%5==0)Glow(root,p+Y*1.11f,new Color(.41f,.73f,.65f),440,6.8f);
            }
            // Huge incomplete negative casts narrow and repeat until the
            // outline becomes recognisably bilateral in the following gallery.
            Vector3 previous=default;
            for(int i=0;i<26;i++){
                if((i&3)==0)yield return null;
                float t=49+i*2.84f+.49f*Cos(1.32f*i);
                float reach=3.24f+.9f*Sin(i*.16f)+.37f*Cos(7*i);
                var center=Path(z+t,.46f*Sin(i*.6f))+Y*(3.49f+reach*.49f+.39f*Sin(18*i));
                var knuckle=V(.41f,.271f,.71f);
                traces.Nodule(Flowstone,center,knuckle,75+i,8,.19f);
                if(i>0){
                    var seam=(previous+center)*.5f-Y*(.119f+.14f*Cos(13*i));
                    traces.Pipe(Flowstone,previous,seam,.268f,8,.152f);
                    traces.Pipe(Flowstone,seam,center,.152f,8,.27f);
                }
                previous=center;
                if(i%4==0)traces.Pipe(Shale,center,center+Y*(Crown(z+t)-3),.156f,7,1.15f);
                for(int sign=-1;sign<=1;sign+=2){
                    float fracture=Sin(4.13f*i+sign);
                    if(fracture<-.86f)continue;
                    var last=center;
                    for(int j=1;j<=8;j++){
                        float a=j*(fracture<-.46f?.083f:.161f+.013f*fracture);
                        var next=center+V(sign*(reach+.21f*Sin(i*4+sign))*Sin(a),-4.1f*(1-Cos(a)),Sin(j*.29f+i)*.63f+fracture*.091f*j);
                        traces.Pipe(j==1?Shale:Flowstone,last,next,.163f-.011f*j,8,.14f-.01f*j);
                        if(j%3==0)traces.Nodule(Flowstone,next,V(.156f,.122f,.14f),i+j,7,.09f);
                        last=next;
                    }
                    if(fracture<-.46f){
                        Dripstone(rock,last,.083f,.339f+.19f*Sin(i),i);
                        continue;
                    }
                    traces.Nodule(Calcite,last,V(.134f,.154f,.126f),i,7);
                    if((i+sign)%5!=1){
                        var basePoint=Path(z+t,sign*(3.11f+.39f*Cos(i*11)));
                        traces.Pipe(Flowstone,last,basePoint-.21f*Y,.062f,8,.24f);
                        rock.Nodule(Shale,basePoint,V(.41f,.68f,.49f),i+5,9);
                    }
                }
            }
        }

        System.Collections.IEnumerable Lode(Cut rock,Cut fittings,Transform root,float z)
        {
            // Bedded mica on opposing faces. Reflectance is from the valley's
            // HDRP probes. The shards and canted panes are true geometry.
            for(int j=0;j<30;j++){
                if((j&3)==0)yield return null;
                float t=5+j*5.47f;
                if(t>71&&t<105)continue;
                foreach(int side in new[]{-1,1}){
                    if(side<0&&Abs(t-36)<3.5f)continue;
                    float offset=side*(3.91f+.28f*Sin(j*7.7f));
                    var foot=Path(z+t,offset);
                    for(int n=0;n<7;n++){
                        float angle=Cos(n*7.1f+j*12.74f);
                        // Follow the fault at each shard. A straight row cut
                        // across the inside of the bend beside regulator 26.
                        var basePoint=Path(z+t+n*.64f-1.84f,offset+.34f*Sin(n*7))-.14f*Y;
                        float length=1.36f+1.16f*Cos(n*5.3f+j*13.7f);
                        var apex=basePoint+V(side*.71f*Cos(n*13),length,.58f*Sin(j*7));
                        var pivot=Vector3.Lerp(basePoint,apex,.39f);
                        // The high shards beside the Wick's exit stand behind the bend.
                        if(side<0&&t>128&&t<139)pivot.x-=1.98f;
                        rock.Chip(n%3==0?Mica:Shale,pivot,V(.422f,.69f*length,.75f),angle*5+j,6,angle*.64f,true);
                        var wafer=pivot-X*side*.289f;
                        rock.Chip(n%4==0?Calcite:Mica,wafer,V(.238f,.51f*length,.61f),angle*7+j,6,angle*.57f);
                    }
                    if((j+side)%4!=0)continue;
                    var q=Quaternion.Euler(4,6*Sin(j*7.55f),side*7);
                    var centre=foot+Y*1.55f-side*X*.79f;
                    fittings.Box(Steel,centre,V(.149f,3.27f,1.39f),q);
                    fittings.Box(Mica,centre-q*X*side*.083f,V(.052f,3.07f,1.19f),q);
                    fittings.Box(Guide,centre-q*X*side*.083f+q*Y*1.566f,V(.044f,.011f,.239f),q);
                    Glow(root,centre-X*side*.37f,new Color(.39f,.59f,.73f),472,7);
                }
            }
        }

        System.Collections.IEnumerable Cradles(Cut m,Transform root,float z)
        {
            for(int i=0;i<16;i++){
                yield return null;
                float t=9+i*9.7f;
                int sign=i%2==0?-1:1;
                if(i==4)sign=1; // The opposite wall opens into a crawlway.
                var p=Path(z+t,3.41f*sign);
                m.Pipe(Concrete,p-Y*.51f,p+Y*.5f,.86f,20);
                m.Pipe(Steel,p+.48f*Y,p+.69f*Y,.81f,24);
                m.Pipe(Glass,p+.69f*Y,p+Y*3.29f,.75f,24,-1,false);
                m.Pipe(Rust,p+3.27f*Y,p+Y*3.49f,.87f,24);
                for(int n=0;n<8;n++){
                    float angle=n*PI*.25f;
                    var tangent=.781f*(X*Cos(angle)+Z*Sin(angle));
                    m.Pipe(n%2==0?Rust:Steel,p+tangent+.61f*Y,p+tangent+3.39f*Y,.034f,7);
                }
                m.Pipe(Copper,p+Y*3.49f,p+Y*4.89f,.112f);
                m.Pipe(Copper,p+Y*4.89f,p+Y*4.89f+X*5*sign,.112f);
                // Pale ridged shapes have come through the split vessel seams.
                // Successive specimens gain paired digits and a bending spine.
                var joint=p-X*sign*.8f+1.88f*Y;
                if(i<2||i==12){
                    Valve(m,p+1.49f*Y,-X*sign);continue;
                }
                for(int j=0;j<7;j++){
                    var vertebra=joint+V(.05f*Sin(j*5.7f+i),j*.148f-.67f,.18f*Sin(.73f*j+i));
                    m.Nodule(Wax,vertebra,V(.154f,.138f,.248f),i+j,9,.12f);
                    if(i<5||j%2==0)continue;
                    for(int s=-1;s<=1;s+=2){
                        var hinge=vertebra+V(-.123f*sign,.107f,.433f*s);
                        var claw=hinge+V(-sign*.048f,-.923f,.131f*s);
                        m.Pipe(Wax,vertebra,hinge,.077f,8,.064f);
                        m.Pipe(Wax,hinge,claw,.063f,8,.024f);
                        if(i>=9)for(int k=0;k<3;k++)
                            m.Pipe(Salt,claw,claw+V(-.14f*sign,-.15f,(k-1)*.093f),.029f,6,.004f);
                    }
                }
                var bulb=joint+Y*(.43f+.073f*Sin(4.37f*i));
                m.Nodule(i<7?Flowstone:Wax,bulb,V(.217f,.311f,.192f),i,12,.084f);
                if(i>8&&sign<0){
                    Mask(m,bulb+V(.192f,-.141f,0),false);
                    for(int finger=-2;finger<=2;finger++){
                        var toe=joint+V(.094f,-.6f,.089f*finger);
                        var hinge=toe+X*.09f-Y*.12f;
                        m.Pipe(Calcite,toe,hinge,.041f,8,.023f);
                        m.Pipe(Wax,hinge,hinge+V(.029f,-.23f,.039f*finger),.024f,8,.007f);
                    }
                }
                m.Pipe(Coal,bulb-.196f*sign*X-.17f*Y,bulb-.19f*sign*X+.16f*Y,.023f,7);
                m.Ring(Rust,p+Y*2.73f,Y,.786f,.033f);
                if(i%3==0)Glow(root,joint-.59f*sign*X,new Color(.883f,.476f,.285f),931,8,i);
            }
            Vapour(root,Path(z+33)+Y*.83f,V(19,4,47),21);
        }

        System.Collections.IEnumerable Ward(Cut m,Transform root,float z)
        {
            foreach(int t in new[]{12,31,54,65,112,132,157}){
                yield return null;
                int sign=t%2==0?-1:1;
                var p=Path(z+t,3.16f*sign);
                m.Box(Steel,p+.76f*Y,V(1.18f,.087f,2.26f));
                m.Box(Salt,p+.879f*Y,V(1.13f,.165f,2.18f));
                m.Box(Scour,p+.974f*Y-.41f*Z,V(1.1f,.035f,1.24f));
                for(int k=-1;k<=1;k+=2){
                    for(int j=-1;j<=1;j+=2){
                        var foot=p+.534f*j*X+k*1.1f*Z;
                        m.Pipe(Steel,foot,foot+1.47f*Y,.027f);
                        m.Pipe(Coal,foot-X*.032f+Y*.086f,foot+X*.032f+Y*.086f,.09f,10);
                    }
                    for(int j=-2;j<=2;j++){
                        var rack=p+1.1f*k*Z+.18f*j*X;
                        m.Pipe(Steel,rack+.95f*Y,rack+1.41f*Y,.014f,6);
                    }
                    var bar=p+1.1f*k*Z+Y*1.437f;
                    m.Pipe(Steel,bar-X*.56f,bar+X*.56f,.038f);
                }
                var screen=p+Z*2.07f;
                m.Box(Rust,screen+1.58f*Y,V(2.09f,3.53f,.146f));
                m.Box(Salt,screen+1.62f*Y-.091f*Z,V(1.88f,3.17f,.068f));
                m.Box(Red,screen+1.63f*Y-.135f*Z,V(1.87f,.22f,.019f));
                m.Box(t%3==0?Coal:Warning,screen+2.76f*Y-.19f*Z,V(.54f,.069f,.066f));
                if(t%3!=0)Glow(root,screen+2.71f*Y-.4f*Z,new Color(.94f,.19f,.074f),790,7.25f,t*.123f,fixture:true);
            }
        }

        // The outfall's supports were spliced on site. Riveted splice plates,
        // a second rolled flange and two side stringers catch the guide light.
        static void TunnelSupport(Cut m,Vector3 centre,int row)
        {
            const int sections=24;
            const float steel=3.247f;
            float tilt=.028f*Sin(1.715f*row);
            Vector3 Point(float angle,float radius)=>centre+radius*(Cos(angle)*X+Sin(angle)*Y)+tilt*radius*Cos(angle)*Z;
            for(int i=-2;i<sections+2;i++){
                float a=PI*i/sections,b=PI*(i+1)/sections;
                float r=steel+.019f*Sin(i*3.12f+row);
                var material=Sin(i*.477f+row*2.21f)>.53f?Rust:Pitch;
                m.Beam(material,Point(a,r),Point(b,r),.113f,.136f);
                m.Beam(i%5==3?Rust:Steel,Point(a,r-.053f),Point(b,r-.053f),.216f,.046f);
                if((i+2)%5!=0)continue;
                var tangent=Cos(a)*Y-Sin(a)*X;
                var radial=Cos(a)*X+Sin(a)*Y;
                var plate=Point(a,r)-Z*.114f;
                m.Box(Rust,plate,V(.268f,.482f,.034f),Quaternion.Euler(0,0,a*Rad2Deg));
                for(int q=-1;q<=1;q+=2){
                    var bolt=plate+tangent*.145f*q;
                    m.Pipe(Steel,bolt,bolt-Z*.059f,.039f,6);
                }
                // A short anchor disappears into the sprayed concrete.
                if(i!=13&&row%2==0)m.Pipe(Scour,plate+Z*.119f,plate+Z*.119f+radial*1.54f,.046f,7);
            }
            for(int sign=-1;sign<=1;sign+=2){
                var shoe=centre+V(sign*3.09f,-1.09f,0);
                m.Box(Rust,shoe,V(.32f,.243f,.34f));
                m.Box(Pitch,shoe-Y*.146f,V(.471f,.086f,.47f));
                if(row>=12||row==8)continue;
                var brace=Point(sign>0?.47f:PI-.47f,3.23f);
                m.Pipe(row%5==0?Rust:Pitch,brace,brace+Z*2.43f,.054f,8);
                if(sign==1)m.Pipe(Coal,brace-.144f*Y,brace+Z*2.43f-.144f*Y,.031f,7);
            }
        }

        System.Collections.IEnumerable Outfall(Cut m,Transform root,float z)
        {
            // Split storm pipe opens onto the maintenance grate. The last
            // three metres remain clear for the crawling exit camera.
            for(int j=0;j<19;j++){
                if((j&3)==0)yield return null;
                float t=8+j*7;
                var foot=Path(z+t,3.5f);
                var next=Path(z+t+7,3.5f);
                var centre=foot+Y*1.37f;
                m.Pipe(Concrete,centre,next+Y*1.37f,.786f,20,-1,false);
                Flange(m,centre,.792f);
                m.Box(Steel,foot+.47f*Y,V(1.68f,.23f,.36f));
                m.Box(Concrete,foot+.138f*Y,V(1.46f,.64f,.33f));
            }
            for(int j=0;j<13;j++){
                var centre=Path(z+149+j*2.36f)+Y*1.21f;
                if(Abs(centre.z-End)<1.3f)continue;
                yield return null;
                TunnelSupport(m,centre,j);
                if(j%3!=1)continue;
                m.Box(Rust,centre+3.074f*Y,V(1.58f,.152f,.239f));
                m.Box(Guide,centre+2.989f*Y,V(1.344f,.063f,.152f));
                for(int q=-4;q<=4;q++){
                    var guard=centre+V(.157f*q,2.987f,-.081f);
                    m.Beam(Pitch,guard,guard+Z*.174f,.011f,.091f);
                }
                Glow(root,centre+2.83f*Y,new Color(.59f,.76f,.88f),2900,9.5f,j,fixture:true);
            }
            var end=Path(End+12);
            // An iron-lined outfall. The bars are torn up in the middle.
            for(int section=0;section<20;section++){
                if((section&3)==0)yield return null;
                var basePoint=Path(End+3+3*section);
                var next=Path(End+6+3*section);
                var step=next-basePoint;
                int liner=m.points.Count;
                for(int j=0;j<40;j++){
                    float a=j*PI/20,b=(j+1)*PI/20;
                    var x=basePoint+Y*1.24f+3.37f*(Cos(a)*X+Sin(a)*Y);
                    var y=basePoint+Y*1.24f+3.37f*(Cos(b)*X+Sin(b)*Y);
                    m.Face(Concrete,x,x+step,y+step,y);
                }
                m.Block(liner,Concrete);
                if(section!=3)m.Ring(section%4==0?Rust:Scour,basePoint+1.24f*Y,Z,3.286f,.101f,32);
                if(section>=4)for(int sign=-1;sign<=1;sign+=2){
                    var duct=basePoint+2.22f*Y+sign*3.08f*X;
                    m.Pipe(Rust,duct,duct+step,.142f,12);
                    m.Pipe(Steel,duct,duct+.105f*Z,.189f,12);
                    m.Pipe(Coal,duct-.45f*Y,duct+step-.45f*Y,.071f,8);
                }
            }
            // The maintenance ladder rises through a collar beyond the gap.
            // Its last foothold and rope cast a silhouette against the bend.
            var heel=end+Z*5.21f-X*1.08f;
            for(int side=-1;side<=1;side+=2){
                var rail=heel+.334f*X*side;
                m.Pipe(Rust,rail-.12f*Y,rail+4.31f*Y,.047f,10);
                for(int j=0;j<3;j++){
                    var strap=rail+Y*(.47f+1.52f*j);
                    m.Pipe(Steel,strap,strap+.33f*Z,.041f,9);
                    m.Pipe(Steel,strap+.33f*Z,strap+.35f*Z,.118f,10);
                }
            }
            for(int j=0;j<12;j++){
                var rung=heel+Y*(.26f+.326f*j);
                m.Pipe(j%5==0?Ochre:Steel,rung-.34f*X,rung+.34f*X,.038f,9);
            }
            m.Pipe(Rust,heel+Y*3.83f,heel+Y*4.71f,.822f,24,-1,false);
            m.Ring(Rust,heel+Y*3.82f,Y,.837f,.083f,20);
            m.Pipe(Coal,heel+Y*4.27f,heel+Y*4.32f,.812f,24);
            var wire=heel+.86f*X+Y*4.11f;
            for(int j=1;j<=18;j++){
                var next=heel+X*(.86f+.08f*Cos(.5f*j))+Z*(.101f*Sin(j*.77f))+Y*(4.11f-.211f*j);
                m.Pipe(Coal,wire,next,.032f,7,-1,false);wire=next;
            }
            for(int j=0;j<37;j++){
                var stone=end+Z*(.94f+.297f*j)+(j%2==0?1:-1)*X*(1.47f+.39f*Sin(j*37));
                m.Nodule(j%3==0?Rust:Shale,stone,V(.29f,.151f,.284f),j*1.5f,7);
            }
            m.Ring(Rust,end+1.24f*Y,Z,3.22f,.17f,32);
            for(int j=-12;j<=12;j++){
                float x=j*.243f;
                float y=1.24f+Sqrt(3.21f*3.21f-x*x);
                var foot=end+X*x;
                var breakPoint=foot+Y*(1.51f+.15f*Sin(14*j));
                m.Pipe(Steel,Abs(j)>3?foot-.37f*Y:breakPoint,foot+Y*y,.044f,8);
                if(Abs(j)<4)m.Pipe(Rust,breakPoint,breakPoint+Z*.41f+Y*.073f,.041f,8);
            }
            for(int i=0;i<4;i++){
                float h=1.82f+.57f*i;
                float x=Sqrt(3.2f*3.2f-(h-1.24f)*(h-1.24f));
                m.Pipe(Rust,end+Y*h-X*x,end+Y*h+X*x,.054f,8);
            }
            // Only a camera in the low gap can cross. Full-height characters
            // must use the chapter exit interaction before the grate.
            Stop(root,end+Y*3.46f,V(13,4.24f,.14f));
            for(int i=-1;i<=1;i+=2)Stop(root,end+i*X*3.38f+Y*.5f,V(5.04f,2.65f,.14f));
            Glow(root,end+Y*1.37f+Z*3.4f,new Color(.47f,.78f,1),853,7);
            Glow(root,heel+Y*3.51f,new Color(.91f,.64f,.31f),932,8);
            Glow(root,end+Y*1.4f+Z*13.76f,new Color(.28f,.71f,.89f),1640,10);
            Glow(root,Path(End+33)+Y*1.4f,new Color(.31f,.58f,.84f),1230,9);
            Vapour(root,end+Y*2.29f+Z*16,V(9,6,24),16);
            Vapour(root,end+Y*.78f,V(9,3.72f,9),12);
        }
    }
}
