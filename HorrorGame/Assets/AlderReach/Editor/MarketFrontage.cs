using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        public void Frontage()
        {
            Layer("glazing • beads and trickles across the arcade");
            foreach(Vector2 range in new[]{new Vector2(3.405f,7.498f),new Vector2(9.043f,15.121f),new Vector2(15.61f,22.705f)}){
                int count=range.x<5?2:3;
                float w=(range.y-range.x)/count;
                for(int i=0;i<count;i++)
                    Pane(9.991f,1.815f,range.x+(i+.5f)*w,w-.052f,2.105f,90,F(0,1));
            }
            End(49);
            Layer("storm sills • varnished boarding and black glazing gaskets");
            foreach(Vector2 range in new[]{new Vector2(3.405f,7.498f),new Vector2(9.043f,15.121f),new Vector2(15.61f,22.705f)}){
                int count=range.x<5?2:3;
                float w=(range.y-range.x);
                float middle=(range.x+range.y)*.5f;
                Push(V(9.909f,0,middle),V(0,90,0));
                B(0,.456f,0,w,.41f,.016f,umber);
                for(int k=0;k<FloorToInt(w/.138f);k++)
                    B(-w*.5f+.072f+.138f*k,.459f,-.014f,.133f,.406f,.017f,
                      Pick(5)==0?faded:Pick(3)==0?umber:timber);
                B(0,.682f,-.021f,w,.056f,.067f,enamel);
                B(0,.725f,-.023f,w,.024f,.092f,iron,-5);
                B(0,.729f,-.07f,w,.027f,.006f,nickel);
                B(0,.252f,-.012f,w,.029f,.051f,enamel);
                for(int i=0;i<count;i++){
                    float center=-w*.5f+(i+.5f)*w/count;
                    foreach(int sign in Both){
                        float x=center+sign*(w/count*.5f-.037f);
                        B(x,1.816f,.067f,.018f,2.12f,.027f,rubber);
                        B(x,1.816f,.063f,.005f,2.121f,.018f,enamel);
                        B(center,1.815f+sign*1.045f,.059f,w/count-.052f,.016f,.03f,rubber);
                    }
                }
                Pop();
            }
            // Original door panels and hinge sweep remain untouched. Posted trading hours are
            // fixed to the adjacent light, clear of the passage in both directions.
            Push(V(9.962f,1.62f,7.148f),V(0,90,0));
            B(0,0,0,.43f,.318f,.012f,iron);
            B(0,0,-.01f,.409f,.302f,.012f,paper);
            B(0,.097f,-.018f,.394f,.086f,.006f,enamel);
            Text("ALDER MARKET",V(0,.096f,-.023f),.037f,paper);
            Text("MON  -  SAT",V(0,.008f,-.02f),.025f,iron);
            Text("7 AM   -   8 PM",V(0,-.043f,-.02f),.025f,iron);
            Text("SUN    8 - 5",V(0,-.102f,-.02f),.024f,burgundy);
            foreach(int sign in Both)R(sign*.165f,.155f,0,0,.275f,.008f,.003f,iron);
            R(0,.277f,.008f,0,.277f,.032f,.014f,galvanized);
            Pop();
            End();

            Layer("canvas arcade • double-stitched ribs, brass eyelets, wet drip edge");
            for(int i=0;i<=100;i++){
                float z=3.0925f+i*.199f;
                float a=8.411f,b=9.937f;
                Rod(V(a,2.744f,z),V(b,3.165f,z),.0048f,i%2==0?enamel:faded,5);
                R(8.394f,2.572f,z,8.394f,2.735f,z,.0037f,umber,5);
                if(i%3==0){
                    R(8.401f,2.582f,z+.09f,8.386f,2.582f,z+.09f,.008f,brass);
                    R(8.386f,2.582f,z+.09f,8.384f,2.582f,z+.09f,.004f,iron);
                }
                // Sewn-in cord follows each lobe of the scalloped hem.
                var m=i%2==0?enamel:timber;
                if(i<100){
                    Tube(.0038f,m,V(8.394f,2.565f,z),V(8.394f,2.517f,z+.034f),
                         V(8.394f,2.516f,z+.165f),V(8.394f,2.564f,z+.199f));
                    if(i%11==1){
                        for(int k=0;k<3;k++){
                            float zz=z+F(.04f,.151f);
                            Ball(V(8.395f,2.509f,zz),V(.005f,F(.011f,.019f),.006f),nickel);
                        }
                    }
                }
            }
            for(float z=3.16f;z<=23.15f;z+=3.3f){
                B(9.886f,2.963f,z,.146f,.272f,.062f,iron);
                R(8.445f,2.699f,z-.041f,8.445f,2.699f,z+.041f,.046f,galvanized);
                R(8.445f,2.699f,z+.04f,8.445f,2.699f,z+.049f,.024f,brass,6);
                Tube(.011f,galvanized,V(9.822f,2.885f,z),V(9.219f,2.822f,z),V(8.454f,2.694f,z));
                R(9.831f,2.931f,z-.075f,9.831f,2.931f,z+.072f,.019f,nickel,6);
            }
            for(int i=0;i<132;i++){
                float z=1.923f+.183f*i;
                if(i%4==2) R(9.779f,4.016f,z,9.765f,4.016f,z,.008f,galvanized);
                if(i%5==1){
                    float len=F(.066f,.36f);
                    Tri(V(9.778f,4.079f,z+.02f),V(9.778f,4.079f,z+.044f),V(9.778f,4.079f-len,z+.03f),moulding);
                }
            }
            for(int i=0;i<7;i++){
                float z=2.135f+3.878f*i;
                B(9.737f,4.11f,z,.056f,.074f,.047f,iron);
                B(9.699f,4.082f,z,.017f,.032f,.043f,galvanized);
            }
            End(53);
            NewsAndProduce();
        }

        void NewsAndProduce()
        {
            Layer("coin boxes • county weeklies under chipped enamel");
            for(int j=0;j<3;j++){
                float z=21.25f+j*.587f;
                var m=j==0?M("305272","metal",.49f,.31f):j==1?burgundy:yellow;
                Push(V(8.581f,.14f,z),V(0,90,0));
                B(0,.499f,0,.507f,.985f,.416f,m);
                B(0,.047f,0,.527f,.085f,.434f,iron);
                B(0,.983f,0,.522f,.032f,.452f,m);
                B(0,.698f,-.218f,.455f,.48f,.021f,iron);
                B(0,.698f,-.237f,.424f,.451f,.021f,m);
                B(0,.684f,-.25f,.361f,.392f,.014f,black);
                Card(j==1?27:26,0,.69f,-.259f,.299f,.339f);
                B(0,.682f,-.266f,.348f,.375f,.006f,Glass("a4b6b0",.16f));
                B(-.082f,1.068f,.002f,.283f,.156f,.292f,m);
                B(-.091f,1.067f,-.154f,.197f,.105f,.021f,galvanized);
                B(-.083f,1.074f,-.167f,.018f,.071f,.013f,black);
                foreach(int sign in Both){
                    Stud(-.091f+sign*.074f,1.068f,-.165f,nickel,.006f);
                    B(sign*.164f,.295f,-.212f,.011f,.19f,.011f,iron);
                    R(sign*.122f,.922f,-.229f,sign*.122f,.922f,-.287f,.009f,nickel);
                }
                R(-.124f,.922f,-.287f,.124f,.922f,-.287f,.011f,nickel);
                B(.149f,1.064f,-.079f,.147f,.104f,.018f,paper);
                Text("35c",V(.149f,1.067f,-.093f),.042f,iron);
                for(int k=0;k<51;k++){
                    float x=F(-.246f,.236f),y=.073f+F(0,.146f);
                    Tri(V(x,y,-.213f),V(x+.011f,y,-.214f),V(x+.003f,y+F(.006f,.062f),-.215f),k%4==1?galvanized:patina);
                }
                if(j==2)Solid("Coin paper dispenser",V(0,.52f,0),V(.52f,1.04f,.438f));
                Pop();
            }
            // The existing locker is dressed with actual hinges, louvers, screws and a latch.
            Push(V(9.106f,.14f,2.651f),V(0,90,0));
            foreach(int sign in Both){
                foreach(float y in new[]{.297f,.833f}){
                    B(sign*.482f,y,0,.077f,.069f,.019f,galvanized);
                    R(sign*.504f,y-.047f,-.013f,sign*.504f,y+.047f,-.013f,.013f,nickel);
                    Stud(sign*.463f,y,-.013f,iron,.006f);
                }
                B(sign*.258f,.218f,-.016f,.335f,.145f,.017f,iron);
                for(int k=0;k<7;k++)
                    B(sign*.258f,.16f+k*.019f,-.031f,.31f,.009f,.025f,galvanized,-16);
            }
            B(0,.672f,-.026f,.113f,.079f,.025f,galvanized);
            R(0,.676f,-.035f,0,.676f,-.052f,.016f,brass);
            Pop();
            End(56);
            Layer("produce crates • slats, labels and fruit stalks");
            for(int j=0;j<4;j++){
                float z=17.56f+j*1.031f;
                Push(V(9.382f,.141f,z),V(0,90,0));
                foreach(int sign in Both){
                    B(sign*.472f,.217f,.268f,.052f,.437f,.062f,umber);
                    B(sign*.468f,.428f,0,.05f,.036f,.651f,timber);
                    for(int k=0;k<4;k++) Stud(sign*.422f,.062f+k*.106f,-.363f,galvanized,.005f);
                }
                B(0,.414f,.308f,.978f,.053f,.059f,umber);
                B(0,.409f,-.323f,.976f,.031f,.046f,timber);
                Push(V(.091f,.29f,-.367f),V(-4,0,F(-4,3)));
                B(0,0,0,.268f,.151f,.015f,umber);
                B(0,0,-.009f,.249f,.137f,.006f,iron);
                Text(j%2==0?"PEARS":"APPLES",V(0,.031f,-.014f),.032f,paper);
                Text(j%2==0?"39c LB":"49c LB",V(0,-.033f,-.014f),.033f,paper);
                Pop();
                for(int k=0;k<8;k++){
                    float x=-.411f+k*.116f, y=.501f+F(-.012f,.019f),a=F(-.224f,-.158f);
                    Ball(V(x,y,a),V(.107f,.106f,.111f),j%2==1?packaging[0]:j==2?packaging[1]:M("878844","paint",.62f));
                    R(x,y+.041f,a,x+.011f,y+.069f,a,.0026f,umber,5);
                    if(k%2==0)Tri(V(x,y+.057f,a),V(x+.041f,y+.071f,a-.014f),V(x+.013f,y+.078f,a-.015f),fir);
                }
                Pop();
            }
            End(39);
        }
    }
}
