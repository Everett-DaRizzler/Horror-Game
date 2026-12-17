using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class SpanBuilder
    {
        // Keep runs connected to their fasteners and below the plate's upper edge.
        void ScaleAndRun(Vector3 p, Vector3 along, Vector3 up, Vector3 n,
            float available, float intensity)
        {
            float radius=F(.059f,.125f);
            if(Chance(intensity))
                Patch(p+n*.0013f,along*radius,up*(radius*F(.87f,1.24f)),0);
            if(Chance(intensity*.64f)&&available>.091f)
            {
                float length=Min(available,F(.079f,.469f));
                Patch(p+n*.00165f-up*(length*.427f),along*F(.034f,.094f),up*length,1);
            }
        }

        void PostWear(Vector3 p)
        {
            for(int side=-1;side<=1;side+=2)
            for(int face=0;face<2;face++)
            {
                var n=(face==0?X:Z)*side;
                var u=Vector3.Cross(Y,n);
                float exposure=F(.13f,.385f);
                for(int k=0;k<36;k++)
                {
                    float y=.55f+.19f*k;
                    bool cap=y>=6.43f, basePlate=y<1.62f;
                    float distance=face==0?(cap?.295f:.2735f):cap?.24f:basePlate?.186f:.177f;
                    float width=face==0?(cap?.132f:.094f):.19f;
                    float depth=cap?y-6.432f:!basePlate&&face==1?y-1.613f:y-.46f;
                    if(depth<.054f)continue;
                    for(int j=-1;j<=1;j+=2)
                    {
                        var q=p+n*distance+u*(width*j)+Y*y;
                        ScaleAndRun(q,u,Y,n,depth,exposure*(basePlate?1.82f:1));
                    }
                }
                // Oxide travels along turned-over edges and collects at the shoe.
                float offset=face==0?.2735f:.177f;
                for(int i=0;i<9;i++)
                {
                    float r=F(.032f,.112f);
                    float d=F(.085f,.711f);
                    float edge=(face==0?.199f:.271f)-r*.53f;
                    var q=p+n*(offset+F(.0018f,.0021f))+Y*F(1.655f+d*.5f,6.402f-d*.5f);
                    Patch(q+u*edge*(Chance(.5f)?-1:1),u*r,Y*d,i%3==1?1:0);
                }
                var foot=p+n*(face==0?.2757f:.1882f);
                for(int i=0;i<5;i++)
                {
                    var q=foot+Y*F(.525f,.654f)+u*F(-.102f,.102f);
                    Patch(q+n*(i*.00018f),u*F(.124f,.192f),Y*F(.11f,.163f),i==4?2:0);
                }
            }
        }

        void BraceWear(Vector3 p)
        {
            for(int end=-1;end<=1;end+=2)
            {
                var top=p+V(0,7.04f,5*end);
                var bottom=p+.46f*Y;
                var up=(top-bottom).normalized;
                var across=Vector3.Cross(X,up);
                float length=(top-bottom).magnitude;
                for(int side=-1;side<=1;side+=2)
                {
                    var normal=X*side;
                    var u=-across*side;
                    float rate=F(.18f,.34f);
                    for(int k=2;k<=33;k++)
                    {
                        var q=Vector3.Lerp(top,bottom,k/38f)+normal*.1935f;
                        for(int j=-1;j<=1;j+=2)
                            ScaleAndRun(q+u*(j*.123f),u,up,normal,length*(1-k/38f)-.75f,rate);
                    }
                    for(int i=0;i<18;i++)
                    {
                        float d=F(.107f,.576f);
                        var q=bottom+up*F(1.12f+d*.5f,length-d*.5f-.19f);
                        bool edge=(i%3)!=1;
                        float w=F(.04f,.121f);
                        if(edge)
                        {
                            float off=(.214f-w*.5f)*(Chance(.5f)?1:-1);
                            Patch(q+u*off+normal*F(.1952f,.1957f),u*w,up*d,0);
                        }
                        else
                        {
                            var v=across*side;
                            Patch(q+v*.1465f+X*F(-.075f,.075f),X*(side*w),up*d,1);
                        }
                    }
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                var n=X*side;
                var u=-Z*side;
                for(int k=-3;k<=3;k++)
                    ScaleAndRun(p+n*.224f+u*(k*.161f)+Y*1.137f,u,Y,n,.687f,.58f);
                for(int k=0;k<8;k++)
                    Patch(p+n*F(.226f,.227f)+Y*F(.477f,.603f)+u*F(-.477f,.477f),
                        u*F(.108f,.308f),Y*F(.09f,.23f),k%3==0?2:0);
            }
        }

        void Curb(int s, int z)
        {
            // Curb faces align with the existing rolled edge and raised end cap.
            for(int i=0;i<21;i++)
            {
                float d=z+.4f+i*.454f;
                var center=V(s*4.83f,F(.3502f,.3517f),d);
                float spot=Chance(.67f)?s*F(.18f,.26f):F(-.169f,.169f);
                Patch(center+X*spot,Z*F(.208f,.631f),X*F(.06f,.172f),Chance(.33f)?2:0);
                int edge=Chance(.71f)?s:-s;
                float y=F(.211f,.276f);
                Patch(V(4.83f*s+.337f*edge,y,d),Z*(-edge*F(.231f,.798f)),Y*F(.066f,.10f),Chance(.69f)?2:0);
                // A few glossy beads straddle the row of old pan-head studs.
                int k=RoundToInt((d+49.6f)/.47f);
                if(k>=0&&k<210&&Chance(.62f))
                    Patch(V(s*5.031f,.3518f,-49.6f+k*.47f),Z*.115f,X*.109f,0);
            }
        }

        void Rail(int s,int z)
        {
            var p=V(6.65f*s,0,z);
            Vector3 n=-s*X, u=s*Z;
            Patch(p+n*.0582f+Y*1.036f,u*.108f,Y*.343f,1);
            Patch(p+n*.0586f+Y*.316f,u*.108f,Y*.216f,Chance(.61f)?2:0);
            Patch(p+n*.083f+Y*.2077f,Z*.211f,X*.089f,0);
            if(z==50)return;
            for(int i=0;i<7;i++)
            {
                var mid=p+Z*F(.317f,1.68f);
                Patch(mid+n*.0428f+Y*1.193f,u*F(.112f,.538f),Y*.076f,Chance(.72f)?2:0);
                // Follow the individual tube facets instead of floating above its crown.
                int arc=rng.Next(0,5);
                Vector3 Radial(int k)=>n*Cos(k*PI/6)+Y*Sin(k*PI/6);
                Vector3 a=Radial(arc)*.0635f, b=Radial(arc+1)*.0635f;
                Patch(mid+Y*1.265f+(a+b)*.5f,u*F(.147f,.477f),b-a,Chance(.56f)?2:0);
            }
            for(int i=1;i<=12;i++)
            {
                var q=p+Z*(i*2f/13)+n*.0167f;
                if(Chance(.36f))Patch(q+Y*.497f,u*.029f,Y*.36f,2);
                if(Chance(.27f))Patch(q+Y*.932f,u*.03f,Y*.39f,1);
            }
        }

        void Walk(int s,int z)
        {
            for(int i=0;i<12;i++)
            {
                float d=z+.48f+i*.817f+F(-.217f,.217f);
                float width=F(.371f,.879f);
                float len=F(.736f,1.528f);
                float x=F(5.23f+width*.5f,6.519f-width*.5f);
                var p=V(x*s,F(.16096f,.16185f),Clamp(d,-49.145f,49.145f));
                if(Chance(.83f))
                {
                    var u=Z*len+X*F(-.12f,.12f);
                    Patch(p,u,X*width+Z*F(-.128f,.128f),3);
                    if(Chance(.36f))
                        Patch(p+X*width*F(-.42f,.42f)+Y*.00043f+Z*len*.177f,
                            Z*len*.807f,X*width*.437f,3);
                }
            }
            for(int i=0;i<33;i++)
            {
                float x=Chance(.48f)?F(5.23f,5.341f):F(6.417f,6.637f);
                var p=V(x*s,F(.1621f,.1631f),z+F(.416f,9.58f));
                Patch(p,Z*F(.121f,.687f),X*F(.047f,.236f),Chance(.736f)?2:0);
            }
        }

        void StormWater()
        {
            for(int s=-1;s<=1;s+=2)
            for(int z=-50;z<50;z+=20)
            {
                Group("Steelwork • runoff, oxide and moss "+s+" / "+z);
                for(int j=z;j<z+20;j+=10)
                {
                    var p=V(s*4.84f,0,j);
                    PostWear(p);
                    BraceWear(p+5*Z);
                    Curb(s,j);
                    Walk(s,j);
                    for(int q=0;q<10;q+=2) Rail(s,j+q);
                    if(j==40)
                    {
                        PostWear(p+10*Z);
                        Rail(s,50);
                    }
                }
                End(.198f);
            }
        }
    }
}
