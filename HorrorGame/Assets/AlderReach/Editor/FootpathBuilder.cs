using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    // Narrow worn paths link each public seat to the back edge of the sidewalk.
    // The upper collision surface also trims grass under the tread.
    public sealed class FootpathBuilder
    {
        readonly System.Random dice=new System.Random(125191);
        readonly Material pebble=M("5a5148","rock",.699f),ochre=M("775844","gravel",.555f),slate=M("424742","rock",.723f);
        readonly Material trampled=BanksBuilder.Layered("Footpath • wet silt, standing water, grit, turf",
            M("5f4e3b","dirt",.723f),M("443e35","dirt",.971f),M("847563","gravel",.657f),M("464a2f","grass",.71f));
        float R(float l=0,float h=1)=>Lerp(l,h,(float)dice.NextDouble());
        static float Floor(float x,float z)
        {
            var hits=Physics.RaycastAll(V(x,12,z),Vector3.down,25,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            foreach(var hit in hits)
                if(hit.collider.name.StartsWith("Watershed ",StringComparison.Ordinal))return hit.point.y;
            throw new InvalidOperationException("Missing common soil at "+x+" "+z);
        }
        static float Segment(Vector2 p,float x,float z,float a,float b)
        {
            var start=new Vector2(x,z);
            var d=new Vector2(a-x,b-z);
            return (p-start-d*Clamp01(Vector2.Dot(p-start,d)/d.sqrMagnitude)).magnitude;
        }
        // Positive distance to the worn centre, in a local field facing the bench.
        static float Wear(Vector2 p,bool west)
        {
            if(!west)return Min(Segment(p,7.29f,-91.88f,8.77f,-91.27f)-.52f,
                Segment(p,8.72f,-91.81f,9.11f,-89.56f)-.616f);
            return Min(Min(Segment(p,7.3f,-55.34f,9.01f,-55.03f)-.443f,
                       Segment(p,8.77f,-55.05f,10.37f,-55.64f)-.49f),
                Min(Segment(p,10.51f,-55.77f,10.91f,-58.32f)-.579f,
                    Segment(p,10.42f,-55.62f,10.21f,-53.28f)-.542f));
        }
        static float N(float x,float z)=>PerlinNoise(x+91.41f,z+336.23f)*2-1;
        void Path(Transform root,bool west)
        {
            int side=west?-1:1;
            const float step=.072f;
            int across=west?68:39,along=west?103:65;
            var pts=new Vector3[(across+1)*(along+1)];
            var uv=new Vector2[pts.Length];var dye=new Color[pts.Length];var occupied=new bool[pts.Length];
            var tris=new List<int>();
            float origin=west?-59.76f:-93.14f;
            Group("Footpath • washed stones "+(west?"by the notices":"by south gate"));
            for(int i=0;i<=across;i++)for(int j=0;j<=along;j++)
            {
                float x=7.442f+i*step,z=origin+j*step;
                int k=i*(along+1)+j;
                float d=Wear(new Vector2(x,z),west);
                float noise=N(x*1.82f,z*1.76f)*.157f+N(z*4.71f,x*5.53f)*.112f+N(x*11.7f,z*10.17f)*.071f;
                float edge=SmoothStep(0,1,InverseLerp(-.21f,.27f,d+noise));
                float pool=SmoothStep(0,1,InverseLerp(-.16f,.48f,N(z*1.78f,x*1.22f)+noise*.7f));
                float track=SmoothStep(0,1,InverseLerp(.23f,.71f,N(z*5.31f,x*6.91f)+.39f*edge));
                float elevation=Floor(x*side,z)+Lerp(.023f-.007f*pool+.008f*noise,-.022f,edge);
                pts[k]=V(side*x,elevation,z);occupied[k]=edge<.98f;
                uv[k]=new Vector2(x*.61f,z*.61f);
                dye[k]=new Color(pool*(1-edge),track*(1-edge),edge*.91f,1);
                if(i>0&&j>0){
                    int h=k-(along+1);
                    if(occupied[k]||occupied[h]||occupied[k-1]||occupied[h-1]){
                        int a=west?h-1:h,b=west?h:h-1;
                        int c=west?k-1:k,f=west?k:k-1;
                        tris.Add(a);tris.Add(c);tris.Add(b);
                        tris.Add(b);tris.Add(c);tris.Add(f);
                    }
                }
                if(edge>.85f||pool>.75f||x<7.55f||R()>.047f+.069f*track+.059f*edge)continue;
                float radius=R(.012f,.042f);
                var pos=pts[k]+V(R(-.033f,.033f),.002f,R(-.03f,.03f));
                Ball(pos,V(radius*1.28f,radius*.58f,radius*.93f),R()<.3f?ochre:R()<.5f?pebble:slate,V(R(-22,22),R(0,360),R(-23,23)));
            }
            Flush(false);
            var mesh=new Mesh{name="Footfall • muddy gravel "+(west?"west":"east")};
            mesh.vertices=pts;mesh.uv=uv;mesh.colors=dye;
            mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            Save(mesh);
            var go=new GameObject(mesh.name);go.transform.SetParent(root,false);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial=trampled;
            go.AddComponent<MeshCollider>().sharedMesh=mesh;
            Builder.Status(mesh.name+" with "+tris.Count/3+" facets");
        }
        public static void Build(Transform root)
        {
            var path=new FootpathBuilder();path.Path(root,true);path.Path(root,false);
            var field=Object.FindAnyObjectByType<DownpourField>();
            var eaves=field.eaves.ToList();
            float y=Floor(-11.12f,-53.52f)+1.923f;
            foreach(float x in new[]{-10.599f,-11.641f})
                eaves.Add(new DownpourField.Eave{a=V(x,y,-54.515f),b=V(x,y,-52.525f),rate=16.7f});
            field.eaves=eaves.ToArray();EditorUtility.SetDirty(field);
        }
    }
}
