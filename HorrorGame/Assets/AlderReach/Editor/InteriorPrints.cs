using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static partial class InteriorFabric
    {
        sealed partial class Studio
        {
            readonly Material[] prints=new Material[6];
            readonly Dictionary<Mesh,Mesh> mounted=new Dictionary<Mesh,Mesh>();

            void Etchings()
            {
                // Hand-tinted souvenir prints of the valley. A hazy lake and
                // hand-cut ridges in the distance, individual conifers at the edge.
                var titles=new[]{"Backwater","First light","Mill Pond","Lower Reach","Headland","West of the pass"};
                const int w=432,h=272;
                for(int n=0;n<prints.Length;n++){
                    var pixels=new Color32[w*h];
                    var dark=C(n%2==0?"28221c":"202c29");
                    var paper=C(n%2==0?"e3cca1":"dfd2b4");
                    var mountain=C(n%2==0?"8a775e":"787e72");
                    var sky=C(n%2==0?"928061":"869391");
                    float moon=.245f+.47f*Rnd(n,416);
                    float horizon=.272f+.104f*Rnd(n,717);
                    for(int x=0;x<w;x++){
                        float u=(x+.5f)/w;
                        float Ridge(int k){
                            float t=.64f-.094f*k;
                            float neck=.22f*Abs(Sin(u*5+k*1.227f+n));
                            return t+neck-.075f+.17f*Cloud(u,.3f,7,3,n*12+k*3)
                                +.058f*Cloud(u,.2f,22,2,k*7+n+124);
                        }
                        float high=Ridge(0),mid=Ridge(1),low=Ridge(2);
                        float line=Max(horizon+.012f,.34f+.104f*Cloud(u,.2f,5,2,611+n));
                        for(int y=0;y<h;y++){
                            float v=(y+.5f)/h;
                            float water=Cloud(u,v,8,130,n*32+522);
                            float grain=Rnd(x+517*n,y)-.5f;
                            float yy=v<horizon?horizon*2-v+.047f*water:v;
                            float cloud=Cloud(u,yy,4,19,n+92);
                            var tint=Color.Lerp(paper,sky,yy*yy+.326f*cloud);
                            if((u-moon)*(u-moon)*2.522f+(yy-.785f)*(yy-.785f)<.0057f)tint=paper;
                            float plate=Sin(1661*yy+681*u+16*cloud);
                            if(yy<high)tint=Color.Lerp(mountain,paper,.525f+.18f*cloud+.077f*plate);
                            if(yy<mid)tint=Color.Lerp(mountain,paper,.19f+.21f*cloud-.073f*plate);
                            if(yy<low)tint=Color.Lerp(mountain,dark,.36f+.223f*water);
                            if(yy<line)tint=Color.Lerp(mountain,dark,.721f+.281f*grain);
                            if(v<horizon)tint=Color.Lerp(tint,paper,.155f+.352f*water);
                            tint*=.94f+.081f*grain;
                            tint.a=1;
                            pixels[y*w+x]=(Color32)tint;
                        }
                    }
                    for(int k=0;k<78;k++){
                        float lane=k<54?.5f:.414f;
                        float pos=.5f+(k%2==0?-1:1)*Lerp(.08f,lane,Rnd(416+n,k));
                        int x=RoundToInt(w*pos);
                        int baseY=RoundToInt((horizon-(k<54?-.013f:.064f))*h);
                        int size=RoundToInt((.046f+.29f*Abs(pos-.5f))*(.24f+Rnd(n+127,k))*(k<54?.567f:2.568f)*h);
                        for(int y=0;y<size;y++){
                            float d=1-y/(float)size;
                            int span=RoundToInt((size*.134f)*(d+.052f)*(.766f+.716f*Rnd(k,y/3+n)));
                            for(int dx=-span;dx<=span;dx++){
                                int px=x+dx,py=y+baseY;
                                if(px<0||px>=w||py<0||py>=h)continue;
                                if(dx!=0&&Rnd(k+n+dx,y)<.222f)continue;
                                pixels[py*w+px]=(Color32)Color.Lerp(dark,mountain,Rnd(dx,y)*.316f+(k<54?.212f:0));
                            }
                        }
                    }
                    for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                        float u=x/(float)w,v=y/(float)h;
                        float corner=(u-.5f)*(u-.5f)+(v-.5f)*(v-.5f);
                        Color pigment=pixels[y*w+x];
                        float paperDust=Rnd(x,y+254*n);
                        pigment*=1.016f-.357f*corner+.152f*(paperDust-.5f);
                        if(paperDust>.996f)pigment=Color.Lerp(pigment,paper,.58f);
                        pigment.a=1;pixels[y*w+x]=(Color32)pigment;
                    }
                    var m=new Material(Shader.Find("HDRP/Lit")){name="Tinted lithograph / "+titles[n],enableInstancing=true};
                    m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_Smoothness",.301f);
                    m.SetColor("_BaseColor",Color.white);
                    m.SetTexture("_BaseColorMap",Texture(titles[n],w,h,pixels,false,true));
                    HDMaterial.ValidateMaterial(m);Save(m);prints[n]=m;
                }
            }
            void FitPrint(MeshFilter f,List<Material> finish,int n)
            {
                var src=f.sharedMesh;finish.Add(prints[(n*5+n/6)%6]);
                if(!mounted.TryGetValue(src,out var copy)){
                    copy=Object.Instantiate(src);copy.name=src.name+" / lithograph";
                    var v=src.vertices;var uv=src.uv;
                    int i=v.Length;
                    Array.Resize(ref v,i+4);Array.Resize(ref uv,i+4);
                    v[i]=V(.516f,1.117f,-.084f);v[i+1]=V(-.516f,1.117f,-.084f);
                    v[i+2]=V(-.516f,1.752f,-.084f);v[i+3]=V(.516f,1.752f,-.084f);
                    uv[i]=Vector2.right;uv[i+1]=Vector2.zero;uv[i+2]=Vector2.up;uv[i+3]=Vector2.one;
                    copy.vertices=v;copy.uv=uv;
                    copy.subMeshCount=src.subMeshCount+1;
                    copy.SetTriangles(new[]{i,i+1,i+2,i,i+2,i+3},src.subMeshCount);
                    copy.RecalculateNormals();copy.RecalculateTangents();copy.RecalculateBounds();
                    Save(copy);mounted.Add(src,copy);
                }
                f.sharedMesh=copy;
            }
            void Snapshots(Plan p)
            {
                int s=p.side,n=p.n+1;
                Kit.parent=p.home;Group("Valley keepsakes "+(105+p.n*2));
                void Set(Vector3 at,float yaw,int index){
                    Push(at,V(0,yaw,0));
                    for(int k=0;k<3;k++){
                        float x=(k-1)*.397f,y=1.492f+.087f*Sin(index+k);
                        Push(V(x,y,-.029f),V(0,0,1.91f*Sin(index*17+k)));
                        const float w=.132f,h=.164f,z=-.0705f;
                        Panel(V(w,-h,z),V(-w,-h,z),V(-w,h,z),V(w,h,z),prints[(index+k)%6],.754f,0,-.508f,1);
                        Pop();
                    }
                    Pop();
                }
                if(!p.small){
                    Set(V(s*3.011f,Deck,.042f),0,n);
                    Set(V(s*3.577f,Deck,.19f),180,n+3);
                }
                Set(V(-s*.822f,Deck,2.14f),-90*s,n+1);
                Limit(Flush(false),p.small?.059f:.185f);
            }
        }
    }
}