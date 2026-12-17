using UnityEngine;

namespace Alder
{
    [DefaultExecutionOrder(600)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class AlderRain : MonoBehaviour
    {
        public Material rainMaterial;
        public DownpourField downpour;
        [SerializeField, Range(0f, 1f)]
        float strength = 1f;
        [SerializeField, Range(0f, 8f)]
        float windSpeed = 1.72f;
        [SerializeField, Range(1000f, 24000f)]
        float dropsPerSecond = 16800f;
        [SerializeField]
        LayerMask collisionLayers = Physics.DefaultRaycastLayers;
        ParticleSystem rain;
        ParticleSystem splashes;
        Transform emitter;
        float currentStrength;
        float gustTime;
        public void SetRain(float strength)
        {
            this.strength = Mathf.Clamp01(strength);
            if (downpour && downpour.Ready)
            {
                currentStrength = this.strength;
                downpour.ResetAfterTravel();
                return;
            }
            if (!rain)
                return;
            // Teleports change altitude and weather. Restart the column above the new roof.
            currentStrength = this.strength;
            LateUpdate();
            rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (currentStrength > .01f)
                rain.Simulate(1.23f, false, true, true);
            rain.Play(false);
        }

        void OnEnable()
        {
            if (downpour && downpour.Ready)
            {
                currentStrength = strength;
                downpour.ResetAfterTravel();
                return;
            }
            if (!rainMaterial || !rainMaterial.shader || !rainMaterial.shader.isSupported || rainMaterial.shader.name == "Hidden/InternalErrorShader")
            {
                Debug.LogWarning("AlderRain requires a supported transparent HDRP material.", this);
                enabled = false;
                return;
            }

            rain = CreateSystem("Alder Rain", null, 32000, 1.95f, 13f, 17f, .015f, .026f);
            emitter = rain.transform;
            var main = rain.main;
            main.loop = true;
            main.duration = 2f;
            main.prewarm = false;
            var shape = rain.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(30f, 30f, .15f);
            shape.randomDirectionAmount = 0f;
            // Preserve the vertical fall line in perspective, including during camera pans.
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(.009f, .018f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(.138f, .346f);
            main.startSizeZ = .012f;
            main.startRotation = new ParticleSystem.MinMaxCurve(-.085f, -.055f);
            var renderer = rain.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.VerticalBillboard;
            renderer.velocityScale = 0f;
            renderer.lengthScale = 1.1f;
            var collision = rain.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.quality = ParticleSystemCollisionQuality.Medium;
            collision.collidesWith = collisionLayers;
            collision.enableDynamicColliders = false;
            collision.voxelSize = .5f;
            collision.lifetimeLoss = 1f;
            collision.bounce = 0f;
            collision.radiusScale = .5f;
            splashes = CreateSystem("Alder Rain Impacts", emitter, 1200, .145f, .55f, 1.65f, .009f, .018f);
            var splashMain = splashes.main;
            splashMain.gravityModifier = 1.15f;
            splashMain.startLifetime = new ParticleSystem.MinMaxCurve(.075f, .16f);
            var spray = splashes.shape;
            spray.enabled = true;
            spray.shapeType = ParticleSystemShapeType.Cone;
            spray.angle = 58f;
            spray.radius = .018f;
            var burst = splashes.emission;
            burst.enabled = true;
            burst.rateOverTime = 0f;
            burst.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)2, (short)4) });
            var splashRenderer = splashes.GetComponent<ParticleSystemRenderer>();
            splashRenderer.velocityScale = .012f;
            splashRenderer.lengthScale = 1.15f;
            var sub = rain.subEmitters;
            sub.enabled = true;
            sub.AddSubEmitter(splashes, ParticleSystemSubEmitterType.Collision, ParticleSystemSubEmitterProperties.InheritNothing, .148f);
            currentStrength = strength;
            LateUpdate();
            rain.Play(false);
        }

        ParticleSystem CreateSystem(string label, Transform parent, int capacity, float lifetime, float minSpeed, float maxSpeed, float minSize, float maxSize)
        {
            var go = new GameObject(label);
            go.layer = gameObject.layer;
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = capacity;
            main.startLifetime = lifetime;
            main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed, maxSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = rainMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.cameraVelocityScale = 0f;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.maxParticleSize = .019f;
            return ps;
        }

        void LateUpdate()
        {
            currentStrength = Mathf.MoveTowards(currentStrength, strength, Time.deltaTime * .55f);
            gustTime += Time.deltaTime;
            float gust = .85f + .18f * Mathf.Sin(gustTime * .73f) + .09f * Mathf.Sin(gustTime * 1.61f);
            Vector3 wind = new Vector3(1f, 0f, .38f) * (windSpeed * gust);
            if (downpour && downpour.Ready)
            {
                downpour.Step(currentStrength, wind, collisionLayers);
                return;
            }
            if (!rain) return;
            Vector3 fall = wind + Vector3.down * 15f;
            emitter.SetPositionAndRotation(transform.position + Vector3.up * 12f - wind * .8f, Quaternion.LookRotation(fall, Vector3.forward));
            splashes.transform.rotation = Quaternion.LookRotation(Vector3.up, Vector3.forward);
            var emission = rain.emission;
            emission.enabled = true;
            emission.rateOverTime = dropsPerSecond * currentStrength;
        }

        void OnDisable()
        {
            if (downpour) downpour.Clear();
            if (!rain)
                return;
            rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Destroy(rain.gameObject);
            rain = null;
            splashes = null;
        }
    }
}
