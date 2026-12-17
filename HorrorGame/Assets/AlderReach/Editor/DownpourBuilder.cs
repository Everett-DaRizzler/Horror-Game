using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object = UnityEngine.Object;

namespace Alder
{
    public static class DownpourBuilder
    {
        // Each density has a separate, filtered strip; it stays subpixel at the tails.
        static Texture2D Profile(string label, int w, int h, Func<float,float,Color> pixel)
        {
            var texture=new Texture2D(w,h,TextureFormat.RGBA32,true,false){
                name=label,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=4};
            var data=new Color32[w*h];
            for(int row=0;row<h;row++)
            for(int col=0;col<w;col++)
                data[col+row*w]=pixel((col+.5f)/w,(row+.5f)/h);
            texture.SetPixels32(data);
            texture.Apply(true,true);
            Save(texture);
            return texture;
        }

        static Material Film(string name,Texture mask,Color tint,float smooth,float luminous,int priority)
        {
            var shader=Shader.Find("HDRP/Lit");
            if(!shader || !shader.isSupported)throw new InvalidOperationException("No HDRP Lit for "+name);
            var mat=new Material(shader){name=name,enableInstancing=true};
            mat.SetTexture("_BaseColorMap",mask);
            mat.SetColor("_BaseColor",tint);
            mat.SetFloat("_SurfaceType",1);
            mat.SetFloat("_BlendMode",0);
            mat.SetFloat("_DoubleSidedEnable",1);
            mat.SetFloat("_DoubleSidedNormalMode",1);
            mat.SetFloat("_Smoothness",smooth);
            mat.SetFloat("_TransparentZWrite",0);
            mat.SetFloat("_TransparentSortPriority",priority);
            mat.SetFloat("_TransparentWritingMotionVec",0);
            mat.SetFloat("_EnableFogOnTransparent",1);
            mat.SetFloat("_EnableBlendModePreserveSpecularLighting",0);
            mat.SetColor("_EmissiveColor",new Color(.76f,.90f,1,1)*luminous);
            mat.renderQueue=(int)RenderQueue.Transparent+priority;
            HDMaterial.ValidateMaterial(mat);
            Save(mat);
            return mat;
        }
        static float Soft(float t)=>SmoothStep(0,1,Clamp01(t));
        static float Gaussian(float x)=>Exp(-x*x);

        public static void Build(Transform parent)
        {
            var rain=Object.FindAnyObjectByType<AlderRain>();
            if(!rain)throw new InvalidOperationException("AlderRain is missing");
            if(!rain.TryGetComponent<DownpourField>(out var field))
                field=rain.gameObject.AddComponent<DownpourField>();
            var streak=Profile("Rain • eight shutter exposures",256,128,(u,v)=>{
                int stripe=Min(7,(int)(8*u)); float q=(stripe+1)/8f;
                float x=Repeat(u*8,1)*2-1;
                float core=Gaussian(x*(2.04f+.23f*Sin(v*PI)));
                float tip=Soft(v*6.4f)*Soft((1-v)*5.2f);
                float gradient=.49f+.49f*v+.18f*Gaussian((v-.84f)*14);
                return new Color(.93f,.975f,1,Clamp01(q*tip*core*gradient));
            });
            var beads=Profile("Rain • rounded airborne beads",48,48,(u,v)=>{
                float x=2*u-1,y=2*v-1;
                float radius=Sqrt(x*x+y*y);
                return new Color(.88f,.96f,1,Soft((1-radius)*4)*(.62f+.26f*y+.17f*radius));
            });
            var ripples=Profile("Rain • travelling wave pair",128,64,(u,v)=>{
                float x=u*2-1;
                float crest=Gaussian((x-.32f)*5.7f);
                float echo=.47f*Gaussian((x+.47f)*6.2f);
                float fade=1-Soft(v);
                float a=Clamp01(crest+echo+.12f*Gaussian((x+.09f)*4))*fade;
                return new Color(.79f+.21f*crest,.86f+.14f*crest,.90f+.10f*crest,a);
            });
            field.fall=Film("Downpour • silver rain",streak,new Color(.74f,.83f,.92f,.46f),.32f,15.4f,5);
            field.droplets=Film("Downpour • beaded spray",beads,new Color(.77f,.86f,.90f,.67f),.43f,18f,4);
            field.rings=Film("Downpour • shallow ripples",ripples,new Color(.53f,.61f,.65f,.48f),.59f,6.5f,3);

            // Measured underside of drip edges in the authored buildings' local frames.
            var edges=new List<DownpourField.Eave>();
            void Line(int site,Vector3 a,Vector3 b,float rate)
            {
                edges.Add(new DownpourField.Eave{
                    a=Builder.World(site,a), b=Builder.World(site,b), rate=rate});
            }
            Line(0,V(-7.429f,2.394f,-1.70f), V(-7.429f,2.394f,1.70f),18);
            Line(0,V(-5.768f,2.497f,-1.70f), V(-5.768f,2.497f,1.70f),9);
            Line(0,V(8.377f,2.52f,3.131f), V(8.377f,2.52f,23.014f),78);
            Line(3,V(-7.61f,3.045f,-2.738f), V(-3.941f,3.045f,-2.738f),29);
            Line(9,V(-2.50f,2.57f,.526f), V(2.84f,2.57f,.526f),29);
            Line(9,V(-2.555f,2.647f,-5.19f), V(2.88f,2.647f,-5.19f),22);
            field.eaves=edges.ToArray();
            rain.downpour=field;
            EditorUtility.SetDirty(rain);
            EditorUtility.SetDirty(field);
            Builder.Status(Check());
        }

        public static string Check()
        {
            var rain=Object.FindAnyObjectByType<AlderRain>();
            if(!rain||!rain.downpour||!rain.downpour.Ready)throw new InvalidOperationException("Rain connection missing");
            var d=rain.downpour;
            foreach(var m in new[]{d.fall,d.droplets,d.rings})
                if(!m.shader||!m.shader.isSupported||m.renderQueue<3000||!m.GetTexture("_BaseColorMap"))
                    throw new InvalidOperationException("Invalid rain material "+m.name);
            return $"Rain • {d.eaves.Length} roof edges, {d.Streaks} visible streaks, {d.VisibleRings} rings, {d.Spray} drops in flight, {d.Runoff} gutter drips, {d.Impacts} surface impacts, {d.Sampling} probes, sheltered={d.Sheltered}, field offset={d.FollowError:F3}m, update={d.UpdateMilliseconds:F2} ms";
        }
    }
}