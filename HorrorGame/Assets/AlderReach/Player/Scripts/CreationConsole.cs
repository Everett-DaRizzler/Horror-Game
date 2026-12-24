using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using Mode=Alder.SluiceBoard.Instrument;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        int exhibit=-1,open=-1,cursor,showLog,archive,help=-1;
        float guideTime,recordUntil;
        bool indexOpen,guided;
        SluiceBoard attempt;
        readonly SluiceBoard[] saved=new SluiceBoard[Locks];
        void ResetRecords(){
            ResetArchive();System.Array.Clear(saved,0,saved.Length);
            archive=showLog=0;guideTime=recordUntil=0;
        }
        void DisplayRecord(int id){
            showLog=id;recordUntil=Now+10;
            // Give the whole group time to read before a fresh ambush.
            if(Authority)nextStir=Max(nextStir,recordUntil+1.5f);
            Sound((id+1)%4==0?1:3);
        }
        void CancelPage(){
            CloseArchive();exhibit=-1;open=-1;indexOpen=false;help=-1;guided=false;attempt=null;cursor=0;
        }
        internal bool InputFrame(Keyboard k,bool focused){
            if(!Travelling)return false;
            if(Film)return true;
            if(!focused||k==null)return Busy;
            if(k.mKey.wasPressedThisFrame||k.jKey.wasPressedThisFrame){
                if(open>=0||exhibit>=0||ArchiveVisible)CancelPage();
                indexOpen=!indexOpen;archive=Max(0,State.solved-1);return true;
            }
            if(!Busy)return false;
            if(k.escapeKey.wasPressedThisFrame||k.f2Key.wasPressedThisFrame){
                CancelPage();return true;
            }
            if(exhibit>=0){
                if(k.eKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame)CancelPage();
                return true;
            }
            if(ArchiveVisible){ArchiveKeys(k);return true;}
            int dx=(k.dKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame?1:0)-
                   (k.aKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame?1:0);
            int dy=(k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame?1:0)-
                   (k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame?1:0);
            bool engage=k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame;
            if(indexOpen){
                int last=Max(0,State.solved-1);
                archive=Clamp(archive+dx+4*dy,0,last);
                if(engage)CancelPage();
                return true;
            }
            var b=attempt;
            if(b==null){CancelPage();return true;}
            int x=cursor%b.N,y=cursor/b.N;
            cursor=(x+b.N+dx)%b.N+b.N*((y+b.Rows+dy)%b.Rows);
            if(k.rKey.wasPressedThisFrame){b.Reset();guided=false;help=-1;}
            if(k.backspaceKey.wasPressedThisFrame){b.Undo();help=-1;}
            if(k.hKey.wasPressedThisFrame){
                if(guideTime>Now){
                    if(b.Guidance<0&&!b.Solved)b.Reset();
                    guided=true;help=b.Guidance;
                }
                guideTime=Now+9;
            }
            if(engage){
                if(!b.Solved&&b.Press(cursor)){
                    Sound(4);
                    if(guided)help=b.Guidance;
                }
                if(b.Solved){
                    walker.Offer(open,b.Trace);
                }
            }
            return true;
        }
        internal string Inspect(bool use){
            if(State.phase!=2||!cave||!walker||Busy)return null;
            int index=State.solved;
            var pos=eye.transform.position;
            bool Aiming(Vector3 at){
                var d=at-pos;
                return d.sqrMagnitude<8.15f&&Vector3.Dot(d.normalized,eye.transform.forward)>.80f;
            }
            if(index==Locks&&Aiming(cave.Exit+Vector3.up*.9f)){
                if(Flood>0)return "Downstream flood interlock   /   "+Remaining();
                if(use)walker.Offer(Locks,"");
                return "Crawl through the storm grate";
            }
            int zone=cave.Zone(pos);
            if(Aiming(cave.EvidencePoint(zone))){
                if(use){exhibit=zone;recordUntil=0;Sound(4);}
                return "Inspect   /   "+specimens[zone];
            }
            for(int i=0;i<4;i++){
                int id=4*zone+i;
                if(!Aiming(cave.Station(zone,i)+Vector3.up*1.29f))continue;
                if(index==Locks&&zone==9){
                    if(use){OpenArchive(i);recordUntil=0;Sound(4);}
                    return ArchivePrompt(i);
                }
                if(id==index){
                    if(use){
                        open=id;
                        attempt=saved[id]??=new SluiceBoard(id);
                        cursor=0;help=-1;guided=false;guideTime=recordUntil=0;
                        Sound(4);
                    }
                    return "Work the regulator   /   "+names[zone];
                }
                if(id<index){
                    if(use){indexOpen=true;archive=id;}
                    return "Read recovered log   /   "+(id+1).ToString("00");
                }
                return "Offline   /   Find the amber light";
            }
            return null;
        }

        static readonly Color Ink=new Color(.027f,.054f,.058f,.99f);
        static readonly Color Plate=new Color(.093f,.145f,.149f,.99f);
        static readonly Color Brass=new Color(1,.706f,.286f);
        static readonly Color Chalk=new Color(.928f,.913f,.813f);
        static readonly Color Patina=new Color(.53f,.832f,.761f);
        static readonly Color Soft=new Color(.66f,.734f,.704f);
        static readonly Color Off=new Color(.018f,.029f,.034f);
        GUIStyle face;
        static void Quad(float x,float y,float w,float h,Color c){
            var old=GUI.color;GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
        }
        void Label(float x,float y,float w,float h,string value,int size,Color color,bool mid=false,bool bold=false){
            face??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),clipping=TextClipping.Clip,wordWrap=true};
            face.fontSize=size;face.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;face.normal.textColor=color;
            face.alignment=mid?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,w,h),value,face);
        }
        string Remaining()=>CeilToInt(Flood/60)+" min to low water";
        int lastStation=-1,lastDistance=-1;
        string lastDirection,lastHint;
        string Next(){
            int i=State.solved;var p=i<Locks?cave.Station(i/4,i%4):cave.Exit;
            var d=p-walker.transform.position;
            float bearing=DeltaAngle(walker.Yaw,Atan2(d.x,d.z)*Rad2Deg);
            string direction=Abs(bearing)>125?"behind":bearing< -36?"left":bearing>36?"right":"ahead";
            int metres=CeilToInt(d.magnitude);
            if(i==lastStation&&metres==lastDistance&&direction==lastDirection)return lastHint;
            lastStation=i;lastDirection=direction;lastDistance=metres;
            string name=i<Locks?"Amber regulator  "+(i+1).ToString("00"):"Outfall";
            return lastHint=name+"   /   "+metres+" m "+direction;
        }
        internal bool Draw(float w,float h){
            if(!walker||!game||!story||!surface)return false;
            if(State.phase==0)return false;
            if(Film){
                Quad(0,0,w,.087f*h,Color.black);Quad(0,.913f*h,w,.088f*h,Color.black);
                Quad(0,0,w,h,new Color(0,0,0,curtain));
                if(State.phase==1){
                    float t=Now-State.entry;
                    float fade=Ease(15.83f,16.6f,t)*(1-Ease(19.1f,19.91f,t));
                    if(fade>0){
                        Label(0,h*.375f,w,h*.09f,"CHAPTER 1.5",Max(16,RoundToInt(h*.03f)),new Color(.71f,.58f,.38f,fade),true,true);
                        Label(0,h*.447f,w,h*.135f,"THE CREATION",Max(28,RoundToInt(h*.067f)),new Color(.85f,.9f,.87f,fade),true,true);
                    }
                }else if(Now-State.exit>7)
                    Label(0,h*.8f,w,40,"CHAPTER 1     /     RIVER ROAD",19,Chalk,true,true);
                return true;
            }
            if(!cave||State.phase!=2)return false;
            var old=GUI.matrix;float scale=Min(w/1160,h/730);
            GUI.matrix=Matrix4x4.TRS(new Vector3(w*.5f-570*scale,h*.5f-354*scale,0),Quaternion.identity,Vector3.one*scale);
            try{
                if(exhibit>=0){
                    Quad(134,516,872,164,Ink);Quad(134,516,4,164,Brass);
                    Label(166,523,620,38,specimens[exhibit],20,Brass,false,true);
                    Label(851,523,145,38,"E    /    Close",16,Soft,true);
                    Label(166,562,804,101,tags[exhibit],19,Chalk);
                    return true;
                }
                if(Busy){
                    Quad(-3600,-3600,8800,8800,new Color(.001f,.009f,.01f,.74f));
                    Quad(0,0,1140,708,Ink);Quad(0,0,1140,4,Brass);
                    Label(34,15,805,45,"ALDER WATER DISTRICT    /    "+(indexOpen?"FIELD LEDGER":"PRESSURE CONTROL"),18,Brass,false,true);
                    Label(827,15,304,45,State.solved+" OF 40    ·    "+(Flood>0?Remaining():"Low water"),16,Soft);
                    Quad(30,68,1080,1,Plate);
                    if(indexOpen)DrawLedger();else if(ArchiveVisible)DrawArchive();else if(attempt!=null)DrawInstrument();
                    return true;
                }
                Quad(568,352,4,4,Chalk);
                Label(20,4,850,38,names[cave.Zone(walker.transform.position)]+"     /     "+Next(),17,Chalk,false,true);
                Label(869,4,268,38,"J   /   Log      M   /   Route",16,Soft,true);
                if(closeVisible)return false;
                if(recordUntil>Now&&!Threatened){
                    Quad(177,514,786,136,Ink);
                    Label(195,520,750,122,records[showLog],18,Chalk);
                }else if(State.solved==0&&Now<State.entry+Prologue+19)
                    Label(160,581,820,60,"Follow the amber lamps. Use E at panels and specimen tables.\nRun with Shift and jump from the yellow lips.",19,Chalk,true,true);
                else if(Threatened)Label(120,553,900,50,warnings[beast],20,Brass,true,true);
                else if(State.solved==Locks&&(Flood>0||seals<4))
                    Label(50,530,1040,50,(Flood>0?"Flood interlock   /   "+Remaining():"Grate open")+
                        (seals<4?". The last four regulators hold recovered case files.":""),18,Chalk,true,true);
                return false;
            }finally{GUI.matrix=old;}
        }
        void DrawLedger(){
            for(int zone=0;zone<10;zone++){
                int done=Clamp(State.solved-4*zone,0,4);
                float y=103+48*zone;
                Quad(34,y,338,41,archive/4==zone?Plate:Off);
                Label(46,y,244,40,(zone+1).ToString("00")+"    "+names[zone],17,Chalk);
                for(int j=0;j<4;j++)Quad(285+20*j,y+15,13,10,archive==4*zone+j?Brass:done>j?Patina:Ink);
            }
            Label(411,108,689,46,Next(),24,Patina,false,true);
            Label(411,189,689,230,State.solved>0?records[archive]:"The well feeds a submerged drainage gallery. Operate all forty regulators in order. It takes an hour for the current beyond the grate to slow. Walk towards the amber beacon. Look up to find the shaft you fell through.",22,Chalk);
            Label(411,453,692,106,"Run and jump at the yellow paint. A missed jump puts you back near the edge. A death takes you to the last repair.",18,Soft);
            Label(34,616,1064,60,"A / D   Turn page      W / S   Change chamber       E or Esc   Close",18,Brass,false,true);
        }
        void DrawInstrument(){
            var b=attempt;int n=b.N;
            bool edge=b.Kind==Mode.Strata||b.Kind==Mode.Towers;
            float width=b.Kind==Mode.Measure?193:b.Kind==Mode.Load?130:Min(97,(edge?415:475f)/n);
            float height=b.Kind==Mode.Measure?96:b.Kind==Mode.Load?84:width;
            float ox=354-n*width/2,oy=361-b.Rows*height/2;
            Quad(28,93,649,520,Off);
            for(int i=0;i<b.Cells.Length;i++){
                int row=i/n,col=i%n,v=b.Cells[i];float x=ox+col*width,y=oy+row*height;
                Color marker=i==help?Brass:i==cursor?Chalk:Off;
                Quad(x+1,y+1,width-2,height-2,marker);
                Quad(x+4,y+4,width-8,height-8,b.Fixed(i)?new Color(.145f,.194f,.19f):i==cursor?new Color(.36f,.255f,.133f):Plate);
                if(edge){
                    if(col==0)Label(36,y,ox-40,height,b.Margins[row],16,Soft,true,true);
                    if(row==0)Label(x,92,width,oy-92,b.Margins[n+col].Replace(" ","\n"),b.Kind==Mode.Strata?13:16,Soft,true,true);
                    if(b.Kind==Mode.Towers){
                        if(col==n-1)Label(x+width,y,74,height,b.Margins[2*n+row],18,Soft,true);
                        if(row==n-1)Label(x,y+height,width,43,b.Margins[3*n+col],18,Soft,true);
                    }
                }
                float cx=x+width/2,cy=y+height/2;
                switch(b.Kind){
                    case Mode.Conduit:
                        var pipe=b.Lit[i]?Brass:Soft;
                        if((v&1)!=0)Quad(cx-3,y,6,height/2,pipe);
                        if((v&2)!=0)Quad(cx,cy-3,width/2,6,pipe);
                        if((v&4)!=0)Quad(cx-3,cy,6,height/2,pipe);
                        if((v&8)!=0)Quad(x,cy-3,width/2,6,pipe);
                        Quad(cx-5,cy-5,10,10,pipe);break;
                    case Mode.Measure:
                        Label(x,y,width,height,i switch{0=>"Fill A",1=>"Fill B",2=>"A to B",3=>"B to A",4=>"Empty A",_=>"Empty B"},21,Chalk,true,true);break;
                    case Mode.Prism:
                        if(col==0&&row==b.Entry)Quad(x-37,cy-3,37,6,Brass);
                        if(col==n-1&&row==b.ExitPort)Quad(x+width,cy-5,32,10,Chalk);
                        Label(x,y,width,height,v==0?"·":v==1?"\\":"/",36,b.Lit[i]?Brass:Soft,true,true);break;
                    case Mode.Load:
                        Label(x,y,width,height,b.Legend[i]+" kg",21,v>0?Brass:Soft,true,true);
                        if(v>0)Quad(x+17,y+height-15,width-34,4,Brass);break;
                    case Mode.Trip:case Mode.Strata:case Mode.Screen:
                        if(b.Fixed(i))Label(x,y,width,height,"X",19,Soft,true);
                        else Quad(x+.26f*width,y+.26f*height,width*.48f,height*.48f,v>0?Brass:Off);
                        break;
                    default:Label(x,y,width,height,v==0&&b.Kind!=Mode.Bell?"":v.ToString(),26,b.Fixed(i)?Patina:Chalk,true,true);break;
                }
            }
            Label(711,94,387,41,names[(open%40)/4].ToUpperInvariant(),15,Patina,false,true);
            Label(711,132,392,86,b.Title,29,Chalk,false,true);
            Label(711,213,388,136,b.Task,20,Chalk);
            Quad(710,365,397,1,Plate);
            Label(711,379,404,68,b.Meter,20,Brass,false,true);
            string hint=b.Solved?"Signal sent. Press E to retry if you moved out of reach.":
                b.Trace.Length>=SluiceBoard.Limit?"Move limit reached. R resets this panel.":
                guided&&help>=0?"Operate the amber outline. H again after a wrong move restores the service sequence.":
                guideTime>Now?repairNotes[(int)b.Kind]+"  H again for a guided reset.":
                "H   /   Open the maintenance card";
            Label(711,462,388,135,hint,17,Soft);
            Label(33,619,1070,40,"W A S D   Select      E   Operate      Backspace   Undo      R   Reset      H   Help      Esc   Leave",18,Chalk,false,true);
            Label(33,657,1070,32,"Your work stays here if you step away. One successful repair advances the whole party.",15,Soft);
        }
    }
}
