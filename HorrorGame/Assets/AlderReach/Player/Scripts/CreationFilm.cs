using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        Transform cast;
        PlayerPose[] divers=System.Array.Empty<PlayerPose>();
        float savedLens;
        bool lensHeld;
        float curtain;
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        void TakeLens(){
            if(!lensHeld){savedLens=eye.fieldOfView;lensHeld=true;}
            curtain=1;
        }
        void BeginFilm(int players){
            TakeLens();BeginSound();Sound(0);
            // Hide network avatars while their owner positions catch up.
            // Only these unnetworked copies should be visible at the rim.
            ConcealParty();
            cast=Node(null,"Well party",Well);
            cast.gameObject.SetActive(false);
            divers=new PlayerPose[players];
            for(int i=0;i<divers.Length;i++){
                var copy=Instantiate(game.player,cast);
                copy.name="Memory "+(i+1);
                foreach(var behaviour in copy.GetComponentsInChildren<MonoBehaviour>(true))behaviour.enabled=false;
                foreach(var c in copy.GetComponentsInChildren<Collider>(true))c.enabled=false;
                foreach(var l in copy.GetComponentsInChildren<Light>(true))l.enabled=false;
                foreach(var a in copy.GetComponentsInChildren<AudioSource>(true))a.enabled=false;
                copy.SetExterior(true);
                copy.body.torchRaised=false;
                divers[i]=copy.body;
            }
            cast.gameObject.SetActive(true);
            Lamp(cast,new Vector3(1.7f,3.6f,-2.5f),new Color(.46f,.68f,.83f),236,11);
            Lamp(cast,new Vector3(-1,1.4f,1),new Color(1,.61f,.28f),56,6);
            Lamp(cast,new Vector3(0,3.1f,.45f),new Color(.65f,.78f,.89f),143,8);
            // Clear the physical well for the shot while the party is in blackout.
            walker.Place(Origin+Offset(walker.PassageSlot)+Vector3.up*5,0);
            walker.motor.enabled=false;
        }
        void Frame(Vector3 p,Vector3 point,float fov,float roll=0){
            eye.transform.SetPositionAndRotation(p,Quaternion.LookRotation(point-p,Vector3.up)*Quaternion.Euler(0,0,roll));
            eye.fieldOfView=fov;
        }
        void Descent(float t,float duration){
            if(!cast)return;
            for(int i=0;i<divers.Length;i++){
                var rig=divers[i];
                var actor=rig.GetComponentInParent<ReachPlayer>();
                if(!actor)continue;
                // With one or two people, put the lead on the far side of
                // the well so the camera sees the jumper in profile.
                int mark=divers.Length<=2&&i==0?2:i;
                // Leave a visible gap between the rear jumper and the winch post.
                float a=mark switch{0=>.80f,1=>3.20f,2=>divers.Length==5?-1.07f:-.82f,3=>2.54f,_=>.018f};
                float u=t-2.2f-i*PassageState.JumpSpacing;
                if(u>1.91f){actor.gameObject.SetActive(false);continue;}
                float stride=Ease(-.52f,.48f,u);
                float leap=Clamp01((u-.29f)/.87f);
                float height=4.2f*leap*(1-leap)-.13f*leap-3.5f*Pow(Max(0,u-1.055f),2);
                float reach=Lerp(2.31f+.14f*Sin(i*4.6f),1.77f,stride)*(1-Ease(.27f,1.14f,u));
                // A shoulder turn before crossing the parapet. Clear the two posts.
                a=LerpAngle(a*Rad2Deg,(mark==1||mark==3?180:0)+(mark-2)*3,stride)*Deg2Rad;
                var radial=new Vector3(Sin(a),0,Cos(a));
                actor.transform.position=Well+radial*reach+Vector3.up*(height+.036f);
                actor.transform.rotation=Quaternion.LookRotation(-radial);
                float speed=Max(0,1-Abs(u-.18f)*1.53f)*2.6f;
                rig.Pose(new Vector2(0,speed),u<.29f,u<.71f?4:-6,18+4*Sin(t+i),0,.2f,false,Min(.09f,Time.deltaTime));
                if(u>.29f){
                    float h=Sin(leap*PI);
                    foreach(int j in new[]{5,12})rig.joints[j].Rotate(-42*h,0,j==5?-20*h:20*h,Space.Self);
                    rig.joints[2].Rotate(13*h,0,0,Space.Self);
                }
            }
            // The camera follows the available jumps. The final shaft shot
            // and the entire title stay the same length for every party.
            float remaining=duration-t;
            if(remaining<=5.42f){
                Frame(Well+new Vector3(0,3.93f-2.55f*(1-Ease(4,5.42f,remaining)),.47f),Well,57,4);
            }else if(divers.Length==1||t<4.32f){
                Frame(Well+new Vector3(4.75f,3.43f+t*.38f,2.84f-t*.23f),Well+Vector3.up*1.08f,53);
            }else if(remaining>8.65f){
                // Stay inside the gap between the maple and the garage.
                float arc=Ease(4.32f,duration-8.65f,t);
                float angle=1.974f+.144f*arc;
                float radius=3.85f-.57f*arc;
                Frame(Well+new Vector3(Sin(angle)*radius,2.2f+.58f*arc,Cos(angle)*radius),Well+Vector3.up*1.08f,51,-1.5f);
            }else{
                Frame(Well+new Vector3(-2.31f,4.85f+.5f*(remaining-5.42f),2.22f),Well+Vector3.up*.54f,49);
            }
            curtain=Max(1-Ease(0,.85f,t),1-Ease(4.14f,4.94f,remaining));
        }
        readonly System.Collections.Generic.List<Renderer> concealed=new System.Collections.Generic.List<Renderer>();
        void BeginAscent(){
            TakeLens();Sound(1);ConcealParty();
        }
        void ConcealParty(){
            if(!eye.enabled)return;
            foreach(var p in ReachPlayer.Walkers){
                if(!p||!p.InWorld(game))continue;
                foreach(var draw in p.GetComponentsInChildren<Renderer>(true)){
                    if(draw.forceRenderingOff)continue;
                    concealed.Add(draw);draw.forceRenderingOff=true;
                }
            }
        }
        void Ascend(float t){
            float travel=Ease(.3f,5.4f,t);
            if(t<5.7f){
                var p=cave.Exit+new Vector3(.03f,.78f+Sin(t*7)*.037f,Lerp(-2.65f,2.68f,travel));
                Frame(p,p+Vector3.forward*3+Vector3.up*.1f,65,Sin(t*4)*2.3f);
                curtain=Max(1-Ease(0,.45f,t),Ease(4.78f,5.54f,t));
            }else{
                if(under){Underground(false);Sound(1);}
                float rise=Ease(6.7f,10.95f,t);
                var p=Cover+new Vector3(0,.09f+rise*1.61f,rise*.96f);
                hatch.localPosition=Cover+Vector3.back*Ease(5.72f,7.57f,t)*1.22f;
                Frame(p,p+new Vector3(-.25f,1.62f-rise*2,1.55f),62,-4+4*rise);
                curtain=Max(1-Ease(5.88f,6.8f,t),Ease(10.95f,11.74f,t));
            }
        }
        void EndFilm(){
            foreach(var draw in concealed)if(draw)draw.forceRenderingOff=false;
            concealed.Clear();
            if(cast){cast.gameObject.SetActive(false);Destroy(cast.gameObject);cast=null;}
            divers=System.Array.Empty<PlayerPose>();
            if(lensHeld&&eye){eye.fieldOfView=savedLens;lensHeld=false;}
            if(hatch)hatch.localPosition=Cover;
            if(walker&&walker.Local&&!walker.Seated&&walker.motor)walker.motor.enabled=true;
            curtain=0;
        }
    }
}
