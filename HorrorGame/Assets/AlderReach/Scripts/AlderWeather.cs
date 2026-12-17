using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    [RequireComponent(typeof(Camera))]
    public sealed class AlderWeather : MonoBehaviour
    {
        public Light sun, torch;
        public GameObject sunDisc;
        public Volume sky;
        public VolumeProfile[] states;
        [Tooltip("When assigned, maintain the same storm on foot, in co-op, and at survey bookmarks.")]
        public VolumeProfile storm;
        public float Wetness => storm ? 1f : wet[current];
        public float stormLux = 34;
        public Material[] damp;
        public Vector2[] dry;
        public Color[] pavement;
        public int current;
        public static readonly float[] wet =
        {
            0,
            .81f,
            .91f,
            1,
            .56f,
            .072f,
            .95f,
            .93f,
            .79f,
            .96f
        };
        public static readonly float[] lux =
        {
            64900,
            1470,
            988,
            692,
            136,
            521,
            386,
            122,
            16,
            34
        };
        public void Apply(int i)
        {
            current = i;
            if (storm)
            {
                sky.sharedProfile = storm;
                sun.transform.rotation = Quaternion.Euler(43, 139, 0);
                sun.color = new Color(.60f, .72f, .84f);
                sun.intensity = stormLux;
                sunDisc.SetActive(false);
                torch.enabled = false;
            }
            else
            {
                sky.sharedProfile = states[i];
                sun.transform.rotation = Quaternion.Euler(i == 0 ? 20.1f : 36, i == 0 ? 172 : 138, 0);
                sun.color = i == 0 ? new Color(1, .815f, .588f) : i == 5 ? new Color(1, .72f, .56f) : new Color(.68f, .8f, 1);
                sun.intensity = lux[i];
                sunDisc.SetActive(i == 0);
                torch.enabled = i == 8 || i == 4;
                torch.intensity = i == 8 ? 1900 : 1950;
                torch.transform.localRotation = Quaternion.Euler(i == 8 ? -12 : 20, i == 8 ? 16 : 17, 0);
            }
            if (TryGetComponent<AlderRain>(out var rain))
                rain.SetRain(Wetness);
            if (Application.isPlaying && damp != null)
                for (int n = 0; n < damp.Length; n++)
                {
                    var m = damp[n];
                    if (!m)
                        continue;
                    var tone = pavement[n] * Mathf.Lerp(1, .713f, Wetness);
                    tone.a = 1;
                    m.SetColor("_BaseColor", tone);
                    m.SetFloat("_SmoothnessRemapMin", Mathf.Lerp(dry[n].x, Mathf.Max(.52f, dry[n].x), Wetness));
                    m.SetFloat("_SmoothnessRemapMax", Mathf.Lerp(dry[n].y, Mathf.Max(.997f, dry[n].y), Wetness));
                }

            (RenderPipelineManager.currentPipeline as HDRenderPipeline)?.RequestSkyEnvironmentUpdate();
        }

        void OnDisable()
        {
            if (!Application.isPlaying || damp == null)
                return;
            for (int n = 0; n < damp.Length; n++)
            {
                var m = damp[n];
                if (!m)
                    continue;
                m.SetColor("_BaseColor", pavement[n]);
                m.SetFloat("_SmoothnessRemapMin", dry[n].x);
                m.SetFloat("_SmoothnessRemapMax", dry[n].y);
            }
        }
    }
}
