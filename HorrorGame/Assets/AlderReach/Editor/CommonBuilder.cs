using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    // The grassed lots on the approach share one set of period street furniture.
    // Every object is placed from the actual collision grade, including the
    // separate footings on split posts and the eroding earth round the gate.
    public sealed class CommonBuilder
    {
        readonly System.Random rng=new System.Random(0x634a7c);
        readonly Material wood=M("8c7860","wood",.74f),dark=M("50463e","wood",.86f),
            ash=M("796857","bark",.691f),sap=M("b6946a","wood",.68f),black=M("201e1c","metal",.687f,.67f),
            green=M("35574d","metal",.695f,.27f),enamel=M("41534d","paint",.68f,.25f),
            cut=M("615349","concrete",.58f),zinc=M("96988d","metal",.774f,.707f),
            rubber=M("191c1b","plain",.304f),oxide=M("935337","metal",.548f,.385f),
            olive=M("4d5128","grass",.582f),pink=M("bc6d9d","plain",.58f),
            edged=M("798354","paint",.583f),leaf=M("47583b","paint",.63f),
            moss=M("52582e","grass",.642f),slate=M("5f594d","roof",.754f),
            bolt=M("624b37","metal",.521f,.535f);
        float R(float a=0,float b=1)=>Lerp(a,b,(float)rng.NextDouble());
        static Vector3 U(float y)=>Vector3.up*y;
        static Vector3 X(float x)=>Vector3.right*x;
        static Vector3 Z(float z)=>Vector3.forward*z;
        Material press;int fixtures;
        static float Base(float x,float z){
            var hits=Physics.RaycastAll(V(x,15,z),Vector3.down,23,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float y=-12;
            foreach(var hit in hits)if(hit.collider.name.StartsWith("Watershed",StringComparison.Ordinal))y=Max(y,hit.point.y);
            return y< -6?Landscape.Ground(x,z):y;
        }
        void Proxy(Vector3 p,Vector3 size){
            var t=new GameObject("Common • street furniture").transform;
            t.SetParent(Kit.parent,false);
            t.localPosition=Kit.local.MultiplyPoint3x4(p);
            t.localRotation=Kit.local.rotation;
            var c=t.gameObject.AddComponent<BoxCollider>();c.size=size;fixtures++;
        }
        void Visit(string name,float x,float z,float yaw,Action build){
            Group("Common / "+name);Push(V(x,Base(x,z),z),V(0,yaw,0));
            build();Pop();Flush(false);
        }

        void Bench(){
            foreach(int i in new[]{-1,1}){
                float x=.716f*i;
                for(int k=-1;k<=1;k+=2){
                    var pad=V(x,-.04f,.19f*k);
                    Box(pad,U(.152f)+V(.153f,0,.173f),cut);
                    var neck=V(x,.371f,.131f*k);
                    Cone(pad,neck,.041f,.028f,black,10);
                    Box(pad+U(.083f),V(.124f,.019f,.128f),enamel);
                    for(int q=-1;q<=1;q+=2)Rod(pad+V(q*.043f,.083f,0),pad+V(q*.043f,.103f,0),.009f,zinc,6);
                    Rod(neck,V(x,.18f,-k*.116f),.013f,green,8);
                }
                Rod(V(x,.385f,-.256f),V(x,.385f,.245f),.032f,green,9);
                Rod(V(x,.361f,.224f),V(x,1.026f,.35f),.027f,black,12);
                Box(V(x,.625f,-.039f),V(.052f,.034f,.416f),enamel,V(-3,0,0));
                Rod(V(x,.375f,-.186f),V(x,.623f,-.215f),.018f,green,10);
                Rod(V(x,.628f,.163f),V(x,.628f,.268f),.015f,green,8);
            }
            for(int j=0;j<5;j++){
                float z=j*.104f-.214f;
                Box(V(0,.446f,z),V(1.952f+R(-.012f,.012f),.054f,.095f),j==3?dark:wood,V(R(-1,1),R(-.2f,.2f),0));
                foreach(int i in new[]{-1,1})Rod(V(.717f*i,.472f,z),V(.717f*i,.477f,z),.0087f,zinc,7);
            }
            for(int j=0;j<4;j++){
                float y=.55f+.129f*j,z=.201f+.025f*j;
                Box(V(0,y,z),V(1.952f+R(-.02f,.01f),.115f,.049f),j==2?ash:wood,V(11,0,R(-.27f,.27f)));
                for(int i=-1;i<=1;i+=2)Rod(V(.717f*i,y,z-.023f),V(.717f*i,y,z-.029f),.011f,bolt,7);
                for(int i=0;i<8;i++)Box(V(R(-.86f,.86f),y+.056f,z+.009f),V(R(.013f,.113f),R(.004f,.009f),.036f),moss,V(0,R(-4,4),0));
            }
            Proxy(V(0,.239f,0),V(1.94f,.47f,.512f));Proxy(V(0,.708f,.282f),V(1.93f,.568f,.105f));
        }
        void Bin(){
            Rod(U(-.134f),U(.049f),.239f,cut,18);
            Cone(U(.048f),U(.747f),.186f,.234f,black,24);Rod(U(.746f),U(.75f),.226f,rubber,24);
            for(int j=0;j<26;j++){
                float a=2*PI*j/26;var off=V(Cos(a),0,Sin(a));
                Box(off*.23f+U(.41f),V(.044f,.721f,.015f),j%7==0?green:enamel,V(0,90-a*Rad2Deg,0));
                Rod(off*.216f+U(.746f),off*.216f+U(.832f),.0057f,zinc,6);
            }
            foreach(float y in new[]{.087f,.154f,.699f,.752f,.832f}){
                float d=y>.73f?.237f:.246f;
                for(int j=0;j<30;j++){
                    Vector3 Pt(int i)=>V(d*Cos(i*PI/15),y,d*Sin(i*PI/15));
                    Rod(Pt(j),Pt(j+1),.011f,y>.8f?black:green,6);
                }
            }
            Proxy(U(.399f),V(.45f,.838f,.45f));
        }

        void Hydrant(){
            Cone(U(-.147f),U(.183f),.157f,.108f,oxide,17);
            Rod(U(.155f),U(.795f),.114f,green,26);
            for(int k=0;k<2;k++){
                float y=.166f+k*.608f;
                Rod(U(y-.016f),U(y+.023f),.153f,green,26);
                Rod(U(y+.025f),U(y+.033f),.149f,black,26);
                for(int i=0;i<9;i++){
                    var p=V(.134f*Cos(i*PI*2/9),y+.032f,.134f*Sin(i*PI*2/9));
                    Rod(p,p+U(.021f),.0098f,i%3==0?oxide:zinc,6);
                }
            }
            Ball(U(.812f),V(.256f,.226f,.256f),green);
            Rod(U(.887f),U(.942f),.045f,enamel,12);
            Rod(U(.935f),U(.979f),.029f,black,5);
            for(int i=-1;i<=1;i++){
                var v=Quaternion.Euler(0,i*90,0)*Vector3.back;
                var p=U(i==0?.48f:.615f);float rad=i==0?.079f:.058f;
                Cone(p+v*.058f,p+v*.165f,rad*1.27f,rad,green,15);
                Rod(p+v*.156f,p+v*.195f,rad*1.07f,black,15);
                Rod(p+v*.179f,p+v*.216f,rad*1.18f,enamel,12);
                Rod(p+v*.206f,p+v*.247f,rad*.48f,oxide,5);
                Vector3 last=p+v*.211f-U(rad);
                for(int k=1;k<=16;k++){
                    float f=k/16f;var q=p+v*Lerp(.211f,.114f,f)-U(Lerp(rad,.023f,f)+Sin(f*PI)*.155f)+X(.04f*f);
                    var wide=Vector3.Cross(q-last,k%2==0?Vector3.right:Vector3.forward).normalized*.0043f;
                    Rod(last+wide,q+wide,.0028f,zinc,5);Rod(last-wide,q-wide,.0028f,black,5);last=q;
                }
            }
            Proxy(U(.464f),V(.36f,.997f,.36f));
        }

        void News(){
            var paper=M("cfc6ae","paint",.427f);
            foreach(int side in new[]{-1,1}){
                Box(V(.781f*side,1.07f,0),V(.149f,2.54f,.166f),dark);
                Box(V(.781f*side,.113f,0),V(.183f,.256f,.198f),cut);
                Box(V(.781f*side,1.89f,0),V(.114f,.11f,.811f),ash);
                Rod(V(.781f*side,1.69f,0),V(.781f*side,1.85f,-.368f),.037f,dark,6);
                Rod(V(.781f*side,1.69f,0),V(.781f*side,1.85f,.367f),.037f,dark,6);
                foreach(float y in new[]{.675f,1.719f,1.881f})
                    Rod(V(.78f*side,y,-.097f),V(.78f*side,y,-.133f),.019f,black,6);
            }
            for(int j=-4;j<=4;j++)
                Box(V(.158f*j,1.257f,.025f),V(.154f,1.114f,.075f),j%3==0?ash:wood);
            foreach(float y in new[]{.703f,1.806f})Box(V(0,y,-.029f),V(1.58f,.103f,.083f),wood);
            for(int side=-1;side<=1;side+=2){
                Box(V(0,2.083f,side*.224f),V(2.015f,.079f,.586f),dark,V(32*side,0,0));
                for(int j=-5;j<=5;j++)for(int k=0;k<3;k++){
                    var c=V(j*.189f,2.251f-.095f*k,.082f*side+.167f*k*side);
                    Box(c,V(.187f,.034f,.216f),R()>.34f?dark:ash,V(33*side,R(-2,2),0));
                    if(R()<.61f)Box(c+U(.019f),V(R(.068f,.178f),.013f,R(.069f,.213f)),moss,V(33*side,0,0));
                }
            }
            Rod(V(-1.067f,2.31f,0),V(1.067f,2.31f,0),.043f,slate,8);
            for(int j=0;j<10;j++){
                float h=R(.316f,.403f),w=R(.185f,.253f);
                Push(V((j%5-2)*.259f+R(-.016f,.016f),1.02f+(j/5)*.456f+R(-.04f,.047f),-.026f-.0019f*j),V(0,0,R(-7,7)));
                Box(Vector3.zero,V(w+.012f,h+.012f,.006f),paper);
                int id=new[]{26,27,28,29,25,27,29,26,28,24}[j];
                Panel(V(-w*.5f,-h*.5f,-.0046f),V(w*.5f,-h*.5f,-.0046f),V(w*.5f,h*.5f,-.0046f),V(-w*.5f,h*.5f,-.0046f),
                    press,id%8*.125f+.00078f,.0016f,.1234f,.2468f);
                var head=V(0,h*.46f,-.009f);
                Rod(head,head-Z(.004f),.0074f,j%3==0?zinc:oxide,7);
                Pop();
            }
            Proxy(V(0,1.078f,0),V(1.716f,2.25f,.197f));
        }

        void Hedge(Vector3 p,int flowers){
            for(int j=0;j<7;j++){
                var tip=p+V(R(-.41f,.41f),R(.35f,.888f),R(-.418f,.418f));
                Rod(p-U(.052f),tip,.013f,ash,6);
                for(int k=0;k<10;k++){
                    float u=R(.323f,1);
                    var start=Vector3.Lerp(p,tip,u);
                    float a=2*PI*(j*.72f+k*.379f);
                    var direction=V(Cos(a),R(-.4f,.53f),Sin(a));
                    var side=Vector3.Cross(Vector3.up,direction);
                    float d=R(.115f,.298f);var apex=start+direction*d;
                    var lower=Vector3.Lerp(start,apex,.52f)+U(.023f);
                    var wide=side*R(.035f,.068f);
                    var c=R()>.7f?edged:leaf;
                    Tri(start,lower+wide,lower,c);
                    Tri(lower+wide,apex,lower,c);
                    Tri(lower,apex,lower-wide,leaf);
                    Tri(start,lower,lower-wide,leaf);
                }
                if(j>=flowers)continue;
                for(int n=0;n<6;n++){
                    var a=n*.9587f;
                    var bloom=tip+V(Cos(a)*.042f,R(-.03f,.06f),Sin(a)*.042f);
                    for(int l=0;l<5;l++){
                        var outwards=Quaternion.AngleAxis(l*72,Vector3.up)*V(.022f,.014f,0);
                        var wide=Vector3.Cross(outwards,Vector3.up)*.63f;
                        Tri(bloom,bloom+outwards+wide,bloom+outwards-wide,pink);
                    }
                }
            }
        }

        void Field(float x,float from,float to,bool bars,bool gate=false){
            int steps=CeilToInt(Abs(to-from)/2.63f);
            Vector3 prior=default;
            float slope=Sign(to-from);
            for(int i=0;i<=steps;i++){
                float z=Lerp(from,to,i/(float)steps);
                // The southbound highway bends east outside the grid. Keep the
                // pasture boundary on its shoulder through the full curve.
                float bend=x>0&&from<-120 ? Landscape.MainX(z)-Landscape.MainX(from) : 0;
                float px=x+bend+R(-.103f,.111f),h=Base(px,z);
                if(bend>0&&Landscape.RoadMargin(px,z,out _,out _) < 2)
                    throw new InvalidOperationException("Fence overlaps route at "+px+" / "+z);
                Vector3 p=V(px,h,z);
                float height=R(.915f,1.094f);
                var m=i%4==1?dark:ash;
                Box(p+U(.417f),V(.137f,height+.258f,.138f),m,V(R(-2.9f,2.4f),R(-9,9),R(-3.1f,2.2f)));
                if(i%3==0)Box(p+U(.412f+height*.5f+.14f),V(.155f,.022f,.143f),olive,V(R(-2,2),R(-4,4),0));
                if(i>0){
                    if(bars){
                        foreach(float y in new[]{.406f,.817f}){
                            var a=prior+U(y);var b=p+U(y);
                            Cone(a,b,.055f,.049f,i%4==0?dark:wood,6);
                            Rod(b-X(.074f),b+X(.076f),.011f,zinc,6);
                        }
                    }else{
                        for(int k=0;k<3;k++){
                            float y=.284f+k*.289f;
                            float slack=R(.042f,.143f);
                            Vector3 P(float f)=>Vector3.Lerp(prior,p,f)+U(y-Sin(f*PI)*slack)+X(.076f);
                            for(int j=0;j<5;j++)Rod(P(j*.2f),P((j+1)*.2f),.0045f,bolt,5);
                            Rod(p+V(.063f,y-.029f,0),p+V(.081f,y+.015f,0),.0062f,zinc,5);
                        }
                    }
                    if(i%7==1)Rod(prior+U(.74f),Vector3.Lerp(prior,p,.32f),.046f,dark,6);
                    var d=p-prior;
                    Push(.5f*(prior+p)+U(.467f),Quaternion.LookRotation(d).eulerAngles);
                    Proxy(Vector3.zero,V(.206f,1.043f,d.magnitude+.011f));Pop();
                }
                if(bars&&i%4!=0)Hedge(p+X(Sign(x)*.485f),i%2==0?5:3);
                prior=p;
            }
            if(!gate)return;
            Push(prior,V(0,slope>0?0:180,0));
            for(int j=0;j<5;j++){
                float y=.237f+j*.213f;
                Rod(V(0,y,.104f),V(0,y,3.414f),.026f,j==3?bolt:oxide,9);
            }
            foreach(float zz in new[]{.115f,1.751f,3.423f})
                Rod(V(0,.234f,zz),V(0,1.089f,zz),.025f,bolt,10);
            for(int k=0;k<2;k++)
                Rod(V(0,.305f+.661f*k,0),V(0,.305f+.661f*k,.165f),.033f,zinc,9);
            Box(V(0,.487f,3.57f),V(.185f,1.454f,.18f),dark);
            Proxy(V(0,.561f,1.84f),V(.15f,1.109f,3.57f));
            Pop();
        }

        void Run(){
            press=Object.FindObjectsByType<MeshRenderer>().Where(r=>r.name.Contains("Market"))
                .SelectMany(r=>r.sharedMaterials).First(m=>m&&m.name.StartsWith("Alder • letterpress"));
            Visit("slatted seat / west", -11.42f,-56.96f,-87,Bench);
            Visit("street bin / west",-11.2f,-58.635f,-91,Bin);
            Visit("district case",-11.12f,-53.52f,-90,News);
            Visit("painted iron washout",-8.43f,-61.85f,-90,Hydrant);
            Visit("slatted seat / south",9.55f,-91.139f,93,Bench);
            Visit("street bin / south",9.46f,-89.393f,81,Bin);
            Visit("painted iron washout / north",8.2f,122.53f,90,Hydrant);
            Visit("painted iron washout / south",8.1f,-26.74f,90,Hydrant);
            Group("Common / elderberry rail");
            Field(-11.96f,-35.33f,-51.786f,true);
            Field(-12.36f,-60.12f,-73.25f,true);
            Field(10.85f,-37.8f,-56.684f,true);
            Field(11.03f,-59.88f,-72.04f,true);
            Flush(false);
            Group("Common / upper pasture and gates");
            Field(11.215f,-82.12f,-86.24f,false);
            Field(10.65f,-93.38f,-116.17f,false,true);
            Field(-9.11f,-83.65f,-110.37f,false,true);
            Field(-10.24f,-119.86f,-158.33f,false);
            Field(11.75f,-125.21f,-172.37f,false);
            Flush(false);
            Group("Common / stacking offcuts");
            foreach(var site in new[]{V(18.24f,0,-93.6f),V(-18.95f,0,-121.49f)}){
                for(int j=0;j<19;j++){
                    float x=site.x+R(-.771f,.728f),z=site.z+R(-.32f,.32f);
                    Box(V(x,Base(x,z)+.045f+.065f*(j/4),z),V(.101f,.072f,R(1.242f,2.012f)),j%8==0?sap:j%3==0?ash:dark,V(R(-8,7),R(-11,12),R(-21,21)));
                }
            }
            Flush(false);Builder.Status("Roadside common • "+fixtures+" collision proxies, backed seats, cast-iron hydrants, pasture gates, split rail and flowering wood.");
        }
        public static void Build(Transform parent){new CommonBuilder().Run();}
    }
}
