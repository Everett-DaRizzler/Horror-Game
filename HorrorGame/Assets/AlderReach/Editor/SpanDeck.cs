using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class SpanBuilder
    {
        void RailFittings()
        {
            for(int s=-1;s<=1;s+=2)
            for(int start=-50;start<50;start+=20)
            {
                Group("Steelwork • rail fixings "+s+" / "+start);
                for(int z=start;z<(start==30?51:start+20);z+=2)
                {
                    var p=V(s*6.65f,0,z);
                    var inward=X*(-s);
                    bool original=s>0&&Abs(z)<17;
                    var center=p+Y*1.18f;
                    Rod(center+inward*.056f,center+inward*.064f,.036f,steel,10);
                    if(!original)Rod(center+inward*.06f,center+inward*.087f,.026f,iron,6);
                    for(int i=-1;i<=1;i+=2)
                    {
                        var q=p+inward*.097f+Z*(.089f*i)+Y*.205f;
                        Rod(q,q+Y*.009f,.025f,steel,8);
                        if(!original)Rod(q+Y*.006f,q+Y*.041f,.018f,iron,6);
                        Rod(q+Y*.039f,q+Y*.05f,.012f,steel,7);
                    }
                    if(z%6==0)
                    {
                        // Split ferrule, rolled edges and galvanised clamping screw.
                        var a=p+Y*1.265f;
                        for(int side=-1;side<=1;side+=2)
                        {
                            Rod(a+Z*(side*.061f),a+Z*(side*.083f),.066f,steel,12);
                            Rod(a+Z*(side*.083f),a+Z*(side*.089f),.067f,zinc,12);
                        }
                        Box(a+inward*.071f-Y*.027f,V(.027f,.038f,.072f),steel);
                        Rod(a+inward*.084f-Y*.026f,a+inward*.096f-Y*.026f,.015f,zinc,6);
                    }
                }
                End(.284f);
            }
        }

        void Runoff()
        {
            Group("Steelwork • scuppers, strainers and drip edges");
            for(int s=-1;s<=1;s+=2)
            {
                for(int z=-42;z<50;z+=8)
                {
                    var p=V(6.363f*s,0,z-.17f);
                    // North already has a set of full-size drainage grates.
                    if(s<0)
                    {
                        Box(p+Y*.163f,V(.282f,.006f,.586f),iron);
                        Box(p+Y*.167f,V(.244f,.004f,.538f),pitch);
                        for(int k=-5;k<=5;k++)
                            Box(p+Y*.171f+Z*(k*.047f),V(.247f,.009f,.018f),steel);
                        Box(p+Y*.175f,V(.024f,.007f,.552f),steel);
                        for(int j=-1;j<=1;j+=2)
                        {
                            var q=p+Z*(j*.272f);
                            Rod(q+Y*.164f,q+Y*.177f,.01f,zinc,6);
                        }
                    }
                    // Short underside throats stop above the existing girder soffit.
                    Rod(p-Y*.451f,p-Y*.508f,.121f,iron,12);
                    Rod(p-Y*.494f,p-Y*.849f,.078f,steel,12);
                    Rod(p-Y*.829f,p-Y*.862f,.087f,iron,12);
                    Rod(p-Y*.861f,p-Y*.865f,.066f,pitch,12);
                }
                Box(V(s*6.807f,-.397f,0),V(.039f,.127f,99.904f),shoe);
                Box(V(s*6.817f,-.454f,0),V(.068f,.035f,99.928f),steel);
                for(int j=-45;j<=45;j+=5)
                {
                    var p=V(s*4.84f,-.795f,j);
                    Box(p+X*(s*.264f),V(.093f,.72f,.052f),shoe);
                    if(j%10!=0)continue;
                    Beam(p+V(s*.182f,-.288f,0),p+V(s*1.803f,.359f,0),.113f,.142f,steel);
                    Box(p+V(s*1.735f,.319f,0),V(.309f,.11f,.288f),iron);
                }
            }
            End();
        }

        void Transition()
        {
            // New pans and flexible seals straddle the existing deck joints.
            Group("Steelwork • roadway transition seals");
            for(int side=-1;side<=1;side+=2)
            {
                float z=side*50f;
                Box(V(0,.003f,z),V(8.984f,.010f,.197f),pitch);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(V(0,.008f,z+j*.053f),V(8.984f,.006f,.056f),steel);
                    for(int k=-14;k<=14;k++)
                    {
                        var q=V(k*.302f,.0104f,z+j*.053f);
                        Rod(q,q+Y*.0021f,.015f,iron,6);
                    }
                    // The apron tops are 140 mm above the road, the original walk is 160 mm.
                    var foot=V(j*5.923f,.151f,z+side*.119f);
                    var slope=V(side*4.42f,0,0);
                    Box(foot,V(1.418f,.007f,.274f),steel,slope);
                    Box(foot-Y*.006f,V(1.425f,.011f,.282f),iron,slope);
                    for(int g=-2;g<=2;g++)
                    {
                        var q=foot+V(g*.29f,.003f,0);
                        Rod(q,q+Y*.003f,.013f,iron,6);
                    }
                }
            }
            for(int z=-45;z<=45;z+=15)
            {
                // Break the line paint cleanly at the original movement joints.
                Box(V(0,.0054f,z),V(8.971f,.002f,.018f),pitch);
                for(int j=-1;j<=1;j+=2)
                    Box(V(0,.0032f,z+.024f*j),V(8.97f,.004f,.009f),iron);
            }
            // Match the approach stripe colour and width. Concrete and the old edge
            // share a submesh, so the worn paint is applied separately at the edge.
            if(edgeLine)
            for(int side=-1;side<=1;side+=2)
            for(int j=-50;j<50;j++)
            {
                float a=j+(j%15==0?.027f:0);
                float b=j+1-((j+1)%15==0?.027f:0);
                Vector3 Edge(float z,float delta) =>
                    V(side*(4.23f-.02f*Smooth(47,50,Abs(z)))+delta,.0043f,z);
                Panel(Edge(a,-.048f),Edge(b,-.048f),Edge(b,.048f),Edge(a,.048f),
                    edgeLine,(j+50)*.17f,side*.19f,.17f,.089f);
            }
            End();
        }

        void RoadStuds()
        {
            // 125 mm clear between the existing line boxes. The housings are 108 mm wide.
            var amber=Glow("ffab36",36);
            var prism=Glow("ffcf71",85);
            var rim=M("d19a43","paint",.76f,.18f);
            Group("Steelwork • amber bi-directional pavement markers");
            for(int i=0;i<10;i++)
            {
                float z=-46.44f+10.32f*i;
                var p=V(0,0,z);
                Box(p+Y*.002f,V(.108f,.005f,.116f),pitch);
                Box(p+Y*.011f,V(.098f,.013f,.047f),rim);
                Box(p+Y*.017f,V(.088f,.006f,.051f),rim);
                for(int d=-1;d<=1;d+=2)
                {
                    var left=p+V(-.048f,.004f,.055f*d);
                    var right=p+V(.048f,.004f,.055f*d);
                    var top=p+V(0,.020f,.023f*d);
                    Quad(left,right,top+.044f*X,top-.044f*X,rim);
                    var glass=p+V(0,.0129f,.039f*d);
                    var slope=V(0,.013f,-d*.0258f);
                    Quad(glass-.038f*X-slope*.5f,glass+.038f*X-slope*.5f,
                        glass+.038f*X+slope*.5f,glass-.038f*X+slope*.5f,amber);
                    var beam=glass+Y*.00045f;
                    Quad(beam-.025f*X-slope*.178f,beam+.025f*X-slope*.178f,
                        beam+.025f*X+slope*.178f,beam-.025f*X+slope*.178f,prism);
                    for(int edge=-1;edge<=1;edge+=2)
                    {
                        var q=X*edge;
                        Tri(p+q*.048f+V(0,.004f,.055f*d),top+q*.044f,p+q*.048f+V(0,.004f,.023f*d),rim);
                    }
                }
            }
            End();
        }

        void Expansion()
        {
            RailFittings();
            Runoff();
            Transition();
            RoadStuds();
        }
    }
}
