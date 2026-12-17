using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        void YardStorage()
        {
            Layer("service yard • wheeled bin and double hinged lids");
            Push(V(22.798f,.105f,15.296f),V(0,-86,0));
            foreach(int s in Both)foreach(int k in Both){
                float x=.765f*s,z=.437f*k;
                B(x,.172f,z,.074f,.121f,.084f,iron);
                R(x-.036f,.073f,z,x+.036f,.073f,z,.072f,rubber,12);
                R(x-.041f,.073f,z,x+.041f,.073f,z,.029f,galvanized,12);
            }
            B(0,.269f,0,1.792f,.119f,1.01f,iron);
            B(0,.776f,0,1.876f,.946f,1.066f,enamel);
            foreach(int sign in Both){
                float x=sign*.933f;
                B(x,.745f,0,.058f,.901f,1.081f,iron);
                B(0,.772f,sign*.54f,1.898f,.056f,.047f,iron);
                B(x+sign*.097f,.772f,0,.162f,.186f,.854f,iron);
                B(x+sign*.097f,.772f,-.431f,.124f,.143f,.018f,black);
                foreach(int side in Both){
                    B(x,.751f,.524f*side,.093f,1.002f,.079f,galvanized);
                    R(x,.803f,.211f*side,x+.147f*sign,.803f,.211f*side,.019f,nickel);
                }
                R(x+.147f*sign,.803f,-.216f,x+.147f*sign,.803f,.216f,.019f,nickel);
            }
            B(0,1.252f,0,2.023f,.088f,1.186f,iron);
            for(int k=0;k<7;k++)
                B(-.802f+.267f*k,.767f,-.549f,.038f,.876f,.036f,enamel);
            R(-1.038f,1.319f,.573f,1.038f,1.319f,.573f,.027f,nickel,12);
            foreach(int sign in Both){
                Push(V(.49f*sign,1.316f,.565f),V(sign==1?4.5f:.8f,0,0));
                B(0,0,-.578f,.973f,.069f,1.161f,rubber);
                for(int k=0;k<6;k++)B(-.395f+.158f*k,.048f,-.569f,.059f,.049f,1.057f,iron);
                R(-.124f,.072f,-1.102f,.124f,.072f,-1.102f,.014f,galvanized);
                foreach(int s in Both) R(.114f*s,.032f,-1.102f,.114f*s,.072f,-1.102f,.012f,galvanized);
                Pop();
            }
            B(0,.858f,-.582f,.663f,.268f,.023f,putty);
            Text("COUNTY",V(0,.916f,-.6f),.068f,enamel);
            Text("SANITATION",V(0,.811f,-.6f),.052f,iron);
            for(int k=0;k<105;k++){
                float x=F(-.917f,.914f),y=F(.315f,.511f),w=F(.005f,.035f);
                Tri(V(x,y,-.538f),V(x+w,y,-.538f),V(x+w*.334f,y+.028f,-.539f),k%3==1?galvanized:patina);
            }
            Solid("Refuse bin",V(0,.657f,0),V(2.094f,1.314f,1.183f));
            Pop();End();

            Layer("returnable crates • pallet stringers, bottle dividers and bottle caps");
            Push(V(22.582f,.105f,18.08f),V(0,-93,0));
            Pallet();
            for(int i=0;i<2;i++)for(int k=0;k<2;k++){
                float x=-.284f+i*.579f,z=-.203f+k*.407f;
                int h=1+(k==1?1:0)+i;
                for(int j=0;j<h;j++){
                    Push(V(x,.146f+j*.264f,z),V(0,F(-1.2f,1.2f),0));
                    Crate((i+j)%2==0?umber:timber,j==h-1);
                    Pop();
                }
            }
            Solid("Bottle returns",V(0,.379f,0),V(1.198f,.758f,.96f));
            Pop();
            Push(V(22.443f,.105f,24.847f),V(0,-86,0));
            for(int j=0;j<3;j++){
                Push(V(j*.012f,.146f*j,0),V(0,j*3.1f,0));
                Pallet();Pop();
            }
            Solid("Pallet stack",V(0,.222f,0),V(1.197f,.444f,.959f));
            Pop();
            Push(V(19.388f,.105f,1.164f),V(0,-3.7f,0));
            Pallet();
            for(int i=0;i<2;i++)for(int j=0;j<(i==1?2:1);j++){
                Push(V(-.294f+.573f*i,.146f+.264f*j,-.164f+i*.116f),V(0,F(-5,5),0));
                Crate(i==1?timber:umber,j==1);Pop();
            }
            Solid("Creamery crates",V(0,.259f,0),V(1.193f,.518f,.954f));
            Pop();End(65);
        }
        void Pallet()
        {
            for(int k=-1;k<=1;k++){
                B(.495f*k,.014f,0,.139f,.028f,.964f,umber);
                B(.495f*k,.073f,0,.089f,.091f,.956f,timber);
            }
            for(int i=0;i<7;i++){
                float z=-.417f+.139f*i;
                B(0,.131f,z,1.196f,.028f,.116f,i%3==0?faded:timber);
                foreach(int s in Both)R(.487f*s,.144f,z,.487f*s,.147f,z,.006f,iron,6);
            }
        }
        void Crate(Material wood,bool filled)
        {
            B(0,.014f,0,.551f,.028f,.38f,wood);
            foreach(int sign in Both){
                foreach(int k in Both)B(.253f*sign,.133f,.167f*k,.033f,.259f,.036f,umber);
                for(int k=0;k<3;k++){
                    float y=.059f+k*.074f;
                    B(0,y,.188f*sign,.548f,.057f,.015f,wood);
                    B(.271f*sign,y,0,.017f,.057f,.373f,wood);
                    Stud(.251f*sign,y,-.198f,iron,.0045f);
                }
                B(0,.252f,.185f*sign,.548f,.021f,.023f,umber);
                B(.264f*sign,.253f,0,.023f,.021f,.368f,umber);
            }
            B(0,.135f,-.202f,.247f,.074f,.006f,putty);
            Text("ALDER",V(0,.135f,-.208f),.037f,enamel);
            if(!filled)return;
            for(int i=0;i<5;i++)for(int j=0;j<3;j++){
                if(Pick(7)==3)continue;
                float x=-.194f+.097f*i,z=-.102f+.102f*j;
                var m=i%2==0?bottle:brown;
                R(x,.023f,z,x,.174f,z,.041f,m);
                Cone(V(x,.172f,z),V(x,.204f,z),.041f,.016f,m,8);
                R(x,.201f,z,x,.245f,z,.016f,m);
                R(x,.244f,z,x,.254f,z,.017f,brass);
            }
            foreach(float x in new[]{-.145f,-.049f,.049f,.145f})B(x,.103f,0,.006f,.153f,.333f,kraft);
            foreach(float z in new[]{-.05f,.05f})B(0,.103f,z,.508f,.153f,.006f,kraft);
        }
    }
}
