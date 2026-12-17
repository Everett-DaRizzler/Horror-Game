using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static Alder.Leaf;
using static Alder.Kit;

namespace Alder
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class InvestigationBuilder
    {
        static Transform rack;
        static NightShift shift;
        static void Place(Leaf id,Vector3 point,float yaw,Vector3 feet,string kind,string heading,string imprint="",string detail="")
        {
            if(shift.sites[(int)id].anchor)throw new InvalidOperationException("Duplicate "+id);
            var anchor=new GameObject(NightBook.Place(id)+"   /   "+NightBook.Get(id).title);
            anchor.transform.SetParent(rack,false);
            anchor.transform.SetPositionAndRotation(point,Quaternion.Euler(0,yaw,0));
            bool device=kind=="window"||kind=="hooks"||kind=="dial"||kind=="punch"||kind=="slot";
            shift.sites[(int)id]=new TraceSite{id=id,anchor=anchor.transform,approach=feet,radius=device?.205f:.179f};
            EvidenceArt.Build(anchor,kind,heading,imprint,detail);
        }
        static Texture2D Pulp(){
            int w=768,h=662;
            var rng=new System.Random(171);
            var page=new Texture2D(w,h,TextureFormat.RGBA32,true){name="Night returns  /  pulp",wrapMode=TextureWrapMode.Clamp};
            Color dry=C("f4ebd6"),wet=C("bd9560");
            var pixels=new Color32[w*h];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                float g=(float)rng.NextDouble(),n=Mathf.PerlinNoise(.029f*x,.034f*y);
                float d=Mathf.Min(Mathf.Min(x,w-1-x),Mathf.Min(y,h-1-y));
                float tide=Mathf.Clamp01(1-d/(8+23*n));
                float stain=.05f*n+.29f*tide+.13f*Mathf.Exp(-.019f*(x+h-y));
                float fold=Mathf.Abs(y-h*.475f+Mathf.Sin(x*.01f)*.8f);
                Color px=Color.Lerp(dry,wet,stain)*(.962f+.049f*g-.064f*Mathf.Exp(-fold*.65f));
                px.a=1;pixels[x+w*y]=px;
            }
            page.SetPixels32(pixels);page.Apply(true,true);Save(page);
            return page;
        }
        public static void Build(Transform root)
        {
            rack=root;
            var game=UnityEngine.Object.FindAnyObjectByType<AlderGame>();
            if(game.GetComponent<NightShift>())throw new InvalidOperationException("A round already exists");
            shift=game.gameObject.AddComponent<NightShift>();
            try{
                shift.paper=Pulp();
                shift.homes=game.access.Where(a=>a.kind==AccessPoint.Kind.Lamp&&a.label.EndsWith(" sitting room"))
                    .OrderBy(a=>int.Parse(a.label.Split(' ')[0])).Select(a=>a.transform.parent).ToArray();
                if(shift.homes.Length!=41)throw new InvalidOperationException("Unexpected town plan");
                shift.sites=new TraceSite[(int)Count];
                void House(Leaf id,int number,bool bedroom,string kind,string heading,string mark,string detail){
                    var home=shift.homes[(number-105)/2];
                    var table=home.Cast<Transform>().Single(c=>c.name==(bedroom?"Bedroom / linen press":"Sitting room / sewn armrests and reading table"));
                    var spot=bedroom?V(.024f,1.047f,-.383f):V(.048f,.454f,-1.758f);
                    var feet=bedroom?(number==159?V(.44f,.012f,-1.336f):V(-.929f,.012f,-.798f)):V(.071f,.015f,-2.624f);
                    Place(id,table.TransformPoint(spot),table.eulerAngles.y,table.TransformPoint(feet),kind,heading,mark,detail);
                }
                House(WestLetter,153,false,"key","BELL","159","RIVER RD");
                House(BedtimeDrawing,159,true,"drawing","DAD","HOME","TURN INSIDE OUT");
                House(PaperWindow,159,false,"window","FOUR LITTLE WINDOWS","159","107 CEDAR");
                House(HookDrawer,107,false,"hooks","SPARE KEYS","107 CEDAR","111 CEDAR");
                House(StopTicket,111,true,"ticket","MILL EXTRA","2:20 AM","NOV 7 / 1996");
                House(ClockCards,111,false,"file","NIGHT CREW","HOME","WEST ROUND / NOV 7");
                House(EastChit,171,false,"letter","TOOL CHIT","149 CEDAR","PINE / MOON / AX");
                var shed=game.access.Single(a=>a.label=="149 Cedar Avenue shed").transform.parent.parent;
                // Bolt a short oak shelf to the pegboard above the vise, clear of the tools.
                Group("149 Cedar / keeper's shelf");
                var board=M("77533c","wood",.47f);
                var strap=M("314439","metal",.38f,.39f);
                var rivet=M("928361","metal",.46f,.72f);
                var saved=Kit.local;Kit.local=shed.localToWorldMatrix;
                Box(V(-.127f,1.401f,1.098f),V(.391f,.029f,.352f),board);
                Box(V(-.127f,1.399f,.921f),V(.394f,.018f,.005f),strap);
                foreach(float x in new[]{-.296f,.042f}){
                    Box(V(x,1.311f,1.261f),V(.03f,.226f,.012f),strap);
                    Box(V(x,1.38f,1.112f),V(.03f,.01f,.307f),strap);
                    Beam(V(x,1.221f,1.258f),V(x,1.376f,1.105f),.018f,.017f,strap);
                    foreach(float y in new[]{1.219f,1.348f})
                        Rod(V(x,y,1.257f),V(x,y,1.248f),.007f,rivet,8);
                }
                Flush(false);Kit.local=saved;
                Place(ShedDial,shed.TransformPoint(-.127f,1.416f,1.038f),shed.eulerAngles.y,
                    shed.TransformPoint(-.15f,.184f,-.068f),"dial","TOOL ROOM","No 149","AX 6 / PINE 4 / MOON 9");
                House(OutboundSheet,175,true,"form","RIDES OUT","MILL GATE","01:25 / 01:40 / 02:08");
                House(PlateEnvelopes,175,false,"file","RIDES BACK","CEDAR 20","THU / NOV 7");
                var truck=game.access[19].transform;
                if(!game.access[19].label.Contains("FN 384"))throw new InvalidOperationException("Missing truck");
                // The tag folds into the passenger sun visor with its printed face down.
                Place(VisorLetter,truck.TransformPoint(.415f,1.550f,.743f),truck.eulerAngles.y,
                    truck.TransformPoint(1.63f,.015f,.29f),"ticket","HAL","183 RIVER","FOR DEE");
                shift.sites[(int)VisorLetter].anchor.localRotation=truck.rotation*Quaternion.Euler(8,0,180);
                House(TracingNote,183,true,"letter","TIME SLIP","L. BELL","THU / 2:14 AM");
                House(Tracing,183,false,"tracing","CARBON","EAST","KEEP FLAT");
                House(DispatchFolio,167,false,"file","MILL EXTRA","SEAT BOOK","ONE TICKET LEFT");
                DispatchDesks();
                for(int i=0;i<shift.sites.Length;i++)if(!shift.sites[i].anchor)
                    throw new InvalidOperationException("Missing evidence at "+(Leaf)i);
                EditorUtility.SetDirty(shift);
                Builder.Status("Leave a light / 23 stations on 41-address street grid");
            }finally{rack=null;shift=null;}
        }
    }
}
