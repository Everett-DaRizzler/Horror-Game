using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    public static class ApparitionBuilder
    {
        // Kit.Start belongs to the caller. The sculpture never touches the kit's active batch.
        public static Apparition Create(Transform parent, int variant) =>
            new Figure().Build(parent,variant==0?0:1);
    }

    // Coordinates in metres in the unposed root. All joints share the same rest axes.
    internal sealed partial class Figure
    {
        const float Tau = PI*2;
        const float Hip = 1.45f, Knee = Hip-Apparition.Femur, Heel = Knee-Apparition.Tibia;
        const float Shoulder = 2.237f, Elbow = Shoulder-.527f, Wrist = Elbow-.569f;
        const float Skull = 2.719f, Face = .112f;
        readonly List<Transform> bones = new List<Transform>();
        readonly List<Vector3> rest = new List<Vector3>();
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector2> uvs = new List<Vector2>();
        readonly List<BoneWeight> influence = new List<BoneWeight>();
        readonly List<Vector2Int> weld = new List<Vector2Int>();
        readonly List<Material> surfaces = new List<Material>();
        readonly List<List<int>> indices = new List<List<int>>();
        Transform root;
        int hip, lumbar, chest, neck, throat, head, jaw;
        float mirror;
        int variant;
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        static float Sq(float a) => a*a;
        static float B(float d,float w) => Exp(-Sq(d/w));
        static float E(float a,float b,float x)
        {
            float t = Clamp01((x-a)/(b-a));
            return t*t*(3-2*t);
        }
        static float Fold(float d,float width) =>
            B(d,width)-.72f*B(d-width*1.21f,width*.83f);
        static Vector3 Rad(float a) => V(Sin(a),0,Cos(a));

        // Shape-preserving cubic interpolation. Pairs are coordinate and value.
        sealed class Curve
        {
            readonly float[] keys, tangent;
            public Curve(params float[] knots)
            {
                keys = knots;
                tangent = new float[keys.Length];
                float Rate(int i) => (keys[i+3]-keys[i+1])/(keys[i+2]-keys[i]);
                for (int i=2;i<keys.Length-2;i+=2)
                {
                    float a = Rate(i-2), b = Rate(i);
                    if (a*b>0) tangent[i] = 2*a*b/(a+b);
                }
            }
            public float At(float x)
            {
                if (x<=keys[0]) return keys[1];
                for (int i=0;i<keys.Length-2;i+=2)
                {
                    if (x>keys[i+2]) continue;
                    float h = keys[i+2]-keys[i], t = (x-keys[i])/h;
                    return Lerp(keys[i+1],keys[i+3],t*t*(3-2*t))
                        +h*t*(1-t)*((1-t)*tangent[i]-t*tangent[i+2]);
                }
                return keys[keys.Length-1];
            }
        }

        // A station is a height, half width, half depth and fore/aft displacement.
        sealed class Profile
        {
            readonly Curve width,depth,offset;
            public Profile(params float[] r)
            {
                Curve Read(int column)
                {
                    var pairs = new float[r.Length/2];
                    for (int j=0;j<r.Length;j+=4)
                    {
                        pairs[j/2]=r[j];
                        pairs[j/2+1]=r[j+column];
                    }
                    return new Curve(pairs);
                }
                width=Read(1);
                depth=Read(2);
                offset=Read(3);
            }
            public Vector3 At(float a,float h,float add=0) =>
                V((width.At(h)+add)*Sin(a),h,(depth.At(h)+add)*Cos(a)+offset.At(h));
        }

        int Joint(out Transform joint,string name,int parent,Vector3 p)
        {
            int id=bones.Count;
            joint=new GameObject(name).transform;
            joint.SetParent(parent<0?root:bones[parent],false);
            joint.localPosition = parent<0 ? p : p-rest[parent];
            bones.Add(joint);
            rest.Add(p);
            return id;
        }
        static BoneWeight Weight(int i) => new BoneWeight { boneIndex0=i,weight0=1 };
        static BoneWeight Weight(int i,int j,float t)
        {
            if (t<.0001f || i==j) return Weight(i);
            if (t>.9999f) return Weight(j);
            if (t>.5f) return Weight(j,i,1-t);
            return new BoneWeight { boneIndex0=i,boneIndex1=j,weight0=1-t,weight1=t };
        }
        delegate BoneWeight Skin(Vector3 p);
        static Skin Solid(int id) => p=>Weight(id);
        BoneWeight Torso(Vector3 p) => p.y<1.75f ?
            Weight(hip,lumbar,E(1.408f,1.719f,p.y)) : Weight(lumbar,chest,E(1.756f,2.03f,p.y));

        struct Limb
        {
            public int thigh,shin,ankle,toe,upper,fore,palm;
            public int[] finger;
            public float s;
        }

        Limb Limbs(Apparition.Side side,int sign)
        {
            string b = sign<0 ? "L " : "R ";
            var l = new Limb { s=sign,finger=new int[15] };
            l.thigh=Joint(out side.thigh,b+"Femur",hip,V(sign*.129f,Hip,0));
            l.shin=Joint(out side.shin,b+"Tibia",l.thigh,V(sign*.129f,Knee,0));
            l.ankle=Joint(out side.ankle,b+"Ankle",l.shin,V(sign*.129f,Heel,0));
            l.toe=Joint(out side.toe,b+"Forefoot",l.ankle,V(sign*.129f,.036f,.184f));
            l.upper=Joint(out side.arm,b+"Humerus",chest,V(sign*.304f,Shoulder,0));
            l.fore=Joint(out side.elbow,b+"Radius",l.upper,V(sign*.304f,Elbow,0));
            l.palm=Joint(out side.hand,b+"Carpus",l.fore,V(sign*.304f,Wrist,0));
            for (int j=0;j<5;j++)
            {
                int previous=l.palm;
                for (int i=0;i<3;i++)
                {
                    int k=j*3+i;
                    previous=Joint(out side.fingers[k],b+"Digit "+(j+1)+"."+(i+1),previous,
                        FingerBase(sign,j)+Vector3.down*Length(j)*JointAt(i));
                    l.finger[k]=previous;
                }
            }
            return l;
        }

        // A signed winding flag lets the same generator work from either side. Split UVs
        // at the back of every lathe and stitch its lighting normals before tangent baking.
        void Sheet(Material mat,int columns,int rows,Func<float,float,Vector3> point,
            Skin weights,float repeatU,float repeatV,bool seam=false,bool invert=false)
        {
            int slot = surfaces.IndexOf(mat);
            if (slot<0)
            {
                slot=surfaces.Count;
                surfaces.Add(mat);
                indices.Add(new List<int>());
            }
            var tri=indices[slot];
            for (int row=0;row<=rows;row++)
            {
                float v=(float)row/rows;
                int start=vertices.Count;
                for (int col=0;col<=columns;col++)
                {
                    float u=(float)col/columns;
                    Vector3 p=point(seam&&col==columns?0:u,v);
                    vertices.Add(p);
                    uvs.Add(new Vector2(u*repeatU,v*repeatV));
                    influence.Add(weights(p));
                    if (row==0||col==0) continue;
                    int c=vertices.Count-1, d=c-1, b=c-columns-1, a=b-1;
                    if (invert) { int swap=d; d=b; b=swap; }
                    tri.Add(a); tri.Add(b); tri.Add(c);
                    tri.Add(c); tri.Add(d); tri.Add(a);
                }
                if (seam) weld.Add(new Vector2Int(start,start+columns));
            }
        }

        void Round(Material m,int sides,int rows,float from,float to,
            Func<float,float,Vector3> sample,Skin weights,float repeats)
        {
            Sheet(m,sides,rows,(u,v)=>sample(Tau*(u-.5f),Lerp(from,to,v)),
                weights,repeats,Abs(to-from)*2.4f,true,to<from);
        }

        void Stud(Material mat,Skin weights,Vector3 p,Vector3 radii,int n=10,int rows=6,
            Quaternion? angle=null)
        {
            Quaternion q=angle??Quaternion.identity;
            Sheet(mat,n,rows,(u,v)=>
            {
                float a=Tau*u, b=(v-.5f)*(PI-.008f);
                return p+q*V(Sin(a)*Cos(b)*radii.x,Sin(b)*radii.y,Cos(a)*Cos(b)*radii.z);
            },weights,Max(.018f,radii.x*13),Max(.018f,radii.y*7),true);
        }

        // Parallel-transported sections keep seams stable through tight bends.
        void Cord(Material mat,Skin weights,Func<float,Vector3> path,float radius,int steps,
            int sides=5,Func<float,float> taper=null)
        {
            var p=new Vector3[steps+1];
            var x=new Vector3[steps+1];
            var z=new Vector3[steps+1];
            float total=0;
            for (int i=0;i<=steps;i++)
            {
                p[i]=path((float)i/steps);
                if (i>0) total+=(p[i]-p[i-1]).magnitude;
            }
            for (int i=0;i<=steps;i++)
            {
                Vector3 tangent=(p[Min(steps,i+1)]-p[Max(0,i-1)]).normalized;
                Vector3 initial = Abs(tangent.x)<.86f ? Vector3.right : Vector3.up;
                x[i]=Vector3.ProjectOnPlane(i>0?x[i-1]:initial,tangent).normalized;
                if (x[i].sqrMagnitude<.01f) x[i]=Vector3.Cross(tangent,initial).normalized;
                z[i]=Vector3.Cross(x[i],tangent);
            }
            Sheet(mat,sides,steps,(u,v)=>
            {
                int i=RoundToInt(v*steps);
                float r=radius*(taper==null?1:Max(.021f,taper(v)));
                return p[i]+r*(x[i]*Sin(Tau*u)+z[i]*Cos(Tau*u));
            },weights,radius*15,total*2.4f,true);
        }

        public Apparition Build(Transform parent,int id)
        {
            variant=id;
            mirror=variant==0?1:-1;
            root=new GameObject(id==0?"Sighting  /  near":"Sighting  /  far").transform;
            root.SetParent(parent,false);
            var rig=root.gameObject.AddComponent<Apparition>();
            rig.variant=id;
            hip=Joint(out rig.pelvis,"Pelvis",-1,V(0,Hip,0));
            lumbar=Joint(out rig.lumbar,"Lumbar",hip,V(0,1.552f,0));
            chest=Joint(out rig.chest,"Rib cage",lumbar,V(0,1.889f,0));
            neck=Joint(out rig.neck,"C7",chest,V(0,2.304f,.024f));
            throat=Joint(out rig.throat,"Throat",neck,V(0,2.519f,.043f));
            head=Joint(out rig.head,"Atlas",throat,V(0,Skull,Face));
            jaw=Joint(out rig.jaw,"Hinge",head,V(0,Skull-.032f,Face-.006f));
            Limb left=Limbs(rig.left,-1),right=Limbs(rig.right,1);
            Finish();
            Jacket(left,right);
            FaceAndThroat();
            foreach (var l in new[]{left,right})
            {
                Leg(l);
                Boot(l);
                Sleeve(l);
                Hand(l);
            }

            var mesh=new Mesh { name="Night shift  /  wet clothing and figure "+(id+1),
                indexFormat=vertices.Count>65530 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uvs);
            mesh.subMeshCount=surfaces.Count;
            for (int i=0;i<indices.Count;i++) mesh.SetTriangles(indices[i],i,false);
            mesh.boneWeights=influence.ToArray();
            var inverse=new Matrix4x4[bones.Count];
            for (int i=0;i<bones.Count;i++) inverse[i]=bones[i].worldToLocalMatrix*root.localToWorldMatrix;
            mesh.bindposes=inverse;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            var normals=mesh.normals;
            foreach (var pair in weld)
                normals[pair.x]=normals[pair.y]=(normals[pair.x]+normals[pair.y]).normalized;
            mesh.normals=normals;
            mesh.RecalculateTangents();
            Kit.Save(mesh);
            var renderer=root.gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh=mesh;
            renderer.bones=bones.ToArray();
            renderer.rootBone=root;
            renderer.sharedMaterials=surfaces.ToArray();
            renderer.quality=SkinQuality.Bone4;
            renderer.localBounds=new Bounds(V(0,1.5f,.33f),V(3.95f,3.94f,4.8f));
            rig.Pose(0,0,0,0,0,0,0);
            return rig;
        }
    }
}
