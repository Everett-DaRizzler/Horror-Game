using UnityEngine;
using UnityEngine.InputSystem;

namespace Alder
{
    // Optional evidence at the four storm cabinets. Only the reader owns these
    // annotations. They never call Offer, change the flood, or advance a gate.
    public sealed partial class CreationPassage
    {
        static readonly string[] caseNames={
            "The listening pipe","A fault in the silver","The missing side","Six empty beds"
        };
        static readonly string[] exhibitNames={
            "17 OCT 1968    /    Single lengths","19 OCT 1968    /    Joined lengths",
            "03 MAR 1981    /    First exposure","11 MAR 1981    /    Inverted negative",
            "07 NOV 1996    /    Office channel","11 NOV 1996    /    Field channel",
            "04 NOV 1996    /    Property return","09 NOV 1996    /    Night connections"
        };
        static readonly string[] examiner={
            "Match the return to its expected arrival. Mark all six replies.\n\nAdd the pipe delay to the tap time. An exact match is ON TIME.\n\nIron     + 2 seconds\nTin       + 5 seconds\nLime    + 9 seconds",
            "Two pipes carry each tap. Add both delays before comparing the reply. The clock rolls over at midnight.\n\nIron     + 2 seconds\nTin       + 5 seconds\nLime    + 9 seconds",
            "A silver seam reflected the six test strips. Each row of the print should be a left-to-right reversal of the original.\n\nExactly one square per row has changed. Mark it on the print.",
            "The second print was filed upside down. Reverse the row order AND the order of the squares in each row.\n\nFind the one altered square in each row of the print.",
            "The tape came off in six pieces. Give each a place from 1 to 6. Each number belongs to one piece.\n\nThe desk answers the phone first. Each question gets an immediate reply.",
            "This tape has no speech. The sounds overlap. Each cut ends with the same sound the next cut starts with.\n\nBegin with the truck arriving. Use all six cuts exactly once.",
            "Give each bed one object. Count from left to right.\n\nKeys lie immediately left of Boot.\n\nBell is two places left of Ring.\n\nCoat lies right of Ring.\n\nCap lies right of Keys.",
            "One line per bed. Count from left to right.\n\nMill and Well are three places apart. Hall and Well are two apart.\n\nBus is two places right of Mill.\n\nTower is immediately left of Pump. Pump is not last."
        };
        static readonly string[] examHint={
            "A tap on iron at 21:35:03 is due at 21:35:05. Compare the last column to that time.",
            "Tin with lime takes 14 seconds. A tap at 23:59:56 would be due at 00:00:10.",
            "Read from the outside edges inward. Compare the first square on the left with the last on the right.",
            "Compare the top print row with the bottom original, starting at opposite ends.",
            "The thread goes from the caller's location to the reel colour, then to the counter.",
            "A truck arrives twice. The first visit ends with keys. The second truck never came to a stop.",
            "The space between Bell and Ring rules out Keys, Boot and Coat. Put Cap there.",
            "Try beds 1, 2 and 3 for Mill. A fourth position would force Well into 1 and Hall into 3, leaving no pair for Tower and Pump."
        };
        static readonly string[] cable={"Iron","Tin","Lime","Tin","Iron","Lime","Tin + Iron","Lime + Tin","Iron + Lime","Tin + Iron","Iron + Lime","Tin + Lime"};
        static readonly int[] tapSec={3,9,13,17,28,37,20,28,32,40,46,56};
        static readonly int[] lagSec={2,5,9,5,2,9,7,14,11,7,11,14};
        static readonly int[] replySec={4,14,22,24,29,46,27,43,40,47,59,53};
        static readonly string[] timing={"EARLY","ON TIME","LATE"};
        static readonly int[] originals={0x1c,0x32,0x56,0x33,0x1c,0x2b,0x60,0x35,0x1b,0x6e,0x26,0x49};
        static readonly int[] blemish={4,0,3,6,2,1,2,5,1,0,4,6};
        static readonly string[] strips={
            "Mill    /    Blue. The label's torn. Which side do you need?",
            "Desk    /    Water district. Where are you calling from?",
            "Desk    /    Side B. What does the counter read?",
            "Mill    /    Tally office. Which reel should I put on?",
            "Mill    /    Seven. Do you want me to rewind it?",
            "Desk    /    Leave it there. I can hear you coming in.",
            "The bucket hits water. A child starts counting.",
            "A motor dies at the gate. A ring of keys hits gravel.",
            "A latch lifts. The well chain starts paying out.",
            "A child counts to five. A second truck roars past.",
            "The keys scrape across gravel. A latch lifts.",
            "A chain rattles through a pulley. A bucket hits water."
        };
        static readonly int[] cutNumbers={4,1,5,2,6,3,5,1,3,6,2,4};
        static readonly string[] tokens={"Bell","Boot","Coat","Keys","Ring","Cap","Mill","Pump","Hall","Well","Bus","Tower"};
        static readonly string[] bedTraces={
            "Three teeth in a row. Each has a root.",
            "A heel print has formed on the back of a hand.",
            "A hollow cast. It rings under water.",
            "Hair threads through a small brass eyelet.",
            "A band of mineral around a finger joint.",
            "A pocket of skin sewn up with white fibres.",
            "A thin bone hums when the aerial turns.",
            "A diaphragm pulses at forty strokes a minute.",
            "A mouth is chewing sawdust.",
            "It mouths the names on the evacuation list.",
            "Six teeth in the shape of seat springs.",
            "A voice counts the turns of a chain."
        };
        static readonly string[] memoTitle={
            "The minute we lost","The pinhole","The seventh take","The bed by the wall","The return address"
        };
        static readonly string[] provenance={
            "L. BELL    /    NIGHT EXCHANGE    /    19 OCT 1968",
            "LAB ENVELOPE    /    SILVER FAULT    /    11 MAR 1981",
            "COMPOSITE REEL    /    NORTH SPUR    /    11 NOV 1996",
            "H. MOSS    /    PENCIL ON A LAUNDRY TAG    /    12 NOV 1996",
            "UNDATED    /    COUNTY DISPATCH    /    SIDE B"
        };
        static readonly string[] statements={
            "I put my wedding ring against the tin at four seconds to midnight. The far end heard it three seconds before I struck.\n\nWe cut that length out. Inside was a little white hand wearing my ring. I felt its knuckles bend when I opened mine.\n\nI had the watchman choose the next time in secret. The hand tapped first. He came down the stairs to tell me he had changed his mind.",
            "We held a needle through each place the silver got wrong. Six beads of water bled out of the print. Under the lens every drop held a little black pupil.\n\nMy assistant went home with a patch over his left eye. I stayed to wash the trays.\n\nIn the last tray his reflection was still standing at the sink. It took its patch off to look at me.",
            "Office tape in the left ear. Field tape in the right. Match the little cough at the start of both.\n\nThe child finishes counting just as the counter hits seven. Slow the child's voice down and you can hear five different people, each saying one number.\n\nOn the blank leader, just before the first truck pulls up, all five ask in chorus which reel to put on.",
            "I counted five little stone tongues on the fourth. Tonight I pulled the cupboards away from the wall. There was space for one more bed.\n\nThe sixth had grown a throat around the wire to North Spur. When I whispered my name into it the other five sat up.\n\nI pinched the wire shut. One by one they lay down again. The last one pulled a blanket over me.",
            "DISPATCH    How many did you send?\n\nSPUR    Five. We have five back. The last one brought a tape.\n\nDISPATCH    Read me the return address.\n\nSPUR    There isn't one. Somebody drew a picture of this room.\n\n[The chair beside the operator creaks.]\n\nSPUR    In the picture I'm sitting on the other side."
        };

        sealed class Exhibit
        {
            // Zero is unmarked. Labels on all four instruments start at one.
            internal readonly int[] marks=new int[6];
            internal int row;
            internal bool complete,hint;
            internal string feedback;
        }
        readonly Exhibit[] exhibits=new Exhibit[8];
        int sheet=-1,memo=-1;
        int seals;
        internal bool ArchiveVisible=>sheet>=0;
        internal void CloseArchive(){sheet=memo=-1;}
        internal void ResetArchive(){
            CloseArchive();
            seals=0;
            System.Array.Clear(exhibits,0,8);
        }
        bool SealedCase(int c)=>exhibits[c*2+1]?.complete==true;
        internal string ArchivePrompt(int i){
            int c=i&3;
            return (SealedCase(c)?"Review":"Investigate")+"   /   "+caseNames[c]+"     ·     Optional";
        }
        internal void OpenArchive(int i){
            int c=i&3;
            sheet=c*2;
            if(exhibits[sheet]?.complete==true)sheet++;
            exhibits[sheet]??=new Exhibit();
            memo=SealedCase(c)?c:-1;
        }

        static bool OriginalCell(int page,int r,int c)=>(originals[6*(page-2)+r]&(64>>c))!=0;
        static bool PrintCell(int page,int r,int c)
            => OriginalCell(page,page==3?5-r:r,6-c)^(blemish[6*(page-2)+r]==c);
        static int AnswerCount(int page)=>page<2?3:page<4?7:6;
        static bool Consistent(int page,int[] a)
        {
            if(page<2){
                for(int r=0;r<6;r++){
                    int n=page*6+r;
                    int difference=replySec[n]-tapSec[n]-lagSec[n];
                    if(a[r]!=(difference<0?1:difference==0?2:3))return false;
                }
                return true;
            }
            if(page<4){
                for(int r=0;r<6;r++){
                    int c=a[r]-1;
                    if(c<0||c>=7||PrintCell(page,r,c)==OriginalCell(page,page==3?5-r:r,6-c))return false;
                }
                return true;
            }
            int used=0;
            for(int r=0;r<6;r++){
                if(a[r]<1||a[r]>6||(used&(1<<a[r]))!=0)return false;
                used|=1<<a[r];
                if(page<6&&a[r]!=cutNumbers[6*(page-4)+r])return false;
            }
            if(page<6)return true;
            // Test the actual statements about the occupants, in printed order.
            int Bed(int token)=>System.Array.IndexOf(a,token)+1;
            if(page==6){
                int bell=Bed(1),boot=Bed(2),coat=Bed(3),keys=Bed(4),ring=Bed(5),cap=Bed(6);
                return keys+1==boot&&ring==bell+2&&coat>ring&&cap>keys;
            }else{
                int mill=Bed(1),pump=Bed(2),hall=Bed(3),well=Bed(4),bus=Bed(5),tower=Bed(6);
                return Mathf.Abs(mill-well)==3&&Mathf.Abs(hall-well)==2&&bus==mill+2&&tower+1==pump&&pump!=6;
            }
        }

        void FileExhibit()
        {
            var x=exhibits[sheet];
            if(!x.complete){
                int first=System.Array.IndexOf(x.marks,0);
                if(first>=0){x.feedback="Mark all six rows before filing this sheet.";x.row=first;return;}
                if(sheet>=4){
                    for(int i=0;i<6;i++)if(System.Array.IndexOf(x.marks,x.marks[i])!=i){
                        x.feedback="A mark is repeated. Use each choice exactly once.";x.row=i;return;
                    }
                }
                if(!Consistent(sheet,x.marks)){
                    x.feedback="The evidence disagrees. H opens a margin note.";return;
                }
                x.complete=true;
                if(sheet%2==1)seals++;
            }
            Sound(3);
            if(sheet%2==0){sheet++;exhibits[sheet]??=new Exhibit();}
            else memo=sheet/2;
        }
        void BrowseMemo(int direction)
        {
            int next=memo;
            do next=(next+5+direction)%5;
            while(next==4?seals!=4:!SealedCase(next));
            memo=next;
        }
        internal void ArchiveKeys(Keyboard k)
        {
            if(!ArchiveVisible||k==null)return;
            int dx=(k.dKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame?1:0)-
                   (k.aKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame?1:0);
            int dy=(k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame?1:0)-
                   (k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame?1:0);
            bool file=k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame;
            if(memo>=0){
                if(dx!=0)BrowseMemo(dx);
                if(file){
                    if(memo<4)sheet=2*memo;
                    else sheet=2*(sheet/2);
                    memo=-1;
                }
                return;
            }
            var x=exhibits[sheet];
            if(k.hKey.wasPressedThisFrame)x.hint=!x.hint;
            if(x.complete){if(file)FileExhibit();return;}
            x.row=(x.row+6+dy)%6;
            if(k.rKey.wasPressedThisFrame){
                System.Array.Clear(x.marks,0,6);
                x.row=0;x.feedback=null;
            }else if(k.backspaceKey.wasPressedThisFrame){x.marks[x.row]=0;x.feedback=null;}
            else if(dx!=0){
                int n=AnswerCount(sheet);
                int old=x.marks[x.row];
                x.marks[x.row]=old==0?(dx>0?1:n):1+(old-1+n+dx)%n;
                x.feedback=null;Sound(4);
            }
            if(file)FileExhibit();
        }
        static string Stamp(int page,int s){
            return (page==0?"21:35:":s<60?"23:59:":"00:00:")+(s%60).ToString("00");
        }
        void EvidenceLine(int row,int y,int mark,bool active)
        {
            int id=6*(sheet%2)+row;
            var color=active?Brass:Chalk;
            Quad(34,y,663,62,active?Plate:Off);
            if(active)Quad(34,y,4,62,Brass);
            Label(42,y,46,62,(row+1).ToString("00"),16,active?Brass:Patina,true,true);
            string text=mark==0?"—":mark.ToString();
            switch(sheet/2){
                case 0:
                    Label(104,y,121,62,cable[id],18,Chalk);
                    Label(230,y,130,62,Stamp(sheet,tapSec[id]),20,Chalk,true);
                    Label(371,y,130,62,Stamp(sheet,replySec[id]),20,Chalk,true);
                    if(mark>0)text=timing[mark-1];break;
                case 1:
                    for(int col=0;col<7;col++){
                        int x=104+33*col,z=x+250;
                        Quad(x,y+17,27,27,Soft);
                        Quad(x+2,y+19,23,23,OriginalCell(sheet,row,col)?Chalk:Off);
                        if(mark==col+1)Quad(z-3,y+14,33,33,Brass);
                        Quad(z,y+17,27,27,Soft);
                        Quad(z+2,y+19,23,23,PrintCell(sheet,row,col)?Chalk:Off);
                        if(mark==col+1)Quad(z+10,y+50,7,5,Brass);
                    }
                    if(mark>0)text="Col "+mark;break;
                case 2:
                    Label(102,y+1,468,60,strips[id],17,Chalk);break;
                case 3:
                    Label(102,y+1,431,60,bedTraces[id],17,Chalk);
                    if(mark>0)text=tokens[(sheet-6)*6+mark-1];break;
            }
            int start=sheet<2?534:sheet<6?590:551;
            Label(start,y,690-start,62,text,19,color,true,true);
        }
        void DrawArchive()
        {
            if(!ArchiveVisible)return;
            if(memo>=0){DrawMemo();return;}
            var x=exhibits[sheet];
            Label(34,78,629,51,caseNames[sheet/2],29,Chalk,false,true);
            Label(710,78,402,51,exhibitNames[sheet],17,Patina,false,true);
            if(sheet<2){
                Label(104,138,120,33,"PIPE",15,Soft);
                Label(230,138,130,33,"TAP",15,Soft,true);
                Label(371,138,130,33,"RETURN",15,Soft,true);
                Label(534,138,156,33,"ARRIVAL",15,Soft,true);
            }else{
                Label(104,138,250,33,sheet<4?"ORIGINAL":sheet<6?"LOOSE CUTS":"BED    /    GROWTH",15,Soft);
                if(sheet<4)Label(354,138,225,33,"PRINT",15,Soft);
                Label(567,138,133,33,sheet<4?"FAULT":sheet<6?"ORDER":sheet==6?"OBJECT":"LINE",15,Soft,true);
            }
            for(int i=0;i<6;i++)EvidenceLine(i,177+i*69,x.marks[i],!x.complete&&x.row==i);
            Quad(710,139,396,447,Off);
            Label(732,146,360,41,"EXHIBIT   "+(1+sheet%2)+" / 2      ·      "+seals+" OF 4 FILES",16,Brass,false,true);
            Quad(732,188,349,1,Plate);
            Label(732,194,347,260,examiner[sheet],18,Chalk);
            Quad(732,457,349,1,Plate);
            string tip=x.hint?examHint[sheet]:sheet==6?"Property    /    Bell, Boot, Coat, Keys, Ring, Cap":
                sheet==7?"Lines    /    Mill, Pump, Hall, Well, Bus, Tower":"H    /    Read the examiner's margin note.";
            Label(732,464,350,116,tip,17,x.hint?Brass:Soft);
            Label(35,591,1067,42,x.complete?"Exhibit verified. E continues to the next page.":
                x.feedback??"Your notes stay here for this round. The storm grate operates independently.",17,x.feedback!=null&&!x.complete?Brass:Soft);
            Quad(34,639,1072,1,Plate);
            Label(35,643,1074,56,x.complete?"E   Next     H   Margin note      Esc   Leave":
                "W / S   Row     A / D   Mark     E   File     H   Hint     Backspace   Erase     R   Clear sheet     Esc   Leave",17,Chalk,false,true);
        }
        void DrawMemo()
        {
            Label(34,81,735,50,memoTitle[memo],28,Chalk,false,true);
            Label(781,81,323,50,"RECOVERED    /    "+seals+" OF 4 FILES",16,Patina,false,true);
            Quad(35,147,695,461,Off);
            Quad(35,147,4,461,Brass);
            Label(69,162,630,54,provenance[memo],16,Brass,false,true);
            Quad(69,222,625,1,Plate);
            Label(69,235,626,345,statements[memo],20,Chalk);
            for(int i=0;i<5;i++){
                int y=150+75*i;
                bool found=i<4?SealedCase(i):seals==4;
                Quad(758,y,345,65,i==memo?Plate:Off);
                Label(767,y,50,65,(1+i).ToString("00"),16,i==memo?Brass:Soft,true,true);
                Label(829,y,268,65,found?memoTitle[i]:i==4?"Unlabelled reel":caseNames[i],18,
                      i==memo?Brass:found?Chalk:Soft,false,found);
            }
            Label(759,532,348,78,seals==4?"All four files match. The fifth transcript is ready.":"Recover all four files to read the reverse-side transcript.",17,Soft);
            Quad(34,639,1072,1,Plate);
            Label(35,643,1074,56,"A / D   Browse recovered files      E   Review exhibits      Esc   Leave",18,Chalk,false,true);
        }
    }
}
