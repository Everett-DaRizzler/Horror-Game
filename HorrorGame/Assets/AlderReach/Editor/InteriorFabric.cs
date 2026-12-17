using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    // Run on the equipped valley, after the furniture and the previous workshop pass.
    // Existing banks and colliders stay untouched. Sash, plaster and tile get local
    // coordinates taken from the real room, not the generic UVs on each box.
    public static partial class InteriorFabric
    {
        public static void Build(Transform root)
        {
            if(!root||Application.isPlaying)throw new InvalidOperationException("Fit rooms in Edit mode.");
            var previous=Kit.parent;var basis=Kit.local;
            try {
                Kit.parent=root;Kit.local=Matrix4x4.identity;
                new Studio().Fit(root);
            }finally{Kit.parent=previous;Kit.local=basis;}
        }
        sealed partial class Studio
        {
            const float Deck=.39f;
            readonly struct Plan
            {
                public readonly Transform home;
                public readonly float x,z,axis,ceiling;
                public readonly int n,id,side;
                public readonly bool small;
                public Plan(AccessPoint point)
                {
                    home=point.transform.parent;
                    n=(int.Parse(point.label.Split(' ')[0])-105)/2;
                    small=n>=24;
                    var light=home.InverseTransformPoint(point.fixture.transform.position);
                    x=Abs(light.x)+1.926f;z=-light.z/.517f;
                    side=light.x>0?1:-1;
                    axis=point.transform.localPosition.x-side*.749f;
                    ceiling=light.y+.405f;
                    string shell=home.Cast<Transform>().First(c=>c.name.StartsWith("Dwelling ",StringComparison.Ordinal)).name;
                    id=int.Parse(shell.Substring("Dwelling ".Length,2))-1;
                    if(id<0||id>9||small!=(id>=6)||n<0||n>=41)
                        throw new InvalidOperationException("Unrecognised dwelling "+shell);
                }
            }
            readonly Dictionary<int,Plan> lots=new Dictionary<int,Plan>();
            int changed,tagged,ceilings,drapes,baths,workshops,transoms;
            public void Fit(Transform root)
            {
                var points=Object.FindObjectsByType<AccessPoint>().Where(a=>a.gameObject.scene==root.gameObject.scene)
                    .OrderBy(a=>a.label,StringComparer.Ordinal).ToArray();
                var sheds=new List<Transform>();
                foreach(var a in points){
                    if(a.kind==AccessPoint.Kind.Lamp&&a.label.EndsWith(" sitting room",StringComparison.Ordinal)){
                        var lot=new Plan(a);lots.Add(105+2*lot.n,lot);
                    }else if(a.kind==AccessPoint.Kind.Door&&a.label.EndsWith(" Cedar Avenue shed",StringComparison.Ordinal))
                        sheds.Add(a.transform.parent.parent);
                }
                if(lots.Count!=41||sheds.Count!=16)throw new InvalidOperationException("A furnished street is required.");
                Palette();
                var addressBook=new Dictionary<MeshRenderer,int>();
                foreach(var entry in lots){
                    foreach(var r in entry.Value.home.GetComponentsInChildren<MeshRenderer>())addressBook[r]=entry.Key;
                }
                foreach(var t in sheds){
                    var door=t.GetComponentsInChildren<AccessPoint>().First(q=>q.label.EndsWith(" shed",StringComparison.Ordinal));
                    int key=int.Parse(door.label.Split(' ')[0]);
                    foreach(var r in t.GetComponentsInChildren<MeshRenderer>())addressBook[r]=key;
                }
                // Furnishings made in previous decoration passes have world-space anchors,
                // and a leading address instead of a shared parent.
                foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
                    if(r.gameObject.scene!=root.gameObject.scene)continue;
                    int key;
                    if(!addressBook.TryGetValue(r,out key)){
                        string label=r.name;
                        if(label.Length<4||label[3]!=' '||
                           (!label.Contains(" Cedar Avenue")&&!label.Contains(" River Road"))||
                           !int.TryParse(label.Substring(0,3),out key)||!lots.ContainsKey(key))continue;
                        addressBook[r]=key;
                    }
                }
                foreach(var pair in addressBook)Dress(pair.Key,lots[pair.Value]);
                foreach(var p in lots.Values)DressRoom(p);
                for(int i=0;i<sheds.Count;i++)DressShed(sheds[i],i);
                if(ceilings!=41||drapes<41||baths!=41||workshops!=16||transoms!=16)
                    throw new InvalidOperationException($"Fitting incomplete. Ceilings {ceilings}, drapes {drapes}, baths {baths}, workshops {workshops}, transoms {transoms}");
                Builder.Status($"Interior finishes • {lots.Count} homes, {sheds.Count} sheds, {changed} renderers, "+
                    $"{library.Count} tints on {swatches.Count} texture sets, {tagged} custom fabrics or prints, "+
                     $"{drapes} window treatments, {baths} washroom floors, {transoms} glazed workshop doors and {patched.Count} remapped meshes.");
            }

            static readonly string[] paints={"d4c6a8","b3b7a4","c8b9a2","c4b29e","b7b6a8","c4b8a4","d6c7a9","b3b9af"};
            static readonly string[] trim={"684530","75503a","694432","71503e","5e3c2b"};
            static readonly string[] floor={"a66f49","986a4b","9c6240","8c5d42","ab7952","986244"};
            static readonly string[] curtain={"c8aa7d","b28e71","bfa278","978163","a5946e","b99b74","ceb999"};
            static readonly string[] enamel={"6c7970","79816d","7c847d","65756f","756f5e","818478","6f807b"};
            Material ReturnPaper(int n)=>Coat(n%3==2?"Sprig":"Bramble",Color.Lerp(Choose(paints,n+2),C("cbbb9d"),.63f));
            static readonly string[] cabin={"b5b19a","849687","93998a","ac906b","8d9b95","b3a688"};
            static readonly string[] wetWall={"b8c3b8","c7c4ab","b6bdaf","c3c4b1","c6bda2","b2bbc1"};
            static readonly string[] roof={"d8ceb8","d0c8b5","d6cab5"};
            static readonly string[] shed={"805739","70543a","6c503c","8b684c"};
            static bool Papered(int n)=>n<24&&(n%5==0||n==17||n<11&&n%3!=1||n==16||n==22);
            static bool Blossom(int n)=>n!=0&&(n%5==0||n==3||n==9||n==16);
            static Color Choose(string[] palette,int index)=>C(palette[index%palette.Length]);
            static bool Has(Material m,string token)=>m.name.StartsWith(token,StringComparison.Ordinal);
            static bool IsPlaster(Material m)=>Has(m,"paint b6ac93 ")||Has(m,"paint 9aa596 ")||Has(m,"paint b1a087 ")
                ||Has(m,"paint 989e9b ")||Has(m,"paint afa393 ");
            Material Match(Material m,string label,int n,bool shell,bool shop)
            {
                string id=m.name;
                if(Has(m,"House textile / ")){
                    string kind=id.Split('/')[1].Trim();
                    tagged++;
                    return Coat(kind,m.GetColor("_BaseColor"),kind=="dish"?2.24f:1.31f);
                }
                if(Has(m,"House print / ")){
                    tagged++;
                    return prints[(int.Parse(id.Split('/')[1])-1)%6];
                }
                if(Has(m,"Inside • old growth"))return Coat("Fir",Choose(floor,n*7+n/5),1,.967f,Papered(n)?1.18f:1.089f);
                if(Has(m,"Inside • faded"))return Coat(n%3==1?"Runner":"Kashan",Color.white);
                if(Has(m,"Inside • cotton")||Has(m,"Inside • woven")){
                    bool white=Has(m,"Inside • woven");
                    return Coat(white?"linen":"duck",m.GetColor("_BaseColor"),white?2.16f:2.78f);
                }
                if(Has(m,"Residential • storm")||Has(m,"glass a9b6a9"))
                    return Coat("Sash",new Color(.62f,.708f,.746f,.51f),1,.89f,1,0,true);
                if(shell&&IsPlaster(m)){
                    var tone=Choose(paints,n*3+n/6);
                    if(Papered(n)){
                        tone=Color.Lerp(tone,C("d5bd94"),.47f);
                        return Coat(Blossom(n)?"Bramble":"Sprig",tone);
                    }
                    return Coat("Limewash",tone);
                }
                if(shop&&Has(m,"concrete "))return Coat("Flag",C("8f8478"),1.054f,.91f,1.038f);
                if(Has(m,"wood ")){
                    Color wood=C(id.Split(' ')[1]);
                    if(Has(m,"wood 5d4332 "))wood=Choose(trim,n);
                    if(label.Contains("Stiles, rails")){
                        // Stained jambs still read separately from the painted door.
                        if(!Has(m,"wood 514031 "))return Coat("Paint",wood,1.22f,1.37f,.89f);
                    }
                    return Coat("Ash",wood,1.43f,1.08f);
                }
                if(Has(m,"paint ")||Has(m,"plain 507173 ")){
                    var c=C(id.Split(' ')[1]);
                    if(Has(m,"paint ae9f82 "))return Coat("wool",C("ad946b"),2.4f);
                    if(Has(m,"paint 507173 ")||Has(m,"plain 507173 ")){
                        if(label.Contains("Kitchen / sink"))return Coat("Paint",Choose(cabin,n),1.46f,.75f,1.154f);
                        if(label.Contains("Washroom /"))return Coat("Satin",C("65827b"),1.42f,.67f);
                        return Coat("Satin",C("62857c"),1.52f);
                    }
                    if(Has(m,"paint bcb29e "))return Coat("Satin",C("cfc4b0"),1.27f,.67f);
                    return Coat("Paint",c,1.3f,.83f);
                }
                if(Has(m,"metal ")&&!Has(m,"metal 784530 ")&&!Has(m,"metal 5a686a ")){
                    Color c=C(id.Split(' ')[1]);
                    return Coat("Satin",c,1.64f,1.41f,.86f,m.GetFloat("_Metallic"));
                }
                if(Has(m,"plain aaac9e ")&&label.Contains(" / domestic details"))return Coat("Flag",C("726e66"),1.43f,.86f,.65f);
                if(Has(m,"plain d7ceba ")||Has(m,"plain ddd1b7 "))
                    return Coat("Satin",C("ded4ba"),1.047f,.75f);
                return m;
            }
            sealed class Pattern
            {
                public Mesh mesh;
                public bool hasCeiling,hasFloor,hasRunner,hasTowel,hasDoormat,hasTrim,hasPaper;
                public int panels;
            }
            readonly Dictionary<Mesh,Pattern> patched=new Dictionary<Mesh,Pattern>();

            void Dress(MeshRenderer r,Plan p)
            {
                var f=r.GetComponent<MeshFilter>();if(!f||!f.sharedMesh)return;
                string label=r.name;
                bool main=label.StartsWith("Dwelling ",StringComparison.Ordinal);
                bool shop=label.StartsWith("Tool shed ",StringComparison.Ordinal);
                bool domestic=label.Contains(" / domestic details / near");
                bool close=label.Contains(" / near");
                bool mantle=label.StartsWith("Mantel / mountains ",StringComparison.Ordinal);
                var slots=r.sharedMaterials;
                if(slots.Length==0)return;
                if(!slots.All(m=>m))throw new InvalidOperationException("Missing surface at "+label);
                Pattern patch=null;
                if(main&&!label.Contains(" / ridge") || domestic){
                    var src=f.sharedMesh;
                    if(!patched.TryGetValue(src,out patch)){
                        patch=Remap(src,slots,p,main,close);
                        patched.Add(src,patch);
                    }
                    f.sharedMesh=patch.mesh;
                    if(close&&main&&patch.hasCeiling)ceilings++;
                    drapes+=patch.panels;
                    if(patch.hasFloor)baths++;
                }
                var finish=new List<Material>(slots.Length+2);
                foreach(var m in slots)finish.Add(Match(m,label,p.n,main,shop));
                if(patch!=null){
                    if(patch.hasCeiling)finish.Add(Coat("Stipple",Choose(roof,p.n)));
                    if(patch.hasFloor){
                        bool plain=p.small||p.n%3==2||p.n%7==3;
                        finish.Add(Coat(plain?"Ivory":"Ceramic",Color.Lerp(Choose(wetWall,p.n),C("d9c9ab"),.46f)*1.028f,1,1,1.082f));
                    }
                    if(patch.hasRunner)finish.Add(Coat(p.n%3==0?"Kashan":"Runner",Color.white));
                    if(patch.hasTowel)finish.Add(Coat("wool",Choose(roof,p.n),1.65f));
                    if(patch.hasDoormat)finish.Add(Coat("Coir",Choose(curtain,p.n+3)));
                    if(patch.hasTrim)finish.Add(Coat("Ivory",p.n%2==0?C("40524f"):C("35444a"),1,1,1.038f));
                    if(patch.hasPaper)finish.Add(ReturnPaper(p.n));
                }
                if(mantle&&close)FitPrint(f,finish,p.n);
                if(finish.Count!=f.sharedMesh.subMeshCount)throw new InvalidOperationException("Material channels shifted at "+label);
                r.sharedMaterials=finish.ToArray();changed++;
            }

            static Pattern Remap(Mesh src,Material[] slots,Plan lot,bool shell,bool near)
            {
                var p=new Pattern();
                var mesh=Object.Instantiate(src);mesh.name=src.name+" / room coordinates";
                var v=src.vertices;var uv=src.uv;
                if(uv.Length!=v.Length)throw new InvalidOperationException("Missing coordinates on "+src.name);
                var ceiling=new List<int>();var tiles=new List<int>();
                var band=new List<int>();var rear=new List<int>();
                var runner=new List<int>();var towel=new List<int>();var doormat=new List<int>();
                for(int j=0;j<slots.Length;j++){
                    var m=slots[j];
                    bool wall=shell&&IsPlaster(m);
                    bool wood=shell&&Has(m,"Inside • old growth");
                    bool rug=shell&&Has(m,"Inside • faded");
                    bool textile=shell&&near&&(Has(m,"paint ae9f82 ")||Has(m,"plain 85785c "));
                    if(shell&&!wall&&!wood&&!textile&&!rug)continue;
                    var faces=src.GetTriangles(j);
                    int kept=0;
                    for(int k=0;k<faces.Length;k+=3){
                        int a=faces[k],b=faces[k+1],c=faces[k+2];
                        Vector3 va=v[a],vb=v[b],vc=v[c];
                        if(textile){
                            if(Abs(va.y-Deck-.018f)<.00014f&&Abs(vb.y-va.y)<.0001f&&Abs(vc.y-va.y)<.0001f&&
                                va.z<1.946f-lot.z&&Abs(va.x-lot.axis)<.61f){
                                for(int h=k;h<k+3;h++){
                                    int i=faces[h];
                                    uv[i]=new Vector2((v[i].x-lot.axis)/1.21f+.5f,.5f-(v[i].z+lot.z-1.618f)/.623f);
                                }
                                doormat.Add(a);doormat.Add(b);doormat.Add(c);continue;
                            }
                            float lo=Min(uv[a].y,Min(uv[b].y,uv[c].y));
                            float hi=Max(uv[a].y,Max(uv[b].y,uv[c].y));
                            float width=Max(uv[a].x,Max(uv[b].x,uv[c].x))-Min(uv[a].x,Min(uv[b].x,uv[c].x));
                            if(lo==0&&hi==1&&Abs(width-.0625f)<.0001f){
                                p.panels++;
                                continue;
                            }
                        }else if(rug){
                            // Hall runner, warp along the length of the room.
                            float z=lot.z-.078f;
                            for(int h=k;h<k+3;h++){
                                int i=faces[h];uv[i]=new Vector2((v[i].z/z-.135f)/.719f,.5f+v[i].x/1.208f);
                            }
                        }else if(wood){
                            for(int h=k;h<k+3;h++){
                                int i=faces[h];uv[i]=new Vector2(v[i].x/3.84f+.31f,-v[i].z/1.92f+.19f);
                            }
                        }else if(wall){
                            var normal=Vector3.Cross(vb-va,vc-va).normalized;
                            bool top=Abs(normal.y)>.95f&&Abs(va.y-lot.ceiling)<.004f;
                            for(int h=k;h<k+3;h++){
                                int i=faces[h];var q=v[i];
                                if(top)uv[i]=new Vector2(q.x*.561f,q.z*.561f);
                                else{
                                    float s=Abs(normal.x)>.5f?q.z:q.x;
                                    uv[i]=new Vector2(s/3.475f+.25f,(q.y-Deck)/(lot.ceiling-Deck));
                                }
                            }
                            if(top){ceiling.Add(a);ceiling.Add(b);ceiling.Add(c);continue;}
                            if(lot.small&&Min(va.z,Min(vb.z,vc.z))>.106f){rear.Add(a);rear.Add(b);rear.Add(c);continue;}
                        }else if(!shell&&!lot.small&&va.z<-1&&va.z>-2.9f&&Abs(va.x)<1.897f&&va.y>Deck+.0139f&&va.y<Deck+.030f){
                            // Retain the wool backing and each tassel. The original
                            // diamonds sat on six separate planes above this runner.
                            if(Abs(va.y-Deck-.014f)<.00008f&&Abs(vb.y-va.y)<.00008f&&Abs(vc.y-va.y)<.00008f&&
                                (va-vb).sqrMagnitude>1&&(vb-vc).sqrMagnitude>1){
                                for(int h=k;h<k+3;h++){
                                    int i=faces[h];
                                    uv[i]=new Vector2(v[i].x/3.756f+.5f,.5f-(v[i].z+1.984f)/1.659f);
                                }
                                runner.Add(a);runner.Add(b);runner.Add(c);continue;
                            }
                            if(va.y>Deck+.0142f)continue;
                        }else if(!shell&&Abs(Abs(va.x)-1.095f)<.015f&&va.z>1.625f&&va.z<2.119f&&
                            (Has(m,"plain af8551 ")||Has(m,"plain 536555 "))&&
                            Max(Abs(vb.y-va.y),Abs(vc.y-va.y))>.43f){
                            for(int h=k;h<k+3;h++){
                                int i=faces[h];
                                uv[i]=new Vector2(v[i].z*1.4f,v[i].y);
                            }
                            towel.Add(a);towel.Add(b);towel.Add(c);continue;
                        }else if(!shell&&Abs(va.y-Deck-.006f)<.0002f&&Abs(vb.y-va.y)<.0001f&&Abs(vc.y-va.y)<.0001f&&
                            (va-vb).sqrMagnitude>.026f&&(vb-vc).sqrMagnitude>.026f&&va.z>.122f){
                            float w=lot.x-.141f-.956f,d=lot.z-.146f-.185f;
                            for(int h=k;h<k+3;h++){
                                int i=faces[h];var q=v[i];
                                float u=(Abs(q.x)-.956f)/w*Round(w/.26f);
                                float t=(q.z-.185f)/d*Round(d/.26f);
                                uv[i]=new Vector2(u*.25f,t*.25f);
                            }
                            var selected=tiles;
                            if(lot.small){
                                var mid=(va+vb+vc)/3;
                                int nx=RoundToInt(w/.26f),nz=RoundToInt(d/.26f);
                                int gx=FloorToInt((Abs(mid.x)-.956f)/w*nx),gz=FloorToInt((mid.z-.185f)/d*nz);
                                if(gx==0||gx==nx-1||gz==0||gz==nz-1)selected=band;
                            }
                            selected.Add(a);selected.Add(b);selected.Add(c);continue;
                        }
                        faces[kept++]=a;faces[kept++]=b;faces[kept++]=c;
                    }
                    if(kept!=faces.Length)mesh.SetTriangles(faces,0,kept,j,false);
                }
                if(p.panels%32!=0)throw new InvalidOperationException("Unpaired curtains at "+src.name);
                p.panels/=32;
                mesh.SetUVs(0,uv);p.hasCeiling=ceiling.Count!=0;p.hasFloor=tiles.Count!=0;
                p.hasRunner=runner.Count!=0;p.hasTowel=towel.Count!=0;p.hasDoormat=doormat.Count!=0;
                p.hasTrim=band.Count!=0;p.hasPaper=rear.Count!=0;
                mesh.subMeshCount=slots.Length+(p.hasCeiling?1:0)+(p.hasFloor?1:0)+(p.hasRunner?1:0)+
                    (p.hasTowel?1:0)+(p.hasDoormat?1:0)+(p.hasTrim?1:0)+(p.hasPaper?1:0);
                int channel=slots.Length;
                if(p.hasCeiling)mesh.SetTriangles(ceiling,channel++,false);
                if(p.hasFloor)mesh.SetTriangles(tiles,channel++,false);
                if(p.hasRunner)mesh.SetTriangles(runner,channel++,false);
                if(p.hasTowel)mesh.SetTriangles(towel,channel++,false);
                if(p.hasDoormat)mesh.SetTriangles(doormat,channel++,false);
                if(p.hasTrim)mesh.SetTriangles(band,channel++,false);
                if(p.hasPaper)mesh.SetTriangles(rear,channel,false);
                mesh.RecalculateTangents();
                Save(mesh);p.mesh=mesh;return p;
            }
        }
    }
}