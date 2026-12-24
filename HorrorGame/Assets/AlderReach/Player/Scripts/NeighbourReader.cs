using UnityEngine;

namespace Alder
{
    // The case file and its photos use NightReader's existing paper, type and
    // 902 by 614 frame. No world input passes through while the file is open.
    public sealed partial class NightShift
    {
        static string LogDate(int i)=>"November "+(i+1)+", 1996";
        static string FieldLog(int i)=>i switch
        {
            0=>"The well is my worst nightmare coming true.\n\nI tied the bucket to the crank with a bowline. This morning it was on my back steps, full to the brim.\n\nThe rope is still hanging there. It has a pulse.",
            1=>"The sounds carry throughout the night.\n\nI took a chair out there at two. Every time I shifted my weight, the springs in another chair gave a little squeak below me.\n\nMine is made of wood.",
            2=>"Maybe it's all just in my head.\n\nI left the recorder on the stones and slept in the truck. Nothing on the tape but the rain and my voice saying, very quietly, \"Give me another try.\"",
            3=>"I think I'm seeing visions. Something just crawled out of there!\n\nIt went across the yard on its hands, stopped under my window and got up.\n\nIt favors the same knee I do.",
            4=>"I need to get out of here.\n\nFollowed it as far as Fern Creek. Took the film to Easton myself. There are four good prints.\n\nThe girl at the counter asked who took the last one.",
            _=>"Maybe the answers lie within the well.\n\nThere's a wind coming up from under the stones. It smells of river mud.\n\nSomeone down there is turning a page."
        };
        static string OnTheBack(int i)=>i switch
        {
            0=>"It stood above me on the cut bank. The head tipped when I tilted the camera.",
            1=>"Same stump. It had crossed the slope in the time it took me to wind the film.",
            2=>"Yellow trail blaze. This one put its hands beside its ears. I could hear the shutter echo.",
            _=>"I dropped the camera at the bridge. I never took this photograph."
        };

        void EvidencePhoto(string texture,float x,float y,float w,float h)
        {
            var image=cabinet?cabinet.Print(texture):null;
            if(image)GUI.DrawTexture(new Rect(x,y,w,h),image);
        }
        void OlivePanel()
        {
            Block(8,10,902,614,new Color(0,0,0,.34f));
            Block(0,0,902,614,Cover);
            Block(19,22,3,515,new Color(.27f,.32f,.26f));
            Block(26,22,1,515,new Color(.23f,.28f,.22f));
            for(int i=0;i<50;i++)Block(8,10+i*12,2,5,new Color(.48f,.45f,.34f));
            Block(30,550,846,1,Faint);
        }
        void DrawNeighbours()
        {
            OlivePanel();
            int page=neighbourPage;
            if(page==DialView){DrawCombination();return;}
            if(page>=FirstPhoto)DrawPhotograph(page-FirstPhoto);
            else if(page>=FirstEntry)DrawDiary(page-FirstEntry);
            else if(page==IndexCard)DrawKey();
            else DrawPaper(page);
            if(refusal!=null){
                Mid(25,555,854,44,refusal,18,Straw,true);
                return;
            }
            Print(38,555,435,45,"A / D    Turn pages",17,Silver,true);
            string right=returnPage==DialView?"H    Back to safe":
                (page>=Reports&&page<IndexCard-1)||(page>=IndexCard&&page<LastPhoto)
                    ?"E    Next page      Esc    Put away":"E    Put away";
            Print(435,555,432,45,right,17,Straw,true,TextAnchor.MiddleRight);
        }
        void DrawPaper(int page)
        {
            bool wall=page==Writing,first=page==Address;
            string location=wall?"157  RIVER ROAD":first?"171  RIVER ROAD":"173  RIVER ROAD";
            string label=wall?"Beside the coat hooks":first?"The nightstand":"The coffee table";
            string detail=wall?"The paper is chewed up where the chalk has gone over the same strokes, again and again.":
                first?"Two neighbors, two parts of the combination. Keep the addresses in the order shown.":
                "Three carbon copies. Only one figure on each has been circled by hand. Read them in sheet order.";
            string footer=wall?"First three digits. Read from left to right.":first?"Take all six digits back to the bedroom safe here.":
                "Sheet "+(page-1)+" of 3     /     Last three digits";
            if(wall){
                Sheet(39,65,483,392);
                EvidencePhoto("Hand",47,101,467,265);
                Mid(65,375,432,54,"No one knew him better than I",19,India,true);
            }else{
                Sheet(70,22,394,504);
                Sheet(60,16,394,504);
                EvidencePhoto(first?"Address":"Slip"+(page-1),60,16,394,504);
                Block(453,39,24,18,new Color(.831f,.366f,.129f));
            }
            Print(545,42,335,52,location,22,Straw,true);
            Block(545,101,299,1,Faint);
            Print(545,110,330,62,label,23,LeafWhite,true);
            Print(545,186,303,143,detail,19,Silver,false,TextAnchor.UpperLeft,true);
            Print(545,325,303,84,footer,18,Straw,true,TextAnchor.MiddleLeft,true);
            Print(545,444,310,71,"H   /   Review Hal's evidence from the field or the safe.",16,Silver,false,TextAnchor.MiddleLeft,true);
        }
        void DrawKey()
        {
            Sheet(48,28,530,484);
            Print(85,53,470,34,"171 RIVER ROAD     /     SAFE CONTENTS",16,Red,true);
            Block(85,101,452,1,Faint);
            Print(85,109,451,69,"The shed key",33,India,true);
            Print(85,189,449,163,
                "A brass key on a split ring. The paper tag has been dipped in wax to keep the ink from running.\n\nTwo more things inside the safe. A field journal and four small prints from a roll of film.",
                19,India,false,TextAnchor.UpperLeft,true);
            Block(85,365,452,1,Faint);
            Print(85,375,442,103,"Use the key at 149 Cedar Avenue. The shed faces River Road. Set the box to 317.\n\nE opens Hal's journal.",18,Red,true,TextAnchor.MiddleLeft,true);
            Block(609,66,251,175,new Color(.024f,.036f,.031f));
            EvidencePhoto("KeyTag",603,61,250,172);
            Print(609,273,246,46,"Filed for everyone",19,Straw,true);
            Print(609,327,247,170,
                "H   /   Review the evidence.\n\nEsc, then M   /   Follow the main lead.",17,Silver,false,TextAnchor.UpperLeft,true);
        }
        void DrawDiary(int page)
        {
            // The dates are on separate leaves. Earlier text never leaks into
            // the photographic section or depends on the clock of a teammate.
            Block(42,31,791,491,new Color(.139f,.080f,.052f));
            Sheet(69,28,573,478);
            Sheet(66,24,572,477);
            Block(89,30,1,463,new Color(.48f,.27f,.2f,.4f));
            Print(117,43,466,51,LogDate(page),29,India,true);
            Print(470,48,131,43,"H   /   "+(page+1)+"  OF  6",15,Red,true,TextAnchor.MiddleRight);
            Block(117,100,478,1,Faint);
            Print(117,124,478,346,FieldLog(page),23,India,false,TextAnchor.UpperLeft,true);
            for(int i=0;i<6;i++){
                int y=55+i*39;
                if(page==i)Block(639,y,186,36,Straw);
                Print(656,y,156,36,"NOV   0"+(i+1),16,i==page?Cover:LeafWhite,true);
            }
            Block(666,319,136,99,LeafWhite);
            EvidencePhoto("Negative1",671,324,126,90);
            Mid(647,426,180,51,"4 PRINTS",16,LeafWhite,true);
        }
        void DrawPhotograph(int index)
        {
            Block(51,31,654,511,new Color(0,0,0,.44f));
            Block(45,24,654,510,LeafWhite);
            EvidencePhoto("Negative"+(index+1),53,32,638,456);
            Print(62,491,499,39,index<2?"Cut bank  /  Fern Creek":"The footbridge  /  Fern Creek",19,India,true);
            Print(557,491,122,39,"05 NOV 96",16,Red,true,TextAnchor.MiddleRight);
            Print(723,44,159,39,"PRINT   0"+(index+1)+" / 04",16,Straw,true);
            Block(723,91,136,1,Faint);
            Print(723,108,160,65,"Pencil on the back",16,Silver,false,TextAnchor.UpperLeft,true);
            Print(723,174,146,341,OnTheBack(index),18,LeafWhite,false,TextAnchor.UpperLeft,true);
        }
        void DrawCombination()
        {
            var deep=new Color(.026f,.04f,.042f);
            var satin=new Color(.58f,.477f,.312f);
            Print(47,29,517,61,"Hal's bedroom safe",32,LeafWhite,true);
            Print(598,39,251,49,"171   RIVER ROAD",16,Straw,true,TextAnchor.MiddleRight);
            Block(49,106,797,1,Faint);
            Block(57,153,776,225,deep);
            Block(64,159,762,213,satin);
            Block(69,164,752,203,Cover);
            Block(75,170,740,191,deep);
            for(int i=0;i<6;i++){
                int x=94+114*i+(i>=3?39:0),n=Figure(i);
                bool focus=selectedWheel==i;
                Block(x-4,187,101,157,focus?Straw:Faint);
                Block(x,191,93,149,India);
                Mid(x,192,93,37,((n+1)%10).ToString(),24,Silver);
                Block(x,228,93,76,focus?Straw:LeafWhite);
                Mid(x,228,93,76,n.ToString(),52,Cover,true);
                Mid(x,304,93,35,((n+9)%10).ToString(),24,Silver);
            }
            Mid(47,385,798,52,refusal??(checkBy>0?"Checking the latch…":
                !Progress.SafeWall||!Progress.SafePapers?"Read the nightstand note and inspect both houses first.":"Left to right   /   Wall first, then the three circles"),20,Straw,true);
            Mid(48,442,799,37,"Type six digits or use A / D to select a wheel and W / S to turn it.",18,LeafWhite);
            Mid(48,485,799,37,"H   /   Compare the papers without moving the wheels",17,Silver);
            Print(45,556,391,44,"Esc   /   Stand back",17,Silver,true);
            Print(482,556,368,44,"E   /   Try the handle",17,Straw,true,TextAnchor.MiddleRight);
        }
    }
}
