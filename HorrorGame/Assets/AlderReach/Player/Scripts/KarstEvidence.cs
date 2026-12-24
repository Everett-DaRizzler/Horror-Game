using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        static Vector3 SampleBase(int zone)=>Path(zone*Length+(zone==4||zone==7?38:36),-2.55f);
        public Vector3 EvidencePoint(int zone)=>transform.TransformPoint(SampleBase(zone)+Y*1.12f);

        // A field bench recurs downstream. Each ramshackle experiment shows
        // the next thing the colony learned, from outlines to articulated speech.
        static void Evidence(Cut m,Transform root,int zone)
        {
            var p=SampleBase(zone);
            Stop(root,p+.55f*Y,V(.87f,1.13f,1.54f));
            for(int sign=-1;sign<=1;sign+=2){
                var side=p+Z*.68f*sign;
                for(int q=-1;q<=1;q+=2){
                    var foot=side+X*.337f*q;
                    m.Box(Rust,foot+.282f*Y,V(.046f,1.127f,.046f));
                    m.Pipe(Steel,foot+Y*.78f,foot+Y*.88f,.049f,6);
                    m.Beam(Steel,foot+.262f*Y,side+.814f*Y,.018f,.035f);
                }
                m.Box(Rust,side+.814f*Y,V(.814f,.072f,.076f));
                m.Box(Steel,p+.174f*Y+X*.337f*sign,V(.04f,.032f,1.383f));
            }
            for(int i=-1;i<=1;i++)
                m.Box(Oak,p+Y*.869f+X*.26f*i,V(.253f,.062f,1.55f+.021f*Cos(zone+i)));
            p+=Y*.9f;
            m.Box(Steel,p+V(.392f,-.035f,0),V(.016f,.068f,1.55f));
            m.Box(Ochre,p+V(.403f,-.035f,-.542f),V(.011f,.061f,.19f));
            for(int i=0;i<2;i++){
                var a=p+V(.41f,-.035f,-.619f+.154f*i);
                m.Pipe(Rust,a,a+.008f*X,.012f,6);
            }
            var tray=p+V(.032f,0,-.344f);
            m.Box(Steel,tray,V(.603f,.025f,.62f));
            m.Box(Slip,tray+.014f*Y,V(.58f,.014f,.606f));
            for(int q=-1;q<=1;q+=2){
                m.Box(Pitch,tray+V(.296f*q,.025f,0),V(.012f,.058f,.619f));
                m.Box(Pitch,tray+V(0,.025f,.303f*q),V(.594f,.058f,.014f));
            }
            for(int i=0;i<23;i++){
                var grit=tray+V(.252f*Cos(i*4.291f+zone),.019f,.266f*Sin(i*5.838f+zone));
                float scale=.016f+.004f*(i%4);
                m.Chip(i%4==0?Calcite:Wash,grit,V(scale,.012f,.021f),i+342f);
            }
            tray+=Y*.022f;
            if(zone==0){
                Boot(m,tray-Y*.003f,true);
                Boot(m,p+Z*.292f,false);
                for(int i=0;i<8;i++){
                    var heel=tray+V(-.121f,.053f,.057f*Sin(i*1.89f));
                    m.Pipe(Wax,heel,heel+V(-.084f,-.049f,.142f*Cos(i*5.1f)),.022f,6,.003f);
                }
                return;
            }
            if(zone==1){
                for(int i=0;i<2;i++){
                    var a=i==0?tray:p+Z*.32f;
                    m.Box(i==0?Calcite:Rust,a+.082f*Y,V(.026f,.157f,.523f));
                    m.Box(i==0?Wax:Steel,a+.164f*Y,V(.089f,.038f,.524f));
                    m.Box(i==0?Calcite:Steel,a+.018f*Y,V(.139f,.036f,.522f));
                    for(int j=-2;j<=2;j++){
                        var bolt=a+V(.044f,.036f,.09f*j);
                        m.Pipe(i==0?Wax:Copper,bolt,bolt+.017f*Y,.019f,6);
                        if(i==0)m.Nodule(Wax,a+V(-.031f,.086f,.092f*j),V(.062f,.092f,.086f),j,6);
                    }
                }
                return;
            }
            if(zone==3){
                var a=tray+Y*.12f;
                var b=p+Y*.142f+Z*.547f;
                m.Pipe(Rust,a,b,.124f,16);
                Flange(m,b,.119f);
                for(int j=0;j<19;j++){
                    var fold=a+V(.11f*Sin(j*2.11f),.11f*Abs(Cos(j*2.11f)),.029f*j);
                    m.Nodule(j%4==0?Calcite:Wax,fold,V(.064f,.063f,.079f),j,7);
                }
                return;
            }
            var apparatus=p+V(-.089f,0,.314f);
            if(zone==5||zone==6)Recorder(m,apparatus,zone==6);
            else Horn(m,apparatus,zone==9);
            var socket=apparatus+V(.157f,.096f,-.19f);
            var last=socket;
            for(int i=1;i<=9;i++){
                float t=i/9f;
                var next=Vector3.Lerp(socket,tray,t)+V(.14f*Sin(PI*t),.016f,.052f*Sin(PI*t));
                m.Pipe(zone==4?Calcite:Coal,last,next,.012f,7,-1,false);
                last=next;
            }
            if(zone==4||zone==8)Hand(m,tray);
            else if(zone==5){
                m.Pipe(Pitch,tray,tray+.028f*Y,.099f,14);
                m.Pipe(Copper,tray+.029f*Y,tray+.22f*Y,.012f);
                var head=tray+.245f*Y;
                m.Nodule(Steel,head,V(.053f,.079f,.049f),23,11,.01f);
                for(int i=-3;i<=3;i++)
                    m.Box(Coal,head+V(.048f-.0017f*i*i,.014f*i,0),V(.009f,.006f,.039f));
            }else if(zone==7||zone==9)Mask(m,tray,zone==9);
            else{
                for(int i=0;i<14;i++){
                    var ridge=tray+V(0,.024f+i*.008f,(i-7)*.018f);
                    m.Nodule(i%3==0?Calcite:Wax,ridge,V(.143f,.049f,.014f),i,9,.16f);
                }
            }
            if(zone==7||zone==8){
                // A membrane grows from the throat of the speaker. The
                // filaments are attached to both the mesh and the rim.
                var mouth=apparatus+V(.226f,.327f,0);
                m.Pipe(Calcite,mouth-X*.192f,mouth-X*.026f,.069f,17,.142f);
                m.Nodule(Flowstone,mouth-X*.043f,V(.034f,.136f,.151f),22,14,.104f);
                for(int i=0;i<17;i++){
                    float theta=i*2*PI/17;
                    var radial=Z*Sin(theta)+Y*Cos(theta);
                    var rootlet=mouth+radial*.184f;
                    var edge=mouth+radial*(.122f+.013f*Sin(5.53f*i))+X*.013f;
                    var skin=mouth+radial*.066f+X*.027f;
                    m.Pipe(i%4==1?Flowstone:Calcite,rootlet,edge,.008f,6,.013f);
                    m.Pipe(Wax,edge,skin,.014f,7,.023f);
                }
                Mask(m,mouth+V(.017f,-.15f,zone==8?-.013f:0),false);
            }
        }

        static void Boot(Cut m,Vector3 p,bool copy)
        {
            var leather=copy?Calcite:Oak;
            var rubber=copy?Wax:Coal;
            m.Nodule(rubber,p+.023f*Y,V(.167f,.029f,.074f),11,11,.04f);
            m.Nodule(leather,p+V(.048f,.068f,.007f),V(.119f,.052f,.073f),13,12,.04f);
            var ankle=p+V(-.075f,.036f,0);
            m.Nodule(leather,p+V(-.014f,.096f,.003f),V(.067f,.079f,.074f),9,9,.024f);
            m.Pipe(leather,ankle,ankle+.243f*Y,.081f,13,.071f);
            m.Pipe(Coal,ankle+.243f*Y,ankle+.247f*Y,.059f,13);
            m.Ring(rubber,ankle+.248f*Y,Y,.066f,.012f,12);
            for(int i=0;i<8;i++){
                var lace=ankle+V(.082f,.12f+i*.012f,0);
                var start=lace-.043f*Z-.017f*X;
                var end=lace+.043f*Z-.017f*X;
                m.Pipe(copy?Wax:Salt,start,lace+.006f*Y,.0033f,5);
                m.Pipe(copy?Wax:Salt,lace+.006f*Y,end+.012f*Y,.0033f,5);
                m.Pipe(copy?Wax:Steel,start,start+.008f*X,.006f,7);
                m.Pipe(copy?Wax:Steel,end,end+.008f*X,.006f,7);
                m.Box(rubber,p+V((i-3.5f)*.034f,.006f,0),V(.024f,.02f,.105f));
            }
        }

        static void Recorder(Cut m,Vector3 p,bool growing)
        {
            m.Box(Oak,p+.223f*Y,V(.257f,.446f,.613f));
            var panel=p+V(.133f,.215f,0);
            m.Box(Steel,panel,V(.022f,.413f,.588f));
            for(int i=-1;i<=1;i+=2){
                var centre=panel+V(.019f,.061f,i*.14f);
                m.Pipe(Coal,centre,centre+.031f*X,.11f,16);
                var outgrowth=i<0&&growing;
                var rim=centre+.039f*X;
                m.Pipe(outgrowth?Wax:Steel,rim-X*.008f,rim,.129f,22);
                m.Ring(Copper,rim,X,.127f,.003f,22);
                m.Ring(outgrowth?Calcite:Salt,rim,X,.032f,.003f,14);
                m.Pipe(Copper,rim,rim+.018f*X,.018f,8);
                for(int k=0;k<3;k++){
                    float angle=k*2*PI/3+i*1.41f;
                    var pad=rim+.077f*(Y*Sin(angle)+Z*Cos(angle));
                    m.Pipe(Coal,pad,pad+.003f*X,.033f,12);
                    m.Ring(Salt,pad+.003f*X,X,.033f,.002f,12);
                    if(outgrowth)m.Nodule(Wax,pad+.027f*Y,V(.033f,.066f,.057f),k,8);
                }
                m.Beam(Coal,centre+V(.014f,0,.105f*i),panel+V(.033f,-.094f,.067f*i),.011f,.012f);
            }
            for(int i=-3;i<=3;i++){
                var a=panel+V(.019f,-.149f,.068f*i);
                m.Pipe(i==2?Red:Coal,a,a+.027f*X,.025f,10);
                m.Box(Salt,a+V(.029f,.011f,.004f),V(.006f,.016f,.006f));
            }
            m.Box(Amber,panel+V(.014f,-.072f,.217f),V(.017f,.008f,.013f));
            for(int i=-3;i<=3;i++)
                m.Box(Pitch,panel+V(.013f,-.082f,.034f*i),V(.008f,.017f,.013f));
        }

        static void Horn(Cut m,Vector3 p,bool broken)
        {
            var seat=p+V(-.147f,.327f,0);
            m.Box(Pitch,p+Y*.06f,V(.381f,.121f,.43f));
            m.Box(Rust,p+Y*.116f,V(.387f,.028f,.443f));
            m.Pipe(Steel,seat-.23f*Y,seat,.036f,12);
            var mouth=seat+X*.373f;
            m.Pipe(Copper,seat,seat+X*.203f,.043f,16,.071f,false);
            m.Pipe(Scour,seat+.16f*X,seat+.19f*X,.062f,14);
            for(int i=0;i<24;i++){
                float angle=i*PI/12;
                var a=Cos(angle)*Z+Sin(angle)*Y;
                var b=Cos(angle+PI/12)*Z+Sin(angle+PI/12)*Y;
                if(broken&&i>3&&i<11)continue;
                var foot=seat+.203f*X;
                var lip=mouth+.186f*a;
                var edge=mouth+.186f*b;
                m.Face(Copper,foot+.071f*a,lip,edge,foot+.071f*b);
                m.Face(i%4==2?Wash:Rust,foot+.071f*b,edge,lip,foot+.071f*a);
                m.Pipe(Copper,lip,edge,.006f,6,-1,false);
            }
        }

        static void Hand(Cut m,Vector3 p)
        {
            var wrist=p+V(-.033f,.043f,0);
            m.Pipe(Calcite,wrist-.166f*X,wrist,.058f,12,.034f);
            m.Nodule(Wax,wrist+X*.058f,V(.083f,.037f,.072f),17,9,.091f);
            for(int i=-2;i<=2;i++){
                var knuckle=wrist+V(i==-2?.044f:.118f,.01f,.029f*i);
                var first=knuckle+V(i==-2?.049f:.057f,.024f,.011f*i);
                var end=first+V(.047f-.005f*Abs(i),-.034f,.007f*i);
                m.Pipe(Wax,knuckle,first,.014f,7,.011f);
                m.Nodule(Calcite,first,V(.014f,.012f,.014f),i,6,.06f);
                m.Pipe(Wax,first,end,.011f,7,.006f);
            }
        }

        static void Mask(Cut m,Vector3 p,bool husk)
        {
            var crown=p+V(0,husk?.043f:.149f,0);
            var size=husk?V(.116f,.044f,.097f):V(.098f,.135f,.102f);
            m.Nodule(Wax,crown,size,80,15,.047f,10);
            if(husk){
                m.Ring(Flowstone,crown+.028f*Y,Y,.066f,.012f,12);
                m.Pipe(Scour,crown+.032f*Y,crown+.047f*Y,.056f,12);
                return;
            }
            m.Nodule(Wax,crown+V(.038f,-.072f,0),V(.064f,.071f,.073f),72,10,.08f);
            for(int sign=-1;sign<=1;sign+=2){
                var socket=crown+V(.092f,.004f,.041f*sign);
                m.Nodule(Coal,socket,V(.008f,.014f,.022f),sign,8,.16f);
                m.Nodule(Calcite,socket+Y*.022f,V(.014f,.011f,.032f),sign,7);
                m.Nodule(Calcite,crown+V(.052f,-.022f,.069f*sign),V(.033f,.038f,.023f),sign,9);
            }
            m.Pipe(Wax,crown+.088f*X,crown+V(.123f,-.039f,0),.013f,7,.018f);
            m.Nodule(Coal,crown+V(.102f,-.079f,0),V(.007f,.026f,.019f),27,9,.07f);
            for(int i=-2;i<=2;i++){
                var tooth=crown+V(.109f,-.065f,.005f*i);
                m.Pipe(Salt,tooth,tooth-Y*(.009f+.003f*Sin(i)),.0019f,5,.0008f);
            }
        }
    }
}
