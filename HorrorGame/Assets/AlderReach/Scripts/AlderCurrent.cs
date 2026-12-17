using UnityEngine;

namespace Alder
{
    // Only the two selected water submeshes receive overrides. In particular,
    // the rocks sharing the pumping station renderer retain their original UVs.
    [DisallowMultipleComponent]
    public sealed class AlderCurrent : MonoBehaviour
    {
        [System.Serializable]
        public struct Channel
        {
            public Renderer target;
            public int slot;
            public Vector2 mainScale, capillaryScale;
            public Vector2 mainSpeed, capillarySpeed;
        }

        public Channel[] channels;
        [Range(0f, 2f)]
        public float speed = 1f;
        static readonly int MainST = Shader.PropertyToID("_BaseColorMap_ST");
        static readonly int SmallST = Shader.PropertyToID("_DetailMap_ST");
        MaterialPropertyBlock[] blocks, baseline;
        float clock;
        void OnEnable()
        {
            if (channels == null || !Application.isPlaying)
                return;
            blocks = new MaterialPropertyBlock[channels.Length];
            baseline = new MaterialPropertyBlock[channels.Length];
            for (int i = 0; i < channels.Length; i++)
            {
                var c = channels[i];
                if (!c.target)
                    continue;
                baseline[i] = new MaterialPropertyBlock();
                blocks[i] = new MaterialPropertyBlock();
                c.target.GetPropertyBlock(baseline[i], c.slot);
                c.target.GetPropertyBlock(blocks[i], c.slot);
            }
        }

        static Vector4 Scroll(Vector2 scale, Vector2 velocity, float time) => new Vector4(scale.x, scale.y, Mathf.Repeat(time * velocity.x, 1), Mathf.Repeat(time * velocity.y, 1));
        void Update()
        {
            if (blocks == null)
                return;
            clock += Time.deltaTime * speed;
            for (int i = 0; i < blocks.Length; i++)
            {
                var c = channels[i];
                if (!c.target || blocks[i] == null)
                    continue;
                blocks[i].SetVector(MainST, Scroll(c.mainScale, c.mainSpeed, clock));
                blocks[i].SetVector(SmallST, Scroll(c.capillaryScale, c.capillarySpeed, clock));
                c.target.SetPropertyBlock(blocks[i], c.slot);
            }
        }

        void OnDisable()
        {
            if (baseline == null)
                return;
            for (int i = 0; i < baseline.Length; i++)
            {
                var c = channels[i];
                if (c.target && baseline[i] != null)
                    c.target.SetPropertyBlock(baseline[i].isEmpty ? null : baseline[i], c.slot);
            }

            baseline = blocks = null;
        }
    }
}
