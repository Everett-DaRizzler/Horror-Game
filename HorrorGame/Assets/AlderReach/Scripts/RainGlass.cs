using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    // Reuse the live pane submesh. When a door swings, or the host cuts a
    // window out of the mesh, its rain and refraction follow the same surface.
    [DisallowMultipleComponent,DefaultExecutionOrder(945)]
    public sealed class RainGlass : MonoBehaviour
    {
        struct Pane
        {
            public MeshRenderer renderer;
            public int slot;
            public float amount;
            public byte region;
        }
        [Serializable]
        sealed class Lens : CustomPass
        {
            [NonSerialized] public RainGlass owner;
            protected override bool executeInSceneView=>false;
            protected override void Execute(CustomPassContext ctx)
            {
                if(owner&&owner.isActiveAndEnabled&&owner.wet&&owner.view==ctx.hdCamera.camera)
                    owner.Show(ctx);
            }
        }
        public int Pieces=>glass.Count;
        public int Drawn{get;private set;}
        public int Frames{get;private set;}
        static readonly int Stock=Shader.PropertyToID("_ARFinish");
        static readonly int Strength=Shader.PropertyToID("_ARStreakWet");
        static readonly int Air=Shader.PropertyToID("_ARGlassClimate");
        readonly List<Pane> glass=new List<Pane>(156);
        readonly List<Pane> surfaces=new List<Pane>(25);
        readonly Plane[] planes=new Plane[6];
        CustomPassVolume volume;
        Material wet,wear;
        bool foundSigns;
        DownpourField storm;
        WetPortrait walkers;
        static readonly int Coal=Shader.PropertyToID("_ARCageLamp");
        Camera view;
        AlderGame game;
        DarkHours dusk;

        void OnEnable()
        {
            view=GetComponent<Camera>();
            game=GetComponent<AlderGame>();
            storm=GetComponent<DownpourField>();
            dusk=GetComponent<DarkHours>();
            if(!game||!view||!dusk)return;
            var shader=Resources.Load<Shader>("Downpour/RainGlass");
            if(!shader||!shader.isSupported)return;
            wet=new Material(shader){name="Alder Reach / water on cold glass",hideFlags=HideFlags.HideAndDontSave};
            var age=Resources.Load<Shader>("Downpour/Enamel");
            if(age&&age.isSupported)wear=new Material(age){name="Alder Reach / salt and enamel",hideFlags=HideFlags.HideAndDontSave};
            var slots=new List<Material>(52);
            foreach(var rd in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)){
                var name=rd.name;
                bool car=name.EndsWith("window glass",StringComparison.Ordinal);
                bool home=name.StartsWith("Dwelling ",StringComparison.Ordinal);
                bool market=name.StartsWith("River Road | Alder Market",StringComparison.Ordinal)||
                    name.StartsWith("Alder Market",StringComparison.Ordinal);
                bool shelter=name.StartsWith("Route 6 |",StringComparison.Ordinal);
                bool post=name.StartsWith("River Road | Route 6",StringComparison.Ordinal);
                bool shell=name.StartsWith("River Road | Alder Market",StringComparison.Ordinal);
                bool tray=name.StartsWith("Route 6 / ",StringComparison.Ordinal);
                bool pumpDoor=name.StartsWith("Stiles, rails",StringComparison.Ordinal)&&rd.bounds.center.z>700
                    &&Mathf.Abs(rd.bounds.center.x-459)<2;
                byte zone=pumpDoor||name.StartsWith("09 / ",StringComparison.Ordinal)&&!name.Contains("Pump room")?(byte)1:
                    name.StartsWith("07 / ",StringComparison.Ordinal)&&!name.Contains("office")?(byte)2:
                    name.StartsWith("06 · Overlook",StringComparison.Ordinal)?(byte)3:(byte)0;
                if(zone==0&&!post&&!tray&&!home&&!car&&!market&&!shelter&&!name.StartsWith("Stiles, rails",StringComparison.Ordinal)
                    &&!name.StartsWith("Hemlock",StringComparison.Ordinal))continue;
                rd.GetSharedMaterials(slots);
                for(int i=0;i<slots.Count;i++){
                    if(!slots[i])continue;
                    var label=slots[i].name;
                    // Physical supports, slats, drip edges and awning fabric.
                    // Only the actual exterior slots receive this treatment.
                    if(zone!=0){
                        int target=0;
                        if(pumpDoor&&label.StartsWith("metal 546462"))target=10;
                        else if(label=="Works • faded amber"||label.StartsWith("paint d697")||
                            label.StartsWith("paint 8960")||label.StartsWith("paint e59b"))target=7;
                        else if(label=="Station • rain blue"||label.StartsWith("metal 526469"))target=8;
                        else if(label.StartsWith("metal ")||label.StartsWith("Works • machine")||
                            label.StartsWith("Works • weathered")||label.StartsWith("roof 819"))target=9;
                        else if(zone==1&&(label.StartsWith("Pump wall")||label.StartsWith("Service • seepage")||
                            label.StartsWith("concrete 767")))target=10;
                        else if(zone==3&&label.StartsWith("wood "))target=11;
                        else if(zone==2&&(label.StartsWith("bark ")||label.StartsWith("wood 7")))target=12;
                        if(target!=0)surfaces.Add(new Pane{renderer=rd,slot=i,amount=target,region=zone});
                        continue;
                    }
                    if(post||tray||shell){
                        int style=label.StartsWith("metal ",StringComparison.Ordinal)?1:
                            label.StartsWith("wood ",StringComparison.Ordinal)?2:
                            label.StartsWith("paint ",StringComparison.Ordinal)?3:
                            tray&&label.StartsWith("glow ",StringComparison.Ordinal)?4:0;
                        if(style!=0)surfaces.Add(new Pane{renderer=rd,slot=i,amount=style});
                    }
                    bool sash=label.StartsWith("Valley interiors / Sash ",StringComparison.Ordinal);
                    bool laminated=label.StartsWith("Motor · laminated",StringComparison.Ordinal);
                    bool film=label.StartsWith("Shop glass",StringComparison.Ordinal);
                    if(!sash&&!laminated&&!film)continue;
                    glass.Add(new Pane{renderer=rd,slot=i,amount=laminated?1.09f:sash?1.13f:1.19f});
                }
            }
            var pass=new GameObject("Glass / runoff"){hideFlags=HideFlags.HideAndDontSave};
            volume=pass.AddComponent<CustomPassVolume>();
            volume.targetCamera=view;
            volume.injectionPoint=CustomPassInjectionPoint.BeforePostProcess;
            volume.customPasses.Add(new Lens{
                name="Rain / sliding beads",owner=this,
                targetColorBuffer=CustomPass.TargetBuffer.Camera,
                targetDepthBuffer=CustomPass.TargetBuffer.Camera
            });
        }

        void Show(CustomPassContext ctx)
        {
            Drawn=0;
            if(!game||game.Wetness<.01f||!dusk)return;
            Frames++;
            var cmd=ctx.cmd;
            if(storm)storm.Highlights(cmd);
            if(!walkers)walkers=GetComponent<WetPortrait>();
            if(walkers&&walkers.isActiveAndEnabled)walkers.Mist(cmd);
            var eye=view.transform.position;
            GeometryUtility.CalculateFrustumPlanes(view,planes);
            cmd.SetGlobalVector(Air,new Vector4(game.inquiry?game.inquiry.Clock:Time.time,dusk.Darkness,
                game.Wetness,game.Local&&game.Local.BeamOn?1:0));
            byte zone=eye.x>413&&eye.z>650?(byte)1:eye.z>299&&eye.z<442&&eye.x<14?(byte)2:
                eye.x< -540&&eye.z< -480?(byte)3:(byte)0;
            if(wear&&(zone!=0||eye.x*eye.x+eye.z*eye.z<59*59)){
                // Paper is mounted after the clue registry has bound its art.
                if(zone==1){
                    var cage=storm?storm.PumpLamp:null;
                    Vector4 data=Vector4.zero;
                    if(cage&&cage.isActiveAndEnabled){
                        data=cage.transform.position;
                        data.w=Mathf.Clamp01(cage.intensity/1330f);
                    }
                    cmd.SetGlobalVector(Coal,data);
                }else cmd.SetGlobalVector(Coal,Vector4.zero);
                if(zone==0&&!foundSigns){
                    foreach(var panel in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)){
                        if(panel.name=="Alder Transit revised notice")
                            surfaces.Add(new Pane{renderer=panel,slot=0,amount=panel.transform.localScale.x>.38f?5:6});
                    }
                    foundSigns=true;
                }
                foreach(var piece in surfaces){
                    if(piece.region!=zone)continue;
                    var rd=piece.renderer;
                    if(!rd||!rd.isVisible||!rd.enabled||rd.forceRenderingOff||!rd.gameObject.activeInHierarchy)continue;
                    var box=rd.bounds;
                    if(box.SqrDistance(eye)>24*24||!GeometryUtility.TestPlanesAABB(planes,box))continue;
                    cmd.SetGlobalFloat(Stock,piece.amount);
                    cmd.DrawRenderer(rd,wear,piece.slot,0);
                }
            }
            foreach(var pane in glass){
                var rd=pane.renderer;
                if(!rd||!rd.enabled||rd.forceRenderingOff||!rd.gameObject.activeInHierarchy)continue;
                var box=rd.bounds;
                if(box.SqrDistance(eye)>18*18||!GeometryUtility.TestPlanesAABB(planes,box))continue;
                cmd.SetGlobalFloat(Strength,pane.amount);
                cmd.DrawRenderer(rd,wet,pane.slot,0);
                Drawn++;
            }
        }

        void OnDisable()
        {
            if(volume){volume.enabled=false;CoreUtils.Destroy(volume.gameObject);}
            CoreUtils.Destroy(wet);
            CoreUtils.Destroy(wear);
            wet=wear=null;glass.Clear();surfaces.Clear();foundSigns=false;
        }
    }
}
