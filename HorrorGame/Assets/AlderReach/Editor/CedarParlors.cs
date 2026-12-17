using System;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class CedarParlors
    {
        public static void Build(Transform root) => HearthFinishPass.Parlors(root);
    }

    public static partial class HearthFinishPass
    {
        public static void Parlors(Transform root)
        {
            var saved=Kit.parent;
            try {
                Kit.parent=root;
                var dressing=new Dressing(root);
                var rooms=Object.FindObjectsByType<AccessPoint>()
                    .Where(p=>p.kind==AccessPoint.Kind.Lamp&&p.label.EndsWith(" sitting room",StringComparison.Ordinal))
                    .OrderBy(p=>p.label,StringComparer.Ordinal).ToArray();
                if(rooms.Length!=41)throw new InvalidOperationException("Missing parlors.");
                foreach(var room in rooms)dressing.Parlor(room);
                Builder.Status("Cedar Avenue and River Road • 41 parlors, 6 pianos, 6 writing tables, 6 televisions.");
            } finally {Kit.parent=saved;}
        }

        sealed partial class Dressing
        {
            public void Parlor(AccessPoint lamp)
            {
                var home=lamp.transform.parent;
                int address=int.Parse(lamp.label.Split(' ')[0]);
                int n=(address-105)/2;
                var couch=home.Cast<Transform>().Single(t=>t.name=="Sitting room / sewn armrests and reading table");
                int s=couch.localPosition.x>0?1:-1;
                Begin(home,lamp.label+" / keepsakes");
                Push(couch.localPosition,couch.localEulerAngles);
                Push(V(1.456f,0,-.566f));
                if(n%3!=1) Aspidistra(n);
                else { Carton(0,0,0,6,n);Carton(0,.31f,0,-7,n+1); }
                Block(0,.28f,0,.397f,.56f,.392f);
                Pop();Pop();
                if(address<153)
                {
                    var chair=home.Cast<Transform>().Single(t=>t.name=="Sitting room / fireside chair");
                    if(n%4!=3){
                        // The porch is always on the opposite side of the sitting room or on axis.
                        chair.localPosition=V(s*4.41f,Deck,-4.032f);
                        chair.localRotation=Quaternion.Euler(0,180-s*31,0);
                        Push(V(s*2.808f,Deck,-4.612f),V(0,180,0));
                        switch(n%4){
                            case 0:Piano(n);break;
                            case 1:WritingTable(n);break;
                            case 2:Television(n);break;
                        }
                        Pop();
                    }else{
                        Push(V(s*4.534f,Deck,-4.221f),V(0,180,0));
                        Carton(0,0,0,4,n);Carton(-.036f,.31f,0,-8,n+1);
                        Carton(.47f,0,.031f,14,n+2);
                        Block(.19f,.29f,.01f,.891f,.58f,.479f);
                        Pop();
                    }
                }
                End(.103f);
            }
            void Carton(float x,float y,float z,float yaw,int n)
            {
                Push(V(x,y,z),V(0,yaw,0));
                B(0,.155f,0,.393f,.31f,.353f,n%2==0?oak:iris);
                B(0,.312f,0,.067f,.004f,.355f,page);
                foreach(int k in new[]{1,-1}){
                    B(0,.267f,k*.177f,.067f,.09f,.004f,page);
                    B(k*.197f,.171f,0,.005f,.084f,.123f,page);
                    for(int j=0;j<4;j++)B(k*.201f,.178f-j*.009f,0,.003f,.004f,.07f+.024f*Sin(n+j),ink);
                    B(k*.199f,.25f,0,.008f,.022f,.084f,walnut);
                }
                Pop();
            }
            void Aspidistra(int n)
            {
                var pot=(n%2==0?ox:navy);
                var green=M("445a35","plain",.37f);
                var leaf=M("788055","plain",.47f);
                Cone(V(0,0,0),V(0,.395f,0),.132f,.212f,pot,24);
                R(0,.339f,0,0,.411f,0,.223f,pot,26);
                R(0,.351f,0,0,.365f,0,.226f,iris,26);
                R(0,.41f,0,0,.418f,0,.201f,walnut,24);
                for(int j=0;j<19;j++){
                    float a=n+j*2.39996f,h=.55f+.48f*(j/19f)+.152f*Sin(j*19+n);
                    Vector3 dir=V(Cos(a),0,Sin(a)),side=V(Sin(a),0,-Cos(a));
                    Vector3 Point(float t)=>Vector3.up*(.408f+h*(t-.33f*t*t*t))+dir*(.018f+.295f*Pow(t,1.47f));
                    Vector3 Edge(float t,int sign)=>Point(t)+(side*sign*.051f+Vector3.up*.009f)*Sin(PI*InverseLerp(.225f,1,t));
                    Rod(Point(0),Point(.251f),.005f,green,5);
                    for(int k=2;k<8;k++){
                        float u=k*.125f,v=u+.125f;
                        for(int q=-1;q<=1;q+=2){
                            var b=Edge(u,q);var c=Edge(v,q);
                            Panel(Point(u),Point(v),c,b,q==1?green:leaf,0,u,1,v);
                            Panel(b,c,Point(v),Point(u),green,0,u,1,v);
                        }
                    }
                }
            }
            void Stool(float w,float f)
            {
                Push(V(0,0,f));
                B(0,.424f,0,w,.07f,.355f,walnut);
                B(0,.47f,0,w+.012f,.055f,.364f,ox);
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                    float x=i*(w*.5f-.062f);
                    Cone(V(x,0,j*.141f),V(x,.401f,j*.119f),.022f,.034f,walnut,8);
                    R(x,.012f,j*.14f,x,.049f,j*.138f,.025f,gold);
                }
                Block(0,.247f,0,w,.494f,.36f);
                Pop();
            }
            void Piano(int n)
            {
                var wood=n%3==0?oak:n%3==1?walnut:M("382c25","wood",.409f);
                B(0,.611f,-.172f,1.406f,1.201f,.319f,wood);
                B(0,.094f,-.202f,1.44f,.15f,.348f,wood);
                B(0,.998f,-.328f,1.261f,.385f,.03f,walnut);
                B(0,.989f,-.349f,1.18f,.332f,.018f,wood);
                B(0,1.224f,-.177f,1.482f,.032f,.371f,wood);
                B(0,1.202f,-.355f,1.43f,.01f,.013f,gold);
                B(0,.683f,-.464f,1.401f,.092f,.286f,wood);
                B(0,.721f,-.465f,1.285f,.021f,.26f,ink);
                foreach(int k in new[]{-1,1}){
                    B(.68f*k,.785f,-.414f,.078f,.136f,.339f,wood);
                    B(.678f*k,.065f,-.442f,.087f,.099f,.331f,wood);
                    R(.677f*k,.094f,-.529f,.677f*k,.663f,-.529f,.029f,wood,10);
                    for(int j=0;j<4;j++)R(.677f*k,.139f+.135f*j,-.529f,.677f*k,.155f+.135f*j,-.529f,.039f,j==2?gold:wood,10);
                }
                for(int i=0;i<52;i++){
                    float x=.02365f*(i-25.5f);
                    B(x,.75f,-.464f,.0224f,.032f,.221f,(i+n)%13==0?page:enamel);
                    int step=(i+5)%7;
                    if(step!=2&&step!=6&&i!=51)B(x+.012f,.784f,-.421f,.0138f,.039f,.135f,ink);
                }
                B(0,.798f,-.387f,.663f,.021f,.104f,wood);
                for(int k=-1;k<=1;k++)B(.073f*k,.075f,-.405f,.032f,.021f,.133f,gold,V(-11,0,0));
                Push(V(0,.823f,-.394f),V(8,0,0));
                foreach(int k in new[]{-1,1}){
                    B(.104f*k,.14f,0,.204f,.28f,.009f,page);
                    for(int j=0;j<5;j++){
                        float y=.037f+j*.051f;
                        for(int h=0;h<5;h++)B(.104f*k,y+.004f*h,-.005f,.172f,.0013f,.002f,ink);
                        for(int h=0;h<10;h++)B(.104f*k-.076f+h*.0168f,y+.009f+.007f*Sin(h*6.98f+j+n),-.007f,.004f,.013f,.002f,ink);
                    }
                }
                Pop();
                Block(0,.621f,-.31f,1.427f,1.24f,.612f);Stool(.79f,-.978f);
            }
            void WritingTable(int n)
            {
                B(0,.741f,-.316f,1.384f,.064f,.64f,oak);
                B(0,.675f,-.312f,1.329f,.082f,.583f,walnut);
                foreach(int k in new[]{-1,1}){
                    foreach(float v in new[]{-.555f,-.086f})Cone(V(.583f*k,.002f,v),V(.583f*k,.699f,v),.028f,.044f,oak,8);
                    B(.508f*k,.491f,-.291f,.299f,.345f,.518f,oak);
                    for(int j=0;j<2;j++){
                        B(.509f*k,.414f+.165f*j,-.557f,.279f,.145f,.04f,walnut);
                        R(.509f*k,.434f+.165f*j,-.581f,.509f*k,.434f+.165f*j,-.617f,.019f,gold);
                    }
                }
                Block(0,.39f,-.316f,1.375f,.77f,.613f); Stool(.513f,-.972f);
                Push(V(0,.773f,-.344f),V(0,-3,0));
                B(0,.028f,0,.391f,.053f,.394f,ink);
                B(0,.104f,.089f,.397f,.142f,.199f,n%3==1?navy:stove);
                B(0,.173f,.086f,.37f,.024f,.129f,ink);
                for(int j=0;j<4;j++)for(int k=-6;k<=6;k++){
                    float x=.0257f*k,y=.067f+.014f*j,z=-.137f+.032f*j;
                    R(x,y-.034f,z,x,y,z,.005f,zinc,5);
                    R(x,y,z,x,y+.009f,z,.011f,j==3?ink:page,10);
                }
                B(0,.077f,-.177f,.181f,.023f,.026f,ink);
                R(-.223f,.218f,.106f,.223f,.218f,.106f,.035f,ink,16);
                for(int k=-1;k<=1;k+=2){
                    R(.176f*k,.175f,.091f,.172f*k,.218f,.112f,.019f,zinc);
                    R(.217f*k,.218f,.106f,.249f*k,.218f,.106f,.032f,zinc);
                }
                Push(V(0,.197f,.064f),V(13,0,0));
                B(0,.093f,0,.211f,.194f,.004f,page);
                for(int j=0;j<8;j++)B(-.014f,.041f+j*.013f,-.003f,.132f+.032f*Sin(n+j),.003f,.001f,stove);
                Pop();Pop();
                for(int j=0;j<5;j++) B(.478f,.786f+j*.026f,-.293f,.193f,.025f,.257f,spines[(j+n)%8],V(0,7*Sin(j+n),0));
                R(-.502f,.773f,-.142f,-.502f,.914f,-.142f,.06f,iris,12);
                for(int j=-2;j<=2;j++)R(-.502f,.844f,-.142f,-.502f+j*.031f,1.034f+.028f*Cos(n+j),-.141f+.056f*Sin(j),.006f,j==0?ox:ink);
            }
            void Television(int n)
            {
                var tube=M("313d3b","plain",.827f,.14f);
                B(0,.279f,-.314f,1.371f,.515f,.561f,walnut);
                B(0,.536f,-.313f,1.401f,.051f,.62f,oak);
                foreach(int k in new[]{-1,1}){
                    B(k*.523f,.287f,-.608f,.289f,.398f,.039f,oak);
                    for(int j=-6;j<=6;j++)B(k*.526f+j*.019f,.285f,-.63f,.01f,.371f,.012f,walnut);
                    R(.404f*k,.302f,-.637f,.404f*k,.302f,-.665f,.017f,gold);
                }
                B(0,.285f,-.599f,.723f,.441f,.032f,ink);
                B(0,.365f,-.627f,.713f,.035f,.091f,oak);
                for(int j=0;j<13;j++){
                    float x=-.315f+.051f*j;
                    B(x,.217f,-.621f,.044f,.247f,.052f,j%2==0?navy:ink);
                    B(x,.237f,-.649f,.023f,.114f,.004f,spines[(j+n)%8]);
                }
                B(0,.445f,-.632f,.497f,.118f,.086f,stove);
                B(-.061f,.445f,-.677f,.231f,.039f,.008f,ink);
                for(int j=0;j<5;j++)B(.087f+j*.031f,.434f,-.683f,.021f,.025f,.017f,zinc);
                B(0,.862f,-.311f,.81f,.605f,.506f,walnut);
                B(-.057f,.859f,-.566f,.632f,.542f,.053f,ink);
                // Inset bowed glass and a bevel around the CRT.
                for(int i=0;i<21;i++){
                    float x=(i-10)*.027f;
                    float depth=.022f*(1-Sqrt(1-x*x*8));
                    B(x-.057f,.86f,-.605f+depth,.028f,.437f-.023f*Pow(x/.27f,8),.033f,tube,V(0,-x*16,0));
                }
                for(int j=0;j<2;j++){
                    float y=.948f+j*.108f;
                    R(.331f,y,-.571f,.331f,y,-.618f,.044f,ink,16);
                    B(.331f,y,-.618f,.059f,.009f,.007f,enamel,V(0,0,17+j*74));
                }
                for(int j=0;j<12;j++)B(.331f,.645f+j*.018f,-.576f,.095f,.009f,.036f,ink);
                R(0,1.164f,-.191f,0,1.197f,-.191f,.078f,ink,15);
                foreach(int k in new[]{-1,1})R(0,1.19f,-.191f,.317f*k,1.522f+k*.058f,-.226f,.005f,zinc);
                Block(0,.281f,-.313f,1.388f,.56f,.62f);Block(0,.867f,-.31f,.805f,.603f,.56f);
            }
        }
    }
}
