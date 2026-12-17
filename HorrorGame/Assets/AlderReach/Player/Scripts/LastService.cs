using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // Two witnesses might be kilometres apart. Stage the event at the real
    // terminal and only guide the gaze of walkers at that location.
    public sealed class LastService:MonoBehaviour
    {
        public Transform lamps;
        public Light[] beams;
        public Renderer[] glass;
        public Vector3 window;
        public Light sill;
        ReachPlayer spectator;
        float initialYaw,initialPitch;
        int state;
        MaterialPropertyBlock bulbColor;
        public void Rest(){
            state=0;spectator=null;
            if(lamps)lamps.gameObject.SetActive(false);
            if(sill)sill.enabled=false;
            foreach(var r in glass)if(r)r.enabled=false;
        }

        public void Tick(NightShift story){
            if(!story.Ending){
                if(state!=0)Rest();return;
            }
            float t=story.Clock-story.EndingAt;
            bool stop=story.Progress.Ending==1;
            if(state==0){
                state=1;
                if(stop)lamps.gameObject.SetActive(true);
                else sill.enabled=true;
                var p=story.GetComponent<AlderGame>().Local;
                var station=story.sites[(int)(stop?Leaf.ShelterSignal:Leaf.TallySlot)].Aim;
                if(p&&(p.transform.position-station).sqrMagnitude<14&&!p.Seated){
                    spectator=p;initialYaw=p.Yaw;initialPitch=p.Pitch;
                }
            }
            if(state==2)return;
            if(t>7.15f){
                lamps.gameObject.SetActive(false);sill.enabled=false;
                if(stop)foreach(var r in glass)r.enabled=false;
                state=2;return;
            }
            Vector3 target=window;
            if(stop){
                float u=Clamp01(t/5.38f);
                float distance=46*Pow(1-u,1.67f);
                var pos=new Vector3(-1.87f,1.114f+.024f*Sin(7*t)*(1-u),4.67f+distance);
                lamps.position=pos;
                lamps.rotation=Quaternion.Euler(0,-1.8f*Sin(u*PI),.6f*Sin(t*4.1f));
                target=pos;
                float feed=SmoothStep(0,1,InverseLerp(.16f,1.96f,t));
                bulbColor??=new MaterialPropertyBlock();
                bulbColor.SetVector("_EmissiveColor",(Vector4)(new Color(1,.768f,.48f)*feed*5300));
                for(int i=0;i<beams.Length;i++){
                    beams[i].intensity=feed*(i==0?1530:1450);
                    beams[i].GetComponent<Renderer>().SetPropertyBlock(bulbColor);
                }
            }else{
                sill.intensity=47*SmoothStep(0,1,InverseLerp(.57f,1.44f,t));
                for(int j=0;j<glass.Length;j++){
                    float progress=InverseLerp(1.91f,3.31f,t);
                    bool show=j==0?t>1.32f:j==1?t>1.72f:j-1<=progress*(glass.Length-2);
                    glass[j].enabled=show;
                }
            }
            if(spectator&&story.IsFinale){
                var d=target-spectator.transform.position-Vector3.up*1.692f;
                var euler=Quaternion.LookRotation(d).eulerAngles;
                float w=SmoothStep(0,1,InverseLerp(.16f,stop?1.72f:1.48f,t));
                spectator.SetAim(LerpAngle(initialYaw,euler.y,w),Lerp(initialPitch,DeltaAngle(0,euler.x),w));
            }
        }
    }
}
