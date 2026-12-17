using UnityEngine;

namespace Alder
{
    public sealed partial class NightShift
    {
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
            if(Progress.Read(Leaf.EastChit))
                Mid(X(44)-23,Y(40)-10,46,19,"SHED",12,Red,true);
            if(Progress.Done(Leaf.PlateEnvelopes))
                Mid(X(56)-27,Y(62)-9,54,20,"FN 384",12,Red,true);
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
            Print(26,563,520,49,here?"Red circle   /   You are here":"Outside town   /   Tab for the field map",17,LeafWhite,true);
            Print(558,563,328,49,"Tab   /   Field map        M   /   Fold",17,Straw,true);
        }
    }
}
