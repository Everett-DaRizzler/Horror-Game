using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class Figure
    {
        void Jacket(Limb left,Limb right)
        {
            var body=new Profile(
                1.161f,.266f,.203f,-.022f, 1.345f,.251f,.189f,-.006f,
                1.48f,.235f,.178f,-.006f, 1.658f,.196f,.143f,.004f,
                1.811f,.184f,.136f,.011f, 1.963f,.219f,.159f,.014f,
                2.089f,.263f,.181f,.006f, 2.181f,.31f,.174f,-.012f,
                2.227f,.323f,.151f,-.015f, 2.279f,.285f,.128f,-.018f,
                2.322f,.156f,.086f,-.006f, 2.342f,.101f,.057f,.017f);
            BoneWeight Cloth(Vector3 p)
            {
                if (p.y>1.47f) return Torso(p);
                int leg=p.x<0?left.thigh:right.thigh;
                return Weight(hip,leg,E(1.462f,1.181f,p.y)*(.36f+.58f*E(0,.111f,Abs(p.x))));
            }
            Vector3 Panel(float a,float h,float margin)
            {
                float k=Abs(a);
                float grain=Sin(a*11+1.96f*h+.33f*Sin(12*h));
                float damp=Sin(a*19-1.13f*h+.63f*grain);
                float pull=Fold(h-1.721f-.162f*Sin(a+.45f*mirror),.025f)
                    +.72f*Fold(h-1.679f-.144f*Sin(a+.23f*mirror),.019f);
                float gather=Fold(h-1.922f+.216f*Cos(2*a+.83f),.026f)*B(k-1.34f,.55f)
                    +.63f*Fold(h-2.042f+.14f*Cos(2*a-.15f),.021f)*B(k-1.56f,.71f);
                float shoulder=.012f*B(k-.989f,.16f)*B(h-2.201f,.121f)
                    -.013f*B(k-.758f,.114f)*B(h-2.167f,.124f);
                float tails=E(1.641f,1.217f,h);
                float tuck=.0082f*Fold(h-1.931f+.072f*Sin(a*3+.13f),.012f)*B(k-.566f,.34f)
                    -.0075f*Fold(h-1.633f+.093f*Sin(a*2-.48f),.018f)*B(k-1.352f,.63f);
                float drape=(.0068f+.0088f*tails)*grain+.0043f*damp+.0026f*Sin(27*a+4*h+grain)
                    +tuck+.0046f*Sin(39*h+a*2.1f+1.76f*grain)*B(h-1.942f,.249f);
                var p=body.At(a,h,margin+shoulder+.011f*pull+.009f*gather+drape);
                float hem=.055f*Sin(3*a+.65f*mirror)+.018f*Sin(9*a+.21f)+.008f*Sin(16*a+1);
                p.y+=tails*(hem+.172f*B(k,.271f)+.121f*B(k-PI,.21f))+.009f*Sin(a*3)*B(h-2.24f,.089f);
                return p;
            }
            float Open(float h) => .004f+.365f*E(2.026f,2.335f,h)+.196f*E(1.49f,1.186f,h);
            float Line(float h) => mirror*(.057f+.043f*Sin(h*7)+.014f*Sin(h*16));
            float Angle(float u,float h) => Line(h)+Lerp(Open(h),Tau-Open(h),u);
            // Overlap the storm flap at the centre front. Higher up a narrow wedge
            // reveals the discoloured liner where the top fasteners are missing.
            Sheet(coat,108,91,(u,v)=>
            {
                float h=Lerp(1.191f,2.33f,v);
                float a=Angle(u,h);
                return Panel(a>PI?a-Tau:a,h,0);
            },Cloth,3,2.73f);
            Sheet(denim,15,37,(u,v)=>
            {
                float h=Lerp(1.357f,2.327f,v);
                return Panel(Line(h)+(u-.5f)*1.17f,h,-.014f);
            },Cloth,.51f,2.32f);
            for (int sign=-1;sign<=1;sign+=2)
            {
                float s=sign;
                Vector3 Placket(float u,float h)
                {
                    float a=Line(h)+s*(Open(h)+.185f*u-.022f);
                    return Panel(a,h,.006f+.007f*Sin(PI*u)+.011f*E(2.13f,2.311f,h));
                }
                Sheet(coat,6,73,(u,v)=>Placket(u,Lerp(1.197f,2.318f,v)),Cloth,.087f,2.72f,false,s<0);
                Cord(leather,Cloth,v=>Placket(0,Lerp(1.197f,2.318f,v)),.0051f,78,7);
                Cord(thread,Cloth,v=>Placket(.859f,Lerp(1.205f,2.318f,v)),.00106f,83,4);
                for (int i=0;i<7;i++)
                {
                    if ((sign==-1 && i<6)||i==variant+2&&sign>0) continue;
                    float h=1.412f+.127f*i;
                    Vector3 snap=Placket(.38f,h);
                    Stud(leather,Cloth,snap,V(.017f,.017f,.007f),12);
                    Stud(brass,Cloth,snap+V(0,0,.006f),V(.011f,.011f,.004f),12);
                    Stud(depth,Cloth,snap+V(0,0,.01f),V(.004f,.004f,.001f),8,4);
                }
                // Angled hand-warmer pockets have bound edges, a sagging fold
                // below the opening and slightly different heights.
                float offset=1.548f+.029f*s*mirror;
                Vector3 Pocket(float u,float v) => Panel(s*(.631f+.512f*u+.073f*v),
                    offset+.181f*u+.044f*v-.022f*Sin(PI*u),.006f+.009f*Sin(PI*v));
                Sheet(leather,18,3,(u,v)=>Pocket(u,v-.5f),Cloth,.63f,.17f,false,s<0);
                Cord(depth,Cloth,u=>Pocket(u,-.211f),.0056f,23,6);
                Cord(coat,Cloth,u=>Pocket(u,.21f),.0077f,22,7);
                Cord(thread,Cloth,u=>Pocket(u,.519f),.00113f,23,4);
                Cord(coat,Cloth,v=>Panel(s*(1.54f+.103f*Sin(v*7)),1.201f+.959f*v,.0007f),.0043f,66,6);
            }
            Vector3 Hem(float t,float h)
            {
                float a=Angle(t,h);
                return Panel(a>PI?a-Tau:a,h,0);
            }
            Cord(coat,Cloth,t=>Hem(t,1.192f),.0071f,161,6);
            Cord(thread,Cloth,t=>Hem(t,1.207f),.00144f,167,5);
            // Rain cape projects over the shoulder seam and dips across the back.
            float Yoke(float a) => 2.107f+.047f*Cos(a)-.027f*Cos(3*a+.3f);
            Vector3 Cape(float a,float v)
            {
                float h=Lerp(Yoke(a),2.318f,v);
                return Panel(a,h,.026f*(1-v)+.004f+.004f*Sin(23*a+.5f)*Sq(1-v));
            }
            Sheet(coat,102,21,(u,v)=>Cape(Lerp(.405f,Tau-.405f,u)-Tau*(u>.5f?1:0),v),Cloth,3,.526f);
            Cord(leather,Cloth,t=>Cape(Lerp(.405f,Tau-.405f,t)-Tau*(t>.5f?1:0),0),.0054f,132,7);
            Cord(thread,Cloth,t=>Cape(Lerp(.405f,Tau-.405f,t)-Tau*(t>.5f?1:0),.053f),.00149f,135,4);

            Vector3 Collar(float u,float v)
            {
                float a=Lerp(.284f+v*.281f,Tau-.294f-v*.267f,u);
                float lift=Sin(a)*mirror;
                float tip=Pow(Abs(2*u-1),7);
                float h=2.221f+v*(.186f+.036f*lift+.014f*Sin(4*a)-.028f*tip);
                float turn=.032f*Sin(PI*v)+.028f*E(.51f,1,v)+.012f*Cos(7*a+v);
                return V((.134f+turn)*Sin(a),h,(.121f+turn)*Cos(a)+.014f+.056f*tip*v);
            }
            Sheet(coat,73,13,Collar,Torso,2,.42f);
            Sheet(lining,73,7,(u,v)=>
            {
                var p=Collar(u,.418f+.581f*v);
                return V(.953f*p.x,p.y,.952f*p.z);
            },Torso,2,.22f,false,true);
            Cord(leather,Torso,u=>Collar(u,1),.0068f,94,7);
            Cord(thread,Torso,u=>Collar(u,.947f),.00119f,78,4);
            Cord(leather,Torso,v=>Collar(0,v),.006f,17,6);
            Cord(leather,Torso,v=>Collar(1,v),.006f,17,6);

            // Faded seam binding around the inside edge of the undershirt.
            Cord(denim,Torso,t=>
            {
                float a=(t-.5f)*1.23f;
                return Panel(a,2.259f-.069f*Sin(PI*t),-.009f);
            },.0094f,37,6);
            // An empty keeper hangs slightly off centre at the back of the yoke.
            Cord(leather,Torso,t=>
            {
                float h=2.262f-.069f*Sin(PI*t), a=PI+(.5f-t)*.294f;
                return Panel(a>PI?a-Tau:a,h,.017f+.026f*Sin(PI*t));
            },.0063f,31,7);
            // Loose lining on the low side of the hem.
            for (int j=0;j<5;j++)
            {
                float span=.058f+.031f*Sin(5*j+2);
                float height=.191f+.103f*Sin(j*1.38f+1);
                Vector3 start=Panel(mirror*(2.382f+.148f*j),1.192f,-.006f);
                Sheet(j==2?lining:coat,5,16,(u,v)=>
                    start+V(mirror*((u-.5f)*span*(1-.76f*v)+v*.034f+Sin(v*8)*.009f),
                        -v*(height+.041f*Sin(6*u))+.018f,.03f*Sin(u*4+v*7)-.096f*v),
                    Cloth,.123f,.51f);
            }
        }

        void Sleeve(Limb l)
        {
            float s=l.s;
            float end=Wrist+(s*mirror>0?.144f:.061f);
            var cut=new Profile(
                Wrist,.064f,.078f,.003f, Wrist+.186f,.074f,.088f,-.011f,
                Wrist+.329f,.067f,.086f,-.002f, Elbow-.082f,.076f,.081f,-.006f,
                Elbow,.086f,.094f,-.011f, Elbow+.102f,.078f,.084f,.006f,
                Shoulder-.165f,.089f,.107f,.004f, Shoulder-.019f,.105f,.119f,-.004f,
                Shoulder+.035f,.091f,.099f,-.011f, Shoulder+.073f,.049f,.058f,-.011f,
                Shoulder+.084f,.006f,.009f,-.014f);
            BoneWeight SleeveSkin(Vector3 p)
            {
                if (p.y>Shoulder-.185f)
                    return Weight(l.upper,chest,E(Shoulder-.148f,Shoulder+.078f,p.y)
                        *E(.443f,.219f,Abs(p.x)));
                return Weight(l.fore,l.upper,E(Elbow-.101f,Elbow+.108f,p.y));
            }
            Vector3 Cloth(float a,float h,float bias=0)
            {
                float crease=Fold(h-Elbow+.086f*Sin(a*2+.29f*s),.023f)
                    +.83f*Fold(h-Elbow+.055f+.091f*Sin(a*2+.462f*s),.018f)
                    +.74f*Fold(h-Elbow-.067f+.062f*Sin(a*2-.52f*s),.013f);
                float bunch=Fold(h-end-.141f-.021f*Sin(a*3),.022f)
                    +.74f*Fold(h-end-.084f-.038f*Sin(a+.13f),.019f);
                float grain=.0045f*Sin(8*a+8*h+.51f*Sin(18*h))+.002f*Sin(14*a-9*h);
                var p=cut.At(a,h,bias+(.0086f*crease+.009f*bunch+grain)*E(Shoulder+.08f,Shoulder-.016f,h));
                p.x+=s*(.304f+.029f*B(h-1.876f,.247f)-.051f*E(Shoulder-.081f,Shoulder+.084f,h));
                p.y+=.014f*Sin(a*2+.26f)*B(h-end,.102f);
                return p;
            }
            Round(coat,43,79,end,Shoulder+.084f,(a,h)=>Cloth(a,h),SleeveSkin,1);
            Round(leather,44,9,end-.007f,end+.081f,(a,h)=>Cloth(a,h,.005f),SleeveSkin,1);
            Sheet(lining,44,4,(u,v)=>
            {
                float a=Tau*u;
                return Cloth(a,end-.007f+.036f*v,.004f-.041f*v);
            },SleeveSkin,1,.13f,true,true);
            Cord(thread,SleeveSkin,t=>Cloth(Tau*t,end+.071f,.0056f),.00138f,64,4);
            Cord(coat,SleeveSkin,t=>Cloth(Tau*t,end-.006f,.005f),.0049f,57,6);
            Cord(coat,SleeveSkin,t=>Cloth(s*(1.99f+.16f*Sin(t*3)),Lerp(end+.082f,Shoulder,t),.0019f),.0038f,68,6);
            Stud(brass,SleeveSkin,Cloth(s*1.51f,end+.038f,.007f),V(.005f,.010f,.01f),10,6);
            // A length of exposed wrist between the soaked cuff and the palm.
            Round(skin,27,24,Wrist+.006f,end+.104f,(a,h)=>
            {
                float t=E(Wrist,end+.08f,h);
                float r=.039f+.019f*t+.0022f*Sin(a*6+.53f);
                return V(.304f*s+Sin(a)*r,h,Cos(a)*(r+.009f)-.005f);
            },p=>Weight(l.palm,l.fore,E(Wrist-.044f,Wrist+.033f,p.y)),1);
        }
    }
}
