using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class NightPresence
    {
        const int ChipCount=36,Teeth=60;
        Sash flying;

        // Triangles are double sided with a narrow bright facet along the break.
        // Keep one draw per material rather than spawning physics bodies.
        static void Facet(Vector3[] verts,int i,Vector3 a,Vector3 b,Vector3 c){
            int n=i*6;
            verts[n]=a;verts[n+1]=b;verts[n+2]=c;
            verts[n+3]=b;verts[n+4]=c;
            verts[n+5]=Vector3.Lerp(b,a,.069f)+new Vector3(0,.001f,-.002f);
        }
        static float Rand(int i)=>Repeat(Sin(i*34.197f+2.08f)*5893.18f,1);
        void MakeShards(Sash s,Material pane,Material light){
            if(!pane&&!light)return;
            var g=s.fragments=new GameObject("Window / splintered glazing");
            g.transform.SetParent(s.home.root,false);
            g.transform.localPosition=new Vector3(s.x,0,s.z-.031f);
            var mesh=s.shards=new Mesh{name="Shards / hammered edge"};
            mesh.MarkDynamic();
            var verts=s.vertices=new Vector3[(ChipCount+Teeth)*6];
            var uv=new Vector2[verts.Length];
            var faces=new int[verts.Length];
            var rims=new int[verts.Length];
            for(int i=0;i<faces.Length;i++){
                int n=i/6*6,t=i%6;
                faces[i]=n+(t<3?t:5-t);
                rims[i]=faces[i]+3;
                uv[i]=new Vector2(Rand(n)*.4f+(t%3==0?.25f:0),Rand(n+2)*.4f+(t%3==1?.24f:0));
            }
            float width=s.half-.084f;
            for(int i=0;i<Teeth;i++){
                int edge=i/15;
                float u=(i%15)/15f,v=u+1/15f;
                bool horizontal=edge<2;
                float dir=edge%2==0?1:-1;
                Vector3 Point(float along,float into,float depth)=>horizontal?
                    new Vector3(Lerp(-width,width,along),(edge==0?1.066f:2.45f)+dir*into,depth):
                    new Vector3(dir*(-width+into),Lerp(1.067f,2.45f,along),depth);
                float tip=.027f+Pow(Rand(i+87),2.3f)*.158f;
                Facet(verts,i+ChipCount,Point(u,0,0),Point(v,0,0),
                    Point(Lerp(u,v,Rand(i+279)),tip,(Rand(i+45)-.5f)*.024f));
            }
            mesh.vertices=verts;mesh.uv=uv;
            mesh.subMeshCount=2;
            mesh.SetTriangles(faces,0);mesh.SetTriangles(rims,1);
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=g.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=new[]{pane?pane:light,light?light:pane};
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            float elapsed=clock-pose.sounded;
            bool live=pose.sound==Echo.Window&&elapsed>=-.2f&&elapsed<1.58f&&
                (pose.soundAt-s.At(1.69f,0)).sqrMagnitude<.01f;
            if(live){
                if(flying!=null)AnimateShards(flying,1.58f);
                flying=s;s.impact=pose.sounded;
            }
            AnimateShards(s,live?Max(0,elapsed):1.58f);
        }
        static void AnimateShards(Sash s,float age){
            if(!s.shards)return;
            for(int i=0;i<ChipCount;i++){
                float initial=1.24f+Rand(i+54)*1.07f;
                float vy=-.7f+Rand(i+90)*3.7f;
                float floor=.402f+Rand(i+226)*.011f;
                float impact=(vy+Sqrt(vy*vy+19.62f*(initial-floor)))/9.81f;
                float t=Min(age,impact);
                float posY=initial+vy*t-4.905f*t*t;
                float bounce=Clamp(age-impact,0,.18f);
                posY+=bounce*(.883f-4.905f*bounce);
                float time=t+bounce*.33f;
                var p=new Vector3((Rand(300+i)-.5f)*.86f+(Rand(56+i)-.5f)*1.42f*time,
                    posY,.013f+time*(1.2f+Rand(i+25)*2.28f));
                Quaternion q=age<impact?
                    Quaternion.Euler(i*162+t*794,i*71+t*419,-i*128+t*860):
                    Quaternion.Euler(90,i*247,0);
                float size=.014f+.069f*Pow(Rand(i+95),2);
                Facet(s.vertices,i,p-q*Vector3.right*(.33f*size),p+q*Vector3.up*size,p+q*Vector3.right*(size*.52f));
            }
            s.shards.vertices=s.vertices;s.shards.RecalculateNormals();s.shards.RecalculateBounds();
        }
    }
}
