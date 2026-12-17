using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    internal sealed partial class LandmarkRooms
    {
        // Register the point light just authored by Kit.Lamp, before adding any other child.
        void SwitchForLast(string label,Vector3 at,float yaw)
        {
            var fixture=Kit.parent.GetChild(Kit.parent.childCount-1).GetComponent<Light>();
            AccessBuilder.Switch(label,at,yaw,fixture);
        }
        public void Hall()
        {
            Group("04 / Hall • stairs and proscenium");
            for(int i=0;i<3;i++)
            {
                float rise=.15f*(i+1),z=9.244f+.326f*i;
                B(-4.462f,.48f+.5f*rise,z,1.781f,rise,.333f,ash);
                B(-4.462f,.48f+rise,z,1.809f,.035f,.352f,oak);
                B(-4.462f,.499f+rise,z-.141f,1.79f,.006f,.026f,brass);
            }
            for(int i=-1;i<=1;i+=2)
            {
                float x=-4.458f+.861f*i;
                Bar(x,.561f,1.564f,9.173f,.027f,iron);
                Bar(x,1.075f,2.017f,10.188f,.027f,iron);
                Rod(V(x,1.563f,9.173f),V(x,2.017f,10.188f),.031f,ash,12);
            }
            Flush(true);
            Group("04 / Hall • lectern and meeting register");
            Push(V(.323f,1.081f,11.053f));
            Bound("Lectern",V(0,.537f,0),V(.798f,1.074f,.449f));
            B(0,.048f,0,.836f,.098f,.516f,ash);
            B(0,.517f,0,.722f,.951f,.39f,oak);
            B(0,.558f,-.201f,.567f,.692f,.039f,ash);
            for(int i=0;i<7;i++)
                B((i-3)*.072f,.567f,-.224f,.068f,.673f,.021f,oak);
            Box(V(0,1.022f,0),V(.887f,.093f,.57f),ash,V(11,0,0));
            Box(V(0,1.082f,.016f),V(.302f,.021f,.347f),paper,V(11,0,0));
            B(0,1.071f,.253f,.841f,.04f,.039f,oak);
            Disc(0,.707f,-.233f,.158f,.021f,brass,28);
            Disc(0,.707f,-.254f,.135f,.011f,gum,28);
            Text("AR",V(0,.707f,-.269f),.087f,enamel);
            Bar(-.31f,1.092f,1.139f,-.191f,.042f,black);
            Cord(iron,.011f,V(-.31f,1.129f,-.191f),V(-.31f,1.317f,-.191f),V(-.27f,1.385f,-.119f),V(-.163f,1.42f,.01f));
            Rod(V(-.163f,1.42f,.01f),V(-.112f,1.437f,.093f),.029f,black,14);
            Cord(black,.007f,V(-.31f,1.085f,-.191f),V(-.448f,1.097f,-.111f),V(-.452f,.054f,-.084f),
                V(-.523f,.007f,-.064f),V(-.843f,.007f,.068f),V(-.987f,.007f,.268f),V(-1.05f,.007f,.759f),V(-1.663f,.007f,1.432f));
            Pop();
            // Framed fabric crest under the proscenium.
            B(.382f,3.149f,13.211f,3.535f,.842f,.062f,gum);
            Text("ALDER  REACH",V(.385f,3.237f,13.171f),.259f,paper);
            Text("COMMUNITY  HALL",V(.384f,2.991f,13.171f),.109f,paper);
            for(int i=-1;i<=1;i+=2)
            {
                B(.382f,3.149f+.399f*i,13.159f,3.544f,.033f,.036f,brass);
                B(.382f+1.742f*i,3.149f,13.159f,.034f,.796f,.036f,brass);
                float x=.391f+4.91f*i;
                B(x,2.717f,12.642f,.991f,3.256f,.302f,oxblood);
                for(int k=0;k<15;k++)
                    Bar(x-.469f+k*.067f,1.105f,4.342f,12.478f+.031f*Cos(k*2.8f),.054f,oxblood,8);
                B(x,1.964f,11.428f,.638f,1.739f,.668f,black);
                Bound("Speaker",V(x,1.956f,11.428f),V(.652f,1.751f,.672f));
                for(int j=0;j<3;j++)
                {
                    Disc(x,1.418f+.517f*j,11.092f,.242f,.039f,iron,26);
                    Disc(x,1.418f+.517f*j,11.051f,.224f,.016f,rubber,26);
                    Disc(x,1.418f+.517f*j,11.032f,.078f,.031f,black,16);
                }
            }
            Lamp(V(.302f,3.418f,11.732f),"ffd7a4",4950,6.67f);
            SwitchForLast("Stage lights",V(-4.205f,1.71f,.213f),180);
            Flush(false);
            Group("04 / Hall • hot water, enamel and subscriptions");
            Push(V(-7.192f,.48f,5.345f),V(0,-90,0));
            Table(3.347f,.818f,.757f,oak);
            Logbook(V(-1.236f,.759f,-.039f),"SIGN IN",-13);
            for(int j=0;j<2;j++)
            {
                float x=.613f+j*.554f;
                Bar(x,.757f,.869f,.015f,.183f,iron,22);
                Bar(x,.869f,1.312f,.015f,.168f,steel,24);
                Bar(x,1.308f,1.346f,.015f,.184f,iron,22);
                Cone(V(x,1.345f,.015f),V(x,1.378f,.015f),.162f,.044f,steel,22);
                Bar(x,1.364f,1.411f,.015f,.042f,black);
                Disc(x,.937f,-.144f,.023f,.105f,iron);
                Bar(x,.898f,1.007f,-.23f,.018f,black);
                B(x,1.117f,-.157f,.181f,.078f,.016f,gum);
                Text(j==0?"COFFEE":"WATER",V(x,1.117f,-.168f),.031f,enamel);
                for(int i=-1;i<=1;i+=2)
                    B(x+.193f*i,1.228f,.014f,.073f,.055f,.094f,black);
            }
            for(int i=0;i<6;i++)
            for(int j=0;j<3;j++)
                if(i+j!=3)Mug(V(-.797f+i*.16f,.757f,.17f-.159f*j),i%4==0?gum:enamel);
            Pop();
            Flush(false);
        }

        public void Ranger()
        {
            Group("10 / District office • field packs and wet gear");
            Push(V(-2.161f,.019f,-3.465f),V(0,-90,0));
            B(0,1.813f,0,1.703f,.158f,.081f,oak);
            B(0,2.018f,-.156f,1.744f,.064f,.368f,ash);
            for(int i=0;i<5;i++)
            {
                float x=-.644f+.322f*i;
                Disc(x,1.808f,-.044f,.028f,.078f,brass);
                Bar(x,1.799f,1.866f,-.12f,.014f,brass);
            }
            for(int j=-1;j<=1;j+=2)
            {
                float x=.493f*j;
                var finish=j>0?gum:oxblood;
                B(x,1.375f,-.16f,.453f,.518f,.252f,finish);
                Ball(V(x,1.624f,-.161f),V(.464f,.187f,.257f),finish);
                B(x,1.331f,-.311f,.367f,.235f,.092f,finish);
                B(x,1.427f,-.362f,.389f,.041f,.018f,ash);
                for(int s=-1;s<=1;s+=2)
                {
                    B(x+.116f*s,1.417f,-.301f,.035f,.567f,.041f,ash);
                    B(x+.116f*s,1.368f,-.372f,.058f,.053f,.021f,brass);
                    Cord(ash,.017f,V(x+.112f*s,1.691f,-.224f),V(x+.116f*s,1.724f,-.137f),V(x+.025f*s,1.835f,-.106f));
                }
            }
            B(0,.354f,-.165f,1.694f,.082f,.366f,oak);
            for(int i=-1;i<=1;i+=2)B(.765f*i,.175f,-.165f,.059f,.35f,.298f,ash);
            for(int i=0;i<4;i++)
            {
                float x=-.56f+.178f*i;
                Ball(V(x,.443f,-.212f),V(.164f,.116f,.317f),black);
                Cone(V(x,.451f,-.164f),V(x,.753f,-.164f),.061f,.079f,i<2?gum:rubber,14);
                Bar(x,.748f,.759f,-.164f,.084f,amber);
                Bar(x,.758f,.761f,-.164f,.072f,black);
            }
            Bound("Field packs",V(0,.81f,-.181f),V(1.704f,1.616f,.369f));
            Files(V(-.567f,2.05f,-.14f),13);
            Pop();
            CeilingStrip(.592f,2.566f,-2.064f,886);
            SwitchForLast("Office light",V(-.698f,1.225f,-.142f),0);
            Flush(false);
        }
    }
}

