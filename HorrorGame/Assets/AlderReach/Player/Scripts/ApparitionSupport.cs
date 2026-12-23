using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // All positions and stride time still come from the shared encounter.
    // Contacts only alter the displayed limbs, never movement or awareness.
    public sealed partial class Apparition
    {
        internal struct Support
        {
            internal Vector3 at;
            internal float yaw, phase;
            internal bool locked, impact;
        }

        int contactFrame=-1;
        bool discontinuity;
        SkinnedMeshRenderer shell;

        void BeginContacts(bool cut)
        {
            discontinuity=cut;
            if(cut)
            {
                left.boot=right.boot=left.claw=right.claw=default;
            }
            contactFrame=Time.frameCount;
        }

        // Lock in world space only during stance. A turn or a short network
        // correction moves the hips over the planted leg. If that correction
        // exceeds the slack of the chain, release instead of dragging a heel.
        void Land(ref Support pad,ref Vector3 local,float phase,float stance,float strike,
            ref float heading,bool shoe)
        {
            float prior=pad.phase;
            pad.phase=phase;
            pad.impact=!discontinuity&&phase<prior&&phase<stance&&motion>.42f&&strike<.08f;
            if(phase>=stance||motion<.32f||strike>.08f)
            {
                pad.locked=false;
                return;
            }
            float yaw=transform.eulerAngles.y;
            if(!pad.locked || phase<prior)
            {
                pad.at=transform.TransformPoint(local);
                pad.yaw=heading+yaw;
                pad.locked=true;
                return;
            }
            var d=transform.InverseTransformPoint(pad.at)-local;
            d.y=0;
            float drift=d.magnitude;
            if(drift>.60f)
            {
                pad.locked=false;
                return;
            }
            // Ease into a limited skid on sharp turns. A linear falloff in
            // contact strength would whip the foot forward at the limit.
            float slack=shoe?.089f:.061f, give=shoe?.071f:.052f;
            float permit=slack+give*(1-Exp(-Max(0,drift-slack)/give));
            float gain=Ease((stance-phase)/(.28f*stance))*Min(1,permit/Max(.00001f,drift))
                *Ease((motion-.32f)/.61f);
            local+=d*gain;
            heading+=Clamp(DeltaAngle(heading+yaw,pad.yaw),-19,19)*gain;
        }

        // Called after the real rig is posed. The separate victim close-up
        // never reaches this path. Write only where the rain shader already
        // supports standing water and only on the frame of a real strike.
        public void WetContacts(Vector4[] ring,ref int index,Vector3 observer)
        {
            if(contactFrame!=Time.frameCount||frozen||confined||windowPosed||!isActiveAndEnabled)return;
            contactFrame=-1;
            if((observer-transform.position).sqrMagnitude>196)return;
            if(!shell)shell=GetComponent<SkinnedMeshRenderer>();
            if(!shell||!shell.enabled||!shell.isVisible||shell.forceRenderingOff)return;
            Ripple(left,ring,ref index,observer);
            Ripple(right,ring,ref index,observer);
        }

        void Ripple(Side side,Vector4[] ring,ref int index,Vector3 observer)
        {
            bool claw=variant==2&&side.claw.impact;
            if(!claw&&!side.boot.impact)return;
            var p=claw?side.hand.position+transform.forward*.09f:side.ankle.position+side.ankle.forward*.073f;
            if(!Physics.Raycast(p,Vector3.down,out var hit,claw?.29f:.22f,Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore)||hit.normal.y<.82f)return;
            // Renderer visibility can include a shadow caster behind a wall.
            // Never give away a concealed attacker with a stray ripple.
            if(Physics.Linecast(observer,hit.point+Vector3.up*.078f,Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))return;
            float weight=claw?.66f:variant==2?.76f:1;
            ring[index]=new Vector4(hit.point.x,hit.point.z,Time.time,weight*Lerp(.78f,1,gait));
            index=(index+1)%ring.Length;
        }
    }
}
