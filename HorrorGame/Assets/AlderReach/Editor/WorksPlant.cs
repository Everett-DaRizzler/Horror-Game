using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class WorksBuilder
    {
        // Working face looking toward -Z. Blades sit inside a deep folded-steel surround.
        void Intake(float x,float y,float z,float width,float height,int count,Material paint)
        {
            Push(V(x,y,z));
            float w=width*.5f,h=height*.5f;
            B(0,0,-.018f,width,height,.042f,ink);
            for(int s=-1;s<=1;s+=2)
            {
                B(s*(w-.028f),0,-.083f,.056f,height,.152f,paint);
                B(0,s*(h-.019f),-.085f,width,.038f,.17f,cast);
                B(s*(w-.031f),0,-.164f,.065f,height,.021f,steel);
                Screw(s*(w-.029f),h-.047f,-.174f);Screw(s*(w-.029f),-h+.048f,-.174f);
            }
            float pitch=(height-.122f)/count;
            for(int k=0;k<count;k++)
            {
                float yy=-h+.057f+pitch*(.52f+k);
                Box(V(0,yy,-.099f),V(width-.112f,.013f,.105f),paint,V(-29,0,0));
                B(0,yy-.024f,-.143f,width-.13f,.019f,.016f,k%4==1?cast:paint);
            }
            if(width>1.32f)B(0,0,-.155f,.031f,height-.077f,.055f,cast);
            Box(V(0,h+.019f,-.111f),V(width+.079f,.021f,.232f),paint,V(-7,0,0));
            Pop();
        }
        void Cabinet(float x,float y,float z,float w,float h,float depth,Material paint,int doors,bool metered)
        {
            Push(V(x,y,z));
            B(0,0,-depth*.49f,w,h,depth,cast);
            B(0,0,-depth,w-.021f,h-.014f,.029f,ink);
            B(0,h*.5f+.024f,-depth*.53f,w+.064f,.047f,depth+.082f,steel);
            for(int i=0;i<doors;i++)
            {
                float xx=(i+.5f)*w/doors-w*.5f,span=w/doors;
                float zz=-depth-.042f;
                B(xx,0,zz,span-.027f,h-.036f,.046f,paint);
                for(int s=-1;s<=1;s+=2)Y(xx-span*.47f,s*h*.29f,zz-.035f,.017f,.093f,iron,7);
                B(xx+span*.349f,-.019f,zz-.035f,.065f,.172f,.026f,ink);
                Y(xx+span*.349f,-.012f,zz-.058f,.014f,.119f,zinc,7);
                for(int k=0;k<4;k++)
                    Box(V(xx,-h*.34f+.044f*k,zz-.033f),V(span*.59f,.029f,.028f),cast,V(-26,0,0));
                if(metered&&i==0)
                {
                    float r=Min(.104f,span*.225f);
                    Z(xx,.245f*h,zz-.052f,r,.077f,iron,16);
                    Z(xx,.245f*h,zz-.094f,r*.81f,.012f,paper,16);
                    for(int j=0;j<=7;j++)
                    {
                        float a=PI*j/7;
                        var p=V(xx,h*.245f,zz-.103f);var v=V(Cos(a),Sin(a),0);
                        Beam(p+v*r*.62f,p+v*r*.8f,.005f,.005f,iron);
                    }
                    Beam(V(xx-.009f,h*.245f-.021f,zz-.106f),V(xx+r*.224f,h*.245f+r*.676f,zz-.106f),.007f,.007f,red);
                }
                else
                {
                    B(xx,.245f*h,zz-.026f,.155f,.089f,.009f,yellow);
                    for(int k=0;k<3;k++)B(xx,.224f*h+.017f*k,zz-.033f,.12f-.018f*k,.009f,.006f,ink);
                }
                for(int j=0;j<10;j++)Scar(xx+R(-.46f,.46f)*span,h*.48f,zz-.024f,R(.002f,.013f),R(.015f,.106f),rust);
            }
            Pop();
        }
        // Horizontal TEFC motor with a separate bell, fan grille, fins and support bracket.
        void Motor(Vector3 p,float yaw,float r,Material paint)
        {
            Push(p,V(0,yaw,0));
            float l=2.68f*r;
            B(0,-r*1.12f,0,r*2.15f,.15f*r,l,iron);
            for(int s=-1;s<=1;s+=2)
            {
                B(r*.69f*s,-.813f*r,0,.274f*r,.54f*r,l*.73f,paint);
                for(int h=-1;h<=1;h+=2)Y(r*.875f*s,-1.021f*r,.369f*l*h,r*.078f,.115f*r,zinc,6);
            }
            Z(0,0,0,r*.89f,l,paint,20);
            for(int j=0;j<20;j++)
            {
                float t=Tau*j/20;
                Box(V(r*.921f*Cos(t),r*.921f*Sin(t),0),V(.214f*r,.069f*r,l*.82f),paint,V(0,0,t*Rad2Deg));
            }
            for(int s=-1;s<=1;s+=2)
            {
                float z=s*l*.465f;
                Z(0,0,z,r,.218f*r,cast,22);
                Z(0,0,z+s*.119f*r,r*.895f,.198f*r,paint,22);
                for(int j=0;j<6;j++)
                {
                    float t=Tau*j/6;
                    Z(.838f*r*Cos(t),.838f*r*Sin(t),z+s*.232f*r,r*.072f,.107f*r,zinc,6);
                }
            }
            float front=-l*.5f-.122f*r;
            Z(0,0,front,r*.72f,.091f*r,ink,22);
            for(int i=-5;i<=5;i++)
            {
                float f=i*.126f;
                B(f*r,0,front-.077f*r,.033f*r,2*r*Sqrt(.53f-f*f),.049f*r,steel);
            }
            Z(0,0,front-.105f*r,.146f*r,.055f*r,cast,12);
            B(0,r*1.036f,.047f,r*.919f,r*.426f,r*.759f,paint);
            B(0,r*1.254f,.047f,r*.982f,.046f*r,r*.812f,steel);
            Z(0,0,l*.72f,r*.225f,l*.39f,zinc,12);
            Z(0,0,l*.693f,r*.442f,.276f*r,iron,14);
            Cable(rubber,.053f*r,V(.38f*r,r*1.05f,.058f),V(1.22f*r,r*.899f,r*.4f),V(1.41f*r,0,.67f*r),V(1.36f*r,-1.11f*r,1.06f*r),V(.947f*r,-1.12f*r,1.06f*r));
            Pop();
        }
        void Pallet(float x,float y,float z,float yaw,int high)
        {
            Push(V(x,y,z),V(0,yaw,0));
            for(int k=0;k<high;k++)
            {
                float f=k*.144f;
                for(int i=-1;i<=1;i++)
                {
                    B(.477f*i,f+.072f,0,.086f,.09f,1.223f,timber);
                    B(0,f+.014f,i*.528f,1.143f,.028f,.145f,pine);
                }
                for(int i=0;i<7;i++)B(0,f+.13f,-.55f+.181f*i,1.157f,.028f,.128f,(i+k)%3==0?timber:pine);
            }
            Block(0,high*.072f,0,1.136f,high*.144f,1.206f);Pop();
        }
        void Spool(float x,float y,float z,float yaw,float r)
        {
            Push(V(x,y+r,z),V(0,yaw,0));
            Z(0,0,0,r*.61f,r*1.018f,rubber,26);
            for(int k=-7;k<=7;k++)Z(0,0,k*.067f*r,.653f*r,r*.061f,k%4==0?cast:ink,24);
            for(int s=-1;s<=1;s+=2)
            {
                float faceZ=s*r*.562f;
                Z(0,0,faceZ,r,.113f*r,timber,28);
                for(int i=-6;i<=6;i++)
                {
                    float u=i*.146f;
                    B(u*r,0,faceZ+s*.058f*r,.011f*r,1.985f*r*Sqrt(1-u*u),.01f*r,ink);
                }
                Z(0,0,s*r*.623f,.311f*r,.033f*r,cast,18);
                Z(0,0,s*r*.646f,.114f*r,.046f*r,ink,16);
                for(int i=0;i<8;i++)
                {
                    float t=Tau*i/8; Z(.412f*r*Cos(t),.412f*r*Sin(t),s*.633f*r,.035f*r,.072f*r,steel,6);
                }
                Box(V(s*r*.55f,-.903f*r,0),V(.25f*r,.18f*r,r*1.55f),timber,V(0,0,12*s));
            }
            Block(0,0,0,r*1.8f,r*1.96f,1.225f*r);Pop();
        }
        void Drum(float x,float y,float z,Material shell)
        {
            Y(x,y+.442f,z,.292f,.866f,shell,22);
            foreach(float h in new[]{.022f,.293f,.604f,.876f})
                Y(x,y+h,z,.305f,.027f,cast,22);
            Y(x,y+.892f,z,.278f,.019f,shell,22);
            Y(x+.161f,y+.91f,z-.061f,.042f,.025f,iron,10);
            Y(x+.161f,y+.936f,z-.061f,.035f,.02f,steel,6);
            B(x,y+.709f,z-.291f,.136f,.095f,.009f,paper);
            B(x,y+.728f,z-.299f,.102f,.012f,.008f,red);
            Block(x,y+.435f,z,.487f,.865f,.487f);
        }
    }
}
