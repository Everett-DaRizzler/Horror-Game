using UnityEngine;
using UnityEngine.Rendering;

namespace Alder
{
    // A layer above the HDRI. The original sky still supplies indirect light, mist and reflections.
    // Submit only for the owning camera. Sky pixels are depth tested against the actual horizon.
    [DefaultExecutionOrder(925),DisallowMultipleComponent]
    public sealed class RainCeiling : MonoBehaviour
    {
        Camera view;
        NightShift story;
        DarkHours hours;
        Material clouds;
        Mesh box;
        MeshRenderer ceiling;
        Texture2D grain;
        MeshRenderer valley;
        bool oldForceOff;
        void Start()
        {
            view=GetComponent<Camera>();story=GetComponent<NightShift>();hours=GetComponent<DarkHours>();
            var shader=Resources.Load<Shader>("RedSignal/PassingFront");
            if(!shader||!view||!hours||!story){enabled=false;return;}
            clouds=new Material(shader){name="Alder Reach / wet cirrus and scud",hideFlags=HideFlags.HideAndDontSave};
            // The moving depth-aware mountain mist replaces the static distant
            // cards. Keep low ground wisps down in town and at the works.
            var belt=GameObject.Find("Alder Valley/Mist · valley inversions");
            if(belt&&belt.TryGetComponent(out valley))oldForceOff=valley.forceRenderingOff;
            // Repeatable noise lattice. Both layers are evaluated in sky coordinates.
            const int n=256;
            var rng=new System.Random(616701);
            byte[] samples=new byte[n*n*4];rng.NextBytes(samples);
            grain=new Texture2D(n,n,TextureFormat.RGBA32,false,true){
                name="Rain ceiling / noise lattice",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
            grain.LoadRawTextureData(samples);grain.Apply(false,true);
            clouds.SetTexture("_Lattice",grain);
            box=new Mesh{name="Cloud ceiling"};
            box.vertices=new[]{new Vector3(-1,-1,-1),new Vector3(1,-1,-1),new Vector3(1,-1,1),new Vector3(-1,-1,1),
                new Vector3(-1,1,-1),new Vector3(1,1,-1),new Vector3(1,1,1),new Vector3(-1,1,1)};
            box.triangles=new[]{0,1,2,0,2,3,4,5,6,4,6,7,0,1,5,0,5,4,2,3,7,2,7,6,0,3,7,0,7,4,1,2,6,1,6,5};
            var obj=new GameObject("Alder Reach   /   rain ceiling");
            obj.transform.SetParent(transform,false);
            obj.transform.localScale=Vector3.one*12;
            obj.AddComponent<MeshFilter>().sharedMesh=box;
            ceiling=obj.AddComponent<MeshRenderer>();ceiling.sharedMaterial=clouds;
            ceiling.shadowCastingMode=ShadowCastingMode.Off;
            ceiling.lightProbeUsage=LightProbeUsage.Off;
            ceiling.reflectionProbeUsage=ReflectionProbeUsage.Off;
            ceiling.receiveShadows=false;
            ceiling.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
        }
        void OnDisable()
        {
            if(ceiling)ceiling.enabled=false;
            if(valley)valley.forceRenderingOff=oldForceOff;
        }
        void LateUpdate()
        {
            if(!clouds||!view||!ceiling)return;
            ceiling.enabled=view.enabled&&hours.enabled;
            if(valley)valley.forceRenderingOff=oldForceOff||ceiling.enabled;
            if(!ceiling.enabled)return;
            clouds.SetFloat("_Minutes",story.Clock/60f);
            clouds.SetFloat("_Night",hours.Darkness);
        }
        void OnDestroy()
        {
            if(ceiling)Destroy(ceiling.gameObject);
            if(clouds)Destroy(clouds);
            if(box)Destroy(box);
            if(grain)Destroy(grain);
        }
    }
}
