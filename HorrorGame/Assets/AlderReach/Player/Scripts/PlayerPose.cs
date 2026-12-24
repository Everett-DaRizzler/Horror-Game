using UnityEngine;

namespace Alder
{
    /// <summary>
    /// In-place full-body pose for the Alder rig. The controller owns the root and calls Pose
    /// after moving it. Bind axes are the character's axes, with +Z forward and +X right.
    /// Phase 0 is left contact. The radio follows the same reversible draw path in both views.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerPose : MonoBehaviour
    {
        public Transform[] joints;
        public Transform torch, radio;
        public bool torchRaised = true;
        [System.NonSerialized] public bool signalGrip;
        [System.NonSerialized] public float signalDip, signalKick;
        float signalObstruction;
        [System.NonSerialized] public bool seated;
        [System.NonSerialized] public float lookYaw;
        [System.NonSerialized] public bool driving;
        [System.NonSerialized] public float steering;
        float raised;
        public LayerMask groundLayers = Physics.DefaultRaycastLayers;
        [System.NonSerialized] public float leftGrip, bob;
        [System.NonSerialized] public bool leftStep, rightStep;

        const float Tau = 2f * Mathf.PI;
        static Vector3 LGrip => new Vector3(.034f, -.029f, .065f);
        static Vector3 RGrip => new Vector3(-.034f, .022f, .074f);
        static Vector3 Seat => new Vector3(-.108f, -.056f, -.134f);
        static Vector3 Mouth => new Vector3(0, .033f, .106f);

        Transform rig, hips, spine, chest, neck, head, ownRoot;
        Transform[] source;
        Vector3 hipRest, previousPosition;
        Quaternion previousRotation;
        readonly RaycastHit[] contacts = new RaycastHit[12];
        readonly Side left = new Side(-1), right = new Side(1);
        bool ready, first = true, wasGrounded;
        float phase, effortPhase, slowPhase, move, run, air, shock, lastVertical, turn, directionYaw;
        float wade, brace, swim, stroke;
        float settle, loading, weight, torsoTurn, gaitStride, gaitSupport;
        float idleTilt, acceleration, accelerationSide, hipYield;
        Side pivoting;
        float pivotTime, pivotDuration;
        public float SwimWeight => swim;
        public float WadingWeight => wade * (1f - swim);
        Vector2 travel;

        sealed class Side
        {
            public readonly float sign;
            public Transform up, fore, hand, thigh, shin, ankle, toe;
            public Vector3 shoulder, locked, floorNormal;
            public float floor, clearance, pivotYaw, pivotHeight, legReach;
            public bool supporting;
            public Side(float direction) { sign = direction; }

            public bool Init(PlayerPose body, string prefix)
            {
                up = body.Bone(prefix + "UpperArm");
                fore = body.Bone(prefix + "Forearm");
                hand = body.Bone(prefix + "Hand");
                thigh = body.Bone(prefix + "Thigh");
                shin = body.Bone(prefix + "Shin");
                ankle = body.Bone(prefix + "Foot");
                toe = body.Bone(prefix + "Toe");
                if (!up || !fore || !hand || !thigh || !shin || !ankle || !toe) return false;
                shoulder = up.localPosition;
                legReach = shin.localPosition.magnitude + ankle.localPosition.magnitude - .002f;
                supporting = false;
                floor = clearance = 0;
                floorNormal = Vector3.up;
                return true;
            }
        }

        Transform Bone(string key)
        {
            for (int i = 0; i < joints.Length; i++)
                if (joints[i] && joints[i].name == key) return joints[i];
            return null;
        }

        bool Bind()
        {
            source = joints;
            if (joints == null || joints.Length == 0) return false;
            hips = Bone("Hips");
            spine = Bone("Spine");
            chest = Bone("Chest");
            neck = Bone("Neck");
            head = Bone("Head");
            if (!hips || !hips.parent || !spine || !chest || !neck || !head ||
                !left.Init(this, "L") || !right.Init(this, "R")) return false;
            rig = hips.parent;
            var controller = rig.GetComponentInParent<CharacterController>();
            ownRoot = controller ? controller.transform : rig;
            hipRest = hips.localPosition;
            first = true;
            phase = .185f;
            // Separate the rest rhythms of partners sharing this rig. No random
            // numbers or per-frame network traffic are needed.
            var player = ownRoot.GetComponent<ReachPlayer>();
            float offset = player && player.IsSpawned ? (player.OwnerClientId % 13) * 2.4f : 0f;
            slowPhase = Mathf.Repeat(offset, Tau);
            effortPhase = Mathf.Repeat(offset * .62f, Tau);
            return true;
        }

        static float Smooth(float start, float end, float x)
        {
            float t = Mathf.InverseLerp(start, end, x);
            return t * t * (3f - 2f * t);
        }

        static float Follow(float rate, float dt) => 1f - Mathf.Exp(-rate * dt);
        Vector3 Local(Transform t) => rig.InverseTransformPoint(t.position);
        Quaternion World(Quaternion q) => rig.rotation * q;

        internal void Slump(float t)
        {
            if(!hips)return;
            if(!seated){
                hips.localPosition+=new Vector3(0,-.50f,-.07f)*t;
                for(int i=0;i<2;i++){
                    var leg=i==0?left:right;
                    var foot=Local(leg.ankle);
                    foot.y+=.50f*t;foot.z+=.07f*t;
                    Solve(leg.thigh,leg.shin,leg.ankle,foot,
                        new Vector3(leg.sign*.31f,.16f,.48f),Quaternion.Inverse(rig.rotation)*leg.ankle.rotation);
                }
            }
            spine.localRotation*=Quaternion.Euler(27*t,0,-9*t);
            chest.localRotation*=Quaternion.Euler(18*t,0,-11*t);
            head.localRotation*=Quaternion.Euler(21*t,-8*t,5*t);
        }
        /// <summary>
        /// Velocity is local metres per second in the XZ plane. Pitch is positive down.
        /// radioT is linear travel time from holstered to speaking. dt is seconds.
        /// waterDepth is the surface height in metres above the controller base.
        /// Read contact pulses immediately after this call, once per simulated frame.
        /// </summary>
        public void Pose(Vector2 localVelocity, bool grounded, float verticalVelocity, float pitch,
            float radioT, float exertion, bool firstPerson, float dt, float waterDepth = 0f)
        {
            leftStep = rightStep = false;
            if (!ready || source != joints || !hips)
            {
                ready = Bind();
                if (!ready) return;
            }

            float elapsed = Mathf.Clamp(dt, 0f, .1f);
            bool reset = first || (rig.position - previousPosition).sqrMagnitude > 1f;
            float t = Mathf.Clamp01(radioT);
            pitch = Mathf.Clamp(pitch, -89f, 89f);
            exertion = Mathf.Clamp01(exertion);
            float speed = Mathf.Min(localVelocity.magnitude, 6.5f);
            float walkTarget = Smooth(.065f, .66f, speed);
            float sprintTarget = Smooth(ReachPlayer.WalkSpeed+.08f, ReachPlayer.RunSpeed-.22f, speed);
            raised = Mathf.MoveTowards(reset ? (torchRaised ? 1f : 0f) : raised,
                torchRaised ? 1f : 0f, elapsed * 2.48f);
            float change = reset ? 1f : Follow(15f, elapsed);
            move = Mathf.Lerp(move, walkTarget, change);
            run = Mathf.Lerp(run, sprintTarget, change);
            travel = Vector2.Lerp(travel, localVelocity, change);
            Vector2 dir = travel.sqrMagnitude > .0001f ? travel.normalized : Vector2.up;
            // The difference between the controller and its trailing body
            // velocity drives short weight transfers into a start or a stop.
            Vector2 changeOfPace = Vector2.ClampMagnitude(localVelocity - travel, 1f);
            float catchUp = reset ? 1f : Follow(10.5f, elapsed);
            acceleration = Mathf.Lerp(acceleration, changeOfPace.y, catchUp);
            accelerationSide = Mathf.Lerp(accelerationSide, changeOfPace.x, catchUp);
            // Support, rather than just depth, distinguishes a high step over
            // a flooded ledge from the first kick after stepping off it.
            float immerse = reset ? 1f : Follow(12f, elapsed);
            wade = Mathf.Lerp(wade, Smooth(.042f, .69f, waterDepth), immerse);
            brace = Mathf.Lerp(brace, Smooth(.68f, 1.11f, waterDepth), immerse);
            float afloat = grounded ? 0f : Smooth(.68f, 1.16f, waterDepth);
            swim = Mathf.Lerp(swim, afloat, reset ? 1f : Follow(grounded ? 15f : 9f, elapsed));
            if (wade < .0001f) wade = 0f;
            if (brace < .0001f) brace = 0f;
            if (swim < .0001f) swim = 0f;
            float drive = Smooth(.08f, 1.32f, travel.magnitude);
            float frequency = .59f + .49f * drive + .055f * exertion;
            stroke = Mathf.Repeat(stroke + Tau * elapsed * frequency, Tau);
            float yawDelta = reset ? 0f : Mathf.DeltaAngle(previousRotation.eulerAngles.y, rig.eulerAngles.y);
            float yawRate = elapsed < .0001f ? 0 : yawDelta / elapsed;
            turn = Mathf.Lerp(turn, Mathf.Clamp(yawRate / 155f, -1, 1), reset ? 1f : Follow(12f, elapsed));
            Pivot(yawDelta, elapsed, reset || seated || !grounded, speed > .18f);
            float trail = -.38f * turn * move + .5f * (left.pivotYaw + right.pivotYaw);
            torsoTurn = Mathf.Lerp(torsoTurn, Mathf.Clamp(trail, -19f, 19f), reset ? 1f : Follow(14f, elapsed));
            directionYaw = Mathf.Lerp(directionYaw, 21f * dir.x * Mathf.Clamp(dir.y * 2.5f, -1, 1),
                reset ? 1f : Follow(8.5f, elapsed));
            float groundTravel = (rig.position - previousPosition).magnitude;
            bool allowLock = !reset && groundTravel > .0003f && groundTravel < .44f;
            previousRotation = rig.rotation;
            previousPosition = rig.position;
            // Compress into a landing before recovering. The response peaks at
            // about 55 ms regardless of the display or network update interval.
            if (!reset && grounded && !wasGrounded && !seated)
                loading = Mathf.Clamp01((-lastVertical - 1.25f) / 5.9f) * (1f - wade);
            if (reset || seated) loading = shock = 0f;
            float decay = Mathf.Exp(-18f * elapsed);
            shock = (shock + loading * elapsed * 45f) * decay;
            loading *= decay;
            lastVertical = verticalVelocity;
            air = Mathf.Lerp(air, grounded ? 0f : 1f, reset ? 1f : Follow(grounded ? 22f : 11f, elapsed));

            // Contact cadence and stance fraction both change with speed. As running
            // replaces walking, the short interval of double support becomes flight.
            float steps = Mathf.Min(speed / .275f,
                Mathf.Lerp(1.19f + Mathf.Min(speed, ReachPlayer.WalkSpeed) * .627f, 3.34f, sprintTarget));
            steps *= 1f - .115f * wade * (1f - run);
            float lateral = dir.x * dir.x;
            steps *= 1f + .119f * lateral;
            float prev = phase;
            if (grounded) phase = Mathf.Repeat(phase + .5f * steps * elapsed, 1f);
            if (!reset && grounded && wasGrounded && speed > .16f)
            {
                leftStep = phase < prev;
                rightStep = prev < .5f && phase >= .5f;
            }
            wasGrounded = grounded;
            float cycleLength = 2f * speed / Mathf.Max(.1f, steps);
            // At full walking pace keep the first heel down until the next
            // heel arrives. At speed the shorter stance leaves a flight phase.
            float supportLength = Mathf.Lerp(.869f, .903f, run);
            float stance = Mathf.Min(Mathf.Lerp(.568f, .292f, run),
                supportLength / Mathf.Max(.5f, cycleLength));
            // Shorter, quicker side steps allow full-speed travel under a
            // planted boot without crossing the legs or sliding the stance foot.
            stance *= 1f - .466f * lateral - .087f * Mathf.Max(0f, -dir.y);
            float geometric = reset ? 1f : Follow(23f, elapsed);
            gaitSupport = Mathf.Lerp(gaitSupport, stance, geometric);
            gaitStride = Mathf.Lerp(gaitStride, Mathf.Min(.908f, cycleLength * stance), geometric);
            float gait = move * (1f - air) * (1f - swim);
            effortPhase = Mathf.Repeat(effortPhase + Tau * elapsed * Mathf.Lerp(.228f, .695f, exertion), Tau);
            slowPhase = Mathf.Repeat(slowPhase + elapsed * .84f, Tau);
            float breath = Mathf.Sin(effortPhase) + .12f * Mathf.Sin(effortPhase * 2f);
            settle = (1f - move) * (1f - air) * (1f - wade);
            float bias = .77f + .17f * Mathf.Sin(slowPhase) + .06f * Mathf.Sin(2f * slowPhase + .8f);
            weight = settle * bias;
            idleTilt = settle * Mathf.Sin(slowPhase * 2f - .5f);
            float sway = Mathf.Sin(phase * Tau);
            float opposing = Mathf.Cos(phase * Tau);
            float dip = -Mathf.Cos(phase * 2f * Tau - .64f);
            float bounce = dip * gait;
            float lean = gait * (3.4f + 8.4f * run + 4.6f * wade) * dir.y;
            lean += (4.7f * acceleration + 2.07f * settle + 2.1f * exertion * (1f - run))
                * (1f - air);
            float thrust = drive * dir.y;
            float roll = swim * (3.1f * Mathf.Sin(stroke - .32f) - 4.9f * drive * dir.x);
            float scull = swim * Mathf.Sin(stroke * 2f - .73f);
            // Move the pelvis behind the chest as propulsion increases. The
            // neck stays near the aim axis even when the legs trail behind.
            lean += swim * (5.7f + 17.2f * thrust) + 1.55f * scull;
            bob = bounce * (.011f + .011f * run) + breath * (.0016f + exertion * .003f) - shock * .034f;
            bob += .0068f * scull;

            FootPose a = FootTarget(left, phase, gaitSupport, gaitStride, dir, grounded,
                verticalVelocity, allowLock, reset, elapsed);
            FootPose b = FootTarget(right, Mathf.Repeat(phase + .5f, 1f), gaitSupport, gaitStride, dir,
                grounded, verticalVelocity, allowLock, reset, elapsed);
            float uneven = Mathf.Clamp(Mathf.Min(left.floor, right.floor), -.12f, .01f) * (1f - air);
            float drop = -.013f - gait * (.039f + .023f * run) +
                bounce * (.023f + .018f * run) - .078f * shock + uneven;
            drop -= gait * (.008f + .018f * Mathf.Abs(dir.x) + .012f * Mathf.Max(0f, -dir.y));
            hips.localPosition = hipRest + new Vector3(
                -.024f * sway * gait - weight * .051f + .006f * roll - .012f * accelerationSide,
                drop + .002f * breath + .013f * scull - .023f * swim - .004f * weight,
                -.015f * shock - swim * (.044f + .117f * thrust) - .009f * settle - .016f * acceleration);
            float hipYaw = move * directionYaw + opposing * gait * dir.y * (5f + 3f * run);
            hipYaw += swim * (5.7f * Mathf.Sin(stroke + .42f) - 3.1f * turn);
            float hipsTrail = torsoTurn - weight * 3.8f;
            hips.localRotation = Quaternion.Euler(lean * .28f, hipYaw + hipsTrail,
                gait * sway * 2.5f + .45f * roll - 2.48f * weight);
            spine.localRotation = Quaternion.Euler(lean * .38f + 8f * shock + pitch * .067f,
                -.64f * hipYaw - .43f * hipsTrail, -gait * sway * 1.8f - dir.x * gait * 3.3f +
                .34f * roll + 1.84f * weight - accelerationSide * 3.2f);
            float reach = Smooth(0, .23f, t) * (1f - Smooth(.39f, .71f, t));
            float talk = Smooth(.64f, 1, t);
            chest.localRotation = Quaternion.Euler(lean * .34f + pitch * .084f +
                breath * (.47f + exertion * .83f) - reach * 4.2f, -.86f * hipYaw - turn * 3f -
                8.2f * reach + 3f * talk - .38f * hipsTrail + 5.1f * weight,
                -.51f * sway * gait + 3f * reach + .21f * roll + 2.45f * weight + .42f * idleTilt);
            neck.localRotation = Quaternion.Euler(.146f * pitch + 2f * talk + .87f * settle,
                turn * 2f - .16f * torsoTurn, -1.3f * reach - .37f * weight);
            // The head steadies the gaze as the shoulders counter-rotate. These
            // rotations only affect the visible rig. Input still controls aim.
            head.rotation = World(Quaternion.Euler(pitch * .69f + 3.9f * talk + .48f * breath +
                1.32f * settle + .45f * idleTilt + 3.65f * shock,
                -5.2f * talk + 2.5f * turn + settle * Mathf.Sin(slowPhase) * 1.06f,
                -1.5f * talk + .56f * idleTilt - .95f * turn - .43f * sway * gait));
            // Let the pelvis settle for a low step or a long reach, then
            // recover smoothly. The adjustment stays out of the camera path.
            float needed = grounded && !seated ? Mathf.Max(LowerFor(left, a), LowerFor(right, b)) : 0f;
            hipYield = reset || seated ? needed : Mathf.Max(needed, hipYield - .28f * elapsed);
            hips.localPosition += Vector3.down * hipYield;
            if (seated)
            {
                // Fold knees around the column. Anchor hips to the cushion, and
                // turn the upper body independently of the fixed seat and pedals.
                leftStep = rightStep = false;
                hips.localPosition = hipRest + new Vector3(0,.112f,.10f);
                hips.localRotation = Quaternion.Euler(-4,0,0);
                spine.localRotation = Quaternion.Euler(-8,lookYaw*.12f,0);
                chest.localRotation = Quaternion.Euler(4 + pitch*.07f + breath*.48f,lookYaw*.23f,0);
                neck.localRotation = Quaternion.Euler(pitch*.2f,lookYaw*.16f,0);
                head.rotation = World(Quaternion.Euler(pitch*.81f,lookYaw*.92f,0));
                for (int side=0;side<2;side++)
                {
                    var leg=side==0?left:right;
                    Solve(leg.thigh,leg.shin,leg.ankle,new Vector3(leg.sign*.138f,.957f,.633f),
                        new Vector3(leg.sign*.16f,.70f,1),Quaternion.Euler(-14,leg.sign*7,0));
                    leg.toe.localRotation = Quaternion.identity;
                    leg.supporting = false;
                }
            }
            else
            {
                Leg(left, a);
                Leg(right, b);
            }
            Arms(t, pitch, breath, firstPerson, opposing, gait, dir, exertion);
            first = false;
        }

        // In a small look-around both boots remain on their original marks.
        // During a longer turn the trailing foot unweights and steps, then the
        // other catches up. Neither the controller nor the camera is rotated.
        void Pivot(float delta, float dt, bool reset, bool travelling)
        {
            if (reset || travelling)
            {
                float keep = reset ? 0f : Mathf.Exp(-20f * dt);
                left.pivotYaw *= keep;
                right.pivotYaw *= keep;
                left.pivotHeight *= keep;
                right.pivotHeight *= keep;
                pivoting = null;
                return;
            }
            left.pivotYaw = Mathf.Clamp(left.pivotYaw - delta, -38f, 38f);
            right.pivotYaw = Mathf.Clamp(right.pivotYaw - delta, -38f, 38f);
            if (pivoting == null)
            {
                float l = Mathf.Abs(left.pivotYaw), r = Mathf.Abs(right.pivotYaw);
                if (Mathf.Max(l, r) < 19f) return;
                pivoting = Mathf.Abs(l - r) < 1f ? (left.pivotYaw < 0f ? right : left)
                    : (l > r ? left : right);
                pivotTime = 0f;
                pivotDuration = Mathf.Lerp(.205f, .122f, Smooth(50f, 230f, Mathf.Abs(delta) / Mathf.Max(dt, .001f)));
            }
            float remaining = 1f - Smooth(0f, 1f, pivotTime);
            pivotTime = Mathf.Min(1f, pivotTime + dt / pivotDuration);
            pivoting.pivotYaw *= (1f - Smooth(0f, 1f, pivotTime)) / Mathf.Max(.0001f, remaining);
            float lift = Mathf.Sin(pivotTime * Mathf.PI);
            pivoting.pivotHeight = lift * lift * .033f;
            if (pivotTime >= 1f)
            {
                pivoting.pivotHeight = pivoting.pivotYaw = 0f;
                pivoting = null;
            }
        }

        struct FootPose
        {
            public Vector3 ankle;
            public Quaternion rotation;
            public float toe, contact;
        }

        float LowerFor(Side leg, FootPose target)
        {
            if (target.contact <= 0f) return 0f;
            Vector3 extent = Local(leg.thigh) - target.ankle;
            float heightSq = leg.legReach * leg.legReach - extent.x * extent.x - extent.z * extent.z;
            float excess = extent.y - Mathf.Sqrt(Mathf.Max(0f, heightSq));
            return target.contact * Mathf.Clamp(excess, 0f, .046f);
        }

        // The stance foot stays planted. Probe ahead of the swinging toe for
        // shallow cobbles, ignoring players, loose flotsam and trigger volumes.
        float StepClearance(Side s, Vector3 foot, Vector2 dir, float swing, float dt, bool reset)
        {
            if (reset) s.clearance = 0;
            if (swim > .2f || move < .12f || swing <= 0f || seated)
            {
                s.clearance = 0;
                return 0;
            }
            Vector3 ahead = foot + new Vector3(dir.x * .14f, .47f, dir.y * .14f);
            int count = Physics.RaycastNonAlloc(rig.TransformPoint(ahead), Vector3.down,
                contacts, .56f, groundLayers, QueryTriggerInteraction.Ignore);
            float rise = 0;
            for (int i = 0; i < count; i++)
            {
                var hit = contacts[i];
                if (hit.normal.y < .53f || hit.collider is CharacterController ||
                    hit.rigidbody || hit.transform.IsChildOf(ownRoot)) continue;
                rise = Mathf.Max(rise, rig.InverseTransformPoint(hit.point).y - s.floor);
            }
            float target = Mathf.Clamp(rise, 0f, Mathf.Lerp(.081f, .144f, wade));
            s.clearance = Mathf.Lerp(s.clearance, target, Follow(target > s.clearance ? 31f : 11f, dt));
            return wade * .091f + s.clearance;
        }

        FootPose FootTarget(Side s, float cycle, float stance, float stride, Vector2 dir,
            bool grounded, float verticalVelocity, bool allowLock, bool reset, float dt)
        {
            bool plant = cycle < stance;
            float support = Mathf.Clamp01(cycle / stance);
            float swing = Mathf.InverseLerp(stance, 1f, cycle);
            // Carry the ankle's rearward velocity through lift-off and let it
            // start travelling back before contact, instead of stopping at each end.
            float recovery = Mathf.Min(1.5f, (1f - stance) / stance) *
                swing * (1f - swing) * (2f * swing - 1f);
            float strikePoint = .45f + .012f * run + .035f * Mathf.Max(0f, -dir.y);
            float advance = strikePoint + (plant ? -support : Smooth(0f, 1f, swing) - 1f + recovery);
            float track = advance * stride * move;
            float lateral = Mathf.Abs(dir.x) * move;
            float width = .109f + (s.sign > 0f ? .016f : .005f) * settle + .113f * lateral;
            float stagger = s.sign * (settle * .052f + .055f * dir.x * move);
            Vector3 foot = new Vector3(s.sign * width + dir.x * track,
                0f, dir.y * track + stagger);
            foot = Quaternion.Euler(0f, s.pivotYaw, 0f) * foot;
            // Keep both legs on their own side. Side-stepping opens and then closes
            // the stance instead of driving a knee through the planted leg.
            foot.x = s.sign * Mathf.Max(.057f, s.sign * foot.x);
            bool supportNow = grounded && plant && move > .35f;
            Vector3 nominal = rig.TransformPoint(foot);
            if (supportNow && s.supporting && allowLock)
            {
                Vector3 correction = Vector3.ClampMagnitude(s.locked - nominal, .095f);
                correction.y = 0;
                foot += rig.InverseTransformVector(correction) *
                    (1 - Smooth(.72f, 1f, support)) * (1 - Mathf.Abs(turn) * .62f);
                foot.x = s.sign * Mathf.Max(.053f, s.sign * foot.x);
            }
            else s.locked = nominal;
            s.supporting = supportNow;

            // Sample each sole independently. Ignore the whole player hierarchy,
            // including a possible controller on a parent of the visual rig.
            float floor = 0f;
            Vector3 normal = Vector3.up;
            if (grounded)
            {
                int n = Physics.RaycastNonAlloc(rig.TransformPoint(foot + Vector3.up * .37f),
                    Vector3.down, contacts, .72f, groundLayers, QueryTriggerInteraction.Ignore);
                float nearest = float.PositiveInfinity;
                for (int i = 0; i < n; i++)
                {
                    RaycastHit hit = contacts[i];
                    if (hit.distance >= nearest || hit.normal.y < .58f ||
                        hit.collider is CharacterController || hit.rigidbody ||
                        hit.transform.IsChildOf(ownRoot)) continue;
                    nearest = hit.distance;
                    floor = Mathf.Clamp(rig.InverseTransformPoint(hit.point).y, -.165f, .23f);
                    normal = rig.InverseTransformDirection(hit.normal);
                }
            }
            float catchUp = reset ? 1f : Follow(grounded ? 24f : 12f, dt);
            s.floor = Mathf.Lerp(s.floor, floor, catchUp);
            s.floorNormal = Vector3.Slerp(s.floorNormal, normal, catchUp);
            float lift = Mathf.Sin(swing * Mathf.PI);
            float reverse = Smooth(.03f, .83f, -dir.y);
            float toeOff = Mathf.Lerp(24f + 13f * run, -14f - 6f * run, reverse);
            float strike = Mathf.Lerp(-10f, 14f, reverse);
            float roll = plant
                ? strike * (1 - Smooth(0, .22f, support)) + toeOff * Smooth(.69f, 1, support)
                : Mathf.Lerp(toeOff, strike, Smooth(.18f, .87f, swing));
            roll *= move * Mathf.Lerp(.36f, 1f, Mathf.Abs(dir.y));
            // As the shoe rolls off the ground, raise the ankle about the ball of
            // the foot. Counter-rotate the toe to keep its sole flat until lift-off.
            float rocker = (roll >= 0f ? .157f : .069f) * Mathf.Sin(Mathf.Abs(roll) * Mathf.Deg2Rad);
            float clearance = grounded ? StepClearance(s, foot, dir, swing, dt, reset) : 0f;
            foot.y = .10f + s.floor + rocker + s.pivotHeight +
                lift * move * (.084f + .143f * run + clearance);
            float yaw = s.sign * 5f + directionYaw * move + dir.x * move * 9f +
                s.pivotYaw + (s.sign > 0f ? 4.5f : 1f) * settle;
            float rising = Smooth(-2, 3, verticalVelocity);
            float lead = s.sign < 0f ? rising : 1f - rising;
            Vector3 flight = new Vector3(s.sign * .139f, .201f + lead * .105f,
                Mathf.Lerp(-.163f, .158f, lead));
            Quaternion sole = Quaternion.FromToRotation(Vector3.up,
                Vector3.Slerp(Vector3.up, s.floorNormal, (1 - air) * (1 - lift * .75f)));
            var result = new FootPose
            {
                ankle = Vector3.Lerp(foot, flight, air),
                contact = (1f - air) * (1f - swim) *
                    (1f - Smooth(0f, .16f, swing) + Smooth(.84f, 1f, swing)),
                rotation = sole * Quaternion.Euler(Mathf.Lerp(roll, 27 - lead * 22, air), yaw, 0),
                toe = -Mathf.Max(0f, roll) * (1 - Smooth(.0f, .33f, swing)) * (1 - air)
            };
            if (swim <= 0f) return result;

            // Each ankle recovers under a bent knee, sweeps out and down,
            // and turns the instep in on the return. The two kicks alternate.
            float kick = stroke + (s.sign < 0 ? 0 : Mathf.PI);
            float fold = .5f + .5f * Mathf.Sin(kick);
            float power = Mathf.Cos(kick);
            float push = Smooth(.08f, 1.32f, travel.magnitude);
            float heel = .202f + .213f * fold + .051f * push;
            float arc = .142f + .094f * (.5f + .5f * Mathf.Sin(kick + 1.37f));
            Vector3 kickFoot = new Vector3(
                s.sign * arc - dir.x * push * .069f, heel,
                -.131f - .198f * push * dir.y - .133f * power - .064f * fold);
            result.ankle = Vector3.Lerp(result.ankle, kickFoot, swim);
            result.rotation = Quaternion.Slerp(result.rotation,
                Quaternion.Euler(31f + 21f * power, s.sign * (21f - 11f * fold), -9f * s.sign * power), swim);
            result.toe = Mathf.Lerp(result.toe, 8f - 7f * fold, swim);
            return result;
        }

        void Leg(Side side, FootPose foot)
        {
            Vector3 pole = Quaternion.Euler(0, directionYaw * move + side.pivotYaw * .72f, 0) *
                new Vector3(side.sign * (.128f + .197f * swim), 0f, 1f);
            Solve(side.thigh, side.shin, side.ankle, foot.ankle, pole, foot.rotation);
            side.toe.localRotation = Quaternion.Euler(foot.toe, 0, 0);
        }

        // Analytic two-bone IK. The pole sets the bend plane. The segment lengths
        // are measured from the bind offsets, never rescaled to chase a target.
        void Solve(Transform root, Transform mid, Transform tip, Vector3 goal, Vector3 pole, Quaternion rotation)
        {
            Vector3 restA = mid.localPosition, restB = tip.localPosition;
            float a = restA.magnitude, b = restB.magnitude;
            Vector3 toGoal = goal - Local(root);
            float dist = toGoal.magnitude;
            Vector3 axis = dist > .0001f ? toGoal / dist : Vector3.down;
            float d = Mathf.Clamp(dist, Mathf.Abs(a - b) + .0005f, a + b - .0006f);
            float along = (a * a - b * b + d * d) / (2 * d);
            float across = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Vector3 bend = Vector3.ProjectOnPlane(pole, axis);
            if (bend.sqrMagnitude < .0001f) bend = Vector3.ProjectOnPlane(Vector3.right, axis);
            Vector3 upper = axis * along + bend.normalized * across;
            Vector3 lower = axis * d - upper;
            // Transport the bind bend plane to keep the sleeve and trouser seams
            // stable, especially when the forearm folds back toward the face.
            Vector3 restPlane = Vector3.Cross(restA, restB);
            Vector3 plane = Vector3.Cross(upper, lower);
            root.rotation = World(Quaternion.LookRotation(upper, plane) *
                Quaternion.Inverse(Quaternion.LookRotation(restA, restPlane)));
            mid.rotation = World(Quaternion.LookRotation(lower, plane) *
                Quaternion.Inverse(Quaternion.LookRotation(restB, restPlane)));
            tip.rotation = World(rotation);
        }

        void Arms(float t, float pitch, float breath, bool firstPerson,
            float opposing, float gait, Vector2 dir, float exertion)
        {
            Vector3 eye = new Vector3(0, 1.692f + bob, .124f);
            Quaternion view = Quaternion.Euler(pitch, seated ? lookYaw : 0, 0);
            float pulse = breath * (.0024f + exertion * .0043f);
            float swing = opposing * gait * dir.y;
            float sway = Mathf.Sin(phase * Tau) * gait;
            float dip = Mathf.Cos(phase * Tau * 2 - .42f) * gait;

            // The collar rises on the inhale. The shoulder carrying the light
            // draws forwards a little, while an empty arm hangs loose.
            float rest = seated ? 0f : settle;
            float shrug = rest * breath * (.0033f + .003f * exertion);
            right.up.localPosition = right.shoulder + new Vector3(0f, shrug, .008f * rest * raised);
            left.up.localPosition = left.shoulder + new Vector3(0f, shrug - .003f * rest, 0f);
            float pendulum = Mathf.Cos(phase * Tau - .19f) * gait * dir.y;
            // The grip and the aim axis are solved together. The light at the
            // front of the barrel therefore converges on a point in the gaze.
            Vector3 handle = eye + view * new Vector3(
                .211f + .009f * sway - .013f * turn, -.171f + pulse -
                dip * (.006f + run * .011f) - shock * .025f, .368f + .014f * swing);
            if (signalGrip)
            {
                // Keep the sight line clear. Fold in against walls.
                var originWS = rig.TransformPoint(eye);
                var reach = World(view) * new Vector3(.167f, -.119f, .539f);
                float obstructed = 0f;
                if (Physics.SphereCast(originWS, .035f, reach.normalized, out var hit, .633f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                    !hit.collider.transform.IsChildOf(ownRoot))
                    obstructed = 1f - Smooth(.19f, .625f, hit.distance);
                signalObstruction = Mathf.Max(obstructed, signalObstruction - Time.deltaTime * 4.9f);
                handle = eye + view * new Vector3(.167f + sway * .008f - .014f * turn,
                    -.172f + pulse - dip * (.004f + run * .008f) - .012f * shock - .142f * signalObstruction,
                    .369f + .009f * swing - .142f * signalObstruction - .059f * signalKick);
                if (seated) handle = eye + view * new Vector3(.112f, -.171f + pulse, .281f);
            }
            else if (seated) handle = eye + new Vector3(.165f, -.195f + pulse, .20f);
            if (signalDip > .001f) handle += view * new Vector3(.039f, -.149f, -.066f) * signalDip;
            if (!seated && pitch > 25f)
            {
                float down = Smooth(25, 84, pitch);
                handle.x += down * .094f;
                handle.z = Mathf.Max(handle.z, .197f + down * .024f);
            }
            Quaternion aim = Quaternion.LookRotation(eye + view * Vector3.forward * 5f - handle,
                view * Vector3.up);
            if (signalGrip)
                aim = view * Quaternion.Euler(-1.2f - 22f * signalKick + 41f * signalObstruction,
                    -3.9f, 3.4f + signalKick * 4.1f);
            aim *= Quaternion.Euler(23f * signalDip, 0f, -15f * signalDip);
            Vector3 raisedWrist = handle - aim * RGrip;
            Vector3 carryWrist = Local(right.up) + new Vector3(.106f + .023f * run - .014f * rest,
                -.514f + .047f * Mathf.Abs(pendulum) + .07f * run, .077f + pendulum * .143f + .023f * rest);
            if (seated) carryWrist=new Vector3(.17f,1.22f,.36f);
            Quaternion carry = Quaternion.Euler(62f - 12f * swing, -3f, -5f);
            // Brace the lowered lamp before the feet lose contact. On a
            // chest-deep shelf the player may still be walking for many steps.
            float armsUp = Mathf.Max(brace, swim);
            if (armsUp > 0f)
            {
                carryWrist = Vector3.Lerp(carryWrist, Local(right.up) +
                    new Vector3(.079f, -.026f + .016f * Mathf.Sin(stroke), .322f), armsUp);
                carry = Quaternion.Slerp(carry, Quaternion.Euler(11f, -7f, 7f), armsUp);
            }
            float lift = Smooth(0, 1, raised);
            // Sweep out in front of the shoulder when raising the light, even
            // when looking overhead. Leave a slight bend at full extension.
            Vector3 origin = Local(right.up);
            float range = right.fore.localPosition.magnitude + right.hand.localPosition.magnitude - .017f;
            raisedWrist = origin + Vector3.ClampMagnitude(raisedWrist - origin, range);
            Vector3 wrist = Vector3.Lerp(carryWrist, raisedWrist, lift) +
                new Vector3(.031f, 0, .102f + .113f * Smooth(0, 70, -pitch)) * Mathf.Sin(lift * Mathf.PI);
            Quaternion holding = Quaternion.Slerp(carry, aim, lift);
            Solve(right.up, right.fore, right.hand, wrist,
                new Vector3(.56f, -.87f, -.76f), holding);
            if (torch) torch.SetPositionAndRotation(right.hand.TransformPoint(RGrip), right.hand.rotation);

            // Pocket and hand share a pose during pickup. Space the draw in travel
            // time, so releasing the button halfway retraces the exact same arc.
            Vector3 seat = Local(hips) + hips.localRotation * Seat;
            Quaternion holstered = hips.localRotation;
            float approach = Smooth(0, .245f, t);
            leftGrip = Smooth(.181f, .296f, t);
            float extract = Smooth(.30f, .485f, t);
            Vector3 clear = seat + holstered * new Vector3(-.019f, .134f, -.039f);
            Vector3 device = Vector3.Lerp(seat, clear, extract);
            Quaternion deviceRotation = holstered * Quaternion.Euler(4f * extract, -9f * extract,
                -5f * extract);
            if (t > .485f)
            {
                Quaternion look = Quaternion.Inverse(rig.rotation) * head.rotation;
                Vector3 nearMouth = Local(head) + look * (Mouth + new Vector3(-.084f, -.071f, .072f));
                Quaternion reading = look * Quaternion.Euler(12f, -15f, 3f);
                if (firstPerson)
                {
                    nearMouth = eye + view * new Vector3(-.135f, -.109f, .221f);
                    reading = view * Quaternion.Euler(14f, -20f, 4f);
                }
                // Keep the device outside the hoodie even when looking straight
                // down. Tilt at the wrist, then let the elbow move out to the side.
                nearMouth.x -= .053f * Smooth(27, 83, pitch);
                nearMouth.z = Mathf.Max(.194f, nearMouth.z);
                nearMouth.y += pulse * .6f + .0034f * sway;
                Vector3 corner = Local(left.up) + new Vector3(-.212f, -.286f, -.045f);
                Vector3 front = Local(left.up) + new Vector3(-.099f, -.035f, .351f);
                // A quadratic through the flank and a second to the chin share a
                // tangent. Keeping the arc wide clears the side seam and elbow.
                float u = Smooth(.485f, 1f, t);
                Vector3 side = (corner + front) * .5f;
                device = u < .5f ? Arc(clear, corner, side, u * 2f)
                                  : Arc(side, front, nearMouth, u * 2f - 1f);
                Quaternion around = Quaternion.Euler(-12f, -41f, 11f);
                deviceRotation = Quaternion.Slerp(Quaternion.Slerp(deviceRotation, around, u),
                    Quaternion.Slerp(around, reading, u), u);
            }

            Quaternion grip = deviceRotation * Quaternion.Euler(-90f, 0, 0);
            Vector3 atDevice = device - grip * LGrip;
            Vector3 free = Local(left.up) + new Vector3(-.107f - run * .031f + .041f * rest,
                -.516f + .055f * Mathf.Abs(pendulum) + .138f * run + .046f * air,
                .057f - pendulum * (.172f + .067f * run) + .046f * run + .024f * rest - .016f * acceleration);
            if (seated) free=new Vector3(-.147f,1.218f,.38f);
            Quaternion relaxed = Quaternion.Euler(-10f + 21f * pendulum - run * 17f, 5f + rest * 5f, -6f);
            if (driving)
            {
                // Follow the nine o'clock grip around the service wagon's
                // raked steering column. Release it for the radio pickup arc.
                Quaternion turnWheel=Quaternion.AngleAxis(steering,new Vector3(0,-.333f,.943f));
                Vector3 rim=new Vector3(.008f,1.286f,.578f)+turnWheel*new Vector3(-.182f,.027f,.0095f);
                relaxed=turnWheel*Quaternion.Euler(-69f,2f,8f);
                free=rim-relaxed*LGrip;
                leftGrip=Mathf.Max(leftGrip,.89f*(1f-approach));
            }
            if (wade > 0f) free += wade * gait * new Vector3(-.071f, .107f, .046f);
            if (armsUp > 0f)
            {
                float amplitude = Mathf.Lerp(.36f, 1f, swim);
                float sweep = Mathf.Sin(stroke + .79f) * amplitude;
                float drawBack = Mathf.Cos(stroke + .79f) * amplitude;
                free = Vector3.Lerp(free, Local(left.up) + new Vector3(
                    -.23f - .095f * drawBack, -.194f - .042f * drawBack,
                    .139f + .191f * sweep), armsUp);
                relaxed = Quaternion.Slerp(relaxed, Quaternion.Euler(-48f - 19f * sweep,
                    -27f + 16f * drawBack, -28f - 18f * drawBack), armsUp);
            }
            Vector3 target = Vector3.Lerp(free, atDevice, approach) +
                new Vector3(-.059f, .017f, -.052f) * Mathf.Sin(approach * Mathf.PI);
            Quaternion hand = Quaternion.Slerp(relaxed, grip, approach);
            // Reach originates at the shoulder girdle. Reposition the clavicle
            // only for the final centimetres, leaving both arm lengths intact.
            Vector3 extension = target - Local(left.up);
            float available = left.fore.localPosition.magnitude + left.hand.localPosition.magnitude - .002f;
            float shift = Mathf.Clamp(extension.magnitude - available, 0, .088f) * (driving?1f:approach);
            left.up.position += rig.TransformVector(extension.normalized * shift);
            // Let the wrist pass the flank before the elbow swings forward.
            // An early pole change aligns it with the wrist and flips the sleeve.
            Vector3 elbow = Vector3.Lerp(new Vector3(-.57f, -.22f, -1f),
                new Vector3(-.52f, -1f, .22f), Smooth(.628f, .948f, t));
            Solve(left.up, left.fore, left.hand, target, elbow, hand);
            if (radio)
            {
                if (t <= .30f) radio.SetPositionAndRotation(rig.TransformPoint(seat), World(holstered));
                else radio.SetPositionAndRotation(left.hand.TransformPoint(LGrip),
                    left.hand.rotation * Quaternion.Euler(90f, 0, 0));
            }
        }

        static Vector3 Arc(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            return Vector3.Lerp(Vector3.Lerp(a, b, t), Vector3.Lerp(b, c, t), t);
        }
    }
}
