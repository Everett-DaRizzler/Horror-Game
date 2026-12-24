using UnityEngine;
using static Alder.Leaf;
using static Alder.NightBook;

namespace Alder
{
    // Paper records live on the shared round. Browsing, choices and photographs of
    // the street grid belong to this reader and do not move the other camera.
    public sealed partial class NightShift
    {
        static readonly Color India=new Color(.095f,.145f,.14f);
        static readonly Color Cover=new Color(.065f,.112f,.108f);
        static readonly Color LeafWhite=new Color(.959f,.917f,.795f);
        static readonly Color Red=new Color(.61f,.205f,.112f);
        static readonly Color Faint=new Color(.34f,.363f,.294f);
        static readonly Color Straw=new Color(.98f,.721f,.376f);
        static readonly Color Silver=new Color(.689f,.767f,.718f);
        GUIStyle type;

        static void Block(float x,float y,float w,float h,Color color){
            Color saved=GUI.color;GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=saved;
        }
        void Print(float x,float y,float w,float h,string text,int size,Color color,
                   bool bold=false,TextAnchor align=TextAnchor.MiddleLeft,bool wrap=false){
            type??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),clipping=TextClipping.Clip};
            type.fontSize=size;type.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            type.normal.textColor=color;type.wordWrap=wrap;type.alignment=align;
            GUI.Label(new Rect(x,y,w,h),text,type);
        }
        void Mid(float x,float y,float w,float h,string text,int size,Color ink,bool bold=false)
            =>Print(x,y,w,h,text,size,ink,bold,TextAnchor.MiddleCenter);
        void Sheet(float x,float y,float w,float h){
            Block(x+5,y+7,w,h,new Color(0,0,0,.32f));
            if(paper)GUI.DrawTexture(new Rect(x,y,w,h),paper);
            else Block(x,y,w,h,LeafWhite);
        }
        void Document(){
            var id=PageId;
            bool done=Progress.Done(id),ready=Progress.CanUse(id);
            bool choice=Options(id)>0&&!InJournal&&!done&&ready;
            bool last=Exit(id);
            bool sealedPage=!done&&!ready&&id!=ShelterSignal&&id!=PumpLog;
            var doc=Get(id);
            Block(10,14,902,611,new Color(0,0,0,.37f));
            Block(0,0,902,614,Cover);
            Block(26,19,600,505,new Color(.56f,.50f,.37f));
            Sheet(20,13,599,506);
            Block(598,42,40,24,new Color(.855f,.36f,.115f));
            Block(50,61,534,1,Faint);
            Print(51,22,531,39,doc.source.ToUpperInvariant(),15,Red,true);
            Print(49,73,534,51,doc.title,35,India,true);
            bool keyNearby=id==TallySlot&&!Progress.WagonKey&&!Ending;
            string body=sealedPage&&keyNearby?
                "The tape can wait. Look up on the wall above the three gauges. The key on the orange tag starts the amber wagon by the mill gate.\n\nCome back to the recorder after following the town clues.":
                sealedPage?"This is further along the search route. Come back here after the earlier clues.":doc.body;
            Print(51,139,535,222,body,20,India,false,TextAnchor.UpperLeft,true);
            Print(51,357,530,55,sealedPage?"Find the previous clues in order.":doc.footer,17,Red,true,TextAnchor.MiddleLeft,true);
            Block(51,417,534,1,Faint);
            Print(51,425,522,23,Place(id),15,Faint,true);
            string message=done&&keyNearby?"Key 06 hangs above the three gauges. Take the amber wagon up to North Spur Relay.":
                done&&id==ShelterNotice&&Progress.WagonKey?"Wagon key 06 collected. M shows where you parked.":
                done?Reward(id):!ready?Missing(id):InJournal?"Return here to examine the original.":Response;
            if(string.IsNullOrEmpty(message))message=choice?
                (last?"The second choice ends the search for everyone.":id==Tracing?"Check your flashlight.   /   F   toggles it with the page down.":"J   /   Compare with the other papers."):
                "Filed   /   J   to read this again";
            Print(51,448,532,55,message,17,done?India:Red,true,TextAnchor.MiddleLeft,true);

            Print(654,20,225,29,"ALDER REACH",16,Straw,true);
            Print(654,46,225,26,InJournal?"SHARED PAPERS":"IN THE FIELD",13,Silver,true);
            int k=0;
            for(int j=0;j<(int)Count;j++){
                var item=(Leaf)j;
                if(!Progress.Read(item)&&item!=id)continue;
                int y=81+20*k++;
                if(item==id)Block(644,y,243,21,Straw);
                if(!Progress.Done(item))Block(650,y+8,5,5,item==id?Red:Straw);
                Print(662,y,223,21,Get(item).title,15,item==id?India:LeafWhite,item==id);
            }
            if(Progress.SafeNote)Print(654,548,231,24,InJournal?"H    /    Hal's evidence":"Esc then H   /   Hal's evidence",14,Straw,true);
            Print(654,576,230,23,"M then Tab   /   Directory",14,Silver);
            if(choice){
                if(id==ShedDial){
                    for(int j=0;j<3;j++){
                        int x=23+86*j;
                        Block(x,538,78,47,j==Wheel?Straw:India);
                        Mid(x,538,78,47,(Answer/(j==0?100:j==1?10:1)%10).ToString(),30,j==Wheel?India:LeafWhite,true);
                    }
                    Print(307,539,310,45,"A / D   Wheel       W / S   Number",17,Straw,true);
                }else{
                    int total=Options(id);
                    for(int j=0;j<total;j++){
                        float x=22+600f*j/total,w=600f/total-5;
                        Block(x,535,w,40,j==Answer?Straw:India);
                        Mid(x,535,w,40,Choice(id,j),16,j==Answer?India:LeafWhite,true);
                    }
                }
                Print(24,582,601,23,(Options(id)>1?"A / D   Select        ":"")+"E   Confirm        J   Papers        Esc   Put down",15,Silver,true);
            }else{
                Print(30,535,600,34,InJournal?"A / D   Browse       J   Back       Esc   Close":"E   Put down        J   Papers        Esc   Close",18,Straw,true);
                Print(30,572,590,24,NextLead(),16,Silver,true);
            }
        }
        void FinalCard(float elapsed){
            bool radio=Progress.Ending==3,stop=Progress.Ending==1;
            if(radio&&elapsed<18.86f){
                string line=elapsed switch{
                    <.85f=>null,
                    <3.90f=>"Alder Reach search party, we have your location.",
                    <5.90f=>"Please remain where you are.",
                    <7.10f=>null,
                    <8.81f=>"Do not approach them.",
                    <11.65f=>"We've already recovered the search party.",
                    <12.45f=>null,
                    <13.2f=>"[ A branch snaps ]",
                    <15.4f=>"[ Footsteps running through the trees ]",
                    _=>null
                };
                if(line!=null){
                    Block(111,485,680,74,new Color(.008f,.015f,.013f,.89f));
                    Mid(118,490,666,22,elapsed<7.1f?"COUNTY DISPATCH":elapsed<11.65f?"SECOND VOICE":"OUTSIDE",14,Straw,true);
                    Mid(118,513,666,36,line,23,LeafWhite);
                }
                return;
            }
            if(elapsed<5.4f)return;
            Block(-3800,-3000,8500,6900,radio?Color.black:
                new Color(.008f,.014f,.015f,Mathf.SmoothStep(0,1,(elapsed-5.4f)*.62f)));
            if(radio){
                if(elapsed<21)return;
                Mid(0,245,902,35,"A L D E R   R E A C H",16,Straw,true);
                Mid(0,289,902,63,"The Imitation",45,LeafWhite,true);
            }else{
                if(elapsed<7)return;
                Block(113,165,52,3,Straw);
                Print(113,181,665,35,stop?"ROUTE 6     /     CALL BACK":"PUMP HOUSE     /     INTAKE",16,Straw,true);
                Print(110,221,685,61,stop?"All seats empty":"On this side",41,LeafWhite,true);
                Print(113,305,680,164,stop?
                    "The headlights stop. From the back seat, you hear your own voice asking the driver to wait.\n\n“I'm still out there. Can't you see me?”\n\nThe bus pulls away. You're still on the bench.":
                    "The pump winds down. Two taps and a scrape come up the pipe. You take your hand off the valve.\n\nIn the sudden quiet you hear wet fingers letting go of the back of your neck.",
                    22,Silver,false,TextAnchor.UpperLeft,true);
            }
            if(elapsed>ReleaseTime)Mid(0,505,902,30,"E    /    Stay in Alder Reach",16,Straw);
        }
        public bool Draw(float w,float h){
            if(!game.Local)return false;
            if(game.MapVisible&&!StreetMap)return false;
            if(!HoldingPage&&!game.MapVisible){
                string note=Time.unscaledTime<tipUntil?toast:
                    !Ending&&!Progress.Done(ShelterNotice)&&Clock<18?"Route 6  /  Read the orange search notice.   E   Read   M   Map":null;
                if(!string.IsNullOrEmpty(note)){
                    if(note==WagonReceipt){
                        float width=Mathf.Min(620,w-20),height=w<470?88:61;
                        Block((w-width)/2,h*.117f,width,height,Cover);
                        Print((w-width)/2+9,h*.117f,width-18,height,note,w<615?13:16,LeafWhite,true,TextAnchor.MiddleCenter,true);
                    }else{
                        float width=Mathf.Min(564,w-20);
                        Block((w-width)/2,h*.117f,width,37,Cover);
                        Mid((w-width)/2,h*.117f,width,37,note,w<615?13:16,LeafWhite);
                    }
                }
                if(!Ending&&!game.Local.Seated)
                    Block(w*.5f-1.5f,h*.5f-1.5f,3,3,new Color(1,.92f,.76f,.53f));
                return false;
            }
            if(!IsFinale)Block(0,0,w,h,new Color(.005f,.016f,.017f,.65f));
            var matrix=GUI.matrix;
            float scale=Mathf.Min(w/946f,h/666f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(w*.5f-451*scale,h*.5f-307*scale,0),Quaternion.identity,new Vector3(scale,scale,1));
            try{
                if(IsFinale)FinalCard(Clock-EndingAt);
                else if(game.MapVisible)DirectoryPage();
                else if(ReadingNeighbour)DrawNeighbours();
                else Document();
            }finally{GUI.matrix=matrix;}
            return true;
        }
    }
}
