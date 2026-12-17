using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public sealed partial class SpanBuilder
    {
        static float Smooth(float a, float b, float t) => SmoothStep(0,1,InverseLerp(a,b,t));

        Texture2D Texture(string label, Color32[] pixels, int size, bool linear)
        {
            var map = new Texture2D(size,size,TextureFormat.RGBA32,true,linear) {
                name=label,filterMode=FilterMode.Trilinear,anisoLevel=8
            };
            map.SetPixels32(pixels);
            map.Apply(true,true);
            Save(map);
            return map;
        }

        Material Finish(string label, Color32[] color, Color32[] mask, int size, bool cut)
        {
            var m=new Material(M("ffffff","metal",.67f,.2f)){name=label};
            m.SetTexture("_BaseColorMap",Texture(label+" • pigment",color,size,false));
            m.SetTexture("_MaskMap",Texture(label+" • exposure",mask,size,true));
            m.SetColor("_BaseColor",Color.white);
            m.SetFloat("_NormalScale",cut?.15f:.36f);
            m.SetFloat("_SmoothnessRemapMin",0);
            m.SetFloat("_SmoothnessRemapMax",1);
            m.SetFloat("_MetallicRemapMin",0);
            m.SetFloat("_MetallicRemapMax",1);
            if(cut)
            {
                m.SetFloat("_AlphaCutoffEnable",1);
                m.SetFloat("_AlphaCutoff",.44f);
                m.renderQueue=2450;
            }
            HDMaterial.ValidateMaterial(m);
            Save(m);
            return m;
        }

        // Soft-wrap across the outer 8 per cent only, preserving variance in the interior.
        static float Tile(float u,float v,float scale)
        {
            float x=u*scale+54.403f, y=v*scale+15.291f;
            float n=PerlinNoise(x,y);
            float ax=Smooth(.92f,1,u), ay=Smooth(.92f,1,v);
            if(ax>0)n=Lerp(n,PerlinNoise(x-scale,y),ax);
            if(ay>0)n=Lerp(n,Lerp(PerlinNoise(x,y-scale),PerlinNoise(x-scale,y-scale),ax),ay);
            return n;
        }

        Material Skin(bool rail)
        {
            const int size=512;
            var color=new Color32[size*size];
            var mask=new Color32[size*size];
            Color enamel=rail?C("89928d"):C("647f72");
            Color bloom=rail?C("d3d5c9"):C("9da99b");
            Color scale=C("402b23"), oxide=C("9a512d"), primer=C("73412b");
            // Real scale ~2.38 m per repeat on the original metre-mapped steel.
            for(int i=0;i<color.Length;i++)
            {
                float u=(i%size)/(float)size, v=(i/size)/(float)size;
                float cloud=Tile(u,v,rail?8.7f:5.96f), island=Tile(u,v,21.7f);
                float fracture=Tile(u,v,73.2f), pore=Tile(u,v,171.67f), grain=F(0,1);
                float tear=.273f*cloud+.284f*island+.25f*fracture+.119f*pore+.074f*grain;
                float border=rail?.649f:.614f;
                float peel=Smooth(border-.017f,border+.006f,tear);
                float lip=Smooth(border-.041f,border-.014f,tear);
                float salts=Smooth(.515f,.715f,(1-island)*.29f+pore*.32f+fracture*.39f)*(rail?.83f:.49f);
                var paint=Color.Lerp(enamel,bloom,salts);
                paint*=.98f+.305f*(cloud-.5f)+.317f*(fracture-.5f)+.273f*(pore-.5f)+.152f*(grain-.5f);
                var rust=Color.Lerp(oxide,scale,Smooth(border-.022f,border+.077f,tear+.115f*(grain-.5f)));
                var tone=Color.Lerp(Color.Lerp(paint,primer,.46f*lip),rust,peel);
                tone.a=1;
                float slick=.714f+.158f*(cloud-.5f)+.104f*(pore-.5f)+.046f*grain;
                color[i]=tone;
                mask[i]=new Color(Lerp(rail?.46f:.22f,.11f,peel),1-.29f*peel,1,Lerp(slick,.417f+fracture*.16f,peel));
            }
            return Finish(rail?"Zinc • weathered galvanizing":"Green • enamel and oxide",color,mask,size,false);
        }

        // Four independent crops each of flaked paint, runoff, algae and shallow pools.
        // Ragged cutouts follow individual joints, with the existing lit steel visible between.
        Material Damage()
        {
            const int size=768, cell=size/4;
            var color=new Color32[size*size];
            var mask=new Color32[size*size];
            var red=C("ac582e");var violet=C("382623");var streak=C("6e3d28");
            var moss=C("3e4525");var leaf=C("929457");var wetEdge=C("30332f");var pool=C("444847");
            for(int i=0;i<color.Length;i++)
            {
                int xx=i%size,yy=i/size, kind=yy/cell;
                float u=(xx%cell+.5f)/cell, v=(yy%cell+.5f)/cell;
                float x=2*u-1,y=2*v-1;
                float n=PerlinNoise(xx*.029f+21, yy*.031f+13);
                float g=PerlinNoise(xx*.0937f+1, yy*.0957f+8);
                float fine=PerlinNoise(xx*.337f+13,yy*.351f+47);
                float grain=F(0,1);
                float tears=.61f*(n-.5f)+.43f*(g-.5f)+.34f*(fine-.5f)+.18f*(grain-.5f);
                float rim=Smooth(.993f,.831f, Max(Abs(x),Abs(y)));
                float ellipse=1-Sqrt(x*x+y*y);
                float strength, gloss, metal=0;
                Color c;
                if(kind==0)
                {
                    strength=ellipse+.96f*tears-.292f;
                    float pits=Smooth(.03f,.69f,strength+.53f*(g-.5f)+.81f*(grain-.5f));
                    c=Color.Lerp(red,violet,pits)*(.72f+.58f*fine);
                    gloss=.394f+.27f*fine;metal=.15f;
                }
                else if(kind==1)
                {
                    float w=x+.19f*(n-.5f);
                    float channel=PerlinNoise(130+xx*.061f,47+yy*.0063f);
                    float edge=Abs(w)-(.191f+.441f*v);
                    strength=.59f*(channel-.42f)+.39f*(v-.5f)+tears*.48f-.43f*edge-.117f;
                    c=Color.Lerp(violet,streak,.41f+.59f*g)*(.641f+.653f*grain);
                    gloss=.572f+.241f*n;
                }
                else if(kind==2)
                {
                    strength=ellipse+tears*1.407f-.32f;
                    float clump=Smooth(.26f,.794f,.37f*g+.36f*fine+.27f*grain);
                    c=Color.Lerp(moss,leaf,.79f*clump)*(.622f+.531f*grain);
                    gloss=.332f+.309f*n;
                }
                else
                {
                    strength=ellipse+tears*.619f-.166f;
                    float low=Smooth(.006f,.263f,strength);
                    c=Color.Lerp(wetEdge,pool,low)*(.863f+.216f*n);
                    gloss=Lerp(.74f,.982f,low);
                }
                c.a=rim*Smooth(-.125f,.132f,strength);
                color[i]=c;
                mask[i]=new Color(metal,.85f+.15f*grain,1,gloss);
            }
            return Finish("Storm • oxide, runs, moss and sheet water",color,mask,size,true);
        }

        void Patch(Vector3 p,Vector3 width,Vector3 height,int row)
        {
            var a=width*.5f;var b=height*.5f;
            bool flip=Chance(.5f);
            float u=(rng.Next(4)+(flip?1:0))*.25f;
            Panel(p-a-b,p+a-b,p+a+b,p-a+b,scuff,u,row*.25f,flip?-.25f:.25f,.25f);
        }

        Material edgeLine;
        void Finishes(MeshRenderer deck,MeshRenderer[] renderers)
        {
            steel=M("626b68","metal",.664f,.39f);
            iron=M("312d2a","metal",.593f,.38f);
            plated=M("424943","metal",.71f,.481f);
            pitch=M("1a1a19","rubber",.577f);
            zinc=Skin(true);
            jade=Skin(false);
            shoe=new Material(jade){name="Green • built-up web and shoe"};
            shoe.SetColor("_BaseColor",C("c9c8bb"));Save(shoe);
            scuff=Damage();
            wet=new Material(M("5e605c","concrete",.857f)){name="Wet • brushed walk concrete"};
            wet.SetFloat("_SmoothnessRemapMin",.619f);
            wet.SetFloat("_SmoothnessRemapMax",.945f);
            wet.SetFloat("_NormalScale",.452f);
            HDMaterial.ValidateMaterial(wet);Save(wet);

            // Leave all shared originals intact. Deck, two trusses and two rails only.
            Material line=null;
            foreach(var r in renderers)
            {
                if(r.gameObject.scene!=deck.gameObject.scene || !r.name.Contains("worn thermoplastic"))continue;
                foreach(var m in r.sharedMaterials)
                {
                    if(!m)continue;
                    if(m.name=="Traffic paint • worn b88f4e")line=m;
                    if(m.name=="Traffic paint • worn a59f8f")edgeLine=m;
                }
                if(line && edgeLine)break;
            }
            void Treat(MeshRenderer r)
            {
                var palette=r.sharedMaterials;
                for(int i=0;i<palette.Length;i++)
                {
                    if(!palette[i])continue;
                    var n=palette[i].name;
                    if(n.StartsWith("metal 728779 ",StringComparison.Ordinal) || n==jade.name) palette[i]=jade;
                    else if(n.StartsWith("metal 596a5d ",StringComparison.Ordinal) || n==shoe.name) palette[i]=shoe;
                    else if(n.StartsWith("metal aab1af ",StringComparison.Ordinal) || n==zinc.name) palette[i]=zinc;
                    else if(n.StartsWith("concrete 747971 ",StringComparison.Ordinal) || n==wet.name)palette[i]=wet;
                    else if(line && n.StartsWith("paint d6972d ",StringComparison.Ordinal))palette[i]=line;
                }
                r.sharedMaterials=palette;
            }
            Treat(deck);
            foreach(string side in new[]{"North","South"})
            foreach(string part in new[]{" built-up lattice"," galvanized handrail"})
            {
                string label="03 / "+side+part;
                var r=Array.Find(renderers,obj=>obj.name==label && obj.gameObject.scene==deck.gameObject.scene);
                if(!r)throw new InvalidOperationException("Missing truss component "+label);
                Treat(r);
            }
        }
    }
}
