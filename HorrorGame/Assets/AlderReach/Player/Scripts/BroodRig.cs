using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        // Pallor.py exports a common, fully articulated pump crew uniform plus
        // three individually sculpted head and shoulder casts in the same bind pose.
        readonly Apparition[] brood=new Apparition[3], startle=new Apparition[3];
        readonly Dictionary<string,(Mesh mesh, Material[] paints)> skins=new Dictionary<string,(Mesh, Material[])>();
        Material[] tissues;
        Transform portrait;
        Light rim, portraitKey, portraitEdge;
        float attackDistance;
        Vector3 oldFoot;
        Apparition impression;
        void DyeBrood()
        {
            if(tissues!=null)return;
            tissues=new Material[10];
            void Paint(int i,string name,string map,Color tint,float gloss,float bump,float fill=0)
            {
                var m=tissues[i]=Keep(new Material(Shader.Find("HDRP/Lit")){name="Intake / "+name});
                if(map!=null){
                    m.SetTexture("_BaseColorMap",Resources.Load<Texture2D>("Reed/"+map));
                    m.SetTexture("_NormalMap",Resources.Load<Texture2D>("Reed/"+map+"N"));
                    m.SetTexture("_MaskMap",Resources.Load<Texture2D>("Reed/"+map+"M"));
                }
                m.SetColor("_BaseColor",tint);
                m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",gloss);
                m.SetFloat("_SmoothnessRemapMin",gloss*.48f);
                m.SetFloat("_SmoothnessRemapMax",Min(.94f,gloss+.14f));
                m.SetFloat("_NormalScale",bump);
                m.SetColor("_EmissiveColor",new Color(.71f,.88f,1)*fill);
                HDMaterial.ValidateMaterial(m);
            }
            Paint(0,"Pallor","Husk",new Color(.91f,.944f,.958f),.56f,.87f,.52f);
            Paint(1,"Eyelid","Sinew",new Color(.863f,.74f,.72f),.59f,.74f);
            Paint(2,"Hollow",null,new Color(.037f,.028f,.025f),.19f,0);
            Paint(3,"Calcite","Spur",new Color(1,.97f,.9f),.58f,1.1f,.39f);
            Paint(4,"Milky eye","Husk",new Color(.33f,.388f,.42f),.71f,.25f,.21f);
            Paint(5,"Drowned coat","Spur",new Color(.343f,.376f,.376f),.423f,1.3f,.16f);
            Paint(6,"Frayed cuff","Husk",new Color(.397f,.433f,.421f),.47f,1.34f,.181f);
            Paint(7,"Lacrimal duct",null,new Color(.149f,.144f,.137f),.82f,.56f);
            Paint(8,"Clouded lens","Spur",new Color(.561f,.62f,.635f),.713f,.36f,.445f);
            Paint(9,"Windburn","Husk",new Color(.798f,.647f,.614f),.587f,.62f,.28f);
        }
        void Dress(string model,Transform node,Transform[] joints,Transform root)
        {
            if(!skins.TryGetValue(model,out var skin)){
                var blob=Resources.Load<TextAsset>("Creation/"+model);
                using var r=new BinaryReader(new MemoryStream(blob.bytes));
                // Two arrays of float triples. First positions, then UV and
                // a lossless 20-bit payload (two 6-bit bones and 8-bit blend).
                int n=r.ReadInt32()/2,faces=r.ReadInt32();
                var p=new Vector3[n]; var uv=new Vector2[n];var w=new BoneWeight[n];
                for(int i=0;i<n;i++)p[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                for(int i=0;i<n;i++){
                    uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                    int packed=RoundToInt(r.ReadSingle()*1048576);
                    int a=packed&63,b=(packed>>6)&63,weight=packed>>12;
                    if(weight>127){int h=b;b=a;a=h;weight=255-weight;}
                    float v=weight/255f;
                    w[i]=new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-v,weight1=v};
                }
                var ids=new List<int>[tissues.Length];
                int count=0;
                for(int i=0;i<faces;i++){
                    int k=r.ReadInt32();
                    if(ids[k]==null){ids[k]=new List<int>();count++;}
                    for(int q=0;q<3;q++)ids[k].Add(r.ReadInt32());
                }
                var mesh=Keep(new Mesh{name="Intake / "+model,indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16});
                var bind=new Matrix4x4[joints.Length];
                for(int i=0;i<bind.Length;i++)bind[i]=joints[i].worldToLocalMatrix*root.localToWorldMatrix;
                mesh.vertices=p;mesh.uv=uv;mesh.bindposes=bind;mesh.boneWeights=w;mesh.subMeshCount=count;
                var paints=new Material[count];
                int section=0;
                for(int i=0;i<ids.Length;i++)if(ids[i]!=null){
                    mesh.SetTriangles(ids[i],section,false);paints[section++]=tissues[i];
                }
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                mesh.UploadMeshData(true);skin=(mesh,paints);skins.Add(model,skin);
            }
            var renderer=node.gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh=skin.mesh;renderer.sharedMaterials=skin.paints;
            renderer.bones=joints;renderer.rootBone=root;
            renderer.quality=SkinQuality.Bone2;
            renderer.localBounds=new Bounds(new Vector3(0,1.48f,.29f),new Vector3(4.26f,3.97f,4.91f));
        }
        Apparition Mold(string model,int id,Transform parent)
        {
            var root=Node(parent,model,Vector3.zero);
            root.gameObject.SetActive(false);
            var person=root.gameObject.AddComponent<Apparition>();
            person.variant=id==0?3:id==1?0:2;
            // The surface rig's rest lengths and finger numbering. Both casts
            // share the original solver, which locks footfalls in world space.
            var bones=new Transform[51];var rest=new Vector3[bones.Length];
            int n=0;
            Transform Bone(string name,int parentIndex,float x,float y,float z=0){
                var at=new Vector3(x,y,z);
                var part=Node(parentIndex<0?root:bones[parentIndex],name,parentIndex<0?at:at-rest[parentIndex]);
                rest[n]=at;bones[n++]=part;return part;
            }
            person.pelvis=Bone("Pelvis",-1,0,1.45f);
            person.lumbar=Bone("Lumbar",0,0,1.552f);
            person.chest=Bone("Sternum",1,0,1.889f);
            person.neck=Bone("C7",2,0,2.304f,.024f);
            person.throat=Bone("Larynx",3,0,2.519f,.043f);
            person.head=Bone("Atlas",4,0,2.719f,.112f);
            person.jaw=Bone("Mandible",5,0,2.687f,.106f);
            for(int side=-1;side<=1;side+=2){
                var a=side<0?person.left:person.right;
                int first=n;
                string l=side<0?"L ":"R ";
                a.thigh=Bone(l+"Femur",0,side*.129f,1.45f);
                a.shin=Bone(l+"Tibia",first,side*.129f,.793f);
                a.ankle=Bone(l+"Ankle",first+1,side*.129f,.122f);
                a.toe=Bone(l+"Metatarsals",first+2,side*.129f,.036f,.184f);
                a.arm=Bone(l+"Humerus",2,side*.304f,2.237f);
                a.elbow=Bone(l+"Radius",first+4,side*.304f,1.71f);
                a.hand=Bone(l+"Carpus",first+5,side*.304f,1.141f);
                for(int i=0;i<5;i++){
                    float squared=(i-1)*(i-1);
                    float x=side*(i==4?.283f:.302f-.0022f*squared);
                    float y=i==4?1.07f:.978f+.006f*squared;
                    float z=i==4?.061f:.053f-i*.0365f;
                    float length=i switch{0=>.196f,1=>.223f,2=>.257f,3=>.218f,_=>.151f};
                    for(int j=0;j<3;j++){
                        float dy=(j==0?0:j==1?.418f:.767f)*length;
                        a.fingers[i*3+j]=Bone(l+"Digit "+i+"."+j,j==0?first+6:n-1,x,y-dy,z);
                    }
                }
            }
            Dress("Tarsus",root,bones,root);
            Dress(model,Node(root,"Features",Vector3.zero),bones,root);
            return person;
        }
        static Vector3 FacePoint(Apparition rig)=>rig.head.TransformPoint(0,-.029f,.112f);
        internal void MeterBrood(Vector3 at,Vector3 view,ref float range,ref float gain)
        {
            if(impression&&impression.gameObject.activeSelf){
                gain=.0015f;return;
            }
            if(!animal||!animal.gameObject.activeSelf||beast<0)return;
            var delta=FacePoint(brood[beast])-at;
            float d=delta.magnitude;
            if(d>=7||Vector3.Dot(delta.normalized,view)<.61f)return;
            range=Min(d,range);
            gain=Min(gain,Lerp(.082f,.81f,Ease(.73f,6.8f,d)));
        }
    }
}
