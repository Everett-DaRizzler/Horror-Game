using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // All surface measurements are in metres, in the unposed character frame.
    public static class Clothing
    {
        public static void Build(Transform parent, Dictionary<string,Transform> bones, Action<UnityEngine.Object> save)
        {
            new Tailor(parent,bones,save).Sew();
        }

        sealed class Tailor
        {
            readonly Transform parent;
            readonly Transform[] joints;
            readonly Dictionary<string,int> indices=new Dictionary<string,int>();
            readonly Action<UnityEngine.Object> save;
            readonly List<Vector3> verts=new List<Vector3>();
            readonly List<Vector2> uvs=new List<Vector2>();
            readonly List<BoneWeight> weights=new List<BoneWeight>();
            readonly List<Material> slots=new List<Material>();
            readonly List<List<int>> triangles=new List<List<int>>();
            readonly List<Vector2Int> joins=new List<Vector2Int>();
            const float Tau=2*PI;
            const float Tile=.278f;
            Material fleece, edging, rib, lining, cord, black, nickel, thread, jeans, denimHem, leather, sole, welt, bootLace, copper, indigo;
            int pelvis,spine,chest;
            static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
            static float Sq(float x)=>x*x;
            static float Bell(float x,float width)=>Exp(-Sq(x/width));
            static float Fade(float a,float b,float v){float t=Clamp01((v-a)/(b-a));return t*t*(3-2*t);}
            static float Crease(float x,float w)=>Bell(x,w)-.67f*Bell(x-w*1.29f,w*.74f);
            // Cubic interpolation of unevenly spaced hand-set stations, with flat tangents at extrema.
            sealed class Profile
            {
                readonly float[] p,m;
                public Profile(params float[] data){
                    p=data;m=new float[p.Length/2];
                    float Slope(int i)=>(p[i+3]-p[i+1])/(p[i+2]-p[i]);
                    for(int i=2;i<p.Length-2;i+=2){
                        float a=Slope(i-2),b=Slope(i);
                        m[i/2]=a*b<=0?0:2*a*b/(a+b);
                    }
                }
                public float At(float x){
                    if(x<=p[0])return p[1];
                    for(int i=0;i<p.Length-2;i+=2)if(x<=p[i+2]){
                        float span=p[i+2]-p[i],t=(x-p[i])/span;
                        return Lerp(p[i+1],p[i+3],t*t*(3-2*t))+span*t*(1-t)*((1-t)*m[i/2]-t*m[i/2+1]);}
                    return p[p.Length-1];
                }
            }
            static BoneWeight Joint(int i)=>new BoneWeight{boneIndex0=i,weight0=1};
            static BoneWeight Mix(int i,int j,float t){
                t=Clamp01(t);
                if(t<.0001f)return Joint(i);
                if(t>.9999f)return Joint(j);
                return t<.5f?new BoneWeight{boneIndex0=i,boneIndex1=j,weight0=1-t,weight1=t}
                    :new BoneWeight{boneIndex0=j,boneIndex1=i,weight0=t,weight1=1-t};
            }
            public Tailor(Transform root,Dictionary<string,Transform> bones,Action<UnityEngine.Object> write)
            {
                parent=root;save=write;
                string[] names={"Hips","Spine","Chest","LUpperArm","LForearm","LHand","LThigh","LShin","LFoot","LToe",
                    "RUpperArm","RForearm","RHand","RThigh","RShin","RFoot","RToe"};
                joints=new Transform[names.Length];
                for(int i=0;i<names.Length;i++){indices[names[i]]=i;joints[i]=bones[names[i]];}
                pelvis=indices["Hips"];spine=indices["Spine"];chest=indices["Chest"];
            }
            static Color Tint(string rgb){ColorUtility.TryParseHtmlString("#"+rgb,out var c);return c;}
            Material Plain(string name,string rgb,float gloss,float metal=0){
                var mat=new Material(Shader.Find("HDRP/Lit")){name=name};
                mat.SetColor("_BaseColor",Tint(rgb));mat.SetFloat("_Smoothness",gloss);mat.SetFloat("_Metallic",metal);
                mat.SetFloat("_DoubleSidedEnable",1);mat.SetFloat("_DoubleSidedNormalMode",1);
                HDMaterial.ValidateMaterial(mat);save(mat);return mat;
            }

            // Periodic value noise. A common integer lattice means the derivative map also tiles.
            static float Hash(int x,int y,int key){
                unchecked{
                    uint h=(uint)x*0x85ebca6bu+(uint)y*0xc2b2ae35u+(uint)key*0x27d4eb2du;
                    h=(h^(h>>16))*0x7feb352du;h=(h^(h>>15))*0x846ca68bu;h^=h>>16;
                    return ((h>>8)/16777216f)-.5f;
                }
            }
            static float Noise(float u,float v,int nx,int ny,int seed){
                float x=u*nx,y=v*ny;int i=FloorToInt(x),j=FloorToInt(y);
                float fx=Fade(0,1,x-i),fy=Fade(0,1,y-j);
                int a=(i%nx+nx)%nx,b=(j%ny+ny)%ny;
                return Lerp(Lerp(Hash(a,b,seed),Hash((a+1)%nx,b,seed),fx),
                    Lerp(Hash(a,(b+1)%ny,seed),Hash((a+1)%nx,(b+1)%ny,seed),fx),fy);
            }
            static byte Byte(float v)=>(byte)Clamp(RoundToInt(v*255),0,255);
            // Fleece, rib knit, indigo twill, and oiled hide. No dependency on imported textures.
            Material Fabric(string label,string rgb,int kind,float gloss)
            {
                const int N=512;
                var col=new Color32[N*N];var norm=new Color32[N*N];var mask=new Color32[N*N];
                var heights=new float[N*N];var baseColor=Tint(rgb);
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    int idx=x+y*N;
                    float u=(float)x/N,v=(float)y/N;
                    float raw=Hash(x,y,433+kind);
                    float clouds=Noise(u,v,7,7,5)+.55f*Noise(u,v,18,25,9);
                    float flecks=Noise(u,v,101,134,46);
                    float lint=Noise(u,v,233,84,301);
                    float twill=Sin(Tau*(126*u+92*v+.143f*flecks));
                    float loops=Cos(Tau*135*u+1.4f*Sin(Tau*104*v));
                    float damp=Fade(.11f,.54f,Noise(u,v,5,8,15)+.25f*flecks);
                    float l,h,s=gloss+.11f*raw+.06f*clouds+.095f*damp;
                    if(kind==0){
                        h=.26f*raw+.14f*loops+.16f*lint+.17f*flecks;
                        l=1+.15f*clouds+.27f*raw+.26f*flecks+.18f*lint+.035f*loops+.28f*Fade(.34f,.50f,raw+.15f*lint);
                    }else if(kind==1){
                        float ribs=Cos(Tau*(87*u+.109f*Noise(u,v,24,5,5)));
                        h=.32f*ribs+.12f*loops+.18f*raw+.12f*lint;
                        l=1+.11f*clouds+.23f*raw+.13f*ribs+.19f*lint;
                    }else if(kind==2){
                        float warp=Noise(u,v,198,33,79);
                        h=.22f*twill+.14f*warp+.16f*raw+.14f*flecks;
                        l=1+.19f*clouds+.25f*raw+.13f*twill+.21f*warp+.21f*flecks+.21f*Fade(.38f,.5f,lint);
                    }else{
                        float pores=Noise(u,v,156,159,88);
                        float scars=Bell(Noise(u,v,23,21,34)+.08f*flecks,.037f);
                        h=.29f*pores+.11f*raw-.094f*scars+.19f*clouds;
                        l=1+.32f*clouds+.19f*pores+.12f*raw-.067f*scars;
                        s+=.14f*pores;
                    }
                    l*=1-.116f*damp;
                    float grey=kind==2?Max(0,l-1)*.075f:0;
                    col[idx]=new Color32(Byte(baseColor.r*l+grey),Byte(baseColor.g*l+grey*.54f),Byte(baseColor.b*l),255);
                    heights[idx]=h;
                    mask[idx]=new Color32(0,Byte(.953f+.07f*raw),255,Byte(s));
                }
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    int idx=x+y*N;
                    float dx=heights[(x+N-1)%N+y*N]-heights[(x+1)%N+y*N];
                    float dy=heights[x+((y+N-1)%N)*N]-heights[x+((y+1)%N)*N];
                    Vector3 normal=P(dx,dy,.77f).normalized;
                    norm[idx]=new Color32(Byte(.5f+.5f*normal.x),Byte(.5f+.5f*normal.y),Byte(.5f+.5f*normal.z),255);
                }
                Texture2D Map(string name,Color32[] pixels,bool linear){
                    var tex=new Texture2D(N,N,TextureFormat.RGBA32,true,linear){name=label+" · "+name,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=8};
                    tex.SetPixels32(pixels);tex.Apply(true,false);save(tex);return tex;
                }
                var mat=new Material(Shader.Find("HDRP/Lit")){name=label};
                mat.SetColor("_BaseColor",Color.white);
                mat.SetTexture("_BaseColorMap",Map("Albedo",col,false));
                mat.SetTexture("_NormalMap",Map("Relief",norm,true));mat.SetFloat("_NormalScale",kind==3?.68f:.76f);
                mat.SetTexture("_MaskMap",Map("Finish",mask,true));
                mat.SetFloat("_DoubleSidedEnable",1);mat.SetFloat("_DoubleSidedNormalMode",1);
                mat.SetFloat("_SmoothnessRemapMin",0);mat.SetFloat("_SmoothnessRemapMax",1);
                mat.SetFloat("_MetallicRemapMin",0);mat.SetFloat("_MetallicRemapMax",0);
                HDMaterial.ValidateMaterial(mat);save(mat);return mat;
            }
            Material Dye(Material source,string name,string color){
                var m=new Material(source){name=name};m.SetColor("_BaseColor",Tint(color));HDMaterial.ValidateMaterial(m);save(m);return m;
            }
            public void Sew()
            {
                fleece=Fabric("Washed spruce · heather fleece","313f39",0,.255f);
                rib=Fabric("Bottle green · rib knit","2a352f",1,.201f);
                jeans=Fabric("Indigo · ring spun twill","364d63",2,.279f);
                leather=Fabric("Timber · waxed leather","604735",3,.458f);
                edging=Dye(fleece,"Bound knit seams","c6c8c1");
                lining=Dye(fleece,"Hood lining","afb4ad");
                cord=Plain("Waxed cotton cord","485047",.27f);
                black=Plain("Inset · shadow","141817",.16f);
                nickel=Plain("Oxidized eyelets","8f8977",.62f,.81f);
                copper=Plain("Brass hardware","ae7642",.56f,.72f);
                thread=Plain("Washed ochre thread","976e44",.254f);
                denimHem=Dye(jeans,"Worn selvedge","e0ddcc");
                indigo=Dye(jeans,"Indigo seams","a5aaa9");
                sole=Plain("Tread · vulcanized rubber","24211e",.321f);
                welt=Plain("Boot · stitched welt","664a33",.396f);
                bootLace=Plain("Round boot laces","332a22",.31f);
                Sweatshirt();Finish("Pullover");
                for(int side=-1;side<=1;side+=2){Sleeve(side);Finish("Sleeve "+Side(side));}
                for(int side=-1;side<=1;side+=2)Trouser(side);
                Finish("Jeans");
                for(int side=-1;side<=1;side+=2){Boot(side);Finish("Boot "+Side(side));}
            }
            static string Side(int s)=>s<0?"L":"R";
            void Finish(string label){
                var mesh=new Mesh{name=label,indexFormat=verts.Count>65530?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.SetVertices(verts);mesh.SetUVs(0,uvs);mesh.subMeshCount=slots.Count;
                for(int i=0;i<slots.Count;i++)mesh.SetTriangles(triangles[i],i,false);
                mesh.boneWeights=weights.ToArray();
                var bind=new Matrix4x4[joints.Length];
                for(int i=0;i<joints.Length;i++)bind[i]=joints[i].worldToLocalMatrix*parent.localToWorldMatrix;
                mesh.bindposes=bind;
                mesh.RecalculateBounds();mesh.RecalculateNormals();
                var normals=mesh.normals;
                foreach(var j in joins){var n=(normals[j.x]+normals[j.y]).normalized;normals[j.x]=normals[j.y]=n;}
                mesh.normals=normals;mesh.RecalculateTangents();save(mesh);
                var go=new GameObject(label);go.transform.SetParent(parent,false);
                var skin=go.AddComponent<SkinnedMeshRenderer>();skin.bones=joints;skin.rootBone=joints[pelvis];
                skin.sharedMesh=mesh;skin.sharedMaterials=slots.ToArray();skin.quality=SkinQuality.Bone4;
                skin.localBounds=new Bounds(Vector3.zero,P(2.56f,2.41f,2.44f));
                verts.Clear();uvs.Clear();triangles.Clear();slots.Clear();weights.Clear();joins.Clear();
            }

            // Surfaces are split at UV wrap seams; their shading normals are welded after assembly.
            void Grid(Material m,int cols,int rows,Func<float,float,Vector3> position,Func<Vector3,BoneWeight> skin,float uScale,float vScale,bool flip=false,bool wrap=false)
            {
                int slot=slots.IndexOf(m);
                if(slot<0){slot=slots.Count;slots.Add(m);triangles.Add(new List<int>());}
                var tr=triangles[slot];
                for(int row=0;row<=rows;row++){
                    int start=verts.Count;
                    for(int col=0;col<=cols;col++){
                        float u=(float)col/cols,v=(float)row/rows;
                        var p=position(u,v);
                        verts.Add(p);uvs.Add(new Vector2(u*uScale,v*vScale));weights.Add(skin(p));
                        if(col==0||row==0)continue;
                        int c=verts.Count-1,b=c-cols-1,d=c-1,a=b-1;
                        if(flip){int t=b;b=d;d=t;}
                        tr.Add(a);tr.Add(b);tr.Add(c);tr.Add(a);tr.Add(c);tr.Add(d);
                    }
                    if(wrap)joins.Add(new Vector2Int(start,start+cols));
                }
            }
            // Parallel transport frame for cords, topstitching, rolled hems and eyelets.
            void Pipe(Material mat,Func<float,Vector3> path,float radius,int steps,Func<Vector3,BoneWeight> skin,int sides=6,bool closed=false,Func<float,float> thickness=null)
            {
                Vector3[] p=new Vector3[steps+1],x=new Vector3[steps+1],z=new Vector3[steps+1];
                float length=0;
                for(int i=0;i<=steps;i++){p[i]=path((float)i/steps);if(i>0)length+=Vector3.Distance(p[i],p[i-1]);}
                for(int i=0;i<=steps;i++){
                    var dir=(p[i==steps?(closed?1:steps):i+1]-p[i==0?(closed?steps-1:0):i-1]).normalized;
                    var axis=i>0?x[i-1]:(Abs(dir.z)<.81f?Vector3.forward:Vector3.up);
                    z[i]=Vector3.Cross(axis,dir).normalized;x[i]=Vector3.Cross(dir,z[i]).normalized;
                }
                if(closed){
                    var dir=(p[1]-p[steps-1]).normalized;
                    float angle=Vector3.SignedAngle(x[steps],x[0],dir)*Deg2Rad;
                    for(int i=0;i<=steps;i++){
                        float a=angle*i/steps;var t=x[i];
                        x[i]=t*Cos(a)-z[i]*Sin(a);z[i]=z[i]*Cos(a)+t*Sin(a);
                    }
                }
                Grid(mat,sides,steps,(u,v)=>{
                    int i=RoundToInt(v*steps);
                    return p[i]+(x[i]*Sin(u*Tau)+z[i]*Cos(u*Tau))*radius*(thickness==null?1:thickness(v));
                },skin,Tau*radius/Tile,length/Tile,false,true);
            }
            void Ring(Material mat,Vector3 p,Vector3 x,Vector3 y,float radius,float cross,Func<Vector3,BoneWeight> skin,int samples=16){
                Pipe(mat,t=>p+radius*(x*Cos(t*Tau)+y*Sin(t*Tau)),cross,samples,skin,6,true);
            }
            void Dashes(Material mat,Func<float,Vector3> path,int number,float r,Func<Vector3,BoneWeight> skin){
                for(int k=0;k<number;k++){
                    var a=path((k+.095f)/number);var b=path((k+.813f)/number);
                    Pipe(mat,t=>Vector3.Lerp(a,b,t),r,1,skin,4);
                }
            }

            readonly Profile half=new Profile(.947f,.180f,.961f,.182f,.995f,.176f,1.008f,.171f,1.019f,.184f,
                1.046f,.188f,1.105f,.179f,1.178f,.173f,1.256f,.186f,1.363f,.208f,1.419f,.225f,1.455f,.221f,
                1.478f,.194f,1.497f,.145f,1.513f,.100f,1.527f,.064f);
            readonly Profile depth=new Profile(.947f,.121f,.956f,.122f,.991f,.119f,1.008f,.114f,1.027f,.137f,
                1.071f,.133f,1.162f,.124f,1.218f,.114f,1.309f,.132f,1.365f,.14f,1.436f,.122f,
                1.465f,.109f,1.497f,.09f,1.527f,.067f);
            Vector3 Body(float a,float y,float offset=0){
                float x=Sin(a),z=Cos(a),back=Max(-z,0);
                float w=half.At(y),d=depth.At(y);
                float lift=Bell(x+.558f,.35f)*back*back*Fade(1.125f,.957f,y);
                float delta=.0026f*Sin(7*a+6*y)+.0017f*Sin(15*a+12*y)+.00092f*Cos(23*a-8*y);
                // Slack accumulates above the rib band and at the shoulder blades.
                float k=y-1.04f-.017f*Sin(3*a+.41f)-.013f*Cos(5*a-.1f);
                delta+=(.0092f*Crease(k,.021f)+.0051f*Crease(k-.054f,.020f))*Fade(.995f,1.03f,y);
                delta+=.0061f*Crease(y-1.15f+.083f*x-.025f*Sin(a*3),.025f)*back;
                delta+=.0045f*Crease(y-1.325f+.139f*Abs(x)+.019f*Sin(4*a),.026f)*Sq(x);
                delta+=.0058f*Bell(y-1.296f,.143f)*Sin(14*a+5.92f*y+.47f*Sin(y*15+3*a))*Sq(x);
                delta+=.0027f*Bell(y-1.338f,.119f)*Sin(9*a-10*y+.81f*Sin(a*6));
                delta-=.0054f*Bell(x,.126f)*Max(0,z)*Bell(y-1.387f,.069f);
                delta*=Fade(1.525f,1.466f,y)*(.53f+.47f*Fade(1,1.024f,y));
                float slope=(.0037f*Sin(a*4+y*7)+.0043f*Cos(a*3-y*4)) * Fade(1.155f,.952f,y);
                float u=y+slope+.035f*lift;
                return P((w+delta+offset)*x,u,(d+delta+offset)*z+.006f*Fade(1.285f,1.515f,y)+.017f*lift);
            }
            BoneWeight BodyWeight(Vector3 p){
                if(p.y<1.129f)return Mix(pelvis,spine,Fade(.968f,1.113f,p.y));
                return Mix(spine,chest,Fade(1.183f,1.373f,p.y));
            }
            void Sweatshirt(){
                Grid(fleece,88,86,(u,v)=>Body(Tau*(u-.5f),Lerp(.996f,1.527f,v)),BodyWeight,3.596f,1.932f,false,true);
                Grid(rib,88,14,(u,v)=>Body(Tau*(u-.5f),Lerp(.947f,1.009f,v),.0009f),BodyWeight,3.291f,.227f,false,true);
                Grid(lining,88,3,(u,v)=>Body(Tau*(u-.5f),.947f+.008f*v,-.038f*v),BodyWeight,3.291f,.123f,true,true);
                foreach(float h in new[]{.951f,1.002f,1.012f})
                    Pipe(edging,t=>Body(Tau*(t-.5f),h,.0013f),.00173f,88,BodyWeight,6,true);
                foreach(int s in new[]{-1,1}){
                    Pipe(edging,t=>Body(s*(1.546f+.058f*Sin(t*3.14f)),Lerp(1.008f,1.387f,t),.0008f),.00167f,54,BodyWeight);
                }
                // A curved patch follows the torso, with deeper ease at the two hand openings.
                Vector3 Pouch(float u,float v,float extra=0){
                    float width=.797f-.289f*Fade(.227f,1,v)+.039f*Sin(v*PI);
                    float a=(u*2-1)*width;
                    float y=Lerp(1.028f,1.168f,v)+.004f*Cos(3.97f*u+.4f)+.0033f*Sin(PI*v+u*4);
                    float depth=.0038f+.007f*Sin(PI*v)+.0025f*Sin(2.8f*PI*u+.3f)*Sin(PI*v);
                    return Body(a,y,depth+extra);
                }
                Grid(fleece,37,29,(u,v)=>Pouch(u,v),BodyWeight,1.003f,.54f);
                foreach(float k in new[]{0f,1f}){
                    Pipe(edging,t=>Pouch(t,k),.0023f,44,BodyWeight);
                    Pipe(edging,t=>Pouch(t,Lerp(k,1-k,.034f),.00042f),.00094f,44,BodyWeight);
                    Pipe(edging,t=>Pouch(k,t),.0027f,39,BodyWeight);
                    Pipe(edging,t=>Pouch(Lerp(k,1-k,.031f),t,.00078f),.00109f,38,BodyWeight);
                    Dashes(cord,t=>Pouch(Lerp(k,1-k,.016f),t,.00101f),32,.00042f,BodyWeight);
                }
                Hood();
            }
            // Folds hang from the collarbone, turn sharply at the back seam and roll inward at the opening.
            Vector3 Cowl(float a,float v,float offset=0){
                float x=Sin(a),z=Cos(a),rear=Max(0,-z),front=Max(0,z);
                float low=1.47f-.137f*rear*(1-.43f*Abs(x))-.032f*front+.0037f*Sin(a*3);
                float high=1.548f-.074f*Pow(front,3.3f)+.018f*rear+.008f*Sin(3*a+.31f);
                float y=Lerp(low,high,v)+.0064f*Sin(5*a+v*4)*Sin(v*PI);
                float ridge=.0129f*Crease(v-.137f-.043f*Sin(a*3),.115f)+.0134f*Crease(v-.459f-.061f*Cos(a*4),.124f)
                    +.0091f*Crease(v-.776f+.034f*Sin(5*a),.107f);
                float inner=(.026f-.012f*front)*Fade(.76f,1,v);
                float h=.0028f*Sin(a*8+v*4)+.0019f*Cos(11*a-v*7)+ridge*(1-.72f*front-.22f*Abs(x));
                float rx=.136f+.005f*Sin(v*PI)-inner+h;
                float rz=.137f+.017f*rear+.008f*Sin(PI*v)-inner+h;
                return P((rx+offset)*x,y,(rz+offset)*z+.009f*front-.004f);
            }
            void Hood(){
                BoneWeight Weight(Vector3 p)=>Joint(chest);
                Grid(fleece,76,37,(u,v)=>Cowl(Tau*(u-.5f),v),Weight,2.87f,.742f,false,true);
                Grid(lining,76,11,(u,v)=>{
                    float a=Tau*(u-.5f);
                    var p=Cowl(a,1,-.002f);
                    var q=P(.063f*Sin(a),1.486f-.041f*Max(0,Cos(a)),.013f+.067f*Cos(a));
                    var r=Vector3.Lerp(p,q,v);
                    r.y+=.016f*Sin(v*PI)*Max(0,-Cos(a));
                    return r;
                },Weight,2.81f,.381f,false,true);
                Grid(lining,76,5,(u,v)=>{
                    float a=Tau*(u-.5f);
                    return Vector3.Lerp(Cowl(a,0),Body(a,Clamp(Cowl(a,0).y+.008f,1.306f,1.50f),-.007f),v);
                },Weight,2.87f,.14f,true,true);
                Pipe(fleece,t=>Cowl((t-.5f)*Tau,1),.0103f,112,Weight,10,true);
                Pipe(edging,t=>Cowl((t-.5f)*Tau,.925f,.0016f),.00158f,112,Weight,6,true);
                Pipe(edging,t=>Cowl((t-.5f)*Tau,.053f,.00117f),.00174f,112,Weight,6,true);
                foreach(int sign in new[]{-1,1}){
                    Pipe(edging,t=>Cowl(sign*(PI-.019f),t,.0006f),.00184f,58,Weight,6);
                    Dashes(cord,t=>Cowl(sign*(PI-.034f),t,.00097f),38,.00049f,Weight);
                    var eye=Cowl(sign*.315f,.64f,.0025f);
                    Vector3 across=P(.95f,0,-sign*.29f);
                    Ring(black,eye,across,Vector3.up,.0055f,.00275f,Weight);
                    Ring(nickel,eye+Vector3.forward*.002f,across,Vector3.up,.00535f,.00132f,Weight);
                    Vector3 Draw(float t){
                        float x=eye.x*(1-.139f*Sin(t*PI*.74f))+.0026f*Sin(t*5.7f);
                        float y=eye.y-t*(sign>0?.193f:.213f)+.0041f*Sin(t*PI*2);
                        float z=Lerp(eye.z+.0044f,.147f,Fade(0,.119f,t))+.0039f*Sin(t*6+.25f)+.0041f*Sin(t*PI);
                        return P(x,y,z);
                    }
                    Pipe(cord,Draw,.00355f,54,BodyWeight,9,false,t=>1+.055f*Sin(t*Tau*33));
                    Pipe(cord,t=>Draw(.888f+t*.055f),.0059f,12,BodyWeight,9,false,t=>.649f+.39f*Sin(t*PI));
                    Pipe(edging,t=>Draw(.951f+t*.049f),.00363f,5,BodyWeight,9,false,t=>1.11f-.21f*t);
                }
            }
            readonly Profile sx=new Profile(0,.361f,.16f,.341f,.32f,.321f,.417f,.307f,.668f,.251f,.806f,.218f,.88f,.195f,.941f,.168f,1,.123f);
            readonly Profile sy=new Profile(0,.926f,.16f,1.021f,.32f,1.125f,.417f,1.172f,.668f,1.328f,.806f,1.397f,.88f,1.428f,.941f,1.442f,1,1.447f);
            readonly Profile sz=new Profile(0,.044f,.16f,.022f,.32f,-.007f,.417f,-.016f,.668f,-.004f,.813f,.001f,1,.002f);
            readonly Profile sleeveWidth=new Profile(0,.037f,.009f,.041f,.064f,.0408f,.089f,.0435f,.102f,.0501f,.121f,.057f,
                .171f,.056f,.259f,.0607f,.384f,.067f,.438f,.065f,.52f,.0604f,.688f,.067f,.804f,.073f,.872f,.069f,.946f,.044f,1,.007f);
            void Sleeve(int s){
                int arm=indices[Side(s)+"UpperArm"],fore=indices[Side(s)+"Forearm"],hand=indices[Side(s)+"Hand"];
                Vector3 Center(float t)=>P(s*sx.At(t),sy.At(t),sz.At(t));
                BoneWeight Skin(Vector3 p){
                    float above=(p.y-1.172f)*.943f-(s*p.x-.307f)*.302f+(p.z+.016f)*.072f;
                    if(above>.151f){
                        float distance=(.217f-s*p.x)*.83f+(p.y-1.442f)*.23f;
                        return Mix(arm,chest,.94f*Fade(-.052f,.084f,distance)*Fade(.156f,.268f,above));}
                    if(above<-.192f)return Mix(fore,hand,.09f*Fade(-.213f,-.259f,above));
                    return Mix(fore,arm,Fade(-.067f,.064f,above));
                }
                Vector3 Cloth(float t,float a,float extra=0){
                    var axis=(Center(t+.0032f)-Center(t-.0032f)).normalized;
                    var horizontal=Vector3.Cross(axis,Vector3.forward).normalized;
                    var outwards=Vector3.Cross(horizontal,axis);
                    float x=Sin(a),z=Cos(a),k=a*s;
                    float r=sleeveWidth.At(t);
                    float bunch=.006f*Crease(t-.138f+.021f*Cos(2*k-.75f),.016f)
                        +.0058f*Crease(t-.203f+.022f*Sin(k+.46f)+.013f*Sin(3*k),.023f)
                        +.0038f*Crease(t-.265f-.038f*Cos(k-.37f),.019f)
                        +.0058f*Crease(t-.343f+.041f*Sin(k-.33f),.026f)
                        +.0063f*Crease(t-.401f-.033f*Sin(k+.13f),.024f)
                        +.0043f*Crease(t-.467f-.028f*Cos(k*2+.323f),.017f);
                    float flutes=.0032f*Sin(6*k+4.6f*t+.71f*Sin(t*12+2*k))+.00184f*Cos(10*k-1.83f*t);
                    float d=(bunch*(.746f+.235f*z)+flutes+.0028f*Sin(3*k-t*6.94f))*Fade(.083f,.131f,t)*Fade(.995f,.85f,t);
                    return Center(t)+horizontal*(x*(r+d+extra))+outwards*(z*(r*(1.063f+.073f*Fade(.5f,.80f,t))+d+extra));
                }
                Grid(fleece,48,89,(u,v)=>Cloth(Lerp(.092f,1,v),Tau*(u-.5f)),Skin,1.483f,2.27f,false,true);
                Grid(rib,48,13,(u,v)=>Cloth(.101f*v,Tau*(u-.5f),.0009f),Skin,1.007f,.229f,false,true);
                foreach(float t in new[]{.006f,.087f,.099f,.848f})
                    Pipe(edging,u=>Cloth(t,Tau*u,.00123f),t>.80f?.00149f:.00193f,56,Skin,6,true);
                Pipe(edging,t=>Cloth(Lerp(.093f,.84f,t),s*(-1.88f-.156f*Sin(t*PI)),.0011f),.00143f,72,Skin);
                Dashes(cord,t=>Cloth(.855f,Tau*t,.00128f),73,.00043f,Skin);
                Grid(lining,48,3,(u,v)=>Vector3.Lerp(Cloth(0,Tau*u),Center(.016f)+(Cloth(.016f,Tau*u)-Center(.016f))*.682f,v),Skin,.96f,.059f,true,true);
            }

            readonly Profile shinWidth=new Profile(.142f,.064f,.172f,.069f,.211f,.0735f,.27f,.066f,.339f,.071f,.422f,.075f,.493f,.069f,
                .537f,.072f,.587f,.074f,.681f,.085f,.749f,.091f,.791f,.096f,.844f,.096f,.905f,.094f,.949f,.085f,1.014f,.078f);
            readonly Profile legDepth=new Profile(.142f,.075f,.212f,.078f,.284f,.073f,.386f,.082f,.441f,.079f,.505f,.072f,.551f,.077f,.633f,.082f,
                .735f,.096f,.81f,.103f,.877f,.122f,.917f,.118f,.947f,.109f,.979f,.097f,1.014f,.094f);
            readonly Profile legAxis=new Profile(.142f,.004f,.219f,.003f,.371f,-.003f,.461f,.006f,.539f,.021f,.663f,.014f,.754f,.003f,
                .815f,-.003f,.894f,-.007f,.926f,-.006f,1.014f,0);
            void Trouser(int side){
                int thigh=indices[Side(side)+"Thigh"],shin=indices[Side(side)+"Shin"],foot=indices[Side(side)+"Foot"];
                BoneWeight Skin(Vector3 p){
                    if(p.y>.714f)return Mix(thigh,pelvis,Fade(.752f,.918f,p.y));
                    if(p.y<.292f)return Mix(foot,shin,Fade(.081f,.223f,p.y));
                    return Mix(shin,thigh,Fade(.474f,.608f,p.y));
                }
                Vector3 Leg(float u,float y,float extra=0){
                    float a=u*Tau,x=-Cos(a),z=Sin(a),r=shinWidth.At(y),d=legDepth.At(y);
                    float rise=Fade(.773f,.863f,y);
                    float localX=Lerp(.110f,.096f,Fade(.20f,.77f,y));
                    localX=Lerp(localX,r,Fade(.737f,.773f,y));
                    float phase=side*.614f;
                    float f=.0067f*Crease(y-.209f+.019f*Sin(2*a+phase),.014f)
                        +.0059f*Crease(y-.251f+.042f*Sin(a+phase),.023f)
                        +.0033f*Crease(y-.301f-.027f*Cos(2*a+.54f),.017f)
                        +.0057f*Crease(y-.464f+.038f*Cos(a+phase),.021f)
                        +.0058f*Crease(y-.511f-.026f*Sin(a*2+.768f*side)+.0092f*side,.016f)
                        +.0048f*Crease(y-.552f-.033f*Cos(a-.23f+phase*.44f),.022f)
                        +.0042f*Crease(y-.595f+.042f*Cos(a+.53f),.018f);
                    f+=.002f*Sin(a*5-y*7+.67f*Sin(y*19+phase))+.00108f*Cos(8*a+3*y+phase);
                    f+=.0043f*Bell(y-.39f,.163f)*Sin(4*a+y*5.6f+.87f*Sin(a*2-y*10));
                    f+=.0051f*Crease(y-.756f+.037f*x,.021f)*(1.14f-Max(0,z)*.64f);
                    f*=Fade(.855f,.737f,y)*(.60f+.4f*Fade(.153f,.211f,y));
                    float legX=localX+(r+f*Fade(.74f,.651f,y)+extra)*x;
                    float legZ=(d+f+extra)*z;
                    float skirtX=(2*r+extra)*Sin(PI*u),skirtZ=(d+extra)*Cos(PI*u);
                    float front=Max(0,Cos(PI*u));
                    skirtZ+=front*(.00331f*Crease(y-.862f-.062f*Sin(PI*u),.018f)+.0029f*Crease(y-.90f-.049f*Sin(PI*u),.012f));
                    float xx=Lerp(legX,skirtX,rise);
                    float zz=Lerp(legZ,skirtZ,rise)+legAxis.At(y);
                    float h=y+.009f*Sin(a+.9f*side)*Fade(.269f,.153f,y)+.0037f*Cos(a*3+.61f)*Fade(.205f,.151f,y);
                    return P(xx*side,h,zz);
                }
                // The inner leg seam opens into the centre front and back seams above the crotch.
                Grid(jeans,56,131,(u,v)=>Leg(u,Lerp(.153f,1.012f,v)),Skin,2.075f,3.099f,side<0);
                Grid(denimHem,56,11,(u,v)=>Leg(u,.146f+v*.037f,.0038f+.0018f*Sin(PI*v)),Skin,1.663f,.141f,side<0,true);
                foreach(float h in new[]{.147f,.18f,.185f}){
                    Pipe(indigo,t=>Leg(t,h,.0042f),.00193f,63,Skin,6,true);
                }
                Dashes(thread,t=>Leg(t,.177f,.006f),83,.00073f,Skin);
                Pipe(indigo,t=>Leg(.505f+.009f*Sin(PI*t*1.47f),Lerp(.185f,.957f,t),.0012f),.00181f,118,Skin);
                Dashes(thread,t=>Leg(.497f+.009f*Sin(PI*t*1.47f),Lerp(.185f,.948f,t),.0016f),135,.00059f,Skin);
                Pipe(indigo,t=>Leg(.006f,Lerp(.183f,.778f,t),.001f),.00128f,70,Skin);
                // Invert the curved half-section to sew patches directly onto the underlying cloth.
                Vector3 At(float x,float y,bool rear,float stand){
                    float a=0,b=.5f;
                    for(int i=0;i<11;i++){
                        float m=(a+b)*.5f;
                        if(Abs(Leg(rear?1-m:m,y).x)<x)a=m;else b=m;
                    }
                    var p=Leg(rear?1-b:b,y);
                    p.z+=(rear?-1:1)*stand;
                    return p;
                }
                Vector3 Front(float t,float extra=0){
                    float x=.063f+.118f*t,y=.965f-.038f*Sin(t*PI*.72f)-.018f*t;
                    return At(x,y,false,.0038f+extra);
                }
                Pipe(indigo,t=>Front(t),.00312f,46,Skin);
                Dashes(thread,t=>Front(t,.0029f),27,.00079f,Skin);
                Dashes(thread,t=>Front(t,.0019f)-Vector3.up*.0051f,29,.00067f,Skin);
                foreach(float t in new[]{.06f,.941f})
                    Ring(copper,Front(t,.0031f),Vector3.right,Vector3.up,.00207f,.00157f,Skin,10);
                Vector3 Pocket(float u,float v,float stand=0){
                    float w=.106f+.021f*v;
                    float x=.1003f+(u-.5f)*w;
                    float low=.788f+.018f*Abs(2*u-1)+.0036f*(u-.5f);
                    float high=.919f+.009f*(u-.5f)+.0036f*Cos(u*Tau);
                    float y=Lerp(low,high,v);
                    var p=At(x,y,true,.0042f+stand);
                    float loose=Sin(PI*u)*(.0024f+.0045f*v);
                    if(side<0){
                        float body=Fade(.795f,.857f,y)*Fade(0,.161f,u)*Fade(1,.866f,u);
                        p.z=Lerp(p.z,-.1575f-.0034f*Sin(u*PI)-stand,body);
                    }else p.z-=loose;
                    return p;
                }
                Grid(jeans,31,26,(u,v)=>Pocket(u,v),Skin,.477f,.452f,side>0);
                foreach(float e in new[]{0f,1f}){
                    Pipe(indigo,t=>Pocket(e,t),.00231f,33,Skin);
                    Pipe(denimHem,t=>Pocket(t,e),e==0?.00214f:.00373f,40,Skin);
                    Dashes(thread,t=>Pocket(Lerp(e,1-e,.036f),t,.0017f),23,.00074f,Skin);
                    Dashes(thread,t=>Pocket(t,Lerp(e,1-e,.049f),.0016f),25,.00071f,Skin);
                    Dashes(thread,t=>Pocket(t,Lerp(e,1-e,.079f),.0016f),25,.00062f,Skin);
                }
                // Double-needle curved reinforcement across the pocket.
                for(int j=0;j<2;j++){
                    float line=.367f+.032f*j;
                    Dashes(thread,t=>Pocket(t,line+.064f*Abs(2*t-1)+.034f*Sin(Abs(t-.5f)*7.9f),.0018f),27,.00069f,Skin);
                }
                if(side==1){
                    Vector3 Fly(float t,float e){
                        float x=.002f+.023f*Sin(Fade(0,.37f,t)*PI*.5f);
                        return At(x+e,.823f+t*.149f,false,.0024f);
                    }
                    Pipe(indigo,t=>Fly(t,0),.0025f,39,Skin);
                    Dashes(thread,t=>Fly(t,.0031f),28,.00077f,Skin);
                    Dashes(thread,t=>Fly(t,.008f),29,.00069f,Skin);
                    Pipe(indigo,t=>Leg(1,Lerp(.777f,.986f,t),.00191f),.00219f,39,Skin);
                    Pipe(indigo,t=>Leg(0,Lerp(.778f,.981f,t),.0016f),.00249f,39,Skin);
                    Dashes(thread,t=>Leg(.992f,Lerp(.794f,.977f,t),.00224f),36,.00068f,Skin);
                }
            }

            readonly Profile shoeWidth=new Profile(-.086f,.001f,-.08f,.029f,-.066f,.047f,-.041f,.054f,.004f,.056f,.061f,.052f,
                .109f,.061f,.149f,.065f,.177f,.061f,.202f,.049f,.216f,.031f,.222f,.001f);
            readonly Profile crown=new Profile(-.086f,.035f,-.08f,.082f,-.066f,.171f,-.051f,.193f,-.002f,.206f,
                .026f,.193f,.052f,.167f,.079f,.136f,.103f,.11f,.13f,.092f,.161f,.085f,.184f,.083f,.207f,.073f,.217f,.059f,.222f,.041f);
            void Boot(int s){
                int foot=indices[Side(s)+"Foot"],toe=indices[Side(s)+"Toe"];
                BoneWeight Skin(Vector3 p)=>Mix(foot,toe,Fade(.109f,.191f,p.z));
                const float heel=-.086f,tip=.222f;
                float Center(float z)=>s*(.11f+.006f*Fade(.028f,.16f,z)-.003f*Fade(.164f,.22f,z));
                float Sole(float z)=>.031f+.011f*Fade(.162f,tip,z)+.0019f*Bell(z-.029f,.052f);
                float Bottom(float z)=>.007f+.011f*Fade(.156f,tip,z)+.008f*Bell(z-.028f,.049f);
                Vector3 Top(float a,float z,float extra=0){
                    float sn=Sin(a),cs=Max(0,Cos(a));
                    float rumple=.00251f*Crease(z-.121f-.017f*s*sn,.007f)+.00129f*Crease(z-.107f-.014f*s*sn,.004f);
                    rumple+=.0017f*Sin(a*7-z*18)*Bell(z-.026f,.059f);
                    float y=Lerp(Sole(z)-.002f,crown.At(z)+rumple,Pow(cs,.673f))+extra*cs;
                    float w=shoeWidth.At(z)*.954f+.0017f*Bell(z-.147f,.038f);
                    return P(Center(z)+(w+extra)*sn,y,z);
                }
                Grid(leather,34,62,(u,v)=>Top(PI*(u-.5f),Lerp(heel,tip,v)),Skin,.81f,1.4f,true);
                // Stacked sole, welt lip, rocker, separate tread blocks and a recessed arch.
                Vector3 Rand(float u,float v,float over){
                    float a=Tau*u;
                    float z=Lerp(heel,tip,.5f-.5f*Cos(a));
                    float sign=u<=.5f?1:-1;
                    float x=Center(z)+sign*(shoeWidth.At(z)+over)*Fade(0,.058f,Abs(Sin(a)));
                    return P(x,Lerp(Bottom(z),Sole(z),v),z);
                }
                Grid(sole,96,5,(u,v)=>Rand(u,v,.0012f*Sin(PI*v)),Skin,2.753f,.088f,true,true);
                Grid(welt,96,4,(u,v)=>Rand(u,.75f+.29f*v,.00189f*Sin(v*PI)),Skin,2.768f,.031f,true,true);
                Grid(sole,6,45,(u,v)=>{
                    float z=Lerp(heel,tip,v);
                    return P(Center(z)+(u*2-1)*shoeWidth.At(z),Bottom(z),z);
                },Skin,.43f,1.129f);
                Pipe(sole,t=>Rand(t,.648f,.0013f),.00162f,106,Skin,6,true);
                Pipe(welt,t=>Rand(t,1.025f,-.0008f),.00237f,106,Skin,6,true);
                Dashes(thread,t=>Rand(t,1.086f,-.00173f),100,.00078f,Skin);
                for(int j=0;j<13;j++){
                    float z=-.069f+j*.0219f;
                    if(z>.006f&&z<.056f)continue;
                    for(int side=-1;side<=1;side+=2){
                        float w=shoeWidth.At(z)*.429f;
                        Vector3 Tread(float u,float v){
                            float a=Tau*u+.125f*PI;
                            float dx=Sign(Cos(a))*Pow(Abs(Cos(a)),.45f);
                            float dz=Sign(Sin(a))*Pow(Abs(Sin(a)),.45f);
                            float width=.912f+.088f*v;
                            float xx=Center(z)+w*(1.073f*side+dx*width);
                            float zz=z+.00765f*dz*width+.0032f*dx*side;
                            return P(xx,Max(.0001f,Bottom(zz)-.0107f*(1-v)),zz);
                        }
                        Grid(sole,8,1,Tread,Skin,.38f,.04f,true,true);
                        Grid(sole,2,2,(u,v)=>{
                            if(u==.5f&&v==.5f)return P(Center(z)+w*1.073f*side,Max(.0001f,Bottom(z)-.0107f),z);
                            return Tread(Atan2(v-.5f,u-.5f)/Tau,0);
                        },Skin,.39f,.08f);
                    }
                }
                Material tongue=bootLace;
                Grid(tongue,13,24,(u,v)=>Top((u-.5f)*1.032f,Lerp(.025f,.132f,v),.0023f),Skin,.229f,.388f,true);
                foreach(int side in new[]{-1,1}){
                    // Separate folded leather facings and the reverse-stitched heel counters.
                    Grid(leather,10,17,(u,v)=>Top(side*Lerp(.33f,.94f,u),Lerp(.019f,.127f-.019f*u,v),.0034f),Skin,.164f,.48f,side>0);
                    Pipe(welt,t=>Top(side*.337f,Lerp(.022f,.127f,t),.00365f),.00159f,27,Skin);
                    Dashes(thread,t=>Top(side*.414f,Lerp(.029f,.121f,t),.00416f),20,.00069f,Skin);
                    Pipe(welt,t=>Top(side*Lerp(.65f,1.568f,t),.025f+.059f*t-.017f*Sin(t*PI),.00208f),.00194f,28,Skin);
                    Dashes(thread,t=>Top(side*Lerp(.66f,1.53f,t),.019f+.059f*t-.017f*Sin(t*PI),.00291f),22,.00071f,Skin);
                    Pipe(welt,t=>Top(side*Lerp(.735f,1.564f,t),-.062f+.049f*t,.0013f),.00247f,23,Skin);
                }
                Vector3 Eye(int side,int j){
                    float z=.044f+j*.0148f;
                    return Top(side*(.513f+.091f*Sin(j*.57f)),z,.0068f);
                }
                for(int j=0;j<6;j++)foreach(int side in new[]{-1,1}){
                    var p=Eye(side,j);
                    var dz=(Top(.5f*side,p.z+.002f)-Top(.5f*side,p.z-.002f)).normalized;
                    var dx=(Top(.5f*side+.008f,p.z)-Top(.5f*side-.008f,p.z)).normalized;
                    Ring(nickel,p,dx,dz,.00361f,.00126f,Skin,12);
                    if(j==5)continue;
                    var b=Eye(-side,j+1);
                    Pipe(bootLace,t=>{
                        float a=Lerp(side*(.513f+.091f*Sin(j*.57f)),-side*(.513f+.091f*Sin((j+1)*.57f)),t);
                        return Top(a,Lerp(p.z,b.z,t),.00681f+(.0028f+.0021f*side)*Sin(t*PI));
                    },.00191f,12,Skin);
                }
                Pipe(bootLace,t=>Top(Lerp(-.541f,.541f,t),.118f,.008f),.00187f,14,Skin);
                Vector3 Cap(float t,float dz,float extra){
                    float a=(t-.5f)*PI;
                    return Top(a,.144f-.008f*Cos(a)+dz,extra);
                }
                Pipe(welt,t=>Cap(t,0,.0011f),.00148f,42,Skin);
                Dashes(thread,t=>Cap(t,.0032f,.00147f),31,.00072f,Skin);
                Dashes(welt,t=>Cap(t,.0062f,.001f),31,.00062f,Skin);
            }
        }
    }
}

