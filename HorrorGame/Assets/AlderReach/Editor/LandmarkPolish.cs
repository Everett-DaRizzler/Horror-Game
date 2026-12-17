using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    // A final editor pass after indoor and outdoor detail have both been installed.
    // All revised meshes are new bank entries. No source or shared model is modified.
    public static class LandmarkPolish
    {
        static Matrix4x4 Site(int id)=>Matrix4x4.TRS(Builder.origins[id],Quaternion.Euler(0,Builder.headings[id],0),Vector3.one);

        static void Assign(MeshFilter filter,Mesh copy)
        {
            copy.name=filter.sharedMesh.name+" • interior fit";
            copy.RecalculateBounds();
            Save(copy);
            // Changes here affect appearance only. The original solid geometry stays in place.
            filter.sharedMesh=copy;
            EditorUtility.SetDirty(filter);
        }
        static int ClearPlants(MeshFilter f,Matrix4x4 toSite,int site)
        {
            var source=f.sharedMesh;
            var slots=f.GetComponent<MeshRenderer>().sharedMaterials;
            var mixed=!f.name.StartsWith("Verge and bank grass",StringComparison.Ordinal);
            Vector3[] vertices=null;
            Matrix4x4 mx=toSite*f.transform.localToWorldMatrix;
            bool Inside(int n)
            {
                var a=mx.MultiplyPoint3x4(vertices[n]);
                if(a.y<-.62f||a.y>1.67f)return false;
                return site==5
                    ?a.x> -6.08f && a.x< -1.18f && a.z> -3.569f && a.z<2.173f
                    :a.x> -2.265f && a.x<2.578f && a.z> -4.63f && a.z<.034f;
            }
            int count=0;
            Mesh clone=null;
            for(int j=0;j<slots.Length;j++)
            {
                if(mixed){
                    string key=slots[j].name;
                    if(!key.StartsWith("fern ")&&!key.StartsWith("leaf ")&&!key.StartsWith("grass ")&&!key.StartsWith("twig "))continue;
                }
                if(vertices==null)vertices=source.vertices;
                int[] faces=source.GetTriangles(j);
                var keep=new List<int>(faces.Length);
                for(int i=0;i<faces.Length;i+=3)
                {
                    if(Inside(faces[i])||Inside(faces[i+1])||Inside(faces[i+2])){count++;continue;}
                    keep.Add(faces[i]);keep.Add(faces[i+1]);keep.Add(faces[i+2]);
                }
                if(keep.Count==faces.Length)continue;
                if(!clone)clone=Object.Instantiate(source);
                clone.SetTriangles(keep,j,false);
            }
            if(clone)Assign(f,clone);
            return count;
        }

        static int MovePlate(MeshFilter f)
        {
            // Leave the upright conduits and cabinet in their old locations. Move only
            // the enamel sign and its letters onto the unobstructed panel to their right.
            var mesh=f.sharedMesh;var v=mesh.vertices;
            var localToRelay=Site(7).inverse*f.transform.localToWorldMatrix;
            var shift=localToRelay.inverse.MultiplyVector(V(1.253f,-.071f,0));
            int moved=0;
            for(int i=0;i<v.Length;i++)
            {
                var p=localToRelay.MultiplyPoint3x4(v[i]);
                if(Abs(p.x-7.467f)>.533f||Abs(p.y-2.415f)>.099f||p.z<5.951f||p.z>5.992f)continue;
                v[i]+=shift;moved++;
            }
            if(moved>0){
                var copy=Object.Instantiate(mesh);
                copy.vertices=v;Assign(f,copy);
            }
            return moved;
        }

        static int PumpNormals(MeshFilter f)
        {
            // Keep rim edges and caps sharp, while letting the broad pipe skins
            // shade continuously across the duplicated vertices of their UV seams.
            var mesh=f.sharedMesh;
            var v=mesh.vertices;var normals=mesh.normals;
            var mx=Site(8).inverse*f.transform.localToWorldMatrix;
            var buckets=new Dictionary<Vector3Int,List<int>>();
            for(int i=0;i<v.Length;i++)
            {
                var p=mx.MultiplyPoint3x4(v[i]);
                if(p.y<.499f||p.y>4.45f||p.z<2.11f||p.z>10.14f||Min(Abs(p.x+6.42f),Abs(p.x+3.804f))>.739f)continue;
                var key=Vector3Int.RoundToInt(p*2000);
                if(!buckets.TryGetValue(key,out var set))buckets[key]=set=new List<int>(4);
                set.Add(i);
            }
            int blended=0;
            var result=(Vector3[])normals.Clone();
            foreach(var set in buckets.Values)
            foreach(int i in set)
            {
                Vector3 a=Vector3.zero;
                foreach(int k in set)
                    if(Vector3.Dot(normals[i],normals[k])>.925f)a+=normals[k];
                if(a.sqrMagnitude<.01f||Vector3.Dot(a.normalized,normals[i])>.99999f)continue;
                result[i]=a.normalized;blended++;
            }
            if(blended>0){
                var clone=Object.Instantiate(mesh);
                clone.normals=result;clone.RecalculateTangents();Assign(f,clone);
            }
            return blended;
        }

        static void Lighting()
        {
            foreach(var l in Object.FindObjectsByType<Light>())
            {
                if(l.type!=LightType.Point)continue;
                bool Near(int index,Vector3 p)=>(l.transform.position-Builder.World(index,p)).sqrMagnitude<.001f;
                if(Near(8,V(.416f,.212f,4.739f)))l.enabled=false; // formerly cast by the ajar leaf
                else if(Near(7,V(6.714f,2.778f,9.69f)))l.intensity=1890;
                else if(Near(7,V(5.65f,2.37f,5.212f)))l.intensity=895;
                else if(Near(6,V(13.94f,2.468f,12.022f)))l.intensity=1390;
                else continue;
                if(l.TryGetComponent<HDAdditionalLightData>(out var hd)){hd.affectSpecular=false;EditorUtility.SetDirty(hd);}
                EditorUtility.SetDirty(l);
            }
        }

        static void Fittings()
        {
            Group("District • recessed switch boxes");
            var metal=M("525046","metal",.38f,.44f);
            var names=new HashSet<string>{"Stage lights","Office light","Lookout pendant","Tally office light","Relay room light","Pump gallery light"};
            foreach(var a in Object.FindObjectsByType<AccessPoint>())
            {
                if(a.kind!=AccessPoint.Kind.Lamp||!names.Contains(a.label))continue;
                float depth=a.label=="Office light"?.078f:.024f;
                Push(a.transform.position,a.transform.eulerAngles);
                Box(V(0,0,depth*.5f),V(.085f,.134f,depth+.002f),metal);
                Pop();
            }
            Flush(false);
            Group("Mill • tally board, posted shifts and metal corner returns");
            Push(Builder.origins[6],V(0,Builder.headings[6],0));
            Push(V(13.94f,.138f,9.335f));
            Material tar=M("303631","paint",.22f), frame=M("58402b","wood",.41f),
                     cork=M("8f6744","wood",.28f),ivory=M("ded2af","plain",.34f),
                     dusk=M("b9b49e","plain",.37f),ink=M("373833","plain",.32f),
                     gold=M("ddb572","plain",.41f),ox=M("822f25","plain",.42f);
            for(int s=-1;s<=1;s+=2)
            {
                float x=2.312f*s;
                Box(V(x,1.312f,-.098f),V(.173f,2.622f,.084f),metal);
                for(int i=0;i<7;i++)
                    Rod(V(x,.134f+i*.391f,-.14f),V(x,.134f+i*.391f,-.151f),.011f,dusk,6);
            }
            Push(V(-.676f,1.703f,3.812f));
            Box(Vector3.zero,V(2.284f,.943f,.061f),frame);
            Box(V(0,0,-.036f),V(2.205f,.868f,.017f),cork);
            Box(V(.433f,0,-.051f),V(1.235f,.763f,.02f),tar);
            Text("SORT  /  SECOND SHIFT",V(.44f,.293f,-.065f),.06f,ivory);
            for(int j=0;j<=5;j++)
            {
                float y=.208f-.103f*j;
                Box(V(.431f,y,-.063f),V(1.121f,.003f,.002f),dusk);
                if(j==5)continue;
                Text(new[]{"CEDAR","FIR","HEMLOCK","SPRUCE","REJECT"}[j],V(.125f,y-.052f,-.066f),.041f,ivory);
                int n=new[]{13,9,18,6,3}[j];
                for(int k=0;k<n;k++)
                {
                    float x=.377f+.029f*k+.024f*(k/5);
                    bool slash=k%5==4;
                    Box(V(x-(slash?.069f:0),y-.051f,-.066f),V(.006f,slash?.124f:.064f,.003f),j==4?gold:ivory,V(0,0,slash?68:3*Sin(k)));
                }
            }
            for(int i=0;i<3;i++)
            {
                float x=-.877f+.232f*i;
                Push(V(x,i==1?-.077f:.062f,-.05f-.019f*i),V(0,0,i==1?5:-3));
                Box(Vector3.zero,V(.311f,.436f,.008f),i==1?dusk:ivory);
                Text(new[]{"PAYROLL","SAFETY","TALLY"}[i],V(0,.149f,-.007f),.032f,i==1?ox:ink);
                for(int j=0;j<11;j++)
                    Box(V(-.017f+.009f*Cos(j),.101f-j*.023f,-.006f),V(.199f+.026f*Sin(j*2.6f),.0037f,.001f),ink);
                Rod(V(0,.191f,.049f),V(0,.191f,-.021f),.009f,ox,7);
                Pop();
            }
            Pop();Pop();Pop();Flush(false);
        }

        public static void Build(Transform root)
        {
            const string name="Landmark finish • six buildings";
            if(!root)throw new ArgumentNullException(nameof(root));
            if(root.Find(name))return;
            int lookout=0,office=0,plate=0,normals=0;
            var a=Site(5).inverse;var b=Site(9).inverse;
            var fieldA=new Bounds(Builder.World(5,V(-3.598f,.42f,-.62f)),V(8.4f,3.5f,8.4f));
            var fieldB=new Bounds(Builder.World(9,V(.178f,.42f,-2.32f)),V(7.6f,3.5f,7.6f));
            foreach(var f in Object.FindObjectsByType<MeshFilter>())
            {
                if(!f.sharedMesh||!f.sharedMesh.isReadable||!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled)continue;
                if(f.name.StartsWith("08 / Radio hut",StringComparison.Ordinal))plate+=MovePlate(f);
                if(f.name.StartsWith("09 / Penstocks",StringComparison.Ordinal)||f.name.StartsWith("09 / Service lamp",StringComparison.Ordinal)||f.name.StartsWith("09 / Pump room",StringComparison.Ordinal))
                    normals+=PumpNormals(f);
                if(r.bounds.Intersects(fieldA))lookout+=ClearPlants(f,a,5);
                if(r.bounds.Intersects(fieldB))office+=ClearPlants(f,b,9);
            }
            Lighting();
            var prev=Kit.parent;var prevLocal=Kit.local;
            try
            {
                var group=new GameObject(name).transform;
                group.SetParent(root,false);group.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                Kit.parent=group;Kit.local=Matrix4x4.identity;
                Fittings();
            }
            finally{Kit.parent=prev;Kit.local=prevLocal;}
            Builder.Status($"Landmark finish • cleared {lookout} lookout, {office} office foliage triangles, relocated {plate} plaque vertices, eased {normals} pump normals.");
        }
    }
}
