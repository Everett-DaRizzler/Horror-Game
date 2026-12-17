using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    // A late decoration pass on the fitted homes. Keep the registered hinges,
    // switches and walkable gaps in place, and never write over the survey mesh.
    public static partial class HearthFinishPass
    {
        public static void Build(Transform root)
        {
            var saved=Kit.parent;
            try {
                Kit.parent=root;
                var pass=new Dressing(root);
                var points=Object.FindObjectsByType<AccessPoint>();
                foreach(var a in points.Where(q=>q.kind==AccessPoint.Kind.Lamp&&q.label.EndsWith(" sitting room",StringComparison.Ordinal))
                    .OrderBy(q=>q.label,StringComparer.Ordinal)) pass.Lot(a);
                int i=0;
                foreach(var a in points.Where(q=>q.label.EndsWith(" shed",StringComparison.Ordinal))
                    .OrderBy(q=>q.label,StringComparer.Ordinal)) pass.Tools(a,++i);
                if(pass.houses!=41||i!=16)throw new InvalidOperationException("Unexpected residential register");
                Builder.Status("House interiors | "+pass.houses+" numbered entries, "+i+" tool rooms, "+
                    pass.corrections+" gable fixes and "+pass.lightCount+" shaded lamps");
            } finally { Kit.parent=saved; }
        }

        sealed partial class Dressing
        {
            const float Deck=.39f;
            readonly Transform root;
            readonly Dictionary<Mesh,Mesh> corrected=new Dictionary<Mesh,Mesh>();
            readonly Material oak=M("775234","wood",.34f),walnut=M("50372b","wood",.36f),
                ink=M("252523","plain",.28f),gold=M("b38d50","metal",.49f,.48f),page=M("d3c4a8","plain",.26f),
                ox=M("8b4536","plain",.273f),moss=M("536555","plain",.29f),navy=M("324449","plain",.34f),
                sage=M("7b8770","paint",.29f),zinc=M("aaada0","metal",.517f,.49f),enamel=M("ddd1b7","plain",.605f),
                iris=M("af8551","plain",.28f),stove=M("3c4647","metal",.38f,.312f),milk=Glow("efe6cc",5.7f),
                golden=Glow("ffb664",39f),tile=M("aaac9e","plain",.49f),slate=M("415557","plain",.49f);
            readonly Material[] spines;
            public int houses,corrections,lightCount;
            public Dressing(Transform root){
                this.root=root;
                spines=new[]{navy,ox,walnut,moss,iris,ink,sage,oak};
            }
            static void B(float x,float y,float z,float w,float h,float d,Material mat,Vector3 tilt=default)
                =>Box(V(x,y,z),V(w,h,d),mat,tilt);
            static void R(float x,float y,float z,float a,float b,float c,float r,Material mat,int sides=7)
                =>Rod(V(x,y,z),V(a,b,c),r,mat,sides);
            static void Block(float x,float y,float z,float w,float h,float d)
            {
                var c=Kit.parent.gameObject.AddComponent<BoxCollider>();
                c.center=local.MultiplyPoint3x4(V(x,y,z));
                var ext=local.MultiplyVector(V(w,h,d));
                c.size=V(Abs(ext.x),Abs(ext.y),Abs(ext.z));
            }
            void Begin(Transform frame,string label){
                var t=new GameObject(label).transform;t.SetParent(root,false);
                t.SetPositionAndRotation(frame.position,frame.rotation);
                Kit.parent=t;Group(label+" / near");
            }
            void End(float pct){
                var obj=Flush(false);
                var rd=obj.GetComponent<Renderer>();
                rd.shadowCastingMode=ShadowCastingMode.On;
                var lod=obj.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(pct,new[]{rd})});lod.RecalculateBounds();
            }
            void Repair(Transform home,float door,float z)
            {
                foreach(Transform part in home){
                    if(!part.name.StartsWith("Dwelling ",StringComparison.Ordinal))continue;
                    var mf=part.GetComponent<MeshFilter>();
                    if(!mf)continue;
                    Mesh original=mf.sharedMesh;
                    if(!corrected.TryGetValue(original,out var fixedMesh)){
                        var v=original.vertices;
                        int changed=0;
                        for(int j=0;j<v.Length;j++){
                            // The porch's pitched flashing projected 139.5 mm into a 137 mm wall.
                            if(Abs(v[j].z+z-.1395f)>.0006f||Abs(v[j].x-door)>1.62f||
                                v[j].y<2.65f||v[j].y>3.51f)continue;
                            v[j].z-=.088f;changed++;
                        }
                        fixedMesh=original;
                        if(changed>0){
                            fixedMesh=Object.Instantiate(original);
                            fixedMesh.name=original.name+" / fitted head";
                            fixedMesh.vertices=v;fixedMesh.RecalculateBounds();fixedMesh.RecalculateNormals();fixedMesh.RecalculateTangents();
                            Save(fixedMesh);
                        }
                        corrected.Add(original,fixedMesh);
                    }
                    if(fixedMesh!=original){mf.sharedMesh=fixedMesh;corrections++;}
                }
            }
            public void Lot(AccessPoint lamp)
            {
                var home=lamp.transform.parent;
                int address=int.Parse(lamp.label.Split(' ')[0]);
                int n=(address-103)/2;
                bool large=address<153;
                var light=home.InverseTransformPoint(lamp.fixture.transform.position);
                int s=light.x>0?1:-1;
                float x=Abs(light.x)+1.926f,z=-light.z/.517f,door=lamp.transform.localPosition.x-s*.749f;
                float ceiling=light.y+.405f;
                Repair(home,door,z);
                string parcel=address+(large?" Cedar Avenue":" River Road");
                Begin(home,parcel+" / domestic details");
                Push(V(door+.911f,1.92f,-z-.169f));Plate(address);Pop();
                Push(V(0,Deck,0));
                if(large){
                    Runner(n,0,-1.984f,3.756f,1.659f);
                    Push(V(-s*3.494f,0,.044f));Cupboard(n);Pop();
                    Push(V(s*3.011f,0,.042f));Snapshots(n);Pop();
                    Push(V(s*3.577f,0,.19f),V(0,180,0));Snapshots(n+3);Pop();
                }
                Push(V(s*.822f,0,1.956f),V(0,90*s,0));Coats(n);Pop();
                Push(V(-s*.822f,0,2.14f),V(0,-90*s,0));Snapshots(n+1);Pop();
                Push(V(-s*(x-.355f),0,light.z),V(0,-90*s,0));Cooker(n,ceiling-Deck);Pop();
                Push(V(0,0,0));WetRoom(s,x,z,n);Pop();
                if(n%3!=0){
                    Push(V(s*(x-.339f),0,light.z),V(0,s*90,0));
                    Push(V(-1.411f,.655f,-.506f));LinenShade();Pop();Pop();
                }
                if(n%4==2){
                    Push(V(s*(x-.381f),0,large?2.636f:2.134f),V(0,s*90,0));
                    Push(V(-1.143f,.594f,-.323f));LinenShade();Pop();Pop();
                }
                Pop();End(.168f);houses++;
            }
            void Plate(int address){
                B(0,0,.012f,.407f,.169f,.032f,walnut);
                B(0,0,-.006f,.392f,.153f,.011f,gold);
                B(0,0,-.013f,.382f,.141f,.009f,navy);
                foreach(int k in new[]{-1,1})R(k*.172f,0,-.017f,k*.172f,0,-.024f,.007f,gold);
                string[] shapes={"012345","12","01643","01623","5612","05623","056234","012","0123456","012356"};
                string digits=address.ToString();
                for(int j=0;j<3;j++){
                    float u=(j-1)*.093f;
                    foreach(char c in shapes[digits[j]-'0']){
                        int k=c-'0';
                        if(k==0||k==3||k==6)B(u,k==0?.047f:k==3?-.047f:0,-.024f,.061f,.011f,.011f,milk);
                        else B(u+(k<3?1:-1)*.026f,k==1||k==5?.024f:-.024f,-.024f,.011f,.048f,.011f,milk);
                    }
                }
            }
            void LinenShade(){
                Cone(V(0,.281f,0),V(0,.468f,0),.162f,.105f,golden,28);
                Lamp(V(0,.363f,-.118f),"ffae65",65,1.43f);lightCount++;
            }
        }
    }
}
