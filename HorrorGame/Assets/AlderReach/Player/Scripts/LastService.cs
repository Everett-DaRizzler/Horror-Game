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
        Vector3 doorway;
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
                var game=story.GetComponent<AlderGame>();
                var p=game.Local;
                var id=stop?Leaf.ShelterSignal:story.Progress.Ending==2?Leaf.PumpLog:Leaf.RelayTranscript;
                var station=story.sites[(int)id].Aim;
                doorway=station+Vector3.up;
                float nearest=18*18;
                if(!stop)foreach(var door in game.access){
                    if(!door||door.kind!=AccessPoint.Kind.Door)continue;
                    float d=(station-door.Centre).sqrMagnitude;
                    if(d>=nearest)continue;
                    nearest=d;doorway=door.Centre+Vector3.up*.38f;
                }
                if(p&&(p.transform.position-station).sqrMagnitude<14&&!p.Seated){
                    spectator=p;initialYaw=p.Yaw;initialPitch=p.Pitch;
                }
            }
            if(state==2)return;
            if(t>(story.Progress.Ending==3?18.86f:7.15f)){
                lamps.gameObject.SetActive(false);sill.enabled=false;
                if(stop)foreach(var r in glass)r.enabled=false;
                state=2;return;
            }
            Vector3 target=doorway;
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
            }
            if(spectator&&story.IsFinale){
                var d=target-spectator.transform.position-Vector3.up*1.692f;
                var euler=Quaternion.LookRotation(d).eulerAngles;
                float start=stop?.16f:story.Progress.Ending==3?12.45f:1.56f;
                float w=SmoothStep(0,1,InverseLerp(start,start+(stop?1.56f:.84f),t));
                spectator.SetAim(LerpAngle(initialYaw,euler.y,w),Lerp(initialPitch,DeltaAngle(0,euler.x),w));
            }
        }
    }
}
