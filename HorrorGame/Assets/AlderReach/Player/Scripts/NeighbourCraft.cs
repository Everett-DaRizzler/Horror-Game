using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Alder
{
    // Work entirely in the owner's local frame. Each fixed assembly becomes
    // one bounded mesh, with a separate submesh per surface.
    internal sealed class NeighbourCraft
    {
        readonly List<Vector3> points=new();
        readonly List<Vector3> normals=new();
        readonly List<Vector2> uvs=new();
        readonly List<Material> materials=new();
        readonly List<List<int>> slots=new();
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        List<int> Slot(Material m)
        {
            int j=materials.IndexOf(m);
            if(j>=0)return slots[j];
            materials.Add(m);
            var ids=new List<int>();
            slots.Add(ids);
            return ids;
        }
        void Vertex(Vector3 p,Vector3 n,float u,float v){
            points.Add(p);
            normals.Add(n);
            uvs.Add(new Vector2(u,v));
        }
        void Face(Material m,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            var normal=Vector3.Cross(b-a,c-a).normalized;
            int i=points.Count;var tris=Slot(m);
            Vertex(a,normal,0,0);
            Vertex(b,normal,0,1);
            Vertex(c,normal,1,1);
            Vertex(d,normal,1,0);
            tris.Add(i);tris.Add(i+1);tris.Add(i+2);
            tris.Add(i);tris.Add(i+2);tris.Add(i+3);
        }
        void Triangle(Material m,Vector3 a,Vector3 b,Vector3 c,Vector3 normal)
        {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),normal)<0)(b,c)=(c,b);
            var ids=Slot(m);
            int i=points.Count;
            Vertex(a,normal,.5f,.5f);Vertex(b,normal,0,0);Vertex(c,normal,1,1);
            ids.Add(i);ids.Add(i+1);ids.Add(i+2);
        }
        internal void Label(Material m,Vector3 center,Vector3 right,Vector3 up)
        {
            right*=.5f;up*=.5f;
            Face(m,center-right-up,center-right+up,center+right+up,center+right-up);
        }
        // A small 45-degree break catches the torch along exposed cabinet edges.
        internal void Block(Material m,Vector3 center,Vector3 size,float bevel=0)
        {
            Vector3 h=size*.5f;
            bevel=Min(bevel,Min(h.x,Min(h.y,h.z))*.92f);
            Vector3 r=h-Vector3.one*bevel;
            Label(m,center+X*h.x,Z*(2*r.z),Y*(2*r.y));
            Label(m,center-X*h.x,-Z*(2*r.z),Y*(2*r.y));
            Label(m,center+Y*h.y,X*(2*r.x),Z*(2*r.z));
            Label(m,center-Y*h.y,-X*(2*r.x),Z*(2*r.z));
            Label(m,center+Z*h.z,-X*(2*r.x),Y*(2*r.y));
            Label(m,center-Z*h.z,X*(2*r.x),Y*(2*r.y));
            if(bevel<=0)return;
            void Chamfer(Vector3 origin,Vector3 u,Vector3 v,Vector3 axis)
            {
                if(Vector3.Dot(Vector3.Cross(v-u,axis),u+v)<0)axis=-axis;
                Face(m,origin+u-axis,origin+v-axis,origin+v+axis,origin+u+axis);
            }
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                var pi=X*(i*bevel);var pj=Y*(j*bevel);var pk=Z*(j*bevel);
                Chamfer(center+X*(i*r.x)+Y*(j*r.y),pi,pj,Z*r.z);
                Chamfer(center+X*(i*r.x)+Z*(j*r.z),pi,pk,Y*r.y);
                Chamfer(center+Y*(i*r.y)+Z*(j*r.z),Y*(i*bevel),pk,X*r.x);
                for(int k=-1;k<=1;k+=2){
                    Vector3 corner=center+new Vector3(i*r.x,j*r.y,k*r.z);
                    Triangle(m,corner+pi,corner+pj,corner+Z*(k*bevel),new Vector3(i,j,k).normalized);
                }
            }
        }
        internal void Rod(Material m,Vector3 a,Vector3 b,float radius,int n=16,float top=-1)
        {
            if(top<0)top=radius;
            int start=points.Count;
            Vector3 delta=b-a,axis=delta.normalized;
            Vector3 right=Vector3.Cross(Abs(axis.y)>.9f?X:Y,axis).normalized,up=Vector3.Cross(axis,right);
            float tilt=(radius-top)/delta.magnitude;
            var ids=Slot(m);
            for(int i=0;i<=n;i++){
                float t=i/(float)n*2*PI;
                Vector3 radial=Cos(t)*right+Sin(t)*up;
                Vector3 normal=(radial+axis*tilt).normalized;
                Vertex(a+radial*radius,normal,i/(float)n,0);
                Vertex(b+radial*top,normal,i/(float)n,1);
                if(i==0)continue;
                int j=start+(i-1)*2;
                ids.Add(j);ids.Add(j+2);ids.Add(j+3);
                ids.Add(j);ids.Add(j+3);ids.Add(j+1);
            }
            for(int i=0;i<n;i++){
                int j=start+i*2;
                Triangle(m,a,points[j],points[j+2],-axis);
                Triangle(m,b,points[j+1],points[j+3],axis);
            }
        }
        internal void Loop(Material m,Vector3 center,float radius,float wire,int n=24)
        {
            Vector3 arm=Vector3.right*radius;
            for(int i=1;i<=n;i++){
                float t=i/(float)n*2*PI;
                Vector3 next=new Vector3(Cos(t),Sin(t),0)*radius;
                Rod(m,center+arm,center+next,wire,6);
                arm=next;
            }
        }
        internal Mesh Bake(Transform holder,string name)
        {
            var mesh=new Mesh{name=name,hideFlags=HideFlags.DontSave};
            if(points.Count>65000)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetUVs(0,uvs);
            mesh.subMeshCount=slots.Count;
            for(int i=0;i<slots.Count;i++)mesh.SetTriangles(slots[i],i,false);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            mesh.UploadMeshData(true);
            holder.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            holder.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
            return mesh;
        }
    }
}
