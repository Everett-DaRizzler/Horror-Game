using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class InteriorFabric
    {
        sealed partial class Studio
        {
            // These finishing pieces follow the ten standing house plans. Reuse the
            // shaped joinery at matching addresses, with finishes local to each lot.
            readonly Dictionary<int,MeshRenderer> joinery=new Dictionary<int,MeshRenderer>();
            static void Limit(GameObject go,float pct)
            {
                var lod=go.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(pct,new Renderer[]{go.GetComponent<MeshRenderer>()})});
                lod.RecalculateBounds();
            }
            MeshRenderer Instance(int id,Transform t,Action create,float pct)
            {
                if(!joinery.TryGetValue(id,out var source)){
                    Kit.parent=t;
                    Group(id<10?"Shaped trim and window linen "+(id+1):"Workshop lining "+(id-9));
                    create();
                    var original=Flush(false);Limit(original,pct);
                    source=original.GetComponent<MeshRenderer>();
                    if(id<10)SmoothFolds(source);
                    joinery[id]=source;
                    return source;
                }
                var go=new GameObject(source.name);
                go.transform.SetParent(t,false);
                go.AddComponent<MeshFilter>().sharedMesh=source.GetComponent<MeshFilter>().sharedMesh;
                var next=go.AddComponent<MeshRenderer>();
                next.sharedMaterials=source.sharedMaterials;
                Limit(go,pct);
                return next;
            }
            static void SmoothFolds(MeshRenderer source)
            {
                // Blend only the linen normals. Mitres, stile edges and glazing
                // keep the harder normals supplied by the construction helpers.
                int channel=Array.FindIndex(source.sharedMaterials,m=>Has(m,"Valley interiors / Damask "));
                if(channel<0)throw new InvalidOperationException("No linen for "+source.name);
                var mesh=source.GetComponent<MeshFilter>().sharedMesh;
                var points=mesh.vertices;var normals=mesh.normals;
                var sum=new Dictionary<Vector3,Vector3>();
                var ids=new HashSet<int>(mesh.GetTriangles(channel));
                foreach(int index in ids){
                    var at=points[index];
                    sum.TryGetValue(at,out var prior);sum[at]=prior+normals[index];
                }
                foreach(int index in ids)normals[index]=sum[points[index]].normalized;
                mesh.normals=normals;mesh.RecalculateTangents();
            }
            void DressRoom(Plan p)
            {
                var oak=Coat("Ash",Choose(trim,p.n),1.72f);
                var linen=Coat("Damask",Choose(curtain,p.n*5+p.n/7),1.58f);
                var wallTile=Coat("Glaze",Choose(wetWall,p.n+2));
                var boards=p.small?Coat("Reed",Choose(enamel,p.n*3)):null;
                var backing=p.small?ReturnPaper(p.n):null;
                var cove=Coat("Paint",Papered(p.n)?Choose(trim,p.n)*.83f:Choose(roof,p.n)*.77f,1.26f,.74f,.66f);
                var r=Instance(p.id,p.home,()=>{
                    for(int side=0;side<4;side++){
                        int yaw=side*90;
                        float half=side%2==0?p.x:p.z;
                        float depth=side%2==0?p.z:p.x;
                        var q=Quaternion.Euler(0,yaw,0);
                        Push(q*V(0,0,-depth),V(0,yaw,0));
                        Crown(p.ceiling,half,cove);
                        var limits=new List<(float left,float right,float top)>();
                        if(side%2==0){
                            int count=p.small?1:2;
                            int bay=p.small?0:p.id/2-1;
                            for(int k=-count;k<=count;k++){
                                int seq=13*p.id+side*19+k+4;
                                float x=k*(p.small?2.47f:2.45f);
                                if(side==0&&k==bay||side==2&&k==0){
                                    Casing(x,Deck,2.523f,.5465f,oak);
                                    limits.Add((x-.633f,x+.633f,0));continue;
                                }
                                if(side==2&&k==1&&seq%3!=0)continue;
                                float width=p.small?1.641f:k==0?1.705f:1.39f;
                                float sill=side==2&&k<0&&seq%2==0?1.47f:1.026f;
                                Window(x,sill,width,seq,oak,linen);
                                limits.Add((x-width*.5f-.109f,x+width*.5f+.109f,sill-.139f));
                            }
                        }else{
                            for(int k=-1;k<=1;k+=2){
                                if((side*7+p.id+k+13)%8==0&&k==1)continue;
                                int seq=13*p.id+side*19+k+4;
                                float x=k*half*.48f,width=seq%3==0?1.68f:1.305f,sill=seq%4==2?1.24f:1.026f;
                                Window(x,sill,width,seq,oak,linen);
                                limits.Add((x-width*.5f-.109f,x+width*.5f+.109f,sill-.139f));
                            }
                        }
                        if(p.small){
                            if(side%2==1){
                                // The uninterrupted side wall between two sashes
                                // crosses the partition. Continue the bedroom's
                                // paper through the inner return to the corner.
                                int sign=side==1?-1:1;
                                float stop=half-.137f;
                                foreach(var span in limits){
                                    if(sign>0&&span.left>0)stop=span.left+.109f;
                                    if(sign<0&&span.right<0)stop=-span.right+.109f;
                                }
                                float left=sign>0?.174f:-stop,right=sign>0?stop:-.174f;
                                Panel(V(left,Deck,.139f),V(right,Deck,.139f),V(right,p.ceiling,.139f),V(left,p.ceiling,.139f),
                                    backing,sign*left/3.475f+.25f,0,sign*(right-left)/3.475f,1);
                            }
                            Push(V(0,0,.137f));
                            float last=.137f-half;
                            foreach(var span in limits){
                                Dado(last,span.left,1.318f,boards,oak);
                                if(span.top>Deck)Dado(span.left,span.right,Min(1.318f,span.top),boards,oak);
                                last=span.right;
                            }
                            Dado(last,half-.137f,1.318f,boards,oak);
                            Pop();
                        }
                        Pop();
                    }
                    float at=p.small?1.721f:1.924f;
                    for(int s=-1;s<=1;s+=2)for(int a=-1;a<=1;a+=2){
                        Push(V(s*at,0,.112f-.074f*a),V(0,a>0?0:180,0));
                        Casing(0,Deck,Deck+2.098f,.499f,oak);Pop();
                    }
                    // The hall turns 62 mm behind the exposed partition end.
                    // An outside-corner bead bridges both chair rails and skirtings.
                    for(int side=-1;side<=1;side+=2){
                        float edge=side*.805f;
                        Box(V(side*.827f,(Deck+p.ceiling)*.5f,.079f),V(.045f,p.ceiling-Deck,.123f),oak);
                        Rod(V(edge,Deck,.019f),V(edge,p.ceiling,.019f),.008f,oak,7);
                    }
                    if(p.small)Returns(p,at,boards,oak);else WashTile(p,at,wallTile);
                },.302f);
                var slots=r.sharedMaterials;
                for(int i=0;i<slots.Length;i++){
                    string kind=slots[i].name.Split('/')[1].Trim().Split(' ')[0];
                    slots[i]=kind=="Ash"?oak:kind=="Damask"?linen:kind=="Glaze"?wallTile:
                        kind=="Reed"?boards:kind=="Bramble"||kind=="Sprig"?backing:cove;
                }
                r.sharedMaterials=slots;
                Snapshots(p);
            }
            static void Dado(float left,float right,float top,Material boards,Material oak)
            {
                const float bottom=Deck+.161f;
                float span=right-left;
                if(span<.01f||top<bottom+.02f)return;
                float x=(left+right)*.5f;
                Panel(V(left,bottom,.007f),V(right,bottom,.007f),V(right,top,.007f),V(left,top,.007f),
                    boards,left/1.022f,.071f,span/1.022f,top-bottom);
                Box(V(x,top-.011f,.011f),V(span,.026f,.026f),oak);
                Box(V(x,top-.031f,.008f),V(span,.014f,.018f),oak);
                Box(V(x,top+.004f,.014f),V(span,.008f,.032f),oak);
                foreach(float end in new[]{left+.005f,right-.005f}){
                    Box(V(end,(top+bottom)*.5f,.005f),V(.01f,top-bottom,.012f),boards);
                }
            }
            static void Returns(Plan p,float at,Material boards,Material oak)
            {
                float reach=p.z-.137f;
                foreach(int s in new[]{-1,1}){
                    foreach(int f in new[]{-1,1}){
                        Push(V(0,0,.112f+f*.062f),V(0,f>0?0:180,0));
                        int sign=s*f;
                        float a=sign>0?.828f:.137f-p.x,b=sign>0?p.x-.137f:-.828f;
                        Dado(a,at*sign-.586f,1.318f,boards,oak);
                        Dado(at*sign+.586f,b,1.318f,boards,oak);
                        Pop();
                        float front=f>0?.174f:.112f;
                        Push(V(s*(.89f+.062f*f),0,(reach+front)*.5f),V(0,s*f*90,0));
                        Dado((front-reach)*.5f,(reach-front)*.5f,1.318f,boards,oak);
                        Pop();
                    }
                }
            }
            static void Crown(float y,float half,Material m)
            {
                // A mitred cove. Its narrow lip catches spill from the pendant.
                // Each section meets the adjacent wall along a 45 degree seam.
                float last=.135f,drop=.083f;
                void Cove(float at,float down){
                    float width=half-last,end=half-at;
                    float d=Sqrt((at-last)*(at-last)+(down-drop)*(down-drop));
                    Panel(V(-width,y-drop,last),V(width,y-drop,last),V(end,y-down,at),V(-end,y-down,at),
                        m,0,.286f-drop,2*width*.5f,d);
                    last=at;drop=down;
                }
                Cove(.164f,.083f);Cove(.172f,.078f);Cove(.172f,.072f);Cove(.164f,.069f);
                Cove(.164f,.062f);Cove(.173f,.056f);Cove(.178f,.045f);Cove(.179f,.036f);
                Cove(.19f,.027f);Cove(.209f,.024f);Cove(.213f,.019f);Cove(.213f,.004f);
                Cove(.209f,-.002f);
            }
            static void Casing(float x,float sill,float top,float half,Material oak)
            {
                for(int s=-1;s<=1;s+=2){
                    float y=(sill+top)*.5f;
                    Box(V(x+s*(half+.042f),y,.159f),V(.085f,top-sill,.053f),oak);
                    Box(V(x+s*(half+.074f),y,.187f),V(.012f,top-sill,.014f),oak);
                    Box(V(x+s*(half+.008f),y,.186f),V(.008f,top-sill,.008f),oak);
                }
                Box(V(x,top+.034f,.157f),V(2*half+.171f,.07f,.056f),oak);
                Box(V(x,top+.071f,.161f),V(2*half+.197f,.016f,.067f),oak);
            }
            static void Window(float x,float sill,float width,int seq,Material oak,Material cloth)
            {
                const float top=2.489f;
                Casing(x,sill,top,width*.5f,oak);
                Box(V(x,sill+.032f,.225f),V(width+.202f,.014f,.277f),oak);
                Box(V(x,sill-.003f,.359f),V(width+.202f,.058f,.017f),oak);
                Box(V(x,sill-.069f,.164f),V(width+.123f,.075f,.049f),oak);
                Box(V(x,sill-.106f,.168f),V(width+.136f,.014f,.055f),oak);
                for(int edge=-1;edge<=1;edge+=2){
                    Box(V(x+edge*(width*.5f+.088f),sill-.008f,.244f),V(.024f,.074f,.241f),oak);
                    var pivot=V(x+edge*(width*.5f+.064f),2.547f,.192f);
                    Cone(pivot,pivot+V(edge*.021f,0,0),.021f,.026f,oak,8);
                    Cone(pivot+V(edge*.021f,0,0),pivot+V(edge*.036f,0,0),.026f,.012f,oak,8);
                }
                Box(V(x,sill-.043f,.254f),V(width+.201f,.012f,.205f),oak);
                if(seq%5==3)return;
                // Puckered heading, side return, flare, and turned-under bottom hem.
                // UVs describe cloth length along the pleats rather than projected width.
                for(int s=-1;s<=1;s+=2){
                    float half=width*.5f;
                    float draw=.253f+.203f*Rnd(seq,56+s);
                    float lead=Rnd(seq+38,s)*PI;
                    const int count=28;
                    float thickness=.026f+draw*.031f;
                    float height=top+.06f-sill-.058f;
                    float len=draw*half+.414f;
                    float[] levels={0,.011f,.034f,.19f,.46f,.76f,.956f,.963f,.967f,.991f,1};
                    Vector3 Pleat(int i,int j){
                        float t=i/(float)count,v=levels[j];
                        float angle=2*PI*t*3.59f+lead+Sin(i*.64f+seq)*.22f;
                        angle+=.41f*v*Sin(i*.242f+seq+v*1.89f);
                        float flare=.047f*Sin(PI*v*.68f);
                        float gap=Sin(i*.262f+seq+s)*.013f+Cos(i*.914f+seq)*.005f;
                        float u=half+.046f-t*(draw*half+.031f+flare)+(.6f-t)*flare;
                        float shadow=Cos(angle)*thickness*Lerp(.65f,1,v);
                        float z=.224f+.033f*Sin(v*1.92f)+shadow+.007f*Sin(2*angle)+.006f*Cos(2*PI*v+lead)*Sin(i*.442f);
                        if(j==1||j==7||j==9)z+=.0031f;
                        if(j==8)z-=.0027f;
                        gap+=.017f+.029f*t*t+.012f*Sin(PI*t*1.5f+lead);
                        float y=top+.069f-(height+.009f)*v+v*v*gap;
                        return V(x+s*u,y,z);
                    }
                    for(int j=2;j<count;j+=7){
                        var at=Pleat(j,0);
                        float front=Max(.221f,at.z+.004f);
                        Box(V(at.x,2.561f,(.178f+front)*.5f),V(.024f,.014f,front-.178f),cloth);
                    }
                    for(int i=0;i<count;i++){
                        int a=s>0?i+1:i,b=s>0?i:i+1;
                        for(int j=0;j<levels.Length-1;j++)
                            Panel(Pleat(a,j+1),Pleat(b,j+1),Pleat(b,j),Pleat(a,j),cloth,
                                a*len/count,(1-levels[j+1])*height,(b-a)*len/count,(levels[j+1]-levels[j])*height);
                    }
                }
            }
            static void WashTile(Plan p,float door,Material tile)
            {
                // Keep the cap below even the lowest sill, omit the doorway completely.
                float a=.952f,b=p.x-.137f,z=p.z-.137f;
                int s=-p.side;
                void Band(float length,Vector3 origin,float yaw){
                    if(length<=0)return;
                    Push(origin,V(0,yaw,0));
                    float l=-.5f*length,r=.5f*length,y=Deck+.161f;
                    Panel(V(l,y,.01f),V(r,y,.01f),V(r,y+.384f,.01f),V(l,y+.384f,.01f),tile,0,0,length/1.024f,.375f);
                    Box(V(0,y+.392f,.009f),V(length,.017f,.023f),tile);
                    Pop();
                }
                Band(z-.174f,V(s*b,0,(z+.174f)*.5f),-s*90);
                Band(z-.174f,V(s*a,0,(z+.174f)*.5f),s*90);
                Band(b-a,V(s*(a+b)*.5f,0,z),180);
                Band(door-.603f-a,V(s*(a+door-.603f)*.5f,0,.174f),0);
                Band(b-door-.603f,V(s*(b+door+.603f)*.5f,0,.174f),0);
            }
            readonly Dictionary<int,Mesh> lights=new Dictionary<int,Mesh>();
            void GlazeShedDoor(Transform t)
            {
                // Cut out the upper raised field only. Keep the original stiles,
                // stops, hinges, latches, active hinge transform and collider.
                var a=Array.Find(t.GetComponentsInChildren<AccessPoint>(),
                    q=>q.kind==AccessPoint.Kind.Door&&q.label.EndsWith(" shed",StringComparison.Ordinal));
                var f=Array.Find(a.GetComponentsInChildren<MeshFilter>(),
                    q=>q.name.StartsWith("Stiles, rails",StringComparison.Ordinal));
                var rd=f.GetComponent<MeshRenderer>();
                var source=f.sharedMesh;
                var slots=new List<Material>(rd.sharedMaterials);
                if(a.finish==2||a.swing>=0)throw new InvalidOperationException("Unexpected workshop leaf at "+a.label);
                if(!lights.TryGetValue(a.finish,out var mesh)){
                    mesh=UnityEngine.Object.Instantiate(source);
                    mesh.name="Upper light / workshop "+a.finish;
                    var v=source.vertices;var uv=source.uv;
                    var bounds=a.GetComponent<BoxCollider>().size;
                    float w=bounds.x;
                    const float low=1.0925f;
                    float high=bounds.y-.103f;
                    bool Field(int i){
                        var pt=v[i];
                        if(pt.y<low-.0002f||pt.y>high+.0002f||pt.x<.1199f||pt.x>w-.1199f)return false;
                        float z=Abs(pt.z);
                        return Abs(z-.0165f)<.0002f||Abs(z-.0135f)<.0002f||Abs(z-.0225f)<.0002f;
                    }
                    int removed=0;
                    for(int j=0;j<source.subMeshCount;j++){
                        var faces=source.GetTriangles(j);
                        int kept=0;
                        for(int k=0;k<faces.Length;k+=3){
                            int a0=faces[k],b0=faces[k+1],c0=faces[k+2];
                            if(Field(a0)&&Field(b0)&&Field(c0)){removed+=3;continue;}
                            faces[kept++]=a0;faces[kept++]=b0;faces[kept++]=c0;
                        }
                        if(kept!=faces.Length)mesh.SetTriangles(faces,0,kept,j,false);
                    }
                    if(removed!=(a.finish==1?36:108))throw new InvalidOperationException("Upper panel geometry at "+a.label+" removed "+removed+" indices.");
                    int i=v.Length;
                    Array.Resize(ref v,i+4);Array.Resize(ref uv,i+4);
                    v[i]=V(.119f,low-.001f,0);v[i+1]=V(w-.119f,low-.001f,0);
                    v[i+2]=V(w-.119f,high+.001f,0);v[i+3]=V(.119f,high+.001f,0);
                    uv[i]=Vector2.zero;uv[i+1]=Vector2.right;uv[i+2]=Vector2.one;uv[i+3]=Vector2.up;
                    mesh.vertices=v;mesh.uv=uv;mesh.subMeshCount=source.subMeshCount+1;
                    mesh.SetTriangles(new[]{i,i+1,i+2,i,i+2,i+3},source.subMeshCount);
                    mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                    Save(mesh);lights.Add(a.finish,mesh);
                }
                slots.Add(Coat("Sash",new Color(.514f,.628f,.748f,.69f),1,1.09f,1,0,true));
                f.sharedMesh=mesh;rd.sharedMaterials=slots.ToArray();transoms++;
            }
            void DressShed(Transform t,int index)
            {
                workshops++;
                GlazeShedDoor(t);
                int variant=index%4;
                Instance(variant+10,t,()=>{
                    Material wood=Coat("Ash",Choose(shed,variant),1.98f);
                    Material lining=Coat("Shiplap",Choose(shed,variant+2));
                    Material cement=Coat("Block",C("958a74"),1,.91f,.88f);
                    Material holes=Coat("Pegboard",C("946b48"),1,1.032f,.936f);
                    Material iron=Coat("Satin",C("413c36"),1,1,.76f,.47f);
                    Panel(V(-1.769f,2.279f,-1.361f),V(1.769f,2.279f,-1.361f),
                        V(1.769f,2.279f,1.361f),V(-1.769f,2.279f,1.361f),lining,0,0,2.75f,1.68f);
                    Panel(V(1.77f,.17f,1.354f),V(-1.77f,.17f,1.354f),
                        V(-1.77f,2.282f,1.354f),V(1.77f,2.282f,1.354f),cement,0,0,1.98f,1.188f);
                    for(int j=0;j<5;j++)
                        Box(V(0,2.243f,-1.233f+.614f*j),V(3.542f,.088f,.067f),wood);
                    foreach(int side in new[]{-1,1}){
                        Push(V(side*1.773f,0,0),V(0,-side*90,0));
                        Panel(V(-1.36f,.17f,.009f),V(1.36f,.17f,.009f),V(1.36f,2.28f,.009f),V(-1.36f,2.28f,.009f),lining,.023f,.036f,2.11f,1.2f);
                        foreach(float at in new[]{-1.302f,-.953f,.526f,1.253f}){
                            float x=at*side;
                            Box(V(x,1.195f,.048f),V(.06f,2.074f,.083f),wood);
                            foreach(float y in new[]{.24f,1.024f,2.161f})
                                Rod(V(x,y,.086f),V(x,y,.093f),.007f,iron,6);
                        }
                        Box(V(0,.228f,.025f),V(2.716f,.109f,.034f),wood);
                        Pop();
                    }
                    // Workbench reference puts the hook face 6 mm ahead of the existing board.
                    const float x0=-.227f,y0=1.62f,w=1.207f,h=.414f,z0=1.270f;
                    Panel(V(x0+w,y0-h,z0),V(x0-w,y0-h,z0),V(x0-w,y0+h,z0),V(x0+w,y0+h,z0),
                        holes,.04166f,.04166f,6.66667f,2.25f);
                    foreach(int side in new[]{-1,1}){
                        Box(V(x0+side*(w+.009f),y0,z0+.008f),V(.021f,2*h,.029f),wood);
                        Box(V(x0,y0+side*(h+.009f),z0+.008f),V(2*w+.049f,.021f,.029f),wood);
                        for(int j=-1;j<=1;j++){
                            float x=x0+j*(w-.029f),y=y0+side*(h-.029f);
                            Rod(V(x,y,z0+.001f),V(x,y,z0-.008f),.011f,iron,7);
                        }
                    }
                },.142f);
            }
        }
    }
}