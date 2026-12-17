using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    internal sealed partial class LandmarkRooms
    {
        public void Mill()
        {
            // The first clear structural bay between the pallet stack and the dust collector.
            // The shed is otherwise open on its long side. Keep the cross-aisle clear.
            Group("07 / Saw shed • tally office shell and wired observation lights");
            Push(V(13.94f,.138f,9.335f));
            B(0,.021f,1.96f,4.774f,.042f,4.054f,ash);
            B(0,2.711f,1.96f,4.908f,.15f,4.199f,iron);
            B(0,2.613f,1.96f,4.722f,.059f,3.97f,paper);
            B(0,1.316f,3.92f,4.73f,2.632f,.124f,oak);
            B(0,1.31f,3.85f,4.623f,2.61f,.027f,paper);
            B(2.311f,1.316f,1.96f,.126f,2.632f,3.93f,gum);
            B(2.242f,1.31f,1.96f,.021f,2.61f,3.828f,paper);
            B(-2.115f,1.311f,0,.492f,2.622f,.128f,gum);
            B(-1.328f,2.403f,0,1.137f,.437f,.128f,gum);
            B(-.693f,1.311f,0,.304f,2.622f,.128f,gum);
            B(2.218f,1.311f,0,.288f,2.622f,.128f,gum);
            void Sash(float w,int panes)
            {
                B(0,.516f,0,w,1.032f,.132f,gum);
                B(0,2.372f,0,w,.536f,.132f,gum);
                B(0,1.561f,0,w,1.106f,.009f,Glass("9cb1a9",.235f));
                B(0,1.011f,0,w+.14f,.087f,.238f,oak);
                B(0,2.12f,0,w+.138f,.092f,.194f,enamel);
                for(int i=0;i<=panes;i++)
                    B(-w*.5f+w*i/panes,1.548f,0,.057f,1.117f,.16f,enamel);
                for(int j=0;j<panes*5;j++)
                    B(-w*.5f+w*(j+.5f)/(panes*5),.488f,-.074f,.012f,.946f,.029f,iron);
            }
            Push(V(.766f,0,0)); Sash(2.62f,3); Pop();
            Push(V(-2.31f,0,1.96f),V(0,90,0)); Sash(3.935f,4); Pop();
            foreach(float x in new[]{-1.883f,-.795f})
                B(x,1.126f,0,.074f,2.196f,.215f,ash);
            B(-1.339f,2.19f,0,1.15f,.085f,.224f,ash);
            B(-1.339f,.047f,-.041f,1.108f,.023f,.243f,steel);
            AccessBuilder.Door("Mill tally office",V(-1.339f,.058f,.01f),1.014f,2.09f,0,false,2);
            Flush(true);
            Group("07 / Tally office • veneer, ledger and punched time cards");
            for(int j=0;j<27;j++)
                B(.004f,.046f,.12f+.141f*j,4.515f,.008f,.139f,j%5==0?pine:oak);
            B(-1.342f,2.391f,-.082f,1.758f,.288f,.055f,enamel);
            Text("TALLY OFFICE",V(-1.342f,2.391f,-.115f),.134f,ink);
            for(int i=-1;i<=1;i+=2)
                Disc(-1.342f+.812f*i,2.391f,-.11f,.013f,.009f,iron,6);
            for(int j=0;j<3;j++)
            {
                B(0,2.546f,.472f+j*1.46f,4.52f,.095f,.088f,oak);
                B(0,2.502f,.472f+j*1.46f,4.52f,.021f,.096f,ash);
            }
            B(0,.135f,3.815f,4.531f,.19f,.058f,oak);
            B(2.207f,.139f,1.945f,.058f,.189f,3.714f,oak);
            CeilingStrip(0,2.583f,2.687f,1735);
            SwitchForLast("Tally office light",V(-.638f,1.324f,.076f),180);
            Push(V(-.206f,.05f,3.357f));
            Table(3.236f,.804f,.774f,ash);
            Files(V(-1.379f,.775f,.211f),11);
            Logbook(V(-.629f,.775f,-.097f),"TALLY  07",12);
            Mug(V(-1.117f,.776f,-.174f),enamel);
            // A paper-fed adding machine, spool and individual ivory keys.
            Push(V(.043f,.775f,.023f),V(0,-11,0));
            B(0,.035f,0,.309f,.07f,.371f,gum);
            B(0,.099f,.109f,.32f,.158f,.166f,iron);
            Rod(V(-.092f,.176f,.115f),V(.092f,.176f,.115f),.057f,paper,16);
            B(0,.229f,.059f,.151f,.115f,.006f,paper);
            for(int j=0;j<6;j++)B(.018f,.193f+j*.012f,.055f,.076f,.002f,.002f,ink);
            for(int i=0;i<6;i++)for(int j=0;j<4;j++)
                B(-.122f+.048f*i,.079f,-.149f+.044f*j,.036f,.026f,.031f,i>3?oxblood:enamel);
            Pop();
            B(.956f,.914f,.144f,.947f,.278f,.269f,rubber);
            for(int i=-1;i<=1;i++)
            {
                float x=.958f+i*.304f;
                B(x,.915f,-.001f,.296f,.247f,.033f,gum);
                Dial(x,.927f,-.015f,.092f,76+i*37,i==0?"RPM":"A");
            }
            B(.955f,.799f,-.162f,.94f,.048f,.254f,iron);
            for(int j=0;j<6;j++)
            {
                float x=.587f+j*.144f;
                Bar(x,.815f,.842f,-.167f,.048f,black);
                Bar(x,.842f,.875f,-.167f,.038f,j==0?red:j==1?amber:j==5?mint:gum);
            }
            Seat(.196f,.001f,-.885f,159);
            Pop();
            // Shift slots, clock, day tickets and a worn pencil on its string.
            Push(V(2.22f,0,1.81f),V(0,90,0));
            B(0,1.37f,0,1.176f,1.316f,.102f,ash);
            B(0,1.375f,-.058f,1.083f,1.223f,.027f,iron);
            for(int row=0;row<6;row++)
            for(int col=0;col<5;col++)
            {
                float x=(col-2)*.206f, y=.859f+row*.192f;
                if((col+3*row)%5!=2)
                {
                    B(x,y+.046f,-.099f,.159f,.198f,.017f,col==3?paper:enamel);
                    for(int i=0;i<3;i++)B(x-.008f,y+.063f+.021f*i,-.109f,.104f,.005f,.002f,ink);
                }
                B(x,y,-.124f,.195f,.089f,.031f,gum);
                Text((1+col+row*5).ToString("00"),V(x,y,-.141f),.033f,paper);
            }
            B(-.962f,1.431f,-.098f,.592f,.738f,.203f,iron);
            Disc(-.961f,1.546f,-.202f,.218f,.023f,black,32);
            Disc(-.961f,1.546f,-.226f,.202f,.011f,enamel,32);
            for(int k=1;k<=12;k++)
                Text(k.ToString(),V(-.961f+.168f*Sin(k*PI/6),1.546f+.168f*Cos(k*PI/6),-.24f),.03f,ink);
            Rod(V(-.961f,1.546f,-.242f),V(-1.063f,1.61f,-.242f),.007f,ink,6);
            Rod(V(-.961f,1.546f,-.243f),V(-.812f,1.52f,-.243f),.005f,ink,6);
            B(-.961f,1.201f,-.257f,.37f,.037f,.17f,brass);
            B(-.961f,1.221f,-.236f,.206f,.021f,.072f,black);
            Pop();
            Pop();
            Flush(false);
        }
    }
}

