using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static Alder.Kit;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class StormMist
    {
        // Periodic, three-dimensional lattice, with wind-sheared condensation wisps.
        // The alpha channel is the local extinction coefficient; no billboard planes.
        static float Noise(float x,float y,float z,int n)
        {
            x*=n;y*=n;z*=n;
            int a=FloorToInt(x),b=FloorToInt(y),c=FloorToInt(z);
            float U(int i,int j,int k){
                uint h=(uint)(((a+i)&(n-1))*230779+((b+j)&(n-1))*359551+((c+k)&(n-1))*949171+n*25423);
                h=(h^(h>>16))*2246822519u;h=(h^(h>>13))*3266489917u;
                return ((h^(h>>16))&65535)/65535f;
            }
            float u=SmoothStep(0,1,x-a),v=SmoothStep(0,1,y-b),w=SmoothStep(0,1,z-c);
            float Plane(int k)=>Lerp(Lerp(U(0,0,k),U(1,0,k),u),Lerp(U(0,1,k),U(1,1,k),u),v);
            return Lerp(Plane(0),Plane(1),w);
        }

        static Texture3D Air()
        {
            const int n=32;
            var map=new Texture3D(n,n,n,TextureFormat.RGBA32,false)
                {name="Air • advected stratus and valley filaments",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
            var data=new Color32[n*n*n];int i=0;
            for(int k=0;k<n;k++)for(int j=0;j<n;j++)for(int a=0;a<n;a++){
                float x=a/(float)n,y=j/(float)n,z=k/(float)n;
                float q=Noise(z,x,y,4);
                float t=y+.175f*q+.079f*Sin(x*2*PI);
                float value=.52f*Noise(x,t,z,2)+.27f*Noise(x+.12f*q,t,z+.12f*q,4)+.16f*Noise(x,t,z,8)+.05f*Noise(x,t,z,16);
                byte alpha=(byte)(255*SmoothStep(0,1,InverseLerp(.378f,.72f,value)));
                data[i++]=new Color32(245,249,255,alpha);
            }
            map.SetPixels32(data);map.Apply(false,false);Save(map);return map;
        }

        public static void Build(Transform root)
        {
            var weather=Object.FindAnyObjectByType<AlderWeather>();
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name="November • banks of fog";Save(profile);
            foreach(var source in weather.storm.components){
                var c=Object.Instantiate(source);c.name=source.name;Save(c);profile.components.Add(c);
            }
            profile.TryGet<Fog>(out var fog);
            fog.baseHeight.Override(22);fog.maximumHeight.Override(515);
            fog.meanFreePath.Override(78);fog.depthExtent.Override(192);
            fog.sliceDistributionUniformity.Override(.64f);
            fog.tint.Override(C("abc0ce"));
            profile.TryGet<HDRISky>(out var sky);sky.desiredLuxValue.Override(181);
            profile.TryGet<Exposure>(out var exposure);exposure.fixedExposure.Override(6.085f);
            profile.TryGet<ColorAdjustments>(out var grade);grade.contrast.Override(6);
            foreach(var c in profile.components)EditorUtility.SetDirty(c);
            EditorUtility.SetDirty(profile);
            weather.storm=profile;weather.Apply(0);
            var t=Air();
            int count=0;
            void Bank(string name,Vector3 pos,Vector3 size,float range,float yaw=0,float speed=1.05f){
                var host=new GameObject("Mist • "+name);host.transform.SetParent(root,false);
                host.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
                var vol=host.AddComponent<LocalVolumetricFog>();
                var p=new LocalVolumetricFogArtistParameters(new Color(.755f,.824f,.865f),range,.29f);
                p.size=size;p.positiveFade=V(.328f,.445f,.315f);p.negativeFade=V(.35f,.387f,.402f);
                p.volumeMask=t;p.textureTiling=V(Max(1,size.x/75),1.03f,Max(1,size.z/65));
                var v=host.transform.InverseTransformDirection(V(speed,.014f,.38f*speed));
                p.textureScrollingSpeed=V(v.x/size.x,.012f/size.y,v.z/size.z);
                p.distanceFadeStart=156;p.distanceFadeEnd=196;
                vol.parameters=p;EditorUtility.SetDirty(vol);count++;
            }
            Bank("South meadow",V(-8,2.9f,-116),V(223,10,99),43,11);
            Bank("Cedar yards",V(-9,1.97f,78),V(311,6.2f,125),66,-27);
            Bank("Storefront veil",V(0,6.21f,17),V(158,11,175),149,29);
            Bank("Hall cut",V(-183,13.94f,-130),V(156,9.2f,179),79,37);
            Bank("Fern spray",V(-328,29.5f,-155),V(97,8.8f,96),42,-3);
            Bank("Mill pond",V(-52,4.14f,413),V(198,14,158),55,30);
            Bank("Screens",V(464,12,706),V(185,12,130),51,16);
            Bank("Ranger hollow",V(543,33.2f,-381),V(123,10,138),56,44);
            Bank("Logging gate",V(828,105.2f,-655),V(141,34,229),64,-24,1.5f);
            for(int i=-13;i<=13;i++){
                float x=i*122;
                float z=BanksBuilder.River(x);
                float yaw=-Atan2(BanksBuilder.River(x+17)-BanksBuilder.River(x-17),34)*Rad2Deg;
                Bank("River inversion "+i,V(x,-4.63f+1.09f*Sin(i),z),V(228,10.2f,88),39+8*Cos(i*2.21f),yaw,.67f);
            }
            foreach(int id in new[]{5,7}){
                var o=Builder.origins[id];
                Bank("Wet escarpment "+id,o+V(-15,-8,21),V(405,55,394),201,21,2.23f);
                Bank("Tree line "+id,o+V(44,4,-31),V(286,25,201),218,-15,2.76f);
                for(int j=0;j<4;j++){
                    float a=PI*.5f*j;
                    Bank("Rolling cloud "+id+" / "+j,o+V(Cos(a)*112,-26+8*Cos(a),Sin(a)*112),
                        V(194,40,183),67,j*23,1.88f);
                }
            }
            var effect=Object.FindAnyObjectByType<DownpourField>();
            var falling=new Material(effect.fall){name="Rain • storm streaks"};
            var col=falling.GetColor("_BaseColor");col.a=.59f;falling.SetColor("_BaseColor",col);
            falling.SetColor("_EmissiveColor",new Color(.764f,.884f,1,1)*21.52f);
            HDMaterial.ValidateMaterial(falling);Save(falling);effect.fall=falling;
            Builder.Status("Added "+count+" local volumes of advected mist, all using one shared 32³ density map.");
        }
    }
}