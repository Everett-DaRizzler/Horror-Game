using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {
        // The reminders are old family landscape prints. Each card bends away
        // from the door below its magnet. No invented puzzle text or codes.
        void Postcards(int n)
        {
            int count=n==4?1:n%2==1?3:2;
            for(int i=0;i<count;i++){
                float x=-1.184f+(i==0?-.093f:i==1?.021f:.109f);
                float y=i==1?1.394f:1.049f+.042f*i;
                At(V(x,y,-.692f),Z*(9*Sin(n+i*4)));
                float w=i==1?.191f:.153f;
                float h=w*.85f;
                Vector3 Paper(float u,float v){
                    float lift=.013f*Pow(1-v,3)*(.564f+u)+.002f*Sq(u-.48f);
                    return V(w*(u-.5f),h*(v-.5f),-lift);
                }
                Grid(chalk,8,7,Paper,w,h,reverse:true);
                Grid(Print(n+2*i),8,7,(u,v)=>Paper(.078f+.844f*u,.173f+.697f*v)-Z*.0011f,1,1,reverse:true);
                var a=Paper(.478f,.903f);
                At(a,X*-90);
                Turn(0,0,0,i==1?reed:n%2==0?clay:slate,14,(0,.014f),(.008f,.015f),
                    (.013f,.013f),(.016f,.008f),(.017f,0));
                Back();Back();
            }
        }

        // Add growth only to existing sill pots on the original ten house plans.
        void SillPots(Transform home,AccessPoint lamp,int n,int s)
        {
            int plan=-1;
            foreach(Transform part in home){
                if(!part.name.StartsWith("Dwelling ",StringComparison.Ordinal))continue;
                plan=int.Parse(part.name.Substring(9,2))-1;break;
            }
            if(plan<0)return;
            bool small=n>=24;
            int span=small?1:2;
            float door=lamp.transform.localPosition.x-.749f*s;
            float z=home.InverseTransformPoint(lamp.fixture.transform.position).z/.517f;
            for(int j=-span;j<=span;j++){
                float x=j*(small?2.47f:2.45f);
                int k=13*plan+j+4;
                if(Abs(x-door)<.43f||k%4!=1)continue;
                float half=small?.8205f:j==0?.8525f:.695f;
                At(V(x+.16f*half,1.249f,z+.231f));
                Rod(-Y*.008f,Y*.001f,.116f,walnut,18);
                Ring(Y*-.014f,.122f,.005f,clay,21);
                for(int i=0;i<8;i++){
                    float angle=i*2.39f+n;
                    var ray=Arc(angle);
                    var a=ray*.032f;
                    var b=a+Y*(.105f+.021f*Sin(i+n));
                    var c=ray*.119f+Y*(.227f+.064f*Cos(angle));
                    var d=ray*.158f+Y*(.161f+.073f*Sin(angle));
                    if(i>=6){
                        c=V((i==6?.141f:-.139f),.128f,.302f);
                        d=V((i==6?.183f:-.104f),-.29f-.071f*Cos(n),.237f);
                    }
                    Vector3 Stem(float t)=>Cubic(a,b,c,d,t);
                    Cord(Stem,9,.0023f,LeafGreen,4,t=>1-.58f*t);
                    for(int q=0;q<6;q++){
                        float t=.219f+q*.152f;
                        var p=Stem(t);
                        var tip=p+Arc(i+q*2.39f)*.067f+Y*(.029f*Cos(i+t*5));
                        Leaf(p,tip,.023f,.017f,.012f,q%5==0?reed:q%2==0?LeafShade:LeafGreen);
                    }
                }
                Back();
            }
        }

        void WashJug(Vector3 p,float angle,Material m,Material ink)
        {
            At(p,Y*angle);
            var profile=new (float y,float r,float x)[]{
                (0,.052f,0),(.011f,.058f,0),(.038f,.058f,0),(.043f,.057f,0),(.049f,.058f,0),
                (.113f,.059f,0),(.139f,.054f,-.003f),(.154f,.046f,-.007f),(.163f,.031f,-.015f),
                (.179f,.022f,-.019f),(.201f,.021f,-.019f)};
            Grid(m,22,profile.Length-1,(u,v)=>{
                var a=profile[RoundToInt(v*(profile.Length-1))];
                return V(a.x,a.y,0)+Arc(u*Tau)*a.r;
            },.348f,.221f,true);
            Cord(t=>Cubic(V(.042f,.118f,0),V(.118f,.172f,0),V(.056f,.193f,0),
                V(-.001f,.189f,0),t),14,.011f,m,8);
            Turn(-.019f,.199f,0,ink,18,(0,.025f),(.007f,.026f),(.01f,.024f),(.031f,.024f),(.033f,.022f),(.033f,0));
            for(int i=0;i<18;i++){
                var q=V(-.019f,.211f,0)+Arc(i*Tau/18)*.024f;
                Rod(q,q+Y*.016f,.0011f,ink,4);
            }
            Grid(chalk,14,2,(u,v)=>Arc(.647f+u*1.845f)*.0598f+Y*(.041f+.073f*v),.103f,.073f);
            Grid(ink,14,1,(u,v)=>Arc(.695f+u*1.739f)*.0606f+Y*(.089f+.017f*v),.102f,.017f);
            for(int j=0;j<4;j++)
                Grid(ink,9,1,(u,v)=>Arc(1.016f+u*(1.095f-.079f*j))*.0606f+Y*(.053f+j*.008f+.003f*v),.062f,.003f);
            Back();
        }

        void Runner(int n)
        {
            // Keep the centre of the dresser clear for the story objects.
            At(V(-.484f,1.0437f,-.247f));
            var linen=Cloth("linen","d2c29e");
            Grid(linen,21,24,(u,v)=>V((u-.5f)*.381f,.00057f*Sin(u*31+v*27),(.5f-v)*.413f),.381f,.413f);
            foreach(int k in sides){
                for(int j=0;j<14;j++){
                    float x=-.177f+.027f*j;
                    Cord(t=>V(x+.014f*Cos(PI*t),0,k*(.207f+.017f*Sin(PI*t))),6,.00165f,linen,4);
                }
                for(int j=0;j<15;j++){
                    float z=-.193f+.0275f*j;
                    Cord(t=>V(k*(.189f+.016f*Sin(PI*t)),0,z+.014f*Cos(PI*t)),6,.00165f,linen,4);
                }
            }
            Back();
        }
    }
}
