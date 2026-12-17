using System;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed class ShedStories
    {
        readonly Material wood=M("925f37","wood",.3f),pine=M("bc915c","wood",.32f),
            black=M("242521","plain",.24f),bright=M("b8b9ae","metal",.49f,.45f),
            blue=M("335357","paint",.35f),red=M("a24b33","paint",.28f),
            leaf=M("638242","plain",.32f),dark=M("384528","plain",.23f),
            paper=M("dfd2a8","plain",.24f),brass=M("c59547","metal",.45f,.4f);
        static void B(float x,float y,float z,float w,float h,float d,Material m)
            =>Box(V(x,y,z),V(w,h,d),m);
        static void Bar(float x,float a,float b,float z,float r,Material m,int sides=12)
            =>Rod(V(x,a,z),V(x,b,z),r,m,sides);
        public static void Build(Transform root)
        {
            var old=Kit.parent;var mx=Kit.local;
            try
            {
                var pass=new ShedStories();
                Kit.parent=root;Kit.local=Matrix4x4.identity;
                int i=0;
                foreach(var a in UnityEngine.Object.FindObjectsByType<AccessPoint>()
                    .Where(a=>a.gameObject.scene==root.gameObject.scene && a.kind==AccessPoint.Kind.Door &&
                        a.label.EndsWith(" Cedar Avenue shed",StringComparison.Ordinal))
                    .OrderBy(a=>a.label,StringComparer.Ordinal))
                {
                    string name=a.label+" • "+new[]{"Puncture repairs","Spring planting","River tackle","Timber stock"}[i%4];
                    int n=i++;
                    if(root.Cast<Transform>().Any(t=>t.name==name))continue;
                    var frame=a.transform.parent.parent;
                    Group(name);
                    // The slab surface is at .1705. Use the protected space under the bench
                    // and the recess between the right rack and the end of the bench.
                    Push(V(0,.1705f,0));
                    try {
                        switch(n%4){
                            case 0:pass.Cycle(n/4);break;
                            case 1:pass.Garden(n/4);break;
                            case 2:pass.Fishing(n/4);break;
                            case 3:pass.Timber(n/4);break;
                        }
                    } finally {Pop();}
                    var go=Flush(false);
                    go.transform.SetPositionAndRotation(frame.position,frame.rotation);
                    var lod=go.AddComponent<LODGroup>();
                    lod.SetLODs(new[]{new LOD(.092f,new[]{go.GetComponent<Renderer>()})});
                    lod.RecalculateBounds();
                }
                Builder.Status("Workshop detail • "+i+" sheds, cycle repairs, seedlings, tackle and timber");
            } finally {Kit.local=mx;Kit.parent=old;}
        }
        // Wheel leans against the underside of the apron. Crossed spokes alternate hub flanges.
        void Cycle(int k)
        {
            Push(V(-.823f,.343f,.936f),V(9,4-k*3,0));
            Vector3 P(float a,float r,float z=0)=>V(r*Cos(a),r*Sin(a),z);
            for(int i=0;i<64;i++){
                float a=i*PI/32,b=a+PI/32;
                Rod(P(a,.319f),P(b,.319f),.028f,black,9);
                Rod(P(a,.288f),P(b,.288f),.011f,bright,7);
                Rod(P(a,.309f,-.027f),P(b,.309f,-.027f),.003f,paper,4);
                if(i%2==0){
                    float z=i%4==0?.033f:-.033f;
                    Rod(P(a+(i%8<4?.56f:-.56f),.029f,z),P(a,.287f),.0016f,bright,4);
                }
            }
            Rod(V(0,0,-.079f),V(0,0,.079f),.016f,bright);
            for(int s=-1;s<=1;s+=2){
                Rod(V(0,0,.029f*s),V(0,0,.039f*s),.041f,bright,16);
                Rod(V(0,0,.053f*s),V(0,0,.068f*s),.025f,black,6);
            }
            Rod(P(1,.286f),P(1,.248f),.005f,brass,6);
            Pop();
            Push(V(1.386f,0,.914f),V(0,12*k-12,0));
            B(0,.018f,0,.367f,.036f,.154f,black);
            Bar(0,.035f,.657f,0,.041f,k%2==0?red:blue);
            Bar(0,.653f,.68f,0,.045f,black);Bar(0,.68f,.911f,0,.017f,bright);
            Rod(V(-.198f,.911f,0),V(.198f,.911f,0),.028f,black);
            for(int j=0;j<25;j++){
                Vector3 Hose(int h)=>V(.041f+.147f*Sin(h*.094f),.067f+.646f*h/25,-.048f-.061f*Sin(h*.16f));
                Rod(Hose(j),Hose(j+1),.009f,black,6);
            }
            Rod(V(.137f,.709f,-.004f),V(.025f,.709f,0),.013f,brass);
            Pop();
            B(-.015f,.941f,.924f,.184f,.039f,.132f,red);
            B(-.015f,.961f,.924f,.169f,.005f,.114f,paper);
            for(int i=0;i<3;i++)Bar(-.067f+i*.051f,.964f,.968f,.927f,.021f,black);
        }
        void Plant(float x,float y,float z,float r,int seed)
        {
            Push(V(x,y,z));
            Cone(Vector3.zero,V(0,r*1.63f,0),.61f*r,r*.94f,seed%3==2?blue:red,16);
            Bar(0,1.36f*r,1.66f*r,0,r,red,16);
            Bar(0,1.66f*r,1.68f*r,0,.84f*r,black,16);
            float h=(3.43f+.54f*Sin(seed))*r;
            Bar(0,1.67f*r,h,0,.036f*r,dark,5);
            for(int i=0;i<8;i++){
                float a=2.4f*i+seed,b=r*(1.13f-.052f*i);
                var p=V(0,Lerp(1.95f*r,h,i/7f),0);
                var m=p+V(Cos(a)*b*.56f,b*.429f,Sin(a)*b*.56f);
                var e=p+V(Cos(a)*b,b*.261f,Sin(a)*b);
                var w=V(-Sin(a),0,Cos(a))*.27f*b;
                foreach(int s in new[]{-1,1}){
                    var edge=m+s*w-Vector3.up*b*.109f;
                    Tri(p,edge,m,leaf);Tri(m,edge,p,dark);
                    Tri(m,edge,e,leaf);Tri(e,edge,m,dark);
                }
            }
            Pop();
        }
        void Crate(float x,float z,float w,float d)
        {
            B(x,.021f,z,w,.042f,d,wood);
            for(int s=-1;s<=1;s+=2){
                B(x+s*(w/2-.014f),.146f,z,.028f,.208f,d,pine);
                for(int i=0;i<3;i++){
                    B(x,.076f+i*.074f,z+s*(d/2+.009f),w,.062f,.018f,wood);
                    Rod(V(x+s*(w/2-.014f),.076f+i*.074f,z-d/2),
                        V(x+s*(w/2-.014f),.076f+i*.074f,z-d/2-.021f),.006f,black,6);
                }
            }
        }
        void Garden(int k)
        {
            Crate(1.412f,.91f,.539f,.592f);
            for(int j=0;j<4;j++)Plant(1.412f+(j%2==0?.12f:-.12f),.042f,j<2?.77f:1.045f,.114f,k+j);
            B(-.83f,.026f,.949f,.881f,.052f,.354f,black);
            for(int j=0;j<8;j++)Plant(-1.145f+.206f*(j%4),.052f,j<4?.864f:1.033f,.078f,k+j);
            Plant(-.009f,.9215f,.914f,.093f,k+4);
            Plant(-.647f,.9215f,.909f,.089f,k);
        }
        void Fishing(int k)
        {
            B(1.418f,.041f,1.087f,.544f,.082f,.298f,wood);
            B(1.418f,1.221f,1.261f,.534f,.073f,.212f,wood);
            for(int j=0;j<3;j++){
                Push(V(1.239f+j*.174f,.081f,1.073f),V(5,0,0));
                var mat=(j+k)%2==0?blue:red;
                float h=1.962f-.171f*((k+j)%3);
                Bar(0,0,.318f,0,.024f,pine);
                Cone(V(0,.318f,0),V(0,h,0),.015f,.003f,mat,10);
                Bar(0,.293f,.321f,0,.025f,brass);
                B(0,.224f,-.037f,.027f,.081f,.082f,black);
                Rod(V(-.043f,.226f,-.093f),V(.043f,.226f,-.093f),.069f,black,18);
                Rod(V(-.046f,.226f,-.093f),V(.046f,.226f,-.093f),.053f,brass,18);
                Rod(V(0,.226f,-.093f),V(0,h,-.035f),.0017f,paper,4);
                for(int i=0;i<6;i++){
                    float y=Lerp(.385f,h-.023f,i/5f);
                    Bar(0,y,y+.016f,0,.017f-.002f*i,brass);
                    Rod(V(0,y,0),V(0,y,-.093f+.058f*y/h),.0035f,bright,5);
                }
                Pop();
            }
            B(-.817f,.134f,.97f,.674f,.268f,.342f,blue);
            B(-.817f,.28f,.97f,.694f,.032f,.362f,bright);
            B(-.817f,.443f,1.134f,.68f,.294f,.033f,blue);
            for(int i=0;i<7;i++){
                float u=-1.126f+.102f*i;
                B(u,.326f,.965f,.009f,.062f,.31f,black);
                if(i<6)Ball(V(u+.05f,.323f,.969f),V(.046f,.051f,.179f),i%2==0?red:brass);
            }
            for(int i=0;i<3;i++){
                float u=-.077f+.066f*i;
                Ball(V(u,.952f,.936f),V(.049f,.06f,.105f),red);
                Rod(V(u,.952f,.937f),V(u,.952f,.833f),.015f,paper,9);
            }
        }
        void Timber(int k)
        {
            Crate(1.414f,.933f,.563f,.576f);
            for(int i=0;i<9;i++){
                float h=.492f+.824f*(.5f+.5f*Sin(i*11+k));
                float u=1.256f+.152f*(i%3),v=.773f+.156f*(i/3);
                Box(V(u,.042f+h/2,v),V(.117f,h,.072f),i%3==0?pine:wood,V(0,13*Cos(i),0));
            }
            for(int j=0;j<6+k;j++){
                float y=.031f+.062f*j;
                Box(V(-.827f,y,.933f),V(.91f-.015f*j,.062f,.244f),j%3==1?wood:pine,V(0,4*Cos(j),0));
            }
            for(int i=0;i<3;i++)Box(V(-.017f,.9365f+.03f*i,.976f),V(.109f,.03f,.28f),i==1?wood:pine,V(0,9*Cos(i),0));
            Rod(V(-.669f,.928f,.803f),V(-.62f,.928f,1.018f),.007f,red,6);
        }
    }
}
