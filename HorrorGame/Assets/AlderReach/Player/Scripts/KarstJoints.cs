using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {
        // Split the overhead bed along a continuous network of joints. Every
        // band samples the same sites, including sites in adjacent bands.
        // The cuts are made before shearing the rock along its natural dip.
        sealed class RoofJoints
        {
            const float Cross=3.18f, Along=4.27f;
            Vector2[] outline=new Vector2[32],clip=new Vector2[32];
            readonly Vector3[] edge=new Vector3[144],rim=new Vector3[144],roots=new Vector3[144];
            static float Grain(int x,int z,int channel)
            {
                unchecked{
                    uint p=(uint)x*1597334677u^(uint)z*3812015801u^(uint)channel*2798796415u;
                    p=(p^(p>>17))*0xed5ad4bbu;
                    p=(p^(p>>11))*0xac4c1b51u;
                    return ((p^(p>>15))&0x00ffffff)*(1f/16777216);
                }
            }
            static Vector2 Site(int col,int row)=>new Vector2(
                col+.09f+.82f*Grain(col,row,1),row+.09f+.82f*Grain(col,row,2));

            static Vector3 InRock(Vector2 p)=>V(
                Cross*(p.x+.41f*Sin(.567f*p.y)),0,Along*(p.y+.241f*p.x));

            // Convex clipping against neighbouring bisectors. Coordinates
            // remain relative to the nucleus until the last step.
            int Polygon(int col,int row,Vector2 centre)
            {
                outline[0]=new Vector2(-1.2f,-1.2f);
                outline[1]=new Vector2( 1.2f,-1.2f);
                outline[2]=new Vector2( 1.2f, 1.2f);
                outline[3]=new Vector2(-1.2f, 1.2f);
                int count=4;
                for(int j=-2;j<=2;j++)
                for(int i=-2;i<=2;i++){
                    if(i==0&&j==0)continue;
                    Vector2 d=Site(col+i,row+j)-centre;
                    float k=.5f*d.sqrMagnitude;
                    int n=0;
                    var a=outline[count-1];
                    float da=Vector2.Dot(a,d)-k;
                    for(int m=0;m<count;m++){
                        var b=outline[m];
                        float db=Vector2.Dot(b,d)-k;
                        if((da<0)!=(db<0))clip[n++]=a+(b-a)*(da/(da-db));
                        if(db<0)clip[n++]=b;
                        a=b;da=db;
                    }
                    if(n<3)return 0;
                    var swap=clip;clip=outline;outline=swap;
                    count=n;
                }
                return count;
            }

            public System.Collections.IEnumerable Place(Cut cut,float begin,float end)
            {
                int first=FloorToInt(begin/Along)-5,last=CeilToInt(end/Along)+5;
                for(int row=first;row<=last;row++){
                    for(int col=-14;col<=14;col++){
                        Vector2 site=Site(col,row);
                        Vector3 p=InRock(site);
                        if(p.z<begin||p.z>=end||p.z< -17||p.z>End-5)continue;
                        float offset=p.x-Centre(p.z);
                        if(Abs(offset)>Width(p.z)+1.48f)continue;
                        // Keep the actual 4m shaft, not just the sightline,
                        // clear of overhangs, cracks and mineral curtains.
                        if(Abs(p.z)<6.9f&&Abs(p.x)<6.4f)continue;
                        float pore=PerlinNoise(94+p.x*.162f,39+p.z*.162f);
                        if(pore>.75f||Grain(col,row,3)<.072f)continue;
                        int n=Polygon(col,row,site);
                        if(n>=3)Plate(cut,col,row,site,p,n,pore);
                    }
                    if(row>first+1&&row<last)yield return null;
                }
            }

            // Upper roots disappear into the collision shell. The underside
            // and the vertical joint have different charts at the broken lip.
            void Plate(Cut cut,int col,int row,Vector2 site,Vector3 p,int n,float pore)
            {
                var profile=new Section(p.z);
                float shape=Grain(col,row,4);
                float x=p.x-profile.x;
                float nearby=Abs(Repeat(p.z+85,Length)-85);
                bool conduit=p.z>End-52;
                float minimum=conduit?5.83f:nearby<5?5.12f:4.42f;
                float ledge=Grain(col,row,5);
                float width=1.032f-.19f*Max(0,(pore-.398f)*2.8f);
                float mass=.21f+1.28f*ledge+.432f*(1-pore);
                float bottom=profile.y+minimum;
                float rise=profile.Roof(x);
                p.y=Max(bottom,rise-mass);
                float run=.386f*Sin(.134f*p.z)+.47f*(shape-.5f);
                float pitch=.294f*Sin(.095f*p.z+.12f*p.x)+.417f*(Grain(col,row,6)-.5f);
                float phase=Grain(col,row,7)*13.75f;
                float rotation=Grain(col,row,8)*.91f+(.17f*Sin(.067f*p.z));
                float u=Cos(rotation)*.394f,v=Sin(rotation)*.394f;
                int k=0;
                for(int i=0;i<n;i++){
                    var a=outline[i];
                    var b=outline[(i+1)%n];
                    float length=(b-a).magnitude;
                    if(length<.024f)continue;
                    int splits=length>.69f?5:length>.316f?3:length>.16f?2:1;
                    for(int j=0;j<splits;j++){
                        float along=j/(float)splits;
                        var point=a+(b-a)*along;
                        // Short flaked-away bites break up long, straight cuts.
                        float grain=Grain(col,row,17+k);
                        float bite=(j==0?.18f:.27f)*grain*grain;
                        Vector3 flat=InRock(site+point*(width-bite));
                        float dx=flat.x-p.x,dz=flat.z-p.z;
                        float y=p.y+dx*run+dz*pitch;
                        float shear=.19f*Sin(phase+dx*2.36f+dz*.91f)+.126f*Sin(k*4.67f+phase);
                        float floor=Level(flat.z)+minimum;
                        float shelf=Max(floor,y+shear);
                        float retreat=.057f+.237f*Grain(col,row,k+333);
                        float splay=.326f+.55f*grain;
                        edge[k]=V(flat.x-dx*retreat,shelf,flat.z-dz*retreat);
                        rim[k]=V(flat.x,shelf+.106f+.491f*Grain(col,row,k+177),flat.z);
                        roots[k]=V(flat.x+dx*splay,Max(shelf+.88f,rise+3.62f-dx*.2f),flat.z+dz*splay);
                        k++;
                    }
                }
                if(k<3)return;
                var centre=p-Y*(.084f+.312f*Grain(col,row,9));
                int pivot=cut.Add(centre,phase,0);
                float strike=PerlinNoise(44+p.x*.079f,p.z*.094f);
                var facet=shape<.146f?Shale:strike>.682f?Ironstone:Bedrock;
                // Carry the underside texture and smoothed normal around the
                // crumbling margin. Only split the mapping in the joint itself.
                for(int i=0;i<k;i++){
                    var a=edge[i];
                    var inner=Vector3.Lerp(centre,a,.356f+.28f*Grain(col,row,i+81));
                    inner.y+=.245f*Sin(phase+1.77f*a.z+2.19f*a.x);
                    var q=inner-p;
                    int h=cut.Add(inner,phase+q.x*u+q.z*v,q.z*u-q.x*v);
                    q=a-p;
                    cut.Add(a,phase+q.x*u+q.z*v,q.z*u-q.x*v);
                    q=rim[i]-p;
                    float extend=1+.11f*(rim[i]-a).magnitude;
                    cut.Add(rim[i],phase+extend*(q.x*u+q.z*v),extend*(q.z*u-q.x*v));
                    int next=i+1==k?pivot+1:h+3;
                    cut.Tri(facet,pivot,h,next);
                    cut.Quad(facet,h,h+1,next+1,next);
                    cut.Quad(facet,h+1,h+2,next+2,next+1);
                }
                float travel=phase;
                for(int i=0;i<=k;i++){
                    int j=i%k;
                    var r=rim[j];var a=roots[j];
                    var shoulder=Vector3.Lerp(r,a,.091f+.128f*Grain(col,row,491+j));
                    float flake=.84f+.367f*Grain(col,row,570+j);
                    shoulder.x=p.x+(shoulder.x-p.x)*flake;
                    shoulder.z=p.z+(shoulder.z-p.z)*flake;
                    if(i>0)travel+=(r-rim[i-1]).magnitude*.417f;
                    int h=cut.Add(r,travel,0);
                    cut.Add(shoulder,travel,.419f*(r-shoulder).magnitude);
                    cut.Add(a,travel,.419f*(r-a).magnitude);
                    if(i==0)continue;
                    cut.Quad(shape>.385f?Bedrock:facet,h-3,h-2,h+1,h);
                    cut.Quad(Scour,h-2,h-1,h+2,h+1);
                }

                // Dripstone follows a single broken edge, rather than a
                // regular necklace of spikes hanging in mid-air.
                float damp=Grain(col,row,11);
                if(damp>.692f&&p.y-bottom>.62f&&!conduit){
                    int m=FloorToInt(Grain(col,row,13)*k);
                    var a=edge[m];
                    var b=edge[(m+1)%k];
                    int count=2+FloorToInt(Grain(col,row,12)*4);
                    for(int i=0;i<count;i++){
                        float t=(i+.13f+.713f*Grain(col,row,31+i))/count;
                        var foot=Vector3.Lerp(a,b,t);
                        float room=foot.y-Level(foot.z)-Max(3.65f,minimum-.47f);
                        if(room<.235f)continue;
                        float length=Min(room,.316f+(i==1?2.31f:1.29f)*Grain(col,row,i+39));
                        float r=.064f+.089f*length+.093f*Grain(col,row,51+i);
                        Dripstone(cut,foot,r,length,phase+i);
                    }
                }
            }
        }
    }
}
