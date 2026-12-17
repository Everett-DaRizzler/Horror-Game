using System;
using static System.Math;

namespace Alder
{
    // Local raster of four botanically different sprays. The same small branch
    // is folded around a woody spine in 3D, and is shared at every distance.
    internal sealed class CanopyLeaves
    {
        internal const int Size=1024;
        const int Tile=Size/2;
        readonly byte[] pixels=new byte[Size*Size*4];
        readonly Random rng=new Random(121908);
        int ox,oy;
        struct P
        {
            public float x,y;
            public P(float a,float b){x=a;y=b;}
            public P Perp=>new P(-y,x);
            public static P operator +(P a,P b)=>new P(a.x+b.x,a.y+b.y);
            public static P operator -(P a,P b)=>new P(a.x-b.x,a.y-b.y);
            public static P operator *(P a,float b)=>new P(a.x*b,a.y*b);
            public float Dot(P p)=>p.x*x+p.y*y;
        }
        static P D(float angle)=>new P((float)Sin(angle),(float)Cos(angle));
        float U(float a,float b)=>a+(float)rng.NextDouble()*(b-a);
        static byte Byte(float c)=>(byte)Min(255,Max(0,(int)c));
        void Put(int x,int y,int tone,float light,byte a=255)
        {
            if(x<5||x>=Tile-5||y<5||y>=Tile-5)return;
            int i=((x+ox)+(y+oy)*Size)*4;
            pixels[i]=Byte(((tone>>16)&255)*light);
            pixels[i+1]=Byte(((tone>>8)&255)*light);
            pixels[i+2]=Byte((tone&255)*light);
            pixels[i+3]=a;
        }
        // Strokes vary continuously in radius. Unlike a texture strip these
        // tapered twigs can have a continuous silvery edge on the wet side.
        void Stroke(P a,P b,float first,float last,int tone,float lit=1)
        {
            P delta=b-a;
            float max=Max(first,last)+1;
            int x0=(int)(Min(a.x,b.x)-max),x1=(int)(Max(a.x,b.x)+max);
            int y0=(int)(Min(a.y,b.y)-max),y1=(int)(Max(a.y,b.y)+max);
            float inv=1/Max(.0001f,delta.Dot(delta));
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                P offset=new P(x,y)-a;
                float t=Max(0,Min(1,delta.Dot(offset)*inv));
                float w=first+(last-first)*t;
                var d=offset-delta*t;
                float r2=d.Dot(d);
                if(r2>w*w)continue;
                Put(x,y,tone,lit*(.79f+.17f*t+.32f*Max(0,d.x/w)));
            }
        }
        void Blade(P p,float angle,float len,float aspect,int tone,bool maple)
        {
            var d=D(angle);
            float s=U(.76f,1.18f),curve=U(-.15f,.15f),phase=U(0,2);
            int radius=(int)(len*Max(.68f,aspect+.16f)+2);
            var mid=p+d*(.48f*len);
            for(int y=(int)mid.y-radius;y<=mid.y+radius;y++)
            for(int x=(int)mid.x-radius;x<=mid.x+radius;x++){
                var q=new P(x,y)-p;
                float h=d.Dot(q)/len;
                if(h<=0||h>=1)continue;
                float v=d.Perp.Dot(q)/len-curve*h*(1-h);
                float half=(float)Pow(Sin(PI*h),.66f)*aspect;
                if(maple){
                    double theta=Atan2(v,(h-.39f)*1.08f);
                    half*=.78f+.205f*(float)Cos(7*theta)+.038f*(float)Cos(14*theta);
                }else half*=1.075f-.17f*h;
                half*=.973f+.039f*(float)Sin(h*61+phase);
                float z=Abs(v)/Max(.001f,half);
                if(z>1)continue;
                float gloss=(float)(.036*Sin(h*21)*Sin(37*v)+.06*Cos(h*43.5+v*4));
                float vein=(float)Abs(Sin(PI*(h-.68f*Abs(v))*6.7));
                float value=.81f+.21f*h+gloss+(z<.044f?.44f:0)+(vein<.143f?.18f:0)
                    +(v<0?.104f:-.05f)+.08f*(1-z)+U(-.074f,.074f)+(z>.89f?.083f:0);
                Put(x,y,tone,s*value);
            }
        }
        void Fir(P foot,float angle,float length,float radius)
        {
            var d=D(angle);
            float k=U(-.14f,.14f);
            P Prev(float t)=>foot+(d+D(angle+k*t))*length*(t*.5f);
            for(int i=0;i<4;i++){
                Stroke(Prev(i*.25f),Prev(i*.25f+.25f),radius*(1-i*.2f),radius*(.8f-i*.2f),0x705b40);
            }
            int n=Max(5,(int)(length*.7f));
            for(int i=0;i<n;i++){
                float t=(i+U(0,.78f))/n;
                for(int side=-1;side<=1;side+=2){
                    float tilt=angle+k*t+side*U(.62f,1.45f)*(1-.48f*t);
                    float m=U(5,15)*(1-.48f*t);
                    int color=rng.Next(6)==0?0x809657:0x51714a;
                    var a=Prev(t);Stroke(a,a+D(tilt)*m,U(.85f,1.6f),.5f,color,U(.74f,1.31f));
                }
            }
        }
        void Hemlock()
        {
            P Begin(float t)=>new P(249+18*(float)Sin(t*7.5),7+t*459);
            for(int j=0;j<18;j++)
                Stroke(Begin(j/18f),Begin((j+1)/18f),5.2f-j*.254f,4.946f-j*.254f,0x6c5435);
            for(int i=0;i<16;i++)for(int side=-1;side<=1;side+=2){
                float t=.078f+(i+U(-.37f,.28f))*.055f;
                float len=(float)Pow(1-t,.62f)*U(153,232)+14;
                float a=side*(U(.78f,1.42f)-.31f*t);
                var root=Begin(t);
                P Elbow(float u)=>root+(D(a)+D(a-.37f*side*u))*(u*.5f*len);
                for(int j=0;j<6;j++)Stroke(Elbow(j/6f),Elbow((j+1)/6f),2.37f-j*.31f,2.06f-j*.31f,0x6c5839);
                int n=Max(3,(int)(len/11));
                for(int j=0;j<n;j++){
                    float u=(j+U(.16f,.87f))/n;
                    Fir(Elbow(u),a+side*(j%2==0?.43f:-.97f)-.22f*side*u,
                        Min(56,len*.47f)*U(.63f,1.35f)*(1-.37f*u),1.03f);
                }
                Fir(Elbow(.75f),a-.26f*side,Min(35,len*.42f),1.23f);
            }
            Fir(Begin(.914f),.03f,64,1.17f);
        }
        void Broadleaf(int type)
        {
            int[] tint=type==1?new[]{0x617144,0x7d7a43,0x5a6935,0x83914c,0x938746}:
                type==2?new[]{0x967342,0xa16635,0xa98e47,0x8e893c,0x615d32,0x914d2e}:
                new[]{0x7c5d35,0x995534,0xb58d57,0x777139};
            bool sparse=type==3;
            float sweep=U(-26,26);
            P Trunk(float u)=>new P(244+14*(float)Sin(u*8.15)+u*sweep,7+432*u);
            int wood=sparse?0x654332:0x584c37;
            for(int j=0;j<17;j++)Stroke(Trunk(j/17f),Trunk((j+1)/17f),5.37f-j*.26f,5.11f-j*.26f,wood);
            int n=sparse?20:23;
            for(int j=0;j<n;j++){
                int sign=j%2==0?-1:1;
                float t=.107f+.84f*(j+U(-.3f,.31f))/n;
                float length=(float)Pow(1-t,.48f)*U(116,203)+12;
                float angle=sign*U(.77f,1.46f);
                float curve=U(.1f,.54f);
                P Limb(float u)=>Trunk(t)+(D(angle)+D(angle-sign*curve*u))*(length*.5f*u);
                for(int a=0;a<5;a++)Stroke(Limb(a/5f),Limb((a+1)/5f),2.47f-.35f*a,2.12f-.35f*a,wood);
                int segments=Max(3,(int)(length/23));
                for(int k=0;k<segments;k++){
                    float u=(k+U(.34f,.73f))/segments;
                    var foot=Limb(u);
                    float theta=angle+sign*(k%2==0?.39f:-.91f)-curve*sign*u;
                    float size=U(18,51)*(1-.48f*u);
                    var cap=foot+D(theta)*size;
                    Stroke(foot,cap,1.29f,.56f,wood);
                    for(int b=0;b<3;b++){
                        float l=(b+.86f)/3;
                        var node=foot+D(theta)*(l*size);
                        var a=theta+(b%2==0?-1:1)*U(.58f,1.26f);
                        var petiole=node+D(a)*U(4,10);
                        Stroke(node,petiole,.79f,.45f,wood);
                        if(!sparse||rng.Next(13)==0){
                            Blade(petiole,a,U(19,38),type==2?U(.31f,.55f):U(.24f,.38f),tint[rng.Next(tint.Length)],type==2);
                        }else if(rng.Next(6)==0){
                            var tip=petiole+D(U(2.76f,3.51f))*U(7,18);
                            Stroke(petiole,tip,.87f,1.64f,0x9f7543);
                        }
                    }
                }
            }
        }
        internal byte[] Raster()
        {
            for(int i=0;i<4;i++){
                ox=i%2*Tile;oy=i/2*Tile;
                if(i==0)Hemlock();else Broadleaf(i);
            }
            // Give bilinear edge samples the pigment of the closest leaf.
            for(int j=0;j<2;j++){
                var source=(byte[])pixels.Clone();
                for(int y=1;y<Size-1;y++)for(int x=1;x<Size-1;x++){
                    int i=(x+y*Size)*4;if(source[i]!=0)continue;
                    for(int k=0;k<4;k++){
                        int q=i+(k==0?4:k==1?-4:k==2?Size*4:-Size*4);
                        if(source[q]==0)continue;
                        pixels[i]=source[q];pixels[i+1]=source[q+1];pixels[i+2]=source[q+2];break;
                    }
                }
            }
            return pixels;
        }
    }
}