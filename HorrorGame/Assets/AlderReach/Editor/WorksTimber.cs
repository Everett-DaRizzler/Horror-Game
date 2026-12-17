using System.Collections.Generic;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class WorksBuilder
    {
        readonly List<Vector3> crossVerts=new List<Vector3>();
        readonly List<Vector2> crossUV=new List<Vector2>();
        readonly List<int> crossFaces=new List<int>();
        void Crosscut(Vector3 p,float r,bool rear,int segments)
        {
            int tile=Pick(9),start=crossVerts.Count;
            float seed=R(0,Tau);
            Vector2 uv=new Vector2(tile%3+.5f,tile/3+.5f)/3;
            crossVerts.Add(local.MultiplyPoint3x4(p));crossUV.Add(uv);
            for(int j=0;j<segments;j++)
            {
                float t=Tau*j/segments;
                float rough=R(-.013f,.011f)+.012f*Sin(t*7+seed)+.01f*Sin(3*t-seed);
                var rim=p+V(Cos(t),Sin(t),0)*r*(.929f+rough);
                crossVerts.Add(local.MultiplyPoint3x4(rim));
                crossUV.Add(uv+new Vector2(Cos(t+seed),Sin(t+seed))*.1584f);
                int a=start+1+j,b=start+1+(j+1)%segments;
                crossFaces.Add(start);crossFaces.Add(rear?a:b);crossFaces.Add(rear?b:a);
            }
        }
        void CrosscutMesh()
        {
            if(crossVerts.Count==0)return;
            var mesh=new Mesh{name="Mill • sawn faces at both ends"};
            mesh.SetVertices(crossVerts);mesh.SetUVs(0,crossUV);mesh.SetTriangles(crossFaces,0);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            Save(mesh);Count(mesh);
            var g=new GameObject(mesh.name);g.transform.SetParent(root,false);
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial=saw;
            crossVerts.Clear();crossUV.Clear();crossFaces.Clear();
        }
        // Read the existing taper and the randomized crosscut from the saved stem itself.
        // Cone emits four side vertices per segment and two cap triangles on interior segments.
        void DressStems()
        {
            Begin("07 / Log bunks • flaked bark, end splits and moss");
            foreach(var filter in Object.FindObjectsByType<MeshFilter>())
            {
                if(!filter.name.StartsWith("07 / Log deck")||filter.gameObject.scene!=root.gameObject.scene)continue;
                var mesh=filter.sharedMesh;if(!mesh||!mesh.isReadable)continue;
                var v=mesh.vertices;
                var intoSite=root.worldToLocalMatrix*filter.transform.localToWorldMatrix;
                for(int k=0;k<v.Length-6;k++)
                {
                    if(Abs(v[k+3].z-v[k].z-7.32f)>.004f || Abs(v[k+2].z-v[k+1].z-7.32f)>.004f)continue;
                    if((v[k+4]-v[k+1]).sqrMagnitude>.0000001f)continue;
                    int n=(v[k]-v[k+1]).sqrMagnitude>.01f?11:32;
                    if(k+10*n-12>v.Length)continue;
                    Vector3 a=Vector3.zero,b=Vector3.zero;
                    for(int j=0;j<n;j++)
                    {
                        int f=k+(j==0?0:10*j-6);
                        a+=v[f];b+=v[f+3];
                    }
                    a=intoSite.MultiplyPoint3x4(a/n);b=intoSite.MultiplyPoint3x4(b/n);
                    float r=Vector3.Distance(a,intoSite.MultiplyPoint3x4(v[k]));
                    float r2=Vector3.Distance(b,intoSite.MultiplyPoint3x4(v[k+3]));
                    if(r<.218f||r>.296f||Abs((b-a).magnitude-7.32f)>.02f)continue;
                    logs++;
                    Crosscut(a-Vector3.forward*(n==32?.019f:.0145f),r,false,n+9);
                    Crosscut(b+Vector3.forward*.0046f,r2,true,n+9);
                    if(a.z<35 && (a.y>1.2f||n==32||a.x<-5.48f||a.x>-2.5f))
                        BarkScales(a,b,r,r2,n);
                    k+=n*10-13;
                }
            }
            if(logs==0)Debug.LogWarning("No original log bunks were available for end-grain fitting.");
        }
        void BarkScales(Vector3 a,Vector3 b,float r,float r2,int sides)
        {
            int pieces=sides==32?54:32;
            for(int j=0;j<pieces;j++)
            {
                int sector=Pick(sides);
                var tangent=V(0,0,1);
                Vector3 Skin(float t,float u,float lift)
                {
                    float angle=Tau*(sector+u)/sides;
                    float corr=Cos(PI/sides)/Cos((u-.5f)*Tau/sides);
                    var radial=V(-Cos(angle),-Sin(angle),0);
                    return Vector3.LerpUnclamped(a,b,t)+radial*(Lerp(r,r2,t)*corr+lift);
                }
                float start=R(.001f,.938f),size=Min(1-start,R(.011f,.093f)),lift=R(.005f,.014f);
                if(j<6){start=0;size=R(.007f,.029f);}
                var m=j%9==0?green:j%3==0?timber:bark;
                float u=R(.024f,.43f),w=R(.19f,.57f);
                var p=Skin(start,u,.002f);var q=Skin(start+.18f*size,u+w,lift);
                var h=Skin(start+.72f*size,u+w*.89f,lift*.72f);
                var l=Skin(start+size,u+w*.21f,.002f);var g=Skin(start+.57f*size,u-.072f,lift*.68f);
                Quad(p,q,h,g,m);Tri(g,h,l,m);
                if(j%4==0)Tri(p,q,Skin(start+.18f*size,u+w,-.003f),bark);
                if(j%16==0)
                {
                    var p0=Skin(start+.01f,u,-.006f);
                    var p1=Skin(start+.012f,u,R(.027f,.076f));
                    Cone(p0,p1,.027f,.014f,bark,6);
                    Rod(p1,p1+(p1-p0).normalized*.002f,.013f,timber,6);
                }
            }
        }
        void TieDown(float x,float z,int rows,int cols)
        {
            float top=.443f+.456f*(rows-1)+.27f;
            float span=(cols-1)*.268f,shift=(rows-1)%2*.268f;
            var a=V(x-span+shift,top,z);var b=V(x+span-shift,top,z);
            for(int s=-1;s<=1;s+=2)
            {
                float xx=x+s*(span+.29f);
                var p=s<0?a:b;
                var q=V(xx,top-.185f,z);
                Cable(iron,.016f,p,q,V(xx,.265f,z));
                B(xx,.315f,z,.069f,.177f,.121f,cast);
                Z(xx,.332f,z,.048f,.139f,steel,10);
                Z(xx,.332f,z-.081f,.027f,.036f,rust,6);
                Beam(V(xx,.31f,z-.104f),V(xx,.58f,z-.192f),.028f,.043f,iron);
                B(xx,.156f,z,.23f,.209f,.281f,iron);
                B(xx,.174f,z,.265f,.044f,.305f,steel);
                B(xx,.728f,z,.086f,.185f,.069f,rubber);
                X(xx,.728f,z,.039f,.141f,zinc,8);
            }
            Rod(a,b,.017f,iron,8);
            for(int i=0;i<7;i++) X(x-.176f+i*.045f,top,z,.022f,.026f,steel,7);
        }
        void Bunk(float x,float z,int n,int tiers,float yaw)
        {
            Push(V(x,0,z),V(0,yaw,0));
            for(int s=-1;s<=1;s+=2)
            {
                float zz=s*2.16f;
                B(0,.146f,zz,n*.54f+.5f,.281f,.231f,timber);
                B(0,.286f,zz,n*.54f+.48f,.034f,.237f,iron);
                for(int h=-1;h<=1;h+=2)
                {
                    float xx=h*(n*.271f+.08f);
                    B(xx,.791f,zz,.129f,1.54f,.13f,cast);
                    B(xx,1.365f,zz,.142f,.137f,.145f,yellow);
                    B(xx,.25f,zz,.238f,.44f,.241f,rust);
                    Z(xx,.287f,zz-.129f,.047f,.051f,steel,6);
                }
            }
            for(int j=0;j<tiers;j++)
            for(int i=0;i<n-j;i++)
            {
                float xx=(i-(n-j-1)*.5f)*.537f,y=.565f+j*.454f;
                float r=R(.244f,.275f),r2=r*R(.91f,.988f);
                var a=V(xx,y,-3.4f+R(-.42f,.44f));var b=V(xx+R(-.07f,.07f),y+R(-.028f,.016f),3.47f+R(-.27f,.26f));
                Cone(a,b,r,r2,j%2==0?bark:M("514236","bark",.65f),19);
                Crosscut(a-Vector3.forward*.006f,r,false,24);
                Crosscut(b+Vector3.forward*.006f,r2,true,24);
                if(j==tiers-1)BarkScales(a,b,r,r2,19);
            }
            Block(0,(.82f+.45f*(tiers-1))*.5f,0,n*.546f,.82f+.45f*(tiers-1),6.83f);
            Pop();
        }
        void LogField()
        {
            DressStems();
            Begin("07 / Scale yard • choker wires and winch stays");
            TieDown(-2.521f,5.23f,5,7);TieDown(-2.521f,8.36f,5,7);
            TieDown(-4.16f,14.44f,4,8);TieDown(-4.16f,18.07f,4,8);
            TieDown(-4.06f,23.19f,3,9);TieDown(-4.06f,27.52f,3,9);
            Begin("07 / West yard • receiving bunks");
            Bunk(-13.67f,17.34f,7,3,8);Bunk(-14.8f,27.04f,7,4,3);
            Bunk(-12.48f,41.2f,9,3,-4);Bunk(-13.1f,50.3f,8,2,-5);
            CrosscutMesh();
        }
    }
}
