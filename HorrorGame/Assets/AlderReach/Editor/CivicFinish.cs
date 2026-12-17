using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    // Optional finish layer for the equipped valley. Local +Y is up and -Z faces the room.
    // Never alter authored meshes, colliders, interaction indices or the shared materials.
    public sealed partial class CivicFinish
    {
        const float Circle=PI*2;
        readonly System.Random rng=new System.Random(367083);
        readonly Material ink=M("242321","plain",.37f), rubber=M("232624","rubber",.39f),
            leather=M("513328","paint",.47f), paper=M("d7ceb6","plain",.261f),
            older=M("b7aa8e","plain",.255f), ochre=M("ce8e32","plain",.295f),
            cream=M("dfd6bf","plain",.54f), carbon=M("363c39","metal",.491f,.48f),
            chrome=M("a7aca4","metal",.639f,.713f), brass=M("ba9055","metal",.507f,.637f),
            copper=M("906044","metal",.536f,.581f), enamel=M("3c5e57","metal",.575f,.32f),
            rust=M("8c4a33","paint",.218f), faded=M("627b82","plain",.353f),
            red=M("882f23","plain",.387f);
        Material pine,oak,mahogany,ply,burlap,velvet,indigo,tweed,steel,porcelain,patina,concrete,plaster;
        Material firLight,firBase,firDeep,edgegrain,soft,contact,stain,streak,edge,shoe,skid;
        int vertices,triangles,batches,slots;
        float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
        static void B(float x,float y,float z,float w,float h,float d,Material mat,float yaw=0)
            =>Box(V(x,y,z),V(w,h,d),mat,V(0,yaw,0));
        // Orient the grain along the run of a standing timber.
        static void Upright(float x,float y,float z,float w,float h,float d,Material mat)
            =>Box(V(x,y,z),V(h,w,d),mat,V(0,0,90));
        static void Y(float x,float y,float z,float length,float radius,Material mat,int n=12)
            =>Rod(V(x,y,z),V(x,y+length,z),radius,mat,n);
        static void Z(float x,float y,float z,float length,float radius,Material mat,int n=12)
            =>Rod(V(x,y,z),V(x,y,z-length),radius,mat,n);
        static void X(float x,float y,float z,float length,float radius,Material mat,int n=12)
            =>Rod(V(x,y,z),V(x+length,y,z),radius,mat,n);

        public static void Build(Transform root)
        {
            if(!root||Application.isPlaying)throw new InvalidOperationException("Use an edit-mode copy of the furnished valley.");
            foreach(Transform child in root)if(child.name=="Interiors / public buildings")return;
            var prev=Kit.parent;
            var mx=Kit.local;
            try{
                var frame=new GameObject("Interiors / public buildings").transform;
                frame.SetParent(root,false);frame.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                var pass=new CivicFinish();
                pass.Surfaces();
                pass.Refinish(root.gameObject.scene);
                pass.Space(frame,3,"Hall",pass.Hall);
                pass.Space(frame,5,"Lookout",pass.Lookout);
                pass.Space(frame,6,"Mill",pass.Mill);
                pass.Space(frame,7,"North Spur",pass.Relay);
                pass.Space(frame,8,"Intake",pass.Pump);
                pass.Space(frame,9,"Ranger office",pass.Ranger);
                pass.Space(frame,-1,"Alder Market",pass.Market);
                Builder.Status($"Public rooms • 7 interiors, {pass.slots} surface assignments, {pass.batches} detail groups, {pass.vertices:N0} vertices, {pass.triangles:N0} triangles.");
            }finally{Kit.parent=prev;Kit.local=mx;}
        }

        void Space(Transform root,int site,string label,Action draw)
        {
            var t=new GameObject(label+" / fitted details").transform;t.SetParent(root,false);
            if(site>=0)t.SetPositionAndRotation(Builder.origins[site],Quaternion.Euler(0,Builder.headings[site],0));
            Kit.parent=t;Kit.local=Matrix4x4.identity;
            Group(label+" / interior finishes");
            draw();Finish();
            if(Kit.local!=Matrix4x4.identity)throw new InvalidOperationException("Unbalanced local coordinates at "+label);
        }
        void Change(string name,float level=.113f){Finish(level);Group(name);}
        void Finish(float level=.113f)
        {
            var go=Flush(false);
            if(!go)return;
            var mesh=go.GetComponent<MeshFilter>().sharedMesh;
            batches++;vertices+=mesh.vertexCount;
            for(int i=0;i<mesh.subMeshCount;i++)triangles+=(int)mesh.GetIndexCount(i)/3;
            var lod=go.AddComponent<LODGroup>();
            // Keep small hero details on a desk or bench for at least the first eight metres.
            var rd=go.GetComponent<MeshRenderer>();
            float size=Max(mesh.bounds.size.x,Max(mesh.bounds.size.y,mesh.bounds.size.z));
            lod.SetLODs(new[]{new LOD(Min(level,size*.071f),new Renderer[]{rd})});
            lod.RecalculateBounds();
        }

        // Single UV sheet with a soft edge. Contact overlays stop at the footprint of the supporting surface.
        static void Mark(float x,float y,float z,float w,float d,Material mat,float yaw=0)
        {
            Push(V(x,y,z),V(0,yaw,0));float u=w*.5f,v=d*.5f;
            Panel(V(-u,0,v),V(u,0,v),V(u,0,-v),V(-u,0,-v),mat,0,0,1,1);Pop();
        }
        static void Face(float x,float y,float z,float w,float h,Material mat,float roll=0)
        {
            Push(V(x,y,z),V(0,0,roll));float u=w*.5f,v=h*.5f;
            Panel(V(-u,-v,0),V(u,-v,0),V(u,v,0),V(-u,v,0),mat,0,0,1,1);Pop();
        }
        static void Arc(Vector3 origin,float radius,float wire,Material mat,float a=0,float b=360,int n=24)
        {
            Vector3 Pt(float v)=>origin+V(radius*Cos(v*Deg2Rad),radius*Sin(v*Deg2Rad),0);
            var p=Pt(a);
            for(int i=1;i<=n;i++){var q=Pt(Lerp(a,b,(float)i/n)); Rod(p,q,wire,mat,7);p=q;}
        }
        static void Curve(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float radius,Material mat,int steps=18)
        {
            var p=a;
            for(int i=1;i<=steps;i++){
                float t=(float)i/steps,s=1-t;
                var q=a*(s*s*s)+b*(3*s*s*t)+c*(3*s*t*t)+d*(t*t*t);
                Rod(p,q,radius,mat,7);p=q;
            }
        }
        void Rivet(float x,float y,float z,float radius=.007f)
        {
            Z(x,y,z,radius*.53f,radius,chrome,8);
            Box(V(x,y,z-radius*.56f),V(radius*1.32f,radius*.22f,radius*.1f),ink,V(0,0,51*Sin(183*x+157*y)));
        }
        void Clipped(float x,float y,float z,float width,float height,string label,float angle,Material baseSheet)
        {
            Push(V(x,y,z),V(0,0,angle));
            B(0,0,0,width,height,.003f,baseSheet);
            float l=width*.431f;
            B(0,height*.287f,-.0024f,2*l,.003f,.001f,ink);
            if(label.Length>0)Text(label,V(0,height*.354f,-.003f),Min(height*.075f,width*1.064f/label.Length),ink);
            for(int j=0;j<15;j++){
                float len=l*R(.73f,1.96f);
                if(j%6==5)continue;
                B(-l+len*.5f,height*(.229f-.044f*j),-.0023f,len,.002f,.001f,ink);
            }
            Z(0,height*.451f,.011f,.019f,.0058f,red,9);
            Pop();
        }
        void Ream(float x,float y,float z,float yaw,float w,float d,int n,string title)
        {
            Push(V(x,y,z),V(0,yaw,0));
            Mark(0,.0006f,0,w*1.45f,d*1.45f,contact);
            for(int i=0;i<n;i++)
                B(R(-.007f,.007f),.003f+.005f*i,.004f*Sin(i*1.2f),w,.005f,d,i%4==1?older:paper,R(-3,3));
            Push(V(0,n*.005f+.002f,0),V(90,0,0));
            Clipped(0,.003f,0,w*.98f,d*.97f,title,3,paper);
            Pop();Pop();
        }
        void ShortShelf(float x,float y,float z,float w,float d)
        {
            B(x,y-.022f,z-d*.5f,w,.044f,d,oak);
            for(int s=-1;s<=1;s+=2){
                float a=x+s*(w*.5f-.081f);
                B(a,y-.143f,z-.011f,.047f,.276f,.027f,carbon);
                B(a,y-.056f,z-d*.48f,.048f,.026f,d*.94f,carbon);
                Beam(V(a,y-.252f,z-.012f),V(a,y-.064f,z-d*.879f),.022f,.032f,steel);
                Rivet(a,y-.262f,z-.025f);
            }
        }
    }
}
