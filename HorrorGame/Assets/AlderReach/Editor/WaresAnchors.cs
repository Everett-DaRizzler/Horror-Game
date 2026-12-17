using System;
using System.Linq;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    // Add after the furnished valley has been produced, inside a Kit.Start batch.
    public static class HouseWaresFeet
    {
        const string Part="Riser feet and rim clamps";
        public static void Build(Transform root)
        {
            var baths=Object.FindObjectsByType<LODGroup>()
                .Where(g=>g.gameObject.scene==root.gameObject.scene&&g.name=="Washroom / cast tub and riser")
                .ToArray();
            if(baths.Length!=41)throw new InvalidOperationException("Tub register "+baths.Length+" of 41");
            var oldParent=Kit.parent;var previous=Kit.local;
            try{
                Kit.local=Matrix4x4.identity;
                GameObject prototype=null;
                foreach(var bath in baths){
                    if(bath.transform.Find(Part))continue;
                    GameObject item;
                    if(!prototype){
                        Kit.parent=bath.transform;
                        Group(Part);
                        foreach(int k in new[]{-1,1})Foot(k);
                        item=prototype=Flush(false);
                    }
                    else item=Object.Instantiate(prototype,bath.transform,false);
                    item.name=Part;
                    // Follow the original shower's exact visibility threshold.
                    var levels=bath.GetLODs();
                    levels[0].renderers=levels[0].renderers.Append(item.GetComponent<Renderer>()).ToArray();
                    bath.SetLODs(levels);
                    bath.RecalculateBounds();
                }
            }
            finally{Kit.parent=oldParent;Kit.local=previous;}
        }
        static void Foot(int k)
        {
            var nickel=M("a5a9a6","metal",.613f,.67f);
            var dark=M("333737","metal",.42f,.41f);
            var screw=M("b48954","metal",.483f,.62f);
            var p=V(k*.927f,0,-.875f);
            Vector3 Y(float y)=>p+Vector3.up*y;
            Rod(Y(.002f),Y(.012f),.052f,dark,20);
            Cone(Y(.012f),Y(.022f),.052f,.044f,nickel,20);
            Cone(Y(.022f),Y(.04f),.033f,.023f,nickel,16);
            Rod(Y(.039f),Y(.083f),.023f,nickel,16);
            Rod(Y(.059f),Y(.066f),.025f,dark,16);
            for(int i=0;i<3;i++){
                float a=2*PI*i/3;
                var q=V(.041f*Cos(a),0,.041f*Sin(a));
                Rod(Y(.017f)+q,Y(.026f)+q,.005f,screw,6);
            }
            Rod(Y(.51f),Y(.551f),.022f,nickel,16);
            var a0=Y(.534f);
            Rod(a0,a0+V(-k*.063f,0,.073f),.012f,nickel,10);
            Rod(a0+V(0,0,-.017f),a0+V(0,0,-.026f),.005f,screw,6);
        }
    }
}