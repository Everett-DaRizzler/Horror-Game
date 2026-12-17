using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class WorksBuilder
    {
        void Transformer()
        {
            Begin("08 / Supply pad • cooling bank, porcelain bushings and sealed trunk");
            Push(V(11.771f,0,8.184f));
            B(0,.102f,0,3.021f,.219f,3.683f,cement);
            B(0,.215f,0,2.941f,.024f,3.59f,slab);
            B(0,.847f,.113f,1.689f,1.17f,1.536f,jade);
            B(0,.314f,.113f,1.886f,.133f,1.848f,iron);
            B(0,1.462f,.113f,1.838f,.085f,1.674f,cast);
            B(0,1.521f,.113f,1.907f,.047f,1.729f,steel);
            Block(0,.783f,.093f,2.345f,1.551f,1.941f);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<14;i++)
                {
                    float z=-.518f+i*.094f;
                    B(.978f*side,.896f,z,.336f,.901f,.027f,jade);
                    B(1.138f*side,.896f,z,.026f,.902f,.041f,steel);
                    if(i%2==0)Y(.85f*side,1.562f,z,.031f,.039f,iron,6);
                }
                Z(.967f*side,.417f,.092f,.051f,1.488f,cast,10);
                Z(.967f*side,1.395f,.092f,.051f,1.488f,cast,10);
                for(int j=-1;j<=1;j+=2)
                {
                    B(1.284f*side,.317f,j*1.532f,.301f,.202f,.307f,cast);
                    Y(1.284f*side,.697f,j*1.532f,.067f,.874f,yellow,12);
                    Y(1.284f*side,1.041f,j*1.532f,.071f,.067f,ink,12);
                }
            }
            Cabinet(0,.904f,-.656f,1.338f,.943f,.248f,blue,2,true);
            for(int j=0;j<3;j++)
            {
                float x=-.542f+j*.542f;
                Y(x,1.596f,.109f,.128f,.136f,cast,16);
                Y(x,1.789f,.109f,.046f,.397f,paper,14);
                for(int k=0;k<5;k++)
                    Cone(V(x,1.669f+.062f*k,.109f),V(x,1.703f+.062f*k,.109f),.103f,.067f,paper,15);
                Y(x,1.986f,.109f,.056f,.088f,brass,8);
                Cable(rubber,.021f,V(x,1.994f,.109f),V(x,2.155f,.302f),V(x-.058f,2.239f,.541f),V(x-.067f,2.149f,.81f),
                    V(x,1.969f,1.038f),V(x,1.474f,1.163f),V(x,.591f,1.164f),V(x-.124f,.396f,1.295f),V(-1.887f,.394f,1.295f+j*.084f));
                X(-1.178f,.394f,1.295f+j*.084f,.054f,1.357f,cast,8);
            }
            for(int i=0;i<4;i++)B(-1.214f+.356f*i,.304f,1.379f,.075f,.173f,.393f,steel);
            Pop();
        }
        void RadioShell()
        {
            Begin("08 / Radio hut • gravel stop, side returns and service doors");
            void Side(Vector3 origin,float yaw,float width,int side)
            {
                Push(origin,V(0,yaw,0));
                for(int i=0;i<3;i++)
                {
                    float x=-.5f*width+i*width/3;
                    Strip(x,x+width/3,.251f,3.047f,-.004f,face,.002f,.996f);
                    B(x,1.627f,-.023f,.036f,2.831f,.048f,cast);
                }
                for(int i=0;i<13;i++)B(0,.383f+.212f*i,-.009f,width,.012f,.011f,cement);
                B(0,3.161f,-.212f,width+.392f,.153f,.065f,cast);
                B(0,3.239f,-.21f,width+.365f,.045f,.141f,steel);
                for(int j=0;j<14;j++)
                {
                    float x=-.478f*width+j*width*.0734f;
                    Screw(x,3.144f,-.246f,.013f);
                    if(j%2==0)Scar(x,3.211f,-.249f,.012f,R(.026f,.118f),rust);
                }
                if(side==1)
                {
                    Intake(.98f,2.219f,-.034f,2.462f,1.132f,10,steel);
                    Intake(-1.625f,2.22f,-.034f,1.715f,1.124f,10,cast);
                    Cabinet(-.391f,.952f,-.024f,1.34f,.789f,.258f,jade,2,true);
                }
                else if(side==2)
                {
                    Intake(-1.68f,1.975f,-.042f,1.935f,1.131f,10,jade);
                    Cabinet(-1.683f,.806f,-.043f,1.362f,.893f,.273f,steel,2,false);
                    for(int j=0;j<5;j++)
                        Y(-2.361f+j*.127f,.703f,-.156f,.027f,1.296f,iron,9);
                }
                else for(int k=0;k<3;k++)Intake(-1.716f+1.714f*k,2.269f,-.023f,1.226f,.817f,8,cast);
                for(int k=0;k<2;k++)
                {
                    float y=2.82f+.116f*k;
                    X(0,y,-.106f,.031f,width,ink,9);
                    for(int j=0;j<5;j++)
                        B(-width*.4f+j*width*.2f,y,-.078f,.049f,.083f,.161f,steel);
                }
                Pop();
            }
            Side(V(9.969f,0,9),-90,6,1);
            Side(V(6.714f,0,12.003f),180,6.491f,2);
            Side(V(3.461f,0,9),90,6,3);
            B(6.715f,3.206f,5.793f,6.918f,.058f,.093f,cast);
            for(int j=0;j<12;j++)Screw(3.534f+j*.578f,3.21f,5.744f,.012f);
            Y(9.771f,1.629f,5.859f,.082f,3.137f,cast,12);
            for(int j=0;j<4;j++)
            {
                float y=.29f+.814f*j;
                Y(9.771f,y,5.859f,.097f,.054f,steel,12);
                B(9.771f,y,5.951f,.249f,.071f,.119f,iron);
            }
            Cable(cast,.081f,V(9.771f,.156f,5.859f),V(9.772f,.106f,5.705f),V(9.776f,.1f,5.357f));
            B(9.769f,.011f,5.071f,.456f,.027f,.862f,ink);
            for(int i=0;i<13;i++)B(9.767f,.034f,4.683f+.063f*i,.434f,.025f,.026f,steel);
            Cabinet(7.415f,1.472f,5.984f,1.278f,1.444f,.269f,cast,2,true);
            for(int j=0;j<3;j++)
            {
                float x=7.128f+.183f*j;
                Y(x,.411f,5.821f,.037f,.751f,iron,9);
                Y(x,2.432f,5.84f,.031f,.516f,iron,9);
                Y(x,.679f,5.821f,.052f,.091f,steel,10);
            }
            Text("NORTH SPUR",V(7.467f,2.415f,5.956f),.083f,paper);
            B(7.466f,2.415f,5.977f,1.042f,.182f,.022f,jade);
            Intake(4.665f,2.074f,5.914f,.517f,.483f,5,steel);
            B(5.648f,.17f,5.483f,1.353f,.017f,.572f,ink);
            for(int i=0;i<11;i++)B(5.648f,.185f,5.234f+.049f*i,1.321f,.011f,.017f,cast);
            B(5.648f,.158f,5.074f,1.652f,.028f,.064f,steel);
            for(int j=0;j<3;j++)
            {
                float x=3.737f+j*.115f;
                for(int k=0;k<2;k++)Y(x,1.894f+.514f*k,5.864f,.047f,.063f,cast,10);
            }
            for(int k=0;k<3;k++)
            {
                float z=6.53f+k*1.714f;
                B(2.666f,.096f,z,1.469f,.163f,1.452f,cement);
                for(int s=-1;s<=1;s+=2)
                {
                    B(1.949f,.774f,z+.599f*s,.066f,1.207f,.083f,steel);
                    X(1.89f,1.271f,z+.599f*s,.024f,.057f,iron,6);
                }
                for(int i=0;i<3;i++)Z(1.953f,.401f+.056f*i,z,.014f,1.152f,cast,7);
                Y(2.666f,1.491f,z,.094f,.043f,cast,16);
                for(int s=0;s<3;s++)
                {
                    float r=.183f+s*.119f;
                    Ring(V(2.666f,1.493f,z),V(r,0,0),V(0,0,r),.008f,iron,18);
                }
            }
        }
        void RadioYard()
        {
            Begin("08 / Feed cables • ladder bridges and relay tower baseframes");
            Push(V(5.685f,0,13.73f),V(0,15,0));
            for(int k=0;k<4;k++)
            {
                Push(Vector3.zero,V(0,k*90,0));
                B(-1.349f,.672f,-1.349f,.536f,.063f,.528f,cast);
                for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                    Y(-1.349f+i*.176f,.745f,-1.349f+j*.176f,.041f,.093f,steel,6);
                for(int j=0;j<4;j++)
                {
                    float w=1.349f-j*.077f;
                    B(-w,j*2.24f+.107f,-w,.236f,.297f,.174f,cast);
                    for(int i=-1;i<=1;i+=2)
                        Z(-w+.067f*i,j*2.24f+.115f,-w-.109f,.024f,.073f,steel,6);
                }
                Pop();
            }
            for(int k=0;k<4;k++)
            {
                float x=-.169f+.092f*k;
                Y(x,6.632f,.364f,.033f,11.14f,ink,8);
                Cable(ink,.033f,V(x,1.072f,.364f),V(x,.856f,.281f),V(x,.761f,.124f),V(x,.744f,-1.912f));
            }
            for(int i=0;i<12;i++)
            {
                B(0,1.1f+i*.943f,.302f,.534f,.067f,.155f,steel);
                B(0,.692f,.311f-i*.181f,.51f,.059f,.06f,cast);
            }
            for(int side=-1;side<=1;side+=2)B(side*.232f,.714f,-.829f,.033f,.132f,2.396f,cast);
            Pop();
            Begin("08 / Service supplies • spares locker, hose hook and gravel edge");
            B(8.644f,.383f,5.459f,1.309f,.733f,.747f,blue);
            B(8.643f,.765f,5.458f,1.383f,.063f,.793f,cast);
            Block(8.644f,.391f,5.459f,1.382f,.785f,.781f);
            for(int s=-1;s<=1;s+=2)
            {
                B(8.644f+.41f*s,.675f,5.064f,.065f,.192f,.039f,iron);
                Screw(8.644f+.41f*s,.621f,5.038f,.013f);
            }
            B(8.647f,.441f,5.071f,.684f,.134f,.024f,iron);
            Text("SPARES",V(8.647f,.439f,5.051f),.075f,paper);
            B(8.864f,1.929f,5.936f,.255f,.084f,.238f,cast);
            for(int i=0;i<5;i++)
                Ring(V(8.854f+.013f*Sin(i),1.596f,5.854f-i*.031f),V(.277f+.012f*Cos(i),0,0),V(0,.33f,.017f),.019f,rubber,19);
            Cable(rubber,.019f,V(9.104f,1.591f,5.784f),V(9.17f,1.366f,5.823f),V(9.128f,1.022f,5.842f),V(8.994f,.889f,5.721f));
            for(int k=0;k<6;k++)
            {
                float x=1.71f-.1935f*k,z=4.61f+2.766f*k;
                Y(x,.152f,z,.121f,.296f,cement,12);
                Y(x,.306f,z,.103f,.039f,cast,10);
                for(int j=0;j<4;j++)X(x-.059f,.367f+.627f*j,z,.017f,.071f,steel,6);
                if(k==5)continue;
                for(int j=0;j<8;j++)
                {
                    float xx=x-.081f-R(.09f,.19f),zz=z+j*.343f;
                    float rad=R(.044f,.169f);
                    Ball(V(xx,0,zz),V(rad,rad*.83f,rad*1.12f),j%3==1?mud:rock,V(11,R(0,180),8));
                    Quad(V(xx,.008f,zz),V(xx-.051f,.008f,zz+.39f),V(xx+R(-.297f,-.116f),.009f,zz+.333f),V(xx-.134f,.009f,zz),silt);
                }
            }
            Push(V(1.71f,0,4.61f),V(0,-35,0));
            B(.731f,1.327f,-.027f,.565f,.396f,.033f,iron);
            B(.731f,1.327f,-.047f,.529f,.357f,.013f,paper);
            B(.731f,1.41f,-.059f,.512f,.139f,.012f,red);
            Text("DANGER",V(.731f,1.41f,-.069f),.081f,paper);
            Text("HIGH VOLTAGE",V(.731f,1.241f,-.064f),.052f,ink);
            for(int s=-1;s<=1;s+=2)Screw(.731f+.214f*s,1.316f,-.06f,.01f);
            Pop();
        }
        void Relay(){RadioShell();Transformer();RadioYard();}
    }
}
