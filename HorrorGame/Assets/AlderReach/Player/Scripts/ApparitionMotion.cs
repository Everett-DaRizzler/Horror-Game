using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class Apparition
    {
        bool frozen, confined, windowPosed;
        float tuck;
        Transform leftFin, rightFin;

        public void SetRestraint(bool frozen, bool confined)
        {
            this.frozen = frozen;
            this.confined = confined;
        }

        // Called immediately after Pose. Keep both foot targets in world contact.
        // Move the hips just enough for the bent neck to clear the door frame.
        public void EnterWindow(float amount, Vector3 seatEye)
        {
            if (!started || windowPosed || amount<=0) return;
            windowPosed=true;
            float blend=Ease(amount);
            Vector3 eye=transform.InverseTransformPoint(seatEye);
            Vector3 towards=P(eye.x,0,eye.z).normalized;
            if(towards.sqrMagnitude<.01f)towards=Vector3.forward;
            var turn=Quaternion.LookRotation(towards);
            var facing=transform.rotation*turn;
            float side=variant==1||variant==2 ? 1 : -1;
            void Fold(Transform joint,float pitch,float tilt) =>
                joint.rotation=Quaternion.Slerp(joint.rotation,
                    facing*Quaternion.Euler(pitch,0,tilt),blend);
            Fold(pelvis,27,0);
            Fold(lumbar,48,0);
            Fold(chest,60,3*side);
            Fold(neck,76,6*side);
            Fold(throat,84,6*side);
            Fold(head,-4,side*10);
            float face=variant==0?.128f:variant==1?.25f:variant==2?.26f:.21f;
            Vector3 target=eye-towards*(.387f+face)-Vector3.up*.045f;
            pelvis.localPosition+=(target-transform.InverseTransformPoint(head.position))*blend;
            Solve(left,-1,1);
            Solve(right,1,1);
            for(int s=-1;s<=1;s+=2)
            {
                var arm=s<0?left:right;
                var rotation=arm.hand.rotation;
                // Brace at the sill with the fingers curling over the frame.
                var wrist=eye+turn*P(s*.322f,-.267f+.029f*side*s,-.504f);
                Forelimb(arm,Vector3.Lerp(transform.InverseTransformPoint(arm.hand.position),
                    wrist,blend),turn*P(s*.46f,-1,-.16f));
                arm.hand.rotation=Quaternion.Slerp(rotation,
                    facing*Quaternion.Euler(-143,s*13,s*7),blend);
                for(int i=0;i<5;i++)
                {
                    int k=3*i;
                    float spread=i==4?-27:7*(i-1.5f);
                    arm.fingers[k].localRotation=Quaternion.Slerp(arm.fingers[k].localRotation,
                        Quaternion.Euler(spread,0,-s*9),blend);
                    arm.fingers[k+1].localRotation=Quaternion.Slerp(arm.fingers[k+1].localRotation,
                        Quaternion.Euler(0,0,-s*(21+5*i)),blend);
                    arm.fingers[k+2].localRotation=Quaternion.Slerp(arm.fingers[k+2].localRotation,
                        Quaternion.Euler(0,s*(10-3*i),-s*(33+4*i)),blend);
                }
            }
            jaw.localRotation=Quaternion.Slerp(jaw.localRotation,
                Quaternion.Euler(variant==2?34:17,2*side,0),blend);
        }

        // The veiled one guards its face. The listener's two dishes turn independently,
        // then trail the head through a turn. Both fold back before a low doorway.
        void Gesture(float t, float look, float low, float reach, float listen, float swing)
        {
            float splay = (1-tuck)*(1-.48f*motion);
            if (variant == 3)
            {
                if (leftFin && rightFin)
                {
                    float cue = Clamp(look/80f,-1,1);
                    float fold = Max(tuck,Max(.58f*reach,.57f*low));
                    for (int side=-1;side<=1;side+=2)
                    {
                        float listenSide = Max(0,side*cue);
                        float pulse = Sin(t*3.1f+side)*.44f+Sin(t*1.39f-side)*.61f;
                        float sweep = 9+7*pulse+13*listenSide+19*listen-15*gait;
                        var fin = side<0 ? leftFin : rightFin;
                        fin.localRotation = Quaternion.Euler(
                            Lerp(-5+9*pulse+5*swing,-78,fold),
                            side*Lerp(-sweep,38,fold),side*Lerp(4+7*pulse,21,fold));
                    }
                }
                if (reach > .99f) return;
                // The listening arm trails the ear on the side nearest the sound.
                float s = look < 0 ? -1 : 1;
                var a = s < 0 ? left : right;
                float weight = (1-reach)*(1-low)*(1-motion)*(.42f+.56f*listen);
                a.arm.rotation = Quaternion.Slerp(a.arm.rotation,
                    transform.rotation*Quaternion.Euler(-16,0,s*49),weight);
                a.elbow.rotation = Quaternion.Slerp(a.elbow.rotation,
                    transform.rotation*Quaternion.Euler(-159,-s*14,-s*17),weight);
                a.hand.rotation = Quaternion.Slerp(a.hand.rotation,
                    transform.rotation*Quaternion.Euler(-178,0,-s*16),weight);
                return;
            }
            for (int s=-1;s<=1;s+=2)
            {
                var a = s<0 ? left : right;
                var target = transform.InverseTransformPoint(head.position) +
                    P(s*(.167f+.081f*splay),-.33f+.064f*s-.063f*swing,.177f+.067f*s);
                float hold = (1-reach)*(1-.65f*motion);
                Forelimb(a,Vector3.Lerp(transform.InverseTransformPoint(a.hand.position),target,hold),
                    P(s*(.12f+.54f*splay),-1,-.17f));
                a.hand.rotation = Quaternion.Slerp(a.hand.rotation,transform.rotation*
                    Quaternion.Euler(-183+11*s,9*s,-s*(7+6*Sin(2*t+s))),hold);
            }
        }

        void Crawl(float t,float low,float reach,float stride,float look,float response,float breath,float swing)
        {
            float f = FootPhase*Tau;
            float land = motion*(.5f+.5f*Cos(f*2-1));
            float sweep = motion*Sin(f)+.1f*Sin(t);
            // Weight moves between the diagonal pairs. The chest rises before
            // the wrists leave the ground to make an attempted strike readable.
            var hips = P(-.052f*sweep,.689f-.157f*low+.179f*reach+.014f*breath
                -land*(.049f+.028f*gait),-.455f+.481f*reach);
            pelvis.localRotation = Quaternion.Euler(41-25*reach,8*swing,7*sweep);
            pelvis.localPosition = hips;
            for (int s=-1;s<=1;s+=2)
            {
                Side leg = s<0 ? left : right;
                float phase = Repeat(FootPhase+(s<0 ? 0 : .5f),1);
                Foot(leg,s,phase,low,reach,stride,0,response,-.827f);
            }
            hips.y += .47f*(left.ground+right.ground);
            hips.y = Min(hips.y,Min(Limit(left),Limit(right)));
            pelvis.localPosition = hips;
            Solve(left,-1,1);
            Solve(right,1,1);

            float twist = .085f*look-7*swing+4*pivot;
            Rotate(lumbar,78-45*reach+6*low,twist*.41f,-4*sweep);
            Rotate(chest,84-49*reach+5*low+2.1f*breath+6*land,twist,-9*sweep);
            Rotate(neck,77-37*reach+6*land,twist+.13f*look,4*sweep);
            throat.localPosition = P(0,.172f+.024f*reach,.019f);
            Rotate(throat,71-35*reach+8*low,.42f*look,-3*sweep);
            head.localPosition = P(0,.145f,.049f);
            Rotate(head,-18-4*low+17*reach+2.46f*breath,Clamp(.69f*look,-64,64),-6*sweep+3*breath);
            jaw.localRotation = Quaternion.Euler(5+3*breath+29*reach+6*land,2*Sin(4*t),0);
            Knuckle(left,-1,Repeat(FootPhase+.426f,1),stride,reach,response);
            Knuckle(right,1,Repeat(FootPhase+.926f,1),stride,reach,response);
        }

        void Knuckle(Side side,float sign,float phase,float stride,float reach,float response)
        {
            float plant = Lerp(.572f,.326f,gait);
            float swing = Clamp01((phase-plant)/(1-plant));
            float lift = motion*Sin(PI*swing);
            float travel = stride*motion*(plant*.5f-phase+Ease(swing));
            var target = P(sign*(.431f-.143f*tuck+.066f*lift),.128f+.252f*lift*lift,
                .643f+travel*(1-2*backing)+sign*.064f*(1-motion));
            float twist=sign*(11-19*Ease((reach-.08f)/.88f));
            Land(ref side.claw,ref target,phase,plant,reach,ref twist,false);
            float floor = 0;
            if (Application.isPlaying && Physics.Raycast(transform.TransformPoint(target+Vector3.up*.31f),
                Vector3.down,out var hit,.96f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                && hit.normal.y > .63f) floor = hit.point.y-transform.position.y;
            side.wristFloor = Lerp(side.wristFloor,floor,response);
            target.y += side.wristFloor;
            float strike = Ease((reach-.08f)/.88f);
            var thrust = P(.226f*sign,1.54f+.096f*sign,1.783f+.054f*sign);
            Forelimb(side,Vector3.Lerp(target,thrust,strike),P(sign*(1-.84f*tuck),.2f,-.6f));
            side.hand.rotation = transform.rotation*
                Quaternion.Euler(Lerp(-54+17*lift,-91,strike),twist,0)*
                Quaternion.Euler(0,-sign*90,0);
            for(int i=0;i<5;i++)
            {
                int k=i*3;
                float spread = i==4 ? -44 : 9*(i-1.5f);
                side.fingers[k].localRotation = Quaternion.Euler(spread,0,
                    sign*Lerp((i==4?25:51)-10*lift,-4,strike));
                side.fingers[k+1].localRotation = Quaternion.Euler(0,0,-sign*(19+13*lift));
                side.fingers[k+2].localRotation = Quaternion.Euler(0,0,-sign*(12+18*lift));
            }
            // Roll up onto the longest wet nail during the contact phase. The
            // projection uses each distal knuckle, including sideways wrist roll.
            if (strike < .05f)
            {
                float floorY=transform.position.y+side.wristFloor;
                float rise=0;
                for(int j=0;j<4;j++)
                {
                    var end=side.fingers[3*j+2].TransformPoint(-sign*.041f,j==2?-.137f:-.127f,.005f);
                    rise=Max(rise,floorY-end.y);
                }
                if(rise>.001f)
                {
                    var keep=side.hand.rotation;
                    Forelimb(side,target+Vector3.up*Min(.147f,rise),P(sign*(1-.84f*tuck),.2f,-.6f));
                    side.hand.rotation=keep;
                }
            }
        }

        // Analytic elbow in root space. Only solve to a reachable point, never
        // stretch the arm to pin a contact beyond the physical chain.
        void Forelimb(Side side,Vector3 target,Vector3 pole)
        {
            const float upper=.527f, fore=.569f;
            Vector3 arm = transform.InverseTransformPoint(side.arm.position);
            Vector3 axis = (target-arm).normalized;
            if (axis.sqrMagnitude < .01f) axis=Vector3.down;
            float len = Clamp((target-arm).magnitude,.07f,upper+fore-.001f);
            float along = (upper*upper-fore*fore+len*len)/(2*len);
            float across = Sqrt(Max(0,upper*upper-along*along));
            Vector3 elbow = axis*along+Vector3.ProjectOnPlane(pole,axis).normalized*across;
            side.arm.rotation = transform.rotation*Quaternion.FromToRotation(Vector3.down,elbow);
            side.elbow.rotation = transform.rotation*Quaternion.FromToRotation(Vector3.down,axis*len-elbow);
        }
    }
}
