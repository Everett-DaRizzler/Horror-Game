using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    internal sealed partial class LandmarkRooms
    {
        // Gauge face is local XY. Dial positions and needles differ across live circuits.
        void Dial(float x,float y,float z,float r,float angle,string unit)
        {
            Push(V(x,y,z));
            Disc(0,0,0,r,.047f,iron,28);
            Disc(0,0,-.047f,r*.923f,.009f,brass,28);
            Disc(0,0,-.056f,r*.847f,.003f,paper,28);
            for(int i=0;i<=24;i++)
            {
                float a=(211f-10f*i)*Deg2Rad;
                var v=V(Cos(a),Sin(a),0);
                Beam(v*(i%4==0?.58f:.69f)*r+V(0,0,-.061f),v*(.793f*r)+V(0,0,-.061f),.022f*r,.0016f,i>=20?oxblood:ink);
            }
            var hand=V(Cos(angle*Deg2Rad),Sin(angle*Deg2Rad),0)*r;
            Beam(V(0,0,-.063f)-hand*.136f,V(0,0,-.063f)+hand*.677f,.033f*r,.003f,oxblood);
            Disc(0,0,-.063f,r*.082f,.005f,ink,9);
            Text(unit,V(0,-r*.365f,-.062f),.142f*r,ink);
            Disc(0,0,-.069f,r*.857f,.002f,Glass("aac7be",.13f),28);
            Pop();
        }
        void Rack(Vector3 p,int id)
        {
            Push(p);
            Bound("Rack "+id,V(0,1.01f,0),V(.697f,2.02f,.804f));
            B(0,1,0,.679f,2,.744f,iron);
            B(0,.098f,0,.713f,.194f,.783f,black);
            B(0,2.013f,0,.726f,.042f,.79f,steel);
            foreach(int side in new[]{-1,1})
            {
                B(side*.316f,1.094f,-.386f,.052f,1.85f,.043f,steel);
                B(side*.284f,1.094f,-.423f,.012f,1.85f,.049f,iron);
            }
            for(int u=0;u<9;u++)
            {
                float y=.303f+u*.18f;
                var finish=(id+u)%5==0?gum:(u%3==0?iron:rubber);
                B(0,y,-.398f,.572f,.172f,.064f,finish);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=.261f*side;
                    Disc(x,y+.055f,-.43f,.008f,.007f,steel,6);
                    Disc(x,y-.055f,-.43f,.008f,.007f,steel,6);
                }
                if(u==2 || u==6)
                {
                    for(int j=0;j<10;j++)
                    {
                        float x=(j-4.5f)*.046f;
                        Disc(x,y+.034f,-.433f,.015f,.008f,brass,10);
                        Disc(x,y+.034f,-.441f,.01f,.005f,black,8);
                        Disc(x,y-.036f,-.433f,.015f,.008f,steel,10);
                        Disc(x,y-.036f,-.441f,.01f,.005f,black,8);
                    }
                    continue;
                }
                if(u==7)
                {
                    Dial(-.148f,y,-.422f,.061f,122-11*id,"V");
                    Dial(.006f,y,-.422f,.061f,75+9*id,"A");
                    B(.164f,y,-.432f,.125f,.053f,.012f,paper);
                    Text("OUT",V(.164f,y,-.44f),.019f,ink);
                    continue;
                }
                for(int j=0;j<9;j++)B(-.189f,y-.057f+j*.014f,-.433f,.102f,.005f,.006f,black);
                for(int j=0;j<5;j++)
                {
                    Material m=(id+u+j)%8==0?lemon:(u*4+j+id)%5==1?mint:ink;
                    B(-.087f+j*.038f,y+.033f,-.435f,.026f,.017f,.012f,m);
                    B(-.087f+j*.038f,y-.031f,-.435f,.023f,.028f,.018f,steel);
                }
                Disc(.162f,y,-.434f,.054f,.009f,steel,16);
                Disc(.162f,y,-.443f,.047f,.045f,black,20);
                float a=2.67f*u+.741f*id;
                Rod(V(.162f,y,-.49f),V(.162f+.038f*Cos(a),y+.038f*Sin(a),-.49f),.0026f,paper,5);
            }
            for(int j=0;j<4;j++)
            {
                float x=.046f*(j-4.5f),b=.046f*(4.5f-j),h=.303f+6*.18f+.034f,d=.303f+2*.18f-.036f;
                Vector3 P(float t)=>V(Lerp(x,b,t)+Sin(PI*t)*(.06f*j-.12f),
                    Lerp(h,d,t)-.333f*Sin(PI*t),-.445f-.077f*Sin(PI*t)-.011f*j);
                for(int q=0;q<15;q++)
                    Rod(P(q/15f),P((q+1)/15f),.0075f,j==id%4?amber:j%2==0?oxblood:black,6);
            }
            B(0,1.909f,-.407f,.564f,.106f,.069f,gum);
            Text("LINK   0"+id,V(0,1.91f,-.445f),.047f,enamel);
            Pop();
        }
        void Switchboard(Vector3 pos,string name,int id)
        {
            Push(pos);
            B(0,.84f,0,.884f,1.68f,.456f,iron);
            Bound("Contactors • "+name,V(0,.862f,-.038f),V(.884f,1.724f,.56f));
            B(0,1.697f,0,.917f,.034f,.482f,steel);
            B(0,.875f,-.244f,.842f,1.53f,.044f,gum);
            B(0,1.54f,-.276f,.723f,.129f,.021f,enamel);
            Text(name,V(0,1.542f,-.289f),.065f,ink);
            for(int i=-1;i<=1;i++)
            {
                float x=.244f*i;
                Dial(x,1.29f,-.267f,.102f,67+44*i+id*9,i==0?"PSI":i<0?"V":"A");
                B(x,1.042f,-.281f,.154f,.067f,.03f,black);
                Text(i<0?"TRIP":i>0?"RUN":"RESET",V(x,1.042f,-.301f),.026f,enamel);
                Disc(x,.923f,-.274f,.057f,.041f,steel);
                Disc(x,.923f,-.316f,.043f,.025f,i<0?(id==1?red:oxblood):i>0?(id!=1?mint:gum):amber);
                for(int k=0;k<5;k++)
                    Box(V(x,.218f+.041f*k,-.28f),V(.18f,.017f,.036f),iron,V(-33,0,0));
            }
            Disc(0,.651f,-.28f,.104f,.072f,ink);
            Disc(0,.651f,-.352f,.086f,.013f,iron);
            Box(V(0,.651f,-.383f),V(.046f,.193f,.047f),black,V(0,0,id==1?63:19));
            for(int i=0;i<3;i++)
            {
                Bar(.417f,.134f+i*.683f,.242f+i*.683f,-.268f,.018f,steel,8);
                Bar(-.319f+i*.248f,1.71f,1.818f,0,.047f,iron);
            }
            Pop();
        }
        public void Relay()
        {
            Group("08 / Relay room • raised floor and overhead raceways");
            Push(V(6.714f,.26f,9));
            for(int j=0;j<=10;j++)
            {
                B(-3.06f+j*.612f,.002f,0,.009f,.003f,5.65f,iron);
                B(0,.002f,-2.82f+j*.564f,6.12f,.003f,.009f,iron);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*3.035f;
                B(x,.108f,0,.056f,.216f,5.645f,gum);
                B(x,2.635f,0,.123f,.092f,5.645f,iron);
                for(int j=0;j<17;j++)
                    B(x,1.387f,-2.73f+.34f*j,.029f,2.485f,.019f,steel);
            }
            for(int j=0;j<4;j++)
            {
                float x=-1.269f+j*.816f;
                Rack(V(x,.006f,2.287f),j+1);
                for(int i=-1;i<=1;i++)
                {
                    float a=x+.063f*i;
                    Cord(i==0?oxblood:black,.019f,V(a,2.023f,2.314f),V(a,2.277f,2.314f),
                        V(a+.069f,2.39f,2.314f),V(a+.238f,2.425f,2.314f));
                }
            }
            B(.009f,2.407f,2.309f,6.109f,.073f,.292f,iron);
            for(int i=-2;i<=2;i++)Bar(i*1.224f,2.435f,2.786f,2.312f,.017f,steel);
            B(-.054f,.013f,1.222f,3.686f,.021f,.915f,black);
            for(int j=0;j<94;j++)B(-1.834f+.039f*j,.025f,1.222f,.014f,.007f,.899f,rubber);
            CeilingStrip(0,2.771f,.69f,2650);
            SwitchForLast("Relay room light",V(-.146f,1.236f,-2.809f),180);
            Flush(false);
            Group("08 / Relay room • dispatch bench and service panels");
            Push(V(2.612f,0,-.52f),V(0,90,0));
            Table(2.55f,.768f,.796f,oak);
            // A CRT signal monitor and log terminal with the gain trim still on.
            B(-.384f,1.023f,.079f,.782f,.444f,.511f,ink);
            B(-.384f,1.024f,-.189f,.703f,.394f,.053f,iron);
            B(-.456f,1.024f,-.224f,.466f,.322f,.022f,black);
            for(int i=0;i<9;i++)B(-.649f+.048f*i,1.024f,-.237f,.0014f,.284f,.001f,gum);
            for(int i=0;i<6;i++)B(-.456f,.913f+.045f*i,-.237f,.429f,.0014f,.001f,gum);
            Vector3 Point(int j)=>V(-.669f+j*.005f,1.019f+.017f*Sin(j*.71f)+.082f*Sin(j*.222f),-.24f);
            for(int i=0;i<84;i++)Rod(Point(i),Point(i+1),.002f,mint,5);
            for(int i=0;i<4;i++)Disc(-.145f,.893f+i*.085f,-.207f,.029f,.059f,steel,11);
            Files(V(.474f,.801f,.166f),10);
            Logbook(V(.223f,.798f,-.114f),"SHIFT LOG",-11);
            Mug(V(.933f,.796f,-.171f),enamel);
            Seat(-.051f,.005f,-.914f,156);
            Pop();
            Push(V(-2.789f,0,.124f),V(0,-90,0));
            Switchboard(V(-.461f,0,0),"MAINS",0);
            Switchboard(V(.461f,0,0),"STANDBY",1);
            for(int j=0;j<6;j++)Bar(-.78f+j*.277f,1.71f,2.715f,0,.025f,steel,8);
            Pop();
            Pop();
            Flush(false);
        }
        public void Pump()
        {
            Group("09 / Pump room • isolators, pressure banks and service gallery");
            for(int j=0;j<3;j++)
            {
                float x=-1.033f+.95f*j;
                Switchboard(V(x,0,10.606f),j==2?"FEED":"PUMP 0"+(j+1),j);
                for(int i=0;i<3;i++)
                {
                    float a=x-.319f+.248f*i;
                    Cord(steel,.03f,V(a,1.771f,10.606f),V(a,2.33f+i*.132f,10.606f),V(a,2.358f+i*.132f,10.711f),V(a,2.358f+i*.132f,10.93f));
                }
            }
            for(int i=0;i<2;i++)
            {
                float x=-3.804f-i*2.616f;
                ZFeed(x);
                foreach(int s in new[]{-1,1})
                {
                    for(int j=0;j<6;j++)
                    {
                        float z=6.915f+j*.479f;
                        B(x+1.02f*s,.005f,z,.106f,.008f,.471f,amber);
                    }
                    // A series of embedded anchor studs on the existing concrete plinth.
                    for(int j=0;j<4;j++)
                    {
                        float z=7.282f+.651f*j;
                        Bar(x+s*.769f,.598f,.632f,z,.061f,iron);
                        Bar(x+s*.769f,.632f,.69f,z,.04f,steel,6);
                    }
                }
            }
            foreach(float x in new[]{-4.977f,-.84f})
            {
                CeilingStrip(x,3.333f,8.214f,3210);
                if(x< -2)SwitchForLast("Pump gallery light",V(-.988f,1.304f,5.448f),180);
                for(int i=-1;i<=1;i+=2)Bar(x+i*.593f,3.28f,4.409f,8.214f,.013f,steel);
            }
            for(int j=0;j<4;j++)
            {
                float y=3.097f+j*.171f;
                Rod(V(-8.655f,y,10.672f),V(2.247f,y,10.672f),.057f,j==0?gum:iron,12);
                for(int k=0;k<7;k++)Disc(-8.358f+1.703f*k,y,10.937f,.016f,.337f,steel,8);
            }
            for(int k=0;k<7;k++)B(-8.358f+1.703f*k,3.353f,10.594f,.05f,.803f,.036f,steel);
            B(-1.865f,.005f,8.247f,.52f,.007f,4.71f,iron);
            for(int j=0;j<83;j++)B(-1.865f,.01f,5.931f+j*.056f,.485f,.008f,.029f,black);
            B(-.121f,.009f,9.549f,3.14f,.014f,.829f,rubber);
            for(int i=0;i<46;i++)B(-1.649f+i*.068f,.017f,9.549f,.013f,.006f,.815f,black);
            Push(V(1.81f,0,7.953f),V(0,90,0));
            Table(2.42f,.739f,.925f,oak);
            Logbook(V(-.617f,.925f,-.027f),"FLOW RATE",-17);
            B(0,1.662f,.377f,2.33f,1.092f,.052f,gum);
            for(int j=0;j<6;j++)
            {
                float x=-.829f+.272f*j;
                float y=1.912f-.04f*j;
                Disc(x,y,.354f,.014f,.068f,brass);
                float length=.183f+j*.057f;
                Bar(x,y-length,y-.019f,.307f,.015f,steel,8);
                Disc(x,y,.328f,.035f,.024f,steel,10);
                Disc(x,y,.3f,.018f,.003f,ink,8);
                Disc(x,y-length,.324f,.035f+j*.003f,.03f,steel,10);
                Disc(x,y-length,.292f,.022f+j*.003f,.003f,ink,8);
            }
            B(.786f,1.09f,.007f,.548f,.328f,.351f,oxblood);
            B(.786f,1.206f,.007f,.565f,.065f,.364f,iron);
            for(int i=-1;i<=1;i+=2)B(.786f+.168f*i,1.183f,-.181f,.052f,.108f,.018f,steel);
            Pop();
            Flush(false);
        }
        void ZFeed(float x)
        {
            // Suction pipe, elbow coupling, guard and discharge dial.
            float z=9.623f;
            Rod(V(x,1.214f,9.282f),V(x,1.214f,z),.308f,gum,24);
            Bar(x,1.212f,4.39f,z,.241f,gum,22);
            Ball(V(x,1.214f,z),V(.61f,.61f,.61f),gum);
            Bound("Pump discharge",V(x,2.02f,z),V(.492f,2.852f,.492f));
            for(int i=0;i<3;i++)
            {
                float h=1.681f+1.072f*i;
                Bar(x,h,h+.093f,z,.319f,iron,22);
                for(int k=0;k<10;k++)
                    Bar(x+.278f*Cos(.2f*PI*k),h-.024f,h+.117f,z+.278f*Sin(.2f*PI*k),.019f,steel,6);
            }
            Bar(x+.533f,1.581f,2.299f,8.699f,.028f,brass);
            Dial(x+.533f,2.283f,8.702f,.161f,87+11*x,"PSI");
            B(x,1.913f,8.575f,.487f,.143f,.042f,iron);
            Bar(x,1.765f,1.913f,8.575f,.022f,steel,8);
            Text(x< -6?"NO. 02":"NO. 01",V(x,1.911f,8.551f),.06f,paper);
            for(int j=-1;j<=1;j+=2)
            {
                B(x+j*.543f,.72f,8.52f,.181f,.235f,1.451f,iron);
                B(x+j*.543f,.643f,8.52f,.306f,.075f,1.526f,steel);
            }
        }
    }
}

