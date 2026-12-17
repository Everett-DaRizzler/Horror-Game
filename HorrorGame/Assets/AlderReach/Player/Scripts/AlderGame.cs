using System;
using System.Net;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Alder
{
    // The one scene camera belongs to this computer. Network prefabs never contain a camera or listener.
    [RequireComponent(typeof(AlderSurvey),typeof(Camera),typeof(AudioListener))]
    public sealed class AlderGame : MonoBehaviour
    {
        public ReachPlayer player;
        public Texture2D chart;
        public Transform marketDoor;
        public AccessPoint[] access=Array.Empty<AccessPoint>();
        internal ReachPlayer hostBody;
        public NightShift inquiry {get;private set;}
        public bool PausedForReading=>menu||MapVisible||(inquiry&&inquiry.HoldingPage);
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
        }
        void Start(){Solo();Capture(true);}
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
            Local=avatar;connecting=false;MapVisible=false;SetMenu(false);
            Follow(avatar);
        }
        public void Rescue(){if(Local)Local.ReturnToStart();}
        public void Follow(ReachPlayer actor)
        {
            if(Surveying||Local!=actor)return;
            var t=actor.transform;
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
            if(session){if(session.IsListening)session.Shutdown();Destroy(session.gameObject);}
            Application.runInBackground=previousBackground;Cursor.lockState=oldLock;Cursor.visible=oldVisible;
        }
        public bool Connect(bool host,string ip,bool loopbackOnly=false)
        {
            if(session||Surveying)return false;
            if(!IPAddress.TryParse(ip,out var parsed)||parsed.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork)
            {status="Enter the host's IPv4 address.";return false;}
            var go=new GameObject("Alder Reach   /   LAN session");go.SetActive(false);
            var transport=go.AddComponent<UnityTransport>();
            session=go.AddComponent<NetworkManager>();
            session.NetworkConfig=new NetworkConfig{
                PlayerPrefab=player.gameObject,NetworkTransport=transport,TickRate=30,
                EnableSceneManagement=false,ConnectionApproval=true,ProtocolVersion=11};
            transport.SetConnectionData(host?"127.0.0.1":ip,Port,host?(loopbackOnly?"127.0.0.1":"0.0.0.0"):null);
            go.SetActive(true);
            Array.Clear(occupants,0,occupants.Length);
            if(host)session.ConnectionApprovalCallback=Approve;
            session.OnClientDisconnectCallback+=Disconnected;
            if(Local){Local.voice.StopTalking();Local.gameObject.SetActive(false);Destroy(Local.gameObject);Local=null;}
            Application.runInBackground=true;connecting=true;since=Time.realtimeSinceStartup;
            if(inquiry)inquiry.ResetRound();
            Sync(default,default,true);SetDoor(true);weather.Apply(0);weather.torch.enabled=false;
            bool ok=false;
            try{ok=host?session.StartHost():session.StartClient();}
            catch(Exception ex){Debug.LogException(ex);}
            if(!ok){Leave("Could not open the session.");return false;}
            status=host?"Hosting on port 7777":"Connecting to "+ip;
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
        void Disconnected(ulong id)
        {
            if(!session||leaving)return;
            if(session.IsServer&&id!=NetworkManager.ServerClientId){
                int slot=ArrivalSlot(id);
                if(slot>0)occupants[slot]=0;
                return;
            }
            status=session.DisconnectReason==FullSession?FullSession:"Disconnected. Returning to solo.";
            returnSolo=true;
        }
        public void Leave(string message="Playing solo")
        {
            if(!session)return;
            Array.Clear(occupants,0,occupants.Length);status=message;connecting=false;leaving=true;returnSolo=false;MicAllowed=false;
            session.OnClientDisconnectCallback-=Disconnected;
            if(Local){Local.voice.StopTalking();Local=null;}
            session.Shutdown();
        }
        public void Survey(bool enabled)
        {
            if(session||!Local)return;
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
        // The project uses the Input System exclusively. Runtime IMGUI has no input
        // events in that mode, so Update and the renderer share these panel coordinates.
        const float PanelWidth=552,PanelHeight=412;
        static readonly Rect HostButton=new Rect(28,114,144,42);
        static readonly Rect AddressBox=new Rect(184,114,208,42);
        static readonly Rect JoinButton=new Rect(404,114,120,42);
        static readonly Rect LeaveButton=new Rect(28,114,496,42);
        static readonly Rect MicButton=new Rect(28,169,496,52);
        static readonly Rect ResumeButton=new Rect(28,344,496,43);
        bool editing,selected;
        int caret;
        Vector2 pointer;

        static float MenuScale(float w,float h)
        {
            return Mathf.Max(.001f,Mathf.Min(Mathf.Clamp(h/900f,1f,1.5f),
                Mathf.Min(w/(PanelWidth+22f),h/(PanelHeight+22f))));
        }
        static Vector2 MenuPoint(Vector2 screen,float w,float h)
        {
            float scale=MenuScale(w,h);
            return new Vector2((screen.x-w*.5f)/scale+PanelWidth*.5f,
                (h*.5f-screen.y)/scale+PanelHeight*.5f);
        }
        void SetMenu(bool open)
        {
            menu=open;editing=selected=false;wasOn=false;prompt=null;
            Capture(!open);
        }
        void SelectAddress()
        {
            editing=selected=true;caret=address.Length;
        }
        void JoinAddress()
        {
            // Reject legacy abbreviated and octal forms accepted by IPAddress.TryParse.
            string[] octets=address.Split('.');
            bool valid=octets.Length==4;
            foreach(string part in octets)
                valid&=part.Length>0&&part.Length<=3&&(part.Length==1||part[0]!='0')&&byte.TryParse(part,out _);
            if(!valid){status="Enter four numbers from 0 to 255, separated by dots.";SelectAddress();return;}
            editing=selected=false;
            Connect(false,address);
        }
        void EditAddress(Keyboard k,bool modifier)
        {
            if(modifier&&k.vKey.wasPressedThisFrame)
            {
                var text=(GUIUtility.systemCopyBuffer??"").Trim();
                bool numeric=text.Length>0&&text.Length<=15;
                foreach(char c in text)if(c!='.'&&(c<'0'||c>'9')){numeric=false;break;}
                if(numeric)
                {
                    address=text;caret=text.Length;editing=true;selected=false;status="Playing solo";
                }
                else status="Copy a host IPv4 address, then paste it here.";
                return;
            }
            if(k.tabKey.wasPressedThisFrame){SelectAddress();return;}
            if(!editing)return;
            if(modifier)
            {
                if(k.aKey.wasPressedThisFrame)SelectAddress();
                if(k.cKey.wasPressedThisFrame)GUIUtility.systemCopyBuffer=address;
                return;
            }
            if(k.leftArrowKey.wasPressedThisFrame||k.homeKey.wasPressedThisFrame)
            {caret=selected||k.homeKey.wasPressedThisFrame?0:Mathf.Max(0,caret-1);selected=false;}
            if(k.rightArrowKey.wasPressedThisFrame||k.endKey.wasPressedThisFrame)
            {caret=selected||k.endKey.wasPressedThisFrame?address.Length:Mathf.Min(address.Length,caret+1);selected=false;}
            bool back=k.backspaceKey.wasPressedThisFrame;
            if(back||k.deleteKey.wasPressedThisFrame)
            {
                if(selected){address="";caret=0;selected=false;}
                else if(back&&caret>0)address=address.Remove(--caret,1);
                else if(!back&&caret<address.Length)address=address.Remove(caret,1);
                status="Playing solo";
            }
            // The number row and keypad place zero at different ends in the Key enum.
            for(int i=0;i<10;i++)
            {
                Key row=i==0?Key.Digit0:(Key)((int)Key.Digit1+i-1);
                Key pad=i==0?Key.Numpad0:(Key)((int)Key.Numpad1+i-1);
                if(k[row].wasPressedThisFrame||k[pad].wasPressedThisFrame)TypeAddress((char)('0'+i));
            }
            if(k.periodKey.wasPressedThisFrame||k.numpadPeriodKey.wasPressedThisFrame)TypeAddress('.');
        }
        void TypeAddress(char c)
        {
            if(selected){address="";caret=0;selected=false;}
            if(address.Length>=15)return;
            address=address.Insert(caret++,c.ToString());status="Playing solo";
        }
        void MenuInput(Keyboard k,Mouse m)
        {
            pointer=m!=null?MenuPoint(m.position.ReadValue(),Screen.width,Screen.height):new Vector2(-1,-1);
            bool click=m!=null&&m.leftButton.wasPressedThisFrame;
            bool modifier=k!=null&&(k.ctrlKey.isPressed||k.leftMetaKey.isPressed||k.rightMetaKey.isPressed);
            if(connecting)
            {
                if(click&&LeaveButton.Contains(pointer))Leave();
                return;
            }
            if(click&&ResumeButton.Contains(pointer)){SetMenu(false);return;}
            if(click&&!AddressBox.Contains(pointer))editing=selected=false;
            if((click&&MicButton.Contains(pointer))||(k!=null&&!modifier&&k.vKey.wasPressedThisFrame))
            {
                MicAllowed=!MicAllowed;
                if(!MicAllowed&&Local)Local.voice.StopTalking();
                return;
            }
            if(session)
            {
                if((click&&LeaveButton.Contains(pointer))||(k!=null&&!modifier&&k.lKey.wasPressedThisFrame))Leave();
                return;
            }
            if(click&&AddressBox.Contains(pointer))
            {
                if(!editing)SelectAddress();
                else
                {
                    selected=false;
                    caret=Mathf.Clamp(Mathf.RoundToInt((pointer.x-AddressBox.x-12)/10f),0,address.Length);
                }
            }
            if(k!=null)EditAddress(k,modifier);
            if((click&&HostButton.Contains(pointer))||(k!=null&&!modifier&&k.hKey.wasPressedThisFrame))
            {editing=selected=false;Connect(true,"127.0.0.1");return;}
            if((click&&JoinButton.Contains(pointer))||(k!=null&&(k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame)))
                JoinAddress();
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
                bool retry=menu&&status!="Playing solo";
                var result=status;Solo();status=result;if(retry)SetMenu(true);return;
            }
            if(connecting&&Time.realtimeSinceStartup-since>12){Leave("Host timed out.");return;}
            if(marketDoor)
            {
                bool moving=angle!=0;
                angle=Mathf.MoveTowards(angle,DoorOpen?-88:0,117*dt);
                marketDoor.localRotation=Quaternion.Euler(0,angle,0);
                if(moving&&angle==0&&!DoorOpen&&Local&&hardware)hardware.MarketShut(marketDoor);
            }
            var k=Keyboard.current;var m=Mouse.current;
            if(Local&&Local.Incapacitated){wasOn=false;prompt=null;return;}
            if(k!=null&&k.f8Key.wasPressedThisFrame&&!session){Survey(!Surveying);return;}
            if(Surveying)return;
            if(inquiry&&!menu&&inquiry.Handle(k,Application.isFocused)){
                wasOn=false;prompt=null;
                bool talking=Application.isFocused&&m!=null&&m.rightButton.isPressed&&!inquiry.IsFinale;
                Local.Equip(Local.Lamp,talking);Local.voice.SetTalk(MicAllowed&&!inquiry.IsFinale,Local.Speaking);
                Local.Drive(Vector2.zero,false,false,dt);return;
            }
            bool consumed=menu;
            if(Application.isFocused&&k!=null&&(k.f2Key.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame))
            {
                consumed=true;
                if(MapVisible)ShowMap(false);
                else if(menu&&connecting)Leave();
                else SetMenu(!menu);
            }
            else if(menu&&Application.isFocused)MenuInput(k,m);
            if(!Local||leaving)return;
            // Keep menu input from reaching the world on the frame the panel closes.
            bool active=Application.isFocused&&k!=null&&m!=null&&!menu&&!consumed;
            if(active&&k.mKey.wasPressedThisFrame)ShowMap(!MapVisible);
            active&=!MapVisible;
            Vector2 axis=Vector2.zero;
            if(active)
            {
                var delta=m.delta.ReadValue();
                if(wasOn)Local.SetAim(Local.Yaw+.105f*delta.x,Local.Pitch-.105f*delta.y);
                axis=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
            }
            wasOn=active;
            Local.Equip(active&&k.fKey.wasPressedThisFrame?!Local.Lamp:Local.Lamp,active&&m.rightButton.isPressed);
            Local.voice.SetTalk(MicAllowed&&!menu&&!consumed,Local.Speaking);
            Local.Drive(axis,active&&(k.leftShiftKey.isPressed||k.rightShiftKey.isPressed),active&&k.spaceKey.wasPressedThisFrame,dt);
            prompt=active?Inspect(k.eKey.wasPressedThisFrame):null;
        }
        public string Inspect(bool use)
        {
            if(!Local||Local.Incapacitated)return null;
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
        void CommandBox(Rect r,string text,string shortcut,bool main=false)
        {
            bool hover=r.Contains(pointer);
            var surface=main?(hover?Ivory:Ochre):(hover?Active:Ink);
            Box(r,main?surface:hover?Ochre:Edge,surface);
            GUI.Label(new Rect(r.x+14,r.y,r.width-69,r.height),text,main?primary:action);
            var hint=new Rect(r.xMax-55,r.center.y-11,43,22);
            Fill(hint,main?new Color(.094f,.133f,.106f,.11f):Recess);
            GUI.Label(hint,shortcut,main?primaryKey:key);
        }
        void DrawAddress()
        {
            Box(AddressBox,editing||AddressBox.Contains(pointer)?Ochre:Edge,Recess);
            float x=AddressBox.x+12;
            if(selected&&address.Length>0)
                Fill(new Rect(x-1,AddressBox.y+8,address.Length*10+2,26),new Color(.30f,.37f,.267f));
            for(int i=0;i<address.Length;i++)
                GUI.Label(new Rect(x+i*10-2,AddressBox.y,14,AddressBox.height),address[i].ToString(),digit);
            if(editing&&!selected&&Mathf.Repeat(Time.unscaledTime,1)<.6f)
                Fill(new Rect(x+caret*10,AddressBox.y+10,1.5f,22),Ochre);
            if(!editing&&address.Length==0)GUI.Label(new Rect(x,AddressBox.y,145,42),"Host IPv4 address",small);
            if(!editing)GUI.Label(new Rect(AddressBox.xMax-37,AddressBox.y,30,42),"TAB",key);
        }
        void Binding(float x,float y,string shortcut,string task)
        {
            var r=new Rect(x,y,56,23);
            Box(r,Edge,Recess);GUI.Label(r,shortcut,key);
            GUI.Label(new Rect(x+65,y,89,23),task,caption);
        }
        void DrawMenu(float w,float h)
        {
            Fill(new Rect(0,0,w,h),new Color(.006f,.017f,.014f,.59f));
            var prev=GUI.matrix;
            float scale=MenuScale(w,h);
            GUI.matrix=Matrix4x4.TRS(new Vector3((w-PanelWidth*scale)*.5f,(h-PanelHeight*scale)*.5f,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                Fill(new Rect(4,7,PanelWidth,PanelHeight),new Color(0,0,0,.32f));
                Box(new Rect(0,0,PanelWidth,PanelHeight),Edge,Ink);
                Fill(new Rect(28,0,71,3),Ochre);
                GUI.Label(new Rect(28,15,320,37),"Alder Reach",title);
                for(int i=0;i<4;i++)Fill(new Rect(404+i*5,41-i*4,3,4+i*4),i<2||session?Ochre:Edge);
                GUI.Label(new Rect(433,24,98,26),"CHANNEL 06",highlight);
                bool connected=session&&session.IsConnectedClient&&!leaving;
                string line=connected?(session.IsHost?"Hosting on LAN":"Joined "+address)+"    /    "+
                    session.ConnectedClientsIds.Count+" of "+PlayerLimit+" connected":
                    status=="Playing solo"?"Playing solo    /    Host up to "+PlayerLimit+" players on LAN":status;
                GUI.Label(new Rect(29,51,495,23),line,caption);
                Fill(new Rect(28,83,496,1),Edge);
                GUI.Label(new Rect(28,89,165,21),session?"SESSION":"LOCAL NETWORK",highlight);
                if(session)CommandBox(LeaveButton,connecting?"Cancel connection":"Leave session",connecting?"ESC":"L");
                else
                {
                    GUI.Label(new Rect(185,89,305,21),"HOST IPv4 ADDRESS",highlight);
                    CommandBox(HostButton,"Host LAN","H");DrawAddress();
                    CommandBox(JoinButton,"Join","Enter");
                }
                if(!connecting&&MicButton.Contains(pointer))Fill(MicButton,Active);
                GUI.Label(new Rect(30,171,303,21),"Microphone",action);
                GUI.Label(new Rect(30,193,409,23),"Open mic nearby (18 m). Hold right mouse for radio.",small);
                GUI.Label(new Rect(447,182,37,25),MicAllowed?"ON":"OFF",MicAllowed?highlight:small);
                var box=new Rect(486,183,32,23);
                Box(box,MicAllowed?Ochre:Edge,Recess);GUI.Label(box,"V",key);
                Fill(new Rect(28,232,496,1),Edge);
                Binding(28,248,"WASD","Walk");Binding(198,248,"Shift","Sprint");Binding(368,248,"Space","Jump");
                Binding(28,280,"F","Flashlight");Binding(198,280,"M","Map");Binding(368,280,"E","Interact");
                if(inquiry)GUI.Label(new Rect(29,311,493,25),"J   /   Filed papers          M then Tab   /   Street directory",small);
                if(connecting)GUI.Label(ResumeButton,"Waiting for the host…",small);
                else CommandBox(ResumeButton,"Resume","ESC",true);
            }
            finally{GUI.matrix=prev;}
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
                    var msg="R O U T E   6     /     "+(Local.Deaths==1?"Back at the shelter":"Back at the shelter  ·  "+Local.Deaths);
                    float size=caption.CalcSize(new GUIContent(msg)).x;
                    GUI.Label(new Rect((w-size)*.5f,h*.65f,size+3,26),msg,caption);
                }
                return;
            }
            if(inquiry&&!menu&&inquiry.Draw(w,h)){VoiceLine(w,h);return;}
            if(MapVisible&&chart)
            {
                Fill(new Rect(0,0,w,h),new Color(.015f,.018f,.016f,.8f));
                // Preserve the paper dimensions even when Unity has resized the texture.
                const float aspect=3320f/2240;
                float x=Mathf.Min(w*.923f,h*.887f*aspect),y=x/aspect;
                var r=new Rect(.5f*(w-x),.5f*(h-y),x,y);
                GUI.DrawTexture(r,chart,ScaleMode.StretchToFill);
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
