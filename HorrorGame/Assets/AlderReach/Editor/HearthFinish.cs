using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            Material boards,plaster,frame,floorRug,linen,wool,blanket,ceramic,glaze,book,paper,ebony;
            Material[] wallTints,upholstery,quilt;
            void InsideMaterials()
            {
                frame=M("5d4332","wood",.36f);
                ceramic=M("d7ceba","plain",.641f);
                glaze=M("507173","plain",.566f);
                book=M("813e32","plain",.29f);
                paper=M("d4c7a7","plain",.25f);
                ebony=M("282320","wood",.32f);
                const int n=512;
                var pixels=new Color32[n*n];var field=new float[n*n];
                for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                    float x=i/(float)n,y=j/(float)n;
                    int row=j/32;
                    float end=Repeat(x+Rand(row,671),1),edge=j%32;
                    float seam=Min(Min(end,1-end)*n,Min(edge,32-edge));
                    float dirt=PerlinNoise(47*end+.082f,j*1.361f+5.9f);
                    float ring=PerlinNoise(end*3+1,row*197+.14f*edge+Cos(end*PI*2)*.217f);
                    float oak=Clamp01(.675f+.23f*Rand(row,679)+.23f*(ring-.49f)+.13f*(dirt-.5f)
                        +.081f*(Rand(i,j)-.5f)-.503f*Exp(-1.37f*seam));
                    pixels[i+n*j]=new Color32(Byte(oak),Byte(oak*.949f),Byte(oak*.849f),255);
                    field[i+n*j]=.039f*dirt+.03f*ring-.139f*Exp(-1.17f*seam);
                }
                Material FinishMap(string label,Material src,Color32[] rgb,float[] relief){
                    var mat=new Material(src){name="Inside • "+label};
                    mat.SetTexture("_BaseColorMap",Map(label,n,n,false,rgb));
                    mat.SetTexture("_NormalMap",Normals(label+" • relief",n,n,relief,1.4f));
                    HDMaterial.ValidateMaterial(mat);Save(mat);return mat;
                }
                boards=FinishMap("old growth fir in staggered lengths",M("a27954","plain",.435f),pixels,field);
                Color ink0=C("773831"),ink1=C("a06543"),ink2=C("384342"),ink3=C("ceb37e"),ink4=C("793420"),ink5=C("383b38"),ink6=C("cba564"),ink7=C("833f2c"),ink8=C("394442"),ink9=C("c7a175");
                for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                    float x=(i+.5f)/n,y=(j+.5f)/n;
                    float border=Min(Min(x,1-x),Min(y,1-y));
                    float u=Abs(Repeat(x*6,1)-.5f),v=Abs(Repeat(y*4,1)-.5f);
                    float medallion=Abs(x-.5f)*2+Abs(y-.5f)*1.68f;
                    float thread=Rand(i+17,j+67)-.5f;
                    var ink= ink0;
                    if(u+v<.34f)ink=ink1;
                    if(u+v<.22f||u+v>.852f)ink=ink2;
                    if(u+v<.114f)ink=ink3;
                    if(medallion<.415f){
                        ink=medallion<.262f?ink4:ink5;
                        if(Abs(medallion-.395f)<.022f||Abs(medallion-.249f)<.014f||u+v<.186f||medallion<.081f)ink=ink6;
                    }
                    if(border<.112f){
                        ink=border<.028f||border>.086f?ink7:ink8;
                        if(Abs(border-.093f)<.005f||Abs(border-.018f)<.006f||
                           (border>.041f&&border<.071f&&Sin((x+y)*166f)>.094f))ink=ink9;
                    }
                    float light=.91f+.12f*PerlinNoise(x*27,y*21)+.19f*thread+.065f*Cos(j*PI);
                    pixels[i+n*j]=new Color32(Byte(ink.r*light),Byte(ink.g*light),Byte(ink.b*light),255);
                    field[i+n*j]=.035f*Cos(j*1.57f)+.072f*thread;
                }
                floorRug=FinishMap("faded lozenge wool rug",M("ffffff","plain",.19f),pixels,field);
                for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                    float pile=Cos(i*1.57f)*Cos(j*1.57f)+.54f*Sin((i+j)*.7854f);
                    float fuzz=Rand(i+39,j+149)-.5f;
                    float light=.864f+.056f*pile+.112f*fuzz+.063f*PerlinNoise(i*.13f,j*.13f);
                    byte b=Byte(light);
                    pixels[i+n*j]=new Color32(b,b,b,255);
                    field[i+n*j]=.042f*pile+.081f*fuzz;
                }
                linen=FinishMap("woven flax",M("dbd2b9","plain",.218f),pixels,field);
                Material Tint(string code){
                    var m=new Material(linen){name="Inside • cotton duck "+code};
                    m.SetColor("_BaseColor",C(code));Save(m);return m;
                }
                upholstery=new[]{Tint("3b5452"),Tint("724735"),Tint("4c5440"),Tint("404b59"),Tint("6b3c3a")};
                quilt=new[]{Tint("964f3b"),Tint("547075"),Tint("b48a55"),Tint("7e824f")};
                wool=upholstery[0];blanket=quilt[0];
                wallTints=new[]{M("b6ac93","paint",.252f),M("9aa596","paint",.251f),M("b1a087","paint",.222f),
                    M("989e9b","paint",.249f),M("afa393","paint",.276f)};
                plaster=wallTints[0];
            }

            // Rounded stitched cushions and enamel corners, with hand-built rings, 
            // coherent UVs and a flat centre that catches the flashlight.
            void RoundBlock(float x,float y,float z,float w,float h,float d,float rad,Material m,Vector3 tilt=default)
            {
                float a=w*.5f,b=h*.5f,c=d*.5f;
                rad=Min(rad,Min(a,Min(b,c))*.96f);
                Push(V(x,y,z),tilt);
                Vector3 P(int i,int j){
                    int corner=i%12/3;
                    float t=(corner+(i%3)*.5f)*PI*.5f;
                    float angle=(j%3)*PI*.25f;
                    float r=j<3?rad*Sin(angle):rad*Cos(angle);
                    float h0=j<3?-b+rad-rad*Cos(angle):b-rad+rad*Sin(angle);
                    return V((corner==0||corner==3?1:-1)*(a-rad)+r*Cos(t),h0,(corner<2?1:-1)*(c-rad)+r*Sin(t));
                }
                for(int i=0;i<12;i++)for(int j=0;j<5;j++){
                    var p=P(i,j);var q=P(i+1,j);var r=P(i+1,j+1);var s=P(i,j+1);
                    if((p-q).sqrMagnitude<.00000001f)Tri(p,s,r,m);
                    else if((r-s).sqrMagnitude<.00000001f)Tri(p,s,q,m);
                    else Quad(p,s,r,q,m);
                }
                Quad(P(0,5),P(9,5),P(6,5),P(3,5),m);
                Quad(P(0,0),P(3,0),P(6,0),P(9,0),m);
                Pop();
            }
        }
    }
}
