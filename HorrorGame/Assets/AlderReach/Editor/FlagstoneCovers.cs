using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class FlagstoneBuilder
    {
        static Vector3 Up(float y)=>V(0,y,0);
        static Vector3 Radial(float r,float a,float y)=>V(Cos(a)*r,y,Sin(a)*r);

        void Emboss(string label,float y)
        {
            // Cast-in lettering. Short, flat bars catch the light at a grazing angle.
            string Strokes(char ch)
            {
                switch(ch)
                {
                    case 'A':return "062046 1333";
                    case 'D':return "06003041453606";
                    case 'E':return "40000646 0333";
                    case 'I':return "0040 2026 0646";
                    case 'L':return "000646";
                    case 'N':return "06004640";
                    case 'R':return "06003041423303 2346";
                    case 'T':return "0040 2026";
                    case 'W':return "0016233640";
                    default:return "";
                }
            }
            for(int i=0;i<label.Length;i++)
            {
                float x=.035f*(i-.5f*(label.Length-1));
                foreach(var stroke in Strokes(label[i]).Split(' '))
                {
                    Vector3 Point(int j)=>V(x+(stroke[j]-'2')*.0061f,y,('3'-stroke[j+1])*.0071f);
                    for(int j=2;j<stroke.Length;j+=2)Beam(Point(j-2),Point(j),.0025f,.0049f,bevel);
                }
            }
        }

        void RoundCover(bool drain)
        {
            // The outer cast rim has a shallow chamfer, compressed bedding and an inset keyway.
            Cone(Up(-.003f),Up(.0035f),.385f,.371f,silt,48);
            Rod(Up(.002f),Up(.005f),.366f,voids,48);
            Cone(Up(.004f),Up(.008f),.357f,.349f,cast,48);
            Rod(Up(.0075f),Up(.009f),.332f,bevel,48);
            Rod(Up(.0082f),Up(.0101f),.323f,voids,48);
            Cone(Up(.0095f),Up(.0118f),.314f,.308f,cast,48);
            for(int k=0;k<36;k++)
            {
                float angle=2*PI*k/36;
                var p=Radial(.266f,angle,.0121f);
                var q=Radial(.295f,angle,.0121f);
                if(k%9==0)
                {
                    Beam(p,q,.0027f,.018f,voids);
                    continue;
                }
                Beam(p,q,.0024f,.009f,k%7==0?bevel:cast);
            }
            for(int k=0;k<6;k++)
            {
                var a=Radial(.342f,k*PI/3,.0075f);
                Rod(a,a+Up(.0026f),.0098f,voids,8);
                Rod(a+Up(.0021f),a+Up(.0034f),.006f,bevel,6);
            }
            // Staggered chequer ribs leave the lifting slots and foundry cartouche free.
            for(int r=-5;r<=5;r++)
            for(int c=-5;c<=5;c++)
            {
                float x=.046f*c,z=.043f*r;
                if(x*x+z*z>.235f*.235f || (Abs(z)<.061f&&Abs(x)<.133f))continue;
                var p=V(x,.0127f,z);
                var v=V(.013f,0,((r+c)&1)==1?.013f:-.013f);
                Beam(p-v,p+v,.0038f,.0087f,Chance(.157f)?bevel:cast);
            }
            Box(Up(.012f),V(.226f,.0037f,.076f),voids);
            Box(Up(.0131f),V(.213f,.0037f,.063f),cast);
            Emboss(drain?"DRAIN":"WATER",.0153f);
        }

        void MeterCover()
        {
            Box(Up(.001f),V(.483f,.005f,.672f),silt);
            Box(Up(.0038f),V(.456f,.0057f,.641f),cast);
            Box(Up(.0062f),V(.411f,.0033f,.592f),voids);
            Box(Up(.0077f),V(.392f,.0035f,.573f),cast);
            for(int k=-8;k<=8;k++)
            {
                if(Abs(k)<2)continue;
                float z=k*.028f;
                for(int i=-1;i<=1;i+=2)
                    Beam(V(.013f*i,.0103f,z-.009f),V(.172f*i,.0103f,z+.009f),
                        .0036f,.0086f,Chance(.103f)?bevel:cast);
            }
            for(int j=-1;j<=1;j+=2)
            {
                Box(V(0,.0098f,j*.265f),V(.081f,.0028f,.016f),voids);
                for(int i=-1;i<=1;i+=2)
                {
                    var p=V(i*.214f,.006f,j*.301f);
                    Rod(p,p+Up(.003f),.012f,voids,10);
                    Rod(p+Up(.002f),p+Up(.0041f),.008f,bronze,6);
                }
            }
            Box(Up(.0099f),V(.166f,.0026f,.074f),voids);
            Emboss("TEL",.0119f);
        }

        void Covers()
        {
            void Fit(int side,float z,float d,int type,float yaw)
            {
                Face best=null;
                float distance=1.71f;
                foreach(var f in paving)
                {
                    float delta=Abs(f.center.z-z);
                    if(f.side!=side || f.length<1.52f || f.normal.y<.999f || f.occupied || delta>=distance)continue;
                    best=f;distance=delta;
                }
                if(best==null)return;
                best.occupied=true;
                var p=best.At(d,Clamp(best.length*.5f+z-best.center.z,.543f,best.length-.543f));
                var rot=Quaternion.FromToRotation(Vector3.up,best.normal)*Quaternion.Euler(0,yaw,0);
                Group("Town • "+(type==2?"telephone vault":type==1?"drain access":"water main")+" / "+z);
                Push(p,rot.eulerAngles);
                try
                {
                    if(type==2)MeterCover();else RoundCover(type==1);
                }
                finally{Pop();}
                Finish(.021f);
            }
            // Surveyed service clusters. Keep the shelter floor and road drain mouths clear.
            Fit( 1,-103.7f,.863f,1,8);
            Fit(-1,-62.35f,1.783f,2,-1.7f);
            Fit( 1,-38.1f,.778f,0,143);
            Fit( 1,-7.6f,1.197f,2,1.9f);
            Fit(-1,4.45f,.792f,1,-18);
            Fit( 1,26.7f,.705f,0,32);
            Fit(-1,53.4f,1.891f,2,2);
            Fit(-1,94.1f,.613f,0,196);
            Fit( 1,112.6f,1.268f,1,74);
            Fit(-1,155.6f,1.704f,2,-1.76f);
            Fit( 1,285.37f,.92f,0,171);
        }
    }
}
