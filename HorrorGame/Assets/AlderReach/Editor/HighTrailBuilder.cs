using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    // Slope sections are in site-local metres. The collision surface and the
    // visible ground share the very same triangles beyond the original verge.
    public sealed partial class HighTrailBuilder
    {
        readonly Transform root;
        readonly System.Random weather = new System.Random(183471);
        readonly Material granite=M("625e54","rock",.687f), slate=M("414449","rock",.743f),
            moss=M("474b32","grass",.635f), grit=M("5d594e","gravel",.759f),
            clast=M("777369","rock",.722f), earth=M("43372c","dirt",.634f);
        readonly MeshFilter[] fern;
        readonly WoodInventory wood;
        readonly RaycastHit[] hits=new RaycastHit[48];
        int site,stones,shoots,conifers,accepted;
        float maxDrop;
        float R(float a,float b)=>Lerp(a,b,(float)weather.NextDouble());
        static Vector3 Y(float v)=>V(0,v,0);
        static float N(float x,float y)=>PerlinNoise(x+181.6f,y+78.9f)-.5f;
        Vector3 W(Vector3 p)=>Builder.World(site,p);
        HighTrailBuilder(Transform parent)
        {
            root=parent;
            var stand=Object.FindAnyObjectByType<WoodStand>();
            wood=stand?stand.inventory:null;
            fern=Object.FindObjectsByType<MeshFilter>()
                .Where(x=>x.name.StartsWith("Sword fern, sedge and salal •",StringComparison.Ordinal)&&x.sharedMesh)
                .GroupBy(m=>m.name).OrderBy(g=>g.Key).Select(g=>g.First()).ToArray();
        }

        float Floor(float x,float z)
        {
            var w=W(V(x,0,z));
            int count=Physics.RaycastNonAlloc(w+Y(68),Vector3.down,hits,296,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++)
                if(hits[i].collider.name.StartsWith("Watershed ",StringComparison.Ordinal))
                    return hits[i].point.y-w.y;
            return Landscape.Ground(w.x,w.z)-w.y;
        }

        // Keep some fracture edges but blend split vertex normals as they
        // meet across a rounded face. Project grain in world units across
        // the individual UV islands on both the wet rock and its cap.
        static void FinishRock()
        {
            var go=Flush();
            if(!go)return;
            var mesh=go.GetComponent<MeshFilter>().sharedMesh;
            var points=mesh.vertices;
            var normals=mesh.normals;
            var sum=new Dictionary<Vector3,Vector3>();
            for(int i=0;i<points.Length;i++){
                sum.TryGetValue(points[i],out var n);
                sum[points[i]]=n+normals[i];
            }
            for(int i=0;i<points.Length;i++)
            {
                var mean=sum[points[i]].normalized;
                if(Vector3.Dot(normals[i],mean)>.065f)
                    normals[i]=Vector3.Lerp(normals[i],mean,.762f).normalized;
            }
            mesh.normals=normals;
            mesh.RecalculateTangents();
            UnityEditor.EditorUtility.SetDirty(mesh);
        }

        // Weathered rock, broken at two different bedding angles. Every cap
        // shares its perimeter with the low, embedded back and the exposed face.
        void Stone(Vector3 p,float x,float h,float z,float twist,int n=9)
        {
            stones++;
            var q=Quaternion.Euler(R(-9,9),twist,R(-13,13));
            var low=new Vector3[n];var mid=new Vector3[n];var top=new Vector3[n];
            Vector3 Map(float a,float b,float y,float inset)=>p+q*V(a*x*inset,h*y,b*z*inset);
            float tilt=R(-.28f,.27f),offset=R(0,6),side=R(-.17f,.17f);
            var baseRock=weather.Next(5)==0?clast:weather.Next(2)==0?slate:granite;
            var face=weather.Next(4)==0?moss:baseRock;
            for(int k=0;k<n;k++)
            {
                float a=2*PI*k/n+offset+R(-.124f,.124f);
                float r=R(.83f,1.09f),u=Cos(a)*r,w=Sin(a)*r;
                low[k]=Map(u,w,-1.16f,.84f);
                mid[k]=Map(u,w,R(-.18f,.24f)+u*tilt,1);
                top[k]=Map(u+.12f,w+side,R(.49f,.82f)+u*tilt,R(.59f,.88f));
            }
            var summit=Map(.07f,side,R(.8f,1.02f),1);
            for(int k=0;k<n;k++)
            {
                int j=(k+1)%n;
                Quad(low[k],mid[k],mid[j],low[j],baseRock);
                Quad(mid[k],top[k],top[j],mid[j],baseRock);
                Tri(top[k],summit,top[j],face);
                Tri(low[k],low[j],p-q*Y(h*1.4f),baseRock);
            }
        }

        // Sweep a closed bevel around the original fill instead of hiding the
        // gap with a vertical wall. The final row is buried in the exact hillside.
        void Apron()
        {
            Group("08 / North Spur • exposed road cut and rock toe");
            var ring=new List<Vector3>();
            var corners=new[]{V(-2.7f,0,-9.5f),V(-2.7f,0,23.5f),V(14.7f,0,23.5f),V(14.7f,0,-9.5f)};
            for(int s=0;s<4;s++)
            {
                Vector3 a=corners[s],b=corners[(s+1)%4];
                int count=CeilToInt((b-a).magnitude/.365f);
                for(int k=0;k<count;k++)ring.Add(Vector3.Lerp(a,b,k/(float)count));
            }

            const int steps=12;
            var points=new Vector3[ring.Count,steps+1];
            for(int i=0;i<ring.Count;i++)
            {
                var p=ring[i];
                var dir=V((p.x-6)/8.7f,0,(p.z-7)/16.5f);
                float cut=Clamp01(-Floor(p.x,p.z)*.93f-.17f);
                float reach=1.16f+cut*(2.27f+1.32f*N(.31f*p.x,.27f*p.z));
                for(int j=0;j<=steps;j++)
                {
                    float f=j/(float)steps;
                    Vector3 b=p+dir*(f*reach-.114f);
                    float baseY=Floor(b.x,b.z);
                    maxDrop=Max(maxDrop,-baseY);
                    float seam=.48f*N(.69f*b.x,.69f*b.z)+.21f*N(2.6f*b.x,2.6f*b.z);
                    b.y=Lerp(-.022f,baseY-.195f,f)+seam*Sin(PI*f)*(.16f+.67f*cut);
                    points[i,j]=b;
                }
            }
            for(int i=0;i<ring.Count;i++)
            {
                int next=(i+1)%ring.Count;
                for(int j=0;j<steps;j++)
                {
                    var a=points[i,j];var b=points[next,j];var c=points[next,j+1];var d=points[i,j+1];
                    var m=j<3?grit:Abs(a.y)<.31f?earth:N(.74f*a.x,.54f*a.z)>.21f?moss:granite;
                    if(Vector3.Cross(b-a,d-a).y<0)Quad(a,d,c,b,m);else Quad(a,b,c,d,m);
                }
            }
            FinishRock();
            Group("08 / North Spur • slate bedding, toe stone and loose blocks");
            for(int i=0;i<ring.Count;i++){
                var p=ring[i];
                if(p.z< -9.4f||p.x>14.68f&&p.z<20)continue;
                if(i%3==0&&p.z<20)continue;
                var b=points[i,weather.Next(3,10)];
                float size=R(.27f,.92f);
                Stone(b-Y(.18f),R(.72f,1.51f)*size,size*.91f,R(.96f,1.47f)*size,R(-23,41));
            }
            FinishRock();
            // These plants are set down through the top of the fill and
            // scattered along its toe. Keep the road itself completely clear.
            for(int i=0;i<ring.Count;i+=2)
            {
                var p=ring[i];if(p.z< -9.4f||p.x>14.68f&&p.z<18||R(0,1)<.29f)continue;
                var b=points[i,weather.Next(3,10)];
                Shoot(b,R(.23f,.66f));
            }
        }

        void Shoot(Vector3 p,float scale)
        {
            if(fern.Length==0)return;
            var src=fern[weather.Next(fern.Length)];
            var obj=new GameObject("Ledge • salal and fern").transform;
            obj.SetParent(root,false);
            obj.SetPositionAndRotation(W(p-Y(.075f*scale)),Quaternion.Euler(0,R(0,360),0));
            obj.localScale=Vector3.one*scale;
            obj.gameObject.AddComponent<MeshFilter>().sharedMesh=src.sharedMesh;
            var r=obj.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterials=src.GetComponent<MeshRenderer>().sharedMaterials;
            r.shadowCastingMode=ShadowCastingMode.Off;shoots++;
        }

        void Run()
        {
            foreach(var material in new[]{granite,slate,clast})
            {
                material.SetFloat("_UVBase",5);
                material.SetFloat("_TexWorldScale",.517f);
                UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(material);
                UnityEditor.EditorUtility.SetDirty(material);
            }
            Landscape.Prepare();
            Physics.SyncTransforms();
            foreach(int id in new[]{7,5})
            {
                site=id;
                Push(Builder.origins[site],V(0,Builder.headings[site],0));
                try
                {
                    if(id==7){Apron();Markers();RelayLitter();}
                    else{Bluff();Rail();}
                    LowerSlope();
                }
                finally{Pop();}
            }
            Builder.Status("High trails • "+stones+" bedded stones, "+conifers+" rooted conifers, "+shoots+
              " fern clumps, "+accepted+" pieces of windfall, maximum terrain offset "+maxDrop.ToString("F2")+" m.");
        }
        public static void Build(Transform parent)
        {
            if(Application.isPlaying||parent.localToWorldMatrix!=Matrix4x4.identity)
                throw new InvalidOperationException("Use the unscaled valley datum for the high sites.");
            Kit.parent=parent;
            new HighTrailBuilder(parent).Run();
        }
    }
}