using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class MotorCar
    {
        void Exterior(){
            foreach(int s in signs){
                float bump=sill+.132f;
                B(f.steel,0,bump,2.263f*s,1.881f,.162f,.219f,.061f);
                B(f.rubber,0,bump,2.366f*s,1.764f,.059f,.031f,.014f);
                B(f.black,0,bump-.089f,2.244f*s,1.655f,.065f,.163f,.025f);
                foreach(int side in signs){
                    B(f.rubber,side*.904f,bump,s*2.205f,.085f,.126f,.267f,.028f);
                    if(near){
                        B(f.rubber,side*.479f,bump,s*2.367f,.063f,.164f,.056f,.019f);
                        R(f.metal,.48f*side,bump-.02f,s*2.395f,.48f*side,bump-.02f,s*2.398f,.009f,6);
                    }
                }
                // Short swept mirror stalk and recessed silvered back face.
                R(f.charcoal,.819f*s,belt+.022f,1.067f,.984f*s,belt+.136f,1.049f,.032f);
                B(f.body,.992f*s,belt+.159f,1.085f,.243f,.143f,.129f,.048f,2,-s*9);
                B(f.rubber,.997f*s,belt+.161f,1.035f,.229f,.138f,.064f,.029f,2,-s*9);
                B(f.mirror,.997f*s,belt+.16f,1.004f,.196f,.111f,.007f,.003f,2,-s*9);
                B(f.rubber,.842f*s,belt+.043f,1.108f,.048f,.123f,.125f,.021f,0,0,s*12);
                B(f.charcoal,.628f*s,belt-.182f,2.295f,.392f,.227f,.044f,.021f);
                B(f.steel,.628f*s,belt-.176f,2.314f,.362f,.183f,.029f,.012f);
                B(f.reflector,.628f*s,belt-.176f,2.323f,.327f,.152f,.018f,.008f);
                B(f.black,.646f*s,belt-.169f,-2.294f,.341f,.244f,.054f,.021f);
                B(f.red,.648f*s,belt-.141f,-2.323f,.303f,.144f,.026f,.012f);
                B(f.amber,.706f*s,belt-.249f,-2.323f,.191f,.062f,.026f,.011f);
                B(f.clear,.548f*s,belt-.249f,-2.323f,.105f,.062f,.026f,.011f);
                B(f.steel,.646f*s,belt-.05f,-2.313f,.346f,.013f,.021f,.005f);
                if(near)Lighting(s);
            }
            B(f.black,0,belt-.199f,2.306f,.894f,.278f,.045f,.019f);
            B(f.steel,0,belt-.065f,2.328f,.916f,.021f,.021f,.007f);
            B(f.steel,0,belt-.338f,2.328f,.916f,.016f,.021f,.006f);
            int count=near?(pickup?9:sedan?18:8):5;
            for(int j=0;j<count;j++){
                if(sedan)B(f.steel,Lerp(-.421f,.421f,(j+.5f)/count),belt-.199f,2.331f,.012f,.247f,.009f);
                else B(f.metal,0,belt-.073f-.254f*((j+.5f)/count),2.331f,.852f,pickup?.016f:.009f,.015f);
            }
            B(f.steel,0,belt-.183f,2.348f,.157f,.062f,.019f,.009f);
            B(f.blue,0,belt-.183f,2.359f,.135f,.048f,.009f,.004f);
            B(f.black,0,belt-.098f,-2.285f,.984f,.047f,.044f,.018f);
            B(f.steel,0,belt-.121f,-2.306f,.308f,.038f,.033f,.016f);
            if(!near)return;
            Label(f.letters,"ALDER",V(0,belt-.181f,2.365f),-X,Y,.028f);
            Label(f.letters,model.ToUpperInvariant(),V(.319f,belt-.099f,-2.311f),X,Y,.027f);
            B(f.rubber,0,belt-.26f,-2.296f,.547f,.194f,.03f,.013f);
            if(!pickup)B(f.steel,0,belt-.041f,-2.298f,1.286f,.014f,.015f,.006f);
            // Lid gaps close into the perimeter trim; wheel arches interrupt the door returns.
            foreach(int s in signs){
                float[] cuts=pickup?new[]{-.473f,1.077f}:new[]{-1.142f,-.108f,1.089f};
                foreach(float z in cuts){
                    Pipe(f.black,t=>{
                        float zz=z+(z<-.75f?.133f:z>.75f?-.148f:0)*Ease(.421f,.937f,t);
                        float y=Lerp(Waist(z)-.017f,sill+.045f,t);
                        zz=Sign(zz)*Min(Abs(zz),Abs(zz)>.81f?axle-arch-.019f+.164f*Ease(tireR+.185f,tireR+.412f,y):2);
                        return SidePanel(s,zz,y,.0028f);
                    },.00394f,42);
                }
                foreach(float z in pickup?new[]{-.262f}:new[]{-.88f,.059f}){
                    float h=belt-.103f,w=Width(z,h);
                    B(f.rubber,s*(w+.006f),h,z,.018f,.061f,.204f,.007f);
                    B(f.metal,s*(w+.024f),h+.009f,z,.034f,.028f,.183f,.012f);
                    R(f.steel,s*(w+.02f),h-.015f,z+.058f,s*(w+.027f),h-.015f,z+.058f,.011f,10);
                }
                // Curved side marker, fuel filler flap, sail-panel trim and door glass divider.
                foreach(int e in signs){
                    float z=e*2.106f,h=belt-.196f;
                    var p=SidePanel(s,z,h,.009f);
                    Box(f.rubber,p,V(.032f,.138f,.207f),.011f,V(0,e*s*8,0));
                    Box(e<0?f.red:f.amber,p+X*(s*.017f),V(.019f,.09f,.181f),.008f,V(0,e*s*8,0));
                    for(int j=-2;j<=2;j++)Box(e<0?f.red:f.amber,p+V(s*.026f,j*.015f,0),V(.008f,.005f,.161f),0,V(0,e*s*8,0));
                }
                if(s<0){
                    Pipe(f.rubber,t=>{
                        float a=t*Tau,z=-1.87f+Cos(a)*.104f;
                        return SidePanel(s,z,belt-.148f+Sin(a)*.088f,.0022f);
                    },.0022f,36,5,true);
                }
                float h0=belt-.057f;
                Pipe(f.black,t=>SidePanel(s,Lerp(-2.113f,2.146f,t),h0+.009f*Sin(t*PI),.0021f),.00235f,56);
                Pipe(f.steel,t=>SidePanel(s,Lerp(-2.113f,2.146f,t),h0+.005f+.009f*Sin(t*PI),.0021f),.00286f,56);
            }
            // Twin articulated wipers rest against the curved screen.
            foreach(int s in signs){
                float t=s<0?.162f:.573f;
                Rod(f.black,Screen(1,t,0,.003f),Screen(1,t,.041f,.025f),.014f,10);
                float sweep=wagon?.276f:.024f;
                Pipe(f.charcoal,u=>Screen(1,t+.166f*u,.04f+(.071f+sweep*.52f)*u,.024f),.009f,13);
                Pipe(f.black,u=>Screen(1,t+.026f+u*.285f,.091f+sweep*u+.027f*u,.0053f),.0079f,21);
                Pipe(f.metal,u=>Screen(1,t+.068f+u*.205f,.108f+sweep*(.147f+.714f*u)+.022f*u,.014f),.0042f,18);
            }
            if(wagon){
                Rod(f.black,Screen(-1,.535f,0,.015f),Screen(-1,.707f,.145f,.017f),.012f,10);
                Pipe(f.rubber,t=>Screen(-1,.574f+.342f*t,.117f+.064f*t,.008f),.008f,23);
                B(f.black,0,roof-.058f,rearTop+.008f,.378f,.064f,.104f,.018f);
                B(f.red,0,roof-.058f,rearTop-.047f,.351f,.041f,.013f,.005f);
            }
            Rod(f.black,V(.721f,Waist(1.524f),1.524f),V(.721f,belt+.046f,1.524f),.021f,12,.012f);
            Rod(f.metal,V(.721f,belt+.043f,1.524f),V(.71f,belt+.65f,1.431f),.0037f,6,.00181f);
            for(int j=-12;j<=12;j++)B(f.rubber,j*.038f,belt+.025f,1.46f,.012f,.004f,.071f);
        }

        void Lighting(int side){
            float x=.628f*side,y=belt-.176f;
            if(wagon){
                B(f.black,x,y,2.333f,.304f,.143f,.016f,.007f);
                B(f.reflector,x,y,2.341f,.289f,.126f,.012f,.005f);
            }
            else foreach(int k in signs){
                float cx=x+k*.081f;
                Rod(f.black,V(cx,y,2.326f),V(cx,y,2.335f),.069f,20);
                Rod(f.reflector,V(cx,y,2.335f),V(cx,y,2.337f),.064f,22,.057f);
                Rim(f.steel,V(cx,y,2.34f),X,Y,.059f,.0051f,24);
                Rod(f.clear,V(cx,y,2.337f),V(cx,y,2.342f),.021f,10,.017f);
            }
            for(int i=0;i<14;i++)B(f.clear,x-.15f+i*.023f,y,2.3498f,.002f,.136f,.002f);
            for(int j=0;j<7;j++)B(f.red,side*.648f,belt-.201f+.019f*j,-2.3371f,.285f,.0037f,.004f);
            foreach(int k in signs){
                R(f.steel,side*.647f+.133f*k,belt-.128f,-2.333f,side*.647f+.133f*k,belt-.128f,-2.343f,.0051f,9);
            }
            B(f.rubber,side*.675f,belt-.301f,2.297f,.288f,.069f,.066f,.021f);
            B(f.amber,side*.675f,belt-.302f,2.334f,.267f,.055f,.032f,.014f);
            for(int i=0;i<10;i++)B(f.amber,side*.675f-.111f+i*.024f,belt-.302f,2.352f,.007f,.046f,.006f);
        }
        void Registration(string text,bool ember){
            foreach(int s in signs){
                float z=s<0?-2.318f:2.392f,y=s<0?belt-.255f:sill+.116f;
                B(f.steel,0,y,z,.364f,.165f,.018f,.008f);
                B(f.white,0,y,z+s*.012f,.341f,.146f,.008f,.003f);
                B(f.blue,0,y+.052f,z+s*.016f,.339f,.031f,.003f);
                Label(f.letters,"ALDER REACH",V(0,y+.052f,z+s*.019f),-s*X,Y,.019f);
                Label(f.darkLetters,text,V(0,y-.011f,z+s*.019f),-s*X,Y,.064f);
                foreach(int side in signs)foreach(int t in signs)
                    R(f.metal,.149f*side,y+.052f*t,z+s*.018f,.149f*side,y+.052f*t,z+s*.023f,.0065f,8);
            }
            if(ember){
                B(f.glow,0,roof-.051f,-.25f,.176f,.012f,.087f,.005f);
                foreach(int s in signs){
                    B(f.glow,s*.628f,belt-.176f,2.348f,.262f,.112f,.002f);
                    B(f.tail,.646f*s,belt-.141f,-2.341f,.176f,.014f,.003f);
                    B(f.glow,.675f*s,belt-.301f,2.351f,.114f,.006f,.004f);
                }
            }
        }
    }
}
