using System;
using System.Collections.Generic;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    // A separate editor build lets the original yard, headworks and radio site remain intact.
    public sealed partial class WorksBuilder
    {
        const float Tau=2f*PI;
        readonly System.Random rng=new System.Random(0x71a7);
        readonly Material iron=M("454846","metal",.55f,.49f), ink=M("222626","metal",.46f,.32f),
            zinc=M("acaea4","metal",.67f,.54f), rubber=M("292a27","rubber",.53f),
            rust=M("955535","metal",.41f,.23f), tar=M("332f28","asphalt",.66f),
            brass=M("b68a4f","metal",.55f,.5f), glass=M("25312e","metal",.84f,.34f),
            paper=M("cdc7ab","paint",.43f), timber=M("76563b","wood",.49f), pine=M("ad8054","wood",.51f),
            sap=M("bd996b","wood",.49f), bark=M("483b2d","bark",.68f), green=M("535632","leaf",.61f),
            mud=M("615142","dirt",.65f), rock=M("726653","rock",.58f), silt=M("4e4840","gravel",.76f);
        Material blue, jade, red, yellow, steel, cast, cement, face, slab, saw, grit;
        int colliders, vertices, triangles, logs;
        Transform root;
        readonly List<Vector3> bypass=new List<Vector3>();
        float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
        int Pick(int n)=>rng.Next(n);
        WorksBuilder() {}
        public static void Build(Transform parent)
        {
            if(!parent)throw new ArgumentNullException(nameof(parent));
            var w=new WorksBuilder();
            var before=Kit.parent;
            try
            {
                w.Surfaces();
                w.Site(parent,6,"07 / Kiln and receiving deck",w.Mill);
                w.Site(parent,7,"08 / North Spur services",w.Relay);
                w.Site(parent,8,"09 / Intake and control works",w.Pump);
                Builder.Status($"Industrial works • {w.logs} surveyed stems, {w.vertices:N0} vertices, {w.triangles:N0} triangles, {w.colliders} block colliders");
            }
            finally {Kit.parent=before;}
        }
        void Site(Transform holder,int site,string label,Action build)
        {
            root=new GameObject(label).transform;
            root.SetParent(holder,false);
            root.position=Builder.origins[site];
            root.rotation=Quaternion.Euler(0,Builder.headings[site],0);
            Kit.parent=root;
            bypass.Clear();
            if(site==6) bypass.AddRange(new[]{V(0,1.64f,0),V(2,1.49f,5),V(-6,1.67f,6),V(-6,1.72f,25)});
            if(site==7) bypass.AddRange(new[]{V(-1.15f,1.78f,-.56f),V(2,1.8f,-7)});
            if(site==8) bypass.AddRange(new[]{V(0,1.58f,-1.7f),V(-2,1.66f,-7),V(-5,.67f,-1)});
            build();Finish();
            if(Kit.local!=Matrix4x4.identity)throw new InvalidOperationException("Unbalanced local transform in "+label);
        }
        void Finish()
        {
            var go=Flush(false);if(!go)return;
            Count(go.GetComponent<MeshFilter>().sharedMesh);
        }
        void Count(Mesh m)
        {
            vertices+=m.vertexCount;
            for(int k=0;k<m.subMeshCount;k++)triangles+=(int)m.GetIndexCount(k)/3;
        }
        void Begin(string label){Finish();Group(label);}
        // Collision only for solid, new, reachable volumes. Detail never acquires a triangle collider.
        void Block(float x,float y,float z,float w,float h,float d)
        {
            var q=Kit.local.rotation;
            var p=Kit.local.MultiplyPoint3x4(V(x,y,z));
            var b=new Bounds(Vector3.zero,V(w,h,d));
            foreach(var pt in bypass)
                if(b.SqrDistance(Quaternion.Inverse(q)*(pt-p))<.21f)
                    throw new InvalidOperationException("Industrial collision envelopes approach a review camera at "+pt);
            var t=root;
            if(Quaternion.Angle(q,Quaternion.identity)>.001f)
            {
                t=new GameObject("Oriented equipment footprint").transform;
                t.SetParent(root,false);t.localPosition=p;t.localRotation=q;p=Vector3.zero;
            }
            var c=t.gameObject.AddComponent<BoxCollider>();c.center=p;c.size=b.size;colliders++;
        }

        static void B(float x,float y,float z,float w,float h,float d,Material m,float yaw=0)
            =>Box(V(x,y,z),V(w,h,d),m,V(0,yaw,0));
        static void X(float x,float y,float z,float r,float length,Material m,int sides=10)
            =>Rod(V(x-length*.5f,y,z),V(x+length*.5f,y,z),r,m,sides);
        static void Y(float x,float y,float z,float r,float length,Material m,int sides=10)
            =>Rod(V(x,y-length*.5f,z),V(x,y+length*.5f,z),r,m,sides);
        static void Z(float x,float y,float z,float r,float length,Material m,int sides=10)
            =>Rod(V(x,y,z-length*.5f),V(x,y,z+length*.5f),r,m,sides);
        static void Cable(Material m,float r,params Vector3[] pts)
        {
            for(int k=1;k<pts.Length;k++)Rod(pts[k-1],pts[k],r,m,6);
        }
        static void Ring(Vector3 o,Vector3 a,Vector3 b,float r,Material m,int steps=18)
        {
            var prev=o+a;
            for(int j=1;j<=steps;j++)
            {
                float t=j*Tau/steps;var p=o+a*Cos(t)+b*Sin(t);
                Rod(prev,p,r,m,5);prev=p;
            }
        }
        static void Strip(float left,float right,float bottom,float top,float z,Material m,float u=0,float scale=1)
            =>Panel(V(left,top,z),V(right,top,z),V(right,bottom,z),V(left,bottom,z),m,u,1,scale,-1);
        void Screw(float x,float y,float z,float size=.011f)
        {
            Z(x,y,z-.003f,size*1.48f,.007f,iron,10);
            Z(x,y,z-.012f,size,.019f,zinc,6);
        }
        // Thin chips gather on folds and edges, with a light metal lip on the exposed side.
        void Scar(float x,float y,float z,float width,float length,Material m)
        {
            var a=V(x,y,z);var b=a+V(width,.16f*width,0);
            for(int j=1;j<=4;j++)
            {
                var c=a+V(R(-.3f,.29f)*width,-length*.25f,0);
                var d=c+V(width*(1.17f-.23f*j),R(-.14f,.15f)*width,0);
                Quad(a,b,d,c,m);a=c;b=d;
            }
        }
    }
}
