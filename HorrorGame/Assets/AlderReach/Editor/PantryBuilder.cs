using System.Linq;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;

namespace Alder
{
    // Small silhouettes above the sightline. Clear the architrave and the flue,
    // leave room for the blinds, and never cover the usable part of a window.
    public static class PantryBuilder
    {
        public static void Build(Transform root)
        {
            var oldParent=parent;
            var oldFrame=local;
            var wood=M("75523a","wood",.36f);
            var wax=M("9f744e","wood",.43f);
            var cream=M("d4bc91","paint",.4f);
            var stripe=M("7a3926","plain",.31f);
            var rim=M("a27854","metal",.44f,.72f);
            var brace=M("382f29","metal",.39f,.52f);
            var china=M("bab5a0","plain",.62f);
            var shade=Glow("ffb261",35f);
            var glass=new[]{M("554728","plain",.87f),M("3f5541","plain",.76f),
                M("814029","plain",.88f),M("be9c63","plain",.57f),M("3b4856","plain",.72f)};
            int shelves=0,lit=0;
            try{
                foreach(var point in Object.FindObjectsByType<AccessPoint>().OrderBy(t=>t.index)){
                    if(point.kind!=AccessPoint.Kind.Lamp||!point.label.EndsWith(" sitting room"))continue;
                    var home=point.transform.parent;
                    int n=(int.Parse(point.label.Split(' ')[0])-105)/2;
                    local=Matrix4x4.identity;
                    parent=home;
                    Group("Counter rail and preserves / "+(105+n*2));
                    if(n<24 && (n%3==0||n%7==1)){
                        var desk=home.Cast<Transform>().Single(t=>t.name.StartsWith("Study / correspondence"));
                        Push(desk.localPosition,desk.localEulerAngles);
                        Push(V(-.522f,.748f,-.223f));
                        Cone(V(0,.284f,0),V(0,.466f,0),.161f,.104f,shade,24);
                        Lamp(V(0,.363f,-.077f),"ffae65",185,2.23f);lit++;
                        Pop();Pop();
                    }
                    float lid=home.InverseTransformPoint(point.fixture.transform.position).y+.405f-.39f;
                    if(n%5!=3 && lid>2.47f){
                        var counter=home.Cast<Transform>().Single(t=>t.name.StartsWith("Kitchen / sink,"));
                        Push(counter.localPosition,counter.localEulerAngles);
                        const float y=2.245f;
                        Box(V(-.141f,y,.043f),V(1.887f,.036f,.353f),n%2==1?wood:wax);
                        Box(V(-.141f,y+.004f,-.139f),V(1.896f,.048f,.013f),wood);
                        Box(V(-.141f,y-.014f,-.145f),V(1.888f,.006f,.008f),wax);
                        foreach(float x in new[]{-.985f,.704f}){
                            Box(V(x,y+.097f,.192f),V(.048f,.167f,.023f),brace);
                            Beam(V(x,y+.17f,.18f),V(x,y+.025f,-.126f),.015f,.018f,brace);
                            Rod(V(x,y+.157f,.183f),V(x,y+.157f,.174f),.009f,rim,6);
                        }
                        int count=5+n%4;
                        for(int j=0;j<count;j++){
                            float r=.056f+.015f*Cos(j*3.76f+n);
                            float h=Min(lid-y-.072f,.135f+.043f*Sin(n*.841f+j*4.34f));
                            Push(V(Lerp(-.865f,.398f,(float)j/(count-1))+.013f*Sin(j*2+n),y+.018f,.029f+.041f*Sin(j+10*n)),V(0,Sin(n+j)*20,0));
                            var m=glass[(j+2*n)%glass.Length];
                            Rod(Vector3.zero,V(0,.009f,0),r*.958f,m,14);
                            Rod(V(0,.007f,0),V(0,h*.79f,0),r,m,14);
                            Cone(V(0,h*.79f,0),V(0,h*.91f,0),r,r*.81f,m,14);
                            Rod(V(0,h*.91f,0),V(0,h,0),r*.88f,j%3==2?china:rim,14);
                            if((j+n)%3!=0){
                                Rod(V(0,h*.21f,0),V(0,h*.63f,0),r+.0015f,cream,14);
                                Rod(V(0,h*.555f,0),V(0,h*.59f,0),r+.002f,stripe,14);
                                Box(V(0,h*.441f,-r-.002f),V(r*.8f,.011f,.003f),m);
                            }
                            Pop();
                        }
                        for(int j=0;j<n%3+2;j++){
                            float bottom=y+.018f+j*.024f;
                            Cone(V(.548f,bottom,.01f),V(.548f,bottom+.036f,.01f),.067f,.105f,china,20);
                            Rod(V(.548f,bottom+.031f,.01f),V(.548f,bottom+.037f,.01f),.106f,j==0?rim:china,20);
                        }
                        Pop();shelves++;
                    }
                    var go=Flush(false);
                    if(go){
                        var group=go.AddComponent<LODGroup>();
                        group.SetLODs(new[]{new LOD(.088f,new Renderer[]{go.GetComponent<MeshRenderer>()})});
                        group.RecalculateBounds();
                    }
                }
            }finally{parent=oldParent;local=oldFrame;}
            Builder.Status($"Fitted {shelves} pantry shelves and {lit} reading lights.");
        }
    }
}