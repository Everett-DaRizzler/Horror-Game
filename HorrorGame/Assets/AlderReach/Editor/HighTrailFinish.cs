using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public sealed partial class HighTrailBuilder
    {
        readonly Material bolt=M("999992","metal",.638f,.61f),pitch=M("35312a","wood",.71f),
            oxide=M("7f4f37","metal",.613f,.31f),iron=M("49484a","metal",.63f,.69f),
            ember=M("c0994f","paint",.759f),brass=M("806644","metal",.682f,.54f),
            cord=M("595954","metal",.62f,.336f),bark=M("574331","bark",.63f),
            blade=M("685836","grass",.74f), leaf=M("946539","grass",.68f),
            sage=M("757143","grass",.68f),fresh=M("384733","grass",.714f);

        // Anchored at the back of the tower yard. The approach and the lane
        // ahead of the original sight line remain open to the valley below.
        void Markers()
        {
            Group("08 / North Spur • anchor beams and galvanized fall line");
            // The two mast stays have buried eyes at z = 14.5 and 14.95 m.
            // Leave a gap between the runs for their cast footings.
            Vector3 P(int i)=>i<0?V(-2.446f,0,13.13f+(i+1)*2.79f):i<2?V(-2.32f,0,16.9f+i*2.97f):V(-2.32f+(i-2)*2.704f,0,22.84f);
            for(int i=-8;i<9;i++)
            {
                var p=P(i);
                float h=R(.846f,.88f);
                Box(p+Y(.405f),V(.173f,.891f,.168f),pitch);
                Box(p+Y(.08f),V(.213f,.13f,.22f),iron);
                Box(p+Y(.037f),V(.35f,.072f,.35f),granite);
                Box(p+Y(.847f),V(.184f,.029f,.181f),iron);
                Box(p+Y(h-.079f),V(.175f,.057f,.171f),i%3==1?oxide:ember);
                for(int j=0;j<2;j++)
                {
                    var eye=p+Y(.373f+.331f*j);
                    Box(eye,V(.19f,.083f,.189f),i%2==0?iron:oxide);
                    Rod(eye-V(0,0,.098f),eye-V(0,0,.117f),.018f,bolt,6);
                }
            }
            Flush(false);
            Group("08 / North Spur • tensioners and drooping safety cable");
            for(int i=-8;i<8;i++)
            {
                if(i==-1)continue;
                var p=P(i);var q=P(i+1);var tangent=(q-p).normalized;
                var box=new GameObject("Fall line • heel and top cable").transform;
                box.SetParent(root,false);
                box.SetPositionAndRotation(W((p+q)*.5f+Y(.435f)),Quaternion.LookRotation(W(q)-W(p)));
                box.gameObject.AddComponent<BoxCollider>().size=V(.176f,.872f,(p-q).magnitude+.173f);
                for(int j=0;j<2;j++)
                {
                    float bow=R(.033f,.083f);
                    Vector3 Span(float f)=>Vector3.Lerp(p,q,f)+Y(.373f+.331f*j-4*f*(1-f)*bow);
                    for(int k=0;k<10;k++)Rod(Span(k*.1f),Span((k+1)*.1f),.011f,cord,7);
                    for(int k=0;k<2;k++)
                    {
                        float f=k==0?.045f:.946f;
                        var sleeve=Span(f);
                        Rod(sleeve-.031f*tangent,sleeve+.031f*tangent,.021f,i%3==0?oxide:bolt,6);
                    }
                }
            }
            Flush(false);
        }

        // Folded leaf pairs lie across the stone collecting in the lee of
        // each kerb. Their midrib stays slightly above the blade.
        void Leaf(Vector3 p,float length,float yaw,bool close)
        {
            var q=Quaternion.Euler(0,yaw,0);
            var v=q*V(0,0,length);var w=q*V(length*R(.183f,.346f),0,0);
            var mid=p+.49f*v+Y(length*.052f);
            var a=p+.39f*v+w+Y(length*.012f);
            var b=p+.55f*v-w+Y(length*.017f);
            var tip=p+v+Y(length*.138f);
            var material=weather.Next(3)==0?blade:weather.Next(3)==0?leaf:sage;
            Tri(p,mid,a,material);Tri(a,mid,tip,material);
            Tri(b,mid,p,material);Tri(tip,mid,b,material);
            if(close)
            {
                Rod(p-.135f*v,mid,.00077f,bark,4);
                Rod(mid,tip,.00041f,blade,4);
            }
            accepted++;
        }

        void RelayLitter()
        {
            // Keep the wet lane and its original normal and depth maps.
            // Temper only the mirror-like peak at the fence reflection.
            foreach(var f in Object.FindObjectsByType<MeshRenderer>())
            {
                if(f.name!="Relay verge")continue;
                var mats=f.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    if(!mats[i]||mats[i].name!="North Spur · storm runoff")continue;
                    var surface=new Material(mats[i]){name="North Spur • wind-roughened ruts"};
                    surface.SetFloat("_SmoothnessRemapMax",.941f);
                    surface.SetFloat("_SmoothnessRemapMin",.37f);
                    HDMaterial.ValidateMaterial(surface);Save(surface);mats[i]=surface;
                }
                f.sharedMaterials=mats;EditorUtility.SetDirty(f);
            }
            Group("08 / North Spur • rainwashed grit and cedar twigs");
            for(int j=0;j<328;j++)
            {
                float z=R(-5.52f,21.6f);
                float x=j%4==0?R(-1.87f,1.04f):j%4==1&&z>5?1.47f-.069f*(z-4.6f)-R(.07f,.43f):R(-2.38f,-1.62f);
                float w=R(.012f,.062f);
                Vector3 p=V(x,.012f,z);
                Stone(p,w,w*R(.35f,.77f),w*R(.62f,1.36f),R(0,360),5);
            }
            // Thin trails of gravel run down the two wheel tracks.
            // Embed each chip in the lane so that only its upper face shows.
            var chips=new System.Random(881472);
            float Chip(float a,float b)=>Lerp(a,b,(float)chips.NextDouble());
            for(int i=0;i<841;i++)
            {
                float z=Chip(-5,20.7f);
                float drift=.43f*Sin(.29f*z+1.4f)-.16f;
                float line=i%3==0?-.17f:i%3==1?-1.439f:1.244f;
                float x=drift+line+Chip(-.46f,.47f);
                float r=Chip(.007f,.027f);
                var a=V(x,.004f,z-r);
                var b=V(x-r,.004f,z+.56f*r);
                var c=V(x+1.17f*r,.004f,z+.8f*r);
                var d=V(x+.18f*r,.0156f+.52f*r,z);
                var shade=i%7==0?clast:i%5==1?moss:i%3==1?granite:slate;
                Tri(a,b,d,shade);Tri(b,c,d,shade);Tri(c,a,d,shade);
            }
            for(int j=0;j<13;j++)
            {
                float z=R(-5.38f,21.48f);
                float x=R(-2.35f,-1.67f);
                var p=V(x,.018f,z);
                for(int k=0;k<5;k++)
                {
                    var q=p+V(R(-.126f,.151f),R(-.003f,.004f),R(.069f,.188f));
                    Cone(p,q,.017f-k*.0028f,.0145f-k*.0028f,bark,7);
                    if(k==2)Cone(q,q+V(.129f,.061f,.07f),.008f,.002f,bark,6);
                    p=q;accepted++;
                }
            }
            Flush(false);
            Group("08 / North Spur • windfall at the lip and rear apron");
            for(int j=0;j<264;j++)
            {
                float z=R(-5.17f,21.37f);
                float x=j%6==0?R(-1.51f,.875f):R(-2.42f,-1.361f);
                Leaf(V(x,.0158f,z),R(.041f,.14f),R(-110,83),false);
            }
            Flush(false);
        }

        void Rail()
        {
            var wet=M("373b2d","plain",.929f,.15f);
            var drop=Glass("a4b0a7",.43f);
            var lichen=M("69724a","grass",.68f);
            Group("06 / Hemlock • wet cedar, nail repairs, scale and moss");
            for(int i=0;i<4;i++)
            {
                float start=-1.025f+i*.989f;
                for(int j=0;j<2;j++)
                {
                    float x=start+(j==0?.126f:.87f);
                    var a=V(x,1.0315f,1.926f);
                    Rod(a-Y(.002f),a+Y(.0011f),.0102f,oxide,9);
                    Rod(a+Y(.0011f),a+Y(.0028f),.0066f,iron,8);
                    Box(a+Y(.003f),V(.009f,.00057f,.00141f),pitch,V(0,R(0,90),0));
                }
                for(int j=0;j<13;j++)
                {
                    float x=start+R(.089f,.89f);
                    float z=R(1.857f,2.003f);
                    float r=R(.0016f,.0051f);
                    Ball(V(x,1.0311f,z),V(r*2,r*1.21f,r*2.28f),drop);
                    if(j%4==0)
                    {
                        var center=V(x,.976f,1.841f);
                        Ball(center,V(.008f,.014f,.0085f),drop);
                        int n=weather.Next(4,10);
                        for(int k=0;k<n;k++)
                        {
                            var basePoint=V(x+R(-.053f,.053f),R(.989f,1.028f),1.8363f);
                            var t=basePoint+V(R(-.009f,.009f),-R(.013f,.054f),-R(.002f,.017f));
                            var axis=V(R(.002f,.008f),0,0);
                            Tri(basePoint-axis,basePoint+axis,t,k%3==0?lichen:fresh);
                        }
                    }
                }
                for(int j=0;j<11;j++)
                {
                    float x=start+R(.088f,.88f);
                    var a=V(x,1.0315f,1.884f+R(-.028f,.079f));
                    var b=a+V(R(-.035f,.037f),.0003f,R(-.029f,.028f));
                    Rod(a,b,.00096f,j%4==0?wet:j%2==0?blade:fresh,4);
                }
                for(int j=0;j<3;j++)
                {
                    float x=start+R(.102f,.849f);
                    Leaf(V(x,1.03174f,R(1.888f,1.96f)),R(.032f,.077f),R(-111,97),true);
                }
            }
            Flush(false);
        }
    }
}