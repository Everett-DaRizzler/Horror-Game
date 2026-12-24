using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Alder
{
    // These four spare bits remain outside the 23 numbered main-scene anchors.
    // A caught walker and a late joiner recover exactly the same evidence.
    public partial struct RoundState
    {
        const int NeighbourBase=23;
        public bool SafeNote=>(solved & (1u<<NeighbourBase))!=0;
        public bool SafeWall=>(solved & (2u<<NeighbourBase))!=0;
        public bool SafePapers=>(solved & (4u<<NeighbourBase))!=0;
        public bool SafeSolved=>(solved & (8u<<NeighbourBase))!=0;
        internal const int NeighbourCode=426815;
        internal bool ReadNeighbour(int id,int answer)
        {
            if(Ending!=0||!Done(Leaf.EastChit)||id<0||id>3)return false;
            if(id!=0&&!SafeNote)return false;
            if(id==3 ? (!SafeWall||!SafePapers||answer!=NeighbourCode) : answer!=-1)return false;
            uint bit=1u<<(NeighbourBase+id);
            if((solved&bit)!=0)return false;
            solved|=bit;
            return true;
        }
    }

    public sealed partial class ReachPlayer
    {
        internal void NeighbourFile(byte id,int answer)
        {
            if(!Local||!game||!game.inquiry||Incapacitated||Seated)return;
            if(!IsSpawned||IsServer)FileNeighbourOnHost(id,answer);
            else if(IsOwner)NeighbourRpc(id,answer);
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void NeighbourRpc(byte id,int answer)=>FileNeighbourOnHost(id,answer);

        void FileNeighbourOnHost(byte id,int answer)
        {
            if(!game||!game.inquiry||!game.inquiry.NeighbourAccept(this,id,answer,out var next))return;
            if(!IsSpawned)game.inquiry.Apply(next,false);
            else if(game.hostBody)game.hostBody.records.Value=next;
        }
    }

    public sealed partial class NightShift
    {
        // Anchor indices are also the network commands. No dynamic GameObject
        // references cross the network. Positions are in the houses' local frames.
        const int Address=0,Writing=1,Reports=2,Vault=3;
        const int IndexCard=5,FirstEntry=6,FirstPhoto=12,LastPhoto=15;
        const int DialView=16;
        NeighbourDisplay cabinet;
        bool ownsCabinet;
        int neighbourPage=-1,returnPage=-1,combination,selectedWheel;
        string refusal;
        float checkBy;
        bool seenVault;
        internal bool ReadingNeighbour=>neighbourPage>=0;
        internal int NeighbourLead=>!Progress.SafeNote?Address:!Progress.SafeWall?Writing:
            !Progress.SafePapers?Reports:Vault;
        internal string NeighbourPlace=>NeighbourLead switch{
            Address=>"171 River  /  bedroom nightstand",
            Writing=>"157 River  /  hall wall",
            Reports=>"173 River  /  sitting room papers",
            _=>"171 River  /  bedroom safe"
        };
        internal Vector3 SafeAim=>NeighbourAim(Vault);
        internal Vector3 NeighbourAim(int id)=>cabinet?cabinet.Aim(id):transform.position;
        internal void PrepareNeighbours()
        {
            if(homes==null||homes.Length<=34||!homes[26]||!homes[33]||!homes[34])return;
            // Multiple test clients can share one scene. Only the primary camera
            // creates and animates the fixtures; the others use its world anchors.
            cabinet=homes[33].GetComponentInChildren<NeighbourDisplay>(true);
            ownsCabinet=!cabinet;
            if(ownsCabinet)cabinet=NeighbourDisplay.Install(homes[33],homes[26],homes[34]);
        }
        internal void ApplyNeighbours(RoundState next)
        {
            if(game&&game.access.Length>219&&game.access[219]&&game.access[219].label=="149 Cedar Avenue shed")
                game.access[219].locked=!next.SafeSolved;
            if(cabinet&&ownsCabinet)cabinet.Open(next.SafeSolved);
            if(next.SafeSolved&&!seenVault){
                if(game&&game.hardware&&game.Local){
                    game.hardware.Slide(SafeAim);
                    game.hardware.Key(SafeAim);
                }
                if(neighbourPage==DialView||returnPage==DialView){
                    Evidence(IndexCard);
                    returnPage=-1;
                }else if(game&&game.Local)Tip("Shed key   /   149 Cedar Ave     ·     H   Hal's evidence");
            }
            seenVault=next.SafeSolved;
            if(neighbourPage==Address&&next.SafeNote||neighbourPage==Writing&&next.SafeWall||
               neighbourPage>=Reports&&neighbourPage<IndexCard&&next.SafePapers)checkBy=0;
        }
        bool NeighbourClear(Vector3 eye,int id,float radius)
        {
            if(!cabinet||id<0||id>Vault)return false;
            var d=NeighbourAim(id)-eye;
            if(d.sqrMagnitude>radius*radius)return false;
            // The desk and safe own their own colliders. A grazing ray may hit
            // the rim, but a door, wall or closed room in between always blocks.
            return !Physics.Raycast(eye,d.normalized,out var hit,Mathf.Max(.01f,d.magnitude-.045f),
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                || (id==Vault||id==Address)&&hit.transform.IsChildOf(cabinet.transform);
        }
        internal bool NeighbourAccept(ReachPlayer actor,int id,int answer,out RoundState next)
        {
            next=Progress;
            if(!actor||!actor.InWorld(game)||actor.Seated||actor.Incapacitated||
                !NeighbourClear(actor.transform.TransformPoint(0,1.681f,.124f),id,2.91f))return false;
            return next.ReadNeighbour(id,answer);
        }
        int Favourite(Ray aim)
        {
            int winner=-1;
            float best=1.001f;
            for(int id=0;id<=Vault;id++){
                Vector3 to=NeighbourAim(id)-aim.origin;
                if(to.sqrMagnitude>2.65f*2.65f)continue;
                float along=Vector3.Dot(to,aim.direction);
                if(along<=0)continue;
                float radius=id==Writing?.56f:id==Vault?.338f:id==Address?.204f:.208f;
                float error=(to-aim.direction*along).sqrMagnitude/(radius*radius);
                if(error>=best||!NeighbourClear(aim.origin,id,2.65f))continue;
                best=error;winner=id;
            }
            return winner;
        }
        internal string InspectNeighbour(bool use)
        {
            if(!cabinet||!game.Local||Ending||game.Local.Seated||game.Local.Incapacitated||game.PausedForReading)return null;
            int id=Favourite(new Ray(transform.position,transform.forward));
            if(id<0)return null;
            string text=id switch{
                Address=>"Read   ·   Hal's neighbors",Writing=>"Inspect   ·   Charcoal on the wall",
                Reports=>"Read   ·   Dispatch copies",_=>Progress.SafeSolved?"Read   ·   Hal's journal and film":"Examine   ·   Bedroom safe"
            };
            if(!use)return text;
            if(!Progress.Done(Leaf.EastChit)){
                Tip("Follow the search trail to Hal's notebook at 171 River first.");return text;
            }
            if(id!=Address&&!Progress.SafeNote){
                Tip("Read the folded note beside the safe at 171 River.");return text;
            }
            Dismiss();
            Evidence(id==Vault?(Progress.SafeSolved?IndexCard:DialView):id);
            if(id!=Vault){
                bool known=id==Address?Progress.SafeNote:id==Writing?Progress.SafeWall:Progress.SafePapers;
                if(!known)AskNeighbour(id,-1);
            }
            return text;
        }
        void AskNeighbour(int id,int answer)
        {
            checkBy=Time.unscaledTime+2.3f;
            game.Local.NeighbourFile((byte)id,answer);
        }
        void Evidence(int id)
        {
            neighbourPage=id;checkBy=0;refusal=null;
            if(game.hardware){
                if(id==DialView)game.hardware.Dial();
                else game.hardware.Paper();
            }
        }
        internal void CloseNeighbour()
        {
            neighbourPage=returnPage=-1;
            selectedWheel=combination=0;refusal=null;checkBy=0;
        }
        bool Collected(int page)=>page switch{
            Address=>Progress.SafeNote,Writing=>Progress.SafeWall,>=Reports and <IndexCard=>Progress.SafePapers,
            >=IndexCard and <=LastPhoto=>Progress.SafeSolved,_=>false
        };
        void NextEvidence(int direction)
        {
            int target=neighbourPage;
            for(int i=0;i<=LastPhoto;i++){
                target=(target+LastPhoto+1+direction)%(LastPhoto+1);
                if(Collected(target)){if(target!=neighbourPage)Evidence(target);return;}
            }
        }
        int Drum(int index)=>index switch{0=>100000,1=>10000,2=>1000,3=>100,4=>10,_=>1};
        int Figure(int index)=>combination/Drum(index)%10;
        void SetFigure(int digit,bool advance)
        {
            combination+=(digit-Figure(selectedWheel))*Drum(selectedWheel);
            if(advance)selectedWheel=Mathf.Min(5,selectedWheel+1);
            refusal=null;
            if(game.hardware)game.hardware.Dial();
        }
        void CheckVault()
        {
            if(!Progress.SafeWall||!Progress.SafePapers){
                refusal="Check both houses on the note first.";return;
            }
            if(combination!=RoundState.NeighbourCode){
                refusal="Still locked. Wall first, then the circles in sheet order.";
                if(game.hardware)game.hardware.Dial();
                return;
            }
            AskNeighbour(Vault,combination);
        }
        internal bool NeighbourInput(Keyboard k,bool focused)
        {
            if(!game.Local||game.MapVisible||IsFinale)return false;
            if(!focused||k==null)return ReadingNeighbour;
            if(k.hKey.wasPressedThisFrame&&Progress.SafeNote&&(!Reading||InJournal)){
                if(neighbourPage==DialView){
                    returnPage=DialView;Evidence(Address);
                }else if(returnPage==DialView){returnPage=-1;Evidence(DialView);}
                else if(ReadingNeighbour)CloseNeighbour();
                else {
                    Dismiss();
                    Evidence(Progress.SafeSolved?IndexCard:Progress.SafePapers?Reports:Progress.SafeWall?Writing:Address);
                }
                return true;
            }
            if(!ReadingNeighbour)return false;
            if(k.escapeKey.wasPressedThisFrame||k.f2Key.wasPressedThisFrame){
                if(returnPage==DialView){returnPage=-1;Evidence(DialView);}
                else CloseNeighbour();
                return true;
            }
            if(checkBy>0&&Time.unscaledTime>=checkBy){
                checkBy=0;refusal="Move closer and inspect the original again.";
            }
            int dir=k.leftArrowKey.wasPressedThisFrame||k.aKey.wasPressedThisFrame?-1:
                k.rightArrowKey.wasPressedThisFrame||k.dKey.wasPressedThisFrame?1:0;
            bool confirm=k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame;
            if(neighbourPage!=DialView){
                if(dir!=0)NextEvidence(dir);
                else if(confirm){
                    if(returnPage==DialView){returnPage=-1;Evidence(DialView);}
                    else if((neighbourPage>=Reports&&neighbourPage<IndexCard-1)||
                            (neighbourPage>=IndexCard&&neighbourPage<LastPhoto))NextEvidence(1);
                    else CloseNeighbour();
                }
                return true;
            }
            if(dir!=0)selectedWheel=(selectedWheel+dir+6)%6;
            if(k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame)SetFigure((Figure(selectedWheel)+1)%10,false);
            if(k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)SetFigure((Figure(selectedWheel)+9)%10,false);
            if(k.backspaceKey.wasPressedThisFrame){selectedWheel=Mathf.Max(0,selectedWheel-1);SetFigure(0,false);}
            // The Input System's top row starts at 1. The keypad starts at 0.
            for(int i=0;i<10;i++){
                var top=i==0?Key.Digit0:Key.Digit1+(i-1);
                if(k[top].wasPressedThisFrame||k[Key.Numpad0+i].wasPressedThisFrame)SetFigure(i,true);
            }
            if(confirm)CheckVault();
            return true;
        }
    }
}
