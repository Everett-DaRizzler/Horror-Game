using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            // Assemblies are local to the wall behind them. Their front points down -Z.
            void Decorate(Transform t,Plan p,int number,int s,string address)
            {
                float x=p.x,z=p.z,top=Lid(p),at=DoorAxis(p),mid=-z*.517f;
                int n=number*5+number/3+p.id;
                Material Palette(Material m){
                    if(m==wool)return upholstery[(number+n/3)%upholstery.Length];
                    if(m==blanket)return quilt[(number/2+p.id)%quilt.Length];
                    if(m==glaze&&n%3==1)return china;
                    if(m==trim)return joinery[n%joinery.Length];
                    if(m==frame&&n%5==2)return wood;
                    return m;
                }
                Transform Set(string name,System.Action<int> build,float a,float b,float yaw,float visible){
                    return Get(name,build,visible/19,visible/42).Place(t,name,V(a,Deck,b),yaw,1,Palette);
                }

                var couch=Set("Sitting room / sewn armrests and reading table",Lounge,s*(x-.339f),mid,s*90,3.1f);
                Pad(couch,0,.453f,-.502f,2.18f,.904f,.882f);
                Pad(couch,-1.404f,.333f,-.524f,.49f,.658f,.49f);
                Pad(couch,0,.239f,-1.764f,1.195f,.457f,.628f);

                var line=Set("Kitchen / sink, cooker and refrigerator",Kitchen,-s*(x-.355f),mid,-s*90,3.36f);
                Pad(line,-1.216f,.879f,-.352f,.677f,1.758f,.683f);
                Pad(line,.325f,.449f,-.338f,2.451f,.898f,.682f);
                var table=Set("Breakfast / turned chairs and places",Breakfast,-s*(p.small?1.977f:4.308f),
                    mid+(p.small?-.108f:.071f),-s*90+n%9-4,2.17f);
                Pad(table,0,.374f,0,1.19f,.745f,.784f);
                foreach(int k in new[]{-1,1})Pad(table,k*.80f,.422f,0,.417f,.844f,.482f);

                // The entrance side of the bedroom remains open for the inward sweep.
                float bedZ=p.small?2.134f:2.636f;
                var bed=Set("Bedroom / spindle bed and patchwork",Bed,s*(x-.381f),bedZ,s*90,2.94f);
                Pad(bed,0,.305f,-1.06f,1.595f,.609f,2.113f);
                Pad(bed,0,.607f,-.098f,1.665f,1.195f,.126f);
                Pad(bed,-1.116f,.296f,-.342f,.518f,.593f,.499f);
                if(!p.small){
                    float u=s*(n%2==0?3.411f:4.045f);
                    var chest=Set("Bedroom / linen press",Press,u,.227f,180,1.665f);
                    Pad(chest,0,.51f,-.276f,1.37f,1.016f,.553f);
                    var desk=Set("Study / correspondence and spindles",Study,s*2.68f,z-.374f,0,1.83f);
                    Pad(desk,0,.374f,-.361f,1.403f,.747f,.627f);
                    Pad(desk,.056f,.404f,-.942f,.462f,.814f,.491f);
                    var media=Set("Sitting room / walnut record console",Stereo,s*(x-2.528f),-.017f,0,1.86f);
                    Pad(media,0,.396f,-.247f,1.689f,.793f,.498f);
                    // A low armchair on the opposite edge of the rug.
                    var seat=Set("Sitting room / fireside chair",EasyChair,s*3.069f,-z+.996f,-122*s,1.27f);
                    Pad(seat,0,.398f,0,.858f,.796f,.856f);
                }
                float bathX=-s*(x-.375f),bathZ=p.small?z-1.37f:z-1.522f;
                var tub=Set("Washroom / cast tub and riser",Bath,bathX,bathZ,-s*90,2.23f);
                Pad(tub,0,.278f,-.478f,1.815f,.557f,.837f);
                var wc=Set("Washroom / cistern and bowl",Toilet,bathX,p.small?.932f:1.267f,-s*90,1.097f);
                Pad(wc,0,.261f,-.427f,.512f,.521f,.801f);
                var basin=Set("Washroom / porcelain and wall glass",Vanity,-s*(Hall+.066f),z-1.024f,s*90,1.923f);
                Pad(basin,0,.421f,-.313f,.849f,.843f,.591f);
                if(!p.small){
                    var utility=Set("Laundry / enamel pair",Laundry,-s*3.802f,.212f,180,1.691f);
                    Pad(utility,0,.449f,-.341f,1.367f,.899f,.665f);
                    var rack=Set("Laundry / folded linen",Rack,-s*3.67f,z-.368f,0,1.922f);
                    Pad(rack,0,.902f,-.204f,1.167f,1.804f,.408f);
                }
                // Five frame designs and the alternating tick of a kitchen clock.
                Set("Mantel / mountains "+(n%5),lv=>Print(lv,n%5),s*(x-(p.small?1.159f:1.703f)),.041f,0,1.48f);
                Set("Galley / school clock",ClockFace,-s*(x-(p.small?1.153f:1.713f)),.041f,0,.947f);
                if(p.small){
                    var chest=Set("Bedroom / linen press",Press,s*2.323f,z-.357f,0,1.665f);
                    Pad(chest,0,.51f,-.276f,1.37f,1.016f,.553f);
                }
                // Match four plates to four separately switched sources, without
                // putting a blocking proxy through the door or on a curtain.
                void Pendant(string room,float a,float b,float plateX,float plateZ,bool on,int power,bool frosted){
                    var fixture=Get(frosted?"Wash glass / opal":"Brass rise and fall / enamel",lv=>Shade(lv,frosted),.034f,.013f)
                        .Place(t,room+" / pendant",V(a,top,b));
                    var bulb=Child(fixture,"Incandescent",V(0,-.405f,0));
                    var light=bulb.gameObject.AddComponent<Light>();light.type=LightType.Point;
                    var hd=bulb.gameObject.AddComponent<HDAdditionalLightData>();hd.affectSpecular=true;
                    light.lightUnit=LightUnit.Lumen;light.intensity=power;
                    light.range=p.small?2.684f:3.137f;light.shadows=LightShadows.None;
                    light.color=C(frosted?"ffdfb6":"ffbf82");light.enabled=on;
                    AccessBuilder.Switch(address+" "+room,V(plateX,Deck+1.146f,plateZ),180,light);
                }
                Pendant("sitting room",s*(x-1.926f),mid,p.Door+s*.749f,-z+.151f,number%3!=1,728,false);
                Pendant("kitchen",-s*(p.small?1.965f:4.319f),mid,p.Door-s*.749f,-z+.151f,number%4==1,841,false);
                Pendant("bedroom",s*(p.small?2.228f:3.844f),bedZ,s*(at+.732f),Rear+.076f,number%5==0,556,true);
                Pendant("washroom",-s*(p.small?2.39f:3.802f),bedZ,-s*(at+.732f),Rear+.076f,number%7==2,652,true);
            }
            void Shade(int lod,bool frosted)
            {
                R(0,-.045f,0,0,0,0,.077f,iron);
                R(0,-.226f,0,0,-.039f,0,.009f,ebony,6);
                R(0,-.247f,0,0,-.187f,0,.045f,copper);
                if(frosted){
                    Ball(V(0,-.301f,0),V(.29f,.197f,.29f),ceramic);
                    R(0,-.249f,0,0,-.225f,0,.119f,copper);
                }else{
                    Cone(V(0,-.317f,0),V(0,-.226f,0),.222f,.062f,glaze,lod==0?24:9);
                    R(0,-.327f,0,0,-.316f,0,.224f,copper,lod==0?24:9);
                    R(0,-.331f,0,0,-.327f,0,.212f,ceramic,lod==0?24:9);
                    Ball(V(0,-.35f,0),V(.09f,.093f,.09f),ceramic);
                }
            }
        }
    }
}
