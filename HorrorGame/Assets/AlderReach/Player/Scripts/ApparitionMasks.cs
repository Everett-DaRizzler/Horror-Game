using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class Apparition
    {
        sealed partial class Growth
        {
            // Added to the primary figure only. The bonded lip turns inward at
            // the corners. Weight the folds between the skull and lower hinge.
            void Hinge()
            {
                var h=a.head;
                joints.Add(h);
                joints.Add(a.jaw);
                float Mouth(float r) => -.078f+.051f*Ease((r-.16f)/1.17f)-.013f*Bell(r+.48f,.46f)
                    +.031f*Ease((Abs(r)-.8f)/1.2f)+.0025f*Sin(9*r+.43f);
                void Bind(int first,int columns,int rows)
                {
                    for(int i=first;i<skin.Count;i++){
                        float v=((i-first)/(columns+1))/(float)rows;
                        float t=Ease(v);
                        skin[i]=t>.5f?new BoneWeight{boneIndex0=1,weight0=t,boneIndex1=0,weight1=1-t}:
                            new BoneWeight{boneIndex0=0,weight0=1-t,boneIndex1=1,weight1=t};
                    }
                }
                int start=skin.Count;
                Sheet(h,bark,96,21,(u,v)=>{
                    float r=Lerp(-.89f,1.35f,u), flap=.5f+.5f*Cos(29*r+.67f*Sin(v*5)+.17f*Sin(r*11));
                    float edge=1-Sine(u);
                    float groove=.0061f*Square(flap)*Sine(v);
                    float y=Mouth(r)+.014f-.033f*v;
                    float z=.023f+(.087f+.007f*edge+.007f*(1-v))*Cos(r)+groove;
                    return P(.082f*Sin(r)-.002f,y,z-.013f*Square(Sine(u))*Sine(v));
                },.93f,.34f);
                Bind(start,96,21);
                for(int i=0;i<27;i++)
                {
                    float r=Lerp(-.719f,1.19f,(i+.5f)/27f);
                    if(Abs(r)<.37f&&i%4!=0)continue;
                    var b=P(.08f*Sin(r)-.002f,Mouth(r),.023f+.091f*Cos(r));
                    start=skin.Count;
                    float size=Rand(.00062f,.0022f);
                    Cord(h,i%3==0?fold:bark,v=>b+P(.003f*Sin(4*v+i),.008f-.024f*v,
                        -.004f*Sin(PI*v)+.003f*Cos(16*r)),size,10,5,.52f);
                    Bind(start,5,10);
                }
                // Small pale flakes recede into the upper fold at the split.
                for(int j=0;j<9;j++){
                    float r=.41f+j*.067f;
                    var p=P(.079f*Sin(r),Mouth(r)+.004f,.021f+.092f*Cos(r));
                    Thorn(h,wax,p,p+P(.001f,-.002f,.003f),p+P(.002f,-.004f-.003f*Cos(14*j),0),.0013f,6,5);
                }
            }

            // A hollow, two-piece casing with the hinge high at the back. The lens
            // sits under the lips of the opening and only reflects existing light.
            void Veil()
            {
                var h=a.head;
                Knot(h,recess,P(.004f,.017f,.121f),P(.091f,.232f,.070f),32,29);
                Knot(h,wet,P(0,.043f,.187f),P(.018f,.061f,.013f),23,18);
                Knot(h,recess,P(-.002f,.044f,.201f),P(.008f,.054f,.003f));
                for(int side=-1;side<=1;side+=2)
                {
                    int s=side;
                    Vector3 Shell(float u,float v)
                    {
                        float k=Sine(v);
                        float damage=.041f*Bell(v-.732f-.055f*s,.023f)+.036f*Bell(v-.387f+.063f*s,.017f);
                        float split=.049f+.214f*Bell(v-.556f,.213f)+.022f*Sin(v*21+2*s)
                            +.008f*Sin(v*71+s)+damage;
                        float phi=Lerp(split,PI,u);
                        float flutes=.009f*Pow(.5f+.5f*Cos(21*phi+3*v),4)
                            +.003f*Sin(47*phi+7*v+.5f*Sin(19*v));
                        float w=Pow(k,.471f)*(.106f+.117f*v+.032f*Bell(v-.77f,.158f)+flutes);
                        float z=Pow(k,.37f)*(.208f+.034f*v+.38f*flutes);
                        return P(s*Sin(phi)*w+.011f*Sin(6*v),-.275f+.584f*v+s*.026f*k
                            -.072f*k*Square(Sin(phi))+.004f*Sin(6*phi)*k,
                            .048f-.07f*v+z*Cos(phi)+.054f*(1-k));
                    }
                    Sheet(h,wax,88,73,Shell,1.39f,1.54f,false,s<0);
                    // Turn the exposed lip under the shell. Folds disappear into
                    // the dark socket instead of terminating at a paper edge.
                    Sheet(h,fold,8,73,(u,v)=>Shell(0,v)+P(-s*.014f*Sine(u),.004f*Sin(33*v)*u,
                        -.028f*u-.035f*u*u)*Sine(v),.089f,1.49f,false,s>0);
                    Cord(h,horn,t=>Shell(0,t),.0064f,73,8,.29f);
                    for(int i=0;i<37;i++)
                    {
                        float root=.18f+i*.0171f+.0049f*Sin(i*29+s);
                        float width=.009f+.016f*Square(Sin(37*i));
                        float sweep=.038f*Cos(3.491f*i+s);
                        Cord(h,i%3==2?horn:fold,v=>Shell(.0013f+v*width,root+v*sweep)+
                            P(.00039f*s,0,.0012f),.0014f+.0011f*Sin(i*.9f),10,4,.048f);
                    }
                    for(int i=0;i<10;i++)
                    {
                        float angle=.023f+.087f*i;
                        Cord(h,i%3==0?fold:horn,v=>Shell(angle+.017f*Sin(v*5+angle*9),
                            Lerp(.896f,.067f+.012f*i,v)),.0032f,21,5);
                    }
                    for(int i=0;i<13;i++)
                    {
                        float u=Rand(.04f,.59f);
                        var p=Shell(u,Rand(.25f,.37f));
                        Thorn(h,i%3==0?horn:wax,p,p+P(.043f*s,-.042f,.016f),
                            p+P(.007f*s,-Rand(.083f,.24f),.038f),Rand(.0031f,.012f),11,6,.54f);
                    }
                    for(int i=0;i<20;i++)
                    {
                        float v=.154f+.033f*i;
                        var p=Shell(.001f,v);
                        float m=Rand(.004f,.010f)*Sine(v);
                        Knot(h,i%5==0?wet:fold,p+P(-.002f*s,0,0),P(m,m*.71f,m),8,5);
                        if(i%3!=1)
                            Thorn(h,horn,p,p+P(-.009f*s,-.012f,.006f),
                                p+P(-.016f*s,-.045f,.013f),.0032f,7,5);
                    }
                    // The lower fringe has clumped in the rain. Individual strands
                    // separate at the tips and snag on the shoulder shroud.
                    for(int i=0;i<46;i++)
                    {
                        float u=Rand(.194f,.884f);
                        var b=Shell(u,Rand(.43f,.62f));
                        var end=b+P(s*Rand(.004f,.11f),-Rand(.328f,.824f),Rand(-.20f,-.055f));
                        var arc=b+P(.036f*s,-.271f,-.033f);
                        float phase=Rand(0,Tau);
                        Cord(h,i%5==0?fold:recess,t=>Curve(b,arc,end,t)+
                            P(.012f*Sin(t*10+phase),0,.007f*Sin(t*17+phase))*t,
                            Rand(.0021f,.0092f),15,5,.074f,.57f);
                    }
                }
                Vector3 Cape(float u,float v)
                {
                    float x=Tau*(u-.5f);
                    float seam=.019f*Sin(19*x+v*3)+.011f*Sin(39*x+v);
                    float w=.149f+.29f*Ease(v*1.71f)+seam;
                    float z=.119f+.12f*Ease(v*1.15f)+seam;
                    float end=.343f+.19f*Cos(2*x)+.19f*Sine(u)+.043f*Sin(21*x);
                    return P(w*Sin(x),.481f-v*end+.014f*Sin(5*x),z*Cos(x));
                }
                Sheet(a.chest,coat,146,22,Cape,4,1.4f,true,true);
                Cord(a.chest,fold,t=>Cape(t,1),.005f,168,5,1);
                for(int i=0;i<24;i++)
                {
                    float u=(i+.47f)/24;
                    var edge=Cape(u,1);
                    Thorn(a.chest,i%3==0?fold:coat,edge,edge+P(.012f,-.07f,0),
                        edge+P(.027f,-Rand(.141f,.45f),-.048f),Rand(.006f,.016f),11,5,.28f);
                }
            }

            // The crawler's forward tooth rows remain on opposite sides of the
            // animated jaw. Each carries its own gum line and broken rear teeth.
            void Teeth()
            {
                Knot(a.head,recess,P(0,-.057f,.129f),P(.124f,.086f,.063f),29,17);
                // Scalloped cartilage swept down and inwards behind the teeth.
                for(int j=0;j<5;j++){
                    float size=1-.132f*j, z=.212f-j*.0048f;
                    Cord(a.head,j%2==0?bark:fold,t=>{
                        float r=Tau*t;
                        float scallop=.004f*Sin(29*r+j*.8f)+.0047f*Sin(7*r+.4f*j);
                        return P((.114f+scallop)*Sin(r)*size,-.071f+(.075f+scallop)*Cos(r)*size,
                            z+.005f*Sin(11*r)+.005f*Sin(4*r)-.028f*Square(Sin(r)));
                    },.0056f-.0005f*j,137,7,1);
                }
                for(int j=0;j<29;j++){
                    float r=Tau*j/29f;
                    var start=P(.096f*Sin(r),-.07f+.059f*Cos(r),.211f-.02f*Square(Sin(r)));
                    var delta=P(-.036f*Sin(r+.37f),-.027f*Cos(r+.37f),-.009f);
                    Thorn(a.head,j%3==0?lining:fold,start,start+.48f*delta+P(0,0,.014f),
                        start+delta*(.8f+.21f*Sin(17*r)),.0054f,9,6);
                }
                for(int j=0;j<57;j++){
                    float r=Tau*(j+.21f*Sin(23*j))/57f;
                    var baseRib=P(.115f*Sin(r),-.071f+.074f*Cos(r),.201f-.027f*Square(Sin(r)));
                    var tip=P(.087f*Sin(r+.08f),-.072f+.052f*Cos(r+.08f),.205f-.014f*Square(Sin(r)));
                    var centre=Vector3.Lerp(baseRib,tip,.43f)+P(0,.001f,.015f+.007f*Sin(j*9));
                    Thorn(a.head,j%3==0?lining:bark,baseRib,centre,tip,.0049f+.0012f*Sin(9*j),12,6);
                }
                Knot(a.head,bark,P(0,.048f,.013f),P(.164f,.178f,.213f),31,25);
                for(int half=0;half<2;half++)
                {
                    bool upper=half==0;
                    var joint=upper?a.head:a.jaw;
                    float sign=upper?1:-1;
                    Vector3 Gum(float t)
                    {
                        float r=PI*(t-.5f);
                        return P(.145f*Sin(r),upper ? .001f+.009f*Sin(19*t):-.049f-.014f*Sin(t*PI),
                            .016f+.23f*Cos(r)+(upper?0:.004f));
                    }
                    Vector3 Bill(float u,float v)
                    {
                        float x=PI*(u-.5f);
                        var p=Gum(u);
                        float w=Cos(v*1.552f);
                        return P(p.x*w,p.y+v*sign*(upper?.151f:.093f)+.003f*Sin(x*13)*Sine(v),
                            .019f+(p.z-.019f)*Pow(w,upper?1.61f:.41f)+.004f*Cos(x*22+v*4));
                    }
                    Sheet(joint,upper?fold:wax,94,23,Bill,1.78f,.42f,false,!upper);
                    // Scallop over each socket. The inside doubles back into
                    // the palate where notches between teeth expose the rim.
                    Vector3 Edge(float u,float v)
                    {
                        var p=Gum(u);
                        float t=u*27-(upper?.23f:.73f),r=PI*(u-.5f);
                        float ridge=.5f+.5f*Cos(Tau*t+.41f*Sin(9*u));
                        float arc=v*4.2f-1.43f;
                        float thick=.009f+.005f*ridge+.0019f*Sin(51*u+4*v);
                        float rise=sign*(Sin(arc)*thick+.0021f*Sin(t*2.5f)-.004f*ridge);
                        return p+P(Sin(r)*thick*Cos(arc),rise,Cos(r)*thick*Cos(arc));
                    }
                    Sheet(joint,lining,142,13,Edge,1.35f,.16f,false,!upper);
                    for(int i=0;i<27;i++)
                    {
                        if(i==(upper?6:19))continue;
                        float t=(i+(upper?.23f:.73f))/27;
                        t+=.0052f*Sin(23.1f*i+sign);
                        var p=Gum(t);
                        float length=Rand(.034f,.061f)+.062f*Bell(Abs(t-.5f)-.223f,.054f);
                        if(i%9==4)length*=.45f;
                        var d=P(-p.x*.119f+.007f*Sin(37*i+sign),-sign*length,-.012f+.008f*Cos(22*i));
                        Cord(joint,i%4==0?bark:fold,v=>Edge(t+(v-.5f)*.028f,.052f+.43f*Sine(v)),
                            .0023f,13,5,.52f);
                        Thorn(joint,horn,p,p+d*.41f+P(.01f*(t-.5f),0,.024f),
                            p+d,Rand(.0064f,.0102f),14,9);
                        var behind=p+P(-p.x*.108f,0,-.019f);
                        Thorn(joint,wax,behind,behind+d*.35f,behind+d*.77f,.0041f,7,5);
                    }
                }
                for(int side=-1;side<=1;side+=2)
                {
                    int s=side;
                    // Serrated orbital arches fan back from the exposed bridge.
                    Vector3 Scale(float u,float v)
                    {
                        float phi=-.003f+u*1.671f;
                        float arc=-.103f+v*1.664f+.027f*Sin(21*phi+s)*Square(1-v);
                        float rib=.019f*Pow(.5f+.5f*Cos(38*phi+2.7f*arc),5);
                        return P(s*(.184f+rib)*Sin(phi)*Cos(arc),.039f+(.214f+rib)*Sin(arc)-
                            .063f*Sin(phi)*Sine(v),.026f+(.227f+rib)*Cos(phi)*Cos(arc));
                    }
                    Sheet(a.head,wax,84,36,Scale,.77f,1.06f,false,s<0);
                    // Return the scalloped plate into the maxilla. A narrow
                    // overlapping row gives the incisor roots a second shell.
                    Sheet(a.head,fold,84,5,(u,v)=>Vector3.Lerp(Scale(u,0),Scale(u,.036f)-P(s*.011f,.005f,.044f),v),
                        .78f,.116f,false,s>0);
                    for(int i=0;i<15;i++){
                        float x=.012f+.047f*i;
                        var p=Scale(x,.012f);
                        Thorn(a.head,i%3==0?fold:horn,p,Scale(x+.009f,.108f)+P(.003f*s,.004f,.006f),
                            Scale(x+.033f,.211f),.0047f,10,6,.53f);
                    }
                    for(int j=0;j<12;j++)
                    {
                        float u=(j+.4f)/12;
                        Cord(a.head,j%2==0?horn:bark,t=>Scale(u,.214f+.571f*t),
                            Rand(.005f,.009f),14,7,.14f);
                    }
                    // A narrow overlapping median plate covers the seam to the brow.
                    Cord(a.head,fold,v=>Scale(.047f,.035f+.875f*v)+
                        P(-s*.004f,.006f,.009f-.044f*Bell(v,.067f)),.012f,37,10,.18f);
                    Knot(a.head,horn,Scale(.033f,.077f)+P(-s*.006f,-.007f,-.006f),
                        P(.015f,.021f,.014f),14,12,12*s);
                    for(int j=0;j<4;j++)
                    {
                        var tip=Scale(.06f,.291f+j*.149f);
                        Thorn(a.head,bark,tip-P(0,.003f,.016f),
                            tip+P(s*.024f,.016f,.029f),tip+P(0,.048f,.015f),.0082f);
                    }
                    var bridge=P(s*.041f,.077f,.245f);
                    Knot(a.head,recess,bridge,P(.016f,.005f,.009f),14,6,-17*s);
                    Thorn(a.head,bark,bridge+P(-s*.014f,.006f,.004f),
                        bridge+P(.032f*s,.046f,.007f),P(.1f*s,.136f,.184f),.012f);
                    for(int i=0;i<4;i++)
                    {
                        var p=P(s*(.111f+.021f*i),.102f+.011f*Sin(i*3)+.004f*s,.193f-.047f*i);
                        float r=.037f-.0046f*i;
                        Knot(a.head,fold,p+P(-s*.012f,0,-.018f),P(r*1.42f,r*.73f,r*1.19f),16,12,s*29);
                        Knot(a.head,recess,p-P(0,0,.004f),P(r*1.17f,r*.52f,r*.79f),18,12,s*29);
                        Knot(a.head,wet,p+P(.002f*s,0,.012f),P(.84f*r,.214f*r,.58f*r),15,8,s*29);
                        for(int j=-1;j<=1;j+=2)
                        {
                            int rim=j;
                            Cord(a.head,bark,v=>p+P(s*r*(v*2-1),r*(v-.5f+rim*.53f*Sine(v)),
                                r*(.28f+.48f*Sine(v))),j>0?.009f:.005f,12,7,.38f);
                        }
                        Thorn(a.head,horn,p+P(-s*.037f,-.008f,.018f),
                            p+P(s*.009f,.051f,.026f),p+P(.046f*s,.031f,-.089f),.014f);
                    }
                    for(int i=0;i<14;i++)
                    {
                        float v=i/13f;
                        var p=P(s*(.052f+.089f*v),.182f-.110f*v,Rand(-.05f,.096f));
                        Thorn(a.head,i%3==0?horn:bark,p,p+P(s*.068f,.104f,-.136f),
                            p+P(s*.14f,Rand(.01f,.143f),-.328f),Rand(.013f,.028f),14,7,.53f);
                    }
                    var limb=s<0?a.left:a.right;
                    for(int j=0;j<4;j++)
                    {
                        var p=P(-s*.011f,j==2?-.049f:-.039f,0);
                        Thorn(limb.fingers[3*j+2],bark,p,p+P(-.004f*s,-.05f,0),
                            p+P(-.041f*s,-.088f,.005f),.0118f,12,8);
                    }
                }
                // Weathered scutes on the upper spine fan out over the shoulder blades.
                for(int i=0;i<9;i++)
                {
                    float v=i/8f;
                    for(int j=-3;j<=3;j++)
                    {
                        float offset=Abs(j)*.333f;
                        var p=P(j*(.061f+.013f*v),-.018f+v*.391f,-.16f+.081f*offset);
                        float size=(1-.45f*offset)*Rand(.132f,.217f);
                        Thorn(a.chest,j==0?fold:j%2!=0?bark:coat,p,
                            p+P(.023f*j,-.037f,-size),p+P(.034f*j,-size*1.53f,-size),
                            .039f-.009f*offset,14,9,.49f);
                    }
                }
            }

            void Shells()
            {
                // Sound enters a blind, central whorl between two hinged pinnae.
                var h=a.head;
                Knot(h,bark,P(0,.029f,.026f),P(.139f,.199f,.143f),36,27);
                Knot(h,recess,P(0,.005f,.125f),P(.115f,.142f,.064f),34,27);
                for(int j=0;j<22;j++){
                    float phase=Tau*j/22;
                    Cord(h,j%3==0?lining:fold,t=>{
                        float r=phase+.91f*t+.089f*Sin(phase*7)*Sine(t);
                        float scale=1-(.712f+.099f*Sin(phase*11+1.2f))*t;
                        return P(.063f*Sin(r)*scale+.005f*t,.005f+.086f*Cos(r)*scale,
                            .193f+.025f*Sine(t)+.006f*Cos(7*r));
                    },.0062f,22,7,.18f);
                }
                for(int i=0;i<9;i++)
                {
                    float b=.71f*i;
                    var p=P(.062f*Sin(b),.005f+.078f*Cos(b),.196f);
                    Thorn(h,bark,p,p+P(.006f,.016f,.015f),
                        P(.013f*Sin(b-.69f),.005f+.017f*Cos(b-.69f),.209f),.0032f);
                }
                // Short irregular radial lamellae leave an unlit inner membrane.
                for(int i=0;i<69;i++)
                {
                    float b=Tau*i/69+.016f*Cos(i*27);
                    float tip=Rand(.34f,.72f);
                    Cord(h,i%4==0?fold:bark,v=>{
                        float phase=b+.293f*v+.063f*Sin(35*b)*v;
                        float r=Lerp(1,tip,v);
                        return P(.128f*r*Sin(phase),.008f+.172f*r*Cos(phase),
                            .136f+(.083f+.008f*Sin(b*13))*Sine(v*.78f));
                    },Rand(.005f,.014f),16,7,.18f);
                    if(i%2==0){
                        var baseRib=P(.115f*Sin(b),.008f+.159f*Cos(b),.133f);
                        float arc=b+.177f;
                        var midRib=P(.106f*Sin(arc),.008f+.148f*Cos(arc),.233f);
                        var endRib=P(.078f*Sin(arc+.23f),.008f+.099f*Cos(arc+.23f),.209f+.017f*Sin(b*9));
                        Thorn(h,i%5==0?horn:lining,baseRib,midRib,endRib,.0036f,12,6,.78f);
                    }
                }
                for(int i=0;i<23;i++)
                {
                    float x=Tau*i/23f;
                    var p=P(.111f*Sin(x),.008f+.141f*Cos(x),.151f);
                    Thorn(h,i%4==0?horn:bark,p,p+P(.053f*Sin(x),.046f*Cos(x),.072f),
                        p+P(-.053f*Sin(x),-.052f*Cos(x),.058f),Rand(.005f,.011f));
                }

                for(int side=-1;side<=1;side+=2)
                {
                    int s=side;
                    var ear=Child(h,s<0?"L  /  pinna":"R  /  pinna",P(s*.096f,.029f,-.032f));
                    if(s<0)a.leftFin=ear;else a.rightFin=ear;
                    float rise=s<0?.338f:.268f;
                    Vector3 Dish(float u,float v)
                    {
                        float phi=Tau*u;
                        float fold=.014f*Sin(23*phi+.91f*v)+.007f*Sin(41*phi+3*v);
                        float width=.163f+.029f*Cos(3*phi)+.018f*Sin(phi)+fold;
                        float x=v*(.212f+width*Sin(phi)+.089f*Cos(phi));
                        float y=v*(.102f+rise*Cos(phi)+.052f*Sin(phi)-fold);
                        float z=v*(.035f+.083f*Sin(phi)+.035f*Cos(3*phi)+.033f*Sin(17*phi+v*3))
                            +.15f*Pow(v,4)-.097f*Sine(v);
                        return P(s*x,y,z);
                    }
                    Sheet(ear,lining,148,26,(u,v)=>Dish(u,Lerp(.014f,1,v)),4,.82f,true,s<0);
                    Sheet(ear,coat,148,18,(u,v)=>Dish(u,Lerp(.014f,1,v))+P(0,0,-.008f),4,.85f,true,s>0);
                    Sheet(ear,fold,148,4,(u,v)=>Dish(u,.995f+.005f*Sine(v))+P(0,0,-.008f*v),
                        3.96f,.086f,true,s>0);
                    Cord(ear,wax,t=>Dish(t,1)+P(0,0,-.003f),.009f,217,8,1);
                    for(int i=0;i<30;i++){
                        float u=(i+.31f+.14f*Sin(i*1.72f))/30;
                        float riseAt=.23f+.08f*Cos(19*i+s);
                        float span=.52f+.18f*Sin(i*7+2*s);
                        Cord(ear,i%7!=0?fold:horn,v=>Dish(u+.0084f*Sin(3*v+2*u),
                            riseAt+span*v)+P(0,0,.0026f),.0029f,21,5,.18f);
                    }
                    Knot(ear,recess,P(.026f,.023f,.005f),P(.072f,.092f,.056f),20,14);
                    for(int i=0;i<32;i++)
                    {
                        float u=(i+.43f)/32;
                        Cord(ear,i%4==0?wax:fold,t=>Dish(u+.006f*Sin(t*5),.041f+.947f*t)+
                            P(0,0,.004f),i%4==0?.0092f:.0043f,22,6,.42f);
                        if(i%3!=1)
                        {
                            var p=Dish(u,1);
                            var d=P(.071f*s*Sin(u*Tau),.129f*Cos(u*Tau),-.046f);
                            Thorn(ear,horn,p,p+d*.46f+P(0,0,.044f),p+d,.0073f);
                        }
                    }
                    for(int i=0;i<17;i++)
                    {
                        float v=i/16f;
                        var start=P(s*(.113f+.148f*v),.373f,.081f);
                        var end=P(s*Rand(.021f,.162f),Rand(-.263f,.07f),.212f);
                        var mid=P(s*(.134f+.159f*v),.17f,.321f);
                        float swing=Rand(.009f,.037f);
                        Cord(a.chest,i%4==0?fold:bark,t=>Curve(start,mid,end,t)+
                            P(swing*Sin(13*t+i),0,swing*Sin(t*11+i))*t,
                            Rand(.007f,.019f),19,7,.021f,.63f);
                    }
                    // Forked, rain-dark growths sit along the shoulder seams. Their
                    // tips curve toward the sound and shed thin clumps of lichen.
                    for(int i=0;i<8;i++)
                    {
                        float v=i/7f;
                        var p=P(s*(.111f+.192f*v),.327f,-.065f+Rand(-.043f,.059f));
                        var mid=p+P(s*.098f,.256f,-.21f);
                        var end=p+P(s*Rand(.086f,.239f),Rand(.193f,.466f),Rand(-.32f,-.146f));
                        Thorn(a.chest,bark,p,mid,end,.025f,17,9);
                        for(int j=0;j<5;j++)
                        {
                            var start=Curve(p,mid,end,Rand(.27f,.89f));
                            var bud=start+P(s*Rand(.036f,.148f),Rand(.019f,.122f),Rand(-.059f,.04f));
                            Thorn(a.chest,j==0?horn:bark,start,start+P(0,.073f,0),bud,.009f);
                            float len=Rand(.148f,.579f);
                            var strand=bud+P(s*.034f,-len,.017f);
                            Thorn(a.chest,coat,bud,bud+P(-s*.064f,-len*.38f,-.063f),strand,.009f,14,5,.33f);
                            if(j%2==0)Knot(a.chest,wet,strand,P(.003f,.008f,.003f),6,5);
                        }
                    }
                }
            }
        }
    }
}
