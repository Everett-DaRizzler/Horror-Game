using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class CivicFinish
    {
        readonly List<(Vector3 seat,float angle)> seats=new List<(Vector3,float)>();
        void ReadChairs(MeshRenderer rd,int slot)
        {
            var mf=rd.GetComponent<MeshFilter>();
            if(!mf||!mf.sharedMesh||!mf.sharedMesh.isReadable)return;
            var mesh=mf.sharedMesh;
            var vertices=mesh.vertices;
            var ix=mesh.GetTriangles(slot);
            // The authored room jitters each seat. Recover the precise stamped pair (seat and back)
            // from their material slot, so even the stray folding chair gets aligned wear and edging.
            Vector3 Centre(int t)
            {
                var p=Vector3.zero;
                for(int k=0;k<36;k+=6)p+=vertices[ix[t+k]]+vertices[ix[t+k+2]];
                return p/12;
            }
            for(int i=0;i+71<ix.Length;i+=36){
                var a=Centre(i);var b=Centre(i+36);var d=b-a;
                if(Abs(a.y-.929f)>.003f||Abs(d.y-.317f)>.002f)continue;
                d.y=0;if(Abs(d.magnitude-.238f)>.004f)continue;
                seats.Add((a,Atan2(d.x,d.z)*Rad2Deg));
                i+=36;
            }
        }
        void Hall()
        {
            // Chestnut dado below narrow vertical boards, with a rubbed hand rail and iron knee braces.
            for(int side=-1;side<=1;side+=2){
                Push(V(side*7.841f,.48f,7),V(0,side*90,0));
                for(int i=0;i<84;i++){
                    float x=(i-41.5f)*.1616f;
                    Upright(x,.523f,-.017f,.1587f,1.046f,.032f,R(0,1)>.63f?firDeep:mahogany);
                    Upright(x,2.196f,-.012f,.159f,2.301f,.021f,R(0,1)>.58f?edgegrain:oak);
                    B(x-.072f,2.189f,-.025f,.007f,2.294f,.008f,mahogany);
                    Upright(x,.081f,-.039f,.159f,.162f,.022f,mahogany);
                    if(i%3==0)Rivet(x,.991f,-.034f,.005f);
                }
                B(0,.086f,-.051f,13.584f,.138f,.028f,mahogany);
                B(0,.164f,-.052f,13.592f,.024f,.039f,oak);
                B(0,1.036f,-.048f,13.585f,.084f,.049f,mahogany);
                X(-6.796f,1.082f,-.079f,13.592f,.018f,oak);
                B(0,3.307f,-.028f,13.571f,.139f,.047f,mahogany);
                Face(0,.331f,-.078f,13.563f,.652f,edge);
                Mark(0,.002f,-.284f,13.571f,.555f,edge);
                for(int i=0;i<4;i++){
                    float x=(i*3.96f-6.08f)*(-side);
                    B(x,.236f,-.102f,.227f,.471f,.102f,mahogany);
                    B(x,.469f,-.136f,.241f,.04f,.067f,oak);
                    B(x,3.204f,-.145f,.198f,.184f,.042f,carbon);
                    Beam(V(x,2.798f,-.099f),V(x,3.368f,-.977f),.119f,.138f,mahogany);
                    for(int k=-1;k<=1;k+=2){
                        Rivet(x+.067f*k,3.158f,-.167f,.013f);
                        Rivet(x+.067f*k,3.251f,-.167f,.013f);
                    }
                    Mark(x,.003f,-.189f,.61f,.523f,contact);
                }
                Pop();
            }
            for(int j=0;j<4;j++){
                float z=.92f+3.96f*j;
                for(int side=-1;side<=1;side+=2){
                    for(int dir=-1;dir<=1;dir+=2){
                        float x=side*3.836f;
                        B(x,3.919f,z+.086f*dir,.36f,.159f,.018f,carbon);
                        if(dir==1)for(int k=0;k<3;k++)Z(x-.12f+k*.12f,3.921f,z+.108f,.216f,.024f,steel,6);
                    }
                }
            }
            // Floor joints, short scuffs in traffic lanes, mat under the vestibule threshold.
            for(int i=0;i<56;i++){
                for(int j=-1;j<=1;j++){
                    float x=4.45f*j+R(-2f,2f),z=.09f+.177f*i;
                    B(x,.4802f,z,.0021f,.001f,.174f,mahogany);
                    if(i%4==0)Mark(x,.481f,z,.272f,.113f,stain);
                }
            }
            for(int i=0;i<53;i++)
                Mark(i%2==1?R(-5.281f,-3.43f):R(3.654f,5.465f),.4816f,R(1.4f,8.6f),R(.019f,.063f),R(.083f,.342f),skid,R(-44,43));
            Mat(-5.73f,.48f,1.494f,2.211f,1.215f);
            Footfalls(-5.64f,.482f,2.21f,9,8);
            Change("Hall / trimmed seats and assembly programs",.064f);
            int index=0;
            foreach(var chair in seats){
                Push(V(chair.seat.x,.48f,chair.seat.z),V(0,chair.angle,0));
                Mark(0,.0017f,0,.779f,.762f,soft);
                for(int s=-1;s<=1;s+=2){
                    for(int e=-1;e<=1;e+=2)Mark(.219f*s,.0023f,.221f*e,.156f,.163f,contact);
                    Rivet(.182f*s,.749f,.215f,.009f);
                    B(.204f*s,.449f,0,.009f,.028f,.393f,steel);
                }
                X(-.204f,.45f,-.199f,.408f,.014f,porcelain,8);
                X(-.202f,.851f,.237f,.404f,.011f,porcelain,9);
                // A gently pressed back with a deeper centre than the flat steel infill.
                Vector3 Lip(int j,int k,int side){
                    float u=j/12f;
                    float rise=Sin(PI*u);
                    float level=k==0?.674f-.016f*rise:.858f+.017f*rise;
                    return V((u-.5f)*.41f,level,.238f+side*(.0157f+.012f*rise));
                }
                for(int k=0;k<12;k++){
                    var a=Lip(k,1,-1);var b=Lip(k+1,1,-1);
                    var c=Lip(k+1,1,1);var d=Lip(k,1,1);
                    Quad(a,b,c,d,porcelain);
                    Quad(Lip(k,0,-1),Lip(k+1,0,-1),b,a,porcelain);
                    Quad(Lip(k+1,0,1),Lip(k,0,1),d,c,porcelain);
                    Quad(Lip(k+1,0,-1),Lip(k,0,-1),Lip(k,0,1),Lip(k+1,0,1),steel);
                }
                for(int s=-1;s<=1;s+=2){
                    Z(.182f*s,.749f,.262f,.048f,.008f,chrome,8);
                    int e=s>0?12:0;
                    Quad(Lip(e,0,-1),Lip(e,1,-1),Lip(e,1,1),Lip(e,0,1),steel);
                    for(int k=0;k<6;k++){
                        float u=k/6f,v=(k+1)/6f;
                        Vector3 Roll(float t,float x)=>V(x,.452f+.015f*Cos(t*PI*.5f),-.194f-.017f*Sin(t*PI*.5f));
                        Quad(Roll(u,0),Roll(u,.205f*s),Roll(v,.205f*s),Roll(v,0),porcelain);
                    }
                }
                if(index%3!=0)Mark(R(-.04f,.04f),.4675f,R(-.045f,.045f),.303f,.266f,stain,index%2*180);
                if(index%9==1)
                    Ream(.009f,.467f,-.021f,R(-21,20),.134f,.218f,1,"AGENDA");
                if(index%13==3)
                    Face(.068f,.797f,.268f,.128f,.064f,stain,11);
                Pop();index++;
            }
            Change("Hall / stage curtains, newel and speaker fittings",.096f);
            // A hanging cloth with gravity folds edged by a reinforced tape seam. Clear of the brass crest.
            Vector3 Fold(int i,int j){
                float a=i*Circle/9.37f+.17f*Sin(i*.129f);
                float t=j/8f;
                float z=13.274f+(.012f+.011f*(1-t))*Cos(a+.24f*Sin(i*.183f)*(1-t));
                return V(-6.042f+i*.025f,1.096f+3.139f*t+.013f*Sin(i*.161f)*(1-t),z);
            }
            for(int i=0;i<513;i++){
                for(int j=0;j<8;j++)
                    Panel(Fold(i,j),Fold(i+1,j),Fold(i+1,j+1),Fold(i,j+1),velvet,i*.018f,j*.29f,.018f,.29f);
                Quad(Fold(i,0),Fold(i+1,0),Fold(i+1,0)+V(0,.036f,-.007f),Fold(i,0)+V(0,.036f,-.007f),tweed);
            }
            B(.391f,1.024f,10.041f,13.111f,.079f,.048f,mahogany);
            B(.391f,1.061f,10.014f,13.097f,.016f,.008f,brass);
            B(1.692f,.582f,10.119f,10.229f,.154f,.052f,mahogany);
            for(int i=0;i<17;i++){
                float x=-3.257f+i*.626f;
                B(x,.782f,10.103f,.054f,.394f,.052f,oak);
                Rivet(x,.931f,10.076f,.009f);
            }
            Mark(1.66f,.482f,9.896f,10.335f,.42f,edge);
            Mark(.414f,1.084f,12.924f,12.809f,.638f,edge);
            Mark(.323f,1.084f,11.053f,1.344f,.895f,contact);
            for(int s=-1;s<=1;s+=2){
                float x=.391f+4.91f*s;
                Mark(x,1.085f,11.428f,1.049f,1.105f,contact);
                Mark(x,1.086f,12.647f,1.617f,.687f,contact);
                for(int i=0;i<3;i++){
                    float y=1.418f+.517f*i;
                    Arc(V(x,y,11.036f),.221f,.009f,carbon);
                    Arc(V(x,y,11.028f),.163f,.011f,rubber);
                    for(int j=0;j<8;j++)Rivet(x+.258f*Cos(j*PI/4),y+.258f*Sin(j*PI/4),11.094f,.011f);
                }
                B(x,2.729f,11.092f,.183f,.066f,.013f,brass);
                Text("AR SOUND",V(x,2.73f,11.083f),.024f,ink);
                for(int i=-1;i<=1;i+=2)B(x+i*.312f,1.963f,11.093f,.016f,1.739f,.02f,carbon);
                Curve(V(x,1.231f,11.749f),V(x,1.091f,11.885f),V(x-s*1.1f,1.092f,12.185f),V(x-2*s,1.093f,12.653f),.012f,rubber);
                Curve(V(x-2*s,1.093f,12.653f),V(x-2.876f*s,1.093f,12.848f),V(x-3.42f*s,1.093f,12.282f),V(x-3.437f*s,1.093f,13.337f),.012f,rubber);
            }
            Change("Hall / tea service",.124f);
            Push(V(-7.192f,.48f,5.345f),V(0,-90,0));
            Mark(0,.003f,0,4.19f,1.159f,contact);
            for(int i=0;i<2;i++){
                float x=.613f+i*.554f;
                Mark(x,.758f,.014f,.502f,.511f,contact);
                Y(x,.759f,-.227f,.016f,.098f,carbon,18);
                Y(x,.775f,-.227f,.003f,.087f,chrome,18);
                for(int n=-3;n<=3;n++)
                    B(x+n*.021f,.779f,-.227f,.012f,.002f,.14f-Abs(n)*.019f,ink);
                Y(x,.865f,.015f,.019f,.186f,chrome,22);
                Y(x,1.313f,.015f,.008f,.186f,chrome,22);
                Z(x,.953f,-.202f,.055f,.009f,chrome);
                Curve(V(x,.826f,.175f),V(x+.253f,.758f,.34f),V(x+.341f,.775f,.46f),V(x+.29f,.292f,.437f),.008f,rubber);
            }
            Ream(.209f,.757f,-.036f,-13,.184f,.194f,9,"");
            Pop();
        }

        void Mat(float x,float y,float z,float w,float d)
        {
            B(x,y+.005f,z,w,.01f,d,rubber);
            B(x,y+.011f,z,w-.05f,.006f,d-.05f,burlap);
            for(int i=-13;i<=13;i++)
                B(x,y+.014f,z+i*(d-.074f)/26,w-.091f,.003f,.008f,leather);
            Mark(x,y+.016f,z,w*.983f,d*.972f,stain);
        }
        void Footfalls(float x,float y,float z,float yaw,int n)
        {
            Push(V(x,y,z),V(0,yaw,0));
            for(int i=0;i<n;i++){
                int s=i%2==0?1:-1;
                Mark(s*R(.086f,.134f),0,i*.565f+R(-.025f,.025f),.164f,.332f,shoe,s*R(3,11));
            }
            Pop();
        }
    }
}