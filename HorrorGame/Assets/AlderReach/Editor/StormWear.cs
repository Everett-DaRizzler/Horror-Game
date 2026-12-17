using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.Landscape;
using Object=UnityEngine.Object;

namespace Alder
{
    // New surfaces are attached to the graded roadway without changing its collider.
    // This pass always starts from the physical kerbs, never from a projected decal.
    public static class StormWear
    {
        static float Field(float u,float v)=>PerlinNoise(482.315f+u,821.939f+v);
        static float T(float a,float b,float u)=>SmoothStep(0,1,InverseLerp(a,b,u));

        static void Lamps(Transform parent)
        {
            var old=GameObject.Find("Alder Valley").transform.Find("River Road · lamp standards");
            if(!old)throw new InvalidOperationException("Missing lamp bases");
            old.gameObject.SetActive(false);
            var lights=Object.FindObjectsByType<Light>().Where(l=>l.name=="Practical ffdc97").ToArray();
            var iron=M("404140","metal",.48f,.58f);
            var rust=M("844c35","metal",.44f,.29f);
            var galv=M("847d70","metal",.43f,.63f);
            var black=M("231e1b","plain",.452f);
            var shoe=M("827b6f","concrete",.42f);
            var bulb=Glow("ffd49d",3600);
            Group("Street • tungsten under the distribution lines");
            for(int j=-1;j<5;j++)Ball(V(2.55f,6.67f,17.488f+j*32.155f),V(.51f,.125f,.29f),bulb);
            Flush(false);
            for(int k=-1;k<=1;k+=2){
                for(int j=-3;j<=3;j++){
                    float z=46*j+15,offset=j==3?-3.47f:3.56f;
                    var light=lights.First(l=>Abs(l.transform.position.x-32.4f*k)<.1f&&Abs(l.transform.position.z-z-.4f)<.1f);
                    var foot=V(k*35.37f,0,z+offset);
                    var r=Quaternion.Euler(0,k>0?180:0,0);
                    light.transform.position=foot+r*V(2.57f,6.4f,0);
                    light.intensity=j==0&&k==-1?3860:7650+870*Sin(2.7f*j+k);
                    light.color=Color.Lerp(C("ffcf90"),C("ffebbe"),Field(j,k));
                    var t=new GameObject("Cedar • buried footing "+k+" / "+j);
                    t.transform.SetParent(parent,false);t.transform.position=foot;
                    var post=t.AddComponent<CapsuleCollider>();post.height=6.8f;post.radius=.145f;post.center=V(0,3.21f,0);
                    Group("Cedar • tapered pole and sodium lantern "+k+" / "+j);
                    Push(foot,r.eulerAngles);
                    Rod(V(0,-.48f,0),V(0,.035f,0),.215f,shoe,10);
                    Rod(V(0,.025f,0),V(0,.067f,0),.182f,iron,12);
                    Cone(V(0,.067f,0),V(0,6.37f,0),.117f,.063f,iron,12);
                    for(int b=0;b<4;b++){
                        var loc=Quaternion.AngleAxis(45+b*90,Vector3.up)*V(0,0,.148f);
                        Rod(loc+V(0,.065f,0),loc+V(0,.11f,0),.018f,galv,6);
                    }
                    Rod(V(0,.068f,0),V(0,.44f,0),.129f,rust,12);
                    Box(V(0,.694f,.114f),V(.118f,.32f,.016f),black);
                    Box(V(0,.698f,.125f),V(.099f,.301f,.01f),iron);
                    for(int i=0;i<2;i++)Rod(V(0,.58f+.242f*i,.128f),V(0,.58f+.242f*i,.136f),.008f,galv,6);
                    Rod(V(0,5.78f,0),V(1.68f,6.653f,0),.031f,galv,9);
                    Rod(V(0,6.20f,0),V(1.68f,6.653f,0),.052f,iron,10);
                    Rod(V(1.663f,6.65f,0),V(2.60f,6.65f,0),.052f,iron,10);
                    foreach(float y in new[]{5.78f,6.2f,6.365f})Rod(V(0,y-.061f,0),V(0,y+.05f,0),.084f,galv,12);
                    Ball(V(2.53f,6.678f,0),V(.938f,.27f,.439f),galv);
                    Box(V(2.543f,6.614f,0),V(.767f,.061f,.409f),iron);
                    Ball(V(2.57f,6.57f,0),V(.67f,.192f,.359f),bulb);
                    Rod(V(2.39f,6.764f,0),V(2.39f,6.875f,0),.054f,black,10);
                    Pop();Flush(false);
                }
            }
        }

        static Material Flake(string hex)
        {
            var mat=new Material(M(hex,"paint",.65f)){name="Traffic paint • worn "+hex};
            var atlas=new Texture2D(1024,128,TextureFormat.RGBA32,true){name="Cold spray • delamination "+hex,anisoLevel=8,wrapMode=TextureWrapMode.Repeat};
            var c=new Color32[atlas.width*atlas.height];
            for(int i=0;i<c.Length;i++){
                float u=i%atlas.width,v=i/atlas.width+(hex=="b88f4e"?191:13);
                float n=Field(u*.095f,v*.15f)*.4f+Field(u*.52f,v*.86f)*.24f+Field(u*.029f,v*.036f)*.36f;
                var tone=(byte)Clamp(65+255*n,50,255);
                c[i]=new Color32(tone,tone,tone,(byte)(255*T(.30f,.414f,n)));
            }
            atlas.SetPixels32(c);atlas.Apply(true,true);Save(atlas);
            mat.SetTexture("_BaseColorMap",atlas);mat.SetTextureScale("_BaseColorMap",new Vector2(.79f,2.54f));
            mat.SetFloat("_AlphaCutoffEnable",1);mat.SetFloat("_AlphaCutoff",.42f);mat.renderQueue=2450;
            mat.SetFloat("_SmoothnessRemapMax",.804f);
            HDMaterial.ValidateMaterial(mat);Save(mat);return mat;
        }
        static void Aggregate()
        {
            var stripe=Flake("b88f4e");var edge=Flake("a59f8f");
            foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
                if(r.name.Contains("worn thermoplastic")){
                    var mats=r.sharedMaterials;
                    for(int i=0;i<mats.Length;i++)mats[i]=mats[i].name.Contains("b38845")?stripe:edge;
                    r.sharedMaterials=mats;
                }
                if(!r.name.EndsWith(" • wearing course",StringComparison.Ordinal))continue;
                string key=r.name.Substring(0,r.name.IndexOf(" •",StringComparison.Ordinal));
                var way=Ways.Find(w=>w.name==key);
                if(way==null||!(way.bed==Bed.Highway||way.bed==Bed.Paved||way.bed==Bed.Lane||way.bed==Bed.Spine))continue;
                var f=r.GetComponent<MeshFilter>();
                var mesh=Object.Instantiate(f.sharedMesh);
                var points=mesh.vertices;var paint=mesh.colors;var uv=mesh.uv;
                bool large=way.bed==Bed.Highway||way.bed==Bed.Paved;
                int cross=CeilToInt(way.width*2/.52f),count=cross+7;
                if(points.Length%count!=0||paint.Length!=points.Length)throw new Exception("Road grid "+r.name);
                for(int i=0;i<points.Length;i++){
                    int b=i%count-3;if(b<0||b>cross)continue;
                    var p=points[i];var c=paint[i];
                    float x=p.x,z=p.z;
                    float a=Abs((2f*b/cross-1)*way.width);
                    float lateral=.178f*Sin(.24f*p.z+.067f*p.x)+.12f*(Field(x*.25f,z*.23f)-.5f);
                    float path=large?Abs(Abs(a-way.width*.5f+lateral)-.84f):Abs(a-.77f+lateral);
                    float track=T(.56f,.02f,path);
                    float coarse=Field(.069f*x,.077f*z),mid=Field(.381f*x,.426f*z),grain=Field(1.46f*x,1.656f*z);
                    float pool=Clamp01(.038f+.67f*c.r+.22f*track+(coarse-.43f)*.66f+(mid-.5f)*.419f+.224f*(grain-.45f));
                    float rubble=T(way.width-1.1f,way.width,a)*T(.38f,.66f,.4f*grain+.6f*coarse)*.32f;
                    paint[i]=new Color(pool*(1-rubble)*(1-c.g),Max(c.g,rubble),c.b,1);
                    uv[i]+=new Vector2(.24f*coarse+.039f*grain,.215f*Field(.11f*z,.089f*x)+.035f*mid);
                }
                mesh.name=key+" • compacted wheel tracks";mesh.SetColors(paint);mesh.SetUVs(0,uv);
                mesh.RecalculateTangents();Save(mesh);f.sharedMesh=mesh;
                // Coincident collider retained to preserve control and foliage references.
            }
        }

        static void Ends(Transform parent)
        {
            var slab=M("7b786c","concrete",.794f);
            var rim=M("7b796e","concrete",.705f);
            var stained=M("625f4f","concrete",.82f);
            var joint=M("3a3833","gravel",.485f);
            var drain=M("463c35","metal",.66f,.413f);
            var voids=M("0b0c0d","plain",.183f);
            var moss=M("474228","grass",.604f);
            var aggregate=M("786d58","gravel",.627f);
            var verge=M("3c4027","grass",.575f);
            // The centre of the old kerb line is measured from the crown, X = 4.59 m.
            // Grade drops on both approaches; taper to the local gravel elevation.
            foreach(int side in new[]{-1,1})
            foreach(int sign in new[]{-1,1}){
                float start=sign==1?309:-115;
                Group("Route 6 • walk-out transition at "+start+" / "+side);
                float end=Ground(side*6.02f,start+4.02f*sign)+.018f;
                Vector3 Pt(float x,float d,float h=0)=>V(MainX(start+d*sign)+side*x,.14f+(end-.14f)*d/4.02f+h,start+d*sign);
                void Piece(float x,float half,float a,float b,Material m,float baseH=0){
                    var l=Pt(x,a,baseH);var r=Pt(x,b,baseH);var p=.5f*(l+r);
                    var rot=Quaternion.LookRotation((r-l).normalized);
                    Box(p-rot*V(0,.099f,0),V(2*half,.198f,Vector3.Distance(l,r)-.008f),m,rot.eulerAngles);
                }
                for(int i=0;i<3;i++){
                    float a=i*1.34f,b=a+1.34f;
                    Piece(6.08f,1.405f,a,b,i==2?stained:slab);
                    Piece(4.59f,.086f,a,b,rim,.006f);
                    Piece(5.99f,1.492f,a,b,joint,-.026f);
                }
                Flush();
                Group("Route 6 • eroded break and inlet "+start+" / "+side);
                for(int n=0;n<3;n++){
                    float z=start-sign*(4.53f+21.36f*n+Field(side,n)*2.97f);
                    float x=4.183f*side;
                    Box(V(x,.007f,z),V(.565f,.013f,.893f),drain);
                    Box(V(x,.014f,z),V(.493f,.004f,.792f),voids);
                    for(int k=-4;k<=4;k++)Box(V(x+k*.0565f,.021f,z),V(.017f,.027f,.79f),drain);
                    for(int k=-3;k<=3;k++)Box(V(x,.019f,z+.127f*k),V(.5f,.022f,.019f),drain);
                    for(int k=-1;k<=1;k+=2)for(int q=-1;q<=1;q+=2)
                        Rod(V(x+.259f*k,.011f,z+.406f*q),V(x+.259f*k,.023f,z+.406f*q),.012f,joint,6);
                }
                var rand=new System.Random(1879+941*sign+side);
                float Rf(float lo,float hi)=>Lerp(lo,hi,(float)rand.NextDouble());
                for(int i=0;i<342;i++){
                    float dist=Rf(-1.1f,11.7f),x=Rf(4.82f,8.36f);
                    if(i%2==0){dist=Rf(-6,6);x=Rf(7.41f,8.02f);}
                    if(dist<3.6f&&x<7.51f)continue;
                    float z=start+sign*dist;float wx=MainX(z)+x*side;
                    float y=Ground(wx,z);
                    float r=Rf(.012f,.087f);
                    var m=i%4==1?aggregate:i%4==2?joint:i%4==3?verge:moss;
                    var center=V(wx,y+.012f,z);
                    int sides=5;
                    for(int a=0;a<sides;a++){
                        Vector3 Edge(int j)=>center+V(Cos(2*PI*j/sides)*r*1.29f,-r*.54f,Sin(2*PI*j/sides)*r);
                        Tri(center+V(0,.41f*r,0),Edge(a+1),Edge(a),m);
                    }
                }
                Flush(false);
            }
        }

        static void Repair()
        {
            var pitch=M("353234","asphalt",.81f);
            var rough=M("564f49","asphalt",.676f);
            var seal=M("221f1c","asphalt",.871f);
            var brass=M("897958","metal",.7f,.5f);
            var baseplate=M("3a3330","metal",.72f,.34f);
            var amber=M("d59737","plain",.74f);
            var caulk=M("282926","plain",.748f);
            var rnd=new System.Random(4773);
            float Rf(float a,float b)=>Lerp(a,b,(float)rnd.NextDouble());
            foreach(var surface in Object.FindObjectsByType<MeshCollider>()){
                if(!surface.name.EndsWith(" • wearing course",StringComparison.Ordinal))continue;
                var way=Ways.FirstOrDefault(w=>surface.name==w.name+" • wearing course");
                if(way==null||way.bed==Bed.Forest||way.bed==Bed.Gravel)continue;
                var line=way.points;bool road=way.bed==Bed.Paved||way.bed==Bed.Highway;
                Group(way.name+" • old repairs and inset studs");
                float repair=Rf(3,22),stud=Rf(2,8);
                Vector3 GroundAt(Vector3 p,float lift=.0032f){
                    if(!surface.Raycast(new Ray(p+Vector3.up,Vector3.down),out var hit,2))return p-.35f*Vector3.up;
                    return hit.point+Vector3.up*lift;
                }
                for(int i=1;i<line.Count;i++){
                    var a=line[i-1];var b=line[i];var dz=(b-a).normalized;
                    float len=Vector3.Distance(a,b);
                    var dx=Vector3.Cross(Vector3.up,dz).normalized;
                    while(road&&stud<len){
                        var pos=GroundAt(a+dz*stud,.009f);
                        if((way.bed!=Bed.Highway||pos.z> -517&&pos.z<699)&&Abs(pos.y-(a+dz*stud).y)<.1f){
                            var rot=Quaternion.LookRotation(dz);
                            Box(pos,V(.099f,.014f,.143f),baseplate,rot.eulerAngles);
                            Box(pos+rot*V(0,.012f,0),V(.079f,.017f,.089f),brass,rot.eulerAngles);
                            for(int q=-1;q<=1;q+=2)Box(pos+rot*V(0,.013f,.046f*q),V(.071f,.016f,.014f),amber,rot.eulerAngles);
                        }
                        stud+=12.24f;
                    }
                    stud-=len;
                    while(repair<len){
                        var center=a+dz*repair;
                        float offset=Rf(.85f,road?3.12f:1.66f)*(rnd.Next(2)==1?1:-1);
                        var p=center+dx*offset;
                        float w=Min(Abs(offset)-.295f,Rf(.28f,.851f)),length=Rf(.52f,2.16f);
                        float skew=Rf(-.11f,.11f);bool block=rnd.Next(5)<2;
                        int rows=CeilToInt(length*2/.22f);
                        var mat=rnd.Next(2)==0?rough:pitch;
                        Vector3 left=default,right=default;
                        for(int j=0;j<=rows;j++){
                            float along=Lerp(-length,length,j/(float)rows);
                            float drift=skew*along;
                            if(!block)drift+=Sin(along*7.75f)*.084f+Sin(along*4.16f)*.119f;
                            var cross=p+dz*along+dx*drift;
                            float hw=block?w:Rf(.012f,.027f);
                            var l=GroundAt(cross-dx*(hw+Rf(-.011f,.011f)),.0033f);
                            var r=GroundAt(cross+dx*(hw+Rf(-.009f,.009f)),.0033f);
                            if(j>0&&Abs(l.y-cross.y)<.12f&&Abs(r.y-cross.y)<.12f&&Abs(left.y-l.y)<.18f&&Abs(right.y-r.y)<.18f){
                                Panel(left,l,r,right,block?mat:seal,p.x+j*.082f,p.z,.082f,hw*.77f);
                                if(block){
                                    Panel(left-.017f*dx,l-.017f*dx,l,left,caulk,0,0,.43f,.07f);
                                    Panel(right,r,r+.018f*dx,right+.018f*dx,seal,0,0,.43f,.07f);
                                }
                            }
                            left=l;right=r;
                        }
                        repair+=Rf(8.5f,35.5f);
                    }
                    repair-=len;
                }
                Flush(false);
            }
        }

        public static void Build(Transform root)
        {
            Prepare();
            Physics.SyncTransforms();
            Lamps(root);Aggregate();Ends(root);Repair();
            Builder.Status("Relocated 14 street lights. Resurfaced asphalt, inlets, transitions, raised studs and repairs.");
        }
    }
}
