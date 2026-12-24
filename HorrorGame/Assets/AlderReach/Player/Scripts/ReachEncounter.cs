using System;
using UnityEngine;
using Unity.Netcode;

namespace Alder
{
    public enum Bearing : byte { Away, Still, Cross, Shadow, Rush, Search, Reach, Withdraw, Fold }
    public enum Echo : byte { Quiet, Bracken, Glass, Bough, Reeds, Exhale, Rush, Clutch, Crossing, Lock, DoorShock, Death, Window }

    // A single authoritative sighting at a time. A peer joining mid-encounter
    // receives the live pose, never a second local roll of the encounter.
    public struct EncounterFrame : INetworkSerializable,IEquatable<EncounterFrame>
    {
        public Bearing move;
        public int serial;
        public byte variant,stage,pressure;
        public bool frozen,confined;
        public uint broken;
        // Zero means no target. Host and solo use one, and each guest has
        // its own network owner id plus one. Keep the identity across clients.
        public ulong target,panes;
        public bool Targets(ReachPlayer player)=>target!=0&&player&&target==(player.IsSpawned?player.OwnerClientId+1:1UL);
        public float breach;
        public Vector3 seatEye;
        public Vector3 feet;
        public float heading,lean,attention,pace,distance,bend,began;
        public Echo sound;
        public Vector3 soundAt;
        public float sounded;
        public bool Visible=>move!=Bearing.Away;
        public bool Equals(EncounterFrame b)=>move==b.move&&serial==b.serial&&variant==b.variant&&stage==b.stage&&pressure==b.pressure&&frozen==b.frozen&&confined==b.confined&&
            target==b.target&&panes==b.panes&&broken==b.broken&&breach==b.breach&&seatEye.Equals(b.seatEye)&&feet.Equals(b.feet)&&heading==b.heading&&lean==b.lean&&attention==b.attention&&
            pace==b.pace&&distance==b.distance&&bend==b.bend&&began==b.began&&
            sound==b.sound&&soundAt.Equals(b.soundAt)&&sounded==b.sounded;
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref move);s.SerializeValue(ref serial);s.SerializeValue(ref variant);s.SerializeValue(ref stage);s.SerializeValue(ref pressure);
            s.SerializeValue(ref frozen);s.SerializeValue(ref confined);
            s.SerializeValue(ref target);s.SerializeValue(ref panes);
            s.SerializeValue(ref broken);s.SerializeValue(ref breach);s.SerializeValue(ref seatEye);
            s.SerializeValue(ref feet);s.SerializeValue(ref heading);s.SerializeValue(ref lean);
            s.SerializeValue(ref attention);s.SerializeValue(ref pace);s.SerializeValue(ref distance);
            s.SerializeValue(ref bend);s.SerializeValue(ref began);
            s.SerializeValue(ref sound);s.SerializeValue(ref soundAt);s.SerializeValue(ref sounded);
        }
    }

    public sealed partial class ReachPlayer
    {
        readonly NetworkVariable<EncounterFrame> presence=new NetworkVariable<EncounterFrame>();
        public EncounterFrame Presence=>presence.Value;
        internal void Share(EncounterFrame frame){
            if(IsSpawned&&IsServer&&IsOwner)presence.Value=frame;
        }
        internal bool InWorld(AlderGame value)=>game==value&&ready&&isActiveAndEnabled;
        public bool InHouse=>game&&game.presence&&game.presence.HouseAt(transform.position)!=null;
        internal bool Protected=>MovingWagon||Incapacitated||Recovering||WaterDepth>.47f||(Local?game.PausedForReading:!received||state.Value.reading);
        public bool Sheltered=>Protected||Seated;
    }
}
