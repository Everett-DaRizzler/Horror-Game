using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        void Receiving()
        {
            Layer("creamery entrance • ribbed steel canopy, lamp and personnel door");
            Push(V(16.579f,.105f,1.819f));
            B(0,1.144f,0,1.176f,2.24f,.149f,iron);
            B(0,1.107f,-.084f,1.029f,2.155f,.042f,enamel);
            B(0,.174f,-.117f,1.007f,.261f,.025f,galvanized);
            B(0,1.579f,-.118f,.717f,.556f,.037f,galvanized);
            B(0,1.579f,-.14f,.659f,.501f,.017f,black);
            for(int i=0;i<20;i++)B(-.301f+.031f*i,1.581f,-.155f,.004f,.488f,.006f,iron);
            for(int j=0;j<14;j++)B(0,1.358f+.034f*j,-.157f,.621f,.004f,.006f,iron);
            B(0,1.58f,-.164f,.633f,.476f,.004f,Glass("969576",.38f));
            B(0,1.179f,-.11f,.423f,.096f,.014f,stripe);
            Text("STAFF ONLY",V(0,1.179f,-.122f),.04f,iron);
            foreach(int sign in Both){
                B(.568f*sign,1.121f,-.1f,.082f,2.239f,.093f,galvanized);
                B(.534f*sign,1.121f,-.148f,.018f,2.201f,.019f,iron);
            }
            B(0,.028f,-.171f,1.241f,.045f,.294f,concrete);
            B(0,2.229f,-.103f,1.236f,.101f,.117f,galvanized);
            foreach(float y in new[]{.291f,1.036f,1.921f})
                R(-.527f,y-.062f,-.166f,-.527f,y+.062f,-.166f,.011f,brass,12);
            B(.409f,1.035f,-.117f,.086f,.252f,.026f,iron);
            R(.409f,1.056f,-.133f,.409f,1.056f,-.198f,.021f,brass,12);
            R(.292f,1.056f,-.198f,.413f,1.056f,-.198f,.015f,nickel,12);
            R(.41f,.965f,-.139f,.41f,.965f,-.158f,.021f,brass,12);
            B(.41f,.964f,-.159f,.003f,.022f,.004f,black);
            Canopy(2.57f,2.96f,1.19f);
            Sconce(.012f,2.502f);
            Pop();
            Push(V(19.342f,1.897f,1.843f));
            B(0,0,0,2.186f,1.433f,.081f,umber);
            Card(24,0,0,-.045f,2.117f,1.371f);
            foreach(int k in Both)foreach(int l in Both) Stud(1.016f*k,.637f*l,-.053f,galvanized,.014f);
            Pop();
            End();

            Layer("receiving • roll-up door, bumpers, canopy and tubular guards");
            Push(V(21.723f,.105f,21.656f),V(0,-90,0));
            B(0,1.238f,-.039f,3.226f,2.508f,.103f,iron);
            B(0,1.208f,-.113f,2.947f,2.364f,.072f,galvanized);
            for(int i=0;i<29;i++){
                float y=.083f+i*.081f;
                B(0,y,-.155f,2.947f,.019f,.022f,iron,-20);
                B(0,y+.023f,-.166f,2.947f,.011f,.019f,nickel,-22);
            }
            B(0,.049f,-.19f,3.006f,.061f,.073f,rubber);
            B(0,2.481f,-.168f,3.398f,.252f,.335f,iron);
            B(0,2.474f,-.343f,3.282f,.179f,.034f,enamel);
            B(0,1.637f,-.201f,.907f,.413f,.026f,galvanized);
            Card(25,0,1.637f,-.218f,.891f,.395f);
            foreach(int sign in Both){
                B(1.526f*sign,1.213f,-.162f,.121f,2.414f,.167f,iron);
                B(1.571f*sign,1.209f,-.249f,.043f,2.411f,.027f,galvanized);
                B(1.758f*sign,.533f,-.163f,.213f,.862f,.266f,rubber);
                for(int k=0;k<7;k++){
                    Stud(1.571f*sign,.147f+k*.35f,-.273f,nickel,.013f);
                    B(1.758f*sign,.199f+.109f*k,-.303f,.192f,.033f,.022f,iron);
                }
                R(.468f*sign,.248f,-.203f,.468f*sign,.248f,-.281f,.018f,nickel);
                R(1.993f*sign,0,-.861f,1.993f*sign,.911f,-.861f,.074f,yellow,16);
                R(1.993f*sign,.678f,-.861f,1.993f*sign,.773f,-.861f,.0754f,iron,16);
                R(1.993f*sign,0,-.861f,1.993f*sign,.078f,-.861f,.118f,galvanized,16);
                Ball(V(1.993f*sign,.909f,-.861f),V(.147f,.056f,.147f),yellow);
                Solid("Dock bollard",V(1.993f*sign,.455f,-.861f),V(.151f,.909f,.151f));
            }
            R(-.475f,.248f,-.281f,.475f,.248f,-.281f,.018f,nickel);
            Canopy(4.662f,3.222f,1.471f);
            Sconce(-.711f,2.891f);
            Pop();End();

            Layer("returns lane • cold plant fans and insulated lines");
            Push(V(21.749f,.105f,9.95f),V(0,-90,0));
            for(int j=0;j<2;j++){
                Push(V(j==0?-1.6f:1.173f,0,0));
                B(0,.104f,-.536f,2.383f,.211f,1.098f,wet);
                B(0,.682f,-.506f,2.194f,.937f,.861f,galvanized);
                B(0,1.178f,-.517f,2.264f,.071f,.876f,iron);
                foreach(int sign in Both){
                    B(sign*1.056f,.695f,-.504f,.061f,.959f,.903f,iron);
                    B(sign*.494f,.68f,-.942f,.916f,.861f,.019f,putty);
                    R(sign*.496f,.682f,-.959f,sign*.496f,.682f,-.983f,.388f,black,36);
                    R(sign*.496f,.682f,-.981f,sign*.496f,.682f,-1.035f,.074f,galvanized,16);
                    for(int k=0;k<5;k++){
                        float a=k*PI*.4f;
                        Push(V(.496f*sign,.682f,-.997f),V(0,0,a*Rad2Deg));
                        Quad(V(-.019f,.051f,0),V(.026f,.061f,0),V(.139f,.284f,.017f),V(-.031f,.339f,-.005f),iron);
                        Pop();
                    }
                    for(int i=1;i<=6;i++)
                        Hoop(sign*.496f,.682f,-1.042f,.062f*i,.004f,.004f,nickel,28,4);
                    for(int i=0;i<5;i++){
                        float a=PI*.2f*i;
                        R(.496f*sign-.39f*Sin(a),.682f-.39f*Cos(a),-1.048f,
                          .496f*sign+.39f*Sin(a),.682f+.39f*Cos(a),-1.048f,.0047f,iron,6);
                    }
                }
                Solid("Refrigeration condenser",V(0,.618f,-.529f),V(2.29f,1.236f,1.039f));
                Tube(.034f,rubber,V(.773f,1.211f,-.268f),V(.773f,1.641f,-.268f),V(.701f,1.745f,-.268f),V(-1.319f,1.745f,-.268f),
                    V(-1.319f,2.488f,-.268f),V(-1.319f,2.488f,.024f));
                R(-1.207f,.13f,-.135f,-1.207f,2.732f,-.135f,.021f,brass);
                R(-1.207f,2.732f,-.135f,-1.207f,2.732f,.016f,.021f,brass);
                Pop();
            }
            Pop();End(70);
            YardStorage();
        }

        void Sconce(float x,float y)
        {
            Push(V(x,y,0));
            R(0,0,0,0,0,-.113f,.069f,iron,16);
            Tube(.017f,iron,V(0,0,-.091f),V(0,.082f,-.253f),V(0,.085f,-.419f),V(0,.037f,-.485f),V(0,-.012f,-.485f));
            R(0,-.011f,-.485f,0,-.073f,-.485f,.044f,iron,16);
            Cone(V(0,-.074f,-.485f),V(0,-.156f,-.485f),.061f,.177f,enamel,24);
            R(0,-.157f,-.485f,0,-.171f,-.485f,.183f,iron,24);
            R(0,-.171f,-.485f,0,-.174f,-.485f,.159f,glow,24);
            Ball(V(0,-.183f,-.485f),V(.094f,.095f,.094f),glow);
            Lamp(V(0,-.248f,-.509f),"ffba70",330,3.714f);
            Pop();
        }
        void Canopy(float width,float y,float depth)
        {
            B(0,y-.09f,-.5f*depth,width,.064f,depth,iron,-8);
            for(float x=-width*.5f+.057f;x<width*.5f;x+=.119f)
                B(x,y-.047f,-depth*.5f,.027f,.028f,depth,galvanized,-8);
            B(0,y-.167f,-depth,width+.042f,.114f,.064f,enamel);
            B(0,y-.237f,-depth-.019f,width+.083f,.037f,.083f,galvanized);
            foreach(int side in Both){
                float x=side*(width*.5f-.114f);
                B(x,y-.266f,-.004f,.059f,.642f,.091f,iron);
                B(x,y-.202f,-depth*.5f,.048f,.052f,depth,iron);
                Beam(V(x,y-.561f,-.037f),V(x,y-.209f,-depth*.863f),.038f,.047f,iron);
                Stud(x,y-.489f,-.053f,nickel,.011f);
            }
        }
    }
}
