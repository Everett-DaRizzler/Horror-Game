using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Millimetre measurements for the face and hands. All detail is baked once in the editor.
    internal sealed class Portrait
    {
        const string PathArt = "Assets/AlderReach/Player/";
        readonly System.Random random = new System.Random(538);
        float R(float a,float b) => Lerp(a,b,(float)random.NextDouble());
        static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);
        static Vector2 UV(float x,float y) => new Vector2(x/1254,1-y/1254);
        static float G(float d,float s) => Exp(-d*d/(s*s));
        static float Blend(float a,float b,float x) => SmoothStep(0,1,InverseLerp(a,b,x));
        static float Cat(float a,float b,float c,float d,float t) => b+.5f*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));
        static float Curve(float[,] f,float x,int column)
        {
            int n=f.GetLength(0), i=0;
            while(i<n-2 && x>f[i+1,0]) i++;
            return Cat(f[Max(0,i-1),column],f[i,column],f[i+1,column],f[Min(n-1,i+2),column],InverseLerp(f[i,0],f[i+1,0],x));
        }
        public static Transform Node(string n,Transform t)
        {
            var c=new GameObject(n).transform;
            c.SetParent(t,false);
            return c;
        }
        class Surface
        {
            internal List<Vector3> pos=new List<Vector3>();
            internal List<Vector2> uv=new List<Vector2>();
            internal List<int> idx=new List<int>();
            public void Grid(int w,int h, Func<float,float,(Vector3 pos,Vector2 uv)> point,bool flip=false)
            {
                int start=pos.Count;
                for(int y=0;y<=h;y++)for(int x=0;x<=w;x++)
                {
                    var v=point((float)x/w,(float)y/h);
                    int a=start+y*(w+1)+x;
                    pos.Add(v.pos*.001f); uv.Add(v.uv);
                    if(x==w || y==h)continue;
                    int b=a+1,c=a+w+1,d=c+1;
                    if(flip)(b,c)=(c,b);
                    idx.Add(a);idx.Add(b);idx.Add(d);idx.Add(a);idx.Add(d);idx.Add(c);
                }
            }
            public void Strand(Func<float,Vector3> curve,Func<float,float> size,int length=10,int sides=5,float flat=.8f)
            {
                Vector3 a=Vector3.zero,b=Vector3.zero,center=Vector3.zero;
                Grid(sides,length,(u,v)=>{
                    if(u==0)
                    {
                        center=curve(v);
                        var t=(curve(Min(1,v+.003f))-curve(Max(0,v-.003f))).normalized;
                        if(v==0)a=Abs(t.x)>.92f?Vector3.up:Vector3.right;
                        b=Vector3.Cross(t,a).normalized; a=Vector3.Cross(b,t);
                    }
                    return (center+size(v)*(Cos(2*PI*u)*a+flat*Sin(2*PI*u)*b),new Vector2(u,v));
                });
            }
            public Mesh Bake(string name,Surface closed=null)
            {
                Mesh mesh=new Mesh{name=name,indexFormat=pos.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.SetVertices(pos);mesh.SetUVs(0,uv);mesh.SetTriangles(idx,0);
                mesh.RecalculateNormals();mesh.RecalculateTangents();
                if(closed!=null)
                {
                    var n=mesh.normals;
                    mesh.SetVertices(closed.pos);mesh.RecalculateNormals();var cn=mesh.normals;
                    mesh.SetVertices(pos);mesh.normals=n;mesh.RecalculateBounds();
                    mesh.AddBlendShapeFrame("Grip",100,pos.Select((v,i)=>closed.pos[i]-v).ToArray(),n.Select((v,i)=>cn[i]-v).ToArray(),null);
                }
                Save(mesh);return mesh;
            }
            public Transform Render(Transform p,string name,Material mat)
            {
                var t=Node(name,p);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=Bake(name);
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
                return t;
            }
        }
        static Material Skin(string texture)
        {
            var m=new Material(Shader.Find("HDRP/Lit")){name="Skin   /   "+texture};
            var map=AssetDatabase.LoadAssetAtPath<Texture2D>(PathArt+"Art/"+texture+".png");
            if(!map)throw new IOException(texture);
            m.SetTexture("_BaseColorMap",map);
            m.SetColor("_BaseColor",C("ffefe8"));m.SetFloat("_Smoothness",.325f);
            m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_DoubleSidedNormalMode",1);
            HDMaterial.ValidateMaterial(m);Save(m);return m;
        }

        // Height above pupil line, skull half-width, front plane, rear profile, projection limits.
        readonly float[,] skull={
            {-115,2,113,108,6},{-111,23,127,74,92},{-103,36,132,46,156},
            {-90,49,131,21,216},{-78,57,127,6,258},{-68,61,131,-13,279},
            {-56,64,131,-38,291},{-42,66,128,-53,298},{-29,68,126,-60,309},
            {-16,71,126,-63,316},{-6,72,125,-64,319},{3,72,125,-65,321},
            {13,72,130,-65,323},{27,73,132,-63,326},{44,75,130,-59,333},
            {62,75,123,-53,345},{77,71,111,-44,339},{94,58,93,-27,311},
            {105,41,74,-6,271},{112,21,55,13,175},{114,.4f,35,33,2}};
        float FaceZ(float x,float y)
        {
            float a=Abs(x),d=0;
            d+=5*G(a-34,23)*G(y+18,13)-6.5f*G(a-32,20)*G(y,11); // cheek and orbital margin
            d+=4.3f*G(a-31,14)*G(y,5.6f)+3.4f*G(a-27,21)*G(y-11,6);
            d-=3*G(a-57,10)*G(y+41,18);
            d+=13*G(x,8.3f)*G(y+13,23)+22*G(x,10.4f)*G(y+31,11); // bridge, tip, ala
            d+=11*G(a-12,5.7f)*G(y+38,6.4f)-5*G(a-10,4.6f)*G(y+41,2.8f);
            d+=4.6f*G(a,3)*G(y+42,4.2f);
            d+=2.2f*G(a-3.3f,2.4f)*G(y+52,6.7f);
            d+=4.5f*G(a,29)*G(y+66,19)+3*G(a-6,13)*G(y+64,3.5f)+3.6f*G(a,17)*G(y+72,4.4f);
            d-=2.3f*G(y+68-.003f*x*x,1.3f)*G(a,22)+1.4f*G(a-24,2.7f)*G(y+67,4);
            d+=2.5f*G(a,23)*G(y+94,8);
            return d;
        }
        public Transform Head(Transform bone)
        {
            var root=Node("Head   /   exterior",bone);root.localPosition=P(0,.087f,-.032f);
            var skin=Skin("Face");var face=new Surface();
            face.Grid(192,159,(u,v)=>{
                float angle=(u-.5f)*2*PI,y=Lerp(-115,114,v),w=Curve(skull,y,1),f=Curve(skull,y,2),back=Curve(skull,y,3);
                float s=Sin(angle),c=Cos(angle),x=s*w;
                float z=Lerp(back,f,.5f)+.5f*(f-back)*(c>=0?Pow(c,.72f):c)+Blend(.12f,.63f,c)*FaceZ(x,y);
                float py=595-y*4.94f;
                float px=Lerp(638,628,Blend(0,55,y))+s*Curve(skull,y,4);
                if(c<0){px=Lerp(px,628+Sign(s)*262,Blend(0,-.25f,c));py=Lerp(py,170,Blend(0,-.6f,c));}
                return (P(x,y,z),UV(px,Clamp(py,5,1164)));
            });
            var facial=face.Bake("Brow, nose, lids and jaw");
            facial.bindposes=new[]{Matrix4x4.identity};
            facial.boneWeights=Enumerable.Repeat(new BoneWeight{boneIndex0=0,weight0=1},facial.vertexCount).ToArray();
            var blink=new Vector3[facial.vertexCount];
            var speak=new Vector3[facial.vertexCount];
            for(int i=0;i<facial.vertexCount;i++)
            {
                Vector3 p=face.pos[i]*1000;
                if(p.z<74)continue;
                float x=Abs(p.x),y=p.y,side=Blend(19,12,Abs(x-31));
                float target=y>0?-1f:-1.3f;
                float lid=side*Blend(12,5.5f,Abs(y));
                blink[i]=P(0,(target-y)*lid,lid*.32f)*.001f;
                float jaw=Blend(-65,-71,y)*Blend(58,20,x)*Blend(73,120,p.z);
                speak[i]=P(0,-5.4f*jaw,-1.4f*jaw)*.001f;
            }
            facial.AddBlendShapeFrame("Eyelids",100,blink,null,null);
            facial.AddBlendShapeFrame("Jaw",100,speak,null,null);
            EditorUtility.SetDirty(facial);
            var mask=Node("Expression",root).gameObject.AddComponent<SkinnedMeshRenderer>();
            mask.sharedMesh=facial;mask.bones=new[]{root};mask.rootBone=root;
            mask.sharedMaterial=skin;mask.localBounds=new Bounds(Vector3.zero,Vector3.one*.4f);
            mask.updateWhenOffscreen=true;
            var ears=new Surface();
            foreach(int k in new[]{-1,1})
            {
                ears.Grid(48,25,(u,v)=>{
                    float t=u*2*PI,s=Sin(t),c=Cos(t),y=Lerp(-50,8,v),h=Pow(Max(.0001f,Sin(v*PI)),.42f),r=h*(10.4f+2*v);
                    float x=71+3*v+r*s,z=29+c*9*h+(1-v)*11-3*s;
                    z+=2.4f*G(s-.66f,.21f)-2.3f*G(s,.43f);
                    return (P(k*x,y,z),UV((k==1?275:984)-k*s*38,844-v*270));
                },k<0);
                ears.Strand(t=>P(k*(72+12*Sin(t*PI)), -43+48*t,44-10*t),t=>.25f+1.5f*Sin(t*PI),16,6);
            }
            ears.Render(root,"Pinnae",skin);
            var neck=new Surface();
            neck.Grid(64,30,(u,v)=>{
                float t=(u-.5f)*PI*2, s=Sin(t),c=Cos(t),y=Lerp(-254,-49,v);
                float r=55+38*Pow(1-v,2)+4*G(v-.48f,.18f)*G(Abs(s)-.6f,.2f);
                return (P(s*r,y,16+v*10+c*(r+5)+G(v-.47f,.07f)*G(s,.3f)*4),UV(630+156*s,277+184*v+4*c));
            });
            var collar=neck.Render(root,"Throat",skin);
            collar.SetParent(bone.parent,true);
            Hair(root);
            return root;
        }
        void Hair(Transform root)
        {
            var swatches=new[]{M("1b1714","plain",.34f),M("241d19","plain",.42f),M("30251d","plain",.35f),M("171516","plain",.46f)};
            var locks=swatches.Select(i=>new Surface()).ToArray();
            Vector3 Scalp(float angle,float t,float lift)
            {
                float c=Cos(angle),s=Sin(angle);
                float hairline=Lerp(2.5f,1.01f,Blend(-.56f,.94f,c))+.10f*G(c-.95f,.08f)-.12f*G(c+.02f,.19f);
                float q=t*hairline;
                float offset=lift+1.5f*Sin(13*angle+q*4)+2.1f*Sin(9*angle-q*7);
                return P((80+offset)*s*Sin(q),7+(114+offset)*Cos(q),31+(104+offset)*c*Sin(q));
            }
            locks[0].Grid(104,36,(u,v)=>(Scalp((u-.5f)*PI*2,1-v,-.6f),new Vector2(u,v)));
            // Irregular clumps, then finer flyaways along each lock.
            for(int i=0;i<490;i++)
            {
                float a=R(-PI,PI),start=R(.01f,.74f),end=Min(R(.96f,1.12f),start+R(.31f,.69f)),phase=R(0,6.28f),lift=R(2,10),swing=R(.06f,.19f);
                if(i<150){end=R(.95f,1.08f);start=R(.49f,.72f);}
                for(int j=0;j<3;j++)
                {
                    float ofs=R(-.044f,.044f),height=R(-1.1f,1.7f),r=j==0?R(1.4f,3.9f):R(.17f,1.12f);
                    locks[(int)(random.NextDouble()*4)].Strand(t=>{
                        float angle=a+ofs+Sign(a)*t*.20f+swing*Sin(phase+t*6.4f)+.018f*Sin(phase*2+t*13);
                        return Scalp(angle,Lerp(start,end,t),height+lift*Sin(PI*t)+1.3f*Sin(phase+10*t));
                    },t=>r*(.04f+Pow(1-t,.65f)),10,4);
                }
            }
            for(int i=0;i<53;i++)
            {
                float x=R(-57,57),fall=R(13,40),wave=R(7,16),phase=R(0,6),r=R(.21f,1.18f);
                locks[i%4].Strand(t=>{
                    float xx=x+wave*Sin(5.1f*t+phase)+6*Sin(PI*t),y=82-(fall+23)*t;
                    float f=Curve(skull,y,2),w=Curve(skull,y,1),back=Curve(skull,y,3);
                    float z=(f+back)*.5f+(f-back)*.5f*Pow(Max(.01f,1-xx*xx/(w*w)),.36f);
                    return P(xx,y,z+3+10*Sin(t*PI)+1.5f*Cos(7*t));
                },t=>r*(1.2f-t),15,5);
            }
            for(int k=0;k<4;k++)locks[k].Render(root,"Wet curls "+k,swatches[k]);
        }

        // Joint curves are in wrist space. The dorsal scan follows each digit through the grasp.
        Surface HandMesh(bool left,bool closed)
        {
            int side=left?-1:1;
            var hand=new Surface();
            float[,] palm={
                {-50,27,31,-1,0,1243},{-25,26,32,0,0,1208},{0,23,32,0,0,1088},
                {14,20,34,1,1,1000},{34,20,40,1,3,891},{52,18,44,1,2,776},
                {68,16,44,0,0,683},{83,14.5f,42,-1,0,594},{93,12,40,-2,1,549},{100,6,35,-3,2,517},{102,1,28,-4,3,508}};
            hand.Grid(50,31,(u,v)=>{
                float t=u*2*PI,cs=Cos(t),sn=Sin(t),h=Lerp(-11,102,v),w=Curve(palm,h,1),l=Curve(palm,h,2);
                float z=l*sn+Curve(palm,h,4),x=cs*w+Curve(palm,h,3);
                if(closed)
                {
                    // When raised the forearm runs up from underneath the radio.
                    float q=Blend(-9,34,h);
                    float cap=1-.99f*Blend(84,102,h);
                    float center=Lerp(-2,-25,Blend(-4,80,h));
                    float size=Lerp(25,32,q)*cap;
                    return (P(-4-cs*Lerp(22,14,q)*cap,center-sn*size,Lerp(-12,106,v)),UV(622-126*cs,1096-v*454));
                }
                if(h<0){z-=h*.24f;x+=h*.22f;}
                if(cs>0)x+=.85f*Pow(cs,2)*G(h-58,37)*Pow(Cos((z-10)*PI/20),6);
                
                var taper=1-.99f*Blend(-2,-11,h);return (P(side*x*taper,-h,z*taper),UV(637-sn*Lerp(146,189,Blend(12,59,h)),Curve(palm,h,5)));
            },side<0);
            for(int digit=0;digit<5;digit++)
            {
                bool thumb=digit==4;
                float offset=new[]{30.7f,10.2f,-10.7f,-29.8f,0}[digit];
                float length=new[]{.935f,1,.945f,.783f,1}[digit];
                float xc=new[]{500,611,712,807,0}[digit],tip=new[]{82,19,88,224,462}[digit];
                float[,] path;
                if(thumb)
                {
                    path=closed?(left?
                       new float[,]{{0,-4,3,22,15},{.24f,-6,-2,44,14},{.55f,-6,-7,70,13},{.8f,-5,-18,88,11},{.92f,-5,-26,94,9},{1,-5,-33,95,.4f}}:
                       new float[,]{{0,2,-29,24,15},{.23f,17,-40,35,14},{.52f,32,-55,41,12},{.83f,41,-74,41,10},{1,42,-82,38,3}}):
                       new float[,]{{0,-3,-28,23,14},{.26f,8,-47,37,15},{.53f,14,-63,52,13},{.83f,22,-84,56,11},{1,28,-96,57,4}};
                }
                else
                {
                    float off=5*(1-length)*6;
                    path=closed?(left?
                        new float[,]{{0,3,-72,0,12},{.20f,7,-100,0,11},{.4f,17,-112,0,10},{.62f,43,-114,0,9.5f},{.80f,65,-110+off,0,9},{.93f,71,-96+off,0,8},{1,71,-88+off,0,3}}:
                        new float[,]{{0,2,-72,0,12},{.22f,8,-94,0,11},{.44f,24,-105,0,10},{.60f,41,-106,0,9.5f},{.79f,56,-94+off,0,9},{.93f,58,-78+off,0,8},{1,54,-71+off,0,3}}):
                        new float[,]{{0,1,-72,0,12},{.21f,1,-97,0,11},{.46f,7,-128,0,10},{.59f,10,-143,0,9.4f},{.77f,17,-161,0,9},{.91f,24,-175,0,8},{1,30,-181,0,3}};
                }
                Vector3 Center(float t){
                    float x=-side*Curve(path,t,1),y=Curve(path,t,2),z=Curve(path,t,3);
                    if(!thumb&&closed){y+=53;z+=65;}if(!thumb){z+=offset*(1+(closed?-.045f:.17f)*t); if(!closed)y=-75+(y+75)*length;}
                    return P(x,y,z);
                }
                hand.Grid(24,35,(u,v)=>{
                    var p=Center(v);var tangent=(Center(Min(v+.002f,1))-Center(Max(0,v-.002f))).normalized;
                    var normal=Vector3.Cross(thumb&&closed?Vector3.up:Vector3.forward,tangent).normalized*side;
                    var lateral=Vector3.Cross(tangent,normal)*side;
                    float ang=2*PI*u,cs=Cos(ang),sn=Sin(ang);
                    float r=Curve(path,v,4)*(digit==3?.9f:1);
                    float d=r*(1-.92f*Blend(.964f,1,v))*(1-.071f*G(v-.53f,.031f)-.055f*G(v-.78f,.023f));
                    var xyz=p+d*(normal*(cs*(thumb?1:1.08f))+lateral*sn);
                    float px=thumb?Lerp(382,270,v)-sn*29:xc-sn*(digit==3?34:41)+v*(digit==0?24:digit==1?11:digit==2?-9:-8);
                    float py=thumb?Lerp(832,Max(480,tip),v):Lerp(digit==3?626:631,tip,v);
                    if(cs<0){float b=Blend(0,-.62f,cs)*(1-Blend(.75f,.93f,v));py=Lerp(py,740+v*160,b);px=Lerp(px,586+65*sn,b);}
                    return (xyz,UV(px,py));
                },side<0);
            }
            return hand;
        }


        // Torch space and wrist space share a forward direction. The heel of the palm
        // continues from the cuff, with knuckles descending around the underside.
        Surface TorchHand()
        {
            var a=new Surface();
            float[,] section={
                {-18,0,-5,12,16},{-4,0,-1,21,25},{10,0,1,24,30},
                {27,-1,6,23,34},{44,-2,7,19,34},{64,-3,8,16,31},
                {81,-4,10,16,28},{95,-4,10,15,24},{108,-5,9,12,18},{115,-7,8,2,5}};
            a.Grid(44,36,(u,v)=>{
                float t=2*PI*u,s=Sin(t),c=Cos(t),z=Lerp(-18,115,v);
                float x=Curve(section,z,1)+Curve(section,z,3)*c;
                float y=Curve(section,z,2)+Curve(section,z,4)*s;
                x+=.85f*G(z-75,33)*G(s+.36f,.53f)*Cos(z*.3f);
                return (P(x,y,z),UV(635-159*s,1168-611*v));
            });
            for(int i=0;i<5;i++)
            {
                bool thumb=i==4;
                float z0=105-i*20.4f;
                float[,] path=thumb?
                    new float[,]{{0,-4,25,32,15},{.2f,-11,32,48,15},{.42f,-20,39,63,13},{.70f,-27,44,86,12},{.92f,-32,46,108,10},{1,-32,45,116,.5f}}:
                    new float[,]{{0,-5,9,z0-4,12},{.18f,-10,-1,z0,11},{.4f,-24,-6,z0+1,10},{.59f,-41,-4,z0,9.8f},{.78f,-54,5,z0,9.3f},{.93f,-57,19,z0-2,8.3f},{1,-54,26,z0-3,.5f}};
                Vector3 Center(float t)=>P(Curve(path,t,1),Curve(path,t,2),Curve(path,t,3));
                float mid=new[]{501,611,713,802,0}[i],tip=new[]{88,25,94,222,482}[i];
                a.Grid(20,32,(u,v)=>{
                    var along=(Center(Min(1,v+.003f))-Center(Max(0,v-.003f))).normalized;
                    var dorsal=Vector3.Cross(thumb?Vector3.right:Vector3.forward,along).normalized;
                    if(thumb)dorsal=-dorsal;
                    var side=Vector3.Cross(along,dorsal);
                    float c=Cos(u*2*PI),s=Sin(u*2*PI),r=Curve(path,v,4)*(i==3?.89f:1);
                    var p=Center(v)+r*(c*dorsal+s*side);
                    float px=thumb?Lerp(389,266,v)+s*29:mid+s*(i==3?29:37)+v*(i==0?23:i==1?10:-6);
                    float py=thumb?Lerp(824,tip,v):Lerp(616,tip,v);
                    if(c<0){float blend=Blend(0,-.5f,c)*(1-Blend(.75f,.92f,v));px=Lerp(px,570+70*s,blend);py=Lerp(py,810+v*122,blend);}
                    return (p,UV(px,py));
                });
            }
            return a;
        }

        public SkinnedMeshRenderer Hand(Transform wrist,bool left,Material skin)
        {
            var node=Node(left?"Left hand   /   receiver":"Right hand   /   light",wrist);
            var m=(left?HandMesh(true,false):TorchHand()).Bake(node.name,left?HandMesh(true,true):null);
            m.bindposes=new[]{Matrix4x4.identity};
            m.boneWeights=Enumerable.Repeat(new BoneWeight{boneIndex0=0,weight0=1},m.vertexCount).ToArray();
            EditorUtility.SetDirty(m);
            var r=node.gameObject.AddComponent<SkinnedMeshRenderer>();
            r.bones=new[]{wrist};r.rootBone=wrist;r.sharedMesh=m;r.sharedMaterial=skin;
            r.localBounds=new Bounds(P(0,-.06f,0),Vector3.one*.43f);r.updateWhenOffscreen=true;
            return r;
        }
        public void Hands(Transform left,Transform right,out SkinnedMeshRenderer grip)
        {
            var skin=Skin("Hands");grip=Hand(left,true,skin);Hand(right,false,skin);
        }
        // Original equipment, reduced to a single renderer per prop at the grip pivot.
        public Transform Prop(string prop,Transform root)
        {
            var t=Node(prop,root);
            using var f=new BinaryReader(File.OpenRead(PathArt+"Editor/"+prop+".bytes"));
            int n=f.ReadInt32();
            var mats=new List<Material>();var sub=new List<int[]>();
            var pos=new List<Vector3>();var normal=new List<Vector3>();
            Vector3 Read() => P(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
            for(int i=0;i<n;i++)
            {
                var name=f.ReadString();
                mats.Add(name switch {
                    "Anodized basalt"=>M("343937","plain",.58f,.59f),
                    "Satin nickel"=>M("b2afa5","plain",.68f,.77f),
                    "Soft touch graphite"=>M("232525","plain",.39f),
                    "Transit ochre"=>M("d59139","plain",.56f,.35f),
                    "Reflector"=>M("d7e2e5","plain",.85f,.81f),
                    "Ivory ink"=>M("e9e5d0","plain",.38f),
                    "Passive LCD"=>M("b1bc93","plain",.52f),
                    "Moulded olive"=>M("50594e","plain",.36f),
                    "LED"=>Glow("ed440f",6),
                    _=>M("111515","plain",.38f)});
                int v=f.ReadInt32(),k=f.ReadInt32(),start=pos.Count;
                for(int j=0;j<v;j++){pos.Add(Read());normal.Add(Read());}
                var indices=new int[k];for(int j=0;j<k;j++)indices[j]=start+f.ReadInt32();
                sub.Add(indices);
            }
            var mesh=new Mesh{name=prop,indexFormat=IndexFormat.UInt32};
            mesh.SetVertices(pos);mesh.SetNormals(normal);mesh.subMeshCount=n;
            for(int j=0;j<n;j++)mesh.SetTriangles(sub[j],j);
            Save(mesh);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=mats.ToArray();
            return t;
        }
    }
}
