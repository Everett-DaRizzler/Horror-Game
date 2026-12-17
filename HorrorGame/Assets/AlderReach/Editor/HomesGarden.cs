using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            static void Leaf(Vector3 a,Vector3 b,float w,Material face)
            {
                Vector3 axis=(b-a).normalized;
                var side=Vector3.Cross(axis,Abs(axis.y)>.96f?Vector3.forward:Vector3.up).normalized*w;
                var bend=Vector3.up*w*.38f;
                var p=Vector3.Lerp(a,b,.408f)+bend;
                var q=Vector3.Lerp(a,b,.724f)+bend*.838f;
                Tri(a,p-side,p,face);Tri(a,p,p+side,face);
                Quad(p-side,q-side*.783f,q+Vector3.up*w*.21f,p+Vector3.up*w*.16f,face);
                Quad(p+Vector3.up*w*.16f,q+Vector3.up*w*.21f,q+side*.783f,p+side,face);
                Tri(q-side*.783f,b,q+Vector3.up*w*.21f,face);Tri(q+Vector3.up*w*.21f,b,q+side*.783f,face);
            }
            void Shrub(int type,int lod)
            {
                int seed=type*47+82;
                bool near=lod==0;
                int stems=near?27:14;
                float broad=type==2?.71f:type==1?1.22f:1;
                float height=type==2?1.42f:type==3?.69f:.92f;
                for(int i=0;i<stems;i++){
                    float angle=i*2.39996f+Rand(seed,46)*5;
                    var outwards=V(Cos(angle),0,Sin(angle));
                    var side=V(-outwards.z,0,outwards.x);
                    float spread=Pow(Rand(i,seed),.69f);
                    var start=outwards*(.12f*spread)+V(0,-.054f,0);
                    var end=outwards*(.113f+.531f*spread*broad)+V(0,(.68f-.33f*spread+.234f*Rand(seed,i+8))*height,0);
                    var knee=Vector3.Lerp(start,end,.56f)+V(0,.131f,.01f);
                    if(near){
                        Cone(start,knee,.0164f,.0103f,stem,5);
                        Cone(knee,end,.0103f,.0037f,stem,4);
                    }else Rod(start,end,.011f,stem,4);
                    int count=near?10:6;
                    for(int j=0;j<count;j++){
                        int k=seed*73+i*23+j;
                        float u=(j+1)/(float)count;
                        Vector3 anchor=u>.19f?Vector3.Lerp(knee,end,(u-.19f)/.81f):Vector3.Lerp(start,knee,.55f+u*2.35f);
                        float l=(.113f+.118f*Rand(k,23))*(near?1:1.32f);
                        float a=j*2.404f;
                        var axis=(outwards*(.497f+.754f*Cos(a))+side*Sin(a)+V(0,.136f+Rand(k,49)*.71f,0)).normalized;
                        var tip=anchor+axis*l;
                        var col=k%13==0?dormant:k%5==0?olive:k%3==0?lightGreen:k%2==0?green:leafCold;
                        if(near)Leaf(anchor,tip,l*(type==2?.205f:.271f),col);
                        else{
                            var v=Vector3.Cross(axis,Vector3.up).normalized*l*.43f;
                            var m=(tip+anchor)*.5f+V(0,.026f,0);
                            Quad(anchor,m-v,tip,m+v,k%3==0?lightGreen:green);
                        }
                    }
                    if(near&&type==1&&i%3==1){
                        for(int k=0;k<8;k++){
                            float a=k*2.4f;
                            var p=end+V(Sin(a),.267f*Cos(a*2),Cos(a))*.045f;
                            Leaf(p,p+V(Sin(a),.83f,Cos(a))*.061f,.026f,k%2==0?flower:dormant);
                        }
                    }
                }
            }
            void Bush(Transform t,float x,float z,int seed,float scale=1)
            {
                int type=(seed&0x7fffffff)%4;
                var shape=Get("Salal "+type,q=>Shrub(type,q),.061f,.014f);
                shape.Place(t,"Low garden / "+seed,V(x,-.074f,z),360*Rand(seed,34),scale);
            }
            void GardenPot(int lod)
            {
                Cone(V(0,0,0),V(0,.208f,0),.115f,.162f,brick,lod==0?16:8);
                R(0,.186f,0,0,.241f,0,.174f,brick,lod==0?16:8);
                R(0,.228f,0,0,.247f,0,.153f,dirt,12);
                int n=lod==0?38:12;
                for(int i=0;i<n;i++){
                    float a=i*2.41f;
                    var root=V(Cos(a)*.051f,.241f,Sin(a)*.051f);
                    var leaf=root+V(Cos(a)*.107f,.097f+.142f*Rand(i,2),Sin(a)*.107f);
                    Leaf(root,leaf,.034f,i%5==0?dormant:i%3==0?lightGreen:green);
                    if(i%6==1&&lod==0)for(int j=0;j<5;j++){
                        float angle=j*PI*.4f;
                        Leaf(leaf,leaf+V(Cos(angle),.5f,Sin(angle))*.043f,.0164f,flower);
                    }
                }
            }
            void FenceRails(int kind,int lod)
            {
                float h=kind==0?1.08f:kind==1?1.215f:1.448f;
                for(int j=0;j<3;j++){
                    float x=j*2.4f-2.4f;
                    B(x,(h-.206f)*.5f,0,.132f,h+.206f,.132f,wood);
                    if(lod==0){
                        B(x,h+.022f,0,.159f,.036f,.159f,faded);
                        B(x,h+.049f,0,.119f,.024f,.119f,cedar);
                    }
                }
                for(int i=0;i<(kind==0?3:2);i++){
                    float y=kind==0?.24f+.339f*i:.238f+(h-.47f)*i;
                    B(0,y,-.075f,4.8f,.109f,.067f,i==1?cedar:wood);
                    if(lod==0)for(int j=-1;j<=1;j++)
                        R(j*2.4f,y,-.118f,j*2.4f,y,-.136f,.017f,iron,6);
                }
                if(kind==0)return;
                if(lod==2){B(0,h*.439f,-.121f,4.8f,h*.94f,.048f,wood);return;}
                int count=kind==1?30:32;
                for(int i=0;i<count;i++){
                    float w=4.8f/count;
                    float x=-2.4f+w*(i+.5f);
                    float top=h-.094f+.076f*Rand(i,kind*41);
                    if(kind==2&&i==20)top-=.227f;
                    var m=i%5==0?faded:i%7==0?cedar:wood;
                    if(lod==0){
                        Push(V(x,0,-.133f),V(0,Rand(i,45)*3-1.5f,Rand(i,169)*1.25f-.61f));
                        B(0,(top-.018f)*.5f,0,w-(kind==1?.032f:.009f),top+.051f,.046f,m);
                        if(kind==1){
                            Tri(V(-w*.39f,top+.012f,-.026f),V(0,top+.093f,-.026f),V(w*.39f,top+.012f,-.026f),m);
                        }
                        if(i%3==2)B(0,top*.22f,-.026f,w*.37f,.31f,.006f,stem);
                        for(int k=0;k<2;k++)R(.014f,.238f+k*(h-.47f),-.024f,.014f,.238f+k*(h-.47f),-.03f,.0076f,iron,4);
                        Pop();
                    }else B(x,(top-.018f)*.5f,-.133f,w-(kind==1?.03f:.009f),top+.05f,.046f,m);
                }
                if(lod==0){
                    for(int j=0;j<3;j++){
                        var last=V(-1.88f+j*1.57f,-.028f,-.196f);
                        for(int k=1;k<=14;k++){
                            var p=V(-1.88f+j*1.57f+.127f*Sin(.47f*k+j*4),k*h*.069f,-.198f+.018f*Cos(k));
                            Rod(last,p,.008f,stem,4);
                            Leaf(p,p+V(k%2==0?-.117f:.094f,.035f+.041f*Sin(j*k),-.076f),.047f,k%4==0?lightGreen:green);
                            last=p;
                        }
                    }
                }
            }
            void Fence(Transform t,float x,float z,float yaw,float length,int kind)
            {
                float start=-length*.5f;
                var old=Child(t,kind==0?"Split cedar rails":"Back garden / timber pales",V(x,-.065f,z),yaw);
                int count=Max(1,RoundToInt(length/4.8f));
                var strip=Get("Fence bay "+kind,i=>FenceRails(kind,i),.147f,.056f,.021f);
                for(int n=0;n<count;n++){
                    var unit=strip.Place(old,"Bay "+n,V(start+(n+.5f)*length/count,0,0));
                    unit.localScale=V((length/count-.037f)/4.8f,1,1);
                }
                Pad(old,0,kind==0?.478f:.543f,-.067f,length,kind==0?1f:1.21f,.207f);
            }
            void Mailbox(int lod)
            {
                B(0,.459f,0,.115f,1.176f,.115f,cedar);
                B(0,.984f,-.124f,.139f,.103f,.569f,wood);
                B(0,.094f,0,.153f,.316f,.149f,wood);
                B(0,1.096f,-.153f,.251f,.157f,.512f,iron);
                R(0,1.161f,.108f,0,1.161f,-.407f,.127f,iron,lod==0?16:8);
                B(.141f,1.261f,-.18f,.016f,.203f,.028f,rust);
                B(.142f,1.338f,-.141f,.018f,.062f,.105f,brick);
                if(lod!=0)return;
                Beam(V(0,.587f,0),V(0,.957f,-.331f),.061f,.082f,cedar);
                R(0,1.159f,-.401f,0,1.159f,-.423f,.122f,zinc,16);
                B(0,1.103f,-.413f,.238f,.162f,.02f,zinc);
                B(0,1.141f,-.427f,.202f,.106f,.016f,iron);
                B(0,1.289f,-.402f,.042f,.017f,.122f,copper);
                R(.139f,1.157f,-.18f,.166f,1.157f,-.18f,.027f,zinc);
            }
        }
    }
}