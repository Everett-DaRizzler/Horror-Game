using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.WoodInventory;

namespace Alder
{
    // One reusable mesh set per species, never one mesh per placement.
    internal sealed partial class WoodMeshes
    {
        readonly List<Form> models=new List<Form>();
        readonly List<Vector3> pos=new List<Vector3>();
        readonly List<Vector2> tex=new List<Vector2>();
        readonly Dictionary<Material,List<int>> faces=new Dictionary<Material,List<int>>();
        readonly Vector3 up=Vector3.up;
        System.Random dice;
        Material bark,groove,lichen,heart,twig,fern,green,olive,burl,shale,tuft,seed;
        float R(float a,float b)=>LerpUnclamped(a,b,(float)dice.NextDouble());
        Vector3 Dir(float a)=>V(Cos(a),0,Sin(a));
        Vector3 Jitter(float r)=>V(R(-r,r),R(-r,r),R(-r,r));
        int Add(Vector3 p,float u,float v){int n=pos.Count;pos.Add(p);tex.Add(new Vector2(u,v));return n;}
        void Tri(int a,int b,int c,Material material)
        {
            if(!faces.TryGetValue(material,out var list))faces.Add(material,list=new List<int>());
            list.Add(a);list.Add(b);list.Add(c);
        }
        void Panel(int a,int b,int c,int d,Material m){Tri(a,b,c,m);Tri(a,c,d,m);}
        void Card(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Material m,float x=0,float y=0,float w=1,float h=1)
        {
            Panel(Add(a,x,y),Add(b,x+w,y),Add(c,x+w,y+h),Add(d,x,y+h),m);
        }
        int Finish(string name,bool cast)
        {
            var mesh=new Mesh{name=name,indexFormat=pos.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.SetVertices(pos);mesh.SetUVs(0,tex);mesh.subMeshCount=faces.Count;
            int s=0;foreach(var f in faces)mesh.SetTriangles(f.Value,s++,false);
            mesh.RecalculateBounds();mesh.RecalculateNormals();mesh.RecalculateTangents();
            Save(mesh);
            foreach(var m in faces.Keys)m.enableInstancing=true;
            int n=models.Count;
            models.Add(new Form{mesh=mesh,surfaces=faces.Keys.ToArray(),shadows=cast});
            pos.Clear();tex.Clear();faces.Clear();
            return n;
        }

        // Transport the radial basis along bent limbs; the same longitudinal bark
        // furrows run down the bole into the widest buttress and wrap each root.
        void Tube(Vector3[] path,float[] radii,Material mat,int sides,float rough=.078f,bool tip=false,Material ridges=null,float repeat=1)
        {
            
            Vector3 x=default,normal=default;
            float offset=R(.01f,.94f),v=R(0,1),phase=R(0,6.28f),uSize=Max(.22f,radii[0]*3.28f);
            for(int j=0;j<path.Length;j++){
                var axis=(path[Min(j+1,path.Length-1)]-path[Max(0,j-1)]).normalized;
                if(j==0)x=Vector3.Cross(axis,Abs(axis.y)>.78f?Vector3.forward:Vector3.up).normalized;
                else{
                    x=Vector3.ProjectOnPlane(x,axis).normalized;
                    v+=Vector3.Distance(path[j-1],path[j])*.54f*repeat;
                }
                normal=Vector3.Cross(axis,x);
                for(int i=0;i<=sides;i++){
                    float a=2*PI*i/sides;
                    float flute=Sin(5*a+phase)*.64f+Sin(9*a+phase)*.36f+.25f*Sin(3*a+j*.85f);
                    var n=x*Cos(a)+normal*Sin(a);
                    var p=path[j]+n*radii[j]*(1+rough*flute);
                    int k=Add(p,offset+i*uSize/sides+.022f*Sin(j*.9f+phase),v+.033f*flute);
                    if(i==0||j==0)continue;
                    var use=ridges&&(flute<-.44f||n.y>.55f&&flute>.18f)?ridges:mat;
                    Panel(k-sides-2,k-sides-1,k,k-1,use);
                }
            }
            if(!tip)return;
            int end=pos.Count-sides-1;
            int core=Add(path[path.Length-1],.5f,.5f);
            for(int i=0;i<sides;i++)Tri(core,end+i,end+i+1,heart);
        }
        void Shoot(Vector3 a,Vector3 b,float ra,float rb,Material m,int sides=5)
        {
            Tube(new[]{a,b},new[]{ra,rb},m,sides);
        }

        // A longitudinal fold, an arched spine and a twisted tip give sheets
        // volume while retaining the cutout of each photographed needle or pinna.
        void Leaf(Vector3 a,Vector3 b,Vector3 wide,Vector3 bend,Material mat,int segments,Rect uv,bool folded=false)
        {
            int stride=folded?3:2;
            float twist=R(-.42f,.42f);
            Vector3 axis=(b-a).normalized;
            var side=Vector3.Cross(axis,wide);
            for(int s=0;s<=segments;s++){
                float t=s/(float)segments;
                var mid=Vector3.LerpUnclamped(a,b,t)+bend*(4*t*(1-t));
                var edge=wide+side*(t*twist);
                float v=uv.yMin+t*uv.height;
                int n=Add(mid-edge,uv.xMin,v);
                if(folded)Add(mid+side*.16f,(uv.xMin+uv.xMax)*.5f,v);
                Add(mid+edge,uv.xMax,v);
                if(s==0)continue;
                for(int j=0;j<stride-1;j++)Panel(n+j-stride,n+j+1-stride,n+j+1,n+j,mat);
            }
        }
        static readonly Rect Needle=new Rect(.299f,.224f,.352f,.381f);
        static readonly Rect Fan=new Rect(.647f,.624f,.307f,.345f);
        static readonly Rect Frond=new Rect(.078f,.052f,.165f,.842f);
        static readonly Rect Deer=new Rect(.304f,.241f,.165f,.736f);

        internal void Make(WoodInventory bank)
        {
            bark=M("664939","bark",.466f);
            groove=M("403632","bark",.56f);
            burl=M("75533f","bark",.59f);
            lichen=M("566235","grass",.435f);
            heart=M("a17649","wood",.36f);
            green=M("35482a","grass",.596f);
            olive=M("677445","grass",.52f);
            fern=M("c4ddb0","fern",.48f);
            shale=M("53534a","rock",.555f);
            tuft=M("817c48","grass",.395f);
            seed=M("945335","wood",.58f);
            var species=new List<Specimen>();
            string[] names={"Western redcedar","Douglas fir","Western hemlock","Grand fir","Sickled cedar","Storm snag"};
            for(int k=0;k<names.Length;k++){
                twig=M(new[]{"8aa18f","a2b99f","708879","92a190","abb287","777864"}[k],"twig",.325f);
                string n=names[k];
                int MakeTree(int level){
                    dice=new System.Random(1118+k*751);Tree(k,level);
                    return Finish(n+" / "+level,level<2);
                }
                species.Add(new Specimen{mature=MakeTree(0),young=MakeTree(1),distant=MakeTree(2),radius=Radius(k)});
            }
            bank.trees=species.ToArray();
            var herbs=new List<Specimen>();
            twig=M("9ead91","twig",.35f);
            string[] labels={"Slough sedge","Sword fern","Deer fern","Salal","Blackberry cane","Huckleberry","Nurse log","Shattered stump","Basalt","Moss cushion","Hemlock sapling","Soft rush"};
            for(int k=0;k<labels.Length;k++){
                int Herb(int lod){
                    dice=new System.Random(913+k*389);
                    Garden(k,lod);
                    return Finish(labels[k]+" / "+lod,lod==0&&k!=0&&k!=9&&k!=11);
                }
                herbs.Add(new Specimen{mature=Herb(0),young=Herb(1),distant=Herb(2)});
            }
            bank.herbs=herbs.ToArray();bank.models=models.ToArray();
            Builder.Status("Timber • "+models.Count+" shared specimens, "+models.Sum(m=>m.mesh.vertexCount)+" unique vertices");
        }

        static float Radius(int k)=>k==0?.419f:k==1?.322f:k==5?.38f:k==4?.245f:.281f;
        void Tree(int type,int lod)
        {
            float radius=Radius(type),sweep=type==4?1.32f:.42f;
            Vector3 lean=Dir(type*2.3f)*sweep;
            bool snag=type==5;
            float crown=snag?10.8f:20;
            Vector3 Point(float t)=>up*(crown*t)+lean*(t*t)+Dir(9*t+type)*(.08f*t);
            if(lod==2&&snag){Shoot(-up,Point(1),radius*1.18f,.14f,groove,4);return;}
            if(lod==2&&!snag){
                var m=M(type==4?"afb49d":type==2?"a0b4ab":"c4cdba",type%2==0?"Fir0":"Fir1",.27f);
                for(int j=0;j<3;j++){
                    var side=Dir(type*.9f+j*PI/3)*(type%2==0?4.15f:5.64f);
                    var top=Point(1);
                    Card(-side-up*.13f,side-up*.13f,top+side,top-side,m);
                }
                return;
            }
            var a=new List<Vector3>();var r=new List<float>();
            foreach(float h in new[]{-1.15f,.08f,.55f,1.39f,3.5f,6.1f,9.5f,12f,15f,18.4f,20f}){
                if(h>=crown)break;
                if(lod>0&&(h==.55f||h==6.1f||h==12||h==18.4f))continue;
                a.Add(Point(h/crown));
                float width=radius*(h<.2f?1.69f:h<.7f?1.22f:h<1.5f?1.015f:Max(.08f,1-(h-1.43f)/21));
                r.Add(width);
            }
            a.Add(Point(1));r.Add(snag?radius*.48f:.034f);
            var wood=type==1||type==5?burl:bark;
            Tube(a.ToArray(),r.ToArray(),wood,lod==0?17:7,lod==0?.159f:.07f,snag,lod==0?groove:null);
            if(lod==0) Roots(radius,wood);
            if(snag){
                for(int i=0;i<(lod==0?17:7);i++){
                    var p=Point(R(.19f,.94f));
                    Shoot(p,p+Dir(i*2.417f)*R(.23f,1.6f)+up*R(-.6f,.41f),R(.049f,.105f),.027f,groove);
                }
                if(lod==0)Splinters(Point(1),up,.175f,1.4f,11);
                return;
            }
            // The same branch sockets are shared between levels. Real broken
            // low branches open a sight line at face level beside the trails.
            dice=new System.Random(4141+type*73);
            int count=type==4?85:type==2?96:109;
            float start=type==1?.293f:type==2?.224f:type==4?.24f:.194f;
            for(int i=0;i<count;i++){
                float t=Lerp(start,.997f,(i+R(-.32f,.32f))/count);
                float theta=i*2.399963f+R(-.21f,.21f);
                var dir=Dir(theta);
                var side=Vector3.Cross(dir,up);
                float length=(type==1?4.16f:type==4?2.88f:3.91f)*Pow(1-t,.72f)*R(.72f,1.26f)+.28f;
                float droop=R(.01f,.29f)+(type==2?.16f:type==0?.071f:0);
                var root=Point(t);
                var elbow=root+dir*(length*.49f)-up*(length*droop*.73f);
                var tip=root+dir*length+side*R(-.11f,.09f)*length+up*length*(-droop+Lerp(.016f,.31f,t*t));
                var stable=dice;dice=new System.Random(72092+533*type+19*i);
                if(lod==0){
                    Tube(new[]{root,elbow,tip},new[]{radius*.205f*(1-t*.63f),.025f,.007f},wood,4);
                    for(int q=0;q<5;q++){
                        float u=.15f+q*.142f;
                        var b=Vector3.Lerp(root,tip,u)-up*(.12f*length*Sin(PI*u));
                        var reach=length*R(.19f,.35f)*(1-u*.67f);
                        for(int j=-1;j<=1;j+=2){
                            var heading=(dir*.6f+side*(j*R(.52f,.97f))).normalized;
                            var outmost=b+heading*reach+dir*(length*.19f)-up*reach*R(.09f,.69f);
                            var width=(Vector3.Cross(heading,up)+up*R(-.53f,.53f))*(length*.167f*(1-u*.48f));
                            Leaf(b-dir*.024f,outmost,width,up*(-reach*.096f),twig,2,q%3==0?Fan:Needle,q%2==0);
                        }
                    }
                    Leaf(elbow,tip+dir*length*.1f,side*length*.174f,up*(-.065f*length),twig,2,Needle);
                }else{
                    if(i%3==0)Shoot(root,elbow,.054f,.018f,wood,3);
                    Vector3 mid=Vector3.Lerp(root,tip,.091f),w=side*(length*.366f);
                    Leaf(mid,tip+dir*length*.12f,w,up*(-.14f*length),twig,2,Needle);
                    Leaf(mid+up*.05f,tip-up*length*.12f,(w*.67f+up*length*.24f)*(i%2==0?1:-1),up*(-.055f*length),twig,1,Fan);
                }
                dice=stable;
            }
            if(lod==0){
                for(int i=0;i<10;i++){
                    float h=R(.081f,start+.18f);
                    var d=Dir(i*2.39996f);
                    var p=Point(h);
                    var tip=p+d*R(radius+.12f,radius+.94f)+up*R(-.51f,.21f);
                    Shoot(p,tip,radius*.16f,.023f,groove);
                    if(i%3==0)Shoot(Vector3.Lerp(p,tip,.75f),tip+Jitter(.17f),.025f,.008f,groove,4);
                }
            }
        }
    }
}