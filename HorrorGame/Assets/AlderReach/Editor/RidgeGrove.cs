using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.RidgeCourse;
using static Alder.WoodInventory;
using Object = UnityEngine.Object;

namespace Alder
{
    public sealed partial class RidgeBuilder
    {
        // A wind-pruned forest on the outer lip. Use the same instancing and LOD
        // groups as the forest underfoot, so the nearest crowns can move in wind.
        // Keep the source woodland subasset intact for other scene variants.
        void Grove()
        {
            var stand=Object.FindAnyObjectByType<WoodStand>();
            if(!stand||!stand.inventory)return;
            var original=stand.inventory;
            if(original.trees==null||original.trees.Length<2)return;
            const int Total=Cells*Cells;
            var pending=new List<int>[Total];
            int adds=0;
            Vector3 Root(int i)
            {
                var s=course.sections[i];
                return s.At(2.19f+1.02f*Hash(i,562),s.high-.91f);
            }
            for(int i=0;i<Count;i+=2){
                var s=course.sections[i];
                float clump=.64f*Band(i,227,759)+.36f*Band(i,571,353);
                if(s.mouth>.12f||Hash(i,458)>.16f+.93f*clump)continue;
                Vector3 p=Root(i);
                if(Abs(p.x)>=Half||Abs(p.z)>=Half||p.y< -160||p.y>=864)continue;
                if(original.Reserved(p.x,p.z,true)||Landscape.RoadMargin(p.x,p.z,out _,out _)<4.92f)continue;
                int key=Address(Bin(p.x),Bin(p.z));
                if(pending[key]==null)pending[key]=new List<int>();
                pending[key].Add(i);
                adds++;
            }

            var bank=Object.Instantiate(original);
            bank.name="Timber • lower valley, headwaters and wind-exposed ridge";
            bank.index=new int[Total+1];
            bank.data=new byte[original.data.Length+adds*Stride];
            bank.bounds=(Bounds[])original.bounds.Clone();
            bank.footings=new byte[bank.data.Length/Stride];
            bool carry=original.footings!=null&&original.footings.Length==original.data.Length/Stride;
            int write=0;
            void U16(float n)
            {
                int value=Clamp(RoundToInt(n),0,65535);
                bank.data[write++]=(byte)(value&255);
                bank.data[write++]=(byte)(value>>8);
            }
            for(int c=0;c<Total;c++){
                bank.index[c]=write;
                int start=original.index[c],size=original.index[c+1]-start;
                if(size!=0){
                    Buffer.BlockCopy(original.data,start,bank.data,write,size);
                    if(carry)Buffer.BlockCopy(original.footings,start/Stride,bank.footings,write/Stride,size/Stride);
                    write+=size;
                }
                if(pending[c]==null)continue;
                int x0=c%Cells*CellSize-Half,z0=c/Cells*CellSize-Half;
                bool populated=size!=0;
                foreach(int i in pending[c]){
                    var p=Root(i);
                    float exposure=Band(i,124,93);
                    float h=5.3f+11.81f*Hash(i,317)+5.81f*exposure;
                    float kind=Hash(i,397);
                    int species=kind<.24f?9:kind<.49f?10:kind<.65f?11:kind<.76f?1:kind<.86f?0:kind<.91f?5:kind<.96f?7:6;
                    if(species>=original.trees.Length)species=i%3==0?0:1;
                    if(species==7||species==6)h*=.51f;
                    U16((p.x-x0)*2048);
                    U16((p.z-z0)*2048);
                    U16((p.y+160)*64);
                    bank.data[write++]=(byte)RoundToInt(h*6);
                    bank.data[write++]=(byte)species;
                    bank.data[write++]=(byte)(255*Hash(i,83));
                    bank.data[write++]=(byte)(60+126*Hash(i,202));
                    var area=new Bounds(p+Vector3.up*(h*.5f),new Vector3(2*h,h*1.45f+6,2*h));
                    if(populated)bank.bounds[c].Encapsulate(area);
                    else{bank.bounds[c]=area;populated=true;}
                }
            }
            bank.index[Total]=write;
            if(write!=bank.data.Length)throw new InvalidOperationException("Incomplete ridge forest survey");
            Kit.Save(bank);
            EditorUtility.SetDirty(bank);
            foreach(var meadow in Object.FindObjectsByType<MeadowField>()){
                if(meadow.wood!=original)continue;
                meadow.wood=bank;
                EditorUtility.SetDirty(meadow);
            }
            stand.inventory=bank;
            stand.ResetForest();
            EditorUtility.SetDirty(stand);
            Builder.Status("Ridgelines • "+adds+" new crowns, "+original.data.Length/Stride+" existing stems preserved.");
        }
    }
}