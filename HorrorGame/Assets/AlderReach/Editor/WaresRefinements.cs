using System;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
namespace Alder
{
    public sealed partial class HouseWares
    {

        void WallTowel(int n,int s)
        {
            var origin=V(-s*.956f,.39f,1.875f);
            var undo=Quaternion.Euler(0,-s*90,0);
            Remove((m,p)=>{
                var q=undo*(p-origin);
                return q.y>.85f&&q.y<1.381f&&Abs(q.x)<.26f&&q.z>-.19f&&q.z<-.096f;
            });
            At(origin,Y*(s*90));At(V(0,1.423f,-.118f));
            var m=n%4==2?Waffle(n):Towelling;
            var stripe=n%2==0?Trim:Waffle(n+1);
            Vector3 Drape(float u,float v){
                float a=Clamp01((v-.5f)/.123f)*PI;
                float drop=v<.5f?(.5f-v)*1.124f:v>.623f?(v-.623f)*1.242f:0;
                float x=u-.5f;
                float fold=Sin(27*u+Sin(v*4+.428f*n))+.3f*Cos(57*u+n*.14f);
                float z=-Cos(a)*(.036f+.012f*fold+drop*.021f);
                return V(x*.472f+.009f*Sin(21*u+v*4),.028f*Sin(a)-drop*(1+.056f*Sin(7*u+n)),z);
            }
            Grid(m,44,34,Drape,.512f,1.127f,stripe:(i,j)=>j==2||j==4||j==31?stripe:m,reverse:true);
            foreach(int j in sides){
                Cord(t=>Drape(j==1?1:0,t),34,.0042f,m);
                Cord(t=>Drape(t,j==1?1:0),44,.0037f,m);
                Ellipsoid(X*(.324f*j),V(.023f,.024f,.024f),brass,13,7);
            }
            Back();Back();
        }
        void WorkshopFittings(int n)
        {
            Remove((m,p)=>p.x>-.535f&&p.x<-.113f&&p.y>1.082f&&p.y<1.341f&&p.z>.764f&&p.z<1.078f
                ||p.x>.283f&&p.x<.841f&&p.y>1.35f&&p.y<1.95f&&p.z>1.18f&&(p.z<1.259f||m.Contains("b38d50")));
            // A wound industrial hose on a bent steel hook. Let the end hang free.
            var hose=n==1?M("304736","paint",.46f):carbon;
            var support=V(.562f,1.879f,1.229f);
            Rod(support+Z*.067f,support-Z*.099f,.012f,brass);
            Rod(support-Z*.099f,support-Z*.099f+Y*.047f,.013f,brass);
            Vector3 Coil(float t){
                float a=Tau*t*4.48f+n*.4f;
                float r=.217f+.022f*Sin(a*1.22f)+.004f*Sin(a*2.71f)+.012f*t;
                return V(.562f+r*Cos(a),1.663f+1.028f*r*Sin(a),1.233f-.088f*t+.006f*Sin(a*2));
            }
            Cord(Coil,160,.0095f,hose,7);
            var q=Coil(1);
            var tail=q+V(-.065f,-.131f,-.045f);
            Cord(t=>Cubic(q,q+V(-.01f,-.045f,-.022f),tail+V(.01f,.08f,.02f),tail,t),10,.009f,hose,7);
            Rod(tail,tail-Y*.045f,.016f,brass,9);
            At(V(-.309f,1.093f,.933f));
            var cast=M("2f443d","metal",.36f,.396f);
            Turn(0,0,0,cast,24,(0,.129f),(.017f,.13f),(.024f,.119f),(.031f,.098f),(.038f,.096f),
                (.046f,.113f),(.06f,.111f),(.064f,.081f));
            Cabinet(V(0,.086f,0),V(.22f,.071f,.131f),.022f,cast,28);
            foreach(int k in sides){
                float x=.054f*k;
                Cabinet(V(x,.145f,0),V(.075f,.114f,.149f),.022f,cast,24);
                Cabinet(V(x,.201f,0),V(.069f,.046f,.176f),.008f,cast,20);
                Block(x*.384f,.207f,0,.014f,.034f,.169f,steel);
                Rod(V(.136f*k,.096f,0),V(.124f*k,.096f,0),.041f,iron,11);
                foreach(int j in sides){
                    var a=V(.081f*k,.004f,.089f*j);
                    Rod(a,a+Y*.028f,.012f,steel,6);
                }
            }
            Rod(V(-.162f,.096f,0),V(.161f,.096f,0),.022f,steel,12);
            Rod(V(-.212f,.096f,0),V(-.157f,.096f,0),.03f,iron,13);
            var b=V(-.185f,.029f,-.041f);var c=b+V(0,.156f,.123f);
            Rod(b,c,.008f,steel,9);
            foreach(var p in new[]{b,c})Ellipsoid(p,V(.014f,.014f,.014f),steel,10,6);
            Back();
        }
    }
}
