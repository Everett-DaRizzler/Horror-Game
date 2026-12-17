using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Alder.LitterField;
using static Alder.Landscape;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class LitterBuilder
    {
        static ReceivingSurface Make(Collider c,Dictionary<string,Way> routes)
        {
            string name=c.name;
            var item=new ReceivingSurface{surface=c};
            if(name.StartsWith("Watershed ",StringComparison.Ordinal))item.cover=Cover.Soil;
            else if(routes.TryGetValue(name,out var route)){
                switch(route.bed){
                    case Bed.Highway:item.cover=Cover.Highway;break;
                    case Bed.Forest:item.cover=Cover.Trail;break;
                    case Bed.Gravel:item.cover=Cover.Gravel;break;
                    default:item.cover=Cover.Road;break;
                }
                item.halfWidth=route.width;
                var compressed=new List<Vector2>();
                Vector2 Project(Vector3 p)=>new Vector2(p.x,p.z);
                for(int j=0;j<route.points.Count;j++){
                    var p=Project(route.points[j]);
                    if(j>0&&j<route.points.Count-1&&(p-compressed[compressed.Count-1]).sqrMagnitude<12)continue;
                    compressed.Add(p);
                }
                item.route=compressed.ToArray();
            }
            else if(name.StartsWith("Main street  /  apron",StringComparison.Ordinal))item.cover=Cover.Kerb;
            else if(name.StartsWith("05 · Graded ravine",StringComparison.Ordinal)||name.StartsWith("Flood terrace",StringComparison.Ordinal))
                item.cover=Cover.Terrace;
            else if(name=="Civic grounds"||name=="Mill apron"||name=="Relay verge"||
                name=="Footing   /   Relay gravel"||name=="Footing   /   Lookout stone"||name=="Footing   /   Hall asphalt"||
                name.StartsWith("Footfall • muddy gravel",StringComparison.Ordinal)||
                name.StartsWith("Residential / paths and aprons",StringComparison.Ordinal))
                item.cover=Cover.Court;
            else if(name.StartsWith("03 / River span",StringComparison.Ordinal))
                item.cover=Cover.Span;
            else return null;
            return item;
        }

        public static void Build(Transform parent)
        {
            Prepare();
            var lookup=Ways.ToDictionary(w=>w.name+" • wearing course");
            var receivers=new List<ReceivingSurface>();
            foreach(var c in Object.FindObjectsByType<Collider>())
            {
                if(!c.enabled||c.isTrigger||c.gameObject.scene!=parent.gameObject.scene)continue;
                var entry=Make(c,lookup);
                if(entry!=null)receivers.Add(entry);
            }
            if(!receivers.Exists(v=>v.cover==Cover.Soil)||!receivers.Exists(v=>v.cover==Cover.Highway))
                throw new InvalidOperationException("Build the continuous terrain and roads before fitting windfall.");
            var camera=Object.FindAnyObjectByType<AlderWeather>().GetComponent<Camera>();
            var holder=new GameObject("Alder and maple • November windfall");
            holder.transform.SetParent(parent,false);
            var field=holder.AddComponent<LitterField>();
            field.eye=camera;field.abundance=1.32f;
            field.finish=LitterAtlas.Build();
            field.pieces=LitterBotany.Build();
            field.surfaces=receivers.ToArray();
            Builder.Status("Windfall • "+receivers.Count+" receiving colliders, "+field.pieces.Length+
                " botanical and mineral meshes, "+field.pieces.Sum(m=>m.GetIndexCount(0)/3L)+" triangles across the library.");
        }

        public static string Check()
        {
            var field=Object.FindAnyObjectByType<LitterField>();
            if(!field||field.pieces==null||field.pieces.Length!=17||!field.eye||!field.finish||!field.finish.enableInstancing)
                throw new InvalidOperationException("Windfall field or instanced material is missing.");
            if(field.surfaces.Length<112||field.surfaces.Any(s=>!s.surface||!s.surface.enabled||!s.surface.gameObject.activeInHierarchy))
                throw new InvalidOperationException("A registered receiving surface is no longer active.");
            foreach(var model in field.pieces)
            {
                if(!model||model.vertexCount<3||model.bounds.size.y<.001f||model.subMeshCount!=1||
                    model.normals.Length!=model.vertexCount||model.uv.Length!=model.vertexCount)
                    throw new InvalidOperationException("Windfall mesh check failed: "+model);
            }
            return "Windfall • registered "+field.surfaces.Length+", active plots "+field.Plots+
                ", visible pieces "+field.Drawn+", airborne "+field.Airborne+", batches "+field.Batches+", contact probes "+field.Probes;
        }
    }
}
