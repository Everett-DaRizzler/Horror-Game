using System;
using System.Linq;
using UnityEngine;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    public static partial class InteriorFabric
    {
        // Steam on the room side and tarnished backing roughen the specular
        // response. Use local props only, with no second avatar camera.
        public static void Silvering(Transform root) => new Studio().GlazeCabinets(root);
        sealed partial class Studio
        {
            static Dye Silver(float x,float y,float grit,int seed)
            {
                float u=x+seed*.23f,v=y+seed*.189f;
                float fine=Cloud(u,v,42,46,141);
                float edges=Min(Min(x,1-x),Min(y,1-y));
                float tarnish=1-Fade(.003f,.034f,edges+.025f*fine+.007f*grit);
                float stains=Cloud(u,v,6,8,121);
                float mist=.23f+.22f*stains+.15f*fine+.018f*grit;
                float corner=1-Fade(.012f,.21f,edges+stains*.047f);
                float z=u+.011f*Cloud(u,v,4,12,69);
                float length=Cloud(z,v,87,3,54);
                float trail=Fade(.22f,.56f,length);
                float swipe=Sqrt((x-.51f)*(x-.51f)+(y+.13f)*(y+.13f)*.48f)+.007f*stains;
                float arc=Pulse(swipe-.561f,.096f);
                float smudge=Cloud(swipe,v,122,3,88)*arc;
                float dew=GlassLight(u,v,grit).relief;
                float grime=Clamp01(mist+.18f*corner-.125f*trail-.122f*arc+.094f*smudge);
                var silver=Color.Lerp(C("435453"),C("bdc5b8"),grime);
                silver=Color.Lerp(silver,C("342b20"),tarnish*(.7f+.5f*grit));
                return new Dye(silver,dew*.61f+.018f*smudge+.052f*tarnish+.032f*trail,
                    Clamp(.63f-grime*.37f+.086f*trail+.03f*smudge,.31f,.685f),1-.38f*tarnish);
            }
            public void GlazeCabinets(Transform root)
            {
                var mirrors=Object.FindObjectsByType<LODGroup>().Where(g=>g.name=="Washroom / porcelain and wall glass"&&g.gameObject.scene==root.gameObject.scene).ToArray();
                if(mirrors.Length!=41)throw new InvalidOperationException("Incomplete cabinet run");
                var finish=new Material[3];
                for(int j=0;j<3;j++){
                    string id="Smoked silver "+(j+1);
                    Make(id,512,640,(x,y,t)=>Silver(x,y,t,j),1.42f);
                    finish[j]=Coat(id,Color.white,1,.87f,1,.46f);
                }
                GameObject first=null;
                var original=parent;var basis=local;
                try{
                    local=Matrix4x4.identity;
                    foreach(var unit in mirrors){
                        parent=unit.transform;
                        if(parent.Find("Tarnished glass"))continue;
                        int index=Abs(RoundToInt(parent.position.x*27+parent.position.z*19))%3;
                        GameObject item;
                        if(!first){
                            Group("Tarnished glass");
                            Panel(V(.338f,1.038f,-.1426f),V(-.338f,1.038f,-.1426f),
                                  V(-.338f,1.842f,-.1426f),V(.338f,1.842f,-.1426f),finish[index],0,0,1,1);
                            first=item=Flush(false);
                        }else item=Object.Instantiate(first,parent,false);
                        item.name="Tarnished glass";
                        var rd=item.GetComponent<MeshRenderer>();rd.sharedMaterial=finish[index];
                        var levels=unit.GetLODs();
                        for(int k=0;k<levels.Length;k++) levels[k].renderers=levels[k].renderers.Append(rd).ToArray();
                        unit.SetLODs(levels);unit.RecalculateBounds();
                    }
                }finally{parent=original;local=basis;}
                Builder.Status("Fitted smoked glass to "+mirrors.Length+" washroom cabinets.");
            }
        }
    }
}