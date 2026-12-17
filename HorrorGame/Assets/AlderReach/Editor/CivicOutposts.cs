using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class CivicFinish
    {
        void Lookout()
        {
            // The outside shingle work and every window opening are retained. Match the
            // lookout's interior T&G lining: vertical boards beside the stove, horizontal over the cot.
            Push(V(-5.929f,.02f,-.684f),V(0,-90,0));
            for(int i=0;i<34;i++){
                float x=(i-16.5f)*.16f;
                Upright(x,1.346f,-.001f,.158f,2.286f,.023f,R(0,1)>.42f?firDeep:oak);
                B(x-.071f,1.34f,-.014f,.006f,2.28f,.006f,mahogany);
            }
            B(0,2.483f,-.031f,5.43f,.106f,.059f,mahogany);
            Mark(0,.002f,-.176f,5.37f,.308f,edge);
            Face(0,.48f,-.018f,5.381f,.543f,edge);
            Pop();
            Push(V(-3.635f,.02f,-3.426f),V(0,180,0));
            for(int i=0;i<15;i++){
                float y=.277f+.154f*i;
                B(0,y,-.001f,4.565f,.152f,.021f,R(0,1)>.42f?firDeep:oak);
                for(int j=0;j<6;j++)Rivet(-2.087f+j*.831f,y+.047f,-.012f,.0037f);
            }
            B(0,2.527f,-.034f,4.561f,.098f,.077f,oak);
            Mark(0,.002f,-.22f,4.561f,.404f,edge);
            Face(0,.493f,-.015f,4.561f,.559f,edge);
            B(.135f,1.449f,-.047f,.967f,.097f,.043f,oak);
            for(int i=-2;i<=2;i++){
                float x=.135f+i*.189f;
                Z(x,1.442f,-.064f,.08f,.011f,brass);
                Y(x,1.437f,-.144f,.047f,.009f,brass);
            }
            Pop();
            Push(V(-3.28f,.022f,2.04f));
            for(int i=-1;i<=1;i+=2){
                float x=i*1.586f;
                B(x,1.556f,-.034f,.107f,1.581f,.079f,mahogany);
                B(x,1.556f,-.079f,.049f,1.57f,.018f,oak);
                Rivet(x,.911f,-.089f,.008f);
                Rivet(x,2.21f,-.089f,.008f);
            }
            B(0,.807f,-.016f,3.361f,.067f,.103f,oak);
            B(0,2.185f,-.036f,3.339f,.033f,.067f,oak);
            B(0,2.417f,-.027f,3.508f,.117f,.107f,mahogany);
            Pop();
            // A real weight of drawers below the existing observation desk.
            Push(V(-2.871f,.019f,1.592f));
            Mark(0,.003f,-.068f,2.316f,1.013f,contact);
            for(int i=-1;i<=1;i+=2){
                float x=i*.604f;
                B(x,.371f,-.013f,.392f,.661f,.61f,mahogany);
                B(x,.126f,-.327f,.389f,.064f,.042f,oak);
                for(int j=0;j<3;j++){
                    float y=.216f+j*.161f;
                    B(x,y,-.332f,.379f,.153f,.029f,j==1?pine:oak);
                    B(x,y+.021f,-.35f,.127f,.035f,.009f,mahogany);
                    for(int k=-1;k<=1;k+=2)Z(x+.055f*k,y+.023f,-.353f,.032f,.008f,brass);
                    X(x-.059f,y+.023f,-.383f,.117f,.008f,brass);
                    Z(x,y-.033f,-.348f,.005f,.008f,carbon);
                }
                Mark(x,.002f,0,.685f,.927f,contact);
            }
            B(0,.728f,-.365f,1.773f,.021f,.024f,mahogany);
            X(-.866f,.759f,-.369f,1.732f,.007f,pine);
            Mark(-.173f,.779f,.01f,1.011f,.669f,soft);
            PencilCup(-.746f,.778f,.196f);
            SurveyLamp(.396f,.778f,.235f);
            Pop();
            Mark(-4.258f,.021f,1.445f,.831f,.899f,soft);
            Mark(-2.596f,.022f,.801f,.859f,.838f,soft);
            // Floor rug woven edge, needlepoint along the diamonds, uneven fringe.
            Push(V(-3.565f,.03f,-.764f));
            for(int k=-1;k<=1;k+=2){
                for(int i=0;i<31;i++)
                    B(k*.637f,.002f,-.82f+i*.054f,.027f,.001f,.027f,i%3==0?tweed:burlap,45);
                for(int i=0;i<41;i++){
                    float x=-.774f+.038f*i;
                    Rod(V(x,-.004f,1.048f*k),V(x+R(-.011f,.012f),-.007f,k*R(1.073f,1.109f)),.002f,burlap,5);
                }
            }
            for(int j=-2;j<=2;j++)
                B(0,.005f,.329f*j,.079f,.001f,.079f,j%2==0?leather:burlap,45);
            Pop();
            Mark(-4.027f,.022f,-2.846f,2.759f,1.456f,contact);
            Push(V(-4.027f,.019f,-2.846f));
            for(int i=-1;i<=1;i+=2){
                float x=i*1.059f;
                for(int s=-1;s<=1;s+=2){
                    float z=s*.454f;
                    Mark(x,.002f,z,.261f,.261f,contact);
                    Z(x,.316f,z+.041f,.082f,.013f,brass,6);
                    Z(x,.648f,z+.041f,.082f,.012f,brass,6);
                }
            }
            // A turned-back cotton edge along the foot of the plaid blanket.
            Vector3 Hem(int i,int j){
                float t=i/56f;
                return V(-.589f+.01f*Sin(t*18.9f)+.035f*j,.515f+.007f*Cos(t*17f)+.015f*j-.191f*Pow(Abs(2*t-1),15),.987f*(t-.5f));
            }
            for(int i=0;i<56;i++)Quad(Hem(i,0),Hem(i+1,0),Hem(i+1,1),Hem(i,1),paper);
            Pop();
            Change("Lookout / seasoned cordwood, stove and fittings",.08f);
            Push(V(-4.92f,.019f,.461f));
            Mark(0,.003f,-.135f,1.576f,1.662f,contact);
            Mark(0,.047f,-.084f,1.109f,.992f,contact);
            for(int i=-1;i<=1;i+=2){
                float x=.598f*i;
                B(x,.03f,-.135f,.033f,.059f,1.248f,steel);
                B(0,.028f,-.135f+.612f*i,1.163f,.055f,.035f,steel);
                for(int j=0;j<4;j++)Y(x,.06f,-.684f+j*.349f,.006f,.01f,carbon,6);
                B(.273f*i,.548f,-.391f,.026f,.327f,.014f,carbon);
                X(-.287f,.551f+.159f*i,-.391f,.574f,.011f,steel);
                Y(-.313f,.551f+i*.13f-.044f,-.372f,.088f,.019f,steel);
            }
            Z(-.198f,.306f,-.318f,.039f,.049f,carbon,18);
            Z(-.198f,.306f,-.357f,.017f,.013f,brass);
            X(-.211f,.306f,-.372f,.074f,.006f,brass);
            for(int j=0;j<7;j++)B(.035f+.033f*j,.31f,-.32f,.021f,.054f,.008f,rubber);
            Y(0,1.111f,0,.026f,.115f,steel,22);
            X(.106f,1.124f,0,.128f,.009f,brass);
            X(.207f,1.124f,0,.07f,.017f,mahogany);
            for(int k=0;k<3;k++)Y(0,1.555f+.674f*k,0,.01f,.122f,steel,24);
            var embers=Glow("f6a449",54);
            for(int i=0;i<24;i++){
                float x=R(-.204f,.227f),y=R(.425f,.476f);
                Box(V(x,y,-.409f),V(R(.018f,.051f),R(.004f,.015f),.007f),i%3==1?rust:embers,V(0,0,R(-39,48)));
            }
            Pop();
            // Fit this narrow crate to the space behind the hearth footprint and beside the shelf.
            Push(V(-5.717f,.019f,-.331f),V(0,-91,0));
            Mark(0,.003f,0,.957f,.544f,contact);
            B(0,.018f,0,.613f,.035f,.347f,mahogany);
            for(int s=-1;s<=1;s+=2){
                B(.291f*s,.152f,0,.023f,.282f,.348f,oak);
                for(int j=0;j<3;j++)
                    B(0,.072f+j*.086f,.164f*s,.569f,.074f,.018f,j==2?oak:pine);
                for(int j=0;j<3;j++)Rivet(.26f*s,.072f+j*.086f,-.174f,.006f);
            }
            for(int i=0;i<11;i++){
                float x=(i%4-1.5f)*.13f,y=.101f+(i/4)*.109f;
                float p=R(.044f,.068f),z=R(.108f,.132f);
                Push(V(x,y,z),V(R(-6,6),R(-4,4),R(-8,6)));
                Z(0,0,0,z*2,p,mahogany,8);
                Z(0,0,-2*z,.001f,.87f*p,ply,8);
                if(i>=7)Arc(V(0,0,-2*z-.0012f),p*.49f,.001f,oak,25,266,8);
                Pop();
            }
            Pop();
            Change("Lookout / spare supplies and ledger stock");
            Push(V(-5.93f,.02f,-1.407f),V(0,-90,0));
            Mark(0,.002f,-.212f,1.682f,.571f,contact);
            for(int j=0;j<4;j++){
                float h=.366f+.429f*j;
                B(0,h-.002f,-.369f,1.314f,.028f,.018f,mahogany);
                Mark(0,h+.02f,-.154f,1.279f,.26f,edge);
                for(int i=-1;i<=1;i+=2)Rivet(i*.624f,h,-.379f,.007f);
                if(j%2==1)continue;
                Ream(.401f,h+.02f,-.171f,R(-7,9),.295f,.237f,7+j*3,"LOG");
                for(int k=0;k<3;k++){
                    float x=-.464f+k*.301f;
                    B(x,h+.094f,-.244f,.077f,.068f,.004f,paper);
                    Text(k==0?"TEA":k==1?"SALT":"COFFEE",V(x,h+.095f,-.247f),.015f,ink);
                }
            }
            B(0,1.995f,-.162f,1.346f,.058f,.399f,mahogany);
            B(-.197f,.111f,-.196f,.641f,.211f,.284f,leather);
            B(-.197f,.216f,-.196f,.664f,.05f,.293f,oak);
            B(-.197f,.122f,-.344f,.162f,.055f,.012f,brass);
            Text("WINTER",V(-.197f,.123f,-.353f),.027f,ink);
            Pop();
        }

        void SurveyLamp(float x,float y,float z)
        {
            // A shaded brass desk lamp in the spill from the existing side light.
            Push(V(x,y,z));
            Mark(0,.001f,0,.219f,.246f,soft);
            Y(0,.001f,0,.011f,.084f,carbon,28);
            Y(0,.011f,0,.009f,.082f,brass,28);
            Cone(V(0,.02f,0),V(0,.051f,0),.079f,.039f,brass,28);
            Y(0,.051f,0,.019f,.038f,carbon);
            Y(0,.07f,0,.014f,.033f,brass);
            Y(0,.084f,0,.183f,.018f,brass,18);
            for(int i=0;i<3;i++)Y(0,.112f+i*.063f,0,.008f,.022f,copper,18);
            Cone(V(0,.25f,0),V(0,.286f,0),.027f,.046f,brass,18);
            Y(0,.285f,0,.043f,.048f,carbon,18);
            Y(0,.325f,0,.011f,.048f,brass,20);
            Ball(V(0,.377f,0),V(.083f,.138f,.083f),Glow("ffdba3",113));
            var shade=Glow("eacc98",34);
            Vector3 Profile(int j,int k){
                float a=j*Circle/80;
                float r=(k==0?.165f:.077f)+(j%2==0?.003f:-.003f);
                return V(r*Cos(a),.294f+k*.177f,r*Sin(a));
            }
            for(int i=0;i<80;i++){
                Quad(Profile(i,0),Profile(i+1,0),Profile(i+1,1),Profile(i,1),shade);
                if(i%10==0)Rod(Profile(i,0),Profile(i,1),.002f,brass,5);
            }
            for(int k=0;k<2;k++){
                Push(V(0,.294f+.177f*k,0),V(90,0,0));
                Arc(Vector3.zero,k==0?.165f:.077f,.004f,leather,0,360,38);
                Pop();
            }
            for(int i=-1;i<=1;i+=2){
                Curve(V(.036f*i,.302f,0),V(.103f*i,.385f,0),V(.074f*i,.451f,0),V(0,.47f,0),.003f,brass,10);
            }
            Y(0,.453f,0,.041f,.011f,brass);
            Y(.045f,.183f,-.034f,.121f,.0018f,brass,6);
            Y(.045f,.179f,-.034f,.019f,.006f,mahogany,9);
            Curve(V(.065f,.007f,.032f),V(.138f,.004f,.119f),V(.347f,.007f,.107f),V(.445f,.006f,.146f),.004f,rubber);
            Curve(V(.445f,.006f,.146f),V(.486f,.006f,.174f),V(.442f,-.226f,.185f),V(.405f,-.561f,.193f),.004f,rubber);
            Curve(V(.405f,-.561f,.193f),V(.402f,-.696f,.217f),V(.39f,-.667f,.379f),V(.393f,-.531f,.409f),.004f,rubber);
            B(.393f,-.531f,.439f,.08f,.119f,.017f,porcelain);
            Z(.393f,-.531f,.437f,.029f,.019f,rubber,8);
            Pop();
        }

        void Herbarium()
        {
            // The existing pot sits between the roof joists. Let the newer fronds hang over
            // the bookcase into the light instead of extending farther into the ceiling.
            Push(V(-2.012f,.017f,-1.921f),V(0,-90,0));
            Push(V(.042f,2.287f,-.011f));
            Y(0,-.021f,0,.021f,.159f,copper,24);
            Y(0,-.001f,0,.003f,.143f,leather,24);
            var green=M("607740","paint",.35f);
            var dark=M("455f37","paint",.361f);
            var light=M("86954a","paint",.307f);
            for(int k=0;k<9;k++){
                float a=-.366f-k*.316f;
                float len=.261f+.146f*Abs(Sin(k*2.32f));
                float drop=.104f+.096f*Abs(Cos(k*2.1f));
                var dir=V(Cos(a),0,Sin(a));
                var axis=V(-Sin(a),0,Cos(a));
                Vector3 Vine(float t)=>dir*(t*len)+V(0,.113f*Sin(t*PI)-drop*t*t,0)+axis*(.017f*Sin(7*t));
                for(int j=0;j<14;j++){
                    float t=j/14f;
                    Rod(Vine(t),Vine((j+1)/14f),.0019f,dark,5);
                    if(j<2)continue;
                    for(int side=-1;side<=1;side+=2){
                        float radius=.036f+.035f*Sin(PI*t);
                        var root=Vine(t+.015f*side);
                        var tip=root+axis*(radius*side)+dir*.031f+V(0,-.007f*t,0);
                        var m=(root+tip)*.5f;
                        var q=m+V(0,.007f,0);
                        var colour=(j+k)%7==3?light:k%3==0?dark:green;
                        Tri(root,m+dir*.012f,q,colour);
                        Tri(q,m+dir*.012f,tip,colour);
                        Tri(root,q,m-dir*.012f,colour);
                        Tri(q,tip,m-dir*.012f,colour);
                    }
                }
            }
            Pop();Pop();
        }

        void PencilCup(float x,float y,float z)
        {
            Mark(x,y+.001f,z,.221f,.211f,soft);
            Y(x,y,z,.127f,.058f,steel,16);
            Y(x,y+.12f,z,.011f,.06f,brass,16);
            Y(x,y+.131f,z,.001f,.054f,ink,16);
            for(int i=0;i<9;i++){
                float a=i*Circle/9;
                var start=V(x+.024f*Cos(a),y+.112f,z+.024f*Sin(a));
                var end=V(x+.071f*Cos(a),y+R(.169f,.26f),z+.071f*Sin(a));
                Rod(start,end,.0045f,i%3==0?red:i%3==1?ochre:indigo,6);
                Cone(end,end+(end-start)*.135f,.004f,.0008f,ply,6);
            }
        }
        void Ranger()
        {
            Mark(.48f,.022f,-.599f,2.949f,1.231f,contact);
            Mark(-.125f,.022f,-1.504f,.842f,.811f,soft);
            Mark(-2.002f,.022f,-1.921f,.674f,1.017f,contact);
            Herbarium();
            for(int i=0;i<2;i++){
                float x=i==0?-.327f:1.296f;
                Mark(x,.023f,-.674f,.851f,1.014f,contact);
                for(int j=0;j<3;j++){
                    float y=.185f+j*.216f;
                    Text((i==0?"A":"B")+(j+1),V(x,y-.029f,-1.044f),.014f,ink);
                    Face(x,y-.019f,-1.026f,.449f,.153f,streak);
                    Rivet(x+.207f,y-.072f,-1.027f,.005f);
                    Rivet(x-.207f,y-.072f,-1.027f,.005f);
                }
                Z(x+.17f,.637f,-1.026f,.008f,.017f,steel);
                B(x+.17f,.637f,-1.035f,.004f,.019f,.003f,ink);
            }
            X(-.6f,.787f,-1.081f,2.152f,.004f,brass);
            // No objects or decals above the interactive map.
            Mark(-.373f,.814f,-.321f,.431f,.397f,contact);
            Mark(1.061f,.814f,-.83f,.414f,.311f,contact);
            Mark(1.23f,.814f,-.468f,.527f,.491f,stain);
            Ream(-.403f,.813f,-.762f,-9,.234f,.279f,3,"RADIO LOG");
            X(-.515f,.816f,-.99f,.211f,.005f,ochre,6);
            Y(1.416f,.813f,-.62f,.032f,.046f,brass);
            Y(1.416f,.845f,-.62f,.009f,.044f,enamel);
            for(int j=0;j<5;j++)B(1.416f,.854f,-.62f+(j-2)*.009f,.052f,.001f,.002f,cream);
            // Staggered pigeonhole fills. Keep hand-numbered indices visible.
            Push(V(.362f,0,-4.567f),V(0,180,0));
            Face(-.293f,1.231f,-.011f,1.773f,.384f,edge);
            Mark(0,.023f,-.296f,4.154f,.567f,edge);
            for(int k=0;k<4;k++)for(int row=0;row<2;row++){
                int count=(k+row*2+2)%5;
                float x=-.921f+k*.369f,y=1.398f+.266f*row;
                Ream(x,y+(count==0?.006f:count*.039f+.002f),-.126f,R(-5,3),.251f,.194f,5,"DISPATCH");
            }
            Ream(-.358f,1.05f,-.164f,4,.294f,.207f,19,"DISTRICT");
            Ream(-.79f,1.05f,-.148f,-3,.308f,.24f,7,"APPEALS");
            for(int j=-1;j<=1;j+=2){
                float x=-.358f+.096f*j;
                B(x,1.108f,-.161f,.017f,.113f,.221f,burlap);
                B(x,1.108f,-.275f,.016f,.113f,.009f,leather);
            }
            Oilskin(1.786f,1.716f,-.183f,.893f,M("b4843d","paint",.274f));
            Pop();
            Change("District / field kit details, slicker and bedroll");
            Push(V(-2.161f,.019f,-3.465f),V(0,-90,0));
            Mark(0,.003f,-.198f,1.972f,.682f,contact);
            Oilskin(.011f,1.837f,-.174f,.94f,tweed);
            for(int j=-1;j<=1;j+=2){
                float x=.493f*j;
                Face(x,1.322f,-.359f,.351f,.203f,stain);
                for(int s=-1;s<=1;s+=2){
                    float a=x+.116f*s;
                    // Straps cross the rounded flap to the stock brass hasps.
                    Curve(V(a,1.664f,-.245f),V(a,1.619f,-.309f),V(a,1.535f,-.334f),V(a,1.379f,-.381f),.013f,leather,10);
                    B(a,1.296f,-.374f,.032f,.119f,.013f,leather);
                    B(a,1.366f,-.384f,.036f,.028f,.004f,leather);
                    X(a-.021f,1.364f,-.388f,.042f,.004f,brass);
                    Rivet(a,1.268f,-.382f,.005f);
                    for(int k=0;k<13;k++)B(x+.164f*s,1.235f+k*.014f,-.359f,.002f,.008f,.002f,burlap);
                }
                B(x,1.336f,-.364f,.116f,.06f,.012f,burlap);
                Text("AR",V(x,1.337f,-.371f),.03f,ink);
                B(x,1.18f,-.298f,.397f,.094f,.014f,leather);
                for(int t=0;t<7;t++)B(x-.132f+.044f*t,1.162f,-.309f,.02f,.009f,.007f,carbon);
            }
            for(int i=0;i<4;i++){
                float x=-.56f+.178f*i;
                Y(x,.679f,-.164f,.016f,.077f,rubber);
                Y(x,.612f,-.164f,.012f,.073f,carbon);
                B(x,.722f,-.245f,.062f,.035f,.007f,older);
                B(x,.724f,-.25f,.043f,.003f,.002f,ink);
                Mark(x,.397f,-.165f,.197f,.351f,contact);
            }
            Push(V(.458f,.525f,-.181f));
            Mark(0,-.128f,.017f,.741f,.343f,contact);
            X(-.31f,0,0,.617f,.129f,indigo,22);
            X(-.285f,-.022f,-.036f,.569f,.102f,tweed,17);
            for(int i=-1;i<=1;i+=2){
                float x=i*.182f;
                X(x-.022f,0,0,.044f,.142f,leather,21);
                B(x,.015f,-.144f,.057f,.048f,.012f,brass);
                B(x,.015f,-.152f,.039f,.032f,.009f,leather);
                Rivet(x,.018f,-.159f,.007f);
            }
            Curve(V(-.182f,.135f,0),V(-.157f,.199f,0),V(.166f,.198f,0),V(.182f,.136f,0),.011f,leather);
            Pop();Pop();
        }
        // Cut the cloth as a closed elliptical tube with a tapered neck and a rippled lower hem.
        void Oilskin(float x,float y,float z,float length,Material cloth)
        {
            Push(V(x,y,z));
            Vector3 Point(int i,int j){
                float a=i*Circle/42,t=j/20f;
                float w=Lerp(.022f,.142f,Clamp01(t*6.31f))+.014f*t+.019f*Sin(t*7);
                float pleat=.962f+.133f*Sin(8*a+t*3.27f)+.107f*Cos(6*a-t*3.16f)+.061f*Cos(4*a+t*24);
                float drape=.018f*Sin(13*a+t*8)+.016f*Sin(6*a+t*5)+.009f*Sin(a-t*25);
                return V(w*Cos(a)*pleat+.023f*Sin(t*4f),-t*length+drape*SmoothStep(0,1,t),w*.609f*Sin(a)*pleat);
            }
            for(int i=0;i<42;i++)for(int j=0;j<20;j++)
                Quad(Point(i,j),Point(i+1,j),Point(i+1,j+1),Point(i,j+1),cloth);
            for(int j=3;j<20;j++)Rod(Point(31,j),Point(31,j+1),.006f,leather,6);
            for(int j=4;j<19;j+=3)Rod(Point(31,j),Point(31,j)-V(0,0,.011f),.008f,brass,8);
            for(int i=-1;i<=1;i+=2){
                Vector3 Arm(int j,int k){
                    float a=j*Circle/16f,t=k/12f;
                    float w=Lerp(.071f,.044f,t)+.004f*Sin(39*t+2*a);
                    float pull=i==1?.036f:.006f;
                    return V(i*(.107f+.079f*t-.043f*t*t)+w*Cos(a),-length*(.158f+t*(.536f+pull)),-.031f-.067f*t+w*Sin(a)-.016f*Sin(7*t));
                }
                for(int j=0;j<16;j++)for(int k=0;k<12;k++)
                    Quad(Arm(j,k),Arm(j+1,k),Arm(j+1,k+1),Arm(j,k+1),k==11?leather:cloth);
                for(int j=0;j<10;j++)Rod(Arm(12,j),Arm(12,j+1),.0023f,leather,5);
                for(int k=0;k<6;k++)Rod(Point(i==1?33:29,k+2),Point(i==1?32:30,k+3),.004f,cloth,6);
            }
            Arc(V(0,-.02f,0),.028f,.007f,leather,10,183,9);
            Arc(V(0,-.099f,-.06f),.067f,.019f,cloth,17,165,16);
            Curve(V(-.051f,-.061f,-.074f),V(-.122f,-.123f,-.088f),V(-.038f,-.134f,-.125f),V(.018f,-.223f,-.111f),.013f,cloth,12);
            Curve(V(.053f,-.063f,-.066f),V(.079f,-.112f,-.074f),V(.052f,-.132f,-.116f),V(.019f,-.224f,-.111f),.013f,cloth,12);
            Pop();
        }
    }
}