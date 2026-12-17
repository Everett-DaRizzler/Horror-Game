using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.WoodInventory;

namespace Alder
{
    public sealed partial class HighTrailBuilder
    {
        // The large original clearings protect both silhouettes. Only restore
        // trees down on the slopes, and cap their heights in the viewing cone.
        void LowerSlope()
        {
            if(!wood||wood.trees.Length<2)return;
            var claimed=new List<Vector3>();
            Vector3 origin=Builder.origins[site];
            for(int cz=Bin(origin.z-92);cz<=Bin(origin.z+92);cz++)
            for(int cx=Bin(origin.x-92);cx<=Bin(origin.x+92);cx++)
            {
                int address=Address(cx,cz);
                for(int k=wood.index[address];k<wood.index[address+1];k+=Stride)
                    claimed.Add(V(cx*CellSize-Half+Read(wood.data,k)/2048f,0,
                                  cz*CellSize-Half+Read(wood.data,k+2)/2048f));
            }

            bool Near(Vector3 p,float clearance)
            {
                foreach(var q in claimed)
                    if((p.x-q.x)*(p.x-q.x)+(p.z-q.z)*(p.z-q.z)<clearance*clearance)return true;
                return false;
            }
            int placed=0;
            for(int k=0;k<196&&placed<58;k++)
            {
                float distance=R(8.5f,54.5f);
                float u,v,angle;
                if(site==5)
                {
                    u=R(-.84f,.84f)*distance;
                    v=distance;
                    angle=Abs(u)/distance;
                    if(distance<14&&angle<.32f)continue;
                }
                else
                {
                    u=-R(7.6f,29.31f);v=R(4,62);
                    if(u< -v*.91f&&v<24)continue;
                    angle=Abs(u)/Max(1,v);
                }
                var w=W(V(u,0,v));
                if(Near(w,3.72f)||Landscape.RoadMargin(w.x,w.z,out _,out _)<5.2f)continue;
                float ground=Floor(u,v);
                if(ground> -4.2f)continue;
                float level=site==5?Lerp(-5.2f,3.8f,InverseLerp(.13f,.76f,angle)):Lerp(-3.4f,5.4f,InverseLerp(.08f,.78f,angle));
                float height=Min(-ground+level+R(-3.13f,1.41f),R(14.8f,32.37f));
                if(height<6.74f)continue;
                float width=height*.05f*R(.744f,1.067f);
                int species=weather.Next(10);
                species=species<3?0:species<5?1:species<8?9:species==8?10:11;
                if(species>=wood.trees.Length)species=1;
                var tree=wood.trees[species];
                Vector3 p=W(V(u,ground-.5f,v));
                var t=new GameObject("Rainline • slope conifer").transform;
                t.SetParent(root,false);
                t.SetPositionAndRotation(p,Quaternion.Euler(0,R(0,360),0));
                var c=t.gameObject.AddComponent<CapsuleCollider>();
                c.radius=Max(.09f,tree.radius*width);
                c.height=Min(9,height*.82f)+.82f;
                c.center=Y(c.height*.5f-.52f);
                LOD Part(string name,int index,float size)
                {
                    var model=wood.models[index];
                    var n=new GameObject(name).transform;
                    n.SetParent(t,false);n.localScale=V(width,height*.05f,width);
                    n.gameObject.AddComponent<MeshFilter>().sharedMesh=model.mesh;
                    var rd=n.gameObject.AddComponent<MeshRenderer>();
                    rd.sharedMaterials=model.surfaces;
                    rd.shadowCastingMode=model.shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
                    return new LOD(size,new Renderer[]{rd});
                }
                var lod=t.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]{Part("Bole and shoots",tree.mature,.72f),
                    Part("Branch groups",tree.young,.184f),Part("Crown",tree.distant,.043f)});
                lod.RecalculateBounds();
                // Anchor each stem downhill even on a coarse triangle.
                claimed.Add(w);conifers++;placed++;
            }
        }

        void Bluff()
        {
            Group("06 / Hemlock • outcropping and decayed scree");
            for(int k=0;k<64;k++)
            {
                float x=R(-11.7f,11.9f),z=R(3.61f,11.87f);
                float y=Floor(x,z),w=R(.25f,1.36f);
                if(W(V(x,y,z)).y>Builder.origins[site].y+.04f)continue;
                Stone(V(x,y-.13f,z),1.31f*w,w,.92f*w,R(-29,53));
            }
            // A short, exposed plinth seats the uphill side of the cabin.
            // The approach is on local x = +1.859 m, well clear of the plinth.
            for(int i=0;i<27;i++)
            {
                float x=R(-6.66f,-1.72f),z=R(-4.78f,-3.83f);
                float y=Floor(x,z),w=R(.13f,.41f);
                Stone(V(x,y-.042f,z),w*1.37f,w,w*.71f,R(-19,19));
            }
            FinishRock();
            for(int k=0;k<47;k++)
            {
                float x=R(-11,9),z=R(3.52f,12.2f);
                Shoot(V(x,Floor(x,z),z),R(.46f,1.06f));
            }
            for(int k=0;k<21;k++)
            {
                float x=R(-7.94f,-1.84f),z=R(-5.8f,-4.27f);
                if(x> -5.6f&&x< -3.18f)continue;
                Shoot(V(x,Floor(x,z),z),R(.19f,.46f));
            }
        }
    }
}