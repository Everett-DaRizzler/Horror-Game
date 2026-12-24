using System;
using UnityEngine;
using Unity.Netcode;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class AlderGame
    {
        internal SpurWagon wagon;

        // A separate runtime instance leaves every authored parking place, access
        // bit, clue anchor and baked LOD intact. It is scoped to this camera's world.
        void FitSpurWagon()
        {
            if(wagon||!Application.isPlaying||!inquiry)return;
            AccessPoint source=null;
            foreach(var point in access)
                if(point&&point.kind==AccessPoint.Kind.Car&&point.label!=null&&point.label.Contains("763 KJ")){
                    source=point;break;
                }
            if(!source)return;
            var root=new GameObject("North Spur  /  district service 06");
            var car=Instantiate(source,SpurWagon.Bay,Quaternion.identity,root.transform);
            car.label="North Spur 06";
            car.name="Coastline GL  /  North Spur 06";
            car.index=SpurWagon.FirstSeat;
            car.locked=true;
            wagon=root.AddComponent<SpurWagon>();
            wagon.Install(this,car);
            if(presence)presence.TrackWagonGlass(car);
        }

        bool InspectWagon(bool use,out string hint)
        {
            hint=null;
            if(!wagon||InCreation)return false;
            if(Local.AboardWagon){
                hint=wagon.RidingHint(Local,use);
                return true;
            }
            if(Local.Seated||!wagon.car)return false;
            if(inquiry&&inquiry.InspectMillKey(use,out hint))return true;
            if((transform.position-wagon.car.transform.position).sqrMagnitude>28)return false;
            if(!Physics.Raycast(transform.position,transform.forward,out var hit,2.55f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.transform!=wagon.car.transform)return false;
            hint=wagon.DoorHint(Local,hit.point,use);
            return true;
        }
    }

    public sealed partial class NightPresence
    {
        // Parked cars occupy low bits. Preserve the existing attack/broken pane
        // snapshot for this last vehicle even when NightPresence awakes first.
        internal void TrackWagonGlass(AccessPoint car)
        {
            foreach(var part in car.GetComponentsInChildren<MeshFilter>(true)){
                var mesh=part.sharedMesh;
                if(mesh&&(mesh.name.EndsWith("window glass")||mesh.name.EndsWith("distant glass")))
                    glass.Add(new PaneSet{car=car,filter=part,original=mesh,offset=30});
            }
        }
    }

    public sealed partial class ReachPlayer
    {
        // Sent from the host avatar, including when the driver's connection
        // disappears. Never let a guest supply a transform, speed, or key bit.
        internal struct WagonFrame : INetworkSerializable, IEquatable<WagonFrame>
        {
            public Vector3 position;
            public Quaternion rotation;
            public float speed,steer;
            public bool running,braking,valid;
            public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
            {
                s.SerializeValue(ref position);s.SerializeValue(ref rotation);
                s.SerializeValue(ref speed);s.SerializeValue(ref steer);
                s.SerializeValue(ref running);s.SerializeValue(ref braking);s.SerializeValue(ref valid);
            }
            public bool Equals(WagonFrame b)=>position.Equals(b.position)&&rotation.Equals(b.rotation)&&
                speed==b.speed&&steer==b.steer&&running==b.running&&braking==b.braking&&valid==b.valid;
        }
        readonly NetworkVariable<WagonFrame> wagonState=new NetworkVariable<WagonFrame>();
        internal WagonFrame WagonState=>wagonState.Value;
        internal void ShareWagon(WagonFrame state){
            if(IsSpawned&&IsOwner&&IsServer&&this==game.hostBody)wagonState.Value=state;
        }

        internal int WagonSeat {get;private set;}=-1;
        internal bool AboardWagon=>Car&&WagonSeat>=0&&game&&game.wagon&&game.wagon.car==Car;
        internal bool MovingWagon=>AboardWagon&&Abs(game.wagon.Speed)>1.25f;
        Vector3 SeatPosition=>AboardWagon?game.wagon.Seat(WagonSeat):Car.Seat(Side);

        // The rig already inherits the road grade. Keep networked yaw and pitch
        // in world coordinates, and apply only the local glance in the cabin.
        internal float DriverRigPitch=>AboardWagon&&WagonSeat==0?
            pitch-DeltaAngle(0,Car.transform.eulerAngles.x):pitch;

        internal bool AlignDriverEye(Transform eye)
        {
            if(!AboardWagon||WagonSeat!=0)return false;
            var glance=Quaternion.Euler(DriverRigPitch,DeltaAngle(Heading,yaw),0);
            eye.SetPositionAndRotation(game.wagon.DriverEye(body.bob),Car.transform.rotation*glance);
            return true;
        }

        void WagonPose()
        {
            body.driving=AboardWagon&&WagonSeat==0;
            body.steering=body.driving?game.wagon.RimTurn:0;
        }

        internal void TakeWagon(int seat)
        {
            if(!Local||Incapacitated||!game||game.InCreation||!game.wagon||seat<0||seat>SpurWagon.ClaimWheel)return;
            if(seat==SpurWagon.ClaimWheel&&!game.wagon.CanClaimWheel(this))return;
            if(!Seated&&!game.wagon.HasKey){game.Click(game.wagon.car,true);return;}
            if(!IsSpawned)Accept(SpurWagon.FirstSeat,seat,Seated);
            else if(IsOwner)UseRpc(SpurWagon.FirstSeat,seat,Seated);
        }

        internal void BoardWagon(int seat)=>SetRide(new Ride{code=SpurWagon.FirstSeat+seat});
        internal void ExitWagon(Vector3 place)=>SetRide(new Ride{exit=place});
        internal void LeaveWagonForTravel()
        {
            if(!Seated||IsSpawned&&!IsServer)return;
            if(AboardWagon)game.wagon.Halt();
            if(!Car.TryExit(Side,out var landing))landing=game.StartPoint(IsSpawned?startSlot.Value:0);
            ExitWagon(landing);
        }

        internal void MoveWheel(int pedal,int wheel,bool brake)
        {
            if(!Local||!AboardWagon||WagonSeat!=0)return;
            if(!IsSpawned||IsServer)game.wagon.Control(this,pedal,wheel,brake);
            else if(IsOwner)DriveWagonRpc((sbyte)pedal,(sbyte)wheel,brake);
        }

        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner,Delivery=RpcDelivery.Unreliable)]
        void DriveWagonRpc(sbyte pedal,sbyte wheel,bool brake)
        {
            if(ready&&game&&game.wagon)game.wagon.Control(this,pedal,wheel,brake);
        }

        internal void FollowWagon(float yawChange,float pitchChange)
        {
            // Preserve free mouse-look, including while reversing. Transfer the
            // vehicle turn and change in road grade before sampling the next pose.
            if(Local)SetAim(yaw+yawChange,pitch+pitchChange);
        }
    }
}
