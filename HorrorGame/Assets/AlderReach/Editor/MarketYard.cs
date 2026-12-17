using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        public void Yard()
        {
            Apron();
            Layer("side elevation • closeboarding and parapet flashing");
            Push(V(15.78f,0,1.93f));
            Closeboards(11.746f,2.992f,.179f,-.027f);
            B(0,.185f,-.026f,11.758f,.136f,.127f,wet);
            B(0,3.168f,-.076f,11.818f,.139f,.147f,moulding);
            B(0,3.218f,-.151f,11.872f,.038f,.047f,galvanized);
            for(int i=0;i<64;i++){
                float x=-5.834f+i*.183f;
                B(x,3.65f,-.163f,.012f,.857f,.018f,moulding);
                if(i%2==0)Stud(x,4.022f,-.173f,iron,.008f);
            }
            foreach(int sign in Both){
                B(sign*5.815f,1.703f,-.071f,.126f,2.977f,.079f,putty);
                B(sign*5.811f,.356f,-.099f,.135f,.31f,.092f,iron);
            }
            Pop();End();
            Layer("back elevation • freezer vents, cap and board ends");
            Push(V(21.653f,0,14),V(0,-90,0));
            Closeboards(24.12f,3.493f,.188f,-.012f,.189f);
            B(0,.172f,-.027f,24.19f,.142f,.119f,wet);
            B(0,3.786f,-.057f,24.18f,.269f,.151f,iron);
            B(0,3.94f,-.103f,24.284f,.056f,.227f,galvanized);
            B(0,3.636f,-.153f,24.213f,.038f,.036f,nickel);
            foreach(float x in new[]{-11.878f,-4.521f,3.948f,11.851f})Drainpipe(x,3.66f);
            foreach(float x in new[]{-8.73f,-7.5f,-3.262f,-1.932f,1.183f,2.457f})Vent(x,2.767f,.895f,.576f);
            Pop();End();
            Layer("north return • pipework and clerestory louvers");
            Push(V(15.78f,0,26.078f),V(0,180,0));
            Closeboards(11.736f,3.493f,.188f,-.012f,.193f);
            B(0,.172f,-.031f,11.76f,.141f,.114f,wet);
            B(0,3.785f,-.052f,11.806f,.258f,.162f,iron);
            B(0,3.94f,-.096f,11.852f,.056f,.228f,galvanized);
            foreach(float x in new[]{-3.935f,-2.575f,2.371f,3.732f})Vent(x,2.675f,1.08f,.665f);
            foreach(float x in new[]{-5.579f,5.573f})Drainpipe(x,3.68f);
            R(-5.532f,2.171f,-.123f,5.561f,2.171f,-.123f,.027f,iron);
            for(int i=0;i<10;i++)B(-5.301f+i*1.12f,2.172f,-.081f,.035f,.105f,.147f,galvanized);
            Pop();End();
            Layer("utility service • porcelain dials, bowed conduit and meter housings");
            Push(V(11.281f,.116f,1.881f));
            Meter();
            Pop();
            Push(V(21.731f,.116f,3.862f),V(0,-90,0));
            Meter();
            Pop();End(58);
            Cycle();
            Receiving();
        }

        void Apron()
        {
            Layer("back lane • slab edges, patched joints and service drains");
            // The three slabs meet at a shared top elevation. Thickened skirt and shallow
            // toe are continuous across the ground even near the graded road shoulders.
            void Slab(float left,float right,float z0,float z1){
                float x=(left+right)/2,z=(z0+z1)/2,w=right-left,d=z1-z0;
                B(x,-.166f,z,w,.542f,d,concrete);
                Solid("Delivery apron",V(x,-.166f,z),V(w,.542f,d));
                int nx=Max(1,RoundToInt(w/2.38f)),nz=Max(1,RoundToInt(d/2.38f));
                Tread(left,right,z0,z1,.106f,parking);
                for(int i=1;i<nx;i++)B(left+w*i/nx,.107f,z,.012f,.002f,d,wet);
                for(int j=1;j<nz;j++)B(x,.106f,z0+d*j/nz,w,.002f,.012f,wet);
            }
            Slab(9.992f,25.996f,-1.102f,1.934f);
            Slab(21.641f,25.996f,1.934f,26.067f);
            Slab(9.992f,25.996f,26.067f,27.962f);
            foreach(float z in new[]{3.514f,14.954f,22.835f}){
                B(25.345f,.108f,z,.514f,.006f,.746f,iron);
                B(25.345f,.112f,z,.458f,.003f,.695f,black);
                for(int i=0;i<15;i++)B(25.345f,.116f,z-.324f+.046f*i,.456f,.009f,.018f,galvanized);
                B(25.345f,.121f,z,.026f,.008f,.707f,iron);
            }
            // A ground-level beveled service entrance reaches the residential lane.
            for(int sign=0;sign<2;sign++){
                float z=sign==0?2.81f:21.655f;
                Quad(V(25.996f,.105f,z-1.74f),V(25.996f,.105f,z+1.74f),
                     V(29.554f,.018f,z+2.314f),V(29.554f,.018f,z-2.314f),wet);
                foreach(int s in Both){
                    Quad(V(25.996f,.105f,z+1.74f*s),V(29.554f,.018f,z+2.314f*s),
                         V(29.554f,-.492f,z+2.314f*s),V(25.996f,-.492f,z+1.74f*s),concrete);
                }
                Push(V(27.775f,-.0395f,z),V(0,0,-1.401f));
                Solid("Service lane taper",Vector3.zero,V(3.558f,.202f,3.48f));Pop();
            }
            End();
        }

        void Vent(float x,float y,float w,float h)
        {
            B(x,y,-.066f,w,h,.087f,iron);
            B(x,y,-.111f,w-.064f,h-.064f,.018f,black);
            int n=RoundToInt(h/.063f);
            for(int i=0;i<n-1;i++)
                B(x,y-h*.5f+(i+1)*h/n,-.135f,w-.061f,.019f,.077f,galvanized,-28);
            B(x,y+h*.5f,-.123f,w+.048f,.049f,.229f,putty,-7);
            B(x,y-h*.5f,-.113f,w+.031f,.027f,.183f,galvanized);
            foreach(int sign in Both) B(x+w*.472f*sign,y,-.114f,.027f,h,.063f,galvanized);
        }
        void Drainpipe(float x,float top)
        {
            Tube(.042f,galvanized,V(x,top,-.164f),V(x,top-.16f,-.164f),V(x,top-.314f,-.104f),
                V(x,.282f,-.104f),V(x,.166f,-.26f));
            foreach(float y in new[]{.354f,1.752f,3.131f}){
                R(x,y-.027f,-.104f,x,y+.027f,-.104f,.048f,iron,12);
                B(x,y,-.053f,.153f,.034f,.059f,galvanized);
                foreach(int s in Both)Stud(x+s*.062f,y,-.086f,nickel,.008f);
            }
            R(x,.171f,-.255f,x,.163f,-.267f,.041f,black,12);
            B(x,.121f,-.396f,.227f,.03f,.44f,wet);
        }

        void Meter()
        {
            foreach(float x in new[]{-.218f,.031f,.169f,.412f}){
                float top=x<.15f?2.593f:2.347f;
                R(x,.014f,-.09f,x,top,-.09f,x<0?.023f:.017f,galvanized,12);
                foreach(float y in new[]{.168f,.814f,1.945f,2.183f}){
                    R(x,y-.028f,-.09f,x,y+.028f,-.09f,.026f,nickel,10);
                    B(x,y,-.049f,.098f,.03f,.093f,iron);
                    Stud(x+.041f,y,-.096f,iron,.006f);
                }
            }
            foreach(int j in new[]{0,1}){
                float x1=j==0?-.218f:.169f,x2=j==0?.031f:.412f;
                float top=j==0?2.593f:2.347f;
                Tube(.018f,galvanized,V(x1,top,-.09f),V(x1+.021f,top+.062f,-.09f),
                    V(x1+.055f,top+.077f,-.09f),V(x2-.052f,top+.077f,-.09f),V(x2-.017f,top+.062f,-.09f),V(x2,top,-.09f));
            }
            foreach(float x in new[]{-.099f,.297f}){
                float y=x<0?1.528f:1.229f;
                B(x,y,-.113f,.339f,.529f,.177f,iron);
                B(x,y,-.208f,.333f,.501f,.044f,galvanized);
                B(x,y+.276f,-.134f,.368f,.039f,.256f,nickel,-6);
                B(x,y-.184f,-.234f,.198f,.068f,.008f,putty);
                Text(x<0?"1862 - A":"1862 - B",V(x,y-.187f,-.241f),.021f,iron);
                foreach(int sign in Both)
                    foreach(int s in Both)Stud(x+.143f*sign,y+.221f*s,-.232f,iron,.0074f);
                if(x<0){
                    R(x,y+.048f,-.218f,x,y+.048f,-.294f,.137f,iron,28);
                    R(x,y+.048f,-.29f,x,y+.048f,-.323f,.127f,nickel,28);
                    R(x,y+.048f,-.322f,x,y+.048f,-.327f,.114f,paper,28);
                    for(int i=0;i<4;i++){
                        float left=x-.072f+i*.048f;
                        R(left,y+.074f,-.327f,left,y+.074f,-.331f,.021f,iron,16);
                        R(left,y+.074f,-.331f,left,y+.074f,-.332f,.018f,putty,16);
                        float a=i*1.42f;
                        R(left,y+.074f,-.334f,left+.016f*Cos(a),y+.074f+.015f*Sin(a),-.334f,.0015f,black,4);
                    }
                    B(x,y+.023f,-.332f,.117f,.026f,.005f,iron);
                    Text("48297",V(x,y+.023f,-.336f),.019f,paper);
                    R(x,y+.048f,-.336f,x,y+.048f,-.366f,.113f,Glass("b4c3be",.2f),24);
                }else{
                    B(x+.097f,y,-.253f,.021f,.078f,.044f,iron);
                    B(x,y+.133f,-.239f,.201f,.049f,.019f,yellow);
                    Text("SERVICE",V(x,y+.131f,-.252f),.022f,black);
                    for(int j=0;j<5;j++)B(x,y-.047f+j*.022f,-.234f,.131f,.011f,.019f,iron,-26);
                }
            }
        }
    }
}
