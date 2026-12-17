using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Furniture and fittings in the original six building shells, in site-local metres.
    // Solid furnishings use simple bounds. Screws, instruments and paper are visual only.
    internal sealed partial class LandmarkRooms
    {
        readonly Material oak=M("98643e","wood",.46f), gum=M("344d46","paint",.49f),
            pine=M("b48755","wood",.48f), black=M("201f1a","rubber",.31f),
            oxblood=M("76362b","paint",.45f), rubber=M("3a3934","rubber",.32f),
            iron=M("434440","metal",.45f,.33f), ink=M("282b2c","paint",.31f),
            steel=M("989c95","metal",.62f,.61f), brass=M("b78a56","metal",.62f,.57f),
            enamel=M("dcd5bd","paint",.46f), paper=M("cdc5a9","paint",.31f),
            ash=M("4a3528","wood",.4f), amber=M("d3983a","paint",.53f),
            mint=Glow("96d0a7",31), red=Glow("ff3514",54), lemon=Glow("ffbc45",55);

        static void B(float x,float y,float z,float w,float h,float d,Material m,float yaw=0)
            =>Box(V(x,y,z),V(w,h,d),m,V(0,yaw,0));
        static void Bar(float x,float y0,float y1,float z,float r,Material m,int n=12)
            =>Rod(V(x,y0,z),V(x,y1,z),r,m,n);
        static void Disc(float x,float y,float z,float r,float d,Material m,int n=16)
            =>Rod(V(x,y,z),V(x,y,z-d),r,m,n);
        static void Bound(string label,Vector3 p,Vector3 size)
        {
            var t=new GameObject(label).transform;
            t.SetParent(Kit.parent,false);
            t.localPosition=local.MultiplyPoint3x4(p);
            t.localRotation=local.rotation;
            t.gameObject.AddComponent<BoxCollider>().size=size;
        }
        static void Cord(Material m,float r,params Vector3[] p)
        {
            for(int j=1;j<p.Length;j++)Rod(p[j-1],p[j],r,m,7);
        }
        void Table(float width,float depth,float y,Material top)
        {
            Bound("Joined trestle",V(0,y/2,0),V(width,y,depth));
            B(0,y-.029f,0,width,.058f,depth,top);
            foreach(int side in new[]{-1,1})
            {
                float x=side*(width/2-.106f);
                B(x,y-.114f,0,.048f,.119f,depth-.08f,ash);
                B(0,y-.109f,side*(depth/2-.064f),width-.15f,.106f,.046f,oak);
                B(x,.186f,0,.072f,.067f,depth-.09f,oak);
                for(int f=-1;f<=1;f+=2)
                {
                    float z=f*(depth/2-.103f);
                    B(x,(y-.04f)/2,z,.077f,y-.04f,.077f,oak);
                    B(x,.012f,z,.084f,.024f,.084f,rubber);
                    Disc(x,y-.109f,depth/2*(-f)+.071f*f,.009f,.038f,brass,6);
                }
            }
            B(0,.193f,0,width-.107f,.081f,.068f,oak);
        }
        void Seat(float x,float y,float z,float yaw)
        {
            Push(V(x,y,z),V(0,yaw,0));
            Bound("Bent-tube chair",V(0,.43f,.017f),V(.47f,.86f,.48f));
            B(0,.437f,0,.457f,.049f,.43f,ash);
            B(0,.464f,0,.448f,.033f,.425f,ink);
            B(0,.471f,0,.433f,.029f,.416f,gum);
            Box(V(0,.798f,.238f),V(.45f,.224f,.053f),gum,V(7,0,0));
            for(int s=-1;s<=1;s+=2)
            {
                float u=s*.194f;
                Cord(steel,.017f,V(u,.02f,-.176f),V(u,.387f,-.184f),V(u,.42f,-.149f),
                    V(u,.42f,.161f),V(u,.378f,.191f),V(u,.02f,.198f));
                Cord(iron,.016f,V(u,.42f,.167f),V(u,.62f,.204f),V(u,.886f,.277f));
                Bar(u,.002f,.059f,-.176f,.022f,black);
                Bar(u,.002f,.059f,.198f,.022f,black);
                Disc(u,.82f,.283f,.013f,.098f,brass,8);
            }
            Pop();
        }
        void Logbook(Vector3 p,string heading,float yaw)
        {
            Push(p,V(0,yaw,0));
            B(0,.009f,0,.245f,.018f,.322f,ash);
            for(int j=0;j<5;j++)B(.001f*j,.019f+.0015f*j,0,.226f,.0014f,.299f,paper,j*.66f);
            Push(V(.004f,.027f,0),V(90,0,0));
            Text(heading,V(0,.104f,-.0004f),.015f,ink);
            for(int i=0;i<=13;i++)
            {
                float y=.084f-.016f*i;
                B(0,y,0,.194f,.0008f,.001f,ink);
                if(i<9)B(-.054f,y-.009f,0,.053f+.018f*Sin(4*i),.002f,.001f,ink);
            }
            for(int i=0;i<4;i++)B(-.096f+i*.064f,-.02f,0,.001f,.208f,.001f,ink);
            Pop();
            B(0,.031f,.144f,.089f,.011f,.023f,steel);
            Rod(V(.051f,.033f,-.093f),V(.12f,.033f,.063f),.0048f,amber,6);
            Cone(V(.051f,.033f,-.093f),V(.045f,.033f,-.106f),.0049f,.001f,pine,6);
            Pop();
        }
        void Mug(Vector3 pos,Material finish)
        {
            Push(pos);
            Bar(0,0,.098f,0,.045f,finish,24);
            Bar(0,.093f,.1f,0,.046f,iron,24);
            Bar(0,.099f,.101f,0,.041f,ash,24);
            for(int j=0;j<10;j++)
            {
                Vector3 P(int i)=>V(.04f+.033f*Sin(i*PI/10),.055f+.032f*Cos(i*PI/10),0);
                Rod(P(j),P(j+1),.0066f,finish,6);
            }
            Pop();
        }
        void Files(Vector3 corner,int count)
        {
            Push(corner);
            for(int j=0;j<count;j++)
            {
                float x=.053f*j,h=.284f+.027f*Sin(2.2f*j),d=.218f+.014f*Cos(3.6f*j);
                B(x,h/2,0,.051f,h,d,j%5==0?oxblood:j%3==0?gum:ink);
                B(x,h-.069f,-d/2-.002f,.036f,.081f,.003f,paper);
                B(x,h+.001f,.003f,.042f,.003f,d-.018f,paper);
                for(int k=0;k<3;k++)B(x,h-.05f-k*.012f,-d/2-.004f,.026f,.003f,.001f,ink);
                Disc(x,.048f,-d/2,.012f,.004f,brass,10);
                Disc(x,.048f,-d/2-.004f,.008f,.002f,black,10);
            }
            Pop();
        }
        void CeilingStrip(float x,float y,float z,float lumens)
        {
            Push(V(x,y,z));
            B(0,-.036f,0,1.34f,.081f,.236f,iron);
            for(int s=-1;s<=1;s+=2)
            {
                float u=.622f*s;
                B(u,-.106f,0,.052f,.093f,.214f,enamel);
                Rod(V(-.602f,-.114f,.051f*s),V(.602f,-.114f,.051f*s),.021f,Glow("feecc6",385),12);
            }
            for(int j=0;j<10;j++)
                Cord(iron,.004f,V(-.54f+.12f*j,-.069f,-.106f),V(-.54f+.12f*j,-.154f,-.088f),
                        V(-.54f+.12f*j,-.154f,.088f),V(-.54f+.12f*j,-.069f,.106f));
            Lamp(V(0,-.253f,0),"ffe5b8",lumens,4.72f);
            Pop();
        }
    }
}

