using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        public void Interior()
        {
            Gondolas();
            Layer("provisions at the till • sweets, cracked tray and news stack");
            // Original register, bag rack, paper curl and service bell remain on the existing counter.
            Push(V(12.545f,1.073f,5.637f),V(0,152,0));
            for(int j=0;j<3;j++)
                for(int i=0;i<2;i++)
                    Can((i-.5f)*.105f,0,(j-1)*.111f,.047f,.153f,j==0?13:j==1?5:4,false,true);
            Pop();
            Push(V(10.819f,1.073f,5.19f),V(0,177,0));
            B(0,.008f,0,.38f,.016f,.263f,timber);
            foreach(int sign in Both){
                B(sign*.184f,.046f,0,.012f,.08f,.259f,umber);
                B(0,.039f,sign*.127f,.365f,.063f,.01f,timber);
            }
            for(int i=0;i<5;i++)for(int j=0;j<7;j++){
                float x=-.136f+i*.067f,z=-.113f+j*.032f;
                if(i==3&&j<3)continue;
                Push(V(x,.015f,z),V(-8,F(-4,4),0));
                Carton(0,0,0,.058f,.102f,.022f,i%2==0?8:23,false);Pop();
            }
            Pop();
            Push(V(11.303f,1.073f,4.615f),V(0,172,0));
            for(int i=0;i<7;i++){
                Push(V(.004f*Sin(i),.0037f*i,0),V(0,F(-3,4),0));
                B(0,.0017f,0,.294f,.0032f,.368f,i%2==0?paper:putty);
                if(i==6){Push(V(0,.0037f,0),V(90,0,0));Card(26,0,0,0,.294f,.368f);Pop();}
                Pop();
            }
            Pop();
            // The back of the counter is visible from the road.
            foreach(float z in new[]{4.299f,4.935f,5.77f,5.986f})
                B(10.594f,.595f,z,.033f,.8f,.052f,moulding);
            for(int j=0;j<2;j++){
                float y=.383f+.389f*j;
                B(10.592f,y,5.148f,.025f,.326f,1.535f,timber);
                B(10.574f,y,5.148f,.017f,.269f,1.46f,umber);
            }
            End(44);

            Layer("linoleum and suspended ceiling • counter to cold cases");
            
            
            
            for(int i=0;i<32;i++)for(int j=0;j<67;j++){
                // The new wear pattern crosses the old threshold tiles continuously.
                float x=10.229f+i*.349f,z=2.34f+j*.349f;
                var tile=i%4==1&&j%4==2?slateTile:limestone;
                Tread(x-.173f,x+.173f,z-.173f,z+.173f,.1847f,tile);
            }
            for(int i=0;i<18;i++){
                float x=10.25f+i*.639f;
                if(i<6)B(x,2.935f,23.885f,.021f,.022f,3.88f,galvanized);
                else B(x,2.935f,14,.022f,.023f,23.681f,galvanized);
            }
            for(int j=0;j<20;j++)B(17.698f,2.935f,2.25f+1.2f*j,7.37f,.022f,.021f,galvanized);
            foreach(float z in new[]{2.164f,25.826f}){
                B(15.732f,.252f,z,11.231f,.143f,.032f,enamel);
                B(15.732f,2.774f,z,11.231f,.265f,.025f,umber);
                B(15.733f,2.63f,z,11.237f,.032f,.041f,brass);
            }
            for(int col=0;col<2;col++)for(int row=0;row<6;row++){
                float x=14.627f+col*4.353f,z=4.336f+row*3.91f;
                bool lit=(row+2*col)%4!=2;
                B(x,2.883f,z,.306f,.092f,1.398f,iron);
                B(x,2.85f,z,.277f,.056f,1.359f,putty);
                foreach(int sign in Both){
                    R(x+.064f*sign,2.811f,z-.632f,x+.064f*sign,2.811f,z+.632f,.019f,lit?frosted:putty);
                    B(x,2.81f,z+.642f*sign,.252f,.061f,.023f,galvanized);
                }
                for(int n=0;n<11;n++)B(x,2.787f,z-.58f+.116f*n,.268f,.017f,.006f,nickel);
                if(lit&&(row+col)%2==0)Lamp(V(x,2.66f,z),"ffcf98",990,5.65f);
            }
            foreach(float x in new[]{13.119f,17.665f,20.378f})
                foreach(float z in new[]{6.184f,13.801f,21.25f}){
                    B(x,2.906f,z,.512f,.031f,.456f,iron);
                    for(int i=0;i<12;i++)B(x,2.885f,z-.199f+i*.036f,.465f,.023f,.024f,galvanized,-28);
                }
            // Old wood scuff protection, including the otherwise blank wall behind the till.
            for(int j=0;j<70;j++){
                float x=10.19f+.159f*j;
                B(x,.698f,2.169f,.156f,.96f,.033f,j%7==0?timber:umber);
            }
            B(15.655f,1.197f,2.173f,11.127f,.039f,.068f,moulding);
            Push(V(12.915f,1.898f,2.183f),V(0,180,0));
            B(0,0,0,1.532f,1.113f,.037f,moulding);
            Card(24,0,0,-.021f,1.464f,1.038f);
            Pop();
            End();
            Coolers();
            DepartmentSigns();
        }

        void DepartmentSigns()
        {
            Layer("hand-painted department rails");
            string[] labels={"PANTRY","GRAINS","DRINKS","COFFEE","BISCUITS"};
            for(int i=0;i<5;i++){
                float z=9.566f+2.904f*i;
                Push(V(12.563f,2.404f,z),V(0,90,0));
                B(0,0,0,1.37f,.247f,.062f,umber);
                B(0,0,-.033f,1.326f,.209f,.011f,enamel);
                foreach(int s in Both){
                    R(s*.503f,.115f,0,s*.503f,.54f,0,.0045f,iron);
                    B(s*.52f,.002f,-.043f,.12f,.008f,.006f,brass);
                    Stud(s*.65f,.083f,-.041f,brass,.006f);
                }
                Text(labels[i],V(0,0,-.045f),.108f,paper);
                Pop();
            }
            // Coiled power drop and a protective steel cage over the emergency light.
            B(10.255f,2.652f,8.048f,.169f,.21f,.548f,enamel);
            Text("EXIT",V(10.344f,2.664f,8.048f),.108f,paper,-90);
            R(10.251f,2.75f,8.059f,10.251f,2.934f,8.059f,.013f,galvanized);
            End(55);
        }

        void Coolers()
        {
            Layer("dairy and bottle cases • compressor plinths and insulated doors");
            var smoked=Glass("89a7a2",.12f);
            Push(V(21.345f,.182f,11.6f),V(0,90,0));
            for(int j=0;j<5;j++){
                float x=(j-2)*2.39f;
                Push(V(x,0,0));
                B(0,1.106f,-.082f,2.36f,2.206f,.125f,iron);
                B(0,.174f,-.384f,2.375f,.337f,.758f,enamel);
                B(0,2.14f,-.395f,2.376f,.28f,.787f,putty);
                B(0,2.143f,-.796f,2.293f,.186f,.016f,burgundy);
                Text(j==1||j==2?"COLD  DRINKS":j==4?"JUICE":"DAIRY",V(0,2.142f,-.807f),.113f,paper);
                for(int t=0;t<7;t++)
                    B(0,.074f+t*.031f,-.77f,2.273f,.014f,.034f,iron,-17);
                for(int k=0;k<5;k++){
                    float y=.379f+.321f*k;
                    B(0,y,-.416f,2.285f,.026f,.571f,putty);
                    B(0,y,-.693f,2.275f,.04f,.029f,nickel);
                    int id=j==1||j==2?(k%2==0?11:10):j==4?10:19;
                    for(int n=0;n<20;n++){
                        if(Pick(11)==0)continue;
                        float at=-1.046f+.11f*n;
                        if(id==11)Can(at,y+.013f,-.592f,.044f,.244f,11,true);
                        else Carton(at,y+.013f,-.607f+F(-.027f,.026f),.096f,.209f,.095f,id,true);
                    }
                }
                for(int k=0;k<3;k++){
                    float dx=(k-1)*.767f;
                    B(dx,1.166f,-.729f,.716f,1.646f,.012f,smoked);
                    foreach(int sign in Both){
                        B(dx+sign*.368f,1.166f,-.736f,.043f,1.69f,.045f,iron);
                        B(dx,1.166f+sign*.825f,-.734f,.728f,.041f,.045f,iron);
                        R(dx+.291f,1.171f+.194f*sign,-.749f,dx+.291f,1.171f+.194f*sign,-.821f,.013f,nickel);
                    }
                    R(dx+.291f,.974f,-.821f,dx+.291f,1.368f,-.821f,.015f,iron);
                    if(j!=3)R(dx-.32f,1.96f,-.668f,dx+.32f,1.96f,-.668f,.014f,frosted);
                }
                foreach(int s in Both)B(1.165f*s,1.16f,-.392f,.046f,1.726f,.758f,enamel);
                if(j==0||j==3)Lamp(V(0,1.93f,-.955f),"d4eddf",223,2.32f);
                Pop();
            }
            Solid("Cold cases",V(0,1.14f,-.385f),V(11.955f,2.28f,.811f));
            Pop();End();
            Layer("replenishment and warehouse partition");
            // A service hatch aligns to the exterior delivery doors.
            Push(V(21.366f,.183f,21.656f),V(0,90,0));
            B(0,1.135f,0,2.871f,2.273f,.066f,galvanized);
            for(int i=0;i<28;i++)B(0,.047f+.08f*i,-.043f,2.854f,.023f,.025f,iron,-24);
            foreach(int s in Both) B(s*1.441f,1.18f,-.051f,.09f,2.36f,.088f,enamel);
            B(0,2.319f,-.117f,3.037f,.193f,.236f,iron);
            B(0,.257f,-.066f,.585f,.068f,.071f,nickel);
            Pop();
            for(int i=0;i<4;i++){
                float x=12.369f+1.683f*i;
                Push(V(x,.18f,25.427f));
                Fixture(1.675f,i+1,false,false);
                Solid("Back wall provision shelf",V(0,.936f,0),V(1.673f,1.87f,.659f));
                Pop();
            }
            End();
        }
    }
}
