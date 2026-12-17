using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class Figure
    {
        // At a distance only the off-centre crown, the throat and the high collar
        // separate. Close up, one side of the mouth disappears behind a sealed ear.
        void FaceAndThroat()
        {
            var stalk=new Profile(
                2.177f,.154f,.109f,-.017f, 2.297f,.124f,.105f,.003f,
                2.359f,.099f,.098f,.013f, 2.428f,.075f,.088f,.028f,
                2.515f,.065f,.075f,.044f, 2.577f,.068f,.077f,.060f,
                2.636f,.078f,.082f,.076f, 2.698f,.078f,.087f,.099f,
                2.761f,.038f,.049f,.107f);
            BoneWeight Stem(Vector3 p)
            {
                if (p.y<2.406f) return Weight(chest,neck,E(2.23f,2.383f,p.y));
                if (p.y<2.605f) return Weight(neck,throat,E(2.421f,2.566f,p.y));
                return Weight(throat,head,E(2.576f,2.719f,p.y));
            }
            Vector3 Column(float a,float h)
            {
                float v=(h-2.25f)*2.2f, k=Abs(a);
                float tendons=.0079f*B(k-.26f-1.15f*v,.155f)+.004f*B(k-.17f-.19f*v,.087f)
                    -.006f*B(k-.62f-.96f*v,.137f)+.0024f*B(k-1.94f,.2f);
                float ridges=.0019f*B(k,.47f)*Sin(h*170+.9f*Sin(h*79)+4*Cos(a*2.1f));
                float ring=.0024f*Fold(h-2.468f+.012f*Cos(a*3),.007f)
                    +.002f*Fold(h-2.505f+.015f*Cos(a*2+.18f),.005f);
                float larynx=.011f*B(k,.249f)*B(h-2.559f,.034f);
                return stalk.At(a,h,tendons+(ridges+ring+larynx)*E(2.26f,2.42f,h));
            }
            Round(skin,60,78,2.19f,2.756f,Column,Stem,1);
            for (int s=-1;s<=1;s+=2)
            {
                Cord(edge,Stem,v=>
                {
                    float a=s*(.09f+1.109f*v+.068f*Sin(v*21))+.19f;
                    return Column(a,2.351f+.254f*v)-Rad(a)*.0011f;
                },.00184f,49,5,t=>Sin(t*PI));
            }

            var dome=new Profile(
                -.164f,.002f,.003f,.077f, -.156f,.027f,.034f,.072f,
                -.142f,.046f,.059f,.057f, -.114f,.063f,.085f,.037f,
                -.061f,.081f,.105f,.021f, -.016f,.101f,.126f,.007f,
                .024f,.108f,.139f,-.012f, .079f,.113f,.147f,-.024f,
                .124f,.105f,.134f,-.036f, .161f,.089f,.104f,-.039f,
                .185f,.068f,.079f,-.038f, .203f,.033f,.044f,-.039f,
                .208f,.002f,.003f,-.039f);
            Vector3 centre=V(0,Skull,Face);
            Skin cranium=Solid(head);
            float Eye(float a) => .019f+.015f*Sq(Abs(a)-.57f)+.0055f*mirror*Sin(a*1.42f)
                +.003f*Cos(7*a);
            float Mouth(float a)
            {
                float j=a*mirror;
                return -.078f+.051f*E(.16f,1.33f,j)-.013f*B(j+.48f,.46f)
                    +.031f*E(.8f,2,Abs(j))+.0025f*Sin(9*a+.43f);
            }
            float Split(float a) => E(1.41f,1.09f,a*mirror)*E(-.91f,-.68f,a*mirror);
            Vector3 SkullAt(float a,float h,float extra=0)
            {
                float k=Abs(a), e=h-Eye(a);
                float m=h-Mouth(a);
                float temple=B(k-1.19f,.32f);
                float orbit=B(k-.536f,.324f);
                float cheek=.011f*B(k-.84f,.365f)*B(e+.043f,.028f);
                float crown=.0016f*Sin(a*6+3*h+1)*B(h-.125f,.06f)
                    +.0054f*B(k-1.089f,.19f)*B(h-.074f,.071f);
                float bony=.006f*B(k,.157f)*B(h-.011f,.08f)
                    +.011f*B(k,.176f)*B(h+.021f,.018f)
                    -.0053f*B(k-.28f,.194f)*B(h+.054f,.029f)
                    -.009f*temple*B(e+.081f,.066f);
                float lid=orbit*(-.022f*B(e,.024f)+.010f*B(e-.026f,.019f)
                    +.003f*B(e+.018f,.008f)-.011f*B(e,.0047f));
                float fold=Split(a)*(-.011f*B(m,.0066f)+.0042f*B(m-.009f,.006f)+.0041f*B(m+.01f,.008f));
                float furrow=.0024f*Fold(m+.031f-.019f*k,.0041f)*B(k-.867f,.29f)
                    +.002f*Fold(e+.026f-.009f*k,.0033f)*orbit
                    +.0014f*Fold(e-.056f+.009f*Cos(a*4),.005f)*B(k,.83f);
                float r=(crown+cheek+bony+lid+fold+furrow+
                    .00049f*Sin(21*a+17*h+Sin(h*49))*Cos(73*h+Sin(a*14)))*E(-.162f,-.119f,h)*E(.208f,.174f,h);
                Vector3 p=dome.At(a,h,r+extra);
                p.x+=mirror*(.014f*E(-.066f,.194f,h)-.009f*E(.012f,-.164f,h));
                return p+centre;
            }

            float Gap(float a) => Split(a)*(.0027f+.0078f*B(a-.07f*mirror,.35f)+.005f*B(a-.83f*mirror,.16f));
            BoneWeight Mandible(Vector3 p)
            {
                float front=E(-.085f,.063f,p.z-Face);
                return Weight(head,jaw,front*E(.064f,-.046f,p.y-Skull));
            }
            // Reflective recess between two separately weighted skin edges.
            const int azimuth=124;
            Sheet(skin,azimuth,76,(u,v)=>
            {
                float a=Tau*(u-.5f);
                float h=Lerp(Mouth(a)+Gap(a)*.43f,.208f,v*(.61f+.39f*v));
                return SkullAt(a,h);
            },cranium,1,1,true);
            Sheet(skin,azimuth,27,(u,v)=>
            {
                float a=Tau*(u-.5f);
                return SkullAt(a,Lerp(-.164f,Mouth(a)-Gap(a)*.57f,v));
            },Mandible,1,.41f,true);
            // Same angular parameterisation as the skin, with extra overlap behind
            // the lips. Height maps to hinge weight across the recessed membrane.
            Sheet(depth,azimuth,14,(u,v)=>
            {
                float a=Tau*(u-.5f);
                float h=Mouth(a)+(.025f+Gap(a)*1.5f)*(v-.55f);
                return SkullAt(a,h,-.002f-.018f*Sin(PI*v)*Split(a));
            },p=>
            {
                float a=Atan2(p.x,p.z-Face);
                float upper=E(-.011f,.009f,p.y-Skull-Mouth(a));
                return Weight(head,jaw,(1-upper)*E(-.084f,.059f,p.z-Face));
            },1,.12f,true);
            for (int n=0;n<2;n++)
            {
                float d=n==0 ? -.57f : .43f;
                Cord(edge,n==0?(Skin)Mandible:cranium,v=>
                {
                    float a=mirror*Lerp(-.847f,1.35f,v);
                    return SkullAt(a,Mouth(a)+d*Gap(a),.0006f);
                },.0024f,73,6,v=>Sin(PI*v)*(.83f+.18f*Sin(33*v)));
            }
            for (int s=-1;s<=1;s+=2)
            {
                // A nearly sealed socket. The tiny exposed lens catches light
                // only as the beam crosses it. No emission or painted glint.
                Vector3 Orbit(float u,float v)
                {
                    float a=s*(.276f+.606f*u);
                    float d=Sin(PI*u)*(.0053f+.0013f*Sin(7*u));
                    return SkullAt(a,Eye(a)+(v*2-1)*d,.0025f+(1-Sq(v*2-1))*d);
                }
                Sheet(depth,36,7,Orbit,cranium,.2f,.06f,false,s<0);
                for (int j=0;j<2;j++)
                    Cord(edge,cranium,v=>Orbit(v,j),j==0?.00148f:.0021f,29,6,t=>Sin(t*PI));
                float spot=s*(.463f+.035f*mirror*s);
                Stud(lens,cranium,SkullAt(spot,Eye(spot),.0086f),V(.0059f,.0042f,.0061f),16,10);
                // Delicate folds disappear into the cheek, breaking up the rim.
                for (int i=0;i<3;i++)
                {
                    Cord(skin,cranium,v=>
                    {
                        float a=s*(.286f+.13f*i+.68f*v);
                        return SkullAt(a,Eye(a)-.011f-.005f*i+.007f*v*v-.006f*Sin(PI*v)
                            +.0017f*Sin(6*v+1.94f*i),-.00066f);
                    },.00186f,28,5,t=>Sin(PI*t));
                }
                // Narrow nasal channels and an irregular fold into the cheek.
                Cord(edge,cranium,v=>
                {
                    float a=s*(.043f+.126f*v);
                    return SkullAt(a,-.029f-.006f*Sin(PI*v)-.005f*v+.002f*s*mirror,.00006f);
                },.00135f,14,6,t=>Sin(PI*t));
                Cord(skin,cranium,v=>
                {
                    float a=s*(.148f+.37f*v+.062f*Sin(PI*v*1.82f));
                    return SkullAt(a,-.024f-.054f*v,-.00123f);
                },.00196f,23,6,t=>Sin(PI*t));
                // Narrow folded ear without a lobe.
                Cord(skin,cranium,v=>
                {
                    float a=s*(1.53f+.215f*Sin(PI*v));
                    return SkullAt(a,-.055f+.108f*v,.0006f);
                },.0079f,29,9,t=>Sin(PI*t));
                Cord(edge,cranium,v=>
                {
                    float a=s*(1.546f+.116f*Sin(PI*v));
                    return SkullAt(a,-.044f+.083f*v,.0003f);
                },.0021f,18,6,t=>Sin(PI*t));
            }
            // Sparse wet strands contour the crown rather than covering the face.
            for (int i=0;i<47;i++)
            {
                float k=Sin(i*73.7f);
                float a=mirror*(1.126f+i*.036f+.073f*k);
                Cord(depth,cranium,v=>
                {
                    float h=Lerp(.176f+.019f*k,-.052f-.025f*Cos(5.17f*i),v);
                    float theta=a+.089f*Sin(4*v+.67f*k)+.291f*v;
                    return SkullAt(theta,h,.00048f+.0011f*Sin(4*v+i));
                },.00082f+.00041f*k,34,4,t=>.3f+.7f*Sin(PI*t));
            }
        }

        static float JointAt(int index) => index==0?0:index==1?.418f:.767f;
        static float Length(int j) => j==0?.196f:j==1?.223f:j==2?.257f:j==3?.218f:.151f;
        static Vector3 FingerBase(float s,int j)
        {
            if (j==4) return V(s*.283f,Wrist-.071f,.061f);
            return V(s*(.302f-.0022f*Sq(j-1)),Wrist-.163f+.006f*Sq(j-1),.053f-j*.0365f);
        }
        void Hand(Limb l)
        {
            float s=l.s;
            var palm=new Profile(
                -.182f,.018f,.041f,.002f, -.162f,.026f,.071f,-.002f,
                -.138f,.029f,.075f,-.001f, -.094f,.033f,.066f,.003f,
                -.067f,.034f,.060f,.005f, -.023f,.037f,.051f,0,
                .006f,.041f,.052f,-.004f, .074f,.044f,.050f,-.011f);
            BoneWeight Palm(Vector3 p) => Weight(l.palm,l.fore,E(Wrist-.033f,Wrist+.043f,p.y));
            Vector3 Carpus(float a,float h)
            {
                var p=palm.At(a,h);
                float t=E(-.043f,-.131f,h);
                float x=p.x-s*(.008f*t*Sq(p.z/.07f)+.003f*t);
                if (s*p.x>0)
                    x+=s*t*.0039f*Cos((p.z+.002f)*173+.64f)*E(.071f,.043f,Abs(p.z));
                return V(x+s*.304f,h+Wrist,p.z);
            }
            Round(skin,32,24,-.182f,.073f,Carpus,Palm,1);

            for (int j=0;j<5;j++)
            {
                bool thumb=j==4;
                float len=Length(j);
                Vector3 start=FingerBase(s,j);
                float r=thumb?.0212f:.01795f-.0014f*Abs(j-1);
                int k=3*j;
                BoneWeight Digit(Vector3 p)
                {
                    float t=(start.y-p.y)/len;
                    if (t<.198f) return Weight(l.palm,l.finger[k],E(-.093f,.12f,t));
                    if (t<.56f) return Weight(l.finger[k],l.finger[k+1],E(.346f,.483f,t));
                    return Weight(l.finger[k+1],l.finger[k+2],E(.705f,.814f,t));
                }
                Vector3 Phalanx(float a,float h)
                {
                    float t=-h/len;
                    float radius=r*(.905f-.29f*t+.146f*B(t,.089f)+.175f*B(t-.418f,.065f)
                        +.114f*B(t-.767f,.052f)+.049f*B(t-.933f,.047f));
                    radius*=Sqrt(Max(.001f,1-Sq(E(.948f,1,t))));
                    float lines=.00103f*(Fold(t-.4f,.008f)+Fold(t-.433f,.01f)+Fold(t-.762f,.009f));
                    float x=(radius+lines)*Sin(a)-s*.011f*Sq(Max(t,0));
                    return start+V(x,h,(radius+lines)*Cos(a));
                }
                Round(skin,13,40,-len,.028f,Phalanx,Digit,1);
                for (int n=1;n<=2;n++)
                    Cord(edge,Digit,v=>Phalanx(s*(1.57f+(v-.5f)*1.73f),-len*JointAt(n)),
                        .00091f,10,4,v=>Sin(PI*v));
                // Keratin plates sit on the dorsal arc. Index and middle nail are
                // trimmed. The last two are long enough to trail across a surface.
                Sheet(horn,9,13,(u,v)=>
                {
                    float t=Lerp(.802f,j==2||j==3?1.038f:.984f,v);
                    float a=s*(1.57f+(u-.5f)*1.356f*(.79f+.2f*Sin(PI*v)));
                    var p=Phalanx(a,-len*Min(.941f,t));
                    float end=E(.932f,1.05f,t);
                    return V(p.x+s*(.0012f-.0059f*end),start.y-len*t+.0021f*Sq(2*u-1),p.z);
                },Digit,.084f,.146f,false,s>0);
                if (!thumb)
                {
                    Cord(skin,Palm,v=>
                    {
                        float z=Lerp(-.001f,start.z,v), h=-.019f-.126f*v;
                        float a=s*Acos(Clamp(z/(.051f+.021f*v),-.98f,.98f));
                        return Carpus(a,h)-V(s*.00195f,0,0);
                    },.003f,18,6,v=>Sin(PI*v));
                }
            }
        }
    }
}
