using UnityEngine;

namespace Alder
{
    public sealed partial class NightShift
    {
        static readonly string[] bearings={"N","NE","E","SE","S","SW","W","NW"};
        bool FollowingSafe=>Progress.Lead==Leaf.ShedDial&&!Progress.SafeSolved;
        string WagonBearing(){
            if(!game.Local||game.Local.Seated||!game.wagon||!game.wagon.car||
               Ending)return "";
            var point=Progress.WagonKey?game.wagon.car.transform.position:MillKeyAim;
            if(point==Vector3.zero)return "";
            var d=point-game.Local.transform.position;
            d.y=0;
            int k=Mathf.RoundToInt(Mathf.Atan2(d.z,-d.x)*Mathf.Rad2Deg/45f);
            return (Progress.WagonKey?"Amber wagon  ":"Mill office key  ")+(d.magnitude<3?"here":$"{Mathf.RoundToInt(d.magnitude)} m {bearings[(k+8)%8]}");
        }
        string NextLead(){
            var id=Progress.Lead;
            if(id==Leaf.Count)return "";
            bool collect=Progress.WagonKey&&id==Leaf.RelayTranscript&&game.wagon&&game.wagon.car&&game.Local&&!game.Local.Seated&&
                (game.Local.transform.position-SpurWagon.Bay).sqrMagnitude<165*165&&
                (game.wagon.car.transform.position-SpurWagon.Bay).sqrMagnitude<16;
            string next="Next   /   "+(collect?"Amber wagon at mill gate":FollowingSafe?NeighbourPlace:NightBook.Place(id));
            if((int)id>=sites.Length||!sites[(int)id].anchor)return next;
            var d=(collect?game.wagon.car.transform.position:FollowingSafe?NeighbourAim(NeighbourLead):sites[(int)id].Aim)-game.Local.transform.position;
            d.y=0;
            int sector=Mathf.RoundToInt(Mathf.Atan2(d.z,-d.x)*Mathf.Rad2Deg/45f);
            return next+(d.magnitude<3?"   ·   Here":$"   ·   {Mathf.RoundToInt(d.magnitude)} m {bearings[(sector+8)%8]}");
        }
        public void MapLead(float width,float top){
            float y=Mathf.Max(0,(top-26)*.5f);
            string lead=NextLead(),car=WagonBearing();
            if(car.Length>0&&!lead.Contains("Amber wagon")&&width>576)lead+="       /       "+car;
            Mid(0,y,width,26,lead,width<710?13:16,Straw,true);
        }
        // Match the printed field map. Travel along +Z goes east across the bridge.
        void DirectoryPage()
        {
            Sheet(0,0,902,614);
            float X(float z)=>388+z*2.79f;
            float Y(float x)=>306+x*3.04f;
            Color road=new Color(.61f,.593f,.474f);
            Color plot=new Color(.79f,.783f,.655f);
            Print(28,13,434,36,"Alder Reach",30,India,true);
            Print(229,18,490,35,"STREET DIRECTORY      /      NOV    1996",16,Red,true);
            Mid(787,16,86,34,"NORTH",16,India,true);
            Block(26,59,848,2,India);
            foreach(int side in new[]{-1,1}){
                foreach(int axis in new[]{32,72})
                    Block(X(-125),Y(axis*side)-4,781,8,road);
                for(int i=-3;i<4;i++){
                    float x=X(i*46+15);
                    float a=i==-2||i==-1?0:32;
                    Block(x-4,Y(side<0?-72:a),8,(72-a)*3.04f,road);
                }
            }
            Block(23,296,855,20,road);
            Block(23,298,855,16,LeafWhite);
            Mid(38,293,197,26,"R I V E R    R O A D",14,India,true);
            Mid(694,293,180,26,"BRIDGE   /   MILL    >",13,India,true);
            for(int i=0;i<homes.Length;i++){
                var pos=homes[i].position;
                float x=X(pos.z),y=Y(pos.x);
                Block(x-18,y-13,36,26,plot);
                Mid(x-18,y-13,36,26,(105+2*i).ToString(),16,India,true);
            }
            Mid(29,61,247,24,"CEDAR AVE    /    105 - 127",14,India,true);
            Mid(29,531,247,25,"CEDAR AVE    /    129 - 151",14,India,true);
            Mid(300,320,201,37,"ALDER MARKET",14,Red,true);
            Mid(128,263,169,29,"ROUTE 6 SHELTER",13,Red,true);
            Block(305,279,68,1,Red);
            Block(X(-3.4f)-4,Y(-5.25f)-4,8,8,Red);
            if(Progress.SafeSolved)
                Mid(X(44)-23,Y(40)-10,46,19,"SHED",12,Red,true);
            if(Progress.Done(Leaf.PlateEnvelopes))
                Mid(X(56)-27,Y(62)-9,54,20,"FN 384",12,Red,true);
            var lead=Progress.Lead;
            if(lead!=Leaf.Count&&(int)lead<sites.Length&&sites[(int)lead].anchor){
                var goal=FollowingSafe?NeighbourAim(NeighbourLead):sites[(int)lead].Aim;
                float x=X(goal.z),y=Y(goal.x);
                if(x>25&&x<877&&y>85&&y<540){
                    // Bracket the next address without obscuring a number or the player marker.
                    for(int side=-1;side<=1;side+=2){
                        Block(x+side*24-2,y-17,4,34,India);
                        Block(x+side*20-6,y-17,12,3,India);
                        Block(x+side*20-6,y+14,12,3,India);
                    }
                }
            }
            Vector3 p=game.Local.transform.position;
            float px=X(p.z),py=Y(p.x);
            bool here=px>15&&px<889&&py>67&&py<547;
            if(here){
                // Mark with an open ring of pencil strokes so the number stays legible.
                var saved=GUI.matrix;
                var centre=new Vector3(px,py,0);
                float a=game.Local.Yaw+90;
                for(int j=0;j<12;j++){
                    GUI.matrix=saved*Matrix4x4.TRS(centre,Quaternion.Euler(0,0,a+30*j),Vector3.one)*Matrix4x4.Translate(-centre);
                    Block(px-3,py-18,7,2,Red);
                    if(j==0){
                        Block(px-1.5f,py-28,3,13,Red);
                        Block(px-4,py-24,8,4,Red);
                    }
                    GUI.matrix=saved;
                }
            }
            Block(0,562,902,52,Cover);
            string main=Ending?"Search closed":NextLead(),car=WagonBearing();
            if(car.Length>0&&!main.Contains("Amber wagon")){
                Print(26,563,510,24,main,16,LeafWhite,true);
                Print(26,587,510,23,car,15,Straw,true);
            }else Print(26,563,510,49,main,17,LeafWhite,true);
            Print(540,564,354,23,here?"Red circle   /   You     [ ]   /   Next stop":"Outside town",14,Straw,true);
            Print(540,586,354,22,"Tab   /   Field map        M   /   Fold",14,Silver);
        }
    }
}
