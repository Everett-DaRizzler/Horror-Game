using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class SpanBuilder
    {
        // Smoothed hot-driven heads. The base ring sits in the plate, the second ring
        // catches the sky. Omit the hidden underside. Shared variants cover
        // the differently detailed bays authored in the original bridge.
        sealed class Heads
        {
            readonly List<Vector3> xyz = new List<Vector3>();
            readonly List<Vector3> normals = new List<Vector3>();
            readonly List<Vector4> tangents = new List<Vector4>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> indices = new List<int>();
            const int Count = 8;
            public void Head(Vector3 p, Vector3 n, float radius=.022f)
            {
                int first = xyz.Count;
                Vector3 u = Vector3.Cross(n, n.y > .99f ? Vector3.right : Vector3.up).normalized;
                Vector3 v = Vector3.Cross(n,u);
                Vector2 seed = new Vector2(p.x + p.z*.381f, p.y + p.x*.491f);
                void Point(Vector3 pos, Vector3 normal, Vector2 tex)
                {
                    var t = (u - normal * Vector3.Dot(normal,u)).normalized;
                    xyz.Add(pos);
                    normals.Add(normal);
                    tangents.Add(new Vector4(t.x,t.y,t.z,1));
                    uv.Add(seed + tex*.042f);
                }
                Point(p+n*radius*.914f,n,Vector2.zero);
                for(int i=0; i<Count; i++)
                {
                    float a = (2*PI/Count)*i;
                    var r = u*Cos(a) + v*Sin(a);
                    var tex = new Vector2(Cos(a), Sin(a));
                    Point(p+(r*.732f+n*.656f)*radius,(r*.62f+n*.79f).normalized,tex*.732f);
                    Point(p+r*radius-n*.0017f,(r+n*.19f).normalized,tex);
                    int k=first+1+i*2, j=first+1+(i+1)%Count*2;
                    indices.Add(first);indices.Add(k);indices.Add(j);
                    indices.Add(k);indices.Add(k+1);indices.Add(j+1);
                    indices.Add(k);indices.Add(j+1);indices.Add(j);
                }
            }

            public Mesh Finish(string label)
            {
                var m = new Mesh{name=label};
                m.SetVertices(xyz);m.SetNormals(normals);m.SetTangents(tangents);
                m.SetUVs(0,uv);m.SetTriangles(indices,0);m.RecalculateBounds();
                Save(m);
                return m;
            }
        }

        Mesh Post(bool previous)
        {
            var h = new Heads();
            for(int k=0;k<36;k++)
            {
                float y=.55f+k*.19f;
                bool cap=y>=6.43f;
                for(int f=-1; f<=1; f+=2)
                for(int j=-1; j<=1; j+=2)
                {
                    if(!previous || f>0 || cap)
                        h.Head(V(.19f*j,y,f*(cap?.24f:y<1.62f?.186f:.177f)), Z*f, .023f);
                    if(!previous || f<0 || cap)
                        h.Head(V(f*(cap?.295f:.2735f),y,j*(cap?.132f:.094f)), X*f);
                }
            }
            return h.Finish(previous?"Rivets • existing post returns":"Rivets • built-up stanchion");
        }

        Mesh Bay(bool previousWeb, bool previousFoot)
        {
            var h = new Heads();
            for(int f=-1; f<=1; f+=2)
            {
                var a = V(0,7.04f,5*f);
                var b = V(0,.46f,0);
                var across=Vector3.Cross(X,(a-b).normalized);
                for(int face=-1;face<=1;face+=2)
                {
                    if(previousWeb && face>0) continue;
                    for(int k=1;k<35;k++)
                    {
                        var p=Vector3.Lerp(a,b,k/38f)+X*(.1935f*face);
                        for(int j=-1;j<=1;j+=2)
                            h.Head(p + across*(.123f*j),X*face);
                    }
                }
                for(int row=0;row<3;row++)
                for(int j=-3;j<=3;j++)
                {
                    if((previousFoot && row>0) || (row==0 && Abs(j)<2))continue;
                    h.Head(V(.224f*f,row==0?.557f:row==1?.794f:1.137f,j*(.201f-.02f*row)),X*f,.026f);
                }
                for(int j=-1;j<=1;j+=2)
                    for(int k=0;k<3;k++)
                        h.Head(V(.2875f*f,7.04f+.151f*k,-4.37f+.161f*j),X*f);
            }
            return h.Finish("Rivets • Warren brace "+(previousWeb?"return":previousFoot?"infill":"and shoe"));
        }

        readonly Dictionary<Mesh,Mesh> farModels=new Dictionary<Mesh,Mesh>();

        Mesh Simplified(Mesh model)
        {
            if(farModels.TryGetValue(model,out var reduced))return reduced;
            var vertices=model.vertices;
            var uv=model.uv;
            var normals=model.normals;
            var tangent=model.tangents;
            var index=new List<int>();
            const int ring=8;
            int count=vertices.Length/(2*ring+1);
            int v=0;
            // Keep the contact footprint and smooth normals. When the heads project
            // to just a few pixels, the intermediate ring no longer affects the profile.
            for(int i=0;i<count;i++)
            {
                int center=v;
                for(int j=0;j<=ring;j++)
                {
                    int from=i*(2*ring+1)+j*2;
                    vertices[v]=vertices[from];uv[v]=uv[from];
                    normals[v]=normals[from];tangent[v]=tangent[from];
                    v++;
                    if(j==0)continue;
                    index.Add(center);index.Add(center+j);index.Add(center+(j%ring)+1);
                }
            }
            reduced=new Mesh{name=model.name+" • distance"};
            reduced.SetVertices(vertices,0,v);reduced.SetUVs(0,uv,0,v);
            reduced.SetNormals(normals,0,v);reduced.SetTangents(tangent,0,v);
            reduced.SetTriangles(index,0);reduced.RecalculateBounds();
            Save(reduced);
            farModels.Add(model,reduced);
            return reduced;
        }

        void Place(Mesh model, Vector3 where)
        {
            var obj=new GameObject(model.name);
            obj.transform.SetParent(Kit.parent,false);
            obj.transform.localPosition=where;
            obj.AddComponent<MeshFilter>().sharedMesh=model;
            var r=obj.AddComponent<MeshRenderer>();
            r.sharedMaterial=plated;
            r.shadowCastingMode=ShadowCastingMode.Off;
            var far=new GameObject("Distance");
            far.transform.SetParent(obj.transform,false);
            far.AddComponent<MeshFilter>().sharedMesh=Simplified(model);
            var low=far.AddComponent<MeshRenderer>();
            low.sharedMaterial=plated;
            low.shadowCastingMode=ShadowCastingMode.Off;
            var lod=obj.AddComponent<LODGroup>();
            lod.fadeMode=LODFadeMode.CrossFade;
            lod.SetLODs(new[]{
                new LOD(.279f,new Renderer[]{r}) {fadeTransitionWidth=.032f},
                new LOD(.124f,new Renderer[]{low}) {fadeTransitionWidth=.183f}
            });
            lod.RecalculateBounds();
        }

        void Fasteners()
        {
            var post=Post(false);
            var retained=Post(true);
            var bay=Bay(false,false);
            var infill=Bay(false,true);
            var other=Bay(true,true);
            for(int s=-1;s<=1;s+=2)
            for(int z=-50;z<=50;z+=10)
            {
                bool authored=s>0 && z>=-10 && z<=20;
                var p=V(s*4.84f,0,z);
                Place(authored?retained:post,p);
                if(z!=50) Place(authored?(z<20?other:infill):bay,p+Z*5);
            }

            // Each foot reuses the same 6 anchor washers and stud caps.
            Group("Steelwork • bedplate washers and stud tails");
            for(int f=-1;f<=1;f+=2)
            for(int j=-1;j<=1;j++)
            {
                var p=V(f*.324f,.443f,j*.31f);
                Rod(p,p+Y*.011f,.052f,shoe,12);
                Cone(p+Y*.074f,p+Y*.083f,.034f,.029f,iron,6);
                Rod(p+Y*.079f,p+Y*.094f,.019f,steel,10);
                Cone(p+Y*.094f,p+Y*.098f,.019f,.015f,zinc,10);
            }
            var fasteners=End(.032f);
            bool first=true;
            for(int s=-1;s<=1;s+=2)
            for(int z=-50;z<=50;z+=10)
            {
                var foot=first?fasteners:UnityEngine.Object.Instantiate(fasteners,Kit.parent,false);
                first=false;
                foot.transform.localPosition=V(s*4.84f,0,z);
            }
        }
    }
}
