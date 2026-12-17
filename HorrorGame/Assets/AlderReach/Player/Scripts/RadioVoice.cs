using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.Netcode;
using UnityEngine;

namespace Alder
{
    /// <summary>
    /// One opt-in microphone per owner. A frame is either room voice or radio.
    /// Spawning, receiving and the synthetic test seam never open the microphone.
    /// </summary>
    [DisallowMultipleComponent, RequireComponent(typeof(AudioSource))]
    public sealed class RadioVoice : NetworkBehaviour
    {
        public const int Rate = 16000, Frame = 320; // 20 ms
        public const float Conversational = 3f, Earshot = 18f;
        [Range(0, 1)] public float receiveLevel = .86f;
        [Range(.5f, 4)] public float inputGain = 1.65f;
        public bool Capturing => microphone != null;
        public string Status { get; private set; } = "Mic off";
        public int SentPackets { get; private set; }
        public int ReceivedPackets { get; private set; }
        public int PlayedSamples => playout.Played;
        public int MissingPackets => playout.Missing;
        public int RoomPackets { get; private set; }
        public int RadioPackets => ReceivedPackets - RoomPackets;
        public float VoiceLevel { get; private set; }
        // The score on this computer responds to every audible voice.
        public float PartnerLevel { get; private set; }
        float mixGain = 1;
        readonly List<ulong> audience = new List<ulong>(AlderGame.PlayerLimit - 1);

        readonly HandsetBuffer playout = new HandsetBuffer();
        readonly byte[] encoded = new byte[HandsetCodec.Bytes];
        readonly float[] frame = new float[Frame];
        AudioSource speaker;
        ReachPlayer walker;
        AudioClip carrier, microphone;
        string device;
        float[] captured;
        int readPosition, inputFrameSize, talkFrame = -1, codecIndex = 15;
        ushort serial;
        double lastReceived, captureStart, gateUntil;
        bool failed, requesting, paused, radioHeld;

        bool InSession => IsSpawned && IsClient && NetworkManager && NetworkManager.IsConnectedClient &&
            !NetworkManager.ShutdownInProgress && walker && walker.ReadyForVoice;

        // A replica has one speaker and one decoding queue, always mixed against
        // this computer's walker. Never pick another remote walker as the listener.
        bool Teammate(ReachPlayer p) => p && p != walker && p.IsSpawned &&
            p.NetworkManager == NetworkManager && p.OwnerClientId != OwnerClientId && p.ReadyForVoice;

        ReachPlayer Listener()
        {
            if (IsOwner || !InSession) return null;
            foreach (var p in ReachPlayer.Walkers)
                if (Teammate(p) && p.IsOwner && p.Local && p.voice) return p;
            return null;
        }

        // Rebuild the recipient list for each frame. A new arrival, departure,
        // death, or split into several distant groups requires no channel reset.
        bool Audience(bool viaRadio, out bool hasTeammate)
        {
            audience.Clear();
            hasTeammate = false;
            if (!IsOwner || !InSession) return false;
            foreach (var p in ReachPlayer.Walkers)
            {
                if (!Teammate(p)) continue;
                hasTeammate = true;
                if (viaRadio || InRange(p)) audience.Add(p.OwnerClientId);
            }
            return audience.Count > 0;
        }

        // Normalised inverse distance with unity gain beside a partner and a
        // finite, continuous fade to silence. Evaluate on both sending and hearing.
        public static float ProximityGain(float metres)
        {
            if (metres <= Conversational) return 1;
            if (!(metres < Earshot)) return 0;
            return Conversational * (Earshot - metres) / (metres * (Earshot - Conversational));
        }

        bool InRange(ReachPlayer other) =>
            (other.transform.position - walker.transform.position).sqrMagnitude < Earshot * Earshot;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            walker = GetComponent<ReachPlayer>();
            speaker = GetComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0;
            speaker.dopplerLevel = 0;
            speaker.bypassReverbZones = true;
            speaker.priority = 20;
            speaker.volume = receiveLevel;
            speaker.loop = true;
            SentPackets = ReceivedPackets = RoomPackets = 0;
            serial = 0;
            VoiceLevel = PartnerLevel = 0;
            mixGain = 1;
            lastReceived = double.NegativeInfinity;
            playout.Reset(Math.Max(1, AudioSettings.outputSampleRate));
        }

        /// <summary>The caller renews consent every Update. Holding the radio overrides distance.</summary>
        public void SetTalk(bool optedIn, bool held)
        {
            if (!optedIn || !isActiveAndEnabled || !IsOwner || paused || !Application.isFocused)
            {
                StopTalking();
                return;
            }
            if (!Audience(held, out bool hasTeammate))
            {
                StopTalking();
                Status = hasTeammate ? "Out of earshot  ·  Hold right mouse for radio" : "Waiting for teammates";
                return;
            }
            talkFrame = Time.frameCount;
            if (failed || requesting) return;
            if (!microphone)
            {
                if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                {
                    StartCoroutine(RequestAccess());
                    return;
                }
                if (!OpenDevice()) return;
            }
            if (radioHeld != held)
            {
                // Discard the part of a frame captured on the previous channel.
                // A queued room conversation must never go out on the radio.
                radioHeld = held;
                readPosition = Math.Max(0, Microphone.GetPosition(device));
                gateUntil = 0;
            }
            Status = held ? "06   /   Transmitting" : "Open mic  ·  Nearby";
            PumpDevice();
        }

        IEnumerator RequestAccess()
        {
            requesting = true;
            Status = "Microphone permission";
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
            requesting = false;
            // Only the next SetTalk can open input after rechecking consent and range.
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                Fail("Microphone permission denied");
        }

        bool OpenDevice()
        {
            var devices = Microphone.devices;
            if (devices == null || devices.Length == 0) return Fail("No microphone found");
            device = devices[0];
            if (Microphone.IsRecording(device)) return Fail("Microphone busy");
            Microphone.GetDeviceCaps(device, out int min, out int max);
            int hz = max > 0 && max >= min ? Mathf.Clamp(Rate, min, max) : Rate;
            microphone = Microphone.Start(device, true, 1, hz);
            if (!microphone || microphone.samples < 1 || microphone.channels < 1)
                return Fail("Could not start microphone");
            inputFrameSize = Math.Max(1, Mathf.RoundToInt(microphone.frequency / 50f));
            int size = inputFrameSize * microphone.channels;
            if (captured == null || captured.Length != size) captured = new float[size];
            readPosition = 0;
            codecIndex = 15;
            captureStart = Time.realtimeSinceStartupAsDouble;
            return true;
        }

        void PumpDevice()
        {
            int position = Microphone.GetPosition(device);
            if (position < 0 || (position == 0 && readPosition == 0 &&
                Time.realtimeSinceStartupAsDouble - captureStart > 1.25 && !Microphone.IsRecording(device)))
            {
                Fail("Microphone unavailable");
                return;
            }
            int length = microphone.samples;
            int available = (position - readPosition + length) % length;
            if (available > inputFrameSize * 7)
            {
                // Do not transmit stale speech when the renderer stalls.
                available = inputFrameSize * 4;
                readPosition = (position - available + length) % length;
            }
            while (available >= inputFrameSize)
            {
                if (!microphone.GetData(captured, readPosition))
                {
                    Fail("Microphone read failed");
                    return;
                }
                int channels = microphone.channels;
                // Downmix then integrate one sample interval, including fractional rates.
                for (int i = 0; i < Frame; ++i)
                {
                    float a = i * inputFrameSize / (float)Frame;
                    float b = (i + 1) * inputFrameSize / (float)Frame;
                    float sum = 0;
                    for (int j = (int)a; j < b && j < inputFrameSize; j++)
                    {
                        float weight = Math.Min(j + 1f, b) - Math.Max(j, a);
                        for (int ch = 0; ch < channels; ch++) sum += captured[j * channels + ch] * weight;
                    }
                    frame[i] = Mathf.Clamp(inputGain * sum / (channels * (b - a)), -1f, 1f);
                }
                // Keep quiet rooms off the wire. A short hangover preserves
                // soft endings and breaths. Explicit PTT always passes through.
                double now = Time.realtimeSinceStartupAsDouble;
                float energy = 0;
                for (int i = 0; i < Frame; i++) energy += frame[i] * frame[i];
                if (energy > Frame * .0015f * .0015f) gateUntil = now + .24;
                if (radioHeld || now < gateUntil) SendSamples(frame, radioHeld);
                readPosition = (readPosition + inputFrameSize) % length;
                available -= inputFrameSize;
            }
        }

        bool Fail(string message)
        {
            StopTalking();
            failed = true;
            Status = message;
            return false;
        }

        public void StopTalking()
        {
            talkFrame = -1;
            radioHeld = false;
            gateUntil = 0;
            failed = false;
            if (microphone)
            {
                Microphone.End(device);
                Destroy(microphone);
                microphone = null;
                if (captured != null) Array.Clear(captured, 0, captured.Length);
                Array.Clear(frame, 0, frame.Length);
                Array.Clear(encoded, 0, encoded.Length);
            }
            device = null;
            Status = "Mic off";
        }

        // Explicit test seam for a synthetic signal. It never starts or queries the mic.
        // Calling it still requires ownership, an active partner and a full mono frame.
        public bool SendSamples(float[] samples, bool viaRadio = true)
        {
            if (samples == null || samples.Length != Frame || !isActiveAndEnabled || !IsOwner ||
                !Audience(viaRadio, out _)) return false;
            HandsetCodec.Encode(samples, encoded, ref codecIndex);
            // Never broadcast nearby speech to the whole session. Netcode
            // forwards a guest's group through the host, retaining sender ID.
            var target = audience.Count == 1
                ? RpcTarget.Single(audience[0], RpcTargetUse.Temp)
                : RpcTarget.Group(audience, RpcTargetUse.Temp);
            VoiceRpc(serial, viaRadio, encoded, target);
            serial = unchecked((ushort)(serial + 1));
            SentPackets++;
            return true;
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Owner, Delivery = RpcDelivery.Unreliable)]
        void VoiceRpc(ushort number, bool viaRadio, byte[] data, RpcParams rpc = default)
        {
            if (IsOwner || !isActiveAndEnabled || rpc.Receive.SenderClientId != OwnerClientId ||
                data == null || data.Length != HandsetCodec.Bytes || data[2] > 88) return;
            var listener = Listener();
            if (!listener || (!viaRadio && !InRange(listener))) return;
            double now = Time.realtimeSinceStartupAsDouble;
            if (!playout.Enqueue(number, data, now - lastReceived > .35, viaRadio)) return;
            lastReceived = now;
            ReceivedPackets++;
            if (!viaRadio) RoomPackets++;
            if (!speaker.isPlaying)
            {
                // The filter below synthesizes the actual audio at the device sample rate.
                // No clip ever contains received speech.
                if (!carrier) carrier = AudioClip.Create("Voice carrier", 2048, 2, AudioSettings.outputSampleRate, false);
                speaker.clip = carrier;
                speaker.volume = receiveLevel * listener.voice.mixGain;
                MixRoom(listener);
                speaker.Play();
            }
        }

        // Audio-thread callback. Only managed, bounded work, no Unity API calls.
        void OnAudioFilterRead(float[] data, int channels) => playout.Render(data, channels);

        void MixRoom(ReachPlayer listener)
        {
            Vector3 delta = walker.transform.position - listener.transform.position;
            float distance = delta.magnitude;
            float gain = ProximityGain(distance);
            float pan = Vector3.Dot(Quaternion.Euler(0, listener.Yaw, 0) * Vector3.right, delta)
                / Mathf.Max(.65f, distance);
            if (gain > 0 && distance > .85f && (!walker.Seated || walker.Car != listener.Car))
            {
                Vector3 ear = listener.transform.position + Vector3.up * (listener.Seated ? 1.13f : 1.61f);
                Vector3 mouth = walker.transform.position + Vector3.up * (walker.Seated ? 1.1f : 1.55f);
                if (Physics.Linecast(ear, mouth, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && !hit.transform.IsChildOf(walker.transform) && !hit.transform.IsChildOf(listener.transform))
                    gain *= .34f;
            }
            playout.SetRoom(gain, pan * .76f);
        }

        // Leave a single voice at its original level. When several people
        // talk at once, reserve mix headroom without penalising quiet partners.
        void UpdateMix()
        {
            float power = 0, speaking = 0;
            if (InSession)
            {
                foreach (var p in ReachPlayer.Walkers)
                {
                    if (!Teammate(p) || !p.voice) continue;
                    float level = p.voice.VoiceLevel * p.voice.receiveLevel;
                    power += level * level;
                    speaking += Mathf.Clamp01(level * 4f);
                }
            }
            float target = 1f / Mathf.Sqrt(Mathf.Max(1f, speaking));
            mixGain = Mathf.MoveTowards(mixGain, target, (target < mixGain ? 15 : 3) * Time.unscaledDeltaTime);
            PartnerLevel = Mathf.Clamp01(Mathf.Sqrt(power) * mixGain);
        }

        void LateUpdate()
        {
            if (microphone && (talkFrame != Time.frameCount || !Audience(radioHeld, out _) ||
                paused || !Application.isFocused))
                StopTalking();
            if (IsOwner) UpdateMix();
            if (speaker && speaker.isPlaying)
            {
                var listener = Listener();
                if (!listener || Time.realtimeSinceStartupAsDouble - lastReceived > .65)
                {
                    speaker.Stop();
                    playout.Flush();
                    VoiceLevel = 0;
                    return;
                }
                speaker.volume = receiveLevel * listener.voice.mixGain;
                MixRoom(listener);
                VoiceLevel = Mathf.Max(playout.Level, VoiceLevel - Time.unscaledDeltaTime * 6f);
            }
            else VoiceLevel = 0;
        }

        void OnApplicationFocus(bool focused) { if (!focused) StopTalking(); }
        void OnApplicationPause(bool state) { paused = state; if (state) StopTalking(); }
        void OnDisable()
        {
            StopTalking();
            if (speaker) speaker.Stop();
            playout.Flush();
            VoiceLevel = PartnerLevel = 0;
            if (!gameObject.activeInHierarchy) requesting = false;
        }

        public override void OnLostOwnership() { StopTalking(); base.OnLostOwnership(); }
        public override void OnNetworkDespawn()
        {
            StopTalking();
            if (speaker) speaker.Stop();
            playout.Reset(Math.Max(1, AudioSettings.outputSampleRate));
            VoiceLevel = PartnerLevel = 0;
            audience.Clear();
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            StopTalking();
            if (carrier) Destroy(carrier);
            base.OnDestroy();
        }
    }

    public sealed partial class ReachPlayer
    {
        // Ignore the prefab's initial position until a remote pose has actually arrived.
        internal bool ReadyForVoice => ready && (Local || received) && isActiveAndEnabled && !Incapacitated;
    }

    // Independently decodable IMA ADPCM frames. An erased packet never poisons
    // the predictor of the following packet. Three header bytes + 319 nibbles.
    internal static class HandsetCodec
    {
        public const int Bytes = 3 + RadioVoice.Frame / 2;
        static readonly int[] Steps =
        {
            7,8,9,10,11,12,13,14,16,17,19,21,23,25,28,31,34,37,41,45,50,55,60,66,73,
            80,88,97,107,118,130,143,157,173,190,209,230,253,279,307,337,371,408,449,
            494,544,598,658,724,796,876,963,1060,1166,1282,1411,1552,1707,1878,2066,
            2272,2499,2749,3024,3327,3660,4026,4428,4871,5358,5894,6484,7132,7845,
            8630,9493,10442,11487,12635,13899,15289,16818,18500,20350,22385,24623,
            27086,29794,32767
        };
        static readonly int[] IndexDelta = { -1,-1,-1,-1,2,4,6,8 };
        static int Pcm(float sample) => (int)(Math.Max(-1f, Math.Min(1f, sample)) * 32767f);
        static void Advance(int code, ref int predictor, ref int index)
        {
            int step = Steps[index], difference = step >> 3;
            if ((code & 1) != 0) difference += step >> 2;
            if ((code & 2) != 0) difference += step >> 1;
            if ((code & 4) != 0) difference += step;
            predictor += (code & 8) != 0 ? -difference : difference;
            predictor = Math.Max(-32768, Math.Min(32767, predictor));
            index = Math.Max(0, Math.Min(88, index + IndexDelta[code & 7]));
        }

        public static void Encode(float[] samples, byte[] data, ref int index)
        {
            int predictor = Pcm(samples[0]);
            data[0] = unchecked((byte)predictor);
            data[1] = unchecked((byte)(predictor >> 8));
            data[2] = (byte)index;
            for (int i = 1; i < RadioVoice.Frame; ++i)
            {
                int delta = Pcm(samples[i]) - predictor;
                int code = delta < 0 ? 8 : 0;
                int rest = Math.Abs(delta), step = Steps[index];
                if (rest >= step) { code |= 4; rest -= step; }
                if (rest >= (step >> 1)) { code |= 2; rest -= step >> 1; }
                if (rest >= (step >> 2)) code |= 1;
                int offset = 3 + (i - 1) / 2;
                if ((i & 1) == 1) data[offset] = (byte)code;
                else data[offset] |= (byte)(code << 4);
                Advance(code, ref predictor, ref index);
            }
        }

        public static void Decode(byte[] data, float[] destination)
        {
            int predictor = unchecked((short)(data[0] | (data[1] << 8))), index = data[2];
            destination[0] = predictor * (1f / 32768f);
            for (int i = 1; i < RadioVoice.Frame; ++i)
            {
                int packed = data[3 + (i - 1) / 2];
                int code = (i & 1) == 1 ? packed & 15 : packed >> 4;
                Advance(code, ref predictor, ref index);
                destination[i] = predictor * (1f / 32768f);
            }
        }
    }

    /// <summary>Bounded 20 ms packet slots. Rearranges early arrivals and fades over gaps.</summary>
    internal sealed class HandsetBuffer
    {
        const int Size = RadioVoice.Frame, Slots = 16;
        readonly object gate = new object();
        readonly int[] tags = new int[Slots];
        readonly bool[] radio = new bool[Slots];
        readonly float[][] slots = new float[Slots][];
        readonly float[] decoded = new float[Size], current = new float[Size];
        int cursor, preroll, queued, played, missing;
        ushort expected;
        float phase, step, previous, sample, dcIn, dcOut, low, low2, tail;
        bool open, good, handset;
        float roomGain, roomPan, level;
        public int Played => Volatile.Read(ref played);
        public int Missing => Volatile.Read(ref missing);
        public float Level => Volatile.Read(ref level);

        public HandsetBuffer()
        {
            for (int i = 0; i < Slots; i++) slots[i] = new float[Size];
            Reset(48000);
        }

        public void Reset(int frequency)
        {
            lock (gate)
            {
                step = RadioVoice.Rate / (float)Math.Max(8000, frequency);
                played = missing = 0;
                Flush();
            }
        }

        public void SetRoom(float gain, float pan)
        {
            lock (gate) { roomGain = gain; roomPan = pan; }
        }

        public void Flush()
        {
            lock (gate)
            {
                Clear();
                Array.Clear(decoded, 0, Size);
                Array.Clear(current, 0, Size);
                for (int i = 0; i < Slots; i++) Array.Clear(slots[i], 0, Size);
            }
        }

        void Clear()
        {
            for (int i = 0; i < Slots; i++) tags[i] = -1;
            previous = sample = phase = dcIn = dcOut = low = low2 = tail = level = 0;
            open = good = false;
            cursor = Size;
            queued = preroll = 0;
        }

        public bool Enqueue(ushort number, byte[] data, bool newBurst, bool viaRadio)
        {
            HandsetCodec.Decode(data, decoded);
            lock (gate)
            {
                int distance = unchecked((short)(number - expected));
                if (newBurst || !open || distance >= Slots - 3)
                {
                    Clear();
                    expected = number;
                    preroll = Size * 3;
                    open = true;
                }
                else if (distance < 0)
                {
                    if (preroll == 0 || distance < -2) return false;
                    expected = number;
                }
                int index = number & (Slots - 1);
                if (tags[index] == number) return false;
                if (tags[index] == -1) queued++;
                tags[index] = number;
                radio[index] = viaRadio;
                Array.Copy(decoded, slots[index], Size);
                return true;
            }
        }

        float Next()
        {
            if (!open) return 0;
            if (preroll > 0) { preroll--; return 0; }
            if (cursor == Size)
            {
                int index = expected & (Slots - 1);
                good = tags[index] == expected;
                if (good)
                {
                    // Mode belongs to the packet. Late arrivals and a trigger
                    // change cannot turn the queued end of a whisper into radio.
                    if (handset != radio[index])
                    {
                        handset = radio[index];
                        previous = dcIn = dcOut = low = low2 = tail = 0;
                    }
                    Array.Copy(slots[index], current, Size);
                    tags[index] = -1;
                    queued--;
                }
                else if (queued > 0) missing++;
                else if (Math.Abs(tail) < .00001f) { open = false; return 0; }
                cursor = 0;
                expected = unchecked((ushort)(expected + 1));
            }
            float input;
            if (good)
            {
                input = current[cursor];
                played++;
            }
            else input = 0;
            cursor++;
            // Keep the direct voice full-band. The handset retains its narrower
            // telephone response. Both filters run on the 16 kHz speech clock.
            dcOut = (handset ? .895f : .978f) * (dcOut + input - dcIn);
            dcIn = input;
            float result = dcOut * 1.45f;
            if (handset)
            {
                low += .695f * (dcOut - low);
                low2 += .695f * (low - low2);
                result = low2 * 1.78f;
            }
            tail = result / (1f + Math.Abs(result));
            return tail;
        }

        public void Render(float[] output, int channels)
        {
            if (channels <= 0) return;
            lock (gate)
            {
                if (!open) { Array.Clear(output, 0, output.Length); level = 0; return; }
                float peak = 0;
                float left = roomGain * (float)Math.Sqrt(1f - roomPan);
                float right = roomGain * (float)Math.Sqrt(1f + roomPan);
                for (int i = 0; i < output.Length; i += channels)
                {
                    phase += step;
                    while (phase >= 1f)
                    {
                        previous = sample;
                        sample = Next();
                        phase -= 1f;
                    }
                    float value = previous + (sample - previous) * phase;
                    float mono = handset ? value : value * roomGain;
                    peak = Math.Max(peak, Math.Abs(mono));
                    if (channels == 2 && !handset)
                    {
                        output[i] = value * left;
                        output[i + 1] = value * right;
                    }
                    else for (int ch = 0; ch < channels; ch++) output[i + ch] = mono;
                }
                level = Math.Min(1f, Math.Max(0f, peak - .004f) * 5f);
            }
        }
    }
}

