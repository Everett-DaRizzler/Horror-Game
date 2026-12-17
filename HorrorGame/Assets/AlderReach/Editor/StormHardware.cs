using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using static Alder.Kit;
using static Alder.Builder;
using static Alder.Landscape;
using static UnityEngine.Mathf;

namespace Alder
{
    // Road-end ironwork, chain runs and timber barricades use the same surveyed
    // stations as the running surface. The optical faces and latches are real geometry.
    public static partial class StormHardware
    {
        sealed class Finish
        {
            public readonly Material iron=M("4b4943","metal",.58f,.599f),
                zinc=M("918f87","metal",.67f,.51f),tin=M("b2aba0","metal",.727f,.71f),
                rust=M("764735","metal",.434f,.24f),rot=M("44382a","wood",.62f),
                timber=M("716047","wood",.488f),black=M("191c1c","paint",.536f),
                tar=M("454343","asphalt",.655f),white=M("c7c2ad","wood",.68f),
                enamel=M("c45427","paint",.581f),amber=M("ca8625","paint",.566f),
                red=M("a92821","glass",.874f,.91f),buff=M("baae93","paint",.58f),
                reflector=Glow("ffba65",7.4f),redGlass=Glow("eb4420",3.2f),
                cedar=M("423829","bark",.56f),end=M("9d805c","wood",.59f);
        }
        static void BeamEnd(float x,float z,Finish f)
        {
            foreach(int i in new[]{-1,1}){
                Beam(V(x,.04f,z+i*.43f),V(x,.98f,z),.092f,.078f,f.white);
                Box(V(x,.036f,z+i*.43f),V(.126f,.06f,.18f),f.rot);
                Box(V(x,.12f,z+i*.398f),V(.085f,.137f,.053f),f.rust,V(i*-23,0,0));
            }
            Rod(V(x-.076f,.918f,z),V(x+.076f,.918f,z),.027f,f.iron,10);
            Beam(V(x,.29f,z-.334f),V(x,.29f,z+.334f),.046f,.031f,f.iron);
        }
        static void Barricade(Finish f,int side)
        {
            Push(V(1.77f*side,.008f,side*.23f),V(0,side>0?6:-4.5f,side*.81f));
            BeamEnd(-1.23f,0,f);BeamEnd(1.23f,0,f);
            Box(V(0,.286f,.284f),V(2.73f,.151f,.055f),f.rot);
            Box(V(0,.834f,-.114f),V(2.99f,.41f,.064f),f.white);
            Box(V(0,.843f,-.078f),V(3.01f,.444f,.018f),f.rot);
            for(int n=0;n<7;n++){
                float x=-1.47f+.407f*n;
                Quad(V(x,.634f,-.1476f),V(x+.206f,.634f,-.1476f),
                    V(x+.465f,1.035f,-.1476f),V(x+.259f,1.035f,-.1476f),f.enamel);
            }
            foreach(int s in new[]{-1,1})foreach(float y in new[]{.719f,.934f}){
                float x=1.236f*s;
                Rod(V(x,y,-.147f),V(x,y,-.156f),.037f,f.rust,15);
                Rod(V(x,y,-.153f),V(x,y,-.171f),.021f,f.tin,6);
            }
            float gx=side*1.21f;
            Box(V(gx,1.053f,.014f),V(.284f,.23f,.155f),f.iron);
            Box(V(gx,1.146f,.014f),V(.29f,.042f,.169f),f.black);
            Rod(V(gx,1.294f,.054f),V(gx,1.294f,-.063f),.164f,f.iron,24);
            Rod(V(gx,1.294f,-.057f),V(gx,1.294f,-.086f),.147f,f.amber,24);
            Cone(V(gx,1.294f,-.085f),V(gx,1.294f,-.112f),.137f,.108f,Glow("f19329",68),24);
            Rod(V(gx,1.294f,-.114f),V(gx,1.294f,-.116f),.071f,Glow("ffc460",390),22);
            for(int j=0;j<16;j++){
                float a=j*PI*.125f;
                Beam(V(gx+.077f*Sin(a),1.294f+.077f*Cos(a),-.114f),V(gx+.13f*Sin(a),1.294f+.13f*Cos(a),-.093f),.006f,.007f,f.amber);
            }
            Lamp(V(gx,1.305f,-.246f),"ff8c2f",46,2.94f);
            Pop();
        }
        static void Stump(Finish f,float x,float z,float height,float radius)
        {
            Cone(V(x,-.59f,z),V(x,height,z),radius*1.08f,radius,f.rot,10);
            Cone(V(x,height,z),V(x,height+.058f,z),radius+.009f,.007f,f.timber,10);
            foreach(float h in new[]{.114f,height-.225f,height-.092f}){
                Rod(V(x,h-.024f,z),V(x,h+.024f,z),radius+.009f,h==.114f?f.rust:f.iron,12);
                Rod(V(x,h,z-radius*.8f),V(x,h,z-radius-.027f),.017f,f.zinc,6);
            }
        }
        static void Chain(Finish f)
        {
            foreach(int side in new[]{-1,1}){
                float x=2.61f*side;Stump(f,x,0,1.151f,.164f);
                Rod(V(x,.917f,-.095f),V(x,.917f,-.232f),.028f,f.zinc,10);
                Rod(V(x,.904f,-.23f),V(x-side*.148f,.90f,-.23f),.025f,f.rust,10);
                Box(V(x,.712f,-.167f),V(.126f,.18f,.027f),f.amber);
                Box(V(x,.712f,-.183f),V(.074f,.132f,.008f),f.reflector);
            }
            const int count=81;
            for(int i=0;i<count;i++){
                float t=(i+.5f)/count,v=2*t-1,x=2.542f*v;
                var c=V(x,.478f+.444f*v*v,-.227f);
                var forward=V(1,.36f*v,0).normalized;
                var right=Quaternion.AngleAxis(i*90+14*Sin(i*.21f),forward)*V(-forward.y,forward.x,0);
                for(int j=0;j<8;j++){
                    Vector3 Loc(int k)=>c+.042f*Cos(k*PI/4)*forward+.021f*Sin(k*PI/4)*right;
                    Rod(Loc(j),Loc(j+1),.0065f,i%5==0?f.rust:f.iron,5);
                }
            }
            Box(V(.047f,.452f,-.26f),V(.092f,.093f,.061f),f.amber);
            Rod(V(.047f,.451f,-.286f),V(.047f,.451f,-.298f),.014f,f.black);
            for(int j=0;j<3;j++)for(int i=j;i<4;i++){
                float z=3.15f+i*.439f-j*.22f,y=.128f+.36f*j;
                var a=V(-3.72f+.267f*Cos(i*3+j),y,z);var b=a+V(3.6f-.23f*Sin(i+.21f),.079f,.09f);
                Cone(a,b,.24f-.02f*j,.192f,f.cedar,14);
                Cone(b,b+V(.011f,0,0),.182f,.182f,f.end,14);
            }
        }
        static void Gate(Finish f)
        {
            for(int side=-1;side<=1;side+=2){
                float x=3.69f*side;
                Stump(f,x,0,1.58f,.145f);
                var a=V(x-side*.193f,1.295f,0);var b=V(.081f*side,1.295f,0);
                for(int i=0;i<2;i++){
                    Rod(a,b,.049f,i==0?f.zinc:f.iron,16);
                    Rod(a-V(0,.046f,0),a+V(0,.047f,0),.072f,f.rust,14);
                    Rod(b-V(0,.049f,0),b+V(0,.049f,0),.055f,f.iron,14);
                    for(int j=1;j<8;j++){
                        var q=Vector3.Lerp(a,b,j/9f);
                        Rod(q,q-V(.115f*side,0,0),.0499f,f.rust,16);
                    }
                    a.y=b.y=.547f;
                }
                Rod(V(x-side*.193f,1.295f,0),b,.033f,f.iron,12);
                Rod(b,V(b.x,1.295f,0),.052f,f.rust,12);
                Rod(a,V(a.x,1.295f,0),.05f,f.iron,12);
                foreach(float u in new[]{.239f,2.672f}){
                    float px=u*side;
                    Box(V(px,1.21f,-.063f),V(.093f,.203f,.054f),f.iron);
                    Rod(V(px,1.124f,-.075f),V(px,1.124f,-.117f),.122f,f.tin,24);
                    Rod(V(px,1.124f,-.115f),V(px,1.124f,-.125f),.096f,f.redGlass,24);
                }
            }
            Box(V(0,.83f,-.087f),V(.407f,.119f,.092f),f.zinc);
            Box(V(-.052f,.695f,-.137f),V(.108f,.173f,.079f),f.amber);
        }

        static void Closure(Finish f,Way way,bool start,int type)
        {
            var p=way.points;
            Vector3 point=start?p[0]:p[p.Count-1];
            var direction=(point-(start?p[1]:p[p.Count-2])).normalized;
            float yaw=Atan2(direction.x,direction.z)*Rad2Deg;
            // Let the daylight at the broken edge reveal accumulated coarse stone.
            Group("End of grade • "+way.name);
            Push(point+Quaternion.Euler(0,yaw,0)*V(0,-.035f,.59f),V(0,yaw,0));
            if(type==0){Barricade(f,-1);Barricade(f,1);}
            else if(type==1)Chain(f);else Gate(f);
            Pop();Flush(true);
            Group("Washout • "+way.name);
            Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            Vector3 right=Vector3.Cross(Vector3.up,forward);
            for(int i=0;i<24;i++)for(int j=0;j<5;j++){
                Vector3 P(int u,int v){
                    float s=u/12f-1;
                    float w=way.width*(1-v*.089f);
                    float advance=v*(.46f+.16f*Sin(.83f*u)+.14f*Cos(2.61f*u));
                    var b=point+right*(s*w)+forward*advance;
                    b.y=Lerp(point.y-.012f,Ground(b.x,b.z)+.027f-.092f*Abs(s),SmoothStep(0,1,v*.25f))-.125f*Max(0,v-4);
                    return b;
                }
                Quad(P(i,j),P(i,j+1),P(i+1,j+1),P(i+1,j),j<1&&i%4!=0?f.tar:M("756553","gravel",.67f));
            }
            var rng=new System.Random(871+type);float Rand()=> (float)rng.NextDouble();
            for(int i=0;i<134;i++){
                float u=Rand()*2-1;
                var b=point+right*(u*way.width*1.37f)+forward*(.018f+Rand()*4.6f);
                float scale=Lerp(.029f,.58f,Pow(Rand(),2.9f))*(.42f+Abs(u));
                b.y=Ground(b.x,b.z)+.237f*scale;
                Ball(b,V(scale*1.477f,scale,scale*1.34f),M(i%4==0?"43453c":"5d6157","rock",.64f),V(Rand()*15,Rand()*170,Rand()*26));
            }
            Flush(false);
        }
    }
}