using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // Runtime dressing mirrors the existing room coordinates. The bedding, doors,
    // lights, serialized meshes and shared materials are left in place.
    internal sealed class NeighbourDisplay : MonoBehaviour
    {
        readonly Vector3[] points=new Vector3[4];
        readonly List<Object> pieces=new();
        readonly Dictionary<string,Texture2D> cache=new();
        Transform leaf,lever;
        Material brass,oak,patina,black,steel,card,leather,labelStock;
        const float Centre=3.67f, Mid=1.359f, Face=.704f;
        bool opening;
        float progress;
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        internal Vector3 Aim(int id)=>points[id];
        internal Texture2D Print(string name)
        {
            if(!cache.TryGetValue(name,out var texture))
                cache[name]=texture=Resources.Load<Texture2D>("Creation/Neighbour/"+name);
            return texture;
        }
        Material Finish(string name,string tint,float gloss,float metal=0,string face=null,bool stencil=false)
        {
            var m=new Material(Shader.Find("HDRP/Lit")){name="River Road / "+name,hideFlags=HideFlags.DontSave};
            ColorUtility.TryParseHtmlString("#"+tint,out var color);
            m.SetColor("_BaseColor",color);
            m.SetFloat("_Smoothness",gloss);m.SetFloat("_Metallic",metal);
            if(face!=null)m.SetTexture("_BaseColorMap",Print(face));
            if(stencil){m.SetFloat("_AlphaCutoffEnable",1);m.SetFloat("_AlphaCutoff",.31f);}
            HDMaterial.ValidateMaterial(m);
            pieces.Add(m);return m;
        }
        static Transform Part(Transform parent,string label,Vector3 offset)
        {
            var t=new GameObject(label).transform;
            t.SetParent(parent,false);t.localPosition=offset;
            return t;
        }
        void Bake(NeighbourCraft kit,Transform t)=>pieces.Add(kit.Bake(t,t.name));
        internal static NeighbourDisplay Install(Transform owner,Transform across,Transform adjacent)
        {
            var root=Part(owner,"Hal / fire safe and bedside cabinet",Vector3.zero);
            var kit=root.gameObject.AddComponent<NeighbourDisplay>();
            kit.Build(across,adjacent);
            return kit;
        }
        void Build(Transform across,Transform adjacent)
        {
            brass=Finish("Satin brass","D5AF74",.48f,.76f);
            oak=Finish("Oiled walnut","EFDDC8",.36f,0,"Walnut");
            patina=Finish("Japanned steel","FFFFFF",.34f,.23f,"Enamel");
            black=Finish("Bolt channel","252722",.29f,.27f);
            steel=Finish("Burnished rim","9D9282",.56f,.82f);
            card=Finish("Ivory paper","DECDAE",.16f);
            leather=Finish("Field book","713B2E",.28f);
            labelStock=Finish("Search flags","D67B31",.21f);
            Furniture();
            Door();
            Wall(across);
            Copies(adjacent);
            enabled=false;
        }
        void Furniture()
        {
            var k=new NeighbourCraft();
            void B(Material m,float x,float y,float z,float w,float h,float d,float r=.002f)
                =>k.Block(m,P(x,y,z),P(w,h,d),r);
            // Danish cabinet, two shallow fronts and a low stretcher. The
            // nightstand occupies the empty side of the existing spindle bed.
            const float mid=3.367f;
            foreach(int i in new[]{-1,1}){
                float x=mid+i*.517f;
                foreach(int j in new[]{-1,1}){
                    float z=.482f+j*.189f;
                    k.Rod(oak,P(x+.016f*i,.391f,z+.012f*j),P(x,.623f,z),.023f,10,.036f);
                    k.Rod(brass,P(x+.015f*i,.392f,z+.012f*j),P(x+.015f*i,.423f,z+.01f*j),.024f,12,.025f);
                }
                float drawer=mid+i*.277f;
                B(oak,drawer,.794f,.704f,.536f,.34f,.029f,.007f);
                B(oak,drawer,.796f,.721f,.478f,.29f,.017f,.009f);
                foreach(int j in new[]{-1,1}){
                    float u=drawer+.069f*j;
                    k.Rod(brass,P(u,.845f,.728f),P(u,.845f,.737f),.022f);
                    k.Rod(brass,P(u,.845f,.735f),P(u,.845f,.767f),.007f);
                }
                k.Rod(brass,P(drawer-.078f,.845f,.766f),P(drawer+.078f,.845f,.766f),.009f);
            }
            B(oak,mid,.79f,.464f,1.15f,.384f,.446f,.011f);
            B(black,mid,.792f,.687f,1.099f,.347f,.008f);
            B(oak,mid,.581f,.472f,1.175f,.053f,.483f,.007f);
            B(oak,mid,1f,.483f,1.212f,.059f,.51f,.008f);
            B(brass,mid,.988f,.738f,1.161f,.004f,.001f,0);
            var block=gameObject.AddComponent<BoxCollider>();
            block.center=P(mid,.711f,.487f);block.size=P(1.201f,.641f,.515f);
            // Folds on the stationery. Dark paper clip, label and a chewed pencil.
            B(card,3.059f,1.032f,.516f,.215f,.004f,.287f,0);
            B(labelStock,2.941f,1.035f,.591f,.057f,.002f,.041f,0);
            var ink=Finish("Neighbor addresses","FFFFFF",.17f,0,"Address");
            k.Label(ink,P(3.059f,1.035f,.516f),-X*.215f,-Z*.287f);
            k.Rod(steel,P(3.145f,1.036f,.365f),P(3.145f,1.036f,.416f),.0015f,6);
            k.Rod(steel,P(3.154f,1.036f,.365f),P(3.154f,1.036f,.416f),.0015f,6);
            k.Rod(steel,P(3.145f,1.036f,.416f),P(3.154f,1.036f,.416f),.0015f,6);
            var pencil=P(3.234f,1.035f,.538f);var dir=P(-.17f,0,.986f);
            k.Rod(labelStock,pencil-dir*.087f,pencil+dir*.087f,.005f,6);
            k.Rod(card,pencil+dir*.087f,pencil+dir*.103f,.005f,6,.0006f);
            k.Rod(black,pencil+dir*.1f,pencil+dir*.104f,.0015f,6,.0004f);
            k.Rod(brass,pencil-dir*.092f,pencil-dir*.078f,.0053f,8);
            k.Rod(leather,pencil-dir*.098f,pencil-dir*.092f,.0049f,8);
            points[0]=transform.TransformPoint(3.059f,1.046f,.516f);

            // Welded case with actual cavity. Nothing sits behind an opaque
            // lid once the host unlocks the door and its throw bolts withdraw.
            B(patina,Centre,Mid,.301f,.562f,.65f,.112f,.009f);
            B(black,Centre,Mid,.357f,.51f,.593f,.023f);
            foreach(int sign in new[]{-1,1}){
                B(patina,Centre,Mid+sign*.299f,.485f,.566f,.054f,.457f,.008f);
                B(patina,Centre+sign*.258f,Mid,.475f,.046f,.556f,.442f,.006f);
                B(steel,Centre+sign*.235f,Mid,.693f,.007f,.554f,.009f);
                B(steel,Centre,Mid+sign*.27f,.697f,.474f,.006f,.009f);
                B(black,Centre-.233f,Mid+sign*.16f,.612f,.009f,.048f,.053f);
            }
            B(patina,Centre,1.289f,.5f,.469f,.015f,.272f);
            B(brass,Centre,1.29f,.638f,.454f,.004f,.003f,0);
            // A stitched ledger, trapped receipts, film and key on a real ring.
            B(leather,Centre,1.313f,.517f,.25f,.011f,.197f);
            B(card,Centre,1.342f,.515f,.241f,.05f,.188f);
            B(leather,Centre,1.372f,.517f,.25f,.01f,.197f);
            k.Rod(leather,P(Centre+.121f,1.344f,.435f),P(Centre+.121f,1.344f,.617f),.034f);
            B(labelStock,Centre-.034f,1.351f,.627f,.021f,.002f,.052f);
            B(card,Centre+.067f,1.482f,.581f,.186f,.149f,.005f);
            k.Label(Finish("Contact print","FFFFFF",.37f,0,"Negative3"),P(Centre+.067f,1.49f,.584f),-X*.165f,Y*.118f);
            k.Loop(brass,P(Centre-.138f,1.571f,.604f),.024f,.0028f,18);
            k.Rod(brass,P(Centre-.138f,1.574f,.608f),P(Centre-.138f,1.574f,.388f),.006f);
            for(int i=0;i<2;i++){
                float keyX=Centre-.149f+.023f*i;
                k.Loop(brass,P(keyX,1.54f,.601f+.008f*i),.013f,.004f,12);
                B(brass,keyX,1.495f,.601f+.008f*i,.009f,.071f,.005f);
                for(int j=0;j<3;j++)B(brass,keyX-.004f,1.465f+.009f*j,.601f+.008f*i,.013f+j*.003f,.005f,.004f);
            }
            B(card,Centre,1.13f,.517f,.378f,.058f,.211f,.004f);
            B(leather,Centre,1.16f,.517f,.387f,.006f,.226f);
            points[3]=transform.TransformPoint(Centre,Mid,.62f);
            var box=gameObject.AddComponent<BoxCollider>();
            box.center=P(Centre,Mid,.477f);box.size=P(.563f,.65f,.453f);
            Bake(k,transform);
        }
        void Door()
        {
            var k=new NeighbourCraft();
            leaf=Part(transform,"Kenton / hinged slab",P(Centre+.238f,Mid,Face));
            const float center=-.238f;
            void B(Material m,float x,float y,float z,float w,float h,float d,float r=.002f)
                =>k.Block(m,P(x+center,y,z),P(w,h,d),r);
            B(black,0,0,-.027f,.454f,.53f,.049f,.004f);
            B(patina,0,0,-.002f,.457f,.519f,.038f,.011f);
            B(patina,0,0,.017f,.407f,.469f,.013f,.005f);
            foreach(int side in new[]{-1,1}){
                float height=side*.164f;
                var at=P(0,height,0);
                B(black,.203f,height,.015f,.044f,.099f,.029f);
                k.Rod(steel,at-Y*.066f,at+Y*.066f,.016f);
                for(int i=-1;i<=1;i+=2){
                    k.Rod(brass,at+Y*(.045f*i),at+Y*(.051f*i),.017f);
                    k.Rod(steel,at+Y*(.062f*i),at+Y*(.07f*i),.014f,16,.008f);
                    k.Rod(brass,P(center+.202f*i,side*.231f,.016f),P(center+.202f*i,side*.231f,.021f),.007f);
                    B(black,.202f*i,side*.231f,.021f,.008f,.0011f,.001f,0);
                }
                B(brass,side*.182f,0,.0235f,.003f,.427f,.002f,0);
                B(brass,0,.212f*side,.0235f,.365f,.003f,.002f,0);
                var bolt=P(-.422f,height,-.036f);
                k.Rod(steel,bolt-X*.032f,bolt+X*.037f,.013f);
            }
            // Six ivory drums, divided brass bezel, manufacturer's enamel cartouche.
            B(brass,0,.027f,.033f,.313f,.109f,.028f,.008f);
            B(black,0,.027f,.044f,.298f,.094f,.017f,.005f);
            var drum=Finish("Ivory rollers","FFFFFF",.46f,.18f,"Drums");
            k.Label(drum,P(center,.027f,.053f),-X*.269f,Y*.072f);
            for(int j=0;j<7;j++)B(brass,(j-3)*.045f,.027f,.054f,.003f,.076f,.003f,0);
            B(brass,0,.142f,.028f,.226f,.061f,.01f,.004f);
            k.Label(Finish("Kenton cartouche","FFFFFF",.47f,.34f,"Kenton"),P(center,.142f,.0335f),-X*.217f,Y*.054f);
            var axle=P(center,-.105f,0);
            k.Rod(black,axle+Z*.023f,axle+Z*.035f,.061f,32);
            k.Rod(brass,axle+Z*.034f,axle+Z*.044f,.055f,32,.05f);
            k.Rod(patina,axle+Z*.044f,axle+Z*.049f,.043f,24);
            k.Rod(steel,axle+Z*.048f,axle+Z*.079f,.022f,24);
            Bake(k,leaf);
            k=new NeighbourCraft();
            lever=Part(leaf,"Cast T handle",axle+Z*.078f);
            k.Rod(brass,-Z*.014f,Z*.016f,.026f,24);
            for(int sign=-1;sign<=1;sign+=2){
                k.Rod(brass,X*(.016f*sign),X*(.084f*sign),.012f,12,.01f);
                k.Rod(black,X*(.067f*sign),X*(.121f*sign),.015f,16,.018f);
                k.Rod(brass,X*(.121f*sign),X*(.127f*sign),.018f,16,.013f);
            }
            Bake(k,lever);
        }
        void Wall(Transform across)
        {
            // A few millimetres ahead of the paper and clear of the hanging coat.
            points[1]=across.TransformPoint(.822f,1.939f,.753f);
            var t=Part(transform,"157 / charcoal beside the hall pegs",Vector3.zero);
            t.SetPositionAndRotation(points[1],across.rotation);
            var k=new NeighbourCraft();
            k.Label(Finish("Oil crayon","FFFFFF",.18f,0,"Hand",true),Vector3.zero,-Z*1.103f,Y*.625f);
            Bake(k,t);
        }
        void Copies(Transform adjacent)
        {
            var t=Part(transform,"173 / duplicate call slips",Vector3.zero);
            t.SetPositionAndRotation(adjacent.TransformPoint(-2.76f,.846f,-2.043f),adjacent.rotation*Quaternion.Euler(0,-90,0));
            var k=new NeighbourCraft();
            k.Block(card,P(.018f,.001f,0),P(.187f,.002f,.232f));
            k.Block(labelStock,P(.021f,.002f,-.118f),P(.069f,.002f,.039f));
            for(int i=0;i<3;i++){
                Vector3 p=P(.012f+i*.009f,.003f+i*.0015f,.056f-i*.036f);
                var angle=Quaternion.Euler(0,6*i-7,0);
                k.Label(Finish("Call slip "+i,"FFFFFF",.2f,0,"Slip"+(3-i)),p,
                    angle*(X*.162f),angle*(Z*.207f));
            }
            k.Rod(steel,P(-.03f,.007f,.096f),P(-.03f,.007f,.047f),.0016f,6);
            points[2]=t.TransformPoint(.019f,.015f,0);
            Bake(k,t);
        }
        internal void Open(bool value)
        {
            if(!leaf||opening==value)return;
            opening=value;
            if(opening)enabled=true;
            else {progress=0;Pose();enabled=false;}
        }
        void Pose()
        {
            lever.localRotation=Quaternion.Euler(0,0,SmoothStep(0,-58,progress*4));
            leaf.localRotation=Quaternion.Euler(0,SmoothStep(0,109,(progress-.21f)/.79f),0);
        }
        void Update()
        {
            progress=Min(1,progress+Time.deltaTime*.89f);
            Pose();
            if(progress>=1)enabled=false;
        }
        void OnDestroy(){foreach(var piece in pieces)if(piece)Destroy(piece);}
    }
}
