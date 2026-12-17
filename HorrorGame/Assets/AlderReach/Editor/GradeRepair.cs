using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static Alder.Builder;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    // After Landscape.Grade and StormRoutes, before planting and channel registration.
    // Use the actual triangulated ground. Analytic heights on the cut bank can be
    // several decimetres away from a walker contact between two grid samples.
    public sealed class GradeRepair
    {
        readonly System.Random rng=new System.Random(732614);
        readonly MeshCollider[] ground;
        int site,blocks;
        float R(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        static float S(float a,float b,float x)=>SmoothStep(0,1,InverseLerp(a,b,x));
        static float N(float x,float z)=>PerlinNoise(x+138.331f,z+815.77f)-.5f;
        GradeRepair()
        {
            ground=Object.FindObjectsByType<MeshCollider>()
                .Where(c=>c.name.StartsWith("Watershed ",StringComparison.Ordinal)&&
                    (c.bounds.SqrDistance(origins[6])<14400||c.bounds.SqrDistance(origins[8])<6400)).ToArray();
        }
        float Floor(float x,float z)
        {
            var p=World(site,V(x,0,z));
            var ray=new Ray(p+Vector3.up*100,Vector3.down);
            foreach(var c in ground)if(c.Raycast(ray,out var hit,150))return hit.point.y-p.y;
            throw new InvalidOperationException("Missing grade under "+site+" at "+p);
        }
        public static void Build(Transform root)
        {
            if(Application.isPlaying||!root||root.localToWorldMatrix!=Matrix4x4.identity)
                throw new InvalidOperationException("Repair requires the unscaled valley in Edit mode.");
            Kit.parent=root;
            Landscape.Prepare();
            Physics.SyncTransforms();
            var work=new GradeRepair();
            work.Mill();
            work.Intake();
            Physics.SyncTransforms();
            work.Audit();
        }

        static float MillEdge(float x,float z)
        {
            // A wider lobe for the receiving crib and a worn bend at the highway.
            float dx=Abs(x-3.22f)-22.7f,dz=Abs(z-26)-39.4f;
            float d=Sqrt(Max(0,dx)*Max(0,dx)+Max(0,dz)*Max(0,dz))+Min(0,Max(dx,dz))-3.59f;
            float wave=2.2f*N(x*.09f,z*.11f)+.73f*N(x*.49f,z*.43f)+.26f*N(x*1.6f,z*1.9f);
            return d+wave-1.09f*S(-19,-21.5f,x)*S(-14,-9,z)*S(68,65,z);
        }

        void Mill()
        {
            site=6;
            var old=GameObject.Find("Alder Valley").transform.Find("Mill apron");
            if(!old||!old.TryGetComponent<MeshCollider>(out var solid))
                throw new InvalidOperationException("Missing original mill surface.");
            var pool=M("50483f","gravel",.957f);
            pool.SetFloat("_NormalScale",.094f);pool.SetFloat("_SmoothnessRemapMin",.865f);
            var mat=BanksBuilder.Layered("Receiving yard • aggregate, puddled fines, duff and grass",
                M("756652","gravel",.652f),pool,M("5b4d3d","dirt",.637f),M("454c34","grass",.55f));
            const int width=200,length=312;
            const float step=.31f;
            int n=(width+1)*(length+1);
            var verts=new Vector3[n];var uv=new Vector2[n];var colors=new Color32[n];
            var tris=new List<int>(n*6);
            float largest=0;
            for(int j=0;j<=length;j++)for(int i=0;i<=width;i++){
                int k=j*(width+1)+i;
                float x=3+(i-width/2)*step,z=26+(j-length/2)*step;
                var p=World(site,V(x,0,z));
                float clearance=Landscape.MainX(p.z)-p.x-4.5f;
                float edge=MillEdge(x,z);
                float baseY=Floor(x,z);
                float taper=S(1.94f,-.61f,edge)*S(.56f,2.34f,clearance);
                if(x< -21&&z>=-11&&z<=66&&x>=-22.27f&&clearance>=1.95f)taper=1;
                // Keep timber, runoff details and the saw shed on the mill datum.
                // Every outer triangle rolls INTO the terrain. There is no slab,
                // exposed underside, box collider or vertical lip left behind.
                float rough=N(x*.79f,z*.83f);
                float y=Lerp(baseY-.102f,.0f,taper)+.068f*rough*taper*(1-taper);
                largest=Max(largest,y-baseY);
                verts[k]=old.InverseTransformPoint(p+Vector3.up*y);
                uv[k]=new Vector2(.347f*x+.079f*z+.083f*rough,.347f*z-.079f*x+.055f*rough);
                float t=Abs(Abs(x-2.42f-.36f*Sin(z*.14f))-.971f);
                float rut=S(.38f,.084f,t)*S(62,47,z);
                float wash=N(.185f*x,.233f*z)+.51f*rough+.42f*rut;
                float wet=S(.13f,.5f,wash)*.85f;
                float soil=S(-4.08f,.82f,edge+2.1f*rough);
                float grass=S(-.74f,1.87f,edge+1.86f*rough);
                colors[k]=new Color(wet*(1-soil)*(1-grass),soil*(1-grass),grass,1);
                if(i==0||j==0)continue;
                int a=k-width-2,b=k-1,c=k-width-1;
                tris.Add(a);tris.Add(b);tris.Add(k);tris.Add(a);tris.Add(k);tris.Add(c);
            }
            var mesh=new Mesh{name="Mill • rolled fill and split stone apron"};
            mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(tris,0);
            mesh.RecalculateNormals();mesh.RecalculateTangents();Save(mesh);
            old.GetComponent<MeshFilter>().sharedMesh=mesh;
            old.GetComponent<MeshRenderer>().sharedMaterial=mat;
            solid.sharedMesh=mesh;
            Status($"Mill • replaced slab with {tris.Count/3:N0} seated triangles, greatest compacted fill {largest:F3} m.");
        }

        // The river survey reads the eight sectors and five quads of each
        // individual stone from its actual wet cross-section. Retain this layout
        // while creating distinct cleavage planes instead of round spheres.
        void Talus(float x,float z,float radius,float rise,float depth,float angle,Material stone)
        {
            float bed=Floor(x,z);
            var centre=V(x,bed,z);
            var rot=Quaternion.Euler(0,angle,0);
            var ring=new Vector3[8,6];
            float rake=R(-.18f,.19f),slip=R(-.26f,.22f);
            var crown=centre+rot*V(slip*radius,rise*.81f,-.08f*depth);
            var sole=centre-Vector3.up*Max(.13f,rise*.43f);
            float phase=R(-.4f,.4f);
            for(int i=0;i<8;i++){
                float a=phase+i*PI*.25f+R(-.104f,.104f);
                float dx=Cos(a)*R(.79f,1.11f),dz=Sin(a)*R(.77f,1.12f);
                Vector3 Fold(float w,float h,float shift)=>centre+rot*V((dx*w+shift)*radius,h*rise,dz*w*depth);
                ring[i,0]=crown;
                ring[i,1]=Fold(R(.52f,.83f),R(.61f,.83f)+rake*dx,slip*.47f);
                ring[i,2]=Fold(R(.82f,1),R(.29f,.56f)+rake*dx,slip*.19f);
                ring[i,3]=Fold(1,R(-.17f,.13f),0);
                var toe=Fold(.78f,-.43f,0);
                toe.y=Min(toe.y,Floor(toe.x,toe.z)-.138f);
                ring[i,4]=toe;ring[i,5]=sole;
            }
            for(int i=0;i<8;i++)for(int j=0;j<5;j++){
                int next=(i+1)%8;
                Quad(ring[i,j],ring[next,j],ring[next,j+1],ring[i,j+1],stone);
            }
            blocks++;
        }

        void Intake()
        {
            site=8;
            var current=Object.FindAnyObjectByType<AlderCurrent>();
            int i=Array.FindIndex(current.channels,c=>c.target&&c.target.name.Contains("Pump cut"));
            if(i<0)throw new InvalidOperationException("No intake datum.");
            var ch=current.channels[i];var old=ch.target;
            var materials=new[]{M("434b50","rock",.72f),M("5b5b51","rock",.612f),
                M("525142","rock",.66f),M("454937","rock",.713f)};
            foreach(var mat in materials){
                mat.SetFloat("_UVBase",5);
                mat.SetFloat("_TexWorldScale",.517f);
                HDMaterial.ValidateMaterial(mat);
                EditorUtility.SetDirty(mat);
            }
            Push(origins[8],V(0,headings[8],0));
            GameObject replacement;
            try{
                Group("Pump cut • bedded basalt");
                // The moving-water bake replaces just this water slot after it
                // has read the cross-sections. Never give the lid a collider.
                Box(V(-7,-1.22f,0),V(23,.15f,44),old.sharedMaterials[ch.slot]);
                for(int k=0;k<175;k++){
                    bool back=k>=113;
                    float x=back?R(-19.42f,4.72f):R(-18.22f,-14.92f)+.63f*Sin(.44f*k);
                    float z=back?R(12.97f,16.9f):R(-19.12f,13.63f);
                    float r=R(.29f,1.27f);
                    if(k%9==0)r*=1.34f;
                    float a=(back?0:90)+R(-22,22);
                    Talus(x,z,r*R(1.04f,1.51f),r*R(.58f,1.43f),r*R(.62f,.98f),a,materials[rng.Next(4)]);
                }
                foreach(var pair in new[]{(-12.86f,-9.92f),(-10.43f,-4.61f),(-13.08f,1.13f),(-11.36f,6.41f),(-14.15f,9.15f)}){
                    float x=pair.Item1,z=pair.Item2;
                    Talus(x,z,R(1.26f,1.64f),R(1.99f,2.62f),R(.92f,1.31f),R(42,105),materials[rng.Next(3)]);
                    Talus(x-.84f,z-.7f,.96f,1.85f,.842f,R(40,110),materials[rng.Next(3)]);
                }
                replacement=Flush(false);
                Group("09 / Tailrace • cut rock and interlocking beds");
                for(int k=0;k<103;k++){
                    float z=R(-19.31f,20.11f),x=R(-28.21f,-19.7f);
                    float r=R(.92f,2.78f);
                    Talus(x,z,r*R(1.08f,1.85f),r*R(.66f,1.53f),r*.74f,R(62,119),materials[rng.Next(4)]);
                }
                Flush();
                Group("09 / Intake • submerged concrete footing");
                Box(V(-3.241f,-1.522f,8.108f),V(11.56f,2.64f,6.114f),M("52534a","concrete",.677f));
                Flush();
            }finally{Pop();}
            var contact=Object.Instantiate(replacement.GetComponent<MeshFilter>().sharedMesh);
            contact.name="Pump • stone contacts";
            contact.SetTriangles(Array.Empty<int>(),0);
            Save(contact);
            replacement.AddComponent<MeshCollider>().sharedMesh=contact;
            old.gameObject.SetActive(false);
            ch.target=replacement.GetComponent<MeshRenderer>();ch.slot=0;
            current.channels[i]=ch;
            EditorUtility.SetDirty(current);
            Status("Intake • "+blocks+" individually seated blocks and an enclosed channel bed.");
        }

        void Audit()
        {
            site=6;
            var mill=GameObject.Find("Alder Valley").transform.Find("Mill apron").GetComponent<MeshCollider>();
            int tests=0;float worst=0;
            for(float z=-18.32f;z<=70.38f;z+=.29f)for(float x=-24.41f;x<=30.47f;x+=.32f){
                if(Abs(MillEdge(x,z))>2.76f)continue;
                var p=World(6,V(x,0,z));
                var ray=new Ray(p+Vector3.up*3,Vector3.down);
                if(!mill.Raycast(ray,out var hit,8))throw new InvalidOperationException("Apron hole at "+p);
                worst=Max(worst,hit.point.y-p.y-Floor(x,z));tests++;
            }
            if(worst>.42f)throw new InvalidOperationException("Exposed mill fill "+worst);
            Status($"Mill • {tests:N0} perimeter checks, max wearing depth {worst:F3} m.");
            foreach(var route in Landscape.Ways.Where(w=>w.RemoveOld)){
                float slope=0,maxY=float.MinValue;
                for(int i=1;i<route.points.Count;i++){
                    var delta=route.points[i]-route.points[i-1];
                    slope=Max(slope,Abs(delta.y)/Max(.0001f,Sqrt(delta.x*delta.x+delta.z*delta.z)));
                    maxY=Max(maxY,route.points[i].y);
                }
                if(slope>.292f)throw new InvalidOperationException("Bad grade on "+route.name+" "+slope);
                Status($"{route.name} • maximum centreline grade {slope:P1}, crest {maxY:F2} m.");
            }
        }
    }
}

