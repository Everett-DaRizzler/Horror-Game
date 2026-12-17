using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            const float Deck=.39f, Hall=.89f, Rear=.112f, EntranceWidth=1.078f;
            static float DoorAxis(Plan p)=>p.small?1.721f:1.924f;
            static float Lid(Plan p)=>Min(p.rise-.321f,3.102f);

            // An inner plaster return follows the very same window and door cuts as the clapboard.
            void Lining(float half,float top,List<Opening> holes,int lod)
            {
                void Strip(float l,float r,float a,float b){
                    if(r-l<.002f||b-a<.002f)return;
                    B((l+r)*.5f,(a+b)*.5f,.069f,r-l,b-a,.136f,plaster);
                    if(a>Deck+.01f||lod!=0)return;
                    B((l+r)*.5f,Deck+.074f,.146f,r-l,.148f,.028f,frame);
                    B((l+r)*.5f,Deck+.149f,.153f,r-l,.023f,.035f,cedar);
                }
                float prev=-half;
                foreach(var h in holes){
                    Strip(prev,h.x-h.w,.34f,top);
                    Strip(h.x-h.w,h.x+h.w,.34f,h.y);
                    Strip(h.x-h.w,h.x+h.w,h.h,top);
                    prev=h.x+h.w;
                }
                Strip(prev,half,.34f,top);
            }
            void Rooms(Plan p,int lod)
            {
                float x=p.x-.078f,z=p.z-.078f,top=Lid(p),height=top-Deck;
                B(0,Deck-.035f,0,x*2,.064f,z*2,frame);
                Panel(V(-x,Deck,z),V(x,Deck,z),V(x,Deck,-z),V(-x,Deck,-z),
                    boards,.19f,.04f,2*x/2.746f,2*z/2.049f);
                B(0,top+.063f,0,2*x,.126f,2*z,plaster);
                float at=DoorAxis(p);
                foreach(int s in new[]{-1,1}){
                    float rear=(z+Rear)*.5f;
                    B(s*Hall,Deck+height*.5f,rear,.124f,height,z-Rear,plaster);
                    void Segment(float l,float r,float a){
                        B(s*(l+r)*.5f,(top+a)*.5f,Rear,r-l,top-a,.124f,plaster);
                        if(a>Deck||lod>0)return;
                        foreach(int k in new[]{-1,1}){
                            B(s*(l+r)*.5f,Deck+.074f,Rear+k*.074f,r-l,.148f,.028f,frame);
                            B(s*(l+r)*.5f,Deck+.153f,Rear+k*.081f,r-l,.024f,.039f,cedar);
                        }
                    }
                    Segment(Hall-.062f,at-.5f,Deck);
                    Segment(at-.5f,at+.5f,Deck+2.099f);
                    Segment(at+.5f,x,Deck);
                    if(lod==0){
                        B(s*(x-.04f),top-.038f,0,.085f,.078f,2*z,trim);
                        B(0,top-.038f,s*(z-.04f),2*x,.078f,.085f,trim);
                    }
                    foreach(int k in new[]{-1,1}){
                        float jamb=s*(at+k*.533f);
                        B(jamb,Deck+1.06f,Rear,.084f,2.126f,.184f,frame);
                        B(s*Hall+k*.071f,Deck+.074f,rear,.024f,.148f,z-Rear,frame);
                        if(lod>0)continue;
                        B(s*Hall+k*.082f,top-.039f,rear,.046f,.078f,z-Rear,trim);
                    }
                    B(s*at,Deck+2.124f,Rear,1.182f,.089f,.191f,frame);
                    B(s*at,Deck+.008f,Rear,1.02f,.018f,.149f,cedar);
                    if(lod==0){
                        float mid=(x+Hall)*.5f;
                        B(s*mid,top-.042f,Rear-.082f,x-Hall,.084f,.063f,trim);
                        B(s*mid,top-.042f,Rear+.082f,x-Hall,.084f,.063f,trim);
                        // Recessed switch, outlet and old wall register details on the long walls.
                        for(int n=0;n<2;n++){
                            float u=s*(x-.407f-n*.286f);
                            B(u,Deck+.328f,Rear-.073f,.082f,.124f,.021f,china);
                            for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2)
                                B(u+j*.009f,Deck+.33f+k*.024f,Rear-.086f,.004f,.014f,.004f,dark);
                        }
                        B(s*(x-(p.small?1.077f:1.76f)),Deck+.113f,Rear-.098f,.471f,.174f,.035f,zinc);
                        for(int k=0;k<7;k++)B(s*(x-(p.small?1.077f:1.76f)),Deck+.056f+k*.019f,Rear-.12f,.432f,.009f,.011f,dark);
                    }
                }
                if(lod==0){
                    B(0,Deck+.006f,z*.493f,1.242f,.012f,z*.742f,wool);
                    Panel(V(-.604f,Deck+.013f,z*.854f),V(.604f,Deck+.013f,z*.854f),V(.604f,Deck+.013f,z*.135f),
                        V(-.604f,Deck+.013f,z*.135f),floorRug,0,0,1,2);
                    B(p.Door,Deck+.009f,-z+1.54f,1.21f,.018f,.623f,cloth);
                    for(int k=-1;k<=1;k+=2)B(p.Door+k*.531f,Deck+.02f,-z+1.54f,.048f,.005f,.623f,flat);
                }
            }

            void Inhabit(Transform t,Plan p,int number)
            {
                float x=p.x,z=p.z,top=Lid(p),height=top-Deck;
                float at=DoorAxis(p);
                int side=p.bay==0?(p.id%2==0?1:-1):-p.bay;
                // Clear passage through both external entries. These proxies also stop the rain indoors.
                Pad(t,0,Deck-.195f,0,2*x+.061f,.39f,2*z+.058f);
                Pad(t,0,top+.083f,0,2*x+.12f,.166f,2*z+.12f);
                foreach(int s in new[]{-1,1}){
                    Pad(t,s*(x-.047f),Deck+height*.5f,0,.186f,height,2*z+.062f);
                    float d=s<0?p.Door:0;
                    float l=d-EntranceWidth*.5f,r=d+EntranceWidth*.5f;
                    Pad(t,(l-x)*.5f,Deck+height*.5f,s*(z-.047f),x+l,height,.186f);
                    Pad(t,(r+x)*.5f,Deck+height*.5f,s*(z-.047f),x-r,height,.186f);
                    Pad(t,d,(top+2.514f)*.5f,s*(z-.047f),EntranceWidth,top-2.514f,.186f);
                    Pad(t,s*Hall,Deck+height*.5f,(z+Rear)*.5f,.124f,height,z-Rear);
                    Pad(t,s*(Hall+at-.5f)*.5f,Deck+height*.5f,Rear,at-.5f-Hall+.018f,height,.146f);
                    Pad(t,s*(x+at+.5f)*.5f,Deck+height*.5f,Rear,x-at-.5f+.019f,height,.146f);
                    Pad(t,s*at,(top+Deck+2.08f)*.5f,Rear,1f,top-Deck-2.08f,.167f);
                }
                string address=(103+2*number)+(p.small?" River Road":" Cedar Avenue");
                bool locked=number%4==0;
                Transform previous=Kit.parent;
                Kit.parent=t;
                AccessBuilder.Door(address,V(p.Door,Deck,-z+.024f),EntranceWidth,2.123f,0,locked,number%3==0?0:2);
                AccessBuilder.Door(address,V(0,Deck,z-.024f),EntranceWidth,2.123f,180,locked,0);
                foreach(int s in new[]{-1,1})
                    AccessBuilder.Door(address+(s==side?" bedroom":" washroom"),V(s*at,Deck,Rear),
                        .976f,2.075f,0,false,0,s<0);
                Decorate(t,p,number,side,address);
                Kit.parent=previous;
            }
        }
    }
}
