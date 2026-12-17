using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object = UnityEngine.Object;

namespace Alder
{
    public static partial class BanksBuilder
    {
        sealed partial class Cliff
        {
            void DampPads(MeshFilter[] all)
            {
                const int res=256;
                var img=new Texture2D(res,res,TextureFormat.RGBA32,true,false){
                    name="Lichen • damp stems, bark fleck and bare rock",anisoLevel=4,wrapMode=TextureWrapMode.Repeat};
                var data=new Color32[res*res];
                for(int j=0;j<res;j++)
                for(int i=0;i<res;i++)
                {
                    float x=Sin(i*Tau/res)*.65f+Cos(j*Tau/res)*.53f;
                    float y=Cos(i*Tau/res)*.83f+Sin(j*Tau/res)*.61f;
                    float q=N(x*4.41f,y*4.81f)*.39f+N(x*12.44f,y*11.915f)*.34f+
                        N(x*27.75f,y*28.37f)*.27f;
                    float speck=N(i*.725f,j*.57f);
                    float pigment=.66f+.29f*q+.083f*speck;
                    data[j*res+i]=new Color(pigment,pigment*.98f,pigment*.81f,
                        Clamp01(.565f+q*.681f+.33f*speck));
                }
                img.SetPixels32(data);img.Apply(true,true);Save(img);
                var pad=new Material(M("52602f","grass",.62f)){name="Lichen • wet sporophytes"};
                pad.SetTexture("_BaseColorMap",img);
                pad.SetFloat("_AlphaCutoffEnable",1);pad.SetFloat("_AlphaCutoff",.469f);
                pad.SetFloat("_NormalScale",.71f);pad.renderQueue=2450;
                HDMaterial.ValidateMaterial(pad);Save(pad);
                foreach(var f in all)
                {
                    if(!f.name.StartsWith("Moss islands",StringComparison.Ordinal))continue;
                    var rd=f.GetComponent<MeshRenderer>();
                    var mats=rd.sharedMaterials;
                    for(int i=0;i<mats.Length;i++)if(mats[i].name.Contains("73834a"))mats[i]=pad;
                    rd.sharedMaterials=mats;stoneCount++;
                }
            }

            void SettleWeatheredRoots(Strip strip,int side)
            {
                foreach(var f in Object.FindObjectsByType<MeshFilter>())
                {
                    if(!f.name.StartsWith("Storm deposits •",StringComparison.Ordinal))continue;
                    var b=f.sharedMesh.bounds;
                    if(Abs(b.center.x)>145||Sign(b.center.z-River(b.center.x))!=side)continue;
                    var rd=f.GetComponent<MeshRenderer>();
                    var mats=rd.sharedMaterials;
                    int k=Array.FindIndex(mats,m=>m&&m.name.Contains("5d4b39"));
                    if(k<0)continue;
                    var m=Object.Instantiate(f.sharedMesh);
                    m.name="Shingle and embedded willow roots";
                    var p=m.vertices;
                    bool[] seen=new bool[p.Length];
                    foreach(int i in m.GetTriangles(k))
                    {
                        if(seen[i])continue;
                        seen[i]=true;
                        var v=p[i];
                        var floor=strip.At(v.x,v.z,out _);
                        float old=v.y-floor.y;
                        float burial=.006f+.031f*Ease(-.25f,.74f,N(v.x*.62f,v.z*.66f));
                        if(old>0)v.y=floor.y+.494f*old-burial;
                        else v.y-=burial;
                        p[i]=v;
                    }
                    m.vertices=p;m.RecalculateBounds();m.RecalculateNormals();m.RecalculateTangents();Save(m);
                    f.sharedMesh=m;rootCount++;
                }
            }
        }
    }
}
