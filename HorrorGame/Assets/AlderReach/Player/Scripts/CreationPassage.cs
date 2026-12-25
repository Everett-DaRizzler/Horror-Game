using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace Alder
{
    // Keep both sites in the loaded world. Network identities, the investigation,
    // machinery, voice streams and broken glass stay alive throughout the crossing.
    public sealed partial class AlderGame
    {
        internal CreationPassage passage;
        internal bool InCreation=>passage&&passage.Travelling;
        bool CreationBusy=>passage&&passage.Busy;
        bool CreationCamera=>passage&&passage.Film;
        void PrepareCreation(){
            if(!inquiry||!Application.isPlaying)return;
            if(!TryGetComponent(out passage))passage=gameObject.AddComponent<CreationPassage>();
            passage.Init(this);
        }
        internal float CreationDepth(Vector3 p)=>passage?passage.Depth(p):0;
        internal bool ReturnBelow(ReachPlayer p,int slot)=>passage&&passage.Recover(p,slot);
        bool CreationInput(Keyboard k,bool focus)=>passage&&passage.InputFrame(k,focus);
        string InspectCreation(bool use)=>passage?passage.Inspect(use):null;
        bool DrawCreation(float w,float h)=>passage&&passage.Draw(w,h);
        internal void CrossChapter(){
            if(menu)SetMenu(false);
            if(MapVisible)ShowMap(false);
            inquiry.Dismiss();prompt=null;wasOn=false;
            if(Surveying)Survey(false);
        }
    }

    public sealed partial class ReachPlayer
    {
        readonly NetworkVariable<PassageState> sump=new NetworkVariable<PassageState>();
        internal PassageState Sump=>sump.Value;
        internal void BroadcastSump(PassageState v){if(IsSpawned&&IsServer)sump.Value=v;}
        internal int PassageSlot=>IsSpawned?startSlot.Value:0;
        internal void Offer(int panel,string proof){
            if(!Local||!game||Incapacitated||!game.passage)return;
            if(IsSpawned&&!IsServer)OfferRpc(panel,proof);
            else game.passage.Accept(this,panel,proof);
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void OfferRpc(int panel,string proof){
            if(ready&&game&&game.passage&&!Incapacitated)game.passage.Accept(this,panel,proof);
        }
    }

    internal struct PassageState:INetworkSerializable,IEquatable<PassageState>
    {
        // 0 surface, 1 memory, 2 below, 3 culvert, 4 return
        public byte phase,solved,diveCount;
        // This is the roster at the instant the host accepts the jump.
        // A later connection must not add a body or restart the sequence.
        internal int CastSize=>Clamp((int)diveCount,1,AlderGame.PlayerLimit);
        internal const float JumpSpacing=2.48f;
        internal float DescentTime=>10.08f+(CastSize-1)*JumpSpacing;
        internal float Landing=>entry+DescentTime;
        public float entry,exit;
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref phase);s.SerializeValue(ref solved);s.SerializeValue(ref diveCount);
            s.SerializeValue(ref entry);s.SerializeValue(ref exit);
        }
        public bool Equals(PassageState b)=>phase==b.phase&&solved==b.solved&&diveCount==b.diveCount&&entry==b.entry&&exit==b.exit;
    }

    [DefaultExecutionOrder(520)]
    public sealed partial class CreationPassage:MonoBehaviour
    {
        internal static readonly Vector3 Well=new Vector3(24.38f,-.051f,29.18f);
        internal static readonly Vector3 Cover=new Vector3(32,.028f,44);
        internal static readonly Vector3 Origin=new Vector3(3600,120,0);
        const float Ascent=11.8f,DrainCycle=3600;
        internal const int Locks=40;
        AlderGame game;
        Camera eye;
        NightShift story;
        internal Karst cave;
        Transform surface,below;
        PassageState solo;
        int round=-1,seenPhase=-1,seenCount=-1;
        float approachSince;
        ReachPlayer walker;
        bool Authority=>!game.Session||game.Session.IsServer;
        internal PassageState State=>game.Session?(game.hostBody?game.hostBody.Sump:default):solo;
        internal bool Travelling=>State.phase is 1 or 2 or 3;
        internal bool Film=>State.phase is 1 or 3;
        internal bool Busy=>Film||exhibit>=0||open>=0||indexOpen||ArchiveVisible;
        internal float Now=>story.Clock;
        float Flood=>Max(0,State.Landing+DrainCycle-Now);
        bool JournalOpen=>game.PausedForReading&&!Busy;
        public void Init(AlderGame owner){
            game=owner;story=owner.inquiry;eye=GetComponent<Camera>();
        }
        void Start(){
            if(!game||!story){enabled=false;return;}
            surface=Node(null,"171 River / well and culvert",Vector3.zero);
            BuildSurface();
        }
        void SetState(PassageState value){
            if(!game.Session)solo=value;
            else if(game.hostBody)game.hostBody.BroadcastSump(value);
        }
        internal float Depth(Vector3 p)=>cave&&State.phase==2?cave.PoolDepth(p):0;
        internal string ReturnLabel=>State.solved<Locks
            ?"THE CREATION    /    Regulator "+(State.solved+1).ToString("00")
            :"THE CREATION    /    Storm outfall";
        // The shared repair count is the index of the next live control.
        // Five short, staggered slots fit the working side of every panel.
        Vector3 Arrival(int complete,int slot){
            var offset=Offset(slot);
            if(complete>=Locks)return cave.Exit-Vector3.forward*1.34f+offset;
            int zone=complete/4;
            float t=Karst.StationT(complete%4);
            float lead=1.25f-offset.z*.70f;
            var anchor=cave.Station(zone,complete%4);
            var path=cave.At(zone,t-lead/Karst.Length);
            // Move the whole row towards the aisle on a sharp bend. Keep the
            // five capsules separate and inside the working reach of the panel.
            float shoulder=offset.z<0?1.55f:1.21f;
            path.x=Min(anchor.x-.94f,path.x+shoulder)+offset.x*.87f;
            return path;
        }
        internal bool Recover(ReachPlayer actor,int slot){
            if(!cave||State.phase!=2)return false;
            int complete=Min((int)State.solved,Locks);
            var target=complete==Locks?cave.Exit+Vector3.up*.73f:
                cave.Station(complete/4,complete%4)+Vector3.up*1.29f;
            var p=Arrival(complete,slot);
            var direction=target-p-Vector3.up*1.692f;
            float yaw=Atan2(direction.x,direction.z)*Rad2Deg;
            float pitch=-Asin(Clamp(direction.normalized.y,-1,1))*Rad2Deg;
            actor.Place(p+Vector3.up*.125f,yaw,pitch);
            if(actor.Local)game.Follow(actor);
            return true;
        }
        static Vector3 Offset(int slot)=>slot switch{
            1=>new Vector3(-.91f,0,0),2=>new Vector3(.91f,0,0),
            3=>new Vector3(-.5f,0,-1),4=>new Vector3(.5f,0,-1),_=>Vector3.zero
        };
        static bool NearMouth(Vector3 p){
            var d=p-Well;
            return d.y<.87f&&d.y>-.75f&&d.x*d.x+d.z*d.z<.61f*.61f;
        }
        internal void Accept(ReachPlayer actor,int panel,string proof){
            if(!Authority||!actor||!actor.InWorld(game)||actor.Incapacitated||actor.Seated||story.Ending)return;
            var state=State;
            if(panel==-1){
                if(state.phase!=0||!NearMouth(actor.transform.position))return;
                foreach(var p in ReachPlayer.Walkers)if(p&&p.InWorld(game))p.LeaveWagonForTravel();
                int connected=game.Session?game.Session.ConnectedClientsIds.Count:1;
                state.diveCount=(byte)Clamp(connected,1,AlderGame.PlayerLimit);
                state.phase=1;state.entry=Now;SetState(state);return;
            }
            if(state.phase!=2||!cave)return;
            if(panel==Locks){
                if(state.solved!=Locks||Flood>0||Vector3.Distance(actor.transform.position,cave.Exit)>3.4f)return;
                state.phase=3;state.exit=Now;
            }else{
                if(panel<0||panel>=Locks||panel!=state.solved||proof==null||proof.Length>SluiceBoard.Limit)return;
                if((actor.transform.position-cave.Station(panel/4,panel%4)).sqrMagnitude>11.56f)return;
                if(!new SluiceBoard(panel).Validate(proof))return;
                state.solved++;
            }
            SetState(state);
        }
        void Advance(){
            var s=State;
            switch(s.phase){
                case 1 when Now>=s.Landing:s.phase=2;SetState(s);break;
                case 3 when Now>=s.exit+Ascent:s.phase=4;SetState(s);break;
            }
        }
        void LateUpdate(){
            if(!game||!story||!surface)return;
            if(round!=story.Round){
                round=story.Round;solo=default;seenPhase=-1;seenCount=-1;
                CancelPage();ClearWorld();ResetRecords();walker=null;
            }
            if(!game.Local)return;
            if(walker!=game.Local){walker=game.Local;seenPhase=-1;}
            if(Authority)Advance();
            var state=State;
            if(seenPhase!=state.phase)ChangeStage(state);
            if(state.phase==0){
                if(!story.Ending&&!walker.Incapacitated&&!walker.Seated&&NearMouth(walker.transform.position)&&Now>=approachSince){
                    walker.Offer(-1,"");approachSince=Now+.16f;
                }
                return;
            }
            if(state.phase==1){
                float elapsed=Now-state.entry;
                Descent(elapsed,state.DescentTime);
                // The opaque chapter title hides the first build. A late join
                // can still skip directly to ChangeStage's synchronous path.
                if(elapsed>=state.DescentTime-3.98f&&eye.enabled){
                    if(!cave)BuildCavern();else cave.PrepareLanding();
                }
                return;
            }
            if(state.phase==3){Ascend(Now-state.exit);return;}
            if(state.phase!=2||!cave)return;
            if(seenCount!=state.solved){
                int old=seenCount;seenCount=state.solved;
                cave.SetOpen(seenCount/4);PanelLight(seenCount);
                if(old>=0&&seenCount>old){
                    if(open>=0&&open<Locks)CancelPage();
                    DisplayRecord(seenCount-1);
                }
            }
            // Authority keeps simulating other targets while the host is down.
            TickFauna();
            if(walker.Incapacitated){CancelPage();return;}
            var pos=walker.transform.position;
            if(cave.NeedsRescue(pos)){
                var spawn=cave.ResetPoint(pos);
                walker.Place(spawn+Vector3.up*.17f,cave.Heading(cave.Zone(spawn),cave.Progress(spawn)));
                game.Transition();CancelPage();
            }
            if(open>=0&&open<Locks&&(pos-cave.Station(open/4,open%4)).sqrMagnitude>13)CancelPage();
            if(exhibit>=0&&(Threatened||(pos-cave.EvidencePoint(exhibit)).sqrMagnitude>16))CancelPage();
            Ambience();
        }
        void BuildCavern(){
            if(cave)return;
            below=Node(null,"Chapter 1.5  /  The Creation",Origin);
            cave=Karst.Build(below,eye);
            InstallPanels();
            BuildFauna();
            if(!eye.enabled)below.gameObject.SetActive(false);
        }
        void ChangeStage(PassageState s){
            int previous=seenPhase;seenPhase=s.phase;
            if(s.phase==0||s.phase==4&&previous<0)return;
            int slot=walker.PassageSlot;
            game.CrossChapter();CancelPage();
            if(s.phase==1){
                BeginFilm(s.CastSize);
            }else if(s.phase==2){
                EndFilm();BuildCavern();Underground(true);
                if(s.solved==0&&Now<s.Landing+15)
                    walker.Place(cave.Spawn+Offset(slot),0,-12);
                else Recover(walker,slot);
                if(!walker.Lamp)walker.Equip(true,false);
                if(walker.FlareSelected)walker.SelectFlare(false);
                seenCount=-1;game.Transition();
            }else if(s.phase==3){
                EndEcho();BuildCavern();Underground(true);BeginAscent();
            }else if(s.phase==4){
                EndFilm();Underground(false);
                walker.Place(Cover+Offset(slot)+new Vector3(0,.12f,1.15f),0,6);
                RemoveCave();game.Follow(walker);game.Transition();
            }
        }
        readonly List<Behaviour> muted=new List<Behaviour>();
        float far;
        void Silence(Behaviour component){
            if(component&&component.enabled){muted.Add(component);component.enabled=false;}
        }
        void Underground(bool active){
            if(active==under)return;under=active;
            if(active){
                far=eye.farClipPlane;eye.farClipPlane=148;
                Silence(GetComponent<AlderRain>());
                // The storm mixer lives on the weather rig in the valley.
                // Pause only the mixer for this observer and restore it on exit.
                foreach(var storm in FindObjectsByType<Soundscape>())
                    if(storm.observer==eye||(!storm.observer&&storm.game==game))Silence(storm);
                Silence(GetComponent<NightScore>());
                Silence(GetComponent<RainCeiling>());
                Silence(GetComponent<PredatorView>());
                Silence(GetComponent<AlderWeather>().sun);
                Silence(GetComponent<RainGlass>());
                Silence(GetComponent<PracticalShadows>());
                Silence(GetComponent<Roadside>());
                Silence(GetComponent<NightPresence>());
                BeginSound();
            }else{
                eye.farClipPlane=far;
                foreach(var component in muted)if(component)component.enabled=true;
                muted.Clear();StopSound();
            }
        }
        bool under;
        internal bool UndergroundView=>under;
        // A trip through the outfall must not advance the surface encounter director by an hour.
        internal float BelowSeconds {
            get {var s=State;return s.phase==4?Max(0,s.exit+Ascent-s.entry):0;}
        }
        // Test the actual observer so a cut back to the surface restores its
        // vegetation while the last seconds of the film are still playing.
        public static bool Below(Camera observer)=>observer&&observer.cameraType==CameraType.Game&&
            observer.TryGetComponent<CreationPassage>(out var travel)&&travel.under;
        void RemoveCave(){
            if(below){EndEcho();below.gameObject.SetActive(false);Destroy(below.gameObject);}
            below=null;cave=null;
        }
        void ClearWorld(){
            EndFilm();Underground(false);StopSound();RemoveCave();approachSince=0;
        }
        void OnDestroy(){
            if(surface)Destroy(surface.gameObject);
            if(below)Destroy(below.gameObject);
            if(cast)Destroy(cast.gameObject);
            foreach(var thing in assets)if(thing)Destroy(thing);
        }
    }
}
