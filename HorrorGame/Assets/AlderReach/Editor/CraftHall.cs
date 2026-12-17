using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class CraftBuilder
    {
        static void Hall()
        {
            Part("04 • Assembly hall / enamel lettering and door glass");
            Plaque("ALDER REACH COMMUNITY HALL",V(-5.772f,3.157f,-2.763f),3.836f,.299f,green,enamel,.15f);
            foreach(int side in signs){
                Face(-5.77f+side*1.091f,1.591f,-.155f,.21f,2.043f,glass);
                float a=-5.77f+side*1.54f;
                B(a,2.713f,-2.417f,.14f,.311f,.021f,iron);
                foreach(float y in new[]{2.617f,2.795f})Nut(V(a,y,-2.432f),-Z,.015f,zinc);
                Beam(V(a,2.414f,-2.315f),V(a,2.901f,-1.781f),.097f,.091f,drift);
            }
            Plaque("MAIN ENTRY",V(-3.698f,2.235f,-.053f),1.123f,.231f,green,enamel,.103f);
            B(-3.696f,1.699f,-.092f,1.09f,.765f,.091f,stain);
            B(-3.696f,1.703f,-.148f,1.006f,.691f,.036f,drift);
            Notice(V(-3.904f,1.706f,-.173f),.379f,.51f,1,"COMMUNITY CALENDAR",paper);
            Notice(V(-3.476f,1.782f,-.174f),.34f,.389f,-2,"HALL HOURS",soft);
            Notice(V(-3.392f,1.53f,-.18f),.319f,.173f,2.5f,"RESERVATIONS",paper);
            Face(-3.697f,1.709f,-.196f,1.043f,.693f,glass,.16f,.81f);
            B(-3.694f,2.09f,-.143f,1.177f,.058f,.252f,iron);
            for(int i=0;i<6;i++){
                float x=-1.497f+i*1.4f;
                Face(x,2.13f,.021f,1.27f,2.84f,glass,.133f*i,1.31f);
                Face(x,.922f,.014f,1.23f,.401f,runoff,.176f*i,.81f);
            }
            HallSides();
            HallBack();
            Parking();
        }
        static void HallSides()
        {
            foreach(int s in signs){
                Part("04 • Assembly hall / "+(s==1?"east":"west")+" sash weights and storm trim");
                Push(V(8*s,0,7),V(0,-90*s,0));
                for(int i=0;i<6;i++){
                    float x=-5.3f+2.12f*i;
                    B(x,3.302f,-.101f,1.527f,.088f,.182f,trim);
                    B(x,3.362f,-.122f,1.617f,.036f,.252f,iron);
                    B(x,1.292f,-.109f,1.313f,.078f,.156f,trim);
                    foreach(int k in signs){
                        B(x+.651f*k,2.315f,-.132f,.093f,1.841f,.063f,trim);
                        B(x+.619f*k,2.315f,-.166f,.026f,1.817f,.027f,drift);
                        Beam(V(x+.47f*k,1.112f,-.045f),V(x+.47f*k,1.327f,-.213f),.069f,.062f,trim);
                        Nut(V(x+.654f*k,1.477f,-.17f),-Z,.009f,zinc);
                        Nut(V(x+.654f*k,3.123f,-.17f),-Z,.009f,zinc);
                    }
                    int raised=(i*3+s+4)%5;
                    var darkGlaze=M("455453","metal",.84f,.27f);
                    // Show the blind and its lift cords between the stile and wet glass.
                    for(int j=0;j<3+raised*2;j++){
                        float y=3.173f-j*.061f;
                        Box(V(x,y,-.156f),V(1.17f,.037f,.012f),j%3==0?darkGlaze:trim,V(11,0,0));
                    }
                    foreach(int t in signs)B(x+.423f*t,2.823f,-.165f,.006f,.735f,.006f,stain);
                    Face(x,2.329f,-.171f,1.187f,1.746f,glass,i*.23f,1.34f);
                    Face(x,1.008f,-.051f,1.523f,.606f,runoff,i*.24f,1.29f);
                    Face(x,3.589f,-.054f,1.756f,.39f,runoff,i*.117f,1.41f);
                }
                B(0,.462f,-.09f,13.948f,.127f,.137f,trim);
                for(int j=0;j<6;j++){
                    B(-5.807f+j*2.229f,.26f,-.104f,.027f,.241f,.027f,stain);
                }
                foreach(int k in signs){
                    float x=k*6.942f;
                    B(x,2.068f,-.075f,.13f,3.838f,.115f,trim);
                    foreach(float y in new[]{.433f,1.882f,3.024f}){
                        float down=k*(k==s?6.72f:6.78f);
                        Bar(down,y,y+.053f,-.13f,.072f,zinc,14);
                        B(down,y+.025f,-.076f,.219f,.051f,.091f,iron);
                    }
                }
                Pop();
            }
            Part("04 • Assembly hall / rain garden returns");
            for(int i=0;i<22;i++){
                float z=.804f+i*.583f;
                float t=.5f+.5f*Sin(.771f*i);
                if(i==8||i==14||i==17)continue;
                Bush(V(8.292f+.119f*t,-.048f,z),.363f+.495f*t);
                Foliage(V(8.617f,.003f,z),.82f,.57f,7);
                if(i%2==0)Lichen(V(8.136f,.006f,z),.124f,.372f,5);
            }
            for(int i=0;i<7;i++)Bush(V(-8.39f,-.027f,10.258f+i*.56f),R(.57f,.986f));
        }
        static void HallBack()
        {
            Part("04 • Assembly hall / rear siding and attic vents");
            Push(V(0,0,14.076f),V(0,180,0));
            var sage=M("7C897C","wood",.69f);var mossGrey=M("758272","wood",.59f);
            for(int i=0;i<33;i++){
                float y=.517f+.18f*i;
                float half=Min(7.989f,(6.423f-y)/.306f);
                if(half<.085f)break;
                Box(V(0,y,-.025f),V(2*half,.185f,.045f),i%4==0?mossGrey:sage,V(-5,0,0));
            }
            B(0,.475f,-.036f,16.061f,.144f,.16f,trim);
            foreach(int s in signs){
                B(s*7.939f,2.143f,-.093f,.164f,3.845f,.136f,trim);
                Beam(V(0,6.354f,-.14f),V(s*7.972f,3.914f,-.14f),.19f,.118f,trim);
                Beam(V(s*7.816f,3.119f,-.131f),V(s*7.816f,3.923f,-.808f),.142f,.138f,trim);
                B(s*1.003f,4.958f,-.093f,1.554f,.904f,.111f,trim);
                B(s*1.003f,4.947f,-.153f,1.401f,.799f,.029f,black);
                for(int j=0;j<10;j++)Box(V(s*1.003f,4.605f+.077f*j,-.197f),V(1.417f,.044f,.106f),trim,V(-27,0,0));
                Face(s*1.003f,4.071f,-.061f,1.521f,.851f,runoff);
                for(int j=0;j<4;j++)Face(s*(1.023f+j*1.974f),.959f,-.068f,1.93f,.917f,runoff,.37f*j,1.33f);
            }
            Part("04 • Assembly hall / locked service bay and power");
            Push(V(3.687f,.16f,-.07f));
            B(0,1.114f,-.033f,1.34f,2.318f,.112f,trim);
            B(0,1.099f,-.101f,1.172f,2.199f,.06f,green);
            B(0,.152f,-.14f,1.096f,.219f,.016f,iron);
            foreach(int s in signs)B(.623f*s,1.109f,-.153f,.076f,2.291f,.079f,iron);
            B(0,2.369f,-.135f,1.552f,.064f,.318f,iron);
            foreach(float h in new[]{.211f,1.064f,1.958f}){
                B(-.547f,h,-.145f,.124f,.094f,.027f,iron);
                Bar(-.579f,h-.083f,h+.083f,-.171f,.015f,zinc);
            }
            Plaque("SERVICE",V(0,1.63f,-.136f),.592f,.193f,enamel,ink,.076f);
            B(.471f,.996f,-.149f,.087f,.276f,.036f,zinc);
            Tube(.018f,iron,V(.463f,1.024f,-.158f),V(.463f,1.024f,-.237f),V(.328f,1.024f,-.237f));
            Sconce(V(0,2.857f,0),212f,3.36f);
            B(0,-.084f,-.411f,1.726f,.168f,.809f,concrete);
            Solid("04 • Rear step",V(0,-.084f,-.411f),V(1.726f,.168f,.809f));
            Face(.041f,.325f,-.157f,1.068f,.284f,runoff);
            Pop();
            Meter(V(-4.596f,1.606f,-.069f),2.207f,-1.812f);
            B(-3.464f,1.391f,-.147f,.767f,1.171f,.194f,iron);
            B(-3.466f,1.397f,-.255f,.716f,1.106f,.034f,zinc);
            B(-3.471f,1.985f,-.216f,.863f,.052f,.344f,iron);
            for(int j=0;j<8;j++)B(-3.465f,.964f+j*.039f,-.279f,.51f,.018f,.024f,iron);
            Plaque("ELECTRICAL",V(-3.468f,1.66f,-.272f),.461f,.142f,ochre,ink,.048f);
            foreach(int s in signs)
                Tube(.024f,iron,V(-3.468f+s*.208f,.919f,-.124f),V(-3.468f+s*.208f,.602f,-.124f),
                    V(-3.622f+s*.129f,.51f,-.124f),V(-3.622f+s*.129f,-.116f,-.124f));
            Tube(.02f,zinc,V(-4.684f,2.553f,-.159f),V(-4.417f,2.879f,-.159f),
                 V(3.354f,2.879f,-.159f),V(3.683f,3.008f,-.135f));
            for(int i=0;i<11;i++)B(-4.188f+.687f*i,2.879f,-.128f,.037f,.09f,.151f,iron);
            Pop();
            Part("04 • Rear court / volunteer ferns and leaf drifts");
            for(int j=0;j<22;j++){
                float x=-7.574f+.713f*j;
                if(Abs(x+3.687f)<1.3f||Abs(x-4.21f)<1.05f)continue;
                Bush(V(x,-.034f,14.368f),R(.553f,1.147f));
                Foliage(V(x,.011f,14.577f),.608f,.504f,11);
            }
        }
        static void YardDrain(float x,float z,float yaw)
        {
            Push(V(x,.022f,z),V(0,yaw,0));
            B(0,0,0,.698f,.012f,.532f,iron);
            B(0,.007f,0,.626f,.011f,.455f,black);
            for(int i=0;i<13;i++)
                B(-.284f+i*.047f,.016f,0,.022f,.016f,.456f,i%4==0?rust:iron);
            foreach(int k in signs){
                B(0,.016f,.083f*k,.615f,.021f,.024f,iron);
                foreach(int t in signs)Nut(V(.321f*t,.009f,.237f*k),Y,.009f,zinc);
            }
            Foliage(V(-.18f,.027f,.221f),.354f,.151f,8);
            Pop();
        }
        static void Parking()
        {
            Part("04 • Civic grounds / heel-safe drains and broken verge");
            YardDrain(-7.735f,-4.212f,0); YardDrain(6.725f,-10.969f,-1.5f);
            YardDrain(-9.127f,11.987f,90); YardDrain(8.681f,12.683f,90);
            Part("04 • Civic grounds / aggregate shoulder");
            var aggregate=M("66605A","gravel",.76f);
            var oldTar=M("595852","asphalt",.71f);
            var mulch=M("494137","dirt",.73f);
            // The entrance sits at x=-0.66, z=-22.7. Leave a full 7.4 m mouth
            // at the end of the approach and grade the other pad edges down.
            void Shoulder(Vector3 a,Vector3 end,Vector3 outside,int count)
            {
                Vector3 prev=a,edge=prev+outside*.271f-Y*.05f,soil=prev+outside*.757f-Y*.431f;
                for(int j=1;j<=count;j++){
                    Vector3 next=Vector3.Lerp(a,end,(float)j/count);
                    var lip=next+outside*R(.144f,.357f)-Y*R(.037f,.109f);
                    var low=next+outside*R(.561f,1.093f)-Y*R(.393f,.582f);
                    Quad(prev,next,lip,edge,j%4==0?oldTar:aggregate);
                    Quad(edge,lip,low,soil,j%4==1?mulch:aggregate);
                    if(j%4==1){
                        var center=next-outside*R(.07f,.232f);
                        Lichen(center+Y*.004f,.14f,.264f,8);
                        Foliage(center+Y*.004f,.397f,.375f,14);
                    }
                    prev=next;edge=lip;soil=low;
                }
            }
            Shoulder(V(-13.5f,0,-23),V(-4.36f,0,-23),-Z,24);
            Shoulder(V(3.04f,0,-23),V(9.5f,0,-23),-Z,18);
            Shoulder(V(-13.5f,0,-23),V(-13.5f,0,15),-X,80);
            Shoulder(V(9.5f,0,-23),V(9.5f,0,15),X,80);
            Shoulder(V(-13.5f,0,15),V(9.5f,0,15),Z,53);
            Flush(true);
            Part("04 • Civic grounds / wayfinding and timber stops");
            // Arrival sign stands beyond the clear road width and shoulder.
            Push(V(-6.483f,0,-20.637f),V(0,22,0));
            Solid("04 • Parking sign",V(0,1.242f,-.031f),V(2.377f,.772f,.157f));
            foreach(int s in signs){
                B(.994f*s,.782f,0,.108f,1.772f,.125f,drift);
                B(.994f*s,.093f,0,.132f,.241f,.162f,iron);
                B(.994f*s,1.681f,0,.142f,.059f,.154f,iron);
                Nut(V(.994f*s,.163f,-.082f),-Z,.016f,zinc);
            }
            Plaque("COMMUNITY HALL",V(0,1.387f,-.062f),2.393f,.441f,green,enamel,.188f);
            Plaque("PARKING",V(0,.989f,-.062f),2.392f,.297f,green,enamel,.142f);
            B(.635f,.997f,-.098f,.349f,.033f,.008f,enamel);
            foreach(int t in signs)Beam(V(.799f,.997f,-.099f),V(.712f,.997f+.07f*t,-.099f),.032f,.009f,enamel);
            B(0,1.632f,-.012f,2.457f,.055f,.326f,stain);
            Lichen(V(-.653f,1.662f,-.039f),.401f,.117f,16);
            for(int i=0;i<4;i++)Bush(V(-1.127f+R(-.436f,.521f),-.038f,.245f+R(-.29f,.36f)),R(.37f,.78f));
            Pop();
            for(int i=0;i<6;i++){
                float z=-17.523f+i*3.245f;
                Push(V(-12.519f,0,z),V(0,-90+R(-2,2),0));
                Solid("04 • Timber stop "+i,V(0,.088f,0),V(2.987f,.16f,.197f));
                B(0,.088f,0,2.987f,.16f,.197f,drift);
                foreach(int s in signs){
                    B(s*1.021f,.178f,0,.076f,.019f,.201f,iron);
                    Nut(V(s*1.021f,.188f,.004f),Y,.022f,rust);
                }
                Lichen(V(-.683f,.167f,.017f),.46f,.049f,11);
                Foliage(V(.227f,.007f,-.177f),2.014f,.171f,26);
                Pop();
            }
            for(int j=0;j<8;j++){
                float z=-18.18f+1.736f*j;
                Foliage(V(8.732f,.015f,z),1.287f,.838f,18);
            }
        }
    }
}
