using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class WorksBuilder
    {
        void Mill()
        {
            LogField();
            MillEnvelope();
            Transfer();
            Undercover();
            WestYard();
        }
        void MillEnvelope()
        {
            Begin("07 / Saw shed • wet pours, channel drain and post shoes");
            for(int j=0;j<14;j++)
            {
                float z=3.895f+4.39f*j;
                for(int i=0;i<4;i++)
                {
                    float a=7.52f+3.635f*i;
                    Panel(V(a,.1365f,z+4.383f),V(a+3.627f,.1365f,z+4.383f),
                          V(a+3.627f,.1365f,z),V(a,.1365f,z),slab,R(0,1),R(0,1),.957f,1.18f);
                    if(i!=0)B(a-.003f,.1359f,z+2.19f,.012f,.002f,4.384f,tar);
                    B(a+1.81f,.1359f,z,3.627f,.002f,.016f,tar);
                }
                B(7.511f,.073f,z+2.19f,.02f,.129f,4.38f,cast);
            }
            for(int i=0;i<=10;i++)
            {
                float z=4.21f+6.084f*i;
                foreach(float x in new[]{6.94f,22.06f})
                {
                    for(int k=0;k<4;k++)
                    {
                        Push(V(x,0,z),V(0,k*90,0));
                        Strip(-.291f,.291f,.003f,.702f,-.293f,cement);
                        B(0,.715f,-.212f,.428f,.037f,.065f,iron);
                        for(int h=-1;h<=1;h+=2)Y(.168f*h,.748f,-.214f,.026f,.057f,steel,6);
                        Pop();
                    }
                    B(x,.733f,z,.399f,.059f,.391f,cast);
                    B(x,1.674f,z,.369f,.079f,.368f,rust);
                    for(int s=-1;s<=1;s+=2)
                    {
                        B(x+.173f*s,2.954f,z,.057f,4.441f,.396f,cast);
                        B(x+.184f*s,1.201f,z,.055f,.921f,.401f,yellow);
                        B(x,3.345f,z+.184f*s,.414f,.428f,.023f,cast);
                        for(int t=-1;t<=1;t+=2)
                            Z(x+.117f*t,3.352f,z+.203f*s,.035f,.051f,zinc,6);
                        Tri(V(x-.197f,4.51f,z+.198f*s),V(x+.196f,4.51f,z+.198f*s),V(x,3.872f,z+.198f*s),iron);
                    }
                    if(x<10)
                    {
                        Push(V(x-.217f,0,z),V(0,90,0));
                        for(int k=0;k<23;k++)Scar(R(-.193f,.175f),R(.819f,1.661f),0,R(.004f,.036f),R(.02f,.126f),k%3==0?rust:cast);
                        Pop();
                        if(i%2==0)
                        {
                            Cabinet(x,2.31f,z-.181f,.302f,.419f,.137f,steel,1,false);
                            Y(x+.053f,3.57f,z-.252f,.022f,2.197f,iron,7);
                            for(int k=0;k<3;k++)B(x+.054f,2.73f+.43f*k,z-.254f,.079f,.031f,.072f,zinc);
                        }
                    }
                }
                if(i==10)continue;
                B(7.325f,.006f,z+3.04f,.269f,.016f,6.071f,ink);
                for(int h=-1;h<=1;h+=2)B(7.323f+.129f*h,.023f,z+3.04f,.021f,.031f,6.083f,cast);
                for(int k=0;k<53;k++)B(7.322f,.021f,z+.055f+.1148f*k,.252f,.021f,.029f,k%9==0?rust:cast,15);
            }
            Begin("07 / Mill roof • eaves, flashings and rain leaders");
            B(14.5f,7.125f,34.5f,.416f,.092f,63.556f,steel);
            for(int s=-1;s<=1;s+=2)
            {
                float x=14.5f+s*8.64f;
                B(x,5.307f,34.5f,.252f,.061f,63.478f,cast);
                B(x+.101f*s,5.386f,34.5f,.033f,.152f,63.478f,steel);
                for(int i=0;i<6;i++)
                {
                    float z=4.24f+12.142f*i;
                    float endX=s<0?6.676f:22.501f;
                    Cable(cast,.074f,V(x,5.34f,z),V(x,5.085f,z),V(endX,4.633f,z),V(endX,.352f,z),V(endX+.106f*s,.171f,z),V(endX+.217f*s,.122f,z));
                    for(int k=0;k<4;k++)
                    {
                        float y=.79f+.996f*k;
                        Y(endX,y,z,.088f,.051f,steel,10);
                        B(endX-.098f*s,y,z,.127f,.041f,.092f,iron);
                    }
                }
                for(int j=0;j<5;j++)
                {
                    float xx=1.3f+j*1.57f;
                    B(14.5f+xx*s,6.818f-.198f*xx,34.5f,.13f,.155f,63.34f,cast);
                }
            }
            foreach(float z in new[]{3.081f,65.926f})
            {
                float sign=z<20?-1:1;
                B(14.5f,4.847f,z,16.96f,.286f,.173f,cast);
                for(int i=-39;i<=39;i++)
                {
                    float x=i*.214f,h=1.983f-Abs(x)*.196f;
                    B(14.5f+x,4.946f+.5f*h,z,.212f,h,.092f,i%7==1?cast:steel);
                    B(14.5f+x-.084f,4.946f+.5f*h,z+sign*.061f,.026f,h,.063f,iron);
                }
                for(int s=-1;s<=1;s+=2)
                    Beam(V(14.5f,7.034f,z+.102f*sign),V(14.5f+8.578f*s,5.331f,z+.102f*sign),.177f,.19f,cast);
            }
            // Cladding, loading doors, vents and utilities on the long outer wall.
            Begin("07 / East return • roll-up doors, rail, downspouts and meters");
            Push(V(22.29f,0,34.63f),V(0,-90,0));
            for(int i=0;i<10;i++)
            {
                float x=-27.371f+i*6.083f;
                Strip(x-3.042f,x+3.041f,.029f,1.34f,-.013f,cement);
                B(x,1.357f,-.054f,6.076f,.083f,.108f,steel);
                for(int j=0;j<22;j++)B(x-2.97f+.2765f*j,3.31f,-.027f,.033f,3.8f,.071f,cast);
                B(x-3.038f,2.59f,-.061f,.106f,5.213f,.128f,iron);
                if(i==1||i==5||i==8)
                {
                    B(x,1.94f,-.091f,3.846f,3.88f,.065f,ink);
                    for(int j=0;j<22;j++)B(x,.11f+j*.167f,-.137f,3.548f,.156f,.048f,j%6==2?steel:cast);
                    B(x,3.897f,-.252f,4.071f,.292f,.459f,jade);
                    for(int s=-1;s<=1;s+=2)
                    {
                        B(x+s*1.857f,1.849f,-.184f,.175f,3.697f,.179f,steel);
                        Y(x+s*2.081f,.534f,-.81f,.091f,1.068f,yellow,14);
                        Y(x+s*2.081f,.834f,-.81f,.093f,.142f,ink,14);
                        Block(x+s*2.081f,.52f,-.81f,.17f,1.04f,.17f);
                    }
                }
                else if(i%3==0)Intake(x,3.27f,-.07f,2.264f,1.534f,14,cast);
                else
                {
                    Cabinet(x,1.452f,-.097f,1.288f,1.021f,.245f,jade,2,true);
                    for(int j=0;j<3;j++)Y(x-.39f+j*.14f,.532f,-.228f,.039f,1.052f,iron,8);
                }
            }
            Pop();
        }
        void Transfer()
        {
            Begin("07 / Feed table • bearing blocks, geared drives and extraction manifold");
            for(int i=0;i<3;i++)
            {
                float z=12.6f+i*9;
                for(int j=0;j<33;j+=3)
                {
                    float zz=z+.239f*j;
                    B(7.532f,1.104f,zz,.076f,.242f,.188f,cast);
                    X(7.481f,1.16f,zz,.074f,.061f,iron,12);
                    X(7.439f,1.16f,zz,.035f,.051f,zinc,6);
                    B(7.637f,.991f,zz,.251f,.047f,.182f,steel);
                }
                B(7.594f,.48f,z+.63f,.91f,.089f,1.443f,cast);
                B(7.292f,.264f,z+.63f,.101f,.413f,1.04f,jade);
                B(7.557f,.913f,z+1.28f,.594f,.79f,.364f,jade);
                Motor(V(7.466f,.824f,z+.466f),0,.246f,blue);
                Block(7.512f,.733f,z+.713f,.751f,1.027f,1.513f);
                Push(V(7.407f,0,z+5.38f),V(0,90,0));
                Intake(0,1.739f,-.008f,1.128f,.563f,6,jade);
                Pop();
                // Servo and feeder interlock mounted on the side of the hood.
                B(7.243f,1.147f,z+4.016f,.158f,2.062f,.151f,jade);
                B(7.247f,1.821f,z+4.018f,.47f,.632f,.361f,cast);
                B(7.247f,1.821f,z+3.813f,.422f,.57f,.051f,steel);
                B(7.247f,1.967f,z+3.779f,.273f,.113f,.019f,ink);
                for(int j=0;j<3;j++)Z(7.143f+j*.093f,1.735f,z+3.767f,.035f,.059f,j==1?red:jade,12);
                Cable(rubber,.027f,V(7.244f,1.546f,z+4.027f),V(7.186f,.842f,z+4.092f),V(7.282f,.639f,z+4.217f),V(7.628f,.616f,z+4.313f),V(7.631f,1.093f,z+4.724f));
                for(int s=-1;s<=1;s+=2)
                {
                    float x=8.55f+s*.444f;
                    Z(x,3.566f,z+8.881f,.186f,.983f,steel,18);
                    Z(x,3.566f,z+9.319f,.213f,.127f,cast,18);
                    float elbow=z+(s>0?9.722f:10.263f);
                    Cable(steel,.183f,V(x,3.566f,z+9.327f),V(x,3.566f,elbow-.334f),V(x+.157f,3.566f,elbow-.112f),V(x+.423f,3.566f,elbow),V(12.44f,3.566f,elbow));
                    for(int k=0;k<3;k++)X(10.283f+k*.956f,3.566f,elbow,.206f,.069f,cast,14);
                }
                Z(12.472f,3.574f,z+5.819f,.325f,9,steel,20);
                for(int j=0;j<4;j++)
                {
                    float zz=z+2.569f+j*2.103f;
                    Z(12.472f,3.574f,zz,.35f,.062f,iron,20);
                    for(int s=-1;s<=1;s+=2)Y(12.472f+.305f*s,5.112f,zz,.017f,3.1f,iron,6);
                }
            }
            // End return into a cyclone collector and a sealed chip hopper.
            Z(12.472f,3.574f,42.354f,.325f,2.87f,steel,20);
            Y(12.472f,3.666f,44.5f,.953f,1.643f,steel,28);
            Cone(V(12.472f,1.461f,44.5f),V(12.472f,2.879f,44.5f),.272f,.948f,cast,28);
            for(int j=0;j<3;j++)Y(12.472f,2.865f+j*.773f,44.5f,.977f,.074f,iron,24);
            B(12.472f,.796f,44.5f,2.02f,1.32f,1.89f,jade);
            for(int s=-1;s<=1;s+=2)for(int h=-1;h<=1;h+=2)
                B(12.472f+s*.873f,1.825f,44.5f+h*.621f,.113f,3.38f,.137f,iron);
            Block(12.472f,1.736f,44.5f,2.042f,3.192f,1.94f);
        }
        void Undercover()
        {
            Begin("07 / Saw shed • trailing power reels and maintenance stores");
            Spool(6.22f,.016f,9.19f,29,.63f);
            Spool(6.117f,.014f,11.481f,-16,.451f);
            Cable(rubber,.029f,V(5.964f,.401f,9.092f),V(5.63f,.043f,8.79f),V(5.041f,.038f,8.578f),V(4.626f,.036f,8.836f),
                V(4.491f,.033f,9.341f),V(4.96f,.033f,9.747f),V(5.71f,.034f,9.951f),V(6.725f,.076f,10.145f));
            Pallet(8.458f,.137f,8.949f,4,3);
            Cabinet(10.32f,1.536f,4.126f,1.46f,1.237f,.226f,cast,2,true);
            for(int s=-1;s<=1;s+=2)B(10.32f+s*.596f,.573f,4.023f,.067f,.957f,.083f,iron);
            Block(10.32f,1.114f,3.997f,1.48f,2.063f,.317f);
            Drum(8.457f,.137f,5.338f,blue);Drum(8.48f,.137f,6.031f,red);
            for(int j=0;j<6;j++)
            {
                float z=7.75f+j*9.76f;
                for(int k=0;k<2;k++)
                {
                    float x=17.76f+k*2.274f;
                    for(int t=0;t<3;t++)B(x,.239f,z+(t-1)*2.469f,1.898f,.206f,.161f,timber);
                    int layers=7+(j*3+k)%7;
                    for(int i=0;i<layers;i++)
                    {
                        float yy=.379f+.103f*i;
                        B(x,yy,z,1.746f,.094f,6.473f,i%3==0?timber:pine);
                        for(int h=0;h<6;h++)B(x-.729f+.291f*h,yy,z-3.225f-R(.005f,.064f),.278f,.089f,.132f,(h+i)%4==0?sap:pine);
                    }
                    for(int s=-1;s<=1;s+=2)
                        B(x,.339f+layers*.0515f,z+2.415f*s,1.762f,.103f*layers+.032f,.047f,iron);
                    Block(x,.237f+.0515f*layers,z,1.751f,.203f+.103f*layers,6.562f);
                }
            }
            Pallet(13.72f,.136f,6.46f,-7,5);Pallet(15.12f,.136f,6.876f,8,3);
            Spool(8.672f,.137f,50.71f,43,.86f);
            Drum(10.28f,.137f,53.09f,jade);Drum(10.96f,.137f,53.182f,red);
            Pallet(9.431f,.137f,56.369f,11,4);
        }
        void WestYard()
        {
            Begin("07 / Receiving edge • crib wall, sorting rack and wet offcuts");
            for(int j=0;j<19;j++)
            {
                float z=-8.6f+j*4.03f;
                for(int k=0;k<3;k++)
                    B(-21.81f,.108f+k*.201f,z,.28f,.199f,4.017f,k==1?bark:timber);
                B(-21.61f,.442f,z-2.01f,.131f,.924f,.22f,cast);
                for(int k=0;k<8;k++)
                {
                    float x=R(-22.83f,-21.93f),r=R(.168f,.849f);
                    float zz=z+R(-1.85f,1.8f);
                    // The last crib courses taper inwards above Route 6.
                    x=Max(x,-22.83f+.78f*SmoothStep(0,1,InverseLerp(57,64,zz)));
                    Ball(V(x,.012f,zz),V(r,r*.886f,r*1.33f),rock,V(R(-10,11),R(-90,90),7));
                }
            }
            Block(-21.771f,.302f,27.671f,.391f,.631f,76.51f);
            for(int j=0;j<13;j++)
            {
                float z=12.42f+j*2.738f;
                B(-19.765f,1.644f,z,1.035f,3.28f,.148f,iron);
                B(-19.754f,1.71f,z-.083f,.921f,2.97f,.031f,cast);
                for(int h=0;h<4;h++)
                {
                    float y=.35f+h*.787f;
                    B(-18.805f,y,z,1.758f,.119f,.251f,steel);
                    Beam(V(-19.439f,y-.324f,z),V(-18.964f,y-.061f,z),.089f,.124f,cast);
                    B(-18.047f,y+.129f,z,.097f,.212f,.244f,yellow);
                }
                Block(-19.154f,1.592f,z,2.217f,3.134f,.271f);
            }
            for(int i=0;i<4;i++)for(int j=0;j<6;j++)
            {
                float z=15.157f+j*5.476f;
                int count=1+(i+j)%4;
                for(int k=0;k<count;k++)
                    B(-18.742f,.455f+i*.787f+k*.107f,z,.905f,.101f,5.423f,(k+i+j)%3==0?timber:pine);
                for(int h=-1;h<=1;h+=2)
                    B(-18.742f,.404f+i*.787f+count*.0535f,z+h*1.724f,.914f,.107f*count+.016f,.041f,iron);
            }
            Block(-18.742f,1.68f,28.253f,.93f,2.601f,34.11f);
            Pallet(-8.535f,0,17.64f,7,3);Pallet(-8.782f,0,19.09f,-4,2);
            Drum(-9.55f,0,18.31f,cast);Drum(-9.791f,0,19.009f,red);
            for(int j=0;j<6;j++)
            {
                float x=-16.954f+3.182f*j;
                B(x,.347f,64.65f,3.142f,.69f,.618f,cement);
                B(x,.637f,64.65f,3.128f,.169f,.748f,cast);
            }
            Block(-9,.347f,64.65f,19.1f,.693f,.619f);
            Begin("07 / Mill • washed bark curls, wood waste and aggregate shoulders");
            for(int j=0;j<42;j++)
            {
                float x=j%3==0?R(-16.69f,-9.571f):j%3==1?R(-2.23f,-.584f):R(5.47f,6.78f);
                float z=R(.837f,39.36f);
                for(int k=0;k<26;k++)
                {
                    float xx=x+R(-.43f,.43f),zz=z+R(-1.17f,1.17f),a=R(0,Tau),l=R(.027f,.235f);
                    var p=V(xx,R(.007f,.021f),zz);var u=V(Cos(a),0,Sin(a))*l;
                    var v=V(-Sin(a),0,Cos(a))*R(.008f,.034f);
                    var m=k%6==0?pine:k%4==0?timber:k%5==0?mud:bark;
                    Quad(p-u*.5f,p+v+u*.11f,p+u*.5f+V(0,.007f,0),p-v,m);
                    if(k%6==0)Tri(p+v+u*.11f,p+u*.5f+V(0,.007f,0),p+u*.751f+V(0,.037f,0),m);
                }
            }
            for(int k=0;k<64;k++)
            {
                float z=-12.62f+k*1.233f,x=-21.609f+R(-.117f,.344f);
                Quad(V(x,.005f,z),V(x,.005f,z+1.41f),V(x+R(.181f,1.411f),.003f,z+1.413f),V(x+R(.109f,.927f),.003f,z),grit);
            }
        }
    }
}
