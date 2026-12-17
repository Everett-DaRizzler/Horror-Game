using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Random = System.Random;
using Object = UnityEngine.Object;

namespace Alder
{
    public static partial class BanksBuilder
    {
        // Coordinates are local to each river reach. Curve is the arc of the
        // wet line; Probe resolves an arbitrary lateral sample on the true face.
        delegate Vector3 Probe(float x,float z,out Vector3 normal);
        sealed partial class Fringe
        {
            readonly Library lib;
            readonly Material bar,blade,seed,dying,willow;
            int stones,stems,rosettes,twigs,greenery,blades,triangles,verts,batches;

            public Fringe(Library source,Material pebbleLayer)
            {
                lib=source;bar=pebbleLayer;
                blade=M("526640","grass",.67f);
                seed=M("ad8155","dirt",.63f);
                dying=M("a26c35","grass",.633f);
                willow=M("5d4b39","bark",.73f);
            }
            public void Report()
            {
                Builder.Status("Wrack line • "+stones+" shingle stones, "+stems+" exposed root networks, "+
                    rosettes+" rush clumps, "+blades+" blades, "+greenery+" river ferns, "+twigs+
                    " lodged twigs. "+verts+" vertices, "+triangles+" triangles in "+batches+" local batches.");
            }
            void Place(Geo g,Cell cell,string label)
            {
                if(g.points.Count<3)return;
                var shape=g.Make(label);
                verts+=shape.mesh.vertexCount;
                for(int i=0;i<shape.mesh.subMeshCount;i++)triangles+=(int)(shape.mesh.GetIndexCount(i)/3);
                cell.Plant(shape,Vector3.zero,Quaternion.identity,Vector3.one,false,true);
                batches++;
            }

            // Close, rounded 3D gravel mixed into the sub-centimetre material.
            // Rim is buried. Avoid hidden back-faces and the cost of tens of
            // thousands of individual draw calls or unnecessary colliders.
            void Skipper(Geo g,Random rng,Vector3 p,Vector3 n,float r,float angle)
            {
                if(n.y<.31f||r<.012f)return;
                var q=Quaternion.FromToRotation(Vector3.up,n)*Quaternion.Euler(0,angle,0);
                float value=R(rng,.04f,.95f),t=R(rng,.26f,.71f);
                float moss=r>.13f?R(rng,0,.72f):.01f;
                int sectors=r>.149f?8:r>.08f?6:5;
                float width=R(rng,.48f,.94f),slip=R(rng,-.26f,.29f);
                int m=g.points.Count;
                for(int i=0;i<sectors;i++)
                {
                    float a=Tau*i/sectors;
                    float k=R(rng,.79f,1.10f);
                    float x=Cos(a)*k,z=Sin(a)*width*k;
                    var point=V(x,-.256f,z);
                    g.P(p+q*(r*point),new Vector2(x,z),value*.74f);
                    g.P(p+q*(r*V(.81f*x+slip*.42f,t*R(rng,.29f,.61f),z*.83f)),
                        new Vector2(x*.81f,z*.83f),value*(1-moss*.41f),moss*.41f);
                }
                int top=g.P(p+q*(r*V(slip,t,R(rng,-.13f,.13f))),Vector2.zero,value*(1-moss),moss);
                for(int i=0;i<sectors;i++)
                {
                    int first=m+i*2,next=m+((i+1)%sectors)*2;
                    g.Q(first,first+1,next+1,next,lib.stone);
                    g.T(first+1,top,next+1,lib.stone);
                }
                stones++;
            }

            // Twisted strap leaves, folded rush tips and an occasional brown
            // seed head. The short hem enters the soil, even on tilted slopes.
            void Rush(Geo g,Random rng,Vector3 p,Vector3 normal,float h,int count,bool full)
            {
                if(normal.y<.43f)return;
                rosettes++;
                var up=Vector3.Lerp(Vector3.up,normal,.33f).normalized;
                var wind=V(R(rng,.12f,.36f),0,R(rng,.016f,.15f));
                for(int i=0;i<count;i++)
                {
                    float a=2.39996f*i+R(rng,-.262f,.262f);
                    float size=h*R(rng,.51f,1.24f);
                    float width=h*R(rng,.017f,.039f);
                    float sprawl=R(rng,.21f,1.27f);
                    float drop=R(rng,.19f,.51f)*sprawl;
                    var front=Dir(a);
                    var side=Dir(a+.5f*PI)*width;
                    var root=p-up*(.07f+.06f*h)+front*(h*R(rng,.02f,.12f));
                    var mid=root+(front*(sprawl*.19f)+up*.594f+wind*.19f)*size;
                    var shoulder=root+(front*(sprawl*.62f)+up*(.879f-drop*.44f)+wind*.64f)*size;
                    var end=root+(front*sprawl+up*(1.03f-drop)+wind)*size;
                    var mat=i%7==0?dying:blade;
                    int a0=g.P(root-side*.56f,.26f,0),b=g.P(root+side*.56f,.41f,0);
                    int c=g.P(mid+side,.41f,.47f),d=g.P(mid-side,.26f,.47f);
                    g.Q(a0,b,c,d,mat);
                    var edge=(side*.57f+front*(width*.26f));
                    if(full)
                    {
                        int l=g.P(shoulder-edge,.26f,.74f),r=g.P(shoulder+edge,.41f,.74f);
                        g.Q(d,c,r,l,mat);d=l;c=r;
                    }
                    int tip=g.P(end,.335f,.96f);
                    g.T(d,c,tip,mat);blades++;
                }
                if(full&&rng.Next(3)==0)
                {
                    var a=p-.044f*up;
                    var b=p+(up*.75f+wind*.29f)*h;
                    var c=p+(up*1.13f+wind)*h;
                    Stem(g,blade,null,.005f,.003f,3,a,b,c);
                    Stem(g,seed,null,.011f,.004f,5,c,c+(c-b)*.27f);
                }
            }

            // A stolon of sword fern with a curved midrib and actual alternating
            // pinnae. Tidally flattened fronds point slightly downstream.
            void Sword(Geo g,Random rng,Vector3 p,Vector3 n,float size)
            {
                int count=rng.Next(4,8);
                for(int f=0;f<count;f++)
                {
                    var dir=Dir(f*Tau/count+R(rng,-.39f,.39f));
                    var rise=Vector3.Lerp(Vector3.up,n,.38f);
                    var side=Vector3.Cross(dir,rise).normalized;
                    float length=size*R(rng,.38f,.82f),arch=R(rng,.37f,.67f),end=R(rng,.12f,.52f);
                    Vector3 At(float t)=>p+length*(rise*(arch*Sin(t*PI*.973f)+t*end-.072f)+
                        dir*(.28f*t+.75f*t*t)+V(.16f*t*t,0,.03f*t));
                    int old=0;
                    for(int j=0;j<=10;j++)
                    {
                        float t=j*.10f;var pt=At(t);
                        float w=.008f*length*(1-t*.77f);
                        int first=g.P(pt-side*w,.42f,t),second=g.P(pt+side*w,.57f,t);
                        if(j>0)g.Q(old,old+1,second,first,blade);
                        old=first;
                        if(j==0||j==10)continue;
                        float reach=(.39f+.71f*Sin(PI*Pow(t,.63f)))*length*.147f;
                        var tangent=(At(t+.03f)-pt).normalized;
                        for(int k=-1;k<=1;k+=2)
                        {
                            var hinge=pt+tangent*(k*.007f*length);
                            var dest=hinge+(side*k+tangent*(.36f+.77f*t)-rise*.21f)*reach;
                            var fold=Vector3.Lerp(hinge,dest,.52f)+rise*(.085f*reach);
                            var half=tangent*(.018f*length);
                            int a=g.P(hinge,.48f,0),b=g.P(fold-half,.19f,.13f);
                            int c=g.P(dest,.52f,.37f),d=g.P(fold+half,.64f,.19f);
                            g.Q(a,b,c,d,blade);
                        }
                    }
                }
                greenery++;
            }

            // A torn root plate, branch tips and feeder roots actually follow
            // the slope, rather than floating tangentially across a washed gully.
            void FanRoots(Geo g,Random rng,Probe probe,Vector3 foot,int side,float radius,bool full)
            {
                Vector3 heel=foot-Vector3.up*(radius*.07f);
                int count=full?7:4;
                for(int j=0;j<count;j++)
                {
                    float t=j/(count-1f);
                    Vector3 run=V((t*2-1)*1.43f+R(rng,-.28f,.28f),0,-side*R(rng,.63f,1.41f))*radius;
                    Vector3 arc=V(R(rng,-.38f,.34f),0,side*R(rng,-.16f,.33f))*radius;
                    float girth=radius*R(rng,.032f,.093f);
                    Vector3 Step(float u,float y)
                    {
                        var q=heel+run*u+Sin(PI*u)*arc;
                        var p=probe(q.x,q.z,out var n);
                        return p+n*(y*radius);
                    }
                    var a=Step(.12f,.053f);var b=Step(.41f,R(rng,.066f,.16f));
                    var c=Step(.77f,.022f);var d=Step(1,-.085f);
                    if((b-a).sqrMagnitude>radius*radius*3 ||(c-d).sqrMagnitude>radius*radius*3 ||
                       (a-heel).sqrMagnitude>radius*radius ||(b-c).sqrMagnitude>radius*radius*3)continue;
                    Stem(g,willow,null,girth,.006f,full?6:4,heel,a,b,c,d);
                    var tip=c+V(R(rng,-.58f,.58f),0,-side*.23f)*radius;
                    tip=probe(tip.x,tip.z,out var up)-.046f*up;
                    if((tip-b).sqrMagnitude>radius*radius*1.94f)continue;
                    var mid=Vector3.Lerp(b,tip,.5f)+Vector3.up*.021f;
                    Stem(g,willow,null,girth*.43f,.004f,4,b,mid,tip);
                    if(full&&j%2==1)Stem(g,willow,null,.011f,.003f,3,c,c+run*.146f+arc*.167f,tip);
                }
                stems++;
            }
        }
    }
}
