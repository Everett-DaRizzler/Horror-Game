using UnityEngine;

namespace Alder
{
    // Keep the existing curled pages, brass tags, punch, dials and numbered stations.
    // Reprint just their ink layers. The serialized mesh banks remain shared and immutable.
    internal static class ImitationPrint
    {
        public static int Install(TraceSite[] sites)
        {
            int completed=0;
            var block=new MaterialPropertyBlock();
            foreach(var site in sites)
            {
                if(!site.anchor) continue;
                var mesh=site.anchor.GetComponentInChildren<MeshRenderer>(true);
                if(!mesh) continue;
                var materials=mesh.sharedMaterials;
                bool printed=false;
                bool complete=true;
                for(int i=0;i<materials.Length;i++)
                {
                    var m=materials[i];
                    if(!m || !m.HasProperty("_BaseColorMap")) continue;
                    var old=m.GetTexture("_BaseColorMap");
                    if(!old || !old.name.EndsWith(" / ink",System.StringComparison.Ordinal))continue;
                    // The counter wheels already carry the correct zeroes.
                    var suffix=old.name switch
                    {
                        "Drum reset / ink" or "Tally counter / ink"=>null,
                        "Sill strip / ink"=>"Sill",
                        "Return portion / ink"=>"Tag",
                        "Rack legend / ink"=>"Legend",
                        "Counterfoil / ink"=>"Stub",
                        _=>""
                    };
                    if(suffix==null) continue;
                    var replacement=Resources.Load<Texture2D>("Imitation/"+site.id+suffix);
                    if(!replacement){complete=false;continue;}
                    mesh.GetPropertyBlock(block,i);
                    block.SetTexture("_BaseColorMap",replacement);
                    mesh.SetPropertyBlock(block,i);
                    if(suffix.Length!=0) continue;
                    printed=true;
                    if(site.id is Leaf.ShelterNotice or Leaf.ShelterSignal)
                        complete &= Board(site,m);
                }
                if(printed && complete) completed++;
                else Debug.LogWarning("Missing print at "+site.id,mesh);
            }
            return completed;
        }

        // These two displays were built from individual glyphs on the fixed bus stop.
        // Fit a fresh enamel face inside each original rim, using its local sign frame.
        static bool Board(TraceSite site,Material stock)
        {
            var map=Resources.Load<Texture2D>("Imitation/"+site.id+"Board");
            if(!map) return false;
            const string panelName="Alder Transit revised notice";
            var previous=site.anchor.Find(panelName);
            if(previous) return true;
            var front=site.id==Leaf.ShelterNotice;
            var panel=GameObject.CreatePrimitive(PrimitiveType.Quad);
            panel.name=panelName;
            var collider=panel.GetComponent<Collider>();
            if(collider){collider.enabled=false;Object.Destroy(collider);}
            var tr=panel.transform;
            tr.SetParent(site.anchor,false);
            tr.localPosition=front?new Vector3(0,.1785f,.158f):new Vector3(0,.0905f,.1145f);
            tr.localScale=front?new Vector3(.420f,.321f,1):new Vector3(.334f,.149f,1);
            var rd=panel.GetComponent<MeshRenderer>();
            rd.sharedMaterial=stock;
            rd.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var ink=new MaterialPropertyBlock();
            ink.SetTexture("_BaseColorMap",map);
            rd.SetPropertyBlock(ink);
            return true;
        }
    }
}
