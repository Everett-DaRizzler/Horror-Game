using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    internal sealed partial class LandmarkRooms
    {
        public void Lookout()
        {
            Group("06 / Hemlock • matched floorboards, hearth and observation desk");
            for(int j=0;j<31;j++)
            {
                float z=-3.37f+.176f*j;
                float splice=-4.493f+.508f*(j%5);
                B((-5.949f+splice)/2,.01f,z,splice+5.947f,.018f,.174f,j%4==2?pine:oak);
                B((-1.301f+splice)/2,.01f,z,-splice-1.303f,.018f,.174f,j%3==2?oak:ash);
                for(int i=-1;i<=1;i+=2)
                    Bar(splice+i*.032f,.018f,.02f,z,.0041f,iron,6);
            }
            // Weather-resistant jamb trim returns into the cut in the west wall.
            B(-5.94f,.108f,-.69f,.058f,.202f,5.49f,oak);
            B(-3.644f,.108f,-3.429f,4.61f,.202f,.051f,oak);
            B(-3.638f,.108f,2.049f,4.61f,.202f,.051f,oak);
            B(-3.277f,2.304f,2.046f,3.41f,.14f,.078f,ash);
            // A short red runner, copper colour woven bands and a broken fringe.
            var wool=M("743c33","paint",.18f);
            B(-3.565f,.025f,-.764f,1.618f,.01f,2.093f,wool);
            for(int i=-1;i<=1;i+=2)
            {
                for(int j=0;j<3;j++)
                {
                    B(-3.565f+i*(.699f+.035f*j),.031f,-.764f,.023f,.001f,2.093f,j==1?paper:ink);
                    B(-3.565f,.0315f,-.764f+i*(.921f+.035f*j),1.61f,.001f,.023f,j==1?paper:ink);
                }
                for(int j=0;j<52;j++)
                    B(-4.355f+.031f*j,.025f,-.764f+i*1.063f,.009f,.004f,.043f+.012f*Cos(1.2f*j),paper,8*Sin(4.7f*j));
            }
            for(int j=-2;j<=2;j++)
                Box(V(-3.565f,.033f,-.764f+.329f*j),V(.206f,.002f,.206f),j%2==0?gum:ash,V(0,45,0));
            Stove();
            Flush(false);
            Group("06 / Hemlock • cot, plaid wool and folded linen");
            Cot();
            Flush(false);
            Group("06 / Hemlock • survey register, chart and range scope");
            Push(V(-2.871f,.019f,1.592f));
            Table(1.774f,.739f,.778f,oak);
            B(-.172f,.784f,.006f,.875f,.011f,.592f,paper);
            Panel(V(-.596f,.79f,-.277f),V(.253f,.79f,-.277f),V(.253f,.79f,.289f),V(-.596f,.79f,.289f),
                M("ffffff","Map",.29f),0,0,1,1);
            Logbook(V(.514f,.779f,-.103f),"FIRE LOG",7);
            Mug(V(.616f,.779f,.187f),gum);
            Rod(V(-.385f,.797f,-.077f),V(-.19f,.797f,-.218f),.006f,amber,6);
            // Brass lensatic compass with cardinal points and a two-tone needle.
            Bar(.124f,.79f,.807f,.125f,.068f,brass,22);
            Bar(.124f,.807f,.81f,.125f,.061f,paper,22);
            for(int i=0;i<16;i++)
            {
                float a=i*PI/8;
                Rod(V(.124f+.049f*Cos(a),.812f,.125f+.049f*Sin(a)),V(.124f+.057f*Cos(a),.812f,.125f+.057f*Sin(a)),.001f,ink,5);
            }
            Tri(V(.118f,.815f,.125f),V(.13f,.815f,.125f),V(.103f,.815f,.175f),oxblood);
            Tri(V(.118f,.815f,.125f),V(.13f,.815f,.125f),V(.145f,.815f,.075f),ink);
            Seat(.273f,0,-.788f,152);
            Pop();
            Push(V(-4.253f,.019f,1.445f),V(0,-19,0));
            Bound("Tripod spread",V(0,.681f,0),V(.544f,1.362f,.545f));
            for(int j=0;j<3;j++)
            {
                Push(Vector3.zero,V(0,j*120,0));
                for(int i=-1;i<=1;i+=2)
                    Beam(V(i*.034f,1.293f,.064f),V(i*.026f,.456f,.298f),.036f,.032f,pine);
                Beam(V(0,.872f,.181f),V(0,.018f,.432f),.037f,.041f,oak);
                B(0,.49f,.292f,.111f,.047f,.083f,brass);
                B(0,.025f,.432f,.047f,.047f,.055f,iron);
                Pop();
            }
            Bar(0,1.264f,1.344f,0,.119f,brass,18);
            Bar(0,1.347f,1.455f,0,.057f,iron);
            Rod(V(-.07f,1.368f,0),V(.07f,1.368f,0),.022f,brass);
            Push(V(0,1.451f,0),V(4,0,0));
            Disc(0,0,.291f,.058f,.572f,iron,22);
            Disc(0,0,.329f,.074f,.066f,brass,22);
            Disc(0,0,.337f,.065f,.009f,black,22);
            Disc(0,0,-.272f,.044f,.085f,brass,18);
            Disc(0,0,-.357f,.039f,.035f,rubber,18);
            for(int i=0;i<3;i++)Disc(0,0,-.173f+.199f*i,.062f,.028f,brass,18);
            Pop();
            Pop();
            Push(V(-5.93f,.02f,-1.407f),V(0,-90,0));
            for(int j=0;j<4;j++)
            {
                float h=.366f+.429f*j;
                B(0,h,-.181f,1.298f,.039f,.359f,oak);
                if(j%2==1)Files(V(-.551f,h+.021f,-.159f),j==3?15:9);
                for(int i=0;i<3;i++)
                {
                    float x=j%2==1?.502f-i*.115f:-.464f+i*.301f;
                    if(i==2&&j==3)continue;
                    for(int k=0;k<(j==0?2:1);k++)
                    {
                        float y=h+.021f+k*.153f;
                        Bar(x,y,y+.147f,-.183f,.057f,iron,12);
                        Bar(x,y+.016f,y+.129f,-.183f,.059f,i%2==1?enamel:oxblood,12);
                        Bar(x,y+.142f,y+.15f,-.183f,.061f,steel);
                    }
                }
            }
            foreach(int s in new[]{-1,1})B(s*.628f,1,-.161f,.038f,1.994f,.322f,oak);
            Bound("Supply shelves",V(0,.994f,-.167f),V(1.297f,1.987f,.341f));
            Pop();
            Lamp(V(-3.68f,2.326f,-1.346f),"ffd6a3",930,4.72f);
            SwitchForLast("Lookout pendant",V(-1.328f,1.224f,-.845f),90);
            Bar(-3.68f,2.56f,3.608f,-1.346f,.008f,black,7);
            Cone(V(-3.68f,2.478f,-1.346f),V(-3.68f,2.62f,-1.346f),.234f,.056f,gum,22);
            Bar(-3.68f,2.466f,2.477f,-1.346f,.223f,Glow("ffda93",311),20);
            Flush(false);
        }
        void Stove()
        {
            Push(V(-4.92f,.019f,.461f),V(0,0,0));
            Bound("Cast iron stove",V(0,.503f,0),V(.887f,1.006f,.714f));
            B(0,.023f,-.135f,1.198f,.046f,1.21f,iron);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Beam(V(.354f*i,.043f,.259f*j),V(.282f*i,.242f,.204f*j),.051f,.055f,iron);
            B(0,.526f,0,.754f,.581f,.632f,iron);
            B(0,.232f,0,.848f,.077f,.718f,black);
            B(0,.841f,0,.861f,.085f,.711f,iron);
            B(0,.552f,-.328f,.641f,.405f,.077f,black);
            B(0,.551f,-.37f,.582f,.349f,.041f,iron);
            B(.016f,.553f,-.396f,.498f,.267f,.022f,black);
            for(int i=0;i<13;i++)
                Ball(V(-.184f+.031f*i,.444f+.012f*Cos(i),-.404f),V(.058f,.033f,.018f),
                    i%4==0?Glow("d95b22",19):rubber,V(0,0,11*i));
            for(int i=-2;i<=2;i++)B(.014f+i*.081f,.555f,-.413f,.013f,.282f,.022f,iron);
            Rod(V(.284f,.552f,-.395f),V(.284f,.552f,-.497f),.021f,brass);
            Rod(V(.284f,.552f,-.493f),V(.423f,.552f,-.493f),.023f,ash);
            Bar(0,.877f,3.102f,0,.108f,iron,20);
            for(int i=0;i<4;i++)Bar(0,.881f+.674f*i,.954f+.674f*i,0,.12f,black,18);
            // Enamel kettle, lip, handle and spout.
            Push(V(-.241f,.885f,-.127f));
            Bar(0,0,.126f,0,.114f,gum,20);
            Cone(V(0,.123f,0),V(0,.18f,0),.114f,.077f,gum,22);
            Bar(0,.176f,.196f,0,.085f,steel,20);
            Bar(0,.196f,.231f,0,.026f,ash);
            Cone(V(0,.055f,-.069f),V(0,.174f,-.206f),.046f,.022f,steel,16);
            Cord(iron,.009f,V(-.105f,.111f,0),V(-.092f,.266f,0),V(-.057f,.291f,0),V(.057f,.291f,0),V(.092f,.266f,0),V(.105f,.111f,0));
            Rod(V(-.058f,.291f,0),V(.058f,.291f,0),.018f,ash);
            Pop();
            Pop();
        }
        void Cot()
        {
            Push(V(-4.027f,.019f,-2.846f));
            Bound("Single cot",V(0,.254f,0),V(2.228f,.508f,1.015f));
            for(int s=-1;s<=1;s+=2)
            {
                float x=1.059f*s;
                foreach(int t in new[]{-1,1})
                {
                    B(x,.358f,t*.454f,.075f,.716f,.071f,oak);
                    B(x,.714f,t*.454f,.083f,.03f,.077f,pine);
                }
                B(x,.653f,0,.066f,.08f,.894f,oak);
                for(int k=-3;k<=3;k++)B(x,.502f,k*.111f,.034f,.272f,.066f,oak);
                B(0,.301f,s*.449f,2.072f,.141f,.051f,ash);
            }
            B(0,.386f,0,2.049f,.177f,.879f,paper);
            Ball(V(-.761f,.529f,.018f),V(.518f,.154f,.791f),enamel,V(0,3,0));
            // Continuous blanket mesh with gravity folds over the foot and both long rails.
            // The striped weave follows the drape instead of projecting through it.
            var wool=M("7e4336","paint",.19f);
            var nap=M("66352a","paint",.2f);
            Vector3 Cloth(int i,int j)
            {
                float u=i/58f,v=j/38f;
                float side=Clamp01((Abs(v-.5f)-.33f)/.17f),foot=Clamp01((u-.851f)/.149f);
                float x=Lerp(-.568f,1.003f,Min(u/.851f,1))+.019f*Sin(PI*foot)+.015f*Sin(j*.42f);
                float z=Clamp((v-.5f)*1.466f,-.486f,.486f)+Sign(v-.5f)*side*.036f;
                float y=.495f-.223f*side-.112f*foot+.01f*Sin(5*v+i*.63f)+.008f*Cos(i*.28f+j*.79f);
                y+=.017f*Exp(-Pow((u-.06f)*30,2));
                return V(x,y,z+.019f*side*Sin(.75f*i));
            }
            for(int i=0;i<58;i++)for(int j=0;j<38;j++)
            {
                bool a=i%9<2,b=j%7<2;
                var m=i==0||i==1||j==0||j==37?paper:a&&b?black:a||b?nap:wool;
                Quad(Cloth(i,j),Cloth(i,j+1),Cloth(i+1,j+1),Cloth(i+1,j),m);
            }
            Pop();
        }
    }
}

