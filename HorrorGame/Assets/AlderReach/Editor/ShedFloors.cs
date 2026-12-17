using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.WoodInventory;
using Object=UnityEngine.Object;

namespace Alder
{
    // Run after HomesBuilder. Protect occupied space in house coordinates,
    // including the small independent rotations of the individual workshops.
    public static class ShedFloors
    {
        sealed class Room
        {
            public readonly Transform frame;
            public readonly Bounds local, world;
            public readonly Matrix4x4 inverse;
            public readonly string label;
            public int clipped;
            public Room(Transform t,string address,float x,float z,float bottom,float top,float u=0,float v=0)
            {
                frame=t;label=address;
                inverse=t.worldToLocalMatrix;
                local=new Bounds(new Vector3(u,(bottom+top)*.5f,v),new Vector3(x*2,top-bottom,z*2));
                world=Enclose(t.localToWorldMatrix,local);
            }
        }

        static Bounds Enclose(Matrix4x4 m,Bounds b)
        {
            var v=b.extents;
            Vector3 Ext(int i)=>new Vector3(Abs(m[i,0])*v.x,Abs(m[i,1])*v.y,Abs(m[i,2])*v.z);
            var a=Ext(0);var c=Ext(1);var d=Ext(2);
            return new Bounds(m.MultiplyPoint3x4(b.center),2*new Vector3(a.x+a.y+a.z,c.x+c.y+c.z,d.x+d.y+d.z));
        }

        // Additional segment tests catch long sprays with both ends outside.
        static bool Cross(Bounds box,Vector3 a,Vector3 b)
        {
            var dir=b-a;
            float len=dir.magnitude;
            return len>.000001f && box.IntersectRay(new Ray(a,dir),out float enter) && enter<=len;
        }
        static bool Hit(Bounds box,Vector3 a,Vector3 b,Vector3 c)
        {
            if(box.Contains(a)||box.Contains(b)||box.Contains(c))return true;
            var lo=box.min;var hi=box.max;
            for(int k=0;k<3;k++)
                if((a[k]<lo[k]&&b[k]<lo[k]&&c[k]<lo[k])||
                   (a[k]>hi[k]&&b[k]>hi[k]&&c[k]>hi[k]))return false;
            return Cross(box,a,b)||Cross(box,b,c)||Cross(box,c,a);
        }

        static Mesh Fit(Mesh source,Matrix4x4 m,Bounds bounds,List<Room> rooms,Func<int,bool> select)
        {
            Mesh copy=null;
            Vector3[] verts=null;
            foreach(var room in rooms){
                if(!room.world.Intersects(bounds))continue;
                Matrix4x4 toRoom=room.inverse*m;
                for(int j=0;j<source.subMeshCount;j++){
                    if(!select(j)||source.GetTopology(j)!=MeshTopology.Triangles||source.GetIndexCount(j)==0)continue;
                    if(verts==null)verts=source.vertices;
                    var faces=(copy?copy:source).GetTriangles(j);
                    int n=0;
                    for(int k=0;k<faces.Length;k+=3){
                        if(Hit(room.local,toRoom.MultiplyPoint3x4(verts[faces[k]]),
                            toRoom.MultiplyPoint3x4(verts[faces[k+1]]),toRoom.MultiplyPoint3x4(verts[faces[k+2]]))){
                            room.clipped++;continue;
                        }
                        faces[n++]=faces[k];faces[n++]=faces[k+1];faces[n++]=faces[k+2];
                    }
                    if(n==faces.Length)continue;
                    if(!copy)copy=Object.Instantiate(source);
                    copy.SetTriangles(faces,0,n,j,false);
                }
            }
            if(copy){
                copy.name=source.name+" / dwelling clearance";
                copy.RecalculateBounds();
                Kit.Save(copy);
            }
            return copy;
        }

        static int Understory(List<Room> rooms)
        {
            int changed=0;
            foreach(var f in Object.FindObjectsByType<MeshFilter>()){
                if(!f.sharedMesh||!f.sharedMesh.isReadable||!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled)continue;
                var bounds=r.bounds;
                if(!rooms.Any(q=>q.world.Intersects(bounds)))continue;
                bool pure=f.name.StartsWith("Verge and bank grass",StringComparison.Ordinal)||
                    f.name=="River Road | willowherb and shoulder grasses"||
                    f.transform.parent&&f.transform.parent.name.StartsWith("Low garden / ",StringComparison.Ordinal);
                bool rear=f.name.StartsWith("Rear property lines",StringComparison.Ordinal);
                var slots=r.sharedMaterials;
                bool Plant(int j){
                    if(pure)return true;
                    if(j>=slots.Length||!slots[j])return false;
                    string key=slots[j].name;
                    if(key.StartsWith("fern ")||key.StartsWith("twig ")||key.StartsWith("leaf "))return true;
                    return rear&&(key.StartsWith("plain 48582b ")||key.StartsWith("plain 677143 ")||
                           key.StartsWith("plain 334a24 ")||key.StartsWith("plain 9e8747 "));
                }
                var corrected=Fit(f.sharedMesh,f.transform.localToWorldMatrix,bounds,rooms,Plant);
                if(!corrected)continue;
                f.sharedMesh=corrected;EditorUtility.SetDirty(f);changed++;
            }
            return changed;
        }

        // The near model slot is per stem. Do not touch shared fir meshes,
        // contact radii, species, root position, grade, yaw or distant silhouettes.
        static int Canopies(List<Room> rooms)
        {
            var stand=Object.FindAnyObjectByType<WoodStand>();
            var old=stand.inventory;
            var forms=new List<Form>(old.models);
            var near=(byte[])old.footings.Clone();
            var data=old.data;
            for(int z=0;z<Cells;z++)for(int x=0;x<Cells;x++){
                int cell=Address(x,z);
                if(old.index[cell]==old.index[cell+1]||!rooms.Any(q=>q.world.Intersects(old.bounds[cell])))continue;
                for(int j=old.index[cell];j<old.index[cell+1];j+=Stride){
                    int id=near[j/Stride];
                    if(id==0)id=old.trees[data[j+7]].mature;
                    if(id<0)continue;
                    var form=old.models[id];
                    if(!form.mesh.isReadable)continue;
                    var p=new Vector3(x*CellSize-Half+Read(data,j)/2048f,Y(data,j+4),z*CellSize-Half+Read(data,j+2)/2048f);
                    float scale=data[j+6]/6f*.05f,width=scale*(.72f+data[j+9]*(.62f/255f));
                    var m=Matrix4x4.TRS(p,Quaternion.Euler(0,data[j+8]*(360f/256f),0),new Vector3(width,scale,width));
                    var corrected=Fit(form.mesh,m,Enclose(m,form.mesh.bounds),rooms,k=>true);
                    if(!corrected)continue;
                    if(forms.Count>byte.MaxValue)throw new InvalidOperationException("No free per-stem near model slots.");
                    near[j/Stride]=(byte)forms.Count;
                    forms.Add(new Form{mesh=corrected,surfaces=form.surfaces,shadows=form.shadows});
                }
            }
            int count=forms.Count-old.models.Length;
            if(count==0)return 0;
            var bank=Object.Instantiate(old);
            bank.name=old.name+" / cottage clearances";
            bank.models=forms.ToArray();bank.footings=near;
            Kit.Save(bank);EditorUtility.SetDirty(bank);
            foreach(var field in Object.FindObjectsByType<MeadowField>()){
                if(field.wood!=old)continue;
                field.wood=bank;EditorUtility.SetDirty(field);
            }
            stand.inventory=bank;stand.ResetForest();EditorUtility.SetDirty(stand);
            return count;
        }

        // MeadowField clips the depth of each sward against surveyed edges.
        // The shed slab rejects interior root rays, but a sward on the outside
        // can reach over a metre sideways. Align those tufts parallel to the wall.
        static void Borders(List<Room> sheds)
        {
            foreach(var field in Object.FindObjectsByType<MeadowField>()){
                var list=field.edges.ToList();
                foreach(var room in sheds){
                    Vector2 Point(float x,float z){
                        var p=room.frame.TransformPoint(new Vector3(x,0,z));return new Vector2(p.x,p.z);
                    }
                    void Edge(Vector2 a,Vector2 b){
                        var d=b-a;
                        if(list.Any(q=>q.a==a&&q.delta==d))return;
                        list.Add(new MeadowField.Edge{a=a,delta=d,inverse=1f/d.sqrMagnitude,width=.11f});
                    }
                    for(int s=-1;s<=1;s+=2){
                        Edge(Point(1.79f*s,-1.397f),Point(1.79f*s,1.397f));
                        Edge(Point(-1.79f,1.397f*s),Point(1.79f,1.397f*s));
                    }
                }
                field.edges=list.ToArray();field.ResetMeadow();EditorUtility.SetDirty(field);
            }
        }

        public static void Build(Transform root)
        {
            var points=Object.FindObjectsByType<AccessPoint>();
            var sheds=points.Where(q=>q.kind==AccessPoint.Kind.Door&&q.label.EndsWith(" Cedar Avenue shed",StringComparison.Ordinal))
                .Select(q=>new Room(q.transform.parent.parent,q.label,1.82f,1.42f,.151f,2.36f)).ToList();
            var rooms=new List<Room>(sheds);
            var porches=new List<Room>();
            foreach(var lamp in points.Where(q=>q.kind==AccessPoint.Kind.Lamp&&q.label.EndsWith(" sitting room",StringComparison.Ordinal))){
                var t=lamp.transform.parent;
                // HearthFinishPass uses the same plan reference relative to the sitting room pendant.
                var light=t.InverseTransformPoint(lamp.fixture.transform.position);
                float axis=lamp.transform.localPosition.x-Sign(light.x)*.749f;
                porches.Add(new Room(t,lamp.label.Split(' ')[0]+" porch",1.26f,.833f,.37f,3.19f,axis,light.z/.517f-.74f));
                rooms.Add(new Room(t,lamp.label.Split(' ')[0],Abs(light.x)+1.896f,-light.z/.517f-.03f,.352f,light.y+.48f));
            }
            if(sheds.Count!=16||rooms.Count!=57)throw new InvalidOperationException("Expected 16 workshops and 41 cottages.");
            Physics.SyncTransforms();
            int shrubs=Understory(rooms);
            rooms.AddRange(porches);
            int crowns=Canopies(rooms);
            Borders(sheds);
            Builder.Status("Residential clearance | 16 workshop boundaries, "+shrubs+" plant meshes, "+crowns+
                " fitted tree crowns. Trimmed triangles by address: "+string.Join(", ",rooms.Where(r=>r.clipped>0).Select(r=>r.label+" "+r.clipped)));
        }
    }
}
