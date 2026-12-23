using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // In model space a mature specimen reaches twenty metres. The two
    // trunk curves follow the original growth rings used to skin WoodStand.
    internal sealed class TimberShoots
    {
        readonly List<Vector3> positions = new List<Vector3>(3500);
        readonly List<Vector2> uv = new List<Vector2>(3500);
        readonly List<int> leaves = new List<int>(5800);
        readonly List<int> stems = new List<int>(600);
        readonly System.Random rng;
        readonly int species;
        static Vector3 Up => Vector3.up;
        static Vector3 Dir(float a) => new Vector3(Cos(a),0,Sin(a));
        float Range(float a,float b) => LerpUnclamped(a,b,(float)rng.NextDouble());

        TimberShoots(int kind,int seed)
        {
            species=kind;
            rng=new System.Random(110497+kind*337+seed*7867);
        }

        Vector3 Axis(float t)
        {
            if(species<5)
                return Up*(t*20)+Dir(species*2.3f)*((species==4?1.32f:.42f)*t*t)+Dir(9*t+species)*(.08f*t);
            int k=species-6;
            return Up*(t*20)+Dir(1.742f*k)*((k==4?2.169f:k==5?1.123f:.734f)*t*t)+Dir(t*8+k)*(.146f*t);
        }

        void Put(Vector3 p,float u,float v)
        {
            positions.Add(p);
            uv.Add(new Vector2(u,v));
        }

        static void Quad(List<int> dst,int a,int b,int c,int d)
        {
            dst.Add(a);dst.Add(b);dst.Add(c);
            dst.Add(a);dst.Add(c);dst.Add(d);
        }

        // A folded spray arches downward under the rain. V follows the
        // rachis and the outer rows roll toward the tip at different rates.
        void Spray(Vector3 start, Vector3 tip, Vector3 wing, int tile, bool fold)
        {
            // The creek and the old tree use an airy first tile.
            if(species>=12 && species<16 || species==18)tile=0;
            float u=.004f+.5f*(tile%2), v=.004f+.5f*(tile/2);
            var mid=(start+tip)*.5f-Up*((tip-start).magnitude*Range(.031f,.131f));
            var curl=Vector3.Cross((tip-start).normalized,wing)*Range(-.49f,.42f);
            int n=positions.Count;
            Put(start-wing,u,v);
            Put(start+wing,u+.492f,v);
            if(fold){
                Put(mid-wing-curl*.25f,u,v+.246f);Put(mid+wing+curl*.25f,u+.492f,v+.246f);
                Quad(leaves,n,n+1,n+3,n+2);n+=2;
            }
            Put(tip-wing-curl,u,v+.492f);Put(tip+wing+curl,u+.492f,v+.492f);
            Quad(leaves,n,n+1,n+3,n+2);
        }

        // Tapered wood below a spray makes the branch readable edge-on.
        // Carry the same metre-scale grain to the end of the twig.
        void Twig(Vector3 a,Vector3 b,float start,float tip,int sides=4)
        {
            var axis=(b-a).normalized;
            var side=Vector3.Cross(Abs(axis.y)>.94f?Vector3.forward:Up,axis).normalized;
            var across=Vector3.Cross(side,axis);
            float len=(b-a).magnitude;
            int root=positions.Count;
            for(int i=0;i<=sides;i++){
                float t=(float)i/sides;
                float u=t*Max(.04f,4.2f*start);
                var n=side*Cos(t*2*PI)+across*Sin(t*2*PI);
                Put(a+n*start,u,0);
                Put(b+n*tip,u,.68f*len);
                if(i!=0)Quad(stems,root+2*i-2,root+2*i-1,root+2*i+1,root+2*i);
            }
        }

        // Western hemlock limbs retain their broad shoulders on the way
        // out from the trunk. The fine terminals hang almost vertically.
        void Curtain(Vector3 foot,Vector3 run,float girth,float weight)
        {
            var side=Vector3.Cross(run,Up).normalized;
            float reach=run.magnitude;
            Vector3 Elbow(float t)=>foot+run*t
                +side*(Sin(t*9)*.035f*reach)+Up*(Sin(3.4f*t)*.092f-Sin(t*7)*.078f);
            int spans=9;
            for(int i=0;i<spans;i++){
                float t=i/(float)spans;
                var root=Elbow(t);
                var to=Elbow(t+1f/spans);
                Twig(root,to,girth*(1-.92f*t),girth*(1-.92f*(t+1f/spans)),9);
                if(t<.16f)continue;
                for(int j=0;j<2;j++){
                    var source=Vector3.Lerp(root,to,Range(.13f,.88f));
                    var e=run*Range(.071f,.145f)+side*((j==0?-1:1)*Range(.23f,.72f))
                         -Up*Range(.02f,.29f);
                    var end=source+e;
                    Twig(source,end,.018f,.005f,5);
                    var tangent=e.normalized;
                    var lateral=Vector3.Cross(tangent,Up).normalized;
                    for(int k=0;k<6;k++){
                        float u=(k+Range(.21f,.92f))/6f;
                        var rootlet=source+u*e;
                        float size=Range(.291f,.746f)*weight;
                        var tip=rootlet+(lateral*Range(-.34f,.32f)+tangent*Range(.15f,.61f)-Up)*size;
                        tip.y=Max(2.30f,tip.y);
                        var turn=(lateral+tangent*Range(-.73f,.62f)).normalized;
                        Spray(rootlet,tip,turn*(size*.183f),k%2,true);
                        if(k%3==0){
                            var toe=Vector3.Lerp(rootlet,tip,.55f);
                            Spray(toe,tip+lateral*.096f,tangent*(size*.114f),1,false);
                        }
                    }
                }
            }
        }

        void OldGrowth()
        {
            // Blend the old faceted knees into a continuous fluted buttress.
            // Keep well inside the trail diamond and the three hooked tips.
            const int sides=71;
            float[] y={-.31f,.02f,.21f,.54f,.82f,1.33f,2.08f,3.21f,4.78f};
            float[] radius={1.22f,1.19f,1.102f,.997f,.937f,.912f,.876f,.864f,.797f};
            for(int i=0;i<y.Length;i++){
                for(int j=0;j<=sides;j++){
                    float a=j*2*PI/sides;
                    float k=Sin(a*9.0f+y[i]*.51f)+.53f*Sin(a*15-y[i]*.24f)+.39f*Sin(a*21+y[i]*.84f);
                    float r=radius[i]+(.028f+.088f*Clamp01(1-y[i]/1.17f))*k;
                    if(Cos(a)<-.75f)r=Min(r,1.28f);
                    var p=Up*y[i]+Dir(a)*r;
                    Put(p,4f*j/sides,y[i]*.71f);
                    int n=positions.Count-1;
                    if(i!=0 && j!=0)Quad(stems,n-sides-2,n-1,n,n-sides-1);
                }
            }
            Curtain(new Vector3(-.61f,3.738f,-.16f),new Vector3(-3.48f,-.56f,-.84f),.107f,.92f);
            Curtain(new Vector3(.28f,3.432f,-.56f),new Vector3(2.37f,-.52f,-1.367f),.084f,.78f);
            Curtain(new Vector3(-.59f,4.057f,.22f),new Vector3(-3.04f,-.61f,1.08f),.081f,.72f);
        }

        // Individually folded palmate leaves on arching, opposite twigs.
        void VineLeaf(Vector3 bud,float angle,float scale,int tile)
        {
            float u=tile>1?.68f:.01f,v=tile%2==0?.01f:.31f;
            float w=tile>1?.3f:.27f;
            var forward=Dir(angle);
            var roll=Vector3.Cross(forward,Up)+Up*Range(-.48f,.33f);
            var blade=(forward+Up*Range(-.96f,.117f)).normalized*scale;
            for(int i=0;i<=3;i++){
                float t=i/3f;
                var mid=bud+blade*t+Up*(scale*.46f*t*(1-t));
                var span=roll*(scale*.48f);
                var edge=mid-Up*(scale*(i==0?.07f:.154f));
                float h=v+t*.29f;
                int n=positions.Count;
                Put(edge-span,u,h);
                Put(mid,u+w*.5f,h);
                Put(edge+span,u+w,h);
                if(i==0)continue;
                Quad(leaves,n-3,n-2,n+1,n);
                Quad(leaves,n-2,n-1,n+2,n+1);
            }
        }

        void VineMaple()
        {
            var line=new[]{new Vector3(.131f,-.41f,.22f),new Vector3(0,.474f,.164f),
                new Vector3(-.084f,1.018f,-.11f),new Vector3(.163f,1.611f,-.24f),
                new Vector3(.12f,1.99f,-.173f),new Vector3(.344f,2.427f,-.069f),
                new Vector3(.267f,2.72f,.046f)};
            for(int j=0;j<line.Length-1;j++){
                float t=j/(line.Length-1f);
                Twig(line[j],line[j+1],.053f-.046f*t,.047f-.046f*t,8);
                if(j==0)continue;
                for(int k=0;k<2;k++){
                    float yaw=Range(-.64f,.36f)+(k==0?PI:0);
                    float length=Range(.57f,1.47f)*(1.25f-.63f*t);
                    var start=Vector3.Lerp(line[j],line[j+1],Range(.02f,.54f));
                    var knee=start+Dir(yaw)*length*.42f+Up*Range(.11f,.43f);
                    var end=knee+Dir(yaw+Range(-.47f,.42f))*length*.58f+Up*Range(-.13f,.086f);
                    Twig(start,knee,.025f,.015f,5);
                    Twig(knee,end,.015f,.007f,5);
                    for(int i=0;i<4;i++){
                        var from=Vector3.Lerp(knee,end,.313f*i);
                        float a=yaw+(i%2==0?-1:1)*Range(.45f,1.28f);
                        var bud=from+Dir(a)*Range(.11f,.33f)+Up*Range(.031f,.18f);
                        Twig(from,bud,.007f,.003f);
                        for(int l=-1;l<2;l++){
                            int tone=rng.Next(10);
                            VineLeaf(bud,a+l*1.814f+Range(-.31f,.25f),Range(.157f,.289f),
                                tone<=4?0:tone<7?1:tone==7?2:3);
                        }
                    }
                }
            }
        }

        void Top()
        {
            bool wind=species==4 || species==10;
            bool weeping=species==2 || species==9 || species==11;
            float start=wind?.57f:.61f;
            int n=wind?27:38;
            float spin=Range(0,6.28f);
            for(int i=0;i<n;i++){
                float t=Lerp(start,.999f,(i+Range(.02f,.94f))/n);
                var dir=Dir(i*2.39996f+Range(-.36f,.36f)+spin);
                var side=Vector3.Cross(dir,Up);
                float reach=(.16f+Pow(1-t,.678f)*(wind?3.6f:4.16f))*Range(.71f,1.17f);
                var origin=Axis(t);
                float drop=Range(.035f,.36f)+(weeping?.14f:0)-.88f*Max(t-.73f,0);
                var end=origin+(dir+side*Range(-.12f,.12f)-Up*drop)*reach;
                var width=(side*Range(.17f,.32f)+Up*Range(-.32f,.37f))*reach;
                int tile=rng.Next(2);
                Spray(origin,end,width,tile,true);
                if(i%3!=1){
                    var split=Vector3.Lerp(origin,end,Range(.42f,.69f))-Up*(reach*.069f);
                    var curve=dir*.33f+side*(i%2==0?.18f:-.18f)-Up*Range(.191f,.54f);
                    Spray(split,split+curve*reach,side*(reach*.147f),1-tile,false);
                }
            }
            for(int i=0;i<7;i++){
                float t=.952f+i*.0067f;
                var axis=Axis(t);
                var dir=Dir(spin+i*2.39996f);
                Spray(axis,axis+dir*Range(.11f,.32f)+Up*Range(.17f,.43f),
                    Vector3.Cross(dir,Up)*.14f,i%2,false);
            }
        }

        void Broadleaf()
        {
            int k=species-6;
            bool maple=k==1;
            var drift=Dir(1.49f*k+2.61f)*(k==2?2.78f:maple?1.61f:.921f);
            var joint=Up*(maple?2.32f:k==2?6.68f:4.38f)+drift*.069f;
            for(int i=0;i<5;i++){
                float theta=2.39996f*i+.19f;
                var dir=Dir(theta);
                var side=Vector3.Cross(dir,Up);
                var to=joint+dir*Range(2.35f,maple?6.22f:5.46f)+Up*Range(5.6f,9.8f);
                var elbow=Vector3.Lerp(joint,to,.48f)+side*Range(-.89f,.87f)+dir*.67f;
                Twig(joint,elbow,.091f,.046f);
                Twig(elbow,to,.046f,.009f);
                // Crooked live forks enter the existing crown below its
                // narrow shoulder. Small twiglets share the leaf texture.
                int tile=maple || (k==2 && i%3==0)?2:3;
                for(int j=0;j<6;j++){
                    var here=j<3?Vector3.Lerp(joint,elbow,.324f*(j+1)):Vector3.Lerp(elbow,to,.326f*(j-2));
                    float a=theta+(j%2==1?1:-1)*Range(.6f,1.22f);
                    var twig=Dir(a)*Range(.81f,2.27f)+Up*Range(.69f,2.47f);
                    if(j%2==0)Twig(here,here+twig*.69f,.026f,.007f,3);
                    Spray(here,here+twig,(Vector3.Cross(twig.normalized,Up)+Up*.28f)*.91f,tile,true);
                }
                Spray(elbow,to,side*.86f,tile,true);
                Spray(to,to+(dir+Up)*1.27f,side*1.21f,tile,false);
            }
        }

        void Bole()
        {
            // Most creek stems already have a separate thick, irregular
            // shell. A narrow core gives the rest continuous wood as well.
            const int seg=8;
            for(int j=0;j<6;j++){
                float y=j==0?-.65f:j==1?.29f:(j-1)*5;
                var radius=.028f+.121f*(1-.046f*y)+(j==0?.085f:0);
                for(int k=0;k<=seg;k++){
                    var p=Dir(2*PI*k/seg)*radius+Up*y;
                    Put(p,(float)k/seg,y*.53f);
                    int n=positions.Count-1;
                    if(j>0 && k>0)Quad(stems,n-seg-2,n-1,n,n-seg-1);
                }
            }
        }

        void Creek()
        {
            Bole();
            float phase=Range(0,PI*2);
            float start=Range(.187f,.261f);
            for(int i=0;i<92;i++){
                float t=Lerp(start,.996f,(i+Range(.02f,.95f))/92);
                float angle=phase+i*2.39996f+Range(-.24f,.24f);
                var dir=Dir(angle);
                var side=Vector3.Cross(dir,Up);
                float length=(Pow(1-t,.76f)*4.2f+.22f)*Range(.67f,1.24f);
                float fall=Range(.07f,.26f)+(.52f-t)*.24f;
                var a=Up*(20*t);
                var b=a+(dir+side*Range(-.11f,.11f)-Up*fall)*length;
                var wing=(side*Range(.21f,.372f)+Up*Range(-.24f,.258f))*length;
                if(t<.43f)Twig(a,Vector3.Lerp(a,b,.63f)-Up*(length*.044f),.038f,.015f,4);
                int sector=rng.Next(2);
                Spray(a,b,wing,sector,true);
                for(int j=0;j<3;j++){
                    float u=.25f+j*.22f+Range(-.068f,.068f);
                    int dirSign=((i+j)%2==0)?1:-1;
                    var root=Vector3.Lerp(a,b,u)-Up*(length*.051f);
                    var tip=root+(dir*Range(.16f,.35f)+side*(dirSign*Range(.096f,.31f))-Up*Range(.117f,.396f))*length;
                    var across=Vector3.Cross((tip-root).normalized,Up);
                    Spray(root,tip,(across+Up*Range(-.47f,.41f))*(length*Range(.11f,.205f)),1-sector,false);
                }
            }
            Spray(Up*19.31f,Up*20.3f,Dir(phase)*.27f,0,false);
            Spray(Up*19.27f,Up*20.3f,Dir(phase+PI*.5f)*.27f,1,false);
        }

        void Saplings()
        {
            // Low, arching live shoots anchored in the immediate root flare.
            float phase=Range(0,2*PI);
            for(int branch=0;branch<5;branch++){
                float angle=phase+branch*2.4f;
                var dir=Dir(angle);
                var side=Vector3.Cross(dir,Up);
                var reach=dir*Range(.36f,1.09f)+Up*Range(.62f,1.49f);
                var basePoint=dir*.174f-Up*.09f;
                int tile=species==16?3:branch%2;
                Twig(basePoint,basePoint+reach*.82f,.018f,.004f);
                Spray(basePoint,basePoint+reach,side*.41f,tile,true);
                for(int j=0;j<4;j++){
                    var p=basePoint+reach*(.32f+j*.121f);
                    var tip=p+dir*Range(.15f,.31f)+side*(j%2==0?-.33f:.39f)+Up*Range(-.13f,.34f);
                    Spray(p,tip,dir*.21f,tile,false);
                }
            }
        }

        internal static Mesh Build(int id)
        {
            var profile=new TimberShoots(id,id*1423);
            if(id==5)return null;
            if(id<5 || id>=9 && id<12)profile.Top();
            else if(id<9)profile.Broadleaf();
            else if(id<16)profile.Creek();
            else if(id<18)profile.Saplings();
            else if(id==18)profile.OldGrowth();
            else profile.VineMaple();
            var mesh=new Mesh{name="Rain combs / "+id,hideFlags=HideFlags.HideAndDontSave};
            mesh.SetVertices(profile.positions);
            mesh.SetUVs(0,profile.uv);
            mesh.subMeshCount=profile.stems.Count==0?1:2;
            mesh.SetTriangles(profile.leaves,0,false);
            if(mesh.subMeshCount>1)mesh.SetTriangles(profile.stems,1,false);
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
