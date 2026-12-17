using System;
using UnityEngine;
using Unity.Netcode;

namespace Alder
{
    public enum Bearing : byte { Away, Still, Cross, Shadow, Rush, Search, Reach, Withdraw, Fold }
    public enum Echo : byte { Quiet, Bracken, Glass, Bough, Reeds, Exhale, Rush, Clutch, Crossing, Lock }

    // A single authoritative sighting at a time. A peer joining mid-encounter
    // receives the live pose, never a second local roll of the encounter.
    public struct EncounterFrame : INetworkSerializable,IEquatable<EncounterFrame>
    {
        public Bearing move;
        public int serial;
        public byte variant;
        public Vector3 feet;
        public float heading,lean,attention,pace,distance,bend,began;
        public Echo sound;
        public Vector3 soundAt;
        public float sounded;
        public bool Visible=>move!=Bearing.Away;
        public bool Equals(EncounterFrame b)=>move==b.move&&serial==b.serial&&variant==b.variant&&
            feet.Equals(b.feet)&&heading==b.heading&&lean==b.lean&&attention==b.attention&&
            pace==b.pace&&distance==b.distance&&bend==b.bend&&began==b.began&&
            sound==b.sound&&soundAt.Equals(b.soundAt)&&sounded==b.sounded;
        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter{
            s.SerializeValue(ref move);s.SerializeValue(ref serial);s.SerializeValue(ref variant);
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
        public bool Sheltered=>Seated||WaterDepth>.47f||(Local?game.PausedForReading:!received||state.Value.reading);
    }
}