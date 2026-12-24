using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Alder
{
    public sealed partial class ReachPlayer
    {
        // One server-written bit per opening or switch. A joining client reads
        // the complete snapshot on the host avatar before listening for changes.
        public struct AccessBits : INetworkSerializable, IEquatable<AccessBits>
        {
            ulong a,b,c,d,e,f,g,h;
            ulong Word(int n) => n switch {0=>a,1=>b,2=>c,3=>d,4=>e,5=>f,6=>g,_=>h};
            public bool Read(int index) => (Word(index>>6)&(1UL<<(index&63)))!=0;
            public void Toggle(int index)
            {
                ulong mask=1UL<<(index&63);
                switch(index>>6)
                {
                    case 0:a^=mask;break;case 1:b^=mask;break;case 2:c^=mask;break;case 3:d^=mask;break;
                    case 4:e^=mask;break;case 5:f^=mask;break;case 6:g^=mask;break;case 7:h^=mask;break;
                    default:throw new ArgumentOutOfRangeException(nameof(index));
                }
            }
            public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
            {
                s.SerializeValue(ref a);s.SerializeValue(ref b);s.SerializeValue(ref c);s.SerializeValue(ref d);
                s.SerializeValue(ref e);s.SerializeValue(ref f);s.SerializeValue(ref g);s.SerializeValue(ref h);
            }
            public bool Equals(AccessBits value)=>a==value.a&&b==value.b&&c==value.c&&d==value.d&&
                e==value.e&&f==value.f&&g==value.g&&h==value.h;
        }

        public struct Ride : INetworkSerializable, IEquatable<Ride>
        {
            public int code; // ±(scene index + 1), SpurWagon.FirstSeat + place, or zero on foot
            public Vector3 exit;
            public bool Equals(Ride other)=>code==other.code&&exit.Equals(other.exit);
            public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
            {s.SerializeValue(ref code);s.SerializeValue(ref exit);}
        }
        readonly NetworkVariable<AccessBits> world=new NetworkVariable<AccessBits>();
        readonly NetworkVariable<Ride> ride=new NetworkVariable<Ride>();
        internal static readonly List<ReachPlayer> Walkers=new List<ReachPlayer>(AlderGame.PlayerLimit);
        void OnEnable(){if(!Walkers.Contains(this)) Walkers.Add(this);}
        void OnDisable(){Walkers.Remove(this);}
        public bool Seated => Car;
        public AccessPoint Car {get;private set;}
        public int Side {get;private set;}
        public float Heading => Seated?Car.transform.eulerAngles.y:yaw;
        public bool Occupied(AccessPoint car,int side)
        {
            foreach(var p in Walkers)
                if(p&&p.game==game&&p.Car==car&&p.Side==side)return true;
            return false;
        }
        public bool IsChanged(int i) => world.Value.Read(i);
        void JoinAccess()
        {
            if(!IsSpawned)return;
            if(OwnerClientId==Unity.Netcode.NetworkManager.ServerClientId)
            {
                game.hostBody=this;
                if(!IsServer)game.Sync(default,world.Value,true);
                world.OnValueChanged+=WorldChanged;
            }
            ride.OnValueChanged+=RideChanged;
            if(ride.Value.code!=0) ApplyRide(ride.Value,true);
        }
        void WorldChanged(AccessBits old,AccessBits now) => game.Sync(old,now,false);
        public override void OnNetworkDespawn()
        {
            recovery.OnValueChanged-=OnRecovery;
            records.OnValueChanged-=RecordsChanged;
            world.OnValueChanged-=WorldChanged;
            ride.OnValueChanged-=RideChanged;
            if(game && game.hostBody==this)game.hostBody=null;
            base.OnNetworkDespawn();
        }
        public void Use(AccessPoint point,int side=1)
        {
            if(Incapacitated || !Local || !point || (Seated&&Car!=point))return;
            if(game.wagon&&point==game.wagon.car){
                TakeWagon(Seated?WagonSeat:side<0?0:1);
                return;
            }
            if(point.locked){game.Click(point,true);return;}
            if(!IsSpawned)Accept(point.index,side,Seated);
            else if(IsOwner)UseRpc(point.index,side,Seated);
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void UseRpc(int index,int side,bool leaving) => Accept(index,side,leaving);
        void Accept(int index,int side,bool leaving)
        {
            if(!game||game.InCreation)return;
            if(index==SpurWagon.FirstSeat){
                if(game&&game.wagon)game.wagon.Request(this,side,leaving);
                return;
            }
            if(Incapacitated||!game||index<0||index>=game.access.Length || (side!=1&&side!=-1))return;
            var p=game.access[index];
            if(!p || p.locked || leaving!=Seated)return;
            if(Seated)
            {
                if(p!=Car || !Car.TryExit(Side,out var safe))return;
                SetRide(new Ride{exit=safe});return;
            }
            var origin=transform.position+Vector3.up*1.59f;
            if(p.kind==AccessPoint.Kind.Car)
            {
                if(!p.CanBoard(origin,side)||Occupied(p,side))return;
                SetRide(new Ride{code=(index+1)*side});return;
            }
            if((origin-p.Centre).sqrMagnitude>3.45f*3.45f)return;
            if(game.presence)game.presence.Knock(p.Centre);
            ToggleAccess(p);
            if(p.kind==AccessPoint.Kind.Door&&p.On&&game.presence)game.presence.Opened(this,p);
        }
        internal void ToggleAccess(AccessPoint p){
            if(!p||p.locked||IsSpawned&&!IsServer)return;
            int index=p.index;
            if(!IsSpawned){p.Apply(!p.Changed);game.Click(p,false);return;}
            var host=game.hostBody;
            if(!host)return;
            var bits=host.world.Value;bits.Toggle(index);host.world.Value=bits;
        }
        void SetRide(Ride value)
        {
            if(IsSpawned)ride.Value=value;
            else RideChanged(default,value);
        }
        void RideChanged(Ride old,Ride now)=>ApplyRide(now,false);
        void ApplyRide(Ride now,bool immediate)
        {
            if(!game)return;
            var previousCar=Car;
            int exitSide=0;
            if(now.code==0)
            {
                WagonSeat=-1;
                if(!Car)return;
                exitSide=Math.Sign(Car.transform.InverseTransformPoint(now.exit).x);
                float outYaw=Heading+90*exitSide;
                Car=null; Side=0;
                Place(now.exit,outYaw,4);
            }
            else
            {
                if(now.code>=SpurWagon.FirstSeat){
                    int seat=now.code-SpurWagon.FirstSeat;
                    if(!game.wagon||seat>=5)return;
                    WagonSeat=seat;
                    Car=game.wagon.car;
                    Side=SpurWagon.Door(seat);
                }else{
                    int index=Mathf.Abs(now.code)-1;
                    if(index>=game.access.Length)return;
                    WagonSeat=-1;
                    Car=game.access[index];Side=Math.Sign(now.code);
                }
                motor.enabled=false;transform.position=SeatPosition;
                motion=Vector2.zero;up=WaterDepth=grace=buffered=0;
                grounded=true;SetAim(Heading,AboardWagon?(WagonSeat==0?0:3)+Mathf.DeltaAngle(0,Car.transform.eulerAngles.x):9);
            }
            if(!immediate)
            {
                if(game.hardware)game.hardware.Ride(Car?Car:previousCar,Car?Side:exitSide,now.code!=0,Local);
                else if(Local)foley.Cue("interact");
            }
            if(Local){game.Transition();game.Follow(this);}
        }
    }
}
