using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // This is a camera performance only. The world rig stays in its authoritative
    // position and can already be following a second player during the blackout.
    [DefaultExecutionOrder(957),DisallowMultipleComponent]
    public sealed class PredatorView:MonoBehaviour
    {
        Camera lens;
        AlderGame game;
        NightPresence presence;
        DarkHours hours;
        Light fill,edge;
        Apparition impression;
        Renderer[] suppressed;
        void RestoreRig(){
            if(suppressed==null)return;
            foreach(var r in suppressed)if(r)r.forceRenderingOff=false;
            suppressed=null;
        }
        Apparition[] faces=new Apparition[4];
        public bool InContact=>impression&&impression.gameObject.activeSelf;
        void Awake()
        {
            lens=GetComponent<Camera>();
            game=GetComponent<AlderGame>();
            presence=GetComponent<NightPresence>();
            hours=GetComponent<DarkHours>();
            if(hours&&!GetComponent<RainCeiling>())gameObject.AddComponent<RainCeiling>();
            fill=Key("Catchlight",new Color(.84f,.929f,.973f));
            edge=Key("Rain edge",new Color(.59f,.81f,1));
        }
        Light Key(string label,Color tone)
        {
            var obj=new GameObject("Sighting  /  "+label);
            obj.transform.SetParent(transform,false);
            var light=obj.AddComponent<Light>();light.enabled=false;
            light.type=LightType.Spot;light.color=tone;
            light.lightUnit=LightUnit.Candela;
            light.shadows=LightShadows.None;
            var hd=obj.AddComponent<HDAdditionalLightData>();
            hd.volumetricDimmer=0;
            return light;
        }
        static void Aim(Light l,Vector3 from,Vector3 point,float cd,float range,float angle)
        {
            l.transform.SetPositionAndRotation(from,Quaternion.LookRotation(point-from));
            l.spotAngle=angle;l.innerSpotAngle=angle*.49f;l.range=range;l.intensity=cd;l.enabled=true;
        }
        void OnDisable()
        {
            if(fill)fill.enabled=false;
            if(edge)edge.enabled=false;
            if(impression)impression.gameObject.SetActive(false);
            RestoreRig();
            impression=null;
        }
        void OnDestroy()
        {
            foreach(var f in faces)if(f)Destroy(f.gameObject);
            if(fill)Destroy(fill.gameObject);
            if(edge)Destroy(edge.gameObject);
        }
        void LateUpdate()
        {
            if(!lens.enabled||!game.Local||game.Surveying||!presence||presence.actors==null){OnDisable();return;}
            var p=game.Local;
            if(p.HitAge<.91f&&p.Attacker<presence.actors.Length){Strike(p.Attacker,p.HitAge);return;}
            if(impression)OnDisable();
            var frame=presence.Current;
            if(frame.Visible&&frame.variant<presence.actors.Length){
                var a=presence.actors[frame.variant];
                if(a&&a.gameObject.activeInHierarchy){Reveal(a);return;}
            }
            fill.enabled=edge.enabled=false;
        }
        // Shape the wet silhouette without putting a halo in the fog. Narrow
        // cones and short cutoffs keep the compensating light off the road.
        void Reveal(Apparition a)
        {
            Vector3 h=a.head.position;
            Vector3 centre=Vector3.Lerp(h,a.chest.position,a.variant==2?.24f:.43f);
            Vector3 front=transform.position-centre;
            float d=front.magnitude;
            if(d<.8f||d>95||Vector3.Dot(front,transform.forward)>0){fill.enabled=edge.enabled=false;return;}
            front/=d;
            Vector3 side=Vector3.Cross(Vector3.up,front).normalized;
            float dusk=hours?hours.Darkness:1;
            float strength=Lerp(1.33f,.59f,dusk)*Lerp(.77f,1.45f,SmoothStep(0,1,InverseLerp(2,20,d)));
            // Preserve the faded, distant sighting. At arm's length let the
            // storm and the player's beam do more of the work on pale shell.
            float near=1-SmoothStep(0,1,InverseLerp(3.5f,12f,d));
            float daylight=1-dusk;
            float close=a.variant==3?.77f:a.variant==1?.41f:.53f;
            strength*=Lerp(1,close,near*(.19f+.81f*daylight));
            float span=a.variant==2?1.06f:1.14f;
            fill.color=new Color(.83f,.916f,1f);
            edge.color=new Color(.60f,.78f,1f);
            Aim(fill,centre+(front*.88f+side*.39f+Vector3.up*.34f)*span,centre,2580*strength,2.06f*span,90);
            Aim(edge,centre+(-front*.56f-side*.7f+Vector3.up*.66f)*span,centre,4620*strength,1.86f*span,76);
        }

        void Strike(int kind,float t)
        {
            var source=presence.actors[kind];
            if(!source)return;
            if(!faces[kind]){
                var copy=Instantiate(source);
                copy.name="Contact  /  "+source.name;
                copy.gameObject.SetActive(false);
                // Use the source's per-material texture overrides. The copy
                // borrows meshes, skins and materials, never the AI or a collider.
                var receivers=copy.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                var originals=source.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                var props=new MaterialPropertyBlock();
                for(int i=0;i<receivers.Length;i++){
                    var r=receivers[i];
                    r.updateWhenOffscreen=true;r.shadowCastingMode=ShadowCastingMode.Off;
                    for(int j=0;j<r.sharedMaterials.Length;j++){
                        originals[i].GetPropertyBlock(props,j);
                        if(!props.isEmpty)r.SetPropertyBlock(props,j);
                    }
                }
                faces[kind]=copy;
            }
            if(impression!=faces[kind]){
                if(impression)impression.gameObject.SetActive(false);
                RestoreRig();
                // Temporarily suppress the physical attacker's mesh on this
                // victim's machine only. Its position and pursuit keep updating.
                suppressed=source.GetComponentsInChildren<Renderer>(true);
                foreach(var r in suppressed)r.forceRenderingOff=true;
                impression=faces[kind];
                impression.gameObject.SetActive(true);
            }
            var a=impression;
            float slam=1-Pow(1-Clamp01(t/.186f),3);
            float recoil=SmoothStep(0,1,InverseLerp(.19f,.41f,t));
            float bite=SmoothStep(0,1,InverseLerp(.4f,.54f,t));
            float drift=Sin(21*t+kind);
            float sign=kind==0||kind==3?1:-1;
            float depth=(kind==1?.6f:kind==2?.62f:kind==3?.68f:.433f)+.67f*(1-slam)+.077f*recoil-.123f*bite;
            float scale=.78f;
            if(Physics.Raycast(transform.position,transform.forward,out var hit,1.4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                scale=Clamp(hit.distance/(depth+.26f),.3f,.78f);
            var root=a.transform;
            root.localScale=Vector3.one*scale;
            root.SetPositionAndRotation(transform.position-transform.up*1.4f*scale,
                transform.rotation*Quaternion.Euler(0,180,0));
            a.SetRestraint(false,false);
            a.Pose(t,0,0,0,0,.32f,slam);
            a.head.rotation=transform.rotation*Quaternion.Euler(
                -6+9*bite+2.2f*drift,180+sign*(4*Sin(t*14)+16*(1-slam)),sign*(14-25*slam+11*recoil+5*Sin(13*t)));
            a.jaw.localRotation=Quaternion.Euler(4+slam*(kind==2?36:27)+3*Sin(34*t)-18*bite,2*drift,0);
            Vector3 centre=transform.TransformPoint(scale*new Vector3(sign*(.07f*(1-slam)+.019f*drift),
                (kind==2?.048f:.026f)+.042f*(1-slam)+.012f*Sin(t*32)-.038f*bite,depth));
            root.position+=centre-a.head.position;
            float impact=Exp(-Pow((t-.116f)/.076f,2));
            float power=scale*scale*Lerp(kind<2?.76f:.92f,.48f,hours?hours.Darkness:1);
            fill.color=new Color(1,.853f,.717f);
            edge.color=new Color(.43f,.76f,1);
            Aim(fill,centre+transform.TransformDirection(new Vector3(-.266f,.103f,-.54f))*scale,
                centre,(185+98*impact)*power,1.02f*scale,86);
            Aim(edge,centre+transform.TransformDirection(new Vector3(.36f,.18f,-.024f))*scale,
                centre,(225+97*impact)*power,.92f*scale,91);
        }
    }
}
