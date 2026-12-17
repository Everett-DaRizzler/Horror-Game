using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // Local +Y is the ground normal. Long axes run along +Z so the field can
    // test the footprint of sticks against the ground on both sides of a bend.
    internal sealed class LitterBotany
    {
        readonly List<Vector3> p=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> triangles=new List<int>();
        readonly System.Random rng;
        float R(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        LitterBotany(int seed){rng=new System.Random(seed);}
        int V(Vector3 pos,int tile,float u,float v)
        {
            int i=p.Count;
            p.Add(pos);
            const float border=5f/LitterAtlas.Resolution;
            uv.Add(new Vector2(((tile&3)+Lerp(border,1-border,u))*.25f,((tile>>2)+Lerp(border,1-border,v))*.25f));
            return i;
        }
        void T(int i,int j,int k){triangles.Add(i);triangles.Add(j);triangles.Add(k);}
        void Q(int a,int b,int c,int d){T(a,b,c);T(a,c,d);}

        void Stem(Vector3 a,Vector3 b,float width,float tip,int tile,int sides=5,bool cut=false)
        {
            var d=(b-a).normalized;
            var horizontal=Vector3.Cross(d,Abs(d.y)>.93f?Vector3.right:Vector3.up).normalized;
            var vertical=Vector3.Cross(d,horizontal);
            int first=p.Count;
            for(int i=0;i<=sides;i++){
                float t=(float)i/sides;
                var outwards=horizontal*Cos(2*PI*t)+vertical*Sin(2*PI*t);
                int k=V(a+width*outwards,tile,t,.015f);
                V(b+tip*outwards,tile,t,.985f);
                if(i!=0)Q(k-2,k,k+1,k-1);
            }
            int last=first+1;
            if(!cut)return;
            foreach(int end in new[]{0,1})
            {
                var centre=end==0?a:b;
                int core=V(centre,8,.5f,.5f);
                for(int i=0;i<=sides;i++){
                    float q=i*2*PI/sides;
                    int n=V(p[first+2*i+end],8,.5f+.48f*Cos(q),.5f+.48f*Sin(q));
                    if(i>0){if(end==1)T(core,n-1,n);else T(core,n,n-1);}
                }
            }
        }

        void Maple(int tile)
        {
            // Five palmately branching lobes, paired side teeth and a creased blade.
            float radius=new[]{.103f,.086f,.094f,.078f}[tile];
            float tilt=R(-.071f,.083f);
            float[] tips={.54f,.85f,1,.82f,.55f};
            float[] teeth={.435f,.68f,.622f,.825f,.754f,.934f,1.12f,.878f,.773f,.80f,.614f,.66f,.435f};
            int baseVertex=V(new Vector3(0,.001f,0),tile,.5f,.5f);
            int last=0;
            for(int i=0;i<=60;i++)
            {
                int lobe=Min(i/12,4),tooth=i-12*lobe;
                float angle=(i-30)*5.5f*Deg2Rad;
                float r=teeth[tooth]*tips[lobe]*R(.951f,1.04f);
                if(tile==3&&i>=16&&i<=19)r*=.59f;
                float x=Sin(angle)*r,z=Cos(angle)*r;
                float crinkle=Abs(Sin((tooth-6)*.31f));
                float rim=.0019f+crinkle*.0031f+.0031f*Sin(i*.5f+tile);
                if(tile==1&&i>43)rim+=.017f*Pow(Sin((i-43)*PI/17),2);
                int a=V(new Vector3(x*radius*.52f,.001f+crinkle*.0024f,z*radius*.52f),tile,.5f+.212f*x,.5f+.212f*z);
                int b=V(new Vector3((x+z*tilt)*radius,Max(0,rim),z*radius),tile,.5f+.408f*x,.5f+.408f*z);
                if(i>0){T(baseVertex,last,a);Q(last,last+1,b,a);}
                last=a;
            }
            var joint=new Vector3(.004f,.003f,-radius*.38f);
            Stem(new Vector3(0,.002f,0),joint,.0017f,.0011f,8,4);
            Stem(joint,new Vector3(.009f,.0014f,-radius*.79f),.0011f,.0007f,9,4);
        }

        void Alder(int tile)
        {
            float length=R(.083f,.131f),half=R(.025f,.04f);
            int old=0;
            for(int j=0;j<=22;j++){
                float t=j/22f;
                float radius=(.017f+Pow(Max(0,Sin(t*PI)),.768f))*(1.16f-.36f*t);
                if(j%2!=0)radius*=.918f;
                float axis=.006f*Sin(t*PI*1.21f+tile),z=length*(t-.5f);
                int a=p.Count;
                for(int k=-1;k<=1;k++){
                    float y=.0009f+.0016f*Sin(PI*t)+Abs(k)*(.0018f+.0014f*Sin(12*t+k+tile));
                    if(k==-1&&tile==7)y+=.01f*t*t;
                    V(new Vector3(axis+k*half*radius*R(.96f,1.04f),y,z),tile,.5f+k*.43f*radius,t);
                }
                if(j>0){Q(old,a,a+1,old+1);Q(old+1,a+1,a+2,old+2);}
                old=a;
            }
            var root=p[1];
            Stem(root,root+new Vector3(-.004f,.0007f,-.027f),.0012f,.0006f,8,4);
        }

        void Stick(int type)
        {
            float len=type==10?.835f:type==9?.373f:.255f;
            float width=type==10?.019f:type==9?.009f:.0051f;
            int count=type==10?8:5;
            var v=new Vector3(0,width,-len*.5f);
            float a=width;
            for(int i=1;i<=count;i++)
            {
                float f=i/(float)count;
                float b=width*Lerp(1,.21f,f);
                var n=new Vector3(R(-.038f,.034f)*len,Max(b,b*1.1f+.006f*Sin(6.5f*f)),(f-.5f)*len);
                Stem(v,n,a,b,9,6,i==1||i==count);
                if(i>1&&i<count&&i%2==type%2){
                    float side=rng.Next(2)==0?-1:1;
                    var split=n+new Vector3(side*len*R(.08f,.17f),R(.002f,.059f)*len,len*R(.03f,.17f));
                    var point=split+new Vector3(side*len*.062f,R(.018f,.09f)*len,len*R(.05f,.197f));
                    Stem(n,split,b*.62f,b*.28f,10);
                    Stem(split,point,b*.28f,.00062f,10,4);
                    Stem(split,split+Vector3.forward*len*.087f,b*.17f,.00035f,10,4);
                }
                if(type==10&&i<5){
                    var tip=n+Vector3.up*(b*1.45f)+Vector3.back*.036f;
                    Stem(n,tip,b*.42f,b*.21f,i==2?8:9,5,true);
                }
                a=b;v=n;
            }
        }

        void Needles()
        {
            Vector3 root=new Vector3(0,.002f,-.121f);
            for(int k=-1;k<=1;k++){
                var end=new Vector3(.078f*k,.006f+.004f*Abs(k),.127f-Abs(k)*.049f);
                var start=root+(k==0?Vector3.zero:Vector3.forward*.065f);
                Stem(start,end,.0024f,.0007f,10,4);
                int n=k==0?36:18;
                for(int i=0;i<n;i++){
                    float f=i/(float)n;
                    var pos=Vector3.Lerp(start,end,f);
                    float sign=(i%2==0?1:-1);
                    var tip=pos+new Vector3(sign*R(.012f,.032f),R(-.002f,.009f),R(.005f,.03f));
                    var edge=new Vector3(0,.0003f,R(.0006f,.0015f));
                    int a=V(pos-edge,11,.22f,.01f);
                    V(pos+edge,11,.48f,.01f);V(tip,11,.5f,.95f);
                    if(sign>0)T(a,a+1,a+2);else T(a,a+2,a+1);
                }
            }
        }

        void Cone(Vector3 pos,float length,float radius,int rings)
        {
            // Overlapping scales open away from the damp core.
            var root=pos-Vector3.forward*length*.5f;
            Stem(root,root+Vector3.forward*length,radius*.48f,radius*.28f,13,6,true);
            for(int j=0;j<rings;j++){
                float t=(j+.5f)/rings;
                float r=radius*(.21f+.82f*Pow(Sin(t*PI),.63f))*(1.13f-.28f*t);
                for(int k=0;k<6;k++){
                    float angle=k*PI/3+j*.56f;
                    var outwards=new Vector3(Sin(angle),Cos(angle),0);
                    var side=Vector3.Cross(Vector3.forward,outwards);
                    var start=root+Vector3.forward*(t*length)+outwards*r*.35f;
                    var edge=start+Vector3.forward*length*R(.107f,.174f)+outwards*r*.578f;
                    int a=V(start-side*r*.14f,12,.21f,.016f);
                    V(edge-side*r*.46f,12,.018f,.897f);
                    V(edge+outwards*.103f*r+Vector3.forward*.0028f,12,.49f,.99f);
                    V(edge+side*r*.46f,12,.977f,.886f);
                    V(start+side*r*.14f,12,.79f,.01f);
                    T(a,a+1,a+2);T(a,a+2,a+4);T(a+4,a+2,a+3);
                }
            }
        }
        void Stone(Vector3 pos,Vector3 size,int tile)
        {
            int old=0;
            for(int j=0;j<4;j++){
                const int faces=8;
                float r=j==0?.47f:j==1?1:j==2?.81f:.29f;
                float h=j==0?-.45f:j==1?.05f:j==2?.64f:.92f;
                int first=p.Count;
                for(int i=0;i<faces;i++){
                    float angle=(i+.19f*j)*2*PI/faces;
                    float x=Sin(angle)*r*R(.83f,1.21f),z=Cos(angle)*r*R(.85f,1.14f);
                    V(pos+new Vector3(x*size.x,(h+R(-.129f,.1f))*size.y,z*size.z),tile,.5f+x*.396f,.5f+z*.396f);
                }
                if(j>0)for(int i=0;i<faces;i++){
                    int k=(i+1)%faces;
                    Q(old+i,old+k,first+k,first+i);
                }
                old=first;
            }
            for(int i=1;i<=6;i++)T(old,old+i,old+i+1);
        }
        void Bark()
        {
            int prev=0;
            for(int j=0;j<=9;j++){
                float t=j/9f;float z=t*.259f-.129f;
                int k=p.Count;
                for(int i=-2;i<=2;i++){
                    float side=i*.5f;
                    float x=.008f*Sin(j*.78f)+side*R(.017f,.034f);
                    V(new Vector3(x,.0016f+.012f*side*side+.003f*Sin(j*3.44f),z+R(-.009f,.009f)),9,i*.22f+.5f,t);
                }
                if(j!=0)for(int i=0;i<4;i++)Q(prev+i,k+i,k+i+1,prev+i+1);
                prev=k;
            }
        }

        Mesh Finish(string label)
        {
            var mesh=new Mesh{name="Windfall • "+label};
            mesh.SetVertices(p);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            Kit.Save(mesh);return mesh;
        }

        public static Mesh[] Build()
        {
            string[] names={"copper bigleaf","red bigleaf","ochre bigleaf","tattered maple",
                "ochre alder","rust alder","umber alder","wintergreen alder","hazel wand","alder fork",
                "snapped cedar limb","cedar bark","silver fir spray","spruce cone","alder catkins",
                "wash gravel","flattened shale"};
            var meshes=new Mesh[names.Length];
            for(int i=0;i<meshes.Length;i++){
                var b=new LitterBotany(35821+401*i);
                if(i<=3)b.Maple(i);
                else if(i<=7)b.Alder(i);
                else if(i<=10)b.Stick(i);
                else if(i==11)b.Bark();
                else if(i==12)b.Needles();
                else if(i==13)b.Cone(new Vector3(0,.021f,0),.096f,.023f,9);
                else if(i==14){
                    b.Stem(new Vector3(0,.004f,-.041f),new Vector3(.008f,.011f,.023f),.002f,.0014f,10);
                    b.Cone(new Vector3(.008f,.011f,.026f),.029f,.011f,5);
                    b.Cone(new Vector3(-.008f,.009f,-.007f),.027f,.010f,5);
                }
                else if(i==15){
                    b.Stone(new Vector3(.012f,0,.01f),new Vector3(.024f,.015f,.019f),14);
                    b.Stone(new Vector3(-.026f,0,.024f),new Vector3(.015f,.013f,.012f),15);
                    b.Stone(new Vector3(.009f,0,-.04f),new Vector3(.012f,.011f,.008f),14);
                }
                else b.Stone(Vector3.zero,new Vector3(.061f,.023f,.045f),15);
                meshes[i]=b.Finish(names[i]);
            }
            return meshes;
        }
    }
}
