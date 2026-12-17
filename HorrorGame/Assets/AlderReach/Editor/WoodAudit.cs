using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using static Alder.WoodInventory;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Alder
{
    public static class WoodAudit
    {
        public static string Check(Transform unused=null)
        {
            var forest=Object.FindAnyObjectByType<WoodStand>();
            if(!forest||!forest.view||!forest.inventory)throw new InvalidOperationException("Wood inventory is unbound.");
            var bank=forest.inventory;
            if(bank.index.Length!=Cells*Cells+1||bank.index[Cells*Cells]!=bank.data.Length||bank.data.Length%Stride!=0)
                throw new InvalidOperationException("Malformed timber cell table.");
            foreach(var form in bank.models){
                if(!form.mesh||form.mesh.subMeshCount!=form.surfaces.Length||
                    form.surfaces.Any(m=>!m||!m.shader||!m.shader.isSupported||!m.enableInstancing))
                    throw new InvalidOperationException("Missing or non-instanced model: "+form.mesh);
            }
            Landscape.Prepare();
            int[] count=new int[bank.trees.Length];int bad=0,occupied=0,max=0;
            float least=99;
            byte[] bytes=bank.data;
            for(int z=0;z<Cells;z++)for(int x=0;x<Cells;x++){
                int c=Address(x,z),a=bank.index[c],b=bank.index[c+1];
                if(a==b)continue;
                occupied++;max=Max(max,(b-a)/Stride);
                for(int i=a;i<b;i+=Stride){
                    float tx=x*CellSize-Half+Read(bytes,i)*(1f/2048f);
                    float tz=z*CellSize-Half+Read(bytes,i+2)*(1f/2048f);
                    int species=bytes[i+7];count[species]++;
                    float w=bytes[i+6]/120f*(.72f+bytes[i+9]*(.62f/255f));
                    float radius=Max(.074f,bank.trees[species].radius*w);
                    float gap=Landscape.RoadMargin(tx,tz,out _,out _)-radius;
                    least=Min(gap,least);
                    if(gap<.45f||!bank.bounds[c].Contains(new Vector3(tx,Y(bytes,i+4),tz)))bad++;
                }
            }
            var eye=forest.view.transform.position;
            int live=0;float nearest=1e6f;
            foreach(var body in forest.GetComponentsInChildren<CapsuleCollider>()){
                if(!body.enabled)continue;
                live++;
                var p=body.ClosestPoint(eye);
                nearest=Min(nearest,Vector3.Distance(p,eye));
            }
            string msg="Forest survey • "+forest.Trees+" trees ["+string.Join(",",count)+"] in "+occupied+" cells, densest "+max+
                ", route clearance "+least.ToString("F2")+" m, "+bad+" conflicts. "+bank.models.Length+" shared models, "+
                bank.models.Sum(m=>m.mesh.vertexCount)+" unique vertices; drawn "+forest.DrawnTrees+" trees, "+forest.DrawnPlants+
                " plants, "+forest.PlantedPatches+" patch builds, "+live+" trunk contacts"+(live>0?", nearest "+nearest.ToString("F2")+" m":"");
            Builder.Status(msg);
            if(bad!=0)throw new InvalidOperationException(msg);
            return msg;
        }
    }
}