using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static Alder.Kit;
using static Alder.WoodInventory;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class WoodMeshes
    {
        // Project each actual middle-distance crown from three azimuths. The
        // stamens, twigs, missing branches and trunk therefore stay at their
        // original height as the mesh trades down to six distant triangles.
        const int TilePixels=256,SheetPixels=TilePixels*6;
        const float Floor=-1.5f,Ceiling=22.15f;
        byte[] sprayBytes;
        Color32[] sheet;
        float[] zbuf;
        static float Spread(int type)=>type==7||type==8?10.1f:type<5?5.92f:8.64f;

        static void PreserveOpacity(Texture2D atlas,float gain)
        {
            atlas.Apply(true,false);
            for(int level=1;level<atlas.mipmapCount;level++){
                var row=atlas.GetPixels32(level);
                float weight=Lerp(1.04f,gain,InverseLerp(1,7,level));
                for(int i=0;i<row.Length;i++)row[i].a=(byte)Min(255,RoundToInt(row[i].a*weight));
                atlas.SetPixels32(row,level);
            }
            atlas.Apply(false,true);
        }

        static Color32 Shade(int r,int g,int b,float light)=>new Color32((byte)Clamp((int)(r*light),1,255),
            (byte)Clamp((int)(g*light),1,255),(byte)Clamp((int)(b*light),1,255),255);

        void Stencil(Vector3 a,Vector3 b,Vector3 c,Vector2 ua,Vector2 ub,Vector2 uc,
            int offset,int kind,float energy)
        {
            var v=b-a;var w=c-a;
            float den=v.x*w.y-w.x*v.y;
            if(Abs(den)<.00014f)return;
            float inv=1/den;
            int left=Max(2,FloorToInt(Min(a.x,Min(b.x,c.x))));
            int right=Min(TilePixels-3,CeilToInt(Max(a.x,Max(b.x,c.x))));
            int low=Max(2,FloorToInt(Min(a.y,Min(b.y,c.y))));
            int high=Min(TilePixels-3,CeilToInt(Max(a.y,Max(b.y,c.y))));
            for(int y=low;y<=high;y++)for(int x=left;x<=right;x++){
                float t=((x-a.x)*w.y-(y-a.y)*w.x)*inv;
                float s=(v.x*(y-a.y)-v.y*(x-a.x))*inv;
                float u=1-t-s;
                if(t<0||s<0||u<0)continue;
                float depth=a.z*u+b.z*t+c.z*s;
                int index=y*TilePixels+x;
                if(zbuf[index]>depth)continue;
                float light=energy*Clamp(.84f+.045f*depth+.14f*y/TilePixels,.59f,1.16f);
                Color32 swatch;
                if(kind==0||kind==1){
                    float tx=ua.x*u+ub.x*t+uc.x*s,ty=ua.y*u+ub.y*t+uc.y*s;
                    if(kind==1){
                        // Project the old small twig groups onto the matching
                        // fir spray in the new atlas, avoiding GPU readback.
                        Rect frame=ty>.609f?Fan:Needle;
                        tx=.5f*InverseLerp(frame.xMin,frame.xMax,tx);
                        ty=.5f*InverseLerp(frame.yMin,frame.yMin+frame.height,ty);
                    }
                    int px=Clamp((int)(tx*CanopyLeaves.Size),0,CanopyLeaves.Size-1);
                    int py=Clamp((int)(ty*CanopyLeaves.Size),0,CanopyLeaves.Size-1);
                    int k=(px+py*CanopyLeaves.Size)*4;
                    if(sprayBytes[k+3]<103)continue;
                    swatch=Shade(sprayBytes[k],sprayBytes[k+1],sprayBytes[k+2],light);
                }else if(kind==3)swatch=Shade(90,84,71,light);
                else swatch=Shade(62,46,36,light);
                sheet[offset+y*SheetPixels+x]=swatch;zbuf[index]=depth;
            }
        }
        static int Stamp(int species,int face)=>species*3+face;
        void Project(int type,Form model)
        {
            var mesh=model.mesh;
            var p=mesh.vertices;var uv=mesh.uv;
            var coords=new Vector3[p.Length];
            float span=Spread(type);
            for(int h=0;h<3;h++){
                var basis=Dir(h*PI/3);
                var normal=Vector3.Cross(basis,up);
                for(int k=0;k<zbuf.Length;k++)zbuf[k]=-100;
                int idx=Stamp(type,h);
                int offset=(idx%6)*TilePixels+(idx/6)*TilePixels*SheetPixels;
                for(int i=0;i<p.Length;i++){
                    float x=.5f+Vector3.Dot(p[i],basis)*.5f/span;
                    float y=(p[i].y-Floor)/(Ceiling-Floor);
                    coords[i]=V(x*TilePixels-.5f,y*TilePixels-.5f,Vector3.Dot(p[i],normal));
                }
                for(int m=0;m<mesh.subMeshCount;m++){
                    var surf=model.surfaces[m];
                    int kind=surf==spray?0:surf.name.StartsWith("twig ",StringComparison.Ordinal)?1:surf==alderBark?3:2;
                    var tri=mesh.GetTriangles(m);
                    for(int j=0;j<tri.Length;j+=3){
                        int a=tri[j],b=tri[j+1],c=tri[j+2];
                        float energy=.895f+.074f*Sin(a*.147f)+.035f*Sin(j*1.253f);
                        Stencil(coords[a],coords[b],coords[c],uv[a],uv[b],uv[c],offset,kind,energy);
                    }
                }
                int visible=0;
                for(int j=0;j<zbuf.Length;j++)if(zbuf[j]>-90)visible++;
                if(visible<256||visible>TilePixels*TilePixels*.79f)
                    throw new InvalidOperationException("Invalid crown silhouette "+type+" / "+h+" visible "+visible);
            }
        }
        void Backdrop(List<Specimen> trees)
        {
            sheet=new Color32[SheetPixels*SheetPixels];
            zbuf=new float[TilePixels*TilePixels];
            for(int i=0;i<trees.Count;i++)if(i!=5)Project(i,models[trees[i].young]);
            // Fill the RGB fringe only. A folded, narrow frond keeps its colour
            // instead of acquiring a black halo as the alpha mask is filtered.
            for(int y=1;y<SheetPixels-1;y++)for(int x=1;x<SheetPixels-1;x++){
                int i=y*SheetPixels+x;
                if(sheet[i].a>0)continue;
                int q=sheet[i+1].a>0?i+1:sheet[i-1].a>0?i-1:sheet[i+SheetPixels].a>0?i+SheetPixels:i-SheetPixels;
                if(sheet[q].a==0)continue;
                var tint=sheet[q];tint.a=0;sheet[i]=tint;
            }
            var atlas=new Texture2D(SheetPixels,SheetPixels,TextureFormat.RGBA32,true,false){
                name="Canopy • directional model projections",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,anisoLevel=2};
            atlas.SetPixels32(sheet);PreserveOpacity(atlas,1.79f);Save(atlas);
            var distant=new Material(spray){name="Canopy • distant crown density"};
            distant.SetTexture("_BaseColorMap",atlas);
            distant.SetColor("_BaseColor",C("c3c8bd"));distant.SetFloat("_AlphaCutoff",.306f);
            distant.SetFloat("_Smoothness",.295f);HDMaterial.ValidateMaterial(distant);Save(distant);
            for(int i=0;i<trees.Count;i++){
                if(i==5)continue;
                var tree=trees[i];
                for(int h=0;h<3;h++){
                    int idx=Stamp(i,h);float u=(idx%6)/6f,v=(idx/6)/6f;
                    Vector3 r=Dir(h*PI/3)*Spread(i);
                    Card(up*Floor-r,up*Floor+r,up*Ceiling+r,up*Ceiling-r,distant,u,v,1/6f,1/6f);
                }
                int n=Finish("Tree line / "+models[tree.young].mesh.name,false);
                if(tree.distant>=0){models[tree.distant]=models[n];models.RemoveAt(n);}
                else{tree.distant=n;trees[i]=tree;}
            }
            zbuf=null;sheet=null;sprayBytes=null;
        }
    }
}