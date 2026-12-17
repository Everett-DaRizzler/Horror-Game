using System;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    internal sealed partial class WoodMeshes
    {
        // The original stripped low branches are tapered tubes. Locate their
        // two contiguous rings, then dress the collar and ragged break using
        // only the trunk's own materials. The original stem remains stationary.
        void BranchScars(int species,Vector3[] reference)
        {
            var choices=faces.Keys.Where(m=>m.name.StartsWith("bark ",StringComparison.Ordinal)).ToArray();
            if(choices.Length==0)return;
            Material coarse=choices[0];
            var dark=choices.FirstOrDefault(m=>m.name.Contains("3b3932"))??choices.Last();
            int sides=species>=9?6:5;
            int row=sides+1;
            foreach(var material in choices){
                var indices=faces[material];int size=indices.Count;
                for(int i=0;i+6*sides<=size;i+=3){
                    int a=indices[i];
                    if(indices[i+1]!=a+1||indices[i+2]!=a+row+1||indices[i+5]!=a+row)continue;
                    if(indices[i+6*(sides-1)]!=a+sides-1||a+2*row>reference.Length)continue;
                    if(reference[a].y<1.42f||reference[a].y>8.3f)continue;
                    Vector3 p=default,q=default;
                    for(int j=0;j<sides;j++){p+=reference[a+j];q+=reference[a+j+row];}
                    p/=sides;q/=sides;
                    if((p-reference[a]).magnitude>.099f||(q-reference[a+row]).magnitude>.034f)continue;
                    var v=q-p;float extent=v.magnitude;
                    var axis=SpineAt(species,p.y);
                    if(extent<.412f||extent>1.67f||Abs(v.y)>.54f||
                        Sqrt((p.x-axis.x)*(p.x-axis.x)+(p.z-axis.z)*(p.z-axis.z))>.224f)continue;
                    p=StormSag(species,p);q=StormSag(species,q);
                    var forward=(q-p).normalized;var side=Vector3.Cross(forward,up).normalized;
                    dice=new System.Random(32749+species*131+a*23);
                    float wide=species<5?Radius(species):species==9?.349f:species==10?.386f:.427f;
                    wide*=Clamp(1-(p.y-1.4f)/21,.5f,1);
                    if(extent>wide+.13f){
                        // Oval, ridged scar where old wood emerges through bark.
                        var seat=p+forward*(wide*.885f);
                        var neck=p+forward*Min(wide+.153f,extent*.85f);
                        Tube(new[]{seat,Vector3.Lerp(seat,neck,.42f)+up*.008f,neck},
                          new[]{.123f,.084f,.035f},coarse,7,.18f,false,dark);
                    }
                    var knot=q-forward*.045f;
                    for(int j=0;j<3;j++){
                        var edge=side*((j-1)*.009f)+up*R(-.014f,.014f);
                        var tip=q+forward*R(.026f,.102f)+edge*R(1.48f,3.04f);
                        Shoot(knot+edge,tip,R(.008f,.014f),.0019f,j==1?coarse:dark,3);
                    }
                    if(R(0,1)>.23f){
                        float sign=R(0,1)>.5f?1:-1;
                        var joint=Vector3.Lerp(p,q,R(.71f,.91f));
                        var elbow=joint+side*(sign*R(.064f,.134f))+forward*.053f-up*.071f;
                        var tip=elbow+side*(sign*.047f)+forward*.082f-up*R(.078f,.295f);
                        Tube(new[]{joint,elbow,tip},new[]{.014f,.008f,.0018f},dark,4);
                        Shoot(elbow,elbow+side*sign*.092f-up*.034f,.0067f,.0017f,coarse,3);
                    }
                    i+=6*sides-3;
                }
            }
        }
    }
}
