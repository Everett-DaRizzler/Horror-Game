using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class Figure
    {
        void Leg(Limb l)
        {
            float s=l.s;
            var pants=new Profile(
                .187f,.064f,.079f,-.008f, .337f,.078f,.095f,-.009f,
                .401f,.088f,.105f,-.011f, .538f,.069f,.093f,-.022f,
                .659f,.077f,.09f,-.012f, .731f,.069f,.081f,.012f,
                .798f,.079f,.091f,.019f, .899f,.082f,.099f,.003f,
                1.119f,.097f,.113f,.002f, 1.291f,.115f,.139f,0,
                1.426f,.118f,.146f,-.002f, 1.562f,.099f,.121f,-.005f);
            BoneWeight LegSkin(Vector3 p) => p.y>1.196f ?
                Weight(l.thigh,hip,E(1.29f,1.532f,p.y)) :
                Weight(l.shin,l.thigh,E(Knee-.099f,Knee+.087f,p.y));
            Vector3 Cloth(float a,float h)
            {
                float bend=.0072f*Fold(h-Knee+.076f*Sin(a+.33f*s),.027f)
                    +.0068f*Fold(h-Knee-.057f+.093f*Sin(a+.71f*s),.029f)
                    +.0082f*Fold(h-Knee+.053f+.089f*Cos(a*2-.145f),.021f);
                float ankle=.009f*Fold(h-.419f-.054f*Cos(2*a-.369f*s),.021f)
                    +.01f*Fold(h-.364f-.047f*Sin(a*3+.2f),.015f);
                float drape=.0049f*Sin(8*a+h*3+.78f*Cos(17*h))+.0026f*Sin(13*a-h*4.3f);
                var p=pants.At(a,h,bend+ankle+drape);
                p.x+=s*(.129f-.042f*E(1.176f,1.508f,h)+.012f*B(h-.672f,.237f));
                return p;
            }
            Round(denim,37,76,.216f,1.54f,Cloth,LegSkin,1);
            Cord(denim,LegSkin,t=>Cloth(s*(1.59f+.148f*Sin(t*7)),Lerp(.311f,1.369f,t)),.0039f,79,6);
            Cord(thread,LegSkin,t=>Cloth(s*(1.59f+.148f*Sin(t*7)),Lerp(.332f,1.371f,t))
                +V(.0038f*s,0,.0009f),.00086f,67,4);
        }

        void Boot(Limb l)
        {
            float s=l.s;
            BoneWeight BootSkin(Vector3 p)
            {
                if (p.y>.101f) return Weight(l.ankle,l.shin,E(.113f,.252f,p.y));
                return Weight(l.ankle,l.toe,E(.157f,.229f,p.z));
            }
            // The same welt path forms the bottom of the upper and its tread.
            var upper=new Profile(
                .011f,.084f,.189f,.092f, .024f,.087f,.193f,.093f,
                .039f,.088f,.192f,.093f, .046f,.084f,.186f,.091f,
                .067f,.082f,.184f,.089f, .086f,.077f,.171f,.079f,
                .112f,.073f,.147f,.058f, .135f,.07f,.115f,.03f,
                .168f,.063f,.087f,.005f, .208f,.069f,.088f,.002f,
                .309f,.085f,.109f,-.004f, .331f,.085f,.104f,-.003f);
            Vector3 Hide(float a,float h,float trim=0)
            {
                float crease=.0061f*Fold(h-.164f+.021f*Cos(a*2+.8f),.016f)
                    +.0048f*Fold(h-.219f+.032f*Cos(a+.391f),.014f)
                    +.0039f*Fold(h-.267f+.015f*Sin(3*a),.013f);
                var p=upper.At(a,h,trim+crease);
                float flat=E(.173f,.066f,h);
                p.x*=1+flat*(.23f*Sq(Cos(a))-.18f*E(.157f,-.052f,p.z));
                p.x+=.129f*s-.016f*s*E(.153f,.277f,p.z);
                if (s>0)
                {
                    float chip=B(p.x-.157f,.034f)*B(p.z+.09f,.03f)*E(.044f,.021f,h);
                    p.z+=.029f*chip;
                    p.y+=.013f*chip;
                }
                p.y+=.012f*B(p.z-.051f,.056f)*E(.072f,.023f,h);
                return p;
            }
            Round(leather,39,34,.043f,.327f,(a,h)=>Hide(a,h),BootSkin,1);
            Round(rubber,47,8,.01f,.044f,(a,h)=>Hide(a,h,.002f),BootSkin,1);
            Sheet(rubber,47,4,(u,v)=>Vector3.Lerp(Hide(Tau*u,.011f,.002f),V(.129f*s,.008f,.091f),v),
                BootSkin,1,.19f,true);
            Cord(leather,BootSkin,t=>Hide(Tau*t,.044f,.001f),.0059f,54,7);
            Cord(thread,BootSkin,t=>Hide(Tau*t,.048f,.003f),.00141f,53,4);
            Cord(leather,BootSkin,t=>Hide(Tau*t,.323f),.0077f,43,7);
            Sheet(leather,43,4,(u,v)=>Hide(Tau*u,.325f-v*.033f,-v*.02f),BootSkin,1,.086f,true);
            // Heel and forefoot lugs. An interrupted crescent on the right heel.
            for (int band=0;band<12;band++)
            {
                if (band==4 || band==5) continue;
                float z=-.077f+band*.03f;
                for (int j=-1;j<=1;j++)
                {
                    if (band==0 && j!=0 || band==11 && j==1) continue;
                    float x=.129f*s+j*(band<4?.034f:.043f)-.012f*s*E(.148f,.257f,z);
                    if (s>0 && band==1 && j>0) continue;
                    Stud(rubber,BootSkin,V(x,.009f,z),V(.022f,.011f,.015f),7,4);
                }
            }
            for (int side=-1;side<=1;side+=2)
            {
                Vector3 Fit(int q,float h) => Hide(q*.471f,h,.005f);
                Cord(leather,BootSkin,v=>Fit(side,Lerp(.117f,.317f,v)),.0051f,24,6);
                for (int i=0;i<6;i++)
                {
                    float h=.14f+.032f*i;
                    Stud(brass,BootSkin,Fit(side,h),V(.0084f,.0071f,.004f),9,5);
                    if (i>=5) continue;
                    Cord(thread,BootSkin,v=>Hide(side*.471f*(1-2*v),h+.032f*v,.009f+.002f*side),
                        .00293f,9,5);
                }
            }
        }
    }
}
