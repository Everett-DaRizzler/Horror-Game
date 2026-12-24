using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    public sealed partial class ReachPlayer
    {
        // The owner can ask for the one physical key. Only the host decides if it
        // is still present and this actor can reach the hook.
        internal void LiftMillKey()
        {
            if(!Local||!ready||!game||!game.inquiry||Incapacitated||Seated)return;
            if(!IsSpawned||IsServer)TakeMillKeyOnHost();
            else if(IsOwner)LiftMillKeyRpc();
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void LiftMillKeyRpc()=>TakeMillKeyOnHost();
        void TakeMillKeyOnHost()
        {
            if(!game||!game.inquiry||!game.inquiry.AcceptMillKey(this,out var next))return;
            if(!IsSpawned)game.inquiry.Apply(next,false);
            else if(game.hostBody)game.hostBody.records.Value=next;
        }
    }

    public sealed partial class NightShift
    {
        const string WagonReceipt="Key 06   /   Amber wagon at the mill gate, 33 m east.\nYou can drive it now. Take it up to the North Spur radio station.";
        MillKeyRack keyRack;
        bool ownsRack;
        internal Vector3 MillKeyAim=>keyRack?keyRack.Aim:transform.position;
        void PrepareMillKey()
        {
            if(sites==null||sites.Length<=(int)Leaf.TallySlot)return;
            var slot=sites[(int)Leaf.TallySlot];
            if(slot.id!=Leaf.TallySlot||!slot.anchor)return;
            // Multiple local test clients can share the same physical scene.
            keyRack=slot.anchor.GetComponentInChildren<MillKeyRack>(true);
            ownsRack=!keyRack;
            if(ownsRack)keyRack=MillKeyRack.Install(slot.anchor);
        }
        void ApplyMillKey(RoundState next,bool taken)
        {
            if(ownsRack&&keyRack)keyRack.Show(!next.WagonKey);
            if(game&&game.wagon&&game.wagon.car)game.wagon.car.locked=!next.WagonKey;
            if(!taken||!keyRack||!game||!game.Local)return;
            if(game.hardware)game.hardware.Key(MillKeyAim);
            Tip(WagonReceipt);
            tipUntil=Time.unscaledTime+8;
        }
        internal bool InspectMillKey(bool use,out string hint)
        {
            hint=null;
            if(Progress.WagonKey||Ending||!keyRack)return false;
            var eye=transform.position;
            var delta=MillKeyAim-eye;
            if(delta.sqrMagnitude>2.55f*2.55f)return false;
            float t=Vector3.Dot(delta,transform.forward);
            if(t<=0||(delta-transform.forward*t).sqrMagnitude>.215f*.215f||!Clear(eye,MillKeyAim))return false;
            hint="Take key 06   ·   Amber wagon at the mill gate";
            if(use)game.Local.LiftMillKey();
            return true;
        }
        internal bool AcceptMillKey(ReachPlayer actor,out RoundState next)
        {
            next=Progress;
            if(next.WagonKey||Ending||!keyRack||!game||game.InCreation||!actor||actor.Seated||
               actor.Incapacitated||!actor.InWorld(game))return false;
            Vector3 eye=actor.transform.TransformPoint(0,1.681f,.124f);
            Vector3 d=MillKeyAim-eye;
            // Allow some head movement between the input and pose packets.
            if(d.sqrMagnitude>2.87f*2.87f||!Clear(eye,MillKeyAim)||
               Vector3.Dot(d.normalized,Quaternion.Euler(actor.Pitch,actor.Yaw,0)*Vector3.forward)<.58f)return false;
            next.FileWagonKey();
            return true;
        }
    }

    // The board stays on the wall after collection. Only the split ring, the
    // district tag and the ignition blade disappear. No new collision surfaces.
    internal sealed class MillKeyRack:MonoBehaviour
    {
        readonly List<Object> art=new();
        GameObject ring;
        internal Vector3 Aim=>transform.TransformPoint(.004f,-.036f,-.083f);
        internal void Show(bool present)
        {
            if(ring&&ring.activeSelf!=present)ring.SetActive(present);
        }
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        internal static MillKeyRack Install(Transform tape)
        {
            var hook=new GameObject("County fleet  /  key return"){hideFlags=HideFlags.DontSave};
            hook.transform.SetParent(tape,false);
            // Desk anchor is (-.510, .825, 3.076) in the tally office. The
            // lining finishes at 3.820. Clear the shift board and conduit.
            hook.transform.localPosition=P(1.84f,.765f,.744f);
            var rack=hook.AddComponent<MillKeyRack>();
            rack.Build();
            return rack;
        }
        Material Finish(string name,string hex,float metal,float gloss,string texture=null)
        {
            var m=new Material(Shader.Find("HDRP/Lit")){name="Fleet / "+name,hideFlags=HideFlags.DontSave};
            ColorUtility.TryParseHtmlString("#"+hex,out var tint);
            m.SetColor("_BaseColor",tint);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",gloss);
            if(texture!=null)m.SetTexture("_BaseColorMap",Resources.Load<Texture2D>("Creation/Neighbour/"+texture));
            HDMaterial.ValidateMaterial(m);art.Add(m);return m;
        }
        void Build()
        {
            var wood=Finish("Oiled block","D9BEA2",0,.38f,"Walnut");
            var dark=Finish("Black rubber","171A19",.09f,.25f);
            var brass=Finish("Polished key flats","DBAD68",.72f,.51f);
            var steel=Finish("Split ring","C6C8C3",.8f,.55f);
            var white=Finish("Enamel","E9DAB3",.11f,.34f);
            var amber=Finish("Safety tag","F87C16",.08f,.43f);
            var b=new NeighbourCraft();
            void Box(Material m,float x,float y,float z,float w,float h,float d,float bevel=0)
                =>b.Block(m,P(x,y,z),P(w,h,d),bevel);
            void Rivet(float x,float y,float z,float r)
            {
                b.Rod(steel,P(x,y,z),P(x,y,z-.0025f),r,10,r*.8f);
                Box(dark,x,y,z-.0027f,r*1.12f,r*.23f,.0006f);
            }
            Box(wood,0,0,-.014f,.426f,.326f,.028f,.004f);
            Box(dark,0,.11f,-.032f,.334f,.067f,.009f,.002f);
            Box(amber,0,.11f,-.0368f,.319f,.054f,.001f);
            // Raised, single-stroke FLEET lettering on enamel.
            const float u=.006f;
            void Stroke(int x,int y,int w,int h)
                =>Box(dark,(x+w*.5f-14)*u,.11f+(y+h*.5f-3.5f)*u,-.038f,w*u,h*u,.0015f);
            Stroke(0,0,1,7);Stroke(1,6,3,1);Stroke(1,3,2,1);
            Stroke(6,0,1,7);Stroke(7,0,3,1);
            foreach(int x in new[]{12,18}){
                Stroke(x,0,1,7);Stroke(x+1,6,3,1);Stroke(x+1,3,2,1);Stroke(x+1,0,3,1);
            }
            Stroke(23,6,5,1);Stroke(25,0,1,6);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Rivet(i*.193f,j*.144f,-.028f,.0055f);
            for(int i=-1;i<=1;i++){
                float x=i*.129f;
                Box(brass,x,.033f,-.032f,.034f,.056f,.008f,.002f);
                Rivet(x,.052f,-.036f,.004f);Rivet(x,.014f,-.036f,.004f);
                b.Rod(brass,P(x,.032f,-.035f),P(x,.022f,-.084f),.0046f,10);
                b.Rod(brass,P(x,.022f,-.084f),P(x,.036f,-.092f),.0048f,10);
                b.Rod(brass,P(x,.036f,-.09f),P(x,.036f,-.094f),.006f,12);
            }
            art.Add(b.Bake(transform,"Fleet backplate"));
            ring=new GameObject("Key ring  /  06"){hideFlags=HideFlags.DontSave};
            ring.transform.SetParent(transform,false);
            b=new NeighbourCraft();
            b.Loop(steel,P(0,.003f,-.073f),.020f,.0017f,26);
            b.Loop(steel,P(0,.003f,-.076f),.020f,.0015f,26);
            // Two separate objects on the ring, with an eyelet on the amber tag.
            Box(amber,-.022f,-.064f,-.074f,.058f,.104f,.008f,.003f);
            Box(dark,-.022f,-.065f,-.0784f,.049f,.069f,.001f);
            Box(white,-.022f,-.065f,-.0792f,.046f,.065f,.001f);
            b.Loop(brass,P(-.012f,-.02f,-.078f),.0049f,.0013f,12);
            for(int i=0;i<2;i++){
                float x=-.032f+.020f*i;
                Box(dark,x,-.051f,-.080f,.014f,.0033f,.001f);
                Box(dark,x,-.079f,-.080f,.014f,.0033f,.001f);
                Box(dark,x-.00575f,-.065f,-.080f,.003f,.026f,.001f);
                Box(dark,x+.00575f,-.072f,-.080f,.003f,.014f,.001f);
                if(i==0)Box(dark,x+.00575f,-.058f,-.080f,.003f,.014f,.001f);
                else Box(dark,x,-.065f,-.080f,.014f,.0033f,.001f);
            }
            Box(dark,.023f,-.032f,-.081f,.038f,.044f,.012f,.005f);
            Box(brass,.023f,-.051f,-.082f,.023f,.009f,.005f,.001f);
            Box(brass,.023f,-.082f,-.081f,.0104f,.059f,.005f,.001f);
            Box(dark,.021f,-.082f,-.0836f,.001f,.055f,.0006f);
            Box(steel,.024f,-.081f,-.0836f,.0014f,.056f,.0004f);
            for(int i=0;i<7;i++){
                float w=.002f+.0012f*((i*5+1)%4);
                Box(brass,.028f+w*.5f,-.062f-i*.0063f,-.081f,w,.0056f,.0048f,.0008f);
            }
            Box(steel,.023f,-.033f,-.087f,.022f,.014f,.001f);
            Box(dark,.023f,-.033f,-.0878f,.019f,.011f,.001f);
            b.Rod(steel,P(.015f,-.016f,-.077f),P(.015f,-.016f,-.088f),.0035f,12);
            art.Add(b.Bake(ring.transform,"Ignition key and number tag"));
        }
        void OnDestroy(){foreach(var item in art)if(item)Destroy(item);}
    }
}
