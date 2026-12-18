using UnityEngine;
using UnityEngine.InputSystem;

namespace Alder
{
    public sealed partial class AlderGame
    {
        // The project uses the Input System exclusively. Draw and hit-test
        // against the same logical panel, including in a resized Game view.
        const float PanelWidth=592,PanelHeight=492;
        static readonly Rect LanTab=new Rect(28,94,262,37);
        static readonly Rect OnlineTab=new Rect(302,94,262,37);
        static readonly Rect HostButton=new Rect(28,166,164,44);
        static readonly Rect AddressBox=new Rect(204,166,192,44);
        static readonly Rect JoinButton=new Rect(408,166,156,44);
        static readonly Rect LeaveButton=new Rect(28,166,536,44);
        static readonly Rect CopyCodeButton=new Rect(204,166,158,44);
        static readonly Rect HostLeaveButton=new Rect(374,166,190,44);
        static readonly Rect MicButton=new Rect(28,248,536,52);
        static readonly Rect ResumeButton=new Rect(28,424,536,43);
        bool onlineTab,editing,selected;
        string invite="";
        int caret;
        float copiedUntil;
        Vector2 pointer;
        GUIStyle connectionStyle,inviteStyle;
        bool Busy=>RelayBusy||connecting||leaving;
        bool SharingCode=>OnlineSession&&session&&session.IsHost&&!string.IsNullOrEmpty(RelayCode);
        string Destination
        {
            get=>onlineTab?invite:address;
            set{if(onlineTab)invite=value;else address=value;}
        }
        int EntryLimit=>onlineTab?MaxCodeLength:15;
        float LetterWidth=>onlineTab?13:10;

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
        Keyboard textKeyboard;
        void ListenForText(Keyboard keyboard)
        {
            if(textKeyboard==keyboard)return;
            if(textKeyboard!=null)textKeyboard.onTextInput-=ReceiveText;
            textKeyboard=keyboard;
            if(keyboard!=null)keyboard.onTextInput+=ReceiveText;
        }
        void OnDisable()=>ListenForText(null);
        // Unity delivers text in entry order even when several keys arrive
        // during one frame. Keep control shortcuts out of the input field.
        void ReceiveText(char value)
        {
            var k=textKeyboard;
            if(!menu||!editing||session||Busy||k==null||k.ctrlKey.isPressed||
                k.leftMetaKey.isPressed||k.rightMetaKey.isPressed)return;
            char c=char.ToUpperInvariant(value);
            if(c>='0'&&c<='9'||onlineTab&&c>='A'&&c<='Z')TypeAddress(c);
            else if(!onlineTab&&(c=='.'||c==','))TypeAddress('.');
        }
        void SetMenu(bool open)
        {
            menu=open;editing=selected=false;wasOn=false;prompt=null;
            ListenForText(open?Keyboard.current:null);
            if(session)onlineTab=OnlineSession;
            copiedUntil=0;
            Capture(!open);
        }
        void SwitchNetwork(bool online)
        {
            onlineTab=online;editing=selected=false;status="Playing solo";
        }
        void SelectAddress()
        {
            editing=selected=true;caret=Destination.Length;
        }
        void JoinAddress()
        {
            if(onlineTab)
            {
                editing=selected=false;
                JoinOnline(invite);
                if(!Busy&&!session)SelectAddress();
                return;
            }
            // Reject legacy abbreviated and octal forms accepted by IPAddress.TryParse.
            string[] octets=address.Split('.');
            bool valid=octets.Length==4;
            foreach(string part in octets)
                valid&=part.Length>0&&part.Length<=3&&(part.Length==1||part[0]!='0')&&byte.TryParse(part,out _);
            if(!valid){status="Enter four numbers from 0 to 255, separated by dots.";SelectAddress();return;}
            editing=selected=false;
            Connect(false,address);
        }
        void PasteDestination(string text)
        {
            text=(text??"").Trim();
            if(onlineTab)text=text.Replace(" ","").Replace("-","").ToUpperInvariant();
            bool valid=text.Length>0&&text.Length<=EntryLimit;
            foreach(char c in text)
                if(!(c>='0'&&c<='9')&&!(onlineTab?c>='A'&&c<='Z':c=='.')){valid=false;break;}
            if(!valid)
            {
                status=onlineTab?"Paste the host's join code. Use only letters and numbers.":"Copy a host IPv4 address, then paste it here.";
                return;
            }
            Destination=text;caret=text.Length;editing=true;selected=false;status="Playing solo";
        }
        void EditAddress(Keyboard k,bool modifier)
        {
            if(modifier&&k.vKey.wasPressedThisFrame){PasteDestination(GUIUtility.systemCopyBuffer);return;}
            if(k.tabKey.wasPressedThisFrame){SelectAddress();return;}
            if(!editing)return;
            if(modifier)
            {
                if(k.aKey.wasPressedThisFrame)SelectAddress();
                if(k.cKey.wasPressedThisFrame)GUIUtility.systemCopyBuffer=Destination;
                return;
            }
            if(k.leftArrowKey.wasPressedThisFrame||k.homeKey.wasPressedThisFrame)
            {caret=selected||k.homeKey.wasPressedThisFrame?0:Mathf.Max(0,caret-1);selected=false;}
            if(k.rightArrowKey.wasPressedThisFrame||k.endKey.wasPressedThisFrame)
            {caret=selected||k.endKey.wasPressedThisFrame?Destination.Length:Mathf.Min(Destination.Length,caret+1);selected=false;}
            bool back=k.backspaceKey.wasPressedThisFrame;
            if(back||k.deleteKey.wasPressedThisFrame)
            {
                if(selected){Destination="";caret=0;selected=false;}
                else if(back&&caret>0)Destination=Destination.Remove(--caret,1);
                else if(!back&&caret<Destination.Length)Destination=Destination.Remove(caret,1);
                status="Playing solo";
            }
        }
        void TypeAddress(char c)
        {
            if(selected){Destination="";caret=0;selected=false;}
            if(Destination.Length>=EntryLimit)return;
            Destination=Destination.Insert(caret++,c.ToString());status="Playing solo";
        }
        void MenuInput(Keyboard k,Mouse m)
        {
            ListenForText(k);
            pointer=m!=null?MenuPoint(m.position.ReadValue(),Screen.width,Screen.height):new Vector2(-1,-1);
            bool click=m!=null&&m.leftButton.wasPressedThisFrame;
            bool modifier=k!=null&&(k.ctrlKey.isPressed||k.leftMetaKey.isPressed||k.rightMetaKey.isPressed);
            if(Busy)
            {
                if(click&&!leaving&&LeaveButton.Contains(pointer))
                {
                    if(RelayBusy)CancelOnline();else Leave();
                }
                return;
            }
            if(click&&ResumeButton.Contains(pointer)){SetMenu(false);return;}
            if(click&&!AddressBox.Contains(pointer))editing=selected=false;

            // H, V, N and O are valid invite characters. Never turn one into
            // a mic toggle, a network switch or a host request while typing.
            bool shortcuts=k!=null&&!modifier&&!(editing&&onlineTab);
            if((click&&MicButton.Contains(pointer))||(shortcuts&&k.vKey.wasPressedThisFrame))
            {
                MicAllowed=!MicAllowed;
                if(!MicAllowed&&Local)Local.voice.StopTalking();
                return;
            }
            if(session)
            {
                var leave=SharingCode?HostLeaveButton:LeaveButton;
                if((click&&leave.Contains(pointer))||(shortcuts&&k.lKey.wasPressedThisFrame))Leave();
                else if(SharingCode&&((click&&CopyCodeButton.Contains(pointer))||(k!=null&&k.cKey.wasPressedThisFrame)))
                {
                    GUIUtility.systemCopyBuffer=RelayCode;
                    copiedUntil=Time.unscaledTime+1.75f;
                }
                return;
            }
            if((click&&LanTab.Contains(pointer))||(shortcuts&&k.nKey.wasPressedThisFrame)){SwitchNetwork(false);return;}
            if((click&&OnlineTab.Contains(pointer))||(shortcuts&&k.oKey.wasPressedThisFrame)){SwitchNetwork(true);return;}
            if(click&&AddressBox.Contains(pointer))
            {
                if(!editing)SelectAddress();
                else
                {
                    selected=false;
                    caret=Mathf.Clamp(Mathf.RoundToInt((pointer.x-AddressBox.x-12)/LetterWidth),0,Destination.Length);
                }
            }
            if(k!=null)EditAddress(k,modifier);
            if((click&&HostButton.Contains(pointer))||(shortcuts&&k.hKey.wasPressedThisFrame))
            {
                editing=selected=false;
                if(onlineTab)HostOnline();else Connect(true,"127.0.0.1");
                return;
            }
            if((click&&JoinButton.Contains(pointer))||(k!=null&&(k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame)))
                JoinAddress();
        }

        void CommandBox(Rect r,string text,string shortcut,bool main=false)
        {
            bool hover=r.Contains(pointer);
            var surface=main?(hover?Ivory:Ochre):(hover?Active:Ink);
            Box(r,main?surface:hover?Ochre:Edge,surface);
            bool showHint=!string.IsNullOrEmpty(shortcut);
            GUI.Label(new Rect(r.x+12,r.y,r.width-(showHint?66:24),r.height),text,main?primary:action);
            if(!showHint)return;
            var hint=new Rect(r.xMax-53,r.center.y-11,43,22);
            Fill(hint,main?new Color(.094f,.133f,.106f,.11f):Recess);
            GUI.Label(hint,shortcut,main?primaryKey:key);
        }
        void DrawAddress()
        {
            Box(AddressBox,editing||AddressBox.Contains(pointer)?Ochre:Edge,Recess);
            float x=AddressBox.x+12;
            string text=Destination;
            float width=LetterWidth;
            if(selected&&text.Length>0)
                Fill(new Rect(x-1,AddressBox.y+9,text.Length*width+2,26),new Color(.30f,.37f,.267f));
            for(int i=0;i<text.Length;i++)
                GUI.Label(new Rect(x+i*width-2,AddressBox.y,width+4,AddressBox.height),text[i].ToString(),digit);
            if(editing&&!selected&&Mathf.Repeat(Time.unscaledTime,1)<.6f)
                Fill(new Rect(x+caret*width,AddressBox.y+11,1.5f,22),Ochre);
            if(!editing&&text.Length==0)GUI.Label(new Rect(x,AddressBox.y,145,44),onlineTab?"Enter code":"Host IPv4 address",small);
            if(!editing&&text.Length*width<=140)GUI.Label(new Rect(AddressBox.xMax-37,AddressBox.y,30,44),"TAB",key);
        }
        void Binding(float x,float y,string shortcut,string task)
        {
            var r=new Rect(x,y,56,23);
            Box(r,Edge,Recess);GUI.Label(r,shortcut,key);
            GUI.Label(new Rect(x+65,y,98,23),task,caption);
        }
        void DrawNetworkTab(Rect r,string label,string hint,bool active)
        {
            bool hover=r.Contains(pointer);
            Box(r,active?Ochre:hover?Moss:Edge,active||hover?Active:Recess);
            if(active)Fill(new Rect(r.x+1,r.y+1,3,r.height-2),Ochre);
            GUI.Label(new Rect(r.x+14,r.y,r.width-68,r.height),label,active?action:caption);
            if(editing&&onlineTab)return;
            var badge=new Rect(r.xMax-39,r.center.y-10,28,20);
            Box(badge,active?Ochre:Edge,Recess);GUI.Label(badge,hint,key);
        }
        void DrawSession()
        {
            bool online=OnlineSession||onlineTab;
            if(Busy)
            {
                GUI.Label(new Rect(28,95,536,32),leaving?"ENDING SESSION":online?"ONLINE   /   UNITY RELAY":"LOCAL NETWORK",highlight);
                if(!leaving)CommandBox(LeaveButton,"Cancel connection","ESC");
                return;
            }
            if(session)
            {
                GUI.Label(new Rect(28,95,536,32),OnlineSession?"ONLINE   /   UNITY RELAY":"LAN   /   LOCAL NETWORK",highlight);
                if(SharingCode)
                {
                    GUI.Label(new Rect(28,141,500,21),"JOIN CODE",highlight);
                    Box(HostButton,Ochre,Recess);
                    inviteStyle??=LabelStyle(22,Ivory,true,true);
                    inviteStyle.fontSize=22;
                    var codeText=new GUIContent(RelayCode);
                    while(inviteStyle.fontSize>11&&inviteStyle.CalcSize(codeText).x>HostButton.width-8)
                        inviteStyle.fontSize--;
                    GUI.Label(HostButton,codeText,inviteStyle);
                    CommandBox(CopyCodeButton,Time.unscaledTime<copiedUntil?"Copied":"Copy code","C");
                    CommandBox(HostLeaveButton,"End session","L");
                    GUI.Label(new Rect(29,215,535,22),"Share this code privately. It expires when you stop hosting.",small);
                }
                else CommandBox(LeaveButton,session.IsHost?"End session":"Leave session","L");
                return;
            }
            DrawNetworkTab(LanTab,"Local network","N",!onlineTab);
            DrawNetworkTab(OnlineTab,"Online","O",onlineTab);
            GUI.Label(new Rect(AddressBox.x+1,141,205,21),onlineTab?"JOIN CODE":"HOST IPv4 ADDRESS",highlight);
            CommandBox(HostButton,onlineTab?"Host Online":"Host LAN",editing&&onlineTab?null:"H");
            DrawAddress();
            CommandBox(JoinButton,onlineTab?"Join Online":"Join LAN","Enter");
            string hint=onlineTab?"Host to get a private join code, or paste a code with Ctrl + V.":"Use the same network and enter the host's local IPv4 address.";
            GUI.Label(new Rect(29,215,535,22),hint,small);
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
                GUI.Label(new Rect(28,13,320,37),"Alder Reach",title);
                for(int i=0;i<4;i++)Fill(new Rect(444+i*5,39-i*4,3,4+i*4),i<2||session?Ochre:Edge);
                GUI.Label(new Rect(473,22,98,26),"CHANNEL 06",highlight);
                bool connected=session&&session.IsConnectedClient&&!Busy;
                string line=status;
                if(connected)
                {
                    string location=OnlineSession?(session.IsHost?"Hosting online":"Joined online"):(session.IsHost?"Hosting on LAN":"Joined "+address);
                    line=location+"    /    "+session.ConnectedClientsIds.Count+" of "+PlayerLimit+" connected";
                }
                else if(!Busy&&status=="Playing solo")line="Playing solo    /    Host up to "+PlayerLimit+" players";
                connectionStyle??=new GUIStyle(caption){wordWrap=true};
                GUI.Label(new Rect(29,48,535,39),line,connectionStyle);
                DrawSession();
                if(!Busy&&MicButton.Contains(pointer))Fill(MicButton,Active);
                GUI.Label(new Rect(30,250,303,21),"Microphone",action);
                GUI.Label(new Rect(30,272,435,23),"Open mic nearby (18 m). Hold right mouse for radio.",small);
                GUI.Label(new Rect(487,261,37,25),MicAllowed?"ON":"OFF",MicAllowed?highlight:small);
                if(!Busy&&!(editing&&onlineTab))
                {
                    var box=new Rect(526,262,32,23);
                    Box(box,MicAllowed?Ochre:Edge,Recess);GUI.Label(box,"V",key);
                }
                Fill(new Rect(28,312,536,1),Edge);
                Binding(28,328,"WASD","Walk");Binding(212,328,"Shift","Sprint");Binding(396,328,"Space","Jump");
                Binding(28,360,"F","Flashlight");Binding(212,360,"M","Map");Binding(396,360,"E","Interact");
                if(inquiry)GUI.Label(new Rect(29,391,533,25),"Scroll   /   Switch light or flare      Left click   /   Fire      J   /   Papers",small);
                if(Busy)GUI.Label(ResumeButton,leaving?"Returning to solo…":"Waiting for connection…",small);
                else CommandBox(ResumeButton,"Resume","ESC",true);
            }
            finally{GUI.matrix=prev;}
        }
    }
}
