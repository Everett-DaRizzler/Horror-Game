using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class WorksBuilder
    {
        // Physical distance along a straight spool, a 923 mm bend and the intake riser.
        static Vector3 Penstock(float x,float distance,float angle,float r)
        {
            const float bend=.923f,straight=1.12f;
            float a=Clamp((distance-straight)/bend,0,PI*.5f);
            float tail=Max(0,distance-straight-bend*PI*.5f);
            return V(x+r*Cos(angle),.303f+(bend+r*Sin(angle))*Cos(a)-tail,
                4.48f-Min(straight,distance)-(bend+r*Sin(angle))*Sin(a));
        }
        static void Band(float x,float from,float to,float r0,float r1,Material m)
        {
            const int sides=40;
            for(int k=0;k<sides;k++)
            {
                float u=Tau*k/sides,v=Tau*(k+1)/sides;
                Panel(Penstock(x,from,u,r0),Penstock(x,from,v,r0),Penstock(x,to,v,r1),Penstock(x,to,u,r1),
                    m,(float)k/sides,from*.426f,1f/sides,Max(.001f,(to-from)*.426f));
            }
        }
        void PipeShell(float x)
        {
            Band(x,-.007f,.074f,.49f,.399f,cast);
            Band(x,.074f,1.12f,.399f,.399f,blue);
            for(int j=0;j<24;j++)
            {
                float arc=.923f*PI/48;
                Band(x,1.12f+j*arc,1.12f+(j+1)*arc,.399f,.399f,blue);
            }
            Band(x,1.12f+.923f*PI*.5f,4.288f,.399f,.399f,blue);
            foreach(float d in new[]{.079f,1.12f,1.4825f,1.845f,2.2075f,2.57f,2.897f})
            {
                Band(x,d-.016f,d-.004f,.399f,.407f,cast);
                Band(x,d-.004f,d+.009f,.407f,.406f,iron);
                Band(x,d+.009f,d+.017f,.406f,.399f,steel);
                for(int j=0;j<31;j++)
                {
                    float t=R(0,Tau),h=R(.022f,.19f),w=R(.003f,.063f)*(j%2==1?1:-1);
                    var p=Penstock(x,d,t,.4083f);var q=Penstock(x,d+.006f,t+h,.409f);
                    var a=Penstock(x,d+w,t+h*.614f,.4015f);
                    Tri(p,q,a,j%4==0?cast:rust);
                    if(j%5==0)Tri(a,p,Penstock(x,d+w*.53f,t-.025f,.402f),rust);
                }
            }
            for(int k=0;k<12;k++)
            {
                float t=k*Tau/12;
                float xx=x+.592f*Cos(t),y=1.226f+.592f*Sin(t);
                Z(xx,y,4.584f,.069f,.026f,iron,14);
                Z(xx,y,4.558f,.058f,.047f,k%4==1?steel:rust,6);
                Z(xx,y,4.53f,.034f,.023f,cast,12);
                Z(xx,y,4.517f,.031f,.007f,steel,12);
            }
            for(int j=0;j<14;j++)
            {
                float t=Tau*j/14,xx=x+.532f*Cos(t),zz=2.437f+.532f*Sin(t);
                Y(xx,.201f,zz,.047f,.019f,cast,11);
                Y(xx,.229f,zz,.04f,.039f,j%5==0?steel:rust,6);
                Y(xx,.258f,zz,.021f,.03f,iron,10);
                Y(xx,.036f,zz,.041f,.047f,rust,6);
            }
            // Corroded seams of the two bolted flange plates at the waterline.
            for(int i=0;i<2;i++)
            {
                float yy=.122f+(i==0?-.042f:.042f);
                for(int k=0;k<42;k++)
                {
                    float t=k*Tau/42,v=(k+1)*Tau/42;
                    Vector3 Lip(float a,float h)=>V(x+.589f*Cos(a),yy+h,2.437f+.589f*Sin(a));
                    Quad(Lip(t,-.024f),Lip(t,.024f),Lip(v,.024f),Lip(v,-.024f),k%7==1?rust:k%5==0?cast:iron);
                    if(k%3==1)Tri(Lip(t,.029f),Lip(v,.026f),Lip(t+.039f,R(-.036f,.014f)),rust);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                B(x+s*.936f,1.226f,4.881f,.027f,1.946f,.063f,cast);
                B(x,1.226f+s*.951f,4.882f,1.897f,.035f,.053f,cast);
                for(int j=0;j<4;j++)
                {
                    float y=.41f+j*.538f;
                    Screw(x+s*.837f,y,4.851f,.031f);
                    Scar(x+s*.837f-.019f,y-.031f,4.89f,.023f,R(.051f,.189f),rust);
                }
            }
            // Pressure tap and gauge are connected to the crown behind the first elbow.
            float gaugeX=x+.041f;
            Y(gaugeX,1.661f,3.933f,.064f,.118f,cast,10);
            Y(gaugeX,1.776f,3.933f,.023f,.198f,brass,8);
            Y(gaugeX,1.751f,3.933f,.044f,.033f,iron,6);
            Z(gaugeX,1.956f,3.932f,.131f,.117f,cast,24);
            Z(gaugeX,1.956f,3.868f,.112f,.021f,steel,24);
            Z(gaugeX,1.956f,3.853f,.1f,.012f,paper,24);
            for(int j=0;j<11;j++)
            {
                float a=PI*(j*1.4f/10-.2f);
                var center=V(gaugeX,1.956f,3.844f); var v=V(Cos(a),Sin(a),0);
                Beam(center+v*(j%2==0?.07f:.078f),center+v*.092f,.005f,.005f,iron);
            }
            Beam(V(gaugeX,1.945f,3.84f),V(gaugeX-.066f,2.011f,3.84f),.009f,.008f,red);
        }
        void Gantry()
        {
            Begin("09 / Gantry • cross ties, heel plates and return bends");
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.993f;
                for(int k=0;k<8;k++)
                {
                    float z=-5.883f+k*1.541f;
                    B(x,.105f,z,.134f,.037f,.191f,cast);
                    Y(x,.159f,z,.044f,.102f,rust,8);
                    Y(x,.54f,z,.039f,.098f,cast,9);
                    Z(x,.529f,z,.031f,.123f,yellow,9);
                    Y(x,1.003f,z,.036f,.096f,yellow,9);
                    X(x-.033f*side,.54f,z,.017f,.043f,steel,6);
                    for(int h=-1;h<=1;h+=2)
                    {
                        Y(x-side*.041f,.133f,z+h*.069f,.013f,.033f,zinc,6);
                        X(x,.036f,z+h*.075f,.015f,.153f,rust,7);
                    }
                    if(k==7)continue;
                    B(x,-.198f,z+.772f,.158f,.029f,1.539f,cast);
                    // Flaked top rail and worn, bare patches between the old yellow bands.
                    for(int i=0;i<17;i++)
                    {
                        float zz=z+R(.054f,1.468f),a=R(-.75f,2.04f),w=R(.063f,.66f),len=R(.016f,.139f);
                        Vector3 Rail(float t,float d)=>V(x-side*.0309f*Cos(t),1.051f+.0309f*Sin(t),zz+d);
                        Quad(Rail(a,0),Rail(a+w,len*.16f),Rail(a+w*.73f,len),Rail(a-.05f,len*.66f),i%4==0?steel:i%3==1?rust:iron);
                    }
                    if(k%2==0)
                    {
                        Y(x,-.281f,z,.127f,.124f,rust,12);
                        if(k<6)
                        {
                            Beam(V(x,-.262f,z),V(x,-.951f,z+3.082f),.072f,.066f,cast);
                            Beam(V(x,-.936f,z),V(x,-.228f,z+3.082f),.072f,.066f,cast);
                        }
                    }
                }
                // Rounded end return, with its bottom set into a concrete bank pedestal.
                var prev=V(x,1.051f,-5.974f);
                for(int j=1;j<=6;j++)
                {
                    float a=j*PI/12;var q=V(x,.926f+.125f*Cos(a),-5.974f-.125f*Sin(a));
                    Rod(prev,q,.033f,j==4?rust:yellow,10);prev=q;
                }
                Y(x,.603f,-6.099f,.032f,.652f,yellow);
                Y(x,.319f,-6.099f,.057f,.106f,cast,8);
                B(side*1.145f,-.068f,-6.182f,.457f,.738f,.512f,cement);
                B(side*1.145f,.313f,-6.182f,.486f,.042f,.536f,cast);
                for(int h=-1;h<=1;h+=2)Y(side*1.31f,.348f,-6.185f+h*.182f,.028f,.055f,zinc,6);
                Block(side*1.145f,.097f,-6.182f,.45f,.467f,.511f);
                Z(x,1.051f,4.948f,.072f,.071f,cast,12);
            }
            for(int j=0;j<7;j++)
            {
                float z=-5.883f+j*1.541f;
                for(int s=-1;s<=1;s+=2)
                {
                    B(.878f*s,.008f,z,.107f,.013f,.192f,cast);
                    Y(.878f*s,.018f,z,.018f,.025f,rust,6);
                }
            }
            // Low hardware follows the existing trail grade. No collision is added above the grating.
            Begin("09 / Shore transition • concrete wing walls and cut stone");
            for(int j=0;j<5;j++)
            {
                float z=-5.599f+j*1.344f,y=.329f-j*.115f;
                float x=2.327f+.067f*j;
                B(x,y-.831f,z,.478f,1.628f,1.341f,cement);
                B(x,y,z,.583f,.112f,1.329f,face);
                for(int h=-1;h<=1;h+=2)
                {
                    X(x-.256f,y-.233f,z+.439f*h,.04f,.056f,cast,6);
                    X(x-.266f,y-.884f,z+.439f*h,.044f,.068f,iron,6);
                }
                for(int k=0;k<9;k++)
                {
                    float s=R(.137f,.542f);
                    Ball(V(x+R(.246f,.61f),y-R(.149f,.456f),z+R(-.57f,.57f)),V(s*1.5f,s,s*1.33f),rock,V(R(-27,26),R(0,180),R(-20,20)));
                }
            }
        }
        void Chamber()
        {
            Begin("09 / Pump chamber • scuppers and service recesses");
            // Face the side and rear pours outwards. Local -Z is the exposed face.
            void Return(Vector3 origin,float yaw,float width,bool rear)
            {
                Push(origin,V(0,yaw,0));
                int n=rear?10:5;
                for(int j=0;j<n;j++)
                {
                    float x=-.5f*width+(float)j*width/n;
                    Strip(x,x+width/n,-1.26f,4.385f,-.004f,face,.01f,.98f);
                    B(x,1.562f,-.02f,.019f,5.627f,.038f,cast);
                    for(int k=0;k<4;k++)Z(x+.069f,.136f+1.229f*k,-.02f,.022f,.026f,iron,7);
                }
                for(int k=0;k<4;k++)B(0,-.536f+1.232f*k,-.017f,width,.018f,.026f,cast);
                B(0,4.413f,-.09f,width+.17f,.081f,.192f,cast);
                if(rear)
                {
                    Intake(-3.39f,2.183f,-.04f,2.993f,1.739f,17,blue);
                    Intake(.156f,2.183f,-.04f,2.993f,1.739f,17,blue);
                    Cabinet(3.586f,1.624f,-.035f,1.34f,1.263f,.286f,steel,2,true);
                }
                else
                {
                    Intake(.763f,2.608f,-.037f,2.091f,1.276f,12,cast);
                    Cabinet(-1.406f,1.346f,-.033f,.868f,1.073f,.256f,blue,1,true);
                }
                float d=width*.5f-.39f;
                Y(d,1.619f,-.2f,.086f,5.636f,cast,14);
                for(int j=0;j<5;j++)
                {
                    float h=.027f+.933f*j;
                    B(d,h,-.087f,.24f,.063f,.167f,iron);
                    Y(d,h,-.203f,.103f,.046f,steel,14);
                }
                for(int j=0;j<2;j++)
                {
                    float h=.57f+j*.104f;
                    X(0,h,-.141f,.025f,width,steel,8);
                    for(int k=0;k<n;k++)B(-width*.5f+.421f+width*k/n,h,-.094f,.041f,.099f,.179f,iron);
                }
                Pop();
            }
            Return(V(2.53f,0,8.113f),-90,6.081f,false);
            Return(V(-9.041f,0,8.113f),90,6.09f,false);
            Return(V(-3.241f,0,11.285f),180,11.619f,true);
            B(-3.241f,4.592f,4.875f,11.73f,.062f,.079f,steel);
            for(int j=0;j<12;j++)
            {
                float x=-8.71f+j*.987f;
                B(x,4.495f,4.866f,.048f,.166f,.084f,cast);
                Screw(x,4.51f,4.816f,.017f);
            }
            Intake(-6.789f,2.967f,4.923f,1.12f,.742f,8,cast);
            // Vertical framing and two short, flashed conduit saddles around the existing door.
            B(-.625f,1.117f,4.924f,.076f,2.265f,.125f,cast);
            B(.623f,1.117f,4.924f,.076f,2.265f,.125f,cast);
            B(0,2.265f,4.842f,1.349f,.059f,.221f,cast);
            for(int s=-1;s<=1;s+=2)
            for(int k=0;k<5;k++)Screw(.619f*s,.147f+.479f*k,4.859f,.014f);
            for(int j=0;j<5;j++)
            {
                float y=1.143f+.314f*j;
                B(1.276f,y,4.909f,.193f,.052f,.137f,cast);
                for(int s=-1;s<=1;s+=2)Screw(1.276f+s*.064f,y,4.834f,.01f);
            }
            for(int j=0;j<3;j++)
            {
                B(.213f+.439f*j,2.634f,4.908f,.047f,.147f,.157f,cast);
                Screw(.213f+.439f*j,2.681f,4.829f,.014f);
            }
            Z(1.235f,1.216f,4.759f,.056f,.038f,iron,16);
            Z(1.235f,1.216f,4.739f,.046f,.017f,glass,16);
            for(int j=0;j<4;j++)B(1.182f,1.069f+.021f*j,4.774f,.133f,.008f,.02f,cast);
            for(int j=0;j<39;j++)
            {
                float x=R(-8.91f,2.49f);
                Scar(x,4.37f,4.984f,R(.003f,.034f),R(.06f,.78f),j%3==0?green:cast);
            }
        }
        void Pump()
        {
            Begin("09 / Penstocks • welded courses, gasket flanges and pressure taps");
            PipeShell(-3.804f);PipeShell(-6.42f);
            Gantry();Chamber();
        }
    }
}
