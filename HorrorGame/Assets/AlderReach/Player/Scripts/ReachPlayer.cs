using UnityEngine;
using Unity.Netcode;
using UnityEngine.Rendering;
using System;
using static UnityEngine.Mathf;

namespace Alder
{
    // The owner drives this body. Other peers reproduce the pose from compact motion data.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class ReachPlayer : NetworkBehaviour
    {
        public PlayerPose body;
        public SkinnedMeshRenderer fingers,expression;
        public SkinnedMeshRenderer[] garments;
        float faceTime,nextBlink=2.7f,lastWet=-1;
        public Renderer[] hideInside;
        public Light beam;
        public Renderer lens;
        public PlayerFoley foley;
        public RadioVoice voice;
        public CharacterController motor;
        public bool Local {get; private set;}
        public const float WalkSpeed=1.75f*1.25f, RunSpeed=4.65f*1.25f;
        public float Pitch => pitch;
        public float Draw => draw;
        public bool Grounded => grounded;
        public float Speed => motion.magnitude;
        public bool Lamp => lamp;
        public bool BeamOn => lamp&&!FlareSelected&&!Incapacitated;
        public bool Speaking => speaking;
        public Vector2 Travel => motion;
        public float Vertical => up;
        public float Yaw => yaw;
        // Low nibble: support, lamp, radio, valid snapshot. Replicate immersion
        // in the spare upper nibble so clients do not run a second water solver.
        internal static int ImmersionBits(float depth) => Clamp(RoundToInt(depth*11f),0,15)<<4;
        internal static float ReadImmersion(byte flags) => (flags>>4)*(1f/11f);
        public struct Motion : INetworkSerializable,IEquatable<Motion>
        {
            public Vector3 position;
            public Vector2 velocity;
            public float yaw,pitch,up,load;
            public byte flags;
            public bool reading;
            public bool Equals(Motion b) => position.Equals(b.position)&&velocity.Equals(b.velocity)&&yaw==b.yaw&&pitch==b.pitch&&up==b.up&&load==b.load&&flags==b.flags&&reading==b.reading;
            public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
            {
                s.SerializeValue(ref position);s.SerializeValue(ref velocity);
                s.SerializeValue(ref yaw);s.SerializeValue(ref pitch);s.SerializeValue(ref up);
                s.SerializeValue(ref load);s.SerializeValue(ref flags);s.SerializeValue(ref reading);
            }
        }
        readonly NetworkVariable<Motion> state=new NetworkVariable<Motion>(default,NetworkVariableReadPermission.Everyone,NetworkVariableWritePermission.Owner);
        readonly NetworkVariable<bool> marketOpen=new NetworkVariable<bool>(true);
        RiverFlow[] waterways;
        public float WaterDepth {get; private set;}
        bool ready,grounded,lamp=true,speaking,received,review;
        float draw,up,pitch,yaw,effort,grace,buffered;
        Vector2 motion;
        AlderGame game;
        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            foreach(var world in FindObjectsByType<AlderGame>())
                if(world.Session==NetworkManager){Bind(world,IsOwner);return;}
        }
        public void Bind(AlderGame session,bool owner)
        {
            game=session; Local=owner;ready=true;
            if(game.hardware)game.hardware.FitTorch(foley);
            motor.enabled=owner;
            if(owner)waterways=FindObjectsByType<RiverFlow>();
            yaw=transform.eulerAngles.y;
            SetExterior(!owner);
            if(owner)game.Possess(this);
            if(IsSpawned && IsServer && IsOwner)marketOpen.Value=game.DoorOpen;
            JoinRecords();
            JoinAccess();
            JoinRecovery();
            Animate(1/60f);
        }
        public void SetExterior(bool show)
        {
            review=show&&Local;
            foreach(var r in hideInside)r.shadowCastingMode=show?ShadowCastingMode.On:ShadowCastingMode.ShadowsOnly;
        }
        public void SetAim(float heading,float elevation)
        {
            yaw=Seated?Heading+Clamp(DeltaAngle(Heading,heading),-112,112):heading;
            pitch=Seated?Clamp(elevation,-43,64):Clamp(elevation,-78,82);
            transform.rotation=Quaternion.Euler(0,Heading,0);
        }
        public void Equip(bool light,bool talk)
        {
            if(lamp!=light)foley.Cue(light?"on":"off");
            if(speaking!=talk)foley.Cue(talk?"transmit":"release");
            lamp=light;speaking=talk;
        }
        // A single entry point for captured input and reproducible movement tests.
        public void Drive(Vector2 axes,bool run,bool jump,float dt)
        {
            if(!ready || !Local || !motor.enabled || Incapacitated)return;
            axes=Vector2.ClampMagnitude(axes,1);
            // Sample only on the owning peer. Network pose snapshots already include displacement.
            Vector3 current=Vector3.zero;
            WaterDepth=0;
            if(waterways!=null)foreach(var water in waterways)
            {
                if(!water||!water.TryCurrent(transform.position,out float level,out Vector3 flow)||level<=WaterDepth)continue;
                WaterDepth=level;
                current=flow;
            }
            float wading=SmoothStep(0,1,InverseLerp(.04f,.93f,WaterDepth));
            float afloat=SmoothStep(0,1,InverseLerp(.70f,1.19f,WaterDepth));
            bool fast=WaterDepth<.49f&&run&&axes.sqrMagnitude>.01f;
            if(grounded)grace=.105f;else grace-=dt;
            buffered=jump?.12f:buffered-dt;
            bool launch=buffered>0&&grace>0&&WaterDepth<.77f;
            if(launch){up=5.1f;grounded=false;grace=buffered=0;foley.Cue("jump");}
            else if(grounded)up=-2.4f;
            else if(WaterDepth<=.17f)up=Max(-36,up-15.9f*dt);
            // A damped heave keeps the eye above chop while the bed or a stair can
            // still lift the capsule. On a gravel bar only the boots experience drag.
            if(WaterDepth>.17f && !launch)
            {
                float heave=Clamp((WaterDepth-1.268f)*5.45f,-2.4f,3.8f);
                up=Lerp(Max(up,-4.3f),heave,1-Exp(-11.5f*dt));
                if(WaterDepth>1.43f)up=Max(up,Min(3.6f,(WaterDepth-1.35f)*6));
            }
            var target=axes*((fast?RunSpeed:WalkSpeed)*Lerp(1,.60f,wading)+.26f*afloat);
            motion=Vector2.MoveTowards(motion,target,dt*(grounded?17:4));
            Vector3 before=transform.position;
            // At the two edges of River Road the walk can be .41 m above the wet verge.
            float edge=Abs(before.x);
            float rise=edge>=6.8f&&edge<=8.1f&&before.z>=-115&&before.z<=309?.45f:.31f;
            if(motor.stepOffset!=rise)motor.stepOffset=rise;
            var advection=current*(.075f*wading+.318f*afloat);
            var shift=(transform.forward*motion.y+transform.right*motion.x+Vector3.up*up+advection)*dt;
            if(game&&game.presence)shift=game.presence.SlidePast(before,shift);
            var hit=motor.Move(shift);
            if((hit&CollisionFlags.Above)!=0&&up>0)up=0;
            bool touch=(hit&CollisionFlags.Below)!=0;
            if(touch&&!grounded&&up< -3.2f&&WaterDepth<.09f)foley.Cue("land");
            grounded=touch;
            if(touch)up=-2.4f;
            var travel=transform.InverseTransformVector((transform.position-before)/Max(dt,.0001f)-advection);
            if(touch)motion=Vector2.ClampMagnitude(new Vector2(travel.x,travel.z),motion.magnitude);
            // Breathing follows actual pace. It never restricts movement.
            effort=MoveTowards(effort,.72f*InverseLerp(WalkSpeed+.15f,RunSpeed,motion.magnitude),dt*.32f);
            if(transform.position.y < -90)game.Rescue();
        }
        public void Place(Vector3 p,float heading,float elevation=0)
        {
            motor.enabled=false;transform.position=p;SetAim(heading,elevation);
            motion=Vector2.zero;up=0;WaterDepth=0;grounded=false;grace=buffered=0;motor.enabled=Local;
        }
        void LateUpdate()
        {
            if(!ready||!game)return;
            float dt=Min(.1f,Time.deltaTime);
            UpdateRecovery();
            if(!Local && IsSpawned && !Incapacitated)
            {
                var frame=state.Value;
                if((frame.flags&8)!=0)
                {
                    float blend=!received||(frame.position-transform.position).sqrMagnitude>4?1:1-Exp(-19*dt);
                    if(!Seated)transform.position=Vector3.Lerp(transform.position,frame.position,blend);
                    SetAim(LerpAngle(yaw,frame.yaw,blend),Lerp(pitch,frame.pitch,blend));
                    WaterDepth=ReadImmersion(frame.flags);
                    if(received&&grounded&&(frame.flags&1)==0&&frame.up>1&&WaterDepth<.77f)foley.Cue("jump");
                    if(received&&!grounded&&(frame.flags&1)!=0&&WaterDepth<.09f)foley.Cue("land");
                    grounded=(frame.flags&1)!=0;motion=frame.velocity;up=frame.up;effort=frame.load;
                    Equip((frame.flags&2)!=0,(frame.flags&4)!=0);received=true;
                }
            }
            if(Seated)
            {
                transform.position=Car.Seat(Side);
                effort=MoveTowards(effort,0,dt*.32f);
                grounded=true;motion=Vector2.zero;up=WaterDepth=0;
            }
            if(IsSpawned&&Local)
                state.Value=new Motion{position=transform.position,velocity=motion,yaw=yaw,pitch=pitch,load=effort,up=up,reading=game.PausedForReading,
                    flags=(byte)(8|(grounded?1:0)|(lamp?2:0)|(speaking?4:0)|ImmersionBits(WaterDepth))};
            if(IsSpawned&&OwnerClientId==Unity.Netcode.NetworkManager.ServerClientId)
            {
                if(IsServer)marketOpen.Value=game.DoorOpen;
                else game.SetDoor(marketOpen.Value);
            }
            Animate(dt);
            if(Local && !review)game.Follow(this);
        }
        void Animate(float dt)
        {
            draw=MoveTowards(draw,speaking?1:0,dt/.91f);
            UpdateSignal(dt);
            body.torchRaised=lamp||FlareSelected;
            body.seated=Seated;body.lookYaw=DeltaAngle(Heading,yaw);
            body.Pose(motion,grounded,up,pitch,draw,effort,Local&&!review,dt,WaterDepth);
            fingers.SetBlendShapeWeight(0,100*body.leftGrip);
            faceTime+=dt;
            if(expression&&(!Local||review))
            {
                float age=faceTime-nextBlink;
                expression.SetBlendShapeWeight(0,age<0?0:100*Clamp01(1-Abs(age-.074f)/.074f));
                if(age>.16f)nextBlink=faceTime+2.6f+2.9f*Mathf.PerlinNoise(faceTime,1.72f);
                float syllable=.43f+.26f*Sin(faceTime*25.7f)+.19f*Sin(faceTime*38);
                expression.SetBlendShapeWeight(1,Max(100*Clamp01((draw-.84f)/.16f)*syllable,voice.VoiceLevel*48)+effort*9);
            }
            if(game&&game.Wetness!=lastWet)
            {
                lastWet=game.Wetness;
                var block=new MaterialPropertyBlock();
                block.SetFloat("_SmoothnessRemapMin",.159f*lastWet);
                block.SetColor("_BaseColor",Color.Lerp(Color.white,new Color(.78f,.80f,.81f),lastWet));
                foreach(var r in garments)
                {
                    var mats=r.sharedMaterials;
                    for(int j=0;j<mats.Length;j++)
                        if(mats[j].HasProperty("_MaskMap")&&mats[j].GetTexture("_MaskMap"))
                            r.SetPropertyBlock(block,j);
                }
            }
            if(Incapacitated)body.Slump(Collapse);
            beam.enabled=BeamOn&&(!game||!game.Surveying);
            lens.enabled=beam.enabled;
            if(game&&game.inquiry)AimBeam(dt);
            foley.Tick(effort,motion.magnitude,grounded,body.leftStep,body.rightStep,Local,dt,WaterDepth);
        }
        public void OperateDoor()
        {
            if(Incapacitated)return;
            if(!IsSpawned)game.SetDoor(!game.DoorOpen);
            else if(IsOwner)RequestDoorRpc();
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void RequestDoorRpc()
        {
            if(game && !Incapacitated && Vector3.Distance(transform.position,game.marketDoor.position)<3.4f)
                game.SetDoor(!game.DoorOpen);
        }
    }
}
