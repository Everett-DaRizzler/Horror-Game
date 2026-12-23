using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    // Each peer sees impressions from the same locally animated soles that
    // produce the sound and splash. No extra messages or game-state changes.
    [DisallowMultipleComponent, RequireComponent(typeof(Camera)), DefaultExecutionOrder(989)]
    public sealed class WetTracks : MonoBehaviour
    {
        // Room for all five walkers to cross a doorway together.
        const int Capacity = 48;
        const float Reach = 13f;

        struct Print
        {
            public Vector3 point, up, forward;
            public float time, water, side;
        }

        [Serializable]
        sealed class TreadPass : CustomPass
        {
            [NonSerialized] public WetTracks owner;
            protected override bool executeInSceneView => false;

            protected override void Execute(CustomPassContext context)
            {
                if (owner && owner.isActiveAndEnabled && owner.finish && owner.Active != 0 &&
                    owner.view == context.hdCamera.camera)
                    owner.Draw(context);
            }
        }

        static readonly int Origin = Shader.PropertyToID("_ARTreadOrigin");
        static readonly int PlaneUp = Shader.PropertyToID("_ARTreadPlane");
        static readonly int Toe = Shader.PropertyToID("_ARTreadToe");

        readonly Print[] prints = new Print[Capacity];
        readonly Vector4[] origins = new Vector4[Capacity];
        readonly Vector4[] planes = new Vector4[Capacity];
        readonly Vector4[] toes = new Vector4[Capacity];
        readonly RaycastHit[] hits = new RaycastHit[12];
        readonly Plane[] frustum = new Plane[6];

        AlderGame game;
        Camera view;
        Material finish;
        MaterialPropertyBlock data;
        CustomPassVolume volume;
        ReachPlayer local;
        int round, head;

        public int Deposits { get; private set; }
        public int RemoteDeposits { get; private set; }
        public int Active { get; private set; }
        public int Visible { get; private set; }
        public int Draws { get; private set; }
        public float LastWater { get; private set; }
        public Vector3 LastCentre { get; private set; }

        void OnEnable()
        {
            view = GetComponent<Camera>();
            game = GetComponent<AlderGame>();
            if (!game || !view) return;
            var shader = Resources.Load<Shader>("Downpour/Tread");
            if (!shader || !shader.isSupported) return;
            finish = new Material(shader) { name = "Alder / drying boot tread", hideFlags = HideFlags.HideAndDontSave };
            data = new MaterialPropertyBlock();
            var pass = new GameObject("Alder / rain carried indoors") { hideFlags = HideFlags.HideAndDontSave };
            volume = pass.AddComponent<CustomPassVolume>();
            volume.targetCamera = view;
            volume.injectionPoint = CustomPassInjectionPoint.AfterOpaqueColor;
            volume.customPasses.Add(new TreadPass {
                name = "Wet soles", owner = this,
                targetColorBuffer = CustomPass.TargetBuffer.Camera,
                targetDepthBuffer = CustomPass.TargetBuffer.None
            });
        }

        void Clear()
        {
            Array.Clear(prints, 0, prints.Length);
            head = Active = Visible = Deposits = RemoteDeposits = Draws = 0;
            LastWater = 0;
            LastCentre = default;
        }

        void OnDisable()
        {
            Clear();
            local = null;
            if (volume) { volume.enabled = false; CoreUtils.Destroy(volume.gameObject); }
            CoreUtils.Destroy(finish);
            volume = null;
            finish = null;
            data = null;
        }

        void LateUpdate()
        {
            if (!finish || !game) return;
            var next = game.Local;
            int current = game.inquiry ? game.inquiry.Round : 0;
            if (current != round || !ReferenceEquals(next, local))
            {
                Clear();
                round = current;
                local = next;
            }
            if (!local || game.Surveying || !view.enabled)
            {
                if (Active != 0) Clear();
                return;
            }
            Strike(local);
            var session = game.Session;
            if (session && session.IsListening && session.SpawnManager != null)
                foreach (var obj in session.SpawnManager.SpawnedObjectsList)
                    if (obj && obj.TryGetComponent<ReachPlayer>(out var player) && player != local) Strike(player);

            if (Active == 0) return;
            float now = Time.time;
            Active = 0;
            for (int i = 0; i < Capacity; i++)
            {
                ref var mark = ref prints[i];
                if (mark.water <= 0) continue;
                if (now - mark.time >= Lifetime(mark.water)) mark.water = 0;
                else Active++;
            }
            if (Active == 0) Visible = 0;
        }

        static float Lifetime(float water) => 17f + 31f * water;

        void Strike(ReachPlayer player)
        {
            if (!player || !player.isActiveAndEnabled || !player.body || !player.foley ||
                !player.Grounded || player.Seated || player.Incapacitated || player.WaterDepth > .04f)
                return;
            var pose = player.body;
            if ((!pose.leftStep && !pose.rightStep) || !player.foley.CoveredStep || player.foley.SoleWater <= 0)
                return;
            string foot = pose.leftStep ? "LFoot" : "RFoot";
            foreach (var ankle in pose.joints)
            {
                if (!ankle || ankle.name != foot) continue;
                Stamp(player, ankle, pose.leftStep ? -1f : 1f);
                return;
            }
        }

        // At full stride the ankle can reach through a thin door. Reject a
        // stamp if either end of the boot would be on the other side.
        bool Blocked(Vector3 root, Vector3 end, int mask)
        {
            Vector3 ray = end - root;
            float length = ray.magnitude;
            if (length < .01f) return false;
            int n = Physics.RaycastNonAlloc(root, ray / length, hits, length, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (!(hits[i].collider is CharacterController) && hits[i].normal.y < .58f) return true;
            return false;
        }

        void Stamp(ReachPlayer player, Transform ankle, float side)
        {
            // The builder defines the heel and toe at -86 and +222 mm relative
            // to the ankle. Probe the centre of the sole, not the player root.
            Vector3 centre = ankle.position + ankle.forward * .068f;
            int mask = player.body.groundLayers;
            int count = Physics.RaycastNonAlloc(centre + Vector3.up * .18f, Vector3.down, hits, .49f,
                mask, QueryTriggerInteraction.Ignore);
            var floor = default(RaycastHit);
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.distance >= nearest || hit.normal.y < .81f || hit.rigidbody ||
                    hit.collider is CharacterController || hit.transform.IsChildOf(player.transform)) continue;
                nearest = hit.distance;
                floor = hit;
            }
            if (nearest < .18f || nearest > .435f) return;
            Vector3 along = Vector3.ProjectOnPlane(ankle.forward, floor.normal).normalized;
            if (along.sqrMagnitude < .9f) return;
            Vector3 start = player.transform.position + Vector3.up * .125f;
            var top = floor.point + Vector3.up * .125f;
            if (Blocked(start, top - along * .145f, mask) || Blocked(start, top + along * .145f, mask)) return;

            float water = Mathf.Clamp01(player.foley.SoleWater);
            prints[head] = new Print { point = floor.point, up = floor.normal, forward = along,
                time = Time.time, water = water, side = side };
            head = (head + 1) % Capacity;
            Active++;
            Deposits++;
            if (player != local) RemoteDeposits++;
            LastWater = water;
            LastCentre = floor.point;
        }

        void Draw(CustomPassContext context)
        {
            GeometryUtility.CalculateFrustumPlanes(view, frustum);
            var eye = view.transform.position;
            float now = Time.time;
            int count = 0;
            for (int i = 0; i < Capacity; i++)
            {
                ref var mark = ref prints[i];
                if (mark.water <= 0) continue;
                float distance = (eye - mark.point).sqrMagnitude;
                if (distance > Reach * Reach || !GeometryUtility.TestPlanesAABB(frustum,
                    new Bounds(mark.point, Vector3.one * .44f))) continue;
                float age = now - mark.time;
                float life = Mathf.InverseLerp(0, Lifetime(mark.water), age);
                float fade = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.15f, 1, life));
                fade *= 1 - Mathf.InverseLerp(64, Reach * Reach, distance);
                fade *= Mathf.SmoothStep(0, 1, age / .1f);
                Vector3 p = mark.point, u = mark.up, f = mark.forward;
                origins[count] = new Vector4(p.x, p.y, p.z, fade);
                planes[count] = new Vector4(u.x, u.y, u.z, mark.side);
                toes[count] = new Vector4(f.x, f.y, f.z, mark.water);
                count++;
            }
            Visible = count;
            if (count == 0) return;
            data.SetVectorArray(Origin, origins);
            data.SetVectorArray(PlaneUp, planes);
            data.SetVectorArray(Toe, toes);
            context.cmd.DrawProcedural(Matrix4x4.identity, finish, 0, MeshTopology.Triangles, count * 6, 1, data);
            Draws++;
        }
    }
}
