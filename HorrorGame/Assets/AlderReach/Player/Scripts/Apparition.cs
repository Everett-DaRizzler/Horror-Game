using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    /// <summary>Visual pose only. The shared encounter controller supplies the root and clocks.</summary>
    [DisallowMultipleComponent]
    public sealed partial class Apparition : MonoBehaviour
    {
        public Transform pelvis, lumbar, chest, neck, throat, head, jaw;
        [Serializable]
        public sealed class Side
        {
            public Transform thigh, shin, ankle, toe, arm, elbow, hand;
            public Transform[] fingers = new Transform[15];
            [NonSerialized] internal Vector3 target, normal;
            [NonSerialized] internal float pitch, roll, yaw, ground, wristFloor;
            [NonSerialized] internal Support boot, claw;
        }
        public Side left = new Side(), right = new Side();
        public int variant;
        public float FootPhase { get; private set; }
        public const float Femur = .657f, Tibia = .671f, Sole = .122f;
        const float Tau = PI * 2;

        float previousDistance, previousTime, motion, gait, backing, pivot, direction;
        Vector3 previousRoot;
        bool started;
        static Vector3 P(float x, float y, float z) => new Vector3(x,y,z);
        static float Ease(float x)
        {
            x = Clamp01(x);
            return x*x*(3-2*x);
        }
        static float Bell(float t, float width) => Exp(-t*t/(width*width));
        static float Beat(float t) => Bell(t-.199f,.056f)+.81f*Bell(t-.493f,.051f);

        // FootPhase 0 = left contact, .5 = right. Integrating the distance increment
        // preserves the foot under load as the stride length changes with pace.
        public void Pose(float seconds, float distance, float speed, float turn, float look, float crouch, float lunge)
        {
            Vector3 root = transform.position;
            // The frozen silhouette keeps its exact gait, fingers, head and ground contacts.
            if (frozen && started)
            {
                previousRoot = root;
                previousTime = seconds;
                previousDistance = distance;
                return;
            }
            windowPosed = false;
            Vector3 delta = transform.InverseTransformDirection(root - previousRoot);
            float dt = seconds - previousTime;
            float advance = distance - previousDistance;
            bool cut = !started || dt < -.002f || dt > .65f || Abs(advance) > 3.7f || delta.sqrMagnitude > 12;
            BeginContacts(cut);
            started = true;
            previousRoot = root;
            previousTime = seconds;
            previousDistance = distance;
            dt = Clamp(dt,0,.15f);
            float response = cut ? 1 : 1-Exp(-dt*16);
            speed = Clamp(speed,0,8);
            look = Clamp(look,-140,140);
            turn = Clamp(turn/193,-1,1);
            float low = Clamp01(crouch);
            // Draw the neck in and stoop through lintels instead of scaling the anatomy.
            tuck = cut ? (confined ? 1 : 0) : MoveTowards(tuck,confined ? 1 : 0,dt*5.5f);
            if (variant != 2) low = Max(low,(variant==3 ? .917f : .765f)*tuck);
            else low *= 1-.93f*tuck; // Raise the stalking head over a doorstep.
            float reach = Clamp01(lunge);
            motion = Lerp(motion,Ease(speed/.43f),response);
            gait = Lerp(gait,Ease((speed-1.7f)/3.6f),response);
            pivot = Lerp(pivot,turn,response);
            if (cut) { backing = 0; direction = 0; }
            else if (Abs(delta.z)+Abs(delta.x) > .0002f)
            {
                float heading = Atan2(delta.x,Max(.0001f,Abs(delta.z)))*Rad2Deg;
                direction = Lerp(direction,Clamp(heading,-59,59),response);
                backing = Lerp(backing,delta.z < 0 ? 1 : 0,response);
            }
            float stride = Lerp(1.56f,3.36f,gait)*(1-.32f*low);
            if (variant == 2) stride = Lerp(1.33f,2.59f,gait)*(1-.22f*low);
            float swivel = Ease(Abs(pivot)*1.9f)*(1-motion);
            float cycle = cut ? distance/stride : FootPhase+Abs(advance)/stride+dt*1.32f*swivel;
            FootPhase = Repeat(cycle,1);
            float t = seconds+variant*1.443f;
            float f = FootPhase*Tau;
            float mirror = variant == 0 ? 1 : -1;
            float support = Sin(f+.164f)*(motion+swivel);
            float swing = Cos(f-.311f)*motion*(1-2*backing);
            float breathe = Sin(t*1.87f+.28f*Sin(t*.8f));
            float listen = Ease((Sin(t*.83f+.5f*Sin(t*1.04f))-.39f)*3.06f)*(1-motion);
            float load = (.5f+.5f*Cos(2*f-Lerp(.95f,1.51f,gait)))*motion;
            if (variant == 2)
            {
                Crawl(t,low,reach,stride,look,response,breathe,swing);
                return;
            }
            float lower = Max(low,.63f*reach);
            Vector3 hips = P(-.047f*support+.014f*Sin(t*.91f)*(1-motion),
                1.402f-.515f*lower-.046f*gait-load*(.038f+.063f*gait)+.009f*breathe-.03f*listen,
                -.23f*low+.106f*reach-.026f*gait);
            pelvis.localRotation = Quaternion.Euler(5*lower,8*swing-7*pivot,3*support-1.9f*mirror);
            pelvis.localPosition = hips;
            // Only two short downward probes. Ignore triggers and steep sides of clutter.
            Foot(left,-1,FootPhase,low,reach,stride,swivel,response);
            Foot(right,1,Repeat(FootPhase+.5f,1),low,reach,stride,swivel,response);
            hips.y += .47f*(left.ground+right.ground);
            hips.y = Min(hips.y,Min(Limit(left),Limit(right)));
            pelvis.localPosition = hips;
            Solve(left,-1,low);
            Solve(right,1,low);

            float bend = Max(46*low,43*reach);
            float lean = gait*17*(1-reach)*(1-low);
            float twist = look*.094f - swing*(6+6*gait)+pivot*12;
            float bank = 2*support-.044f*look-7*pivot+.73f*Sin(t*2.043f);
            Rotate(lumbar,-4+.6f*lean+bend,twist*.34f,bank*.31f);
            Rotate(chest,9+lean+bend*1.21f+2.4f*breathe+4*listen,
                twist-8*mirror*reach,bank+mirror*(4+listen*4));
            // The upper neck uncoils last, well after the shoulders have levelled.
            float attention = Clamp(look*.84f+pivot*4,-117,117)*(1-.8f*reach);
            float crane = Max(Ease(low*1.68f),reach);
            float extend = 1-crane;
            float tilt = mirror*(5+14*listen+2*Sin(t*1.153f));
            if (variant == 1) tilt = 19*(1-motion) - 15*Sin(2*f)*motion;
            if (variant == 3) tilt = -7 + 16*Sin(t*1.07f)*(1-motion);
            Rotate(neck,22+54*crane+extend*(14*gait+11*listen),attention*.29f+twist*.37f,bank+tilt*.4f);
            throat.localPosition = P(0,.166f+extend*(.049f+.007f*breathe),.019f);
            Rotate(throat,14+57*crane+extend*(15*gait+17*listen),attention*.64f,tilt*.54f);
            head.localPosition = P(0,.122f+.078f*extend,.069f);
            Rotate(head,14-8*low-6*gait+10*reach+2.2f*breathe+5*listen-.055f*Abs(look),
                attention+twist*.22f,tilt*(1-.9f*reach)-8*reach*mirror);
            jaw.localRotation = Quaternion.Euler(1.4f+1.26f*breathe+1.48f*listen+14*reach,mirror*(.67f+2.5f*reach),0);
            float beat = Repeat(t+1.32f,8.71f);
            Arm(left,-1,t,swing,low,reach,breathe,listen,beat,mirror < 0);
            Arm(right,1,t,swing,low,reach,breathe,listen,beat,mirror > 0);
            if (variant == 1 || variant == 3)
                Gesture(t,look,low,reach,listen,swing);
        }

        void Rotate(Transform bone, float x, float y, float z) =>
            bone.rotation = transform.rotation * Quaternion.Euler(x,y,z);

        void Foot(Side leg, float sign, float phase, float low, float reach, float stride,
            float swivel, float response, float hind=0)
        {
            float stance = Lerp(.606f,.314f,gait);
            float swing = Clamp01((phase-stance)/(1-stance));
            float sweep = Sin(PI*swing);
            // Cubic return has matching velocity at toe-off and heel strike.
            float z = stride*motion*(stance*.5f-phase+Ease(swing));
            float lift = (.076f+.32f*gait)*motion*sweep*sweep*(1+.39f*Cos(swing*PI));
            float toeOff = Bell(phase-stance,.093f);
            float land = Bell(Min(phase,1-phase),.062f);
            leg.pitch = motion*(toeOff*(20+13*gait)+sweep*(14+29*gait)*(1-swing)-land*(10-7*gait));
            leg.roll = toeOff*motion*(15+11*gait);
            float kick = sign*(.166f-.044f*motion+.069f*low+.035f*sweep);
            Vector3 ankle = Quaternion.Euler(0,direction,0)*P(0,0,z);
            ankle.z *= 1-2*backing;
            ankle.x += kick;
            if(hind!=0)ankle.x+=sign*(.118f-.084f*tuck);
            ankle.z += hind;
            ankle.z += sign*(.047f*(1-motion)+(hind==0?.193f*reach:0)+.073f*low)+pivot*swivel*sign*.084f*Sin(Tau*phase);
            // The toe hinge is 184 mm forward of the ankle with the last
            // lug another 69 mm ahead. Roll around that hinge at push-off.
            float angle=leg.pitch*Deg2Rad;
            float toe=.184f*Sin(angle)+.069f*Sin((leg.pitch-leg.roll)*Deg2Rad);
            float liftSole=Max(toe,-.085f*Sin(angle))+Sole*(Cos(angle)-1);
            ankle.y = Sole+lift+.065f*swivel*sweep*sweep+Max(0,liftSole);
            leg.yaw = hind!=0 ? sign*(34+7*gait-12*tuck)+direction*.32f :
                sign*(6+7*low)+direction*.46f+pivot*(9+swivel*12*Cos(Tau*phase));
            Land(ref leg.boot,ref ankle,phase,stance,reach,ref leg.yaw,true);
            float floor = 0;
            Vector3 up = Vector3.up;
            if (Application.isPlaying && Physics.Raycast(transform.TransformPoint(P(ankle.x,.43f,ankle.z+.042f)),
                Vector3.down,out var hit,.91f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                && hit.normal.y > .63f)
            {
                floor = hit.point.y-transform.position.y;
                up = transform.InverseTransformDirection(hit.normal);
            }
            float settling=motion*Ease((stance-phase)*18);
            leg.ground = Lerp(leg.ground,floor,Lerp(response,1,settling));
            leg.normal = Vector3.Lerp(leg.normal,up,response);
            ankle.y += leg.ground;
            leg.target = ankle;
        }

        float Limit(Side leg)
        {
            Vector3 d = transform.InverseTransformPoint(leg.thigh.position)-leg.target;
            const float length = Femur+Tibia-.005f;
            return pelvis.localPosition.y-d.y+Sqrt(Max(.01f,length*length-d.x*d.x-d.z*d.z));
        }

        void Solve(Side leg, float sign, float low)
        {
            Vector3 origin = transform.InverseTransformPoint(leg.thigh.position);
            Vector3 d = leg.target-origin;
            float len = Max(.08f,d.magnitude);
            Vector3 axis = d/len;
            float along = (Femur*Femur-Tibia*Tibia+len*len)/(2*len);
            float across = Sqrt(Max(0,Femur*Femur-along*along));
            Vector3 pole = Quaternion.Euler(0,leg.yaw+low*sign*14,0)*Vector3.forward;
            Vector3 knee = axis*along+Vector3.ProjectOnPlane(pole,axis).normalized*across;
            Quaternion facing = Quaternion.Euler(0,leg.yaw,0);
            leg.thigh.rotation = transform.rotation*Quaternion.FromToRotation(Vector3.down,knee)*facing;
            leg.shin.rotation = transform.rotation*Quaternion.FromToRotation(Vector3.down,d-knee)*facing;
            leg.ankle.rotation = transform.rotation*Quaternion.FromToRotation(Vector3.up,leg.normal)
                *facing*Quaternion.Euler(leg.pitch,0,0);
            leg.toe.localRotation = Quaternion.Euler(-leg.roll,0,0);
        }

        void Arm(Side a, float sign, float t, float swing, float low, float reach, float breath,
            float listen, float beat, bool leading)
        {
            float drag = leading ? 1 : .31f;
            float strike = Beat(beat)*drag*(1-motion);
            float hold = Ease(beat/.18f)*(1-Ease((beat-.57f)/1.11f))*drag*(1-motion);
            float idle = (1-motion)*Sin(t*1.72f+sign*.78f);
            float stride = -sign*swing;
            float lift = reach*(leading ? 1 : .66f);
            float upper = 8+15*gait+stride*(16+25*gait)+2*idle-15*low-9*hold;
            float fore = -9-36*gait+stride*(18+24*gait)+2*breath-33*low-drag*listen*12-19*hold-6*strike;
            float wrist = -2-32*gait+stride*26+7*idle-11*low-6*hold-20*strike;
            // Release the wrist a fraction after the elbow changes direction.
            wrist += 5.8f*sign*motion*Sin(Tau*FootPhase-.31f);
            fore += (leading ? 2 : -3)*gait;
            upper += (leading ? 2 : -3)*gait;
            Rotate(a.arm,Lerp(upper,-78,lift),-6*sign+direction*.2f,
                sign*(5+9*gait+7*low+2*idle+6*reach));
            Rotate(a.elbow,Lerp(fore,-100,lift),-sign*(6+4*reach),sign*(2+5*low-4*gait));
            // Fold the wrist forward when the dropped shoulder would otherwise
            // drive the trailing fingertips through the ground during a low turn.
            float clearance = transform.InverseTransformPoint(a.hand.position).y;
            float fold = Ease((.485f+.046f*tuck-clearance)/.187f);
            Rotate(a.hand,Lerp(wrist,-84,lift)-42*fold,sign*(-9-13*reach),sign*(-5+idle*4+8*gait));
            for (int j=0;j<5;j++)
            {
                bool thumb = j == 4;
                float trailing = j >= 2 && !thumb ? 1 : 0;
                float curl = (1-lift)*(9+4*j+19*gait+3*Sin(1.9f*t+sign-j*.42f)
                    +7*listen+7*hold+10*strike-trailing*drag*16) + lift*(6+trailing*8);
                float spread = thumb ? -32+curl*.39f : (j-1.5f)*(4+6*lift);
                int k = j*3;
                a.fingers[k].localRotation = Quaternion.Euler(spread,thumb ? sign*31 : 0,-sign*(curl*.57f+(thumb?14:0)));
                a.fingers[k+1].localRotation = Quaternion.Euler(0,0,-sign*curl);
                a.fingers[k+2].localRotation = Quaternion.Euler(0,0,-sign*(curl*.54f+5));
            }
        }
    }
}
