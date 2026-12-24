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

    public partial struct RoundState : INetworkSerializable, IEquatable<RoundState>
    {
        public uint seen, solved;
        // 0..22 are page IDs and 23..26 belong to the bedroom safe.
        // The office key travels with the party without advancing a lead.
        const uint Ignition=1u<<27;
        public bool WagonKey=>(solved&Ignition)!=0;
        internal void FileWagonKey(){solved|=Ignition;}
        public float closedAt;
        public int Ending=>Done(ShelterSignal)?1:Done(PumpLog)?2:Done(RelayTranscript)?3:0;
        // The enum order is fixed by the baked scene. Only the first sixteen are consecutive leads.
        public Leaf Lead{
            get{
                if(Ending!=0)return Count;
                for(Leaf i=ShelterNotice;i<=DispatchFolio;i++)if(!Done(i))return i;
                return Done(TallySlot)?RelayTranscript:TallySlot;
            }
        }
        public bool Read(Leaf i)=>i<Count&&(seen&(1u<<(int)i))!=0;
        public bool Done(Leaf i)=>i<Count&&(solved&(1u<<(int)i))!=0;
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref seen);s.SerializeValue(ref solved);s.SerializeValue(ref closedAt);
        }
        public bool Equals(RoundState other)=>seen==other.seen&&solved==other.solved&&closedAt==other.closedAt;
        public bool CanUse(Leaf i)=>Ending==0 && (i switch{
            HallRegister or LookoutLog or RangerReport=>true,
            ShedDial=>SafeSolved&&(Done(i)||i==Lead),
            ShelterSignal=>Done(TallySlot)&&Done(HallRegister)&&Done(LookoutLog),
            PumpLog=>Done(TallySlot)&&Done(RangerReport),
            _=>i<Count&&(Done(i)||i==Lead)
        });
        // Read is always recoverable. A failed attempt never consumes the page, tag or key.
        public void Record(Leaf i,int answer,int lights,bool torch){
            if(i>=Count || Ending!=0 || Done(i))return;
            seen|=1u<<(int)i;
            if(!CanUse(i))return;
            bool pass=i switch{
                PaperWindow=>answer==0 && lights==10, // bit order starts at sitting room
                TallySlot or HookDrawer=>answer==2,ClockCards=>answer==1,ShedDial=>answer==317,
                PlateEnvelopes=>answer==0,Tracing=>answer==0&&torch,
                DispatchFolio=>answer==1,ShelterSignal or PumpLog or RelayTranscript=>answer==1,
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
            TallySlot or HookDrawer or ClockCards or PlateEnvelopes or DispatchFolio=>3,
            RelayTranscript or PumpLog or ShelterSignal=>2,PaperWindow or Tracing or ShedDial=>1,_=>0
        };
        public static bool Exit(Leaf id)=>id is ShelterSignal or PumpLog or RelayTranscript;
        public static string Choice(Leaf id,int n)=>id switch{
            TallySlot=>n==0?"Spool 1":n==1?"Spool 4":"Spool 7",
            HookDrawer=>n==0?"One tap":n==1?"Three slow taps":"Two taps and a scrape",
            ClockCards=>n==0?"Jo Park":n==1?"Len Bell":"Ruth Pike",
            PlateEnvelopes=>n==0?"FN 384":n==1?"FN 348":"FM 384",
            DispatchFolio=>n==0?"The mill crew":n==1?"Our search party":"The sheriff",
            ShelterSignal=>n==0?"Leave the clip alone":"Call the empty bus",
            PumpLog=>n==0?"Leave it running":"Shut the intake",
            RelayTranscript=>n==0?"Keep searching":"Transmit for help",
            PaperWindow=>"Check the four windows",Tracing=>"Read the hidden message",
            _=>""
        };
        public static string Missing(Leaf id)=>id switch{
            ShelterSignal=>"The spring is stiff. A torn corner of the hall register is stuck in it.",
            PumpLog=>"The ranger left a mark on the valve. A second mark looks like the mill stamp.",
            _=>"M opens your map. Press Tab to find house numbers in the street directory."
        };
        public static string Wrong(Leaf id)=>id switch{
            PaperWindow=>"Use the wall switches. Kitchen and washroom ON. Sitting room and bedroom OFF.",
            TallySlot=>"Listen for the cough. It comes just before the voice on the seventh spool.",
            HookDrawer=>"Listen for Len's knock. Two taps and a scrape.",
            ClockCards=>"Mae heard her husband in two places. Choose Len Bell.",
            ShedDial=>"Try 317. Use A / D to select a wheel and W / S to set it.",
            PlateEnvelopes=>"Check Hal's exact plate. FN 384.",
            Tracing=>"Put this down. Scroll to the flashlight, use F to turn it on, then aim here and press E.",
            DispatchFolio=>"Read the last entry. The voices at the mill belong to our search party.",
            _=>""
        };
        public static string Reward(Leaf id)=>id switch{
            WestLetter=>"Key found   /   159 River Road",
            PaperWindow=>"Tag found   /   Two taps and a scrape. Use it at 107 Cedar.",
            HookDrawer=>"Key found   /   111 Cedar Avenue",
            ClockCards=>"Len Bell. Both voices asked if the other one was still outside.",
            ShedDial=>"Key found   /   175 River Road",
            PlateEnvelopes=>"Truck key   /   FN 384. Check the visor behind 149 Cedar.",
            VisorLetter=>"Key found   /   183 River Road. Put this down, then E to get out.",
            Tracing=>"Key to 167 River. Hidden words read “They know our voices. Read Jo's diary at 167.”",
            DispatchFolio=>"Our search party. Look for the recording in the mill tally office.",
            TallySlot=>"Take the amber wagon up to North Spur Relay. Turn left on Route 6, then left again at North Spur.",
            _=>""
        };
    }
}
