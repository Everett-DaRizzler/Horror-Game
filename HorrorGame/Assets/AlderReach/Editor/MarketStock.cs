using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        Material Wrapper(int id)
        {
            switch(id){
                case 0: case 5: case 10: case 16: case 21: return packaging[0];
                case 1: case 4: case 14: return packaging[1];
                case 2: case 7: case 9: case 17: case 20: return packaging[2];
                case 3: case 11: case 12: case 15: case 19: case 22: return packaging[3];
                case 8: case 18: return packaging[4];
                default:return packaging[6];
            }
        }

        // Tops, gussets, folds, barcode panels and back-stock are built in metres. Cartons
        // have a blank reverse against the fixture, so the close face gets the larger UV.
        void Carton(float x,float y,float z,float width,float h,float depth,int id,bool close)
        {
            Material ink=Wrapper(id);
            float left=x-width*.5f,right=x+width*.5f,back=z+depth;
            Card(id,x,y+h*.5f,z,width,h);
            Quad(V(left,y+h,z),V(right,y+h,z),V(right,y+h,back),V(left,y+h,back),ink);
            Quad(V(right,y,back),V(left,y,back),V(left,y+h,back),V(right,y+h,back),ink);
            for(int side=-1;side<=1;side+=2){
                float xx=x+side*width*.5f;
                var a=V(xx,y,z);var b=V(xx,y,back);var c=V(xx,y+h,back);var d=V(xx,y+h,z);
                if(close&&side==1)Slice(a,b,c,d,.875f,0,.125f,.25f);
                else if(close)Slice(b,a,d,c,id%8*.125f,(3-id/8)*.25f,.125f,.25f);
                else Quad(a,b,c,d,ink);
            }
            if(!close)return;
            if(id==6||id==9||id==23||id==12){
                // Printed steel canisters: a rolled double seam and a pressed slip-on lid.
                B(x,y+.0028f,z+depth*.5f,width+.002f,.0056f,depth+.002f,galvanized);
                B(x,y+h-.004f,z+depth*.5f,width+.002f,.008f,depth+.002f,ink);
                B(x,y+h-.009f,z+depth*.5f,width+.0027f,.0015f,depth+.0027f,brass);
                B(x,y+h+.0006f,z+depth*.5f,width-.006f,.0013f,depth-.006f,ink);
                return;
            }
            if(id==19||id==10){
                float ym=y+h,mid=z+.5f*depth;
                foreach(int side in Both){
                    float zz=side==1?back:z;
                    Quad(V(left,ym,zz),V(right,ym,zz),V(right,ym+.03f,mid),V(left,ym+.03f,mid),paper);
                    float xx=side==1?left:right;
                    Tri(V(xx,ym,z),V(xx,ym+.03f,mid),V(xx,ym,back),ink);
                }
                B(x,ym+.036f,mid,width,.012f,.003f,paper);
            }else{
                float a=z+depth*.56f;
                Quad(V(left,y+h+.0007f,a),V(right,y+h+.0007f,a),V(right,y+h+.0007f,a+.0022f),V(left,y+h+.0007f,a+.0022f),kraft);
            }
        }

        // A wrap is mapped by angle so its type stays on the cylinder as the player walks
        // around the shelf. Continuous rims and turned shoulders read in specular light.
        void Can(float x,float y,float z,float r,float h,int id,bool glass=false,bool hero=false)
        {
            int sides=hero?20:10;
            var body=id==11?bottle:brown;
            float baseY=glass?y+h*.102f:y+.004f;
            float top=glass?y+h*.606f:y+h-.005f;
            Vector3 P(int i,float rr,float yy){
                float a=(i/(float)sides-.5f)*2*PI;
                return V(x+rr*Sin(a),yy,z-rr*Cos(a));
            }
            int a0=sides*3/10,a1=sides-a0;
            var metal=glass?body:galvanized;
            for(int i=0;i<sides;i++){
                var a=P(i,r,baseY);var b=P(i+1,r,baseY);
                var c=P(i+1,r,top);var d=P(i,r,top);
                if(i>=a0&&i<a1){
                    float uv=.124f/(a1-a0);
                    Panel(a,b,c,d,press,id%8*.125f+.0005f+(i-a0)*uv,(3-id/8)*.25f+.002f,uv,.246f);
                }else Quad(a,b,c,d,glass?body:Wrapper(id));
                var p=P(i,r*1.015f,y);var q=P(i+1,r*1.015f,y);
                Quad(p,q,b,a,metal);
                float shoulder=glass?y+h*.79f:y+h;
                var k=P(i,r*(glass?.425f:1.016f),shoulder);
                var l=P(i+1,r*(glass?.425f:1.016f),shoulder);
                Quad(d,c,l,k,metal);
                if(glass){
                    var t=P(i,r*.40f,y+h);var u=P(i+1,r*.40f,y+h);
                    Quad(k,l,u,t,body);
                }else Tri(k,l,V(x,shoulder,z),nickel);
            }
            if(glass) R(x,y+h-.008f,z,x,y+h+.003f,z,r*.46f,id%2==0?brass:burgundy,10);
            else if(hero){
                R(x,y+h,z,x,y+h+.0012f,z,r*.92f,galvanized,20);
                R(x,y+h+.0012f,z,x,y+h+.0019f,z,r*.81f,nickel,20);
                R(x,y+h+.0019f,z,x,y+h+.0025f,z,r*.71f,galvanized,20);
                R(x,y+h+.0025f,z,x,y+h+.003f,z,r*.60f,nickel,20);
            }
        }

        static bool Tinned(int id)=>id==4||id==5||id==7||id==13||id==14||id==17||id==21;
        static int Product(int shelf,int family,int run)
        {
            int[,] range={
                {0,1,8,3,18,2,16,22,0,1,2,18},
                {4,5,17,7,21,4,13,17,7,5,14,21},
                {6,9,23,12,15,6,8,9,23,16,0,9},
                {10,11,19,10,11,7,10,11,19,10,19,11},
                {16,18,8,3,14,18,12,8,3,1,16,15},
                {22,2,3,15,20,12,23,2,1,3,20,22}
            };
            return range[family%6,(shelf*3+run)%12];
        }
        void Merchandise(float x,float y,float z,float length,int row,int family,bool near)
        {
            int clusters=near?4:3;
            float span=(length-.065f)/clusters;
            for(int run=0;run<clusters;run++){
                int id=Product(row,family,run);
                bool tin=Tinned(id),glass=id==11;
                int count=Max(2,FloorToInt(span/(glass?.075f:tin?.094f:id==19||id==10?.098f:.142f)));
                float pitch=span/count;
                float width=Min(pitch-.007f,glass?.071f:tin?.096f:.17f);
                float height=glass?.236f:tin?(id==5||id==7?.159f:.115f):id==10||id==19?.208f:.212f+F(-.041f,.038f);
                float start=x-length*.5f+.0325f+span*run;
                float recessed=F(.007f,.043f);
                // Depth behind the first facing is deliberately staggered. A missing carton
                // exposes a printed one half a shelf further back.
                if(!tin&&!glass){
                    for(int k=0;k<count;k++){
                        float xx=start+pitch*(k+.5f);
                        if(Pick(9)>0)Carton(xx,y,z+.151f,width,height-F(0,.004f),.082f,id,false);
                    }
                }else{
                    for(int k=0;k<count;k++){
                        float xx=start+pitch*(k+.5f);
                        if(Pick(6)==0)continue;
                        if(near&&row>1)Can(xx,y,z+.18f,width*.476f,height,id,glass);
                        else Carton(xx,y,z+.158f,width*.93f,height*(glass?.74f:.98f),width*.79f,id,false);
                    }
                }
                for(int k=0;k<count;k++){
                    if(Pick(15)==4)continue;
                    float xx=start+pitch*(k+.5f);
                    float front=z+recessed+F(-.006f,.012f);
                    if(near&&(tin||glass)){
                        Can(xx,y,front+width*.5f,width*.483f,height,id,glass);
                        if(!glass&&height<.12f&&Pick(3)>0)Can(xx,y+height,front+width*.5f,width*.483f,height,id);
                    }else{
                        float depth=Min(.104f,width*.71f);
                        Push(V(xx,y,front),V(0,F(-4.5f,4.5f),0));
                        Carton(0,0,0,width,height,depth,id,near);
                        Pop();
                    }
                }
                float px=start+pitch*.64f;
                Push(V(px,y-.043f,z-.035f),V(-8,0,2.8f*Sin(px*13+row*3.42f)));
                B(0,0,.0013f,.107f,.048f,.0022f,kraft);
                Card(30,0,0,-.0007f,.104f,.045f,id);
                B(0,.022f,-.001f,.048f,.004f,.002f,nickel);
                Pop();
            }
        }
        void Fixture(float width,int family,bool near,bool both)
        {
            float half=width*.5f;
            B(0,.942f,0,width,1.86f,.038f,putty);
            B(0,.091f,0,width,.182f,.615f,iron);
            foreach(int sign in Both){
                float xx=sign*(half-.032f);
                B(xx,.947f,0,.048f,1.891f,.079f,galvanized);
                B(xx,.088f,0,.051f,.176f,.702f,iron);
                if(near)for(int n=0;n<29;n++)
                    B(xx,.232f+.055f*n,-.041f,.011f,.022f,.003f,iron);
            }
            B(0,1.872f,0,width+.01f,.037f,.099f,enamel);
            for(int n=0;n<6;n++){
                float y=.193f+.286f*n;
                B(0,y,0,width,.032f,both?.664f:.633f,putty);
                foreach(int side in Both){
                    if(!both&&side==1)continue;
                    Push(V(0,y,0),V(0,side<0?0:180,0));
                    B(0,0,-.327f,width,.062f,.024f,near?shelfFace:iron);
                    if(near){
                        for(int k=0;k<27;k++){
                            float xx=half*1.94f*Sin(k*5.119f+n*1.43f+family)*.5f;
                            float sy=.02f*Cos(k*4.3f+n*.6f);
                            Tri(V(xx,sy,-.34f),V(xx+.009f,sy+.002f,-.34f),V(xx+.004f,sy+.006f,-.34f),k%3==0?galvanized:patina);
                        }
                    }
                    B(0,.028f,-.34f,width,.006f,.006f,nickel);
                    B(0,-.027f,-.34f,width,.004f,.004f,galvanized);
                    foreach(int end in Both)
                        Beam(V(end*(half-.032f),-.125f,-.031f),V(end*(half-.032f),-.021f,-.277f),.021f,.026f,iron);
                    Merchandise(0,.018f,-.314f,width,n,family+(side<0?0:1),near);
                    Pop();
                }
            }
        }

        void Gondolas()
        {
            // Checkout provision rack. Its ends stop short of both the window and counter.
            Layer("counter provisions • preserves, soup and dried goods");
            Push(V(10.934f,.185f,3.299f),V(0,-90,0));
            Fixture(1.634f,1,true,true);
            Solid("Provision rack",V(0,.94f,0),V(1.63f,1.88f,.657f));
            Pop();End();
            for(int i=0;i<5;i++){
                float z=9.566f+i*2.904f;
                Layer("display "+(i+1)+" • hand-stocked end cap");
                Push(V(12.501f,.18f,z),V(0,90,0));
                Fixture(1.82f,new[]{1,0,3,2,4}[i],true,false);
                Solid("Gondola end",V(0,.94f,0),V(1.82f,1.88f,.655f));
                Pop();End();
                Layer("grocery run "+(i+1)+" • shelf lips, stock and price strips");
                Push(V(15.58f,.18f,z));
                for(int j=0;j<3;j++){
                    Push(V(1.812f*(j-1),0,0));
                    Fixture(1.808f,(i+j+2)%6,false,true);
                    Pop();
                }
                Solid("Grocery aisle "+(i+1),V(0,.94f,0),V(5.43f,1.88f,.662f));
                Pop();End();
            }
        }
    }
}
