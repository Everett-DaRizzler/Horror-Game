using System;
using System.Net;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    // The one scene camera belongs to this computer. Network prefabs never contain a camera or listener.
    [RequireComponent(typeof(AlderSurvey),typeof(Camera),typeof(AudioListener))]
    public sealed partial class AlderGame : MonoBehaviour
    {
        public ReachPlayer player;
        public Texture2D chart;
        public Transform marketDoor;
        public AccessPoint[] access=Array.Empty<AccessPoint>();
        internal ReachPlayer hostBody;
        public NightShift inquiry {get;private set;}
        public bool PausedForReading=>menu||MapVisible||CreationBusy||(inquiry&&inquiry.HoldingPage);
        public BoxCollider rangerMap;
        internal EntryAudio hardware;
        internal NightPresence presence;
        float transition;
        public void Transition() => transition=.24f;
        internal void Sync(ReachPlayer.AccessBits before, ReachPlayer.AccessBits after, bool instant)
        {
            for (int i=0;i<access.Length;i++)
            {
                var item=access[i];
                if(!item||(!instant&&before.Read(i)==after.Read(i)))continue;
                item.Apply(after.Read(i),instant);
                if(!instant)Click(item,false);
            }
        }
        internal void Click(AccessPoint point,bool locked)
        {
            if(!Local)return;
            if(!hardware){Local.foley.Cue(locked?"locked":"interact");return;}
            hardware.Interact(point,locked);
        }
        public Vector3 arrival=new Vector3(-5.25f,.18f,-3.4f);
        public ReachPlayer Local { get; private set; }
        public float Wetness => weather?weather.Wetness:0;
        public bool Surveying => survey && survey.enabled;
        public bool DoorOpen { get; private set; }=true;
        public bool MapVisible { get; private set; }
        public bool MicAllowed { get; private set; }
        public NetworkManager Session => session;
        const ushort Port=7777;
        NetworkManager session;
        public const int PlayerLimit=5;
        const string FullSession="Session full. All five places are taken.";
        // Reserve at approval time. NGO may approve multiple clients in the
        // same tick before the connected client list reflects any of them.
        readonly ulong[] occupants=new ulong[PlayerLimit];
        internal byte ArrivalSlot(ulong id){
            if(id==NetworkManager.ServerClientId)return 0;
            int index=Array.IndexOf(occupants,id,1);
            return index<0?(byte)0:(byte)index;
        }
        internal Vector3 StartPoint(int slot)=>arrival+(slot switch{
            1=>new Vector3(1.12f,0,.42f),
            2=>new Vector3(2.24f,0,0),
            3=>new Vector3(.56f,0,-1.12f),
            4=>new Vector3(1.68f,0,-1.12f),
            _=>Vector3.zero
        });
        internal static float StartYaw(int slot)=>slot==0?10.8f:9f;
        AlderSurvey survey;
        AlderWeather weather;
        Camera view;
        bool menu, connecting,leaving,returnSolo,captured,previousBackground,wasOn;
        float since,angle=-55;
        string address="127.0.0.1",status="Playing solo",prompt;
        GUIStyle title,caption,small,action,highlight,key,digit,primary,primaryKey;
        CursorLockMode oldLock;
        bool oldVisible;

        void Awake()
        {
            hardware=GetComponent<EntryAudio>();
            inquiry=GetComponent<NightShift>();
            presence=GetComponent<NightPresence>();
            view=GetComponent<Camera>();weather=GetComponent<AlderWeather>();
            survey=GetComponent<AlderSurvey>();survey.enabled=false;
            oldLock=Cursor.lockState;oldVisible=Cursor.visible;
            previousBackground=Application.runInBackground;
            weather.Apply(0);weather.torch.enabled=false;view.fieldOfView=67;
            view.nearClipPlane=.025f;
            FitSpurWagon();
            PrepareCreation();
        }
        // This valley uses mesh details and post-GBuffer wet tracks. It has no
        // HDRP decal materials. Let opaque Lit meshes write depth as they write
        // the GBuffer. HDRP still prepasses alpha-tested and forward objects.
        // Leave custom cameras and scenes with projected decals alone.
        HDAdditionalCameraData optimizedCamera;
        FrameSettings previousSettings;
        FrameSettingsOverrideMask previousOverrides;

        void ConfigureDepth()
        {
            if(!weather.storm || !view.TryGetComponent(out HDAdditionalCameraData hd) ||
               hd.customRenderingSettings || FindAnyObjectByType<DecalProjector>(FindObjectsInactive.Include))return;
            optimizedCamera=hd;
            previousSettings=hd.renderingPathCustomFrameSettings;
            previousOverrides=hd.renderingPathCustomFrameSettingsOverrideMask;
            hd.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.DepthPrepassWithDeferredRendering]=true;
            hd.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.DepthPrepassWithDeferredRendering,false);
            hd.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.Decals]=true;
            hd.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Decals,false);
            hd.customRenderingSettings=true;
        }

        void Start()
        {
            ConfigureDepth();
            // Preserve the camera's AA selection. Keep wet fringe, distant
            // branches and bright wires stable without a second sharpening pass.
            if(view.TryGetComponent(out UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData lens)
                &&lens.antialiasing==UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing)
            {
                lens.TAAQuality=UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData.TAAQualityLevel.High;
                lens.taaSharpenStrength=.39f;
                lens.taaAntiFlicker=.613f;
                lens.taaMotionVectorRejection=.16f;
                lens.taaHistorySharpening=.235f;
                lens.taaAntiHistoryRinging=true;
                lens.taaBaseBlendFactor=.893f;
                lens.dithering=true;
            }
            if(presence&&!GetComponent<PredatorView>())gameObject.AddComponent<PredatorView>();
            if(!TryGetComponent<RainSkin>(out _))gameObject.AddComponent<RainSkin>();
            if(!TryGetComponent<Roadside>(out _))gameObject.AddComponent<Roadside>();
            if(!TryGetComponent<TimberLine>(out _))gameObject.AddComponent<TimberLine>();
            if(!TryGetComponent<RainGlass>(out _))gameObject.AddComponent<RainGlass>();
            if(!TryGetComponent<InteriorPatina>(out _))gameObject.AddComponent<InteriorPatina>();
            if(!TryGetComponent<WetTracks>(out _))gameObject.AddComponent<WetTracks>();
            if(!TryGetComponent<FoundryFit>(out _))gameObject.AddComponent<FoundryFit>();
            Solo();Capture(true);
        }
        void Solo()
        {
            if(inquiry)inquiry.ResetRound();
            Sync(default,default,true);
            var actor=Instantiate(player,arrival,Quaternion.Euler(0,10.8f,0));
            actor.name="Walker   /   solo";
            actor.Bind(this,true);status="Playing solo";
        }
        public void Possess(ReachPlayer avatar)
        {
            Local=avatar;MapVisible=false;
            // Keep the panel up while an online host waits for the Relay bind.
            connecting=pendingCode!=null;
            SetMenu(connecting);
            Follow(avatar);
        }
        public void Rescue(){if(Local)Local.ReturnToStart();}
        public void Follow(ReachPlayer actor)
        {
            if(Surveying||Local!=actor||CreationCamera)return;
            var t=actor.transform;
            if(!actor.AlignDriverEye(transform))
                transform.SetPositionAndRotation(t.TransformPoint(0,1.692f+actor.body.bob,.124f),
                    Quaternion.Euler(actor.Pitch,actor.Yaw,0));
            if(actor.Incapacitated){
                float drop=actor.Collapse;
                transform.position-=Vector3.up*(actor.Seated?.12f:.88f)*drop;
                transform.rotation*=Quaternion.Euler(21*drop,0,-31*drop);
            }
        }
        public void SetDoor(bool open)
        {
            if(open==DoorOpen)return;
            DoorOpen=open;
            if(Local&&hardware)hardware.Market(marketDoor,open);
            else if(Local&&Vector3.Distance(Local.transform.position,marketDoor.position)<6)Local.foley.Cue("interact");
        }
        public void ShowMap(bool show)
        {
            if(MapVisible==show)return;
            MapVisible=show;
            if(show&&inquiry)inquiry.OpenMap();
            if(Local)Local.foley.Cue("map");
        }
        void Capture(bool active)
        {
            captured=active;
            Cursor.lockState=active?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!active;
        }
        void OnApplicationFocus(bool focus)
        {
            if(!focus&&Local){Local.Equip(Local.Lamp,false);Local.voice.StopTalking();}
            if(focus&&captured&&!menu&&!Surveying)Capture(true);
        }
        void OnDestroy()
        {
            if(optimizedCamera)
            {
                optimizedCamera.renderingPathCustomFrameSettings=previousSettings;
                optimizedCamera.renderingPathCustomFrameSettingsOverrideMask=previousOverrides;
                optimizedCamera.customRenderingSettings=false;
            }
            ClearOnline();
            if(session)
            {
                DetachSession();
                if(session.IsListening&&!session.ShutdownInProgress)session.Shutdown();
                Destroy(session.gameObject);
            }
            Application.runInBackground=previousBackground;Cursor.lockState=oldLock;Cursor.visible=oldVisible;
        }
        public bool Connect(bool host,string ip,bool loopbackOnly=false)
        {
            if(session||RelayBusy||Surveying)return false;
            if(!IPAddress.TryParse(ip,out var parsed)||parsed.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork)
            {status="Enter the host's IPv4 address.";return false;}
            return StartConnection(host,t=>t.SetConnectionData(host?"127.0.0.1":ip,Port,
                host?(loopbackOnly?"127.0.0.1":"0.0.0.0"):null),host?"Hosting on port 7777":"Connecting to "+ip);
        }
        bool StartConnection(bool host,Action<UnityTransport> configure,string label)
        {
            var go=new GameObject(OnlineSession?"Alder Reach   /   Online session":"Alder Reach   /   LAN session");
            go.SetActive(false);
            var transport=go.AddComponent<UnityTransport>();
            session=go.AddComponent<NetworkManager>();
            session.NetworkConfig=new NetworkConfig{
                PlayerPrefab=player.gameObject,NetworkTransport=transport,TickRate=30,
                EnableSceneManagement=false,ConnectionApproval=true,ProtocolVersion=17};
            try{configure(transport);}
            catch(Exception)
            {
                Destroy(go);session=null;ClearOnline();
                Application.runInBackground=previousBackground;
                status="Could not configure the connection. Try again.";
                return false;
            }
            go.SetActive(true);
            Array.Clear(occupants,0,occupants.Length);
            if(host)session.ConnectionApprovalCallback=Approve;
            session.OnClientDisconnectCallback+=Disconnected;
            session.OnTransportFailure+=TransportFailed;
            if(Local){Local.voice.StopTalking();Local.gameObject.SetActive(false);Destroy(Local.gameObject);Local=null;}
            Application.runInBackground=true;connecting=true;since=Time.realtimeSinceStartup;
            if(inquiry)inquiry.ResetRound();
            Sync(default,default,true);SetDoor(true);weather.Apply(0);weather.torch.enabled=false;
            bool ok=false;
            try{ok=host?session.StartHost():session.StartClient();}
            catch(Exception ex){Debug.LogWarning("Session startup failed ("+ex.GetType().Name+").");}
            if(!ok){Leave("Could not open the session.");return false;}
            status=label;
            return true;
        }
        void Approve(NetworkManager.ConnectionApprovalRequest request,NetworkManager.ConnectionApprovalResponse reply)
        {
            ulong id=request.ClientNetworkId;
            int slot=ArrivalSlot(id);
            if(id!=NetworkManager.ServerClientId&&slot==0)
                slot=Array.IndexOf(occupants,0UL,1);
            reply.Pending=false;
            reply.Approved=reply.CreatePlayerObject=slot>=0;
            if(slot<0){reply.Reason=FullSession;return;}
            occupants[slot]=id;
            reply.Position=StartPoint(slot);
            reply.Rotation=Quaternion.Euler(0,StartYaw(slot),0);
        }
        void DetachSession()
        {
            session.OnClientDisconnectCallback-=Disconnected;
            session.OnTransportFailure-=TransportFailed;
        }
        void TransportFailed()
        {
            if(leaving)return;
            status=OnlineSession?"Relay connection lost. Host again or request a new code.":"Network connection lost.";
            returnSolo=true;
        }
        void Disconnected(ulong id)
        {
            if(!session||leaving||returnSolo)return;
            if(session.IsServer&&id!=NetworkManager.ServerClientId){
                int slot=ArrivalSlot(id);
                if(slot>0)occupants[slot]=0;
                return;
            }
            status=session.DisconnectReason==FullSession?FullSession:
                !OnlineSession?"Disconnected. Returning to solo.":
                connecting?"Couldn't join. The game may be full. Check the code and ask the host if a spot is open.":
                "Lost the online session. Check with the host and try again.";
            returnSolo=true;
        }
        public void Leave(string message="Playing solo")
        {
            if(RelayBusy){CancelOnline();return;}
            if(!session||leaving)return;
            ClearOnline();
            Array.Clear(occupants,0,occupants.Length);status=message;connecting=false;leaving=true;returnSolo=false;MicAllowed=false;
            DetachSession();
            if(Local){Local.voice.StopTalking();Local=null;}
            if(!session.ShutdownInProgress)session.Shutdown();
        }
        public void Survey(bool enabled)
        {
            if(session||RelayBusy||!Local)return;
            if(enabled)
            {
                ShowMap(false);if(inquiry)inquiry.Dismiss();menu=false;Capture(false);
                Local.voice.StopTalking();Local.Equip(Local.Lamp,false);
                Local.gameObject.SetActive(false);survey.enabled=true;survey.Go(0);
            }
            else{
                survey.enabled=false;Local.gameObject.SetActive(true);
                weather.torch.enabled=false;view.fieldOfView=67;Follow(Local);Capture(true);
            }
        }
        void Update()
        {
            float dt=Mathf.Min(.1f,Time.deltaTime);
            transition=Mathf.Max(0,transition-dt);
            if(returnSolo)Leave(status);
            if(leaving)
            {
                if(session&&(session.IsListening||session.ShutdownInProgress))return;
                if(session)Destroy(session.gameObject);
                session=null;leaving=false;Application.runInBackground=previousBackground;
                bool retry=status!="Playing solo";
                var result=status;Solo();status=result;if(retry)SetMenu(true);return;
            }
            MonitorRelay();
            if(connecting&&Time.realtimeSinceStartup-since>(OnlineSession?20:12))
            {
                Leave(!OnlineSession?"Host timed out.":pendingCode!=null?
                    "Relay timed out. Check your network and try again.":
                    "Join timed out. Check that the host is online, has room and sent the current code.");
                return;
            }
            if(marketDoor)
            {
                bool moving=angle!=0;
                angle=Mathf.MoveTowards(angle,DoorOpen?-88:0,117*dt);
                marketDoor.localRotation=Quaternion.Euler(0,angle,0);
                if(moving&&angle==0&&!DoorOpen&&Local&&hardware)hardware.MarketShut(marketDoor);
            }
            ReadControls(Application.isFocused,dt);
        }
        void ReadControls(bool focused,float dt)
        {
            var k=Keyboard.current;var m=Mouse.current;
            if(Local&&Local.Incapacitated){wasOn=false;prompt=null;return;}
            if(!menu&&Local&&CreationInput(k,focused)){
                wasOn=false;prompt=null;
                bool radio=!CreationCamera&&focused&&m!=null&&m.rightButton.isPressed;
                Local.Equip(Local.Lamp,radio);
                Local.voice.SetTalk(MicAllowed&&!CreationCamera,radio);
                if(!CreationCamera)Local.Drive(Vector2.zero,false,false,dt);
                return;
            }
            if(!InCreation&&k!=null&&k.f8Key.wasPressedThisFrame&&!session&&!RelayBusy){Survey(!Surveying);return;}
            if(Surveying)return;
            if(inquiry&&inquiry.IsFinale&&menu&&!connecting&&!RelayBusy)SetMenu(false);
            if(inquiry&&!InCreation&&!menu&&inquiry.Handle(k,focused)){
                wasOn=false;prompt=null;
                bool talking=focused&&m!=null&&m.rightButton.isPressed&&!inquiry.IsFinale;
                Local.Equip(Local.Lamp,talking);Local.voice.SetTalk(MicAllowed&&!inquiry.IsFinale,Local.Speaking);
                Local.Drive(Vector2.zero,false,false,dt);return;
            }
            bool consumed=menu;
            if(focused&&k!=null&&(k.f2Key.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame))
            {
                consumed=true;
                if(MapVisible)ShowMap(false);
                else if(menu&&RelayBusy)CancelOnline();
                else if(menu&&connecting)Leave();
                else SetMenu(!menu);
            }
            else if(menu&&focused)MenuInput(k,m);
            if(!Local||leaving)return;
            // Keep menu input from reaching the world on the frame the panel closes.
            bool active=focused&&k!=null&&m!=null&&!menu&&!consumed;
            if(active&&!InCreation&&k.mKey.wasPressedThisFrame)ShowMap(!MapVisible);
            active&=!MapVisible;
            Vector2 axis=Vector2.zero;
            if(active)
            {
                var delta=m.delta.ReadValue();
                if(wasOn)Local.SetAim(Local.Yaw+.105f*delta.x,Local.Pitch-.105f*delta.y);
                if(m.scroll.ReadValue().y!=0)Local.SelectFlare(!Local.FlareSelected);
                if(m.leftButton.wasPressedThisFrame&&Local.FlareSelected)Local.FireFlare();
                axis=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
            }
            wasOn=active;
            Local.Equip(active&&!Local.FlareSelected&&k.fKey.wasPressedThisFrame?!Local.Lamp:Local.Lamp,active&&m.rightButton.isPressed);
            Local.voice.SetTalk(MicAllowed&&!menu&&!consumed,Local.Speaking);
            Local.Drive(axis,active&&(k.leftShiftKey.isPressed||k.rightShiftKey.isPressed),active&&k.spaceKey.wasPressedThisFrame,dt);
            prompt=active?Inspect(k.eKey.wasPressedThisFrame):null;
        }
        public string Inspect(bool use)
        {
            if(!Local||Local.Incapacitated)return null;
            if(InCreation)return InspectCreation(use);
            if(InspectWagon(use,out var wagonHint))return wagonHint;
            if(inquiry&&!Local.Seated){var clue=inquiry.InspectNeighbour(use);if(clue!=null)return clue;}
            if(Local.Seated)
            {
                var car=Local.Car;
                if(use)Local.Use(car,Local.Side);
                return "Exit  ·  "+car.label;
            }
            bool solid=Physics.Raycast(transform.position,transform.forward,out var hit,2.55f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(inquiry&&inquiry.Focus(new Ray(transform.position,transform.forward),solid?hit.distance:2.55f,out var id)){
                if(use)inquiry.Open(id);
                return inquiry.Describe(id);
            }
            if(!solid)return null;
            if(hit.collider.TryGetComponent<AccessPoint>(out var target))
            {
                int side=1;
                if(target.kind==AccessPoint.Kind.Car)
                {
                    var local=target.transform.InverseTransformPoint(hit.point);
                    if(Mathf.Abs(local.x)<.62f||local.z<-.93f||local.z>1.29f)return null;
                    side=local.x>0?1:-1;
                    if(!target.CanBoard(Local.transform.position+Vector3.up*1.59f,side))return null;
                    if(Local.Occupied(target,side))return "Seat occupied";
                }
                if(use)Local.Use(target,side);
                return target.Hint(side);
            }
            if(hit.transform==marketDoor||hit.transform.IsChildOf(marketDoor))
            {
                if(use)Local.OperateDoor();
                return DoorOpen?"Close market door":"Open market door";
            }
            if(hit.collider==rangerMap||hit.transform.name.Contains("Route 6")||hit.transform.name.Contains("timetable"))
            {
                if(use)ShowMap(true);
                return "Read field map";
            }
            return null;
        }
        static readonly Color Ink=new Color(.042f,.081f,.074f);
        static readonly Color Ivory=new Color(.944f,.929f,.849f);
        static readonly Color Moss=new Color(.655f,.744f,.688f);
        static readonly Color Ochre=new Color(.894f,.712f,.416f);
        static readonly Color Edge=new Color(.221f,.294f,.258f);
        static readonly Color Recess=new Color(.028f,.057f,.052f);
        static readonly Color Active=new Color(.116f,.191f,.161f);

        GUIStyle LabelStyle(int size,Color color,bool bold=false,bool center=false)
        {
            var style=new GUIStyle(GUI.skin.label){
                padding=new RectOffset(),fontSize=size,wordWrap=false,clipping=TextClipping.Clip,
                fontStyle=bold?FontStyle.Bold:FontStyle.Normal,
                alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft};
            style.normal.textColor=color;
            return style;
        }
        void Styles()
        {
            if(title!=null)return;
            title=LabelStyle(28,Ivory,true);
            caption=LabelStyle(15,Ivory);
            small=LabelStyle(13,Moss);
            action=LabelStyle(15,Ivory,true);
            highlight=LabelStyle(12,Ochre,true);
            key=LabelStyle(12,Ivory,true,true);
            digit=LabelStyle(17,Ivory,false,true);
            primary=LabelStyle(16,Ink,true);
            primaryKey=LabelStyle(12,Ink,true,true);
        }
        static void Fill(Rect r,Color color){var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
        static void Box(Rect r,Color outline,Color color)
        {
            Fill(r,outline);Fill(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),color);
        }
        void OnGUI()
        {
            if(Surveying||Event.current.type!=EventType.Repaint)return;
            Styles();float w=Screen.width,h=Screen.height;
            Color dark=new Color(.027f,.051f,.048f,.96f);
            if(Local&&Local.Incapacitated){
                float a=Local.Blackout;
                Fill(new Rect(0,0,w,h),new Color(.005f,.007f,.009f,a));
                if(a>.98f){
                    var msg=InCreation?passage.ReturnLabel:"R O U T E   6     /     "+(Local.Deaths==1?"Back at the shelter":"Back at the shelter  ·  "+Local.Deaths);
                    float size=caption.CalcSize(new GUIContent(msg)).x;
                    GUI.Label(new Rect((w-size)*.5f,h*.65f,size+3,26),msg,caption);
                }
                return;
            }
            if(!menu&&DrawCreation(w,h))return;
            if(inquiry&&!InCreation&&!menu&&inquiry.Draw(w,h)){if(!inquiry.IsFinale)VoiceLine(w,h);return;}
            if(MapVisible&&chart)
            {
                Fill(new Rect(0,0,w,h),new Color(.015f,.018f,.016f,.8f));
                // Preserve the paper dimensions even when Unity has resized the texture.
                const float aspect=3320f/2240;
                float x=Mathf.Min(w*.923f,h*.887f*aspect),y=x/aspect;
                var r=new Rect(.5f*(w-x),.5f*(h-y),x,y);
                GUI.DrawTexture(r,chart,ScaleMode.StretchToFill);
                if(inquiry&&!inquiry.Ending)inquiry.MapLead(w,r.y);
                GUI.Label(new Rect(r.x,r.yMax+1,x,25),inquiry?"M   /   Fold map          TAB   /   Street directory":"M   /   Fold map",caption);VoiceLine(w,h);return;
            }
            if(menu){DrawMenu(w,h);return;}
            if(!Local)return;
            if(transition>0)Fill(new Rect(0,0,w,h),new Color(.012f,.015f,.018f,Mathf.SmoothStep(0,1,transition/.24f)));
            if(!string.IsNullOrEmpty(prompt))
            {
                var label=(prompt.EndsWith("Locked")||prompt=="Seat occupied"?"":"E   /   ")+prompt;
                float size=caption.CalcSize(new GUIContent(label)).x;
                float promptY=Local.Seated?h*.888f:h*.57f;
                Fill(new Rect(w/2-size/2-12,promptY,size+24,34),dark);
                GUI.Label(new Rect(w/2-size/2,promptY,size+2,34),label,caption);
            }
            if(Local.FlareSelected)
            {
                string help=Local.FlareReady?"FLARE   1 / 1     ·     Left click to fire":"FLARE   0 / 1     ·     Scroll for flashlight";
                float width=small.CalcSize(new GUIContent(help)).x;
                var origin=new Vector2(w-width-43,h-55);
                Fill(new Rect(origin.x-13,origin.y-6,width+26,32),dark);
                Fill(new Rect(origin.x-13,origin.y-6,3,32),Local.FlareReady?new Color(.92f,.235f,.136f):Edge);
                GUI.Label(new Rect(origin.x,origin.y,width+4,21),help,small);
            }
            VoiceLine(w,h);
        }
        void VoiceLine(float w,float h)
        {
            if(Local&&(Local.Speaking||(MicAllowed&&session)))
            {
                var line=!MicAllowed?"06   /   Mic off   ·   F2":Local.voice.Status;
                GUI.Label(new Rect(30,h-61,470,35),line,caption);
            }
        }
    }
}
