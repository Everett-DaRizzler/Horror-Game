using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Bearing;

namespace Alder
{
    // Encounter selection is dramatic direction. Once the creature is placed,
    // its pursuit and search only have access to perceived or remembered positions.
    [DisallowMultipleComponent,DefaultExecutionOrder(890),RequireComponent(typeof(NightShift))]
    public sealed partial class NightPresence:MonoBehaviour
    {
        public Apparition[] actors;
        [Header("Minutes from arrival")]
        [Min(.05f)] public float firstShape=.32f;
        [Min(.2f)] public float signs=2.8f, hunt=11, climax=19;
        [Header("Metres and seconds")]
        public float peripheralMin=34,peripheralMax=61;
        public float alertRange=27,sideHearing=11,lostAfter=2.3f;
        public float run=6.24f,flee=7.19f,reachDistance=2.43f;
        public float rushLimit=10,searchLimit=4.9f,shelterGrace=4;
        [Header("Continuous pursuit")]
        [Min(30)] public float pursuitSeconds=78;
        [Min(4)] public float trailMemory=14;
        [Tooltip("Use zero to vary the order on each new round.")]
        public int sequenceSeed;
        public EncounterFrame Current=>pose;
        public int Stage{get;private set;}
        public float Pressure{get;private set;}
        public int Appearances{get;private set;}
        public int Pursuits{get;private set;}
        public int Frights{get;private set;}
        public bool InPursuit=>pose.move==Rush||pose.move==Reach;
        public bool Threatens(ReachPlayer player)=>pose.Targets(player)&&!player.Incapacitated&&(InPursuit||pose.move==Search);
        public float Step=>active?active.FootPhase:0;
        public int Reveals{get;private set;}

        AlderGame game;
        NightShift story;
        Camera view;
        readonly StalkerPath path=new StalkerPath();
        System.Random roll;
        EncounterFrame pose;
        Apparition active;
        ReachPlayer focus;
        Vector3 shown,goal,scent;
        float yaw,clock,waitFor,beaten,arrival,lastReport,quietUntil,retreatAt,obscure,stuck,due,panicAfter,beforeContact;
        float stale,quietShot,peep;
        int token,runId=-1,doors,retries;
        bool seen,committed,crossing;
        static readonly Vector3 up=Vector3.up;
        static Vector3 Horizontal(Vector3 v){v.y=0;return v;}
        static float Aim(Vector3 delta)=>Atan2(delta.x,delta.z)*Rad2Deg;
        static Vector3 Radial(float a)=>new Vector3(Sin(a*Deg2Rad),0,Cos(a*Deg2Rad));
        float Pick(float min,float max)=>Lerp(min,max,(float)roll.NextDouble());
        float Age=>Max(0,clock-pose.began);
        bool Ready(ReachPlayer p)=>p&&p.InWorld(game);
        bool Host=>!game.Session||game.Session.IsServer;
        static Vector3 Eyes(ReachPlayer p)=>p.transform.position+up*1.68f;
        static Vector3 Sight(ReachPlayer p)=>Quaternion.Euler(p.Pitch,p.Yaw,0)*Vector3.forward;
        float Height=>pose.variant==2?.86f:pose.confined?1.62f:2.51f-1.18f*pose.bend;

        void Awake(){view=GetComponent<Camera>();game=GetComponent<AlderGame>();story=GetComponent<NightShift>();
            ReadHomes();ReadCars();ReadEntries();
            actors=Apparition.Expand(actors);
        }
        void OnDestroy(){ReleaseGlass();ReleaseSashes();}
        void OnDisable(){if(active)active.gameObject.SetActive(false);active=null;}
        void NewRound(){
            OnDisable();path.Reset();ReleaseSashes();
            runId=story.Round;
            roll=new System.Random(sequenceSeed!=0?sequenceSeed:unchecked(Environment.TickCount*17+runId));
            pose=default;focus=null;seen=committed=false;
            ResetRoute();rattleUntil=0;traps=0;nextTrap=0;lastChoice=-1;choice=0;strikePaid=false;
            Appearances=Pursuits=Frights=Reveals=doors=token=Stage=0;
            stale=beaten=Pressure=lastReport=due=0;
            waitFor=firstShape*60+Pick(-2.3f,5.8f);
            quietShot=Pick(34,63);
            panicAfter=0;
            quietUntil=0;
            if(Host)StalkerPath.Prepare();
        }
        void LateUpdate()=>AdvanceWorld(story.Clock,Min(.084f,Time.deltaTime));
        void AdvanceWorld(float currentTime,float dt){
            if(!game.Local||!story||actors==null||actors.Length!=4)return;
            if(runId!=story.Round)NewRound();
            if(game.Surveying){
                if(active)active.gameObject.SetActive(false);return;
            }
            if(dt<=0)return;
            clock=currentTime;
            var record=story.Progress;
            bool west=record.Done(Leaf.ClockCards),east=record.Done(Leaf.Tracing);
            int clues=0;
            for(uint v=(record.solved>>2)&16383;v!=0;v&=v-1)clues++;
            float surfaceTime=Max(0,clock-(game.passage?game.passage.BelowSeconds:0));
            int stage=(surfaceTime>=60*climax||west&&east)?3:
                (surfaceTime>=60*hunt||(west||east)&&clues>=8)?2:
                (surfaceTime>=60*signs||clues>=3)?1:0;
            bool increased=stage>Stage;
            Stage=stage;
            Pressure=Max(Clamp01(surfaceTime/(climax*60)),Min(.965f,clues/14f));
            if(Host){
                if(increased&&roll!=null)waitFor=Min(waitFor,clock+Pick(7.2f,13.7f));
                if(story.Ending){pose=new EncounterFrame{broken=pose.broken,panes=pose.panes};focus=null;}
                else Tick(dt);
                pose.stage=(byte)Stage;pose.pressure=(byte)RoundToInt(Pressure*255);
                pose.target=committed&&Ready(focus)&&!strikePaid?(focus.IsSpawned?focus.OwnerClientId+1:1UL):0;
                if(game.hostBody&&(!pose.Visible||clock-lastReport>=.055f||game.hostBody.Presence.target!=pose.target||game.hostBody.Presence.move!=pose.move||game.hostBody.Presence.frozen!=pose.frozen||game.hostBody.Presence.sounded!=pose.sounded)){
                    lastReport=clock;
                    if(!game.hostBody.Presence.Equals(pose))game.hostBody.Share(pose);
                }
            }else{
                pose=game.hostBody?game.hostBody.Presence:default;
                Stage=pose.stage;Pressure=pose.pressure/255f;
            }
            UpdateSashes(pose.panes);
            if(view&&view.enabled)Present(dt);
        }
        void Present(float dt){
            Glazing(pose.broken);
            if(!pose.Visible||story.Ending){
                if(active)active.gameObject.SetActive(false);
                active=null;return;
            }
            if(pose.variant>=actors.Length)return;
            var a=actors[pose.variant];
            if(!a)return;
            bool snap=a!=active||token!=pose.serial;
            if(snap){
                if(active&&active!=a)active.gameObject.SetActive(false);
                active=a;token=pose.serial;
            }
            float t=Host||snap||pose.frozen?1:1-Exp(-21*dt);
            shown=Vector3.Lerp(shown,pose.feet,t);
            yaw=LerpAngle(yaw,pose.heading,t);
            a.transform.SetPositionAndRotation(shown,Quaternion.Euler(0,yaw,0));
            if(!a.gameObject.activeSelf)a.gameObject.SetActive(true);
            float extension=pose.move!=Reach?0:SmoothStep(0,1,Age/.218f)*(1-SmoothStep(0,1,(Age-.274f)/.6f));
            a.SetRestraint(pose.frozen,pose.confined);
            a.Pose(clock,pose.distance,pose.pace,pose.lean,pose.attention,pose.bend,extension);
            if(pose.breach>0)a.EnterWindow(pose.breach,pose.seatEye);
        }
        void Cue(Echo sound,Vector3 where){
            bool urgent=sound==Echo.Clutch||sound==Echo.Death||sound==Echo.DoorShock||sound==Echo.Window||sound==Echo.Rush;
            if(!Host||!urgent&&clock-pose.sounded<1.1f)return;
            pose.sound=sound;pose.soundAt=where;pose.sounded=clock;
            if(sound==Echo.Clutch||sound==Echo.Window||sound==Echo.DoorShock||sound==Echo.Bough||sound==Echo.Glass||sound==Echo.Lock)Frights++;
        }
        void Enter(Bearing mode){
            pose.move=mode;pose.began=clock;path.Reset();stuck=0;
            if(mode==Rush)panicAfter=clock+Pick(26,38);
        }
    }
}
