using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class CraftBuilder
    {
        // Chunked rounds and half rounds. Build a bark shell, a separate rim,
        // and map each irregular end radially so the grain stays intact.
        static void Billet(Vector3 end,float r,float length,int id)
        {
            Push(end,V(R(-2f,2f),R(-2f,2f),R(-177,177)));
            int count=12;
            var hull=new Vector3[count]; var core=new Vector3[count];
            var finish=id%3==0?woody:bark;
            float flatten=id%4==1?R(.33f,.62f):.98f;
            for(int j=0;j<count;j++){
                float a=j*PI*2/count;
                hull[j]=V(Cos(a),Min(flatten,Sin(a)),0)*r*R(.935f,1.05f);
                core[j]=hull[j]*R(.86f,.94f)-Z*.002f;
            }
            Vector3 back=Z*length;
            for(int j=0;j<count;j++){
                int next=(j+1)%count;
                Vector3 p=hull[j],q=hull[next];
                Panel(p,q,q+back,p+back,flatten<.8f&&j>1&&j<5?cedar:finish,j*.068f,.04f,.068f,.83f);
                Quad(q,p,core[j],core[next],finish);
            }
            // Use a UV-mapped end polygon for the rings. A recessed dark split
            // is cut into some ends where the round dried unevenly.
            var points=new System.Collections.Generic.List<Vector3>(24);
            var uv=new System.Collections.Generic.List<Vector2>(24);
            var triangles=new System.Collections.Generic.List<int>(30);
            for(int j=0;j<count;j++){
                var p=core[j]; points.Add(local.MultiplyPoint3x4(p));
                uv.Add(new Vector2(.5f+.49f*p.x/r,.5f+.49f*p.y/r));
                if(j>1){triangles.Add(0);triangles.Add(j);triangles.Add(j-1);}
            }
            Cap(points,uv,triangles);
            if(id%4!=0){
                var a=core[id%count]-.002f*Z;
                var b=a*R(.21f,.62f)-.004f*Z;
                Tri(a,b,a+V(.004f,.003f,0),stain);
            }
            Pop();
        }

        static System.Collections.Generic.List<Vector3> caps;
        static System.Collections.Generic.List<Vector2> capUV;
        static System.Collections.Generic.List<int> capTris;
        static void Cap(System.Collections.Generic.List<Vector3> points,System.Collections.Generic.List<Vector2> uv,System.Collections.Generic.List<int> tri)
        {
            int first=caps.Count;
            caps.AddRange(points); capUV.AddRange(uv);
            foreach(int v in tri)capTris.Add(first+v);
        }
        static void BeginCaps()
        {
            caps=new System.Collections.Generic.List<Vector3>();
            capUV=new System.Collections.Generic.List<Vector2>();
            capTris=new System.Collections.Generic.List<int>();
        }
        static void EndCaps()
        {
            var mesh=new Mesh{name="06 • Kindling and sawn grain"};
            mesh.SetVertices(caps);mesh.SetUVs(0,capUV);mesh.SetTriangles(capTris,0);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();Save(mesh);
            var ob=new GameObject(mesh.name);ob.transform.SetParent(Kit.parent,false);
            ob.AddComponent<MeshFilter>().sharedMesh=mesh;
            ob.AddComponent<MeshRenderer>().sharedMaterial=cut;
            caps=null;capUV=null;capTris=null;
        }
        static void WoodRack()
        {
            Push(V(-4.115f,0,-3.643f));
            Solid("06 • Stacked fuel",V(0,.574f,-.428f),V(3.09f,1.581f,.784f));
            Part("06 • Wood shed / trestles and split rails");
            for(int k=-1;k<=1;k++){
                float x=1.54f*k;
                B(x,.475f,-.724f,.098f,2.14f,.102f,drift);
                B(x,.473f,-.092f,.086f,2.21f,.086f,stain);
                B(x,-.374f,-.726f,.163f,.4f,.169f,concrete);
                B(x,-.193f,-.724f,.125f,.174f,.116f,iron);
                B(x,-.043f,-.422f,.103f,.129f,.786f,stain);
                Beam(V(x,1.745f,-.021f),V(x,1.479f,-.939f),.123f,.087f,cedar);
                Beam(V(x,1.04f,-.722f),V(x,1.66f,-.146f),.087f,.073f,drift);
                for(int j=0;j<4;j++)
                    B(x,.255f+j*.314f,-.383f,.04f,.063f,.678f,drift);
            }
            B(0,1.45f,-.775f,3.373f,.133f,.087f,drift);
            B(0,1.675f,-.067f,3.379f,.125f,.095f,drift);
            for(int i=0;i<5;i++)B(0,.015f,-.155f-i*.139f,3.111f,.038f,.129f,cedar);
            foreach(int s in signs){
                Beam(V(s*1.541f,1.045f,-.767f),V(s*1.191f,1.448f,-.767f),.081f,.065f,cedar);
                B(s*.75f,-.039f,-.664f,1.417f,.147f,.063f,stain);
            }
            // Only the fixed shelter carries collision. Avoid a triangle collider per log.
            Flush(true);
            Part("06 • Wood shed / folded roofing and fasteners");
            var tin=M("484D49","roof",.78f);
            Push(V(0,1.68f,-.516f),V(-16.2f,0,0));
            for(int panel=-1;panel<=1;panel++){
                float x=panel*1.151f;
                B(x,0,0,1.153f,.025f,1.076f,tin);
                for(int k=0;k<11;k++){
                    float u=x-.523f+.1046f*k;
                    B(u,.0165f,0,.031f,.025f,1.074f,iron);
                    if(k%3==0) foreach(int s in signs)Nut(V(u,.028f,.375f*s),Y,.012f,zinc);
                }
                B(x,-.024f,-.534f,1.151f,.054f,.017f,iron);
                for(int j=0;j<7;j++){
                    float u=x+R(-.56f,.54f);
                    Tri(V(u,.014f,-.507f),V(u+R(.01f,.04f),.014f,-.539f),V(u+.007f,.014f,R(-.43f,.09f)),rust);
                }
            }
            Pop();
            for(int i=-1;i<=1;i++)foreach(float y in new[]{-.123f,.039f,1.077f,1.446f})
                Nut(V(1.54f*i,y,y>1.41f?-.819f:-.778f),-Z,.017f,R(0,1)>.47f?rust:zinc);
            Part("06 • Wood shed / seasoned rounds");
            BeginCaps();
            int index=0;
            foreach(int s in signs)for(int row=0;row<7;row++){
                float y=.142f+.181f*row;
                int n=row%2==0?7:6;
                for(int k=0;k<n;k++){
                    float x=s*.77f+(k-.5f*(n-1))*.204f;
                    if((s>0 && row>4 && k>=n-row+5)||(row==6 && s<0 && k==1))continue;
                    float nose=R(-.852f,-.702f);
                    Billet(V(x+R(-.007f,.007f),y+R(-.008f,.008f),nose),R(.093f,.108f),-nose-.094f,index++);
                }
            }
            EndCaps();
            Pop();
        }
        static void Cabin()
        {
            WoodRack();
            Part("06 • Lookout / weatherboard and edge trims");
            var rough=M("5C5042","wood",.71f);
            foreach(int s in signs){
                Push(s==1?V(-3.575f,0,2.229f):V(-6.108f,0,-.672f),V(0,s==1?180:90,0));
                float width=s==1?5.04f:5.78f;
                for(int i=0;i<17;i++){
                    float height=.077f+.153f*i;
                    if (s == 1 && i >= 5 && i <= 14)
                    {
                        // Board courses stop at the two jambs of the valley-facing sash.
                        Box(V(1.879f,height,-.018f),V(1.282f,.164f,.028f),i%4==0?drift:rough,V(6,0,0));
                        Box(V(-2.176f,height,-.018f),V(.688f,.164f,.028f),i%4==0?drift:rough,V(6,0,0));
                        continue;
                    }
                    Box(V(0,height,-.018f),V(width,.164f,.028f),i%4==0?drift:rough,V(6,0,0));
                    for(int j=0;j<4;j++){
                        float x=R(-.47f,.47f)*width;
                        Tri(V(x,height,-.037f),V(x+.031f,height+.004f,-.037f),V(x+R(.053f,.22f),height+.005f,-.037f),stain);
                    }
                }
                foreach(int side in signs){
                    float x=(width*.5f-.048f)*side;
                    B(x,1.27f,-.056f,.132f,2.687f,.079f,stain);
                    Face(x*.91f,1.826f,-.049f,.41f,1.38f,runoff);
                }
                B(0,.004f,-.052f,width,.136f,.069f,stain);
                Face(.017f,.246f,-.045f,width-.21f,.36f,runoff,0,3.27f);
                if(s==-1){
                    // Rear elevation. A shuttered sash below the stovepipe.
                    Push(V(-.306f,1.517f,-.066f));
                    B(0,0,0,1.609f,1.169f,.074f,trim);
                    for(int j=0;j<12;j++)
                        B((j-5.5f)*.126f,0,-.057f,.123f,1.082f,.057f,j%3==0?drift:cedar);
                    foreach(int dir in signs){
                        float x=dir*.381f;
                        Beam(V(x-.294f*dir,-.347f,-.098f),V(x+.294f*dir,.347f,-.098f),.097f,.039f,stain);
                        foreach(float y in new[]{-.387f,.387f}){
                            B(x,y,-.107f,.742f,.108f,.051f,drift);
                            B(.648f*dir,y,-.142f,.294f,.043f,.014f,iron);
                            Nut(V(.549f*dir,y,-.152f),-Z,.013f,rust);
                        }
                    }
                    B(0,0,-.132f,.257f,.048f,.025f,iron);
                    B(0,-.036f,-.161f,.047f,.052f,.034f,bronze);
                    B(0,-.631f,-.084f,1.771f,.1f,.264f,stain);
                    B(0,.619f,-.071f,1.779f,.059f,.194f,iron);
                    Pop();
                }
                Pop();
            }
            // Triangulate each corner into the ridge and strap the bargeboards.
            foreach(int s in signs){
                float x=-3.55f+2.43f*s;
                B(x,1.309f,-3.668f,.143f,2.68f,.117f,stain);
                Beam(V(x,1.89f,-3.698f),V(x-.831f*s,3.002f,-3.698f),.136f,.103f,drift);
                Beam(V(x,1.991f,-3.715f),V(x,2.738f,-4.112f),.103f,.118f,stain);
                foreach(float y in new[]{2.02f,2.445f})Nut(V(x,y,-3.752f),-Z,.018f,rust);
                Face(x-.15f*s,1.948f,-3.64f,.428f,1.277f,runoff);
                Beam(V(-3.55f,3.747f,-4.232f),V(-3.55f+s*3.307f,2.508f,-4.232f),.055f,.118f,iron);
            }
            Part("06 • Lookout / power drop, flue and rain leaders");
            Meter(V(-1.847f,1.343f,-3.641f),1.241f,-1.915f);
            Tube(.024f,iron,V(-1.929f,1.923f,-3.723f),V(-1.929f,2.151f,-3.729f),V(-2.09f,2.229f,-3.729f),V(-5.827f,2.229f,-3.729f),V(-6.186f,2.229f,-3.556f));
            for(int i=0;i<6;i++)B(-2.26f-i*.675f,2.232f,-3.69f,.036f,.081f,.123f,iron);
            foreach(int s in signs){
                float x=s==1?-.183f:-6.914f;
                float wall=s==1?-1.008f:-6.219f;
                Rod(V(x,2.387f,-4.201f),V(x,2.387f,2.891f),.076f,iron,14);
                for(int i=0;i<=10;i++)B(x,2.379f,-4.137f+i*.695f,.185f,.132f,.023f,zinc);
                Tube(.049f,iron,V(x,2.386f,-3.397f),V(x,2.25f,-3.397f),V(wall,2.027f,-3.397f),
                    V(wall,.218f,-3.397f),V(wall,-.038f,-3.814f),V(wall,-.094f,-4.103f));
                foreach(float y in new[]{.347f,1.84f})Bar(wall,y,y+.051f,-3.397f,.059f,zinc,12);
            }
            B(-4.92f,3.187f,.461f,.49f,.073f,.485f,iron);
            Bar(-4.92f,2.944f,4.278f,.461f,.112f,iron,20);
            foreach(float y in new[]{3.237f,3.891f,4.21f})Bar(-4.92f,y,y+.053f,.461f,.129f,zinc,20);
            for(int j=0;j<6;j++){
                float a=PI*j/3;
                Bar(-4.92f+.126f*Cos(a),4.247f,4.426f,.461f+.126f*Sin(a),.008f,iron,6);
            }
            Cone(V(-4.92f,4.411f,.461f),V(-4.92f,4.489f,.461f),.213f,.041f,iron,24);
            Part("06 • Lookout / landing and porch light");
            Push(V(-1.09f,0,-1.626f),V(0,-90,0));
            Sconce(V(-.77f,2.079f,0),174,2.37f);
            Plaque("LOOKOUT",V(.838f,1.592f,0),.405f,.143f,green,enamel,.052f);
            Plaque("06",V(.838f,1.417f,0),.162f,.134f,enamel,ink,.062f);
            Pop();
            for(int i=0;i<4;i++){
                float x=-1.025f+.989f*i;
                foreach(float h in new[]{.177f,.926f}){
                    B(x,h,1.826f,.099f,.096f,.019f,iron);
                    Nut(V(x,h,1.814f),-Z,.022f,rust);
                }
                Lichen(V(x+.189f,1.031f,1.947f),.206f,.054f,7);
                if(i%2==1)Foliage(V(x+.19f,1.033f,1.912f),.376f,.098f,9);
            }
            Foliage(V(.814f,.008f,1.706f),3.523f,.34f,80);
            Foliage(V(2.667f,.008f,-.764f),.241f,4.934f,43);
            Foliage(V(.04f,.008f,-2.539f),1.673f,1.369f,21);
            Part("06 • Lookout / split block, chips and galvanized pail");
            Push(V(-2.286f,-.398f,-5.092f),V(0,19,0));
            Solid("06 • Chopping block",V(0,.203f,0),V(.393f,.607f,.393f));
            Cone(V(0,-.266f,0),V(0,.502f,0),.302f,.208f,bark,15);
            Bar(0,.502f,.512f,0,.193f,cedar,16);
            for(int j=0;j<9;j++){
                float t=j*PI*2/9;
                var d=V(Cos(t),0,Sin(t));
                Cone(d*.326f-Y*.019f,d*.174f+Y*.468f,R(.037f,.092f),.033f,woody,6);
                Tri(Y*.513f+d*.049f,Y*.513f+d*.184f,Y*.514f+d*.181f+.01f*X,stain);
            }
            for(int i=0;i<26;i++){
                float a=R(0,PI*2),radius=R(.328f,.697f);
                var p=V(radius*Cos(a),.007f,radius*Sin(a));
                Tri(p,p+V(.093f,.006f,.043f),p+V(.021f,.004f,.051f),i%2==0?cedar:woody);
            }
            Pop();
            Push(V(-1.598f,-.379f,-4.368f),V(0,-24,0));
            Solid("06 • Filled pail",V(0,.115f,0),V(.233f,.429f,.233f));
            Pail();
            Pop();
            for(int j=0;j<7;j++)Bush(V(-5.544f+R(-.77f,.04f),-.432f,-4.367f+R(-.851f,.282f)),R(.29f,.811f));
            for(int j=0;j<4;j++) Bush(V(-6.497f,-.42f,-3.064f+j*1.39f),R(.589f,1.04f));
        }
    }
}
