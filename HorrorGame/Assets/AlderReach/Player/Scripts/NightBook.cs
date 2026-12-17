using System;
using Unity.Netcode;
using static Alder.Leaf;

namespace Alder
{
    // These numbers are shared by scene anchors, the journal and the wire format.
    public enum Leaf : byte
    {
        ShelterNotice, MarketRota, WestLetter, BedtimeDrawing, PaperWindow, HookDrawer,
        StopTicket, ClockCards, EastChit, ShedDial, OutboundSheet, PlateEnvelopes, VisorLetter,
        TracingNote, Tracing, DispatchFolio, ShelterSignal, TallySlot, HallRegister, LookoutLog,
        RelayTranscript, PumpLog, RangerReport, Count
    }

    public struct RoundState : INetworkSerializable, IEquatable<RoundState>
    {
        public uint seen, solved;
        public float closedAt;
        public int Ending=>Done(ShelterSignal)?1:Done(TallySlot)?2:0;
        public bool Read(Leaf i)=>(seen&(1u<<(int)i))!=0;
        public bool Done(Leaf i)=>(solved&(1u<<(int)i))!=0;
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref seen);s.SerializeValue(ref solved);s.SerializeValue(ref closedAt);
        }
        public bool Equals(RoundState other)=>seen==other.seen&&solved==other.solved&&closedAt==other.closedAt;
        public bool CanUse(Leaf i)=>i switch{
            BedtimeDrawing=>Done(WestLetter), PaperWindow=>Done(BedtimeDrawing),
            HookDrawer=>Done(PaperWindow), StopTicket=>Done(HookDrawer), ClockCards=>Done(StopTicket),
            ShedDial=>Done(EastChit), OutboundSheet=>Done(ShedDial), PlateEnvelopes=>Done(OutboundSheet),
            VisorLetter=>Done(PlateEnvelopes), TracingNote=>Done(VisorLetter), Tracing=>Done(TracingNote),
            DispatchFolio=>Done(StopTicket)&&Done(ClockCards)&&Done(TracingNote)&&Done(Tracing),
            ShelterSignal or TallySlot=>Done(DispatchFolio)&&Ending==0, _=>i<Count
        };
        // Read is always recoverable. A failed attempt never consumes the page, tag or key.
        public void Record(Leaf i,int answer,int lights,bool torch){
            if(i>=Count || Ending!=0 || Done(i))return;
            seen|=1u<<(int)i;
            if(!CanUse(i))return;
            bool pass=i switch{
                PaperWindow=>answer==0 && lights==10, // bit order starts at sitting room
                HookDrawer=>answer==2,ClockCards=>answer==1,ShedDial=>answer==496,
                PlateEnvelopes=>answer==0,Tracing=>answer==0&&torch,
                DispatchFolio=>answer==1,ShelterSignal or TallySlot=>answer==1,
                _=>answer==NightBook.ReadOnly
            };
            if(pass)solved|=1u<<(int)i;
        }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class NightBook
    {
        public const int ReadOnly=-1;
        public sealed class Page{
            public string title,source,body,footer;
        }
        static readonly Page[] pages=new Page[(int)Count];
        static readonly string[] place={
            "Route 6  /  shelter","Alder Market  /  checkout","153 River  /  sitting room",
            "159 River  /  bedroom","159 River  /  sitting room","107 Cedar  /  sitting room",
            "111 Cedar  /  bedroom","111 Cedar  /  sitting room","171 River  /  sitting room",
            "149 Cedar  /  shed","175 River  /  bedroom","175 River  /  sitting room",
            "Cedar 20  /  FN 384","183 River  /  bedroom","183 River  /  sitting room",
            "167 River  /  sitting room","Route 6  /  shelter","Mill  /  tally office",
            "Community Hall","Hemlock Lookout","North Spur Relay","Pump House","Ranger Office"
        };
        static NightBook(){
            Write();
            for(int i=0;i<(int)Count;i++)if(pages[i]==null)throw new InvalidOperationException("Missing "+(Leaf)i);
        }
        static void Note(Leaf id,string title,string from,string body,string footer=""){
            if(pages[(int)id]!=null)throw new InvalidOperationException("Duplicate "+id);
            pages[(int)id]=new Page{title=title,source=from,body=body,footer=footer};
        }
        public static Page Get(Leaf id)=>pages[(int)id];
        public static string Place(Leaf id)=>place[(int)id];
        public static int Options(Leaf id)=>id switch{
            HookDrawer or ClockCards or PlateEnvelopes or DispatchFolio=>3,
            TallySlot or ShelterSignal=>2,PaperWindow or Tracing or ShedDial=>1,_=>0
        };
        public static string Choice(Leaf id,int n)=>id switch{
            HookDrawer=>n==0?"One hole, one notch":n==1?"Two holes, two notches":"Two holes, one notch",
            ClockCards=>n==0?"Ira Cole   /   2:33":n==1?"Mae Bell   /   2:14":"Jo Park   /   2:21",
            PlateEnvelopes=>n==0?"FN 384":n==1?"FN 348":"FM 384",
            DispatchFolio=>n==0?"Seat 07":n==1?"Seat 14":"Seat 13",
            ShelterSignal=>n==0?"Keep the ticket":"Signal the last pickup",
            TallySlot=>n==0?"Keep the ticket":"Close the round",
            PaperWindow=>"Check the four windows",Tracing=>"Look through the sheet",
            _=>""
        };
        public static string Missing(Leaf id)=>id switch{
            HookDrawer=>"A brass tag fits here. Check the paper house at 159 River.",
            PaperWindow=>"Something has been torn from the back. Try the bedroom at 159.",
            ClockCards=>"Which bus? Look in the bedroom for its departure time.",
            ShedDial=>"A tool chit goes with this box. The other copy went to 171 River.",
            PlateEnvelopes=>"Find the outbound sheet in the bedroom here at 175.",
            Tracing=>"The backing is stuck fast. Try the bedroom at 183.",
            DispatchFolio=>"Missing the west carbon. Check 111 Cedar. The west round starts at 153 River.",
            ShelterSignal or TallySlot=>"An empty ticket guide. The last ticket is issued at 167 River.",
            _=>"The paperwork is incomplete."
        };
        public static string Wrong(Leaf id)=>id switch{
            PaperWindow=>"The windows don't match. Set the four room switches as in the drawing.",
            HookDrawer=>"The tag slips free. Check the holes and the edge separately.",
            ClockCards=>"That punch is too late. Find the time before the extra run.",
            ShedDial=>"The clasp stays put. Read the symbols in the order on the chit.",
            PlateEnvelopes=>"One mark is off. Compare both letters and all three numbers.",
            Tracing=>"Too dim. Close the page, turn on the flashlight with F and aim at the sheet.",
            DispatchFolio=>"The carbon marks do not line up. Compare the seat numbers.",
            _=>""
        };
        public static string Reward(Leaf id)=>id switch{
            WestLetter=>"Spare house key   /   159 River",
            PaperWindow=>"Brass tag   /   two holes, one notch   /   107 Cedar",
            HookDrawer=>"Caretaker’s key   /   111 Cedar",
            ClockCards=>"West carbon   /   Cole 07   ·   Bell, M. 14   ·   Park 12",
            ShedDial=>"House key inside the box   /   175 River",
            PlateEnvelopes=>"Ignition key   /   Cedar 20   ·   FN 384   /   behind 149 Cedar",
            VisorLetter=>"Key tucked inside the visor   /   183 River",
            Tracing=>"East carbon   /   Moss 08   ·   Kent 13   ·   Bell, L. 14     +     Key 167 River",
            DispatchFolio=>"Last ticket   /   Route 6 shelter or mill tally office",
            _=>""
        };
    }
}