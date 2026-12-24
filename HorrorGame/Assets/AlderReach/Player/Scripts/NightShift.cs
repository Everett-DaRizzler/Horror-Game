using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static Alder.Leaf;
using static Alder.NightBook;

namespace Alder
{
    [Serializable] public struct TraceSite
    {
        public Leaf id;
        public Transform anchor;
        public Vector3 approach;
        public float radius;
        public Vector3 Aim => anchor.TransformPoint(0,radius>.18f?.068f:.019f,0);
    }

    [DisallowMultipleComponent,RequireComponent(typeof(AlderGame))]
    public sealed partial class NightShift:MonoBehaviour
    {
        public TraceSite[] sites=Array.Empty<TraceSite>();
        public Transform[] homes=Array.Empty<Transform>();
        public Texture2D paper;
        public RoundState Progress {get;private set;}
        public Leaf PageId {get;private set;}=Count;
        public bool Reading=>PageId!=Count;
        public bool InJournal {get;private set;}
        public bool Ending=>Progress.Ending!=0;
        public float EndingAt {get;private set;}
        public float ReleaseTime=>Progress.Ending==3?23:12;
        public int Answer {get;private set;}
        public int Round {get;private set;}
        public int Wheel {get;private set;}
        public string Response {get;private set;}
        public bool HoldingPage=>Reading||ReadingNeighbour||Ending&&!released;
        public bool StreetMap {get;private set;}
        public bool IsFinale=>Ending&&!released;
        AlderGame game;
        Leaf returnTo=Count;
        float waiting,tipUntil;
        string toast;
        bool released;
        float soloStart;
        public float Clock=>game&&game.Session&&game.Session.IsListening?
            (float)game.Session.ServerTime.Time:Time.timeSinceLevelLoad-soloStart;
        public int Pattern{
            get{
                int mask=0;
                for(int i=0;i<4;i++)if(game.access[257+i].On)mask|=1<<i;
                return mask;
            }
        }

        void Awake(){game=GetComponent<AlderGame>();ImitationPrint.Install(sites);PrepareNeighbours();PrepareMillKey();}
        public void ResetRound()
        {
            if(!game)game=GetComponent<AlderGame>();
            Round++;soloStart=Time.timeSinceLevelLoad;
            Apply(default,true);
            Dismiss();released=StreetMap=false;toast=null;tipUntil=0;EndingAt=0;
        }

        public void Apply(RoundState next,bool immediate)
        {
            var old=Progress;
            Progress=next;
            ApplyNeighbours(next);
            ApplyMillKey(next,!immediate&&!old.WagonKey&&next.WagonKey);
            // The same house key operates both entrances, including on late joins.
            void Gate(int first,Leaf key){
                game.access[first].locked=game.access[first+1].locked=!next.Done(key);
            }
            Gate(253,WestLetter);Gate(47,HookDrawer);Gate(317,ShedDial);
            Gate(349,VisorLetter);Gate(285,Tracing);
            game.access[19].locked=!next.Done(PlateEnvelopes);
            if(!immediate&&next.solved!=old.solved){
                for(int j=0;j<(int)Count;j++){
                    Leaf changed=(Leaf)j;
                    if(!old.Done(changed)&&next.Done(changed)){
                        if(game.hardware && (int)changed<sites.Length && sites[j].anchor){
                            if(changed is HookDrawer or WestLetter or VisorLetter or PlateEnvelopes or Tracing)
                                game.hardware.Key(sites[j].Aim);
                            else if(changed is ShedDial or ShelterSignal)
                                game.hardware.Slide(sites[j].Aim);
                        }
                        if(changed!=PageId)Tip("Filed   /   "+Get(changed).title+"      J");
                        else {Response=null;waiting=0;}
                        break;
                    }
                }
            }
            if(next.Ending!=0 && (immediate||old.Ending==0)){
                Dismiss();EndingAt=next.closedAt;released=false;game.ShowMap(false);
            }
        }

        void Tip(string text){toast=text;tipUntil=Time.unscaledTime+4.6f;}

        public bool Focus(Ray ray,float limit,out Leaf best)
        {
            best=Count;
            if(Ending||sites.Length!=(int)Count)return false;
            float error=1.01f;
            foreach(var spot in sites){
                if(!spot.anchor||spot.id==VisorLetter)continue;
                var d=spot.Aim-ray.origin;
                if(d.sqrMagnitude>6.5025f)continue;
                float along=Vector3.Dot(d,ray.direction);
                if(along<.025f||along>limit+.075f)continue;
                float sq=(d-ray.direction*along).sqrMagnitude/(spot.radius*spot.radius);
                if(spot.id==ShelterNotice||spot.id==ShelterSignal){
                    // The orange departure board and its tray are one target.
                    var high=d+spot.anchor.forward*.13f+Vector3.up*(spot.id==ShelterNotice?.20f:.066f);
                    float t=Vector3.Dot(high,ray.direction);
                    sq=Mathf.Min(sq,(high-ray.direction*t).sqrMagnitude/.061f);
                }
                if(sq>=error)continue;
                if(!Clear(ray.origin,spot.Aim))continue;
                best=spot.id;error=sq;
            }
            return best!=Count;
        }
        static bool Clear(Vector3 eye,Vector3 aim){
            var d=aim-eye;
            return !Physics.Raycast(eye,d.normalized,Mathf.Max(.001f,d.magnitude-.089f),
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }
        // Verify the authoritative walker against the registered position. Submitted
        // commands contain a page id and dial/choice input, never the reward or lock.
        public bool Accept(ReachPlayer actor,Leaf id,int answer,out RoundState next)
        {
            next=Progress;
            if(!actor||game.InCreation||Ending||id>=Count||sites.Length!=(int)Count||answer<ReadOnly||answer>999)return false;
            if(id==VisorLetter){
                if(!actor.Car||actor.Car!=game.access[19]||!Progress.Done(PlateEnvelopes))return false;
            }else{
                var target=sites[(int)id];
                if(actor.Seated||!target.anchor||target.id!=id)return false;
                var eye=actor.transform.TransformPoint(0,1.681f,.124f);
                var direction=target.Aim-eye;
                if(direction.sqrMagnitude>2.84f*2.84f||!Clear(eye,target.Aim))return false;
                if(id==Tracing && answer!=ReadOnly &&
                   Vector3.Dot(direction.normalized,Quaternion.Euler(actor.Pitch,actor.Yaw,0)*Vector3.forward)<.91f)return false;
            }
            next.Record(id,answer,Pattern,actor.BeamOn);
            if(next.Ending!=0)next.closedAt=Clock;
            return !Progress.Equals(next);
        }
        public string Describe(Leaf id)=> (Progress.Done(id)?"Read again  ·  ":Options(id)>0?"Examine  ·  ":"Read  ·  ")+Get(id).title;
        public void Open(Leaf id){
            if(!game.Local||id>=Count||Ending)return;
            Dismiss();PageId=id;
            if(game.hardware && id!=ShedDial && id!=TallySlot && id!=ShelterSignal)game.hardware.Paper();
            game.Local.File(id,ReadOnly);
            if(Options(id)==0&&Progress.CanUse(id)&&!Progress.Done(id))Checking();
            if(id==TallySlot&&Progress.CanUse(id))GetComponent<NightScore>()?.PlayMill();
        }
        public void Dismiss(){
            CloseNeighbour();
            InJournal=false;PageId=returnTo=Count;Answer=Wheel=0;waiting=0;Response=null;
        }
        void Journal(){
            if(Progress.seen==0){Tip("No papers yet. Look for the orange tabs at the Route 6 shelter.");return;}
            if(InJournal){
                PageId=returnTo;returnTo=Count;InJournal=false;Response=null;return;
            }
            returnTo=PageId;InJournal=true;
            if(PageId==Count||!Progress.Read(PageId)){
                // Reopen on the last main lead, even if a teammate found unrelated papers later.
                var lead=Progress.Lead;
                if(lead==RelayTranscript)PageId=TallySlot;
                else if(lead==TallySlot)PageId=DispatchFolio;
                else if(lead!=Count&&lead>ShelterNotice)PageId=(Leaf)((int)lead-1);
                if(PageId==Count||!Progress.Read(PageId))Browse(1);
                else if(game.hardware)game.hardware.Paper();
            }
            else if(game.hardware)game.hardware.Paper();
        }
        void Browse(int by){
            int current=PageId==Count?-1:(int)PageId;
            for(int i=0;i<(int)Count;i++){
                current=(current+by+(int)Count)%(int)Count;
                if(Progress.Read((Leaf)current)){
                    if(game.hardware && PageId!=(Leaf)current)game.hardware.Paper();
                    PageId=(Leaf)current;return;
                }
            }
        }
        public void Change(int step,bool vertical=false){
            if(!Reading||step==0||!InJournal&&!Progress.CanUse(PageId))return;
            if(InJournal){Browse(step);return;}
            Response=null;
            if(PageId==ShedDial){
                if(!vertical){Wheel=(Wheel+3+step)%3;return;}
                int w=Wheel==0?100:Wheel==1?10:1,d=Answer/w%10;
                Answer+=((d+step+10)%10-d)*w;
                if(game.hardware)game.hardware.Dial();
            }else if(Options(PageId)>1) Answer=(Answer+Options(PageId)+step)%Options(PageId);
        }
        public void TurnIn(){
            if(!Reading)return;
            if(InJournal){Journal();return;}
            var i=PageId;
            if(Progress.Done(i)){Dismiss();return;}
            if(!Progress.CanUse(i)){Dismiss();return;}
            if(Options(i)==0){
                game.Local.File(i,ReadOnly);
                if(!Progress.Done(i))Checking();
                return;
            }
            if(Exit(i)&&Answer==0){Dismiss();return;}
            var check=Progress;check.Record(i,Answer,Pattern,game.Local.BeamOn);
            if(!check.Done(i)){Response=Wrong(i);return;}
            game.Local.File(i,Answer);
            if(PageId!=Count&&!Progress.Done(i))Checking();
        }
        void Checking(){
            waiting=Time.unscaledTime+1.8f;Response="Checking the record…";
        }
        public void EndNotice(){if(IsFinale&&Clock-EndingAt>ReleaseTime)released=true;}
        public void OpenMap(){StreetMap=false;}
        public bool Handle(Keyboard k,bool focused){
            if(!game.Local)return false;
            if(NeighbourInput(k,focused))return true;
            if(!Ending&&game.Local.Car==game.access[19]&&Progress.Done(PlateEnvelopes)&&!Progress.Done(VisorLetter)&&!Reading){
                Open(VisorLetter);return true;
            }
            if(waiting>0&&Time.unscaledTime>waiting){
                waiting=0;
                if(Reading&&!InJournal&&!Progress.Done(PageId)&&Progress.CanUse(PageId))Response="Move closer and try again.";
            }
            if(!focused||k==null)return HoldingPage;
            if(IsFinale){
                if(k.eKey.wasPressedThisFrame)EndNotice();
                return true;
            }
            if(game.MapVisible){
                if(k.tabKey.wasPressedThisFrame){StreetMap=!StreetMap;return true;}
                return false;
            }
            if(k.jKey.wasPressedThisFrame){Journal();return true;}
            if(!Reading)return false;
            if(k.escapeKey.wasPressedThisFrame||k.f2Key.wasPressedThisFrame){Dismiss();return true;}
            if(k.leftArrowKey.wasPressedThisFrame||k.aKey.wasPressedThisFrame)Change(-1);
            if(k.rightArrowKey.wasPressedThisFrame||k.dKey.wasPressedThisFrame)Change(1);
            if(k.upArrowKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame)Change(1,true);
            if(k.downArrowKey.wasPressedThisFrame||k.sKey.wasPressedThisFrame)Change(-1,true);
            if(k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame)TurnIn();
            return true;
        }
    }
}
