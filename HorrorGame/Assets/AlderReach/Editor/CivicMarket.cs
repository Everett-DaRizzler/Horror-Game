using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class CivicFinish
    {
        void Dial(float x,float y,float z,float r,string title,float pointer=0,bool clock=false)
        {
            Push(V(x,y,z));
            Z(0,0,0,.036f,r,carbon,36);
            Z(0,0,-.035f,.007f,.904f*r,porcelain,36);
            Arc(V(0,0,-.042f),.927f*r,.024f*r,brass,0,360,36);
            for(int j=0;j<(clock?60:41);j++){
                float a=(clock?j*6f:225-j*6f)*Deg2Rad;
                var dir=V(Cos(a),Sin(a),0);
                float t=j%5==0?.72f:.794f;
                var center=V(0,0,-.0433f);
                Rod(center+dir*(t*r),center+dir*(.86f*r),r*(j%5==0?.015f:.008f),ink,5);
                if(clock&&j%5==0){
                    int hr=(15-j/5)%12;
                    Text((hr==0?12:hr).ToString(),center+dir*(.578f*r),.155f*r,ink);
                }
            }
            var path=V(Cos(pointer*Deg2Rad),Sin(pointer*Deg2Rad),0);
            Rod(V(0,0,-.048f)-path*(.12f*r),V(0,0,-.048f)+path*(.78f*r),r*.026f,clock?ink:red,6);
            if(clock)Rod(V(0,0,-.052f),V(.286f*r,.302f*r,-.052f),r*.037f,ink,7);
            else if(title!="")Text(title,V(0,-.292f*r,-.045f),.156f*r,ink);
            Z(0,0,-.051f,.007f,.081f*r,brass);
            Pop();
        }
        // On the long runs the market builder makes every carton from five contiguous
        // quads. Keep the authored UVs and tag strips. Sort out entire cartons, never faces.
        void ThinCartons(MeshRenderer renderer)
        {
            var mf=renderer.GetComponent<MeshFilter>();
            var source=mf?mf.sharedMesh:null;
            if(!source||!source.isReadable)return;
            int atlas=System.Array.FindIndex(renderer.sharedMaterials,m=>m&&m.name.StartsWith("Alder • letterpress"));
            if(atlas<0)return;
            var v=source.vertices;
            var tris=source.GetTriangles(atlas);
            bool[] sold=new bool[v.Length];
            int n=0;
            for(int i=0;i+5<tris.Length;i+=6){
                int t=tris[i];
                if(t+19>=v.Length||tris[i+1]!=t+1||tris[i+5]!=t+3)continue;
                if((v[t+4]-v[t+3]).sqrMagnitude>.000001f||(v[t+5]-v[t+2]).sqrMagnitude>.000001f)continue;
                if((v[t+3]-v[t]).magnitude<.078f)continue;
                var centre=(v[t]+v[t+6])*.5f;
                int run=RoundToInt((centre.z-9.566f)/2.904f);
                int tier=RoundToInt((v[t].y-.391f)/.286f);
                bool front=centre.z<9.566f+run*2.904f;
                float sample=.5f+.5f*Sin(centre.x*331.74f+centre.z*88.517f+centre.y*473.184f);
                bool empty=run==0&&!front&&centre.x<14.657f;
                float rate=empty?(tier==5?.28f:tier==0?.56f:tier==3?.966f:.833f):.072f;
                if(sample>=rate)continue;
                for(int j=0;j<20;j++)sold[t+j]=true;
                n++;
            }
            if(n==0)return;
            var copy=Object.Instantiate(source);
            copy.name=source.name+" / sold stock";
            for(int sub=0;sub<source.subMeshCount;sub++){
                var all=source.GetTriangles(sub);
                var keep=new List<int>(all.Length);
                for(int i=0;i<all.Length;i+=3){
                    if(sold[all[i]])continue;
                    keep.Add(all[i]);keep.Add(all[i+1]);keep.Add(all[i+2]);
                }
                copy.SetTriangles(keep,sub,false);
            }
            Save(copy);mf.sharedMesh=copy;EditorUtility.SetDirty(mf);
        }
        void Market()
        {
            // Protect the existing stock atlas and aisle spacing. Wear belongs to the fixtures and
            // the walk line, with small handwritten tags held at the lips of individual shelves.
            for(int i=0;i<5;i++){
                float z=9.566f+i*2.904f;
                Mark(12.501f,.1866f,z,1.234f,2.512f,contact);
                Mark(15.581f,.1866f,z,6.891f,1.335f,contact);
                Mark(15.628f,.1869f,z,5.918f,.984f,soft);
                for(int j=0;j<12;j++){
                    float x=R(13.078f,18.6f),y=z+R(.418f,.828f)*(j%2==0?1:-1);
                    Mark(x,.1863f,y,R(.011f,.053f),R(.091f,.391f),skid,R(46,125));
                }
                for(int j=-1;j<=1;j+=2){
                    float x=12.501f+.308f*j;
                    for(int k=-1;k<=1;k+=2){
                        float at=z+.868f*k;
                        B(x,.252f,at,.116f,.119f,.083f,rubber);
                        B(x,.317f,at,.115f,.021f,.084f,steel);
                    }
                }
                Push(V(12.501f,.18f,z),V(0,90,0));
                for(int j=0;j<6;j++){
                    float y=.193f+j*.286f;
                    B(0,y+.027f,-.348f,1.814f,.006f,.007f,chrome);
                    for(int k=-1;k<=1;k+=2){
                        B(.855f*k,y,-.345f,.064f,.053f,.017f,steel);
                        Rivet(.853f*k,y,-.355f);
                    }
                }
                for(int j=-1;j<=1;j+=2){
                    float x=.504f*j;
                    Y(x,2.348f,0,.13f,.013f,carbon);
                    B(x,2.731f,0,.108f,.024f,.099f,steel);
                }
                Pop();
            }
            Mark(10.934f,.187f,3.299f,1.121f,2.149f,contact);
            Mark(11.973f,.187f,5.132f,3.481f,2.876f,contact);
            Mark(15.151f,.187f,25.304f,7.12f,1.128f,contact);
            // Irregular trolley tracks, wiped arcs at the cooler doors and floor drain staining.
            for(int i=0;i<28;i++){
                float x=R(10.938f,11.971f),z=R(6.6f,23.9f);
                Mark(x,.1867f,z,.025f,R(.092f,.529f),skid,R(-26,23));
                if(i%4==0)Mark(x,.1864f,z,.292f,.388f,stain,R(0,360));
            }
            Footfalls(10.65f,.1874f,7.27f,75,6);
            for(int side=0;side<2;side++){
                Push(V(15.711f,.185f,side==0?2.213f:25.793f),V(0,side==0?180:0,0));
                Mark(0,.002f,-.188f,11.194f,.359f,edge);
                Face(0,.19f,-.035f,11.093f,.374f,edge);
                if(side==0){
                    B(0,1.059f,-.004f,10.986f,.028f,.018f,oak);
                    for(int i=0;i<14;i++)
                        Face(-5.1f+.781f*i,.581f,-.009f,.597f,.914f,streak);
                }
                Pop();
            }
            for(int i=0;i<18;i++){
                float x=10.25f+i*.639f;
                if(i%3==0)B(x,2.916f,14,.008f,.019f,23.58f,steel);
            }
            Change("Market / refrigerated cabinet hardware",.089f);
            Push(V(21.345f,.182f,11.6f),V(0,90,0));
            for(int i=0;i<5;i++){
                float x=(i-2)*2.39f;
                Mark(x,.0054f,-.669f,2.86f,1.259f,contact);
                Mark(x,.0056f,-.906f,2.371f,.279f,edge);
                Mark(x,.0053f,-1.182f,1.88f,.734f,stain,180*(i%2));
                B(x,1.997f,-.764f,2.365f,.016f,.026f,chrome);
                B(x,.043f,-.758f,2.372f,.04f,.035f,rubber);
                for(int j=-1;j<=1;j++){
                    float c=x+.767f*j;
                    Face(c,1.135f,-.739f,.696f,1.567f,streak);
                    for(int s=-1;s<=1;s+=2){
                        float h=1.166f+.695f*s;
                        Y(c-.369f,h-.062f,-.767f,.124f,.021f,steel);
                        Y(c-.369f,h-.038f,-.767f,.069f,.023f,carbon);
                        Y(c+.291f,1.165f+.184f*s-.027f,-.821f,.054f,.018f,chrome);
                        B(c+.291f,1.171f+.194f*s,-.749f,.043f,.062f,.018f,steel);
                    }
                    B(c-.318f,1.174f,-.746f,.022f,1.599f,.016f,carbon);
                    for(int k=0;k<5;k++)Mark(c,.393f+.321f*k,-.537f,.752f,.531f,soft);
                }
                B(x-.93f,2.14f,-.812f,.217f,.081f,.013f,carbon);
                Text(i==3?"--":"38 F",V(x-.927f,2.143f,-.821f),.046f,i==3?older:cream);
                Rivet(x-.818f,2.139f,-.811f);
                Rivet(x+1.118f,2.145f,-.811f);
            }
            Pop();
            Change("Market / price flags and printed specials");
            for(int i=0;i<5;i++){
                float z=9.566f+i*2.904f;
                Push(V(12.501f,.18f,z),V(0,90,0));
                Price(R(-.567f,.623f),.193f+.286f*(1+i%4),-.351f,i,true);
                Pop();
                for(int j=-1;j<=1;j+=2){
                    Push(V(15.58f,.18f,z),V(0,j==1?180:0,0));
                    for(int k=-1;k<=1;k++){
                        int shelf=1+(i+3*k+8+(j>0?1:0))%5;
                        Price(k*1.812f+R(-.65f,.69f),.193f+.286f*shelf,-.354f,i+k+3,false);
                    }
                    Pop();
                }
            }
            // The previously blank wall beside the counter gets a functional public notice rail.
            Push(V(16.578f,1.896f,2.221f),V(0,180,0));
            B(0,0,0,1.744f,1.045f,.043f,mahogany);
            B(0,0,-.024f,1.677f,.985f,.018f,burlap);
            for(int i=-1;i<=1;i+=2)B(0,i*.478f,-.037f,1.667f,.022f,.025f,oak);
            Text("LOCAL  NOTICES",V(0,.374f,-.038f),.069f,ink);
            Clipped(-.59f,.009f,-.04f,.312f,.496f,"MEETING",3,paper);
            Clipped(-.24f,.028f,-.041f,.32f,.461f,"FOR SALE",-2,older);
            Clipped(.136f,.017f,-.042f,.299f,.387f,"BUS TIMES",2,cream);
            Clipped(.526f,-.036f,-.043f,.346f,.578f,"ROAD WORK",5,paper);
            Clipped(-.434f,-.263f,-.051f,.156f,.224f,"NOTICE",11,older);
            Dial(1.451f,.235f,0,.249f,"",-67,true);
            B(0,-.512f,-.041f,1.759f,.032f,.117f,oak);
            X(-.459f,-.491f,-.082f,.142f,.007f,ochre,6);
            Pop();
        }
        void Price(float x,float y,float z,int index,bool special)
        {
            Push(V(x,y,z),V(-9,0,R(-4,4)));
            B(0,0,0,.053f,.037f,.027f,steel);
            B(0,-.039f,-.014f,.116f,.102f,.003f,special?ochre:paper);
            B(0,-.013f,-.016f,.116f,.031f,.001f,special?red:enamel);
            Text(special?"SPECIAL":"LOCAL",V(0,-.012f,-.017f),.015f,cream);
            Text((1+index%4)+".39",V(0,-.054f,-.017f),.026f,ink);
            Pop();
        }
    }
}