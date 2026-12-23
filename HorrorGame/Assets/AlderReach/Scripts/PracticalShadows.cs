using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Alder
{
    // Six point shadows cost 36 atlas faces. Keep this bounded independently
    // of street density. Existing sun, torches and player lights are separate.
    [DefaultExecutionOrder(980)]
    [DisallowMultipleComponent]
    public sealed class PracticalShadows : MonoBehaviour
    {
        [Serializable] public struct Practical
        {
            public Light source;
            public HDAdditionalLightData hd;
            public float strength;
            public float reach;
        }
        public Practical[] fixtures = Array.Empty<Practical>();
        [Range(1,8)] public int budget = 6;
        readonly int[] selected = new int[8];
        readonly float[] distance = new float[8];
        readonly int[] previous = new int[8];
        int lastCount;
        float next;
        Vector3 last;
        public int Active {get;private set;}

        // A WoodStand draw can straddle a lamp while every tree in the draw
        // is outside the lamp's range. Unity culls the whole batch together.
        // Bit 7 is reserved here for shadow-only draws of those instances.
        // No visible object, light contribution or camera mask uses this bit.
        const uint DistantShadow = 1u << 7;
        [NonSerialized] public bool partitionVegetation = true;
        public int PartitionedBatches {get;private set;}
        public int PartitionedSlots {get;private set;}
        public int ExcludedInstances {get;private set;}

        readonly List<(Light light, HDAdditionalLightData hd, bool linked)> extended = new(8);
        readonly Vector3[] centres = new Vector3[8];
        readonly float[] radius2 = new float[8];
        AlderWeather weather;
        int lamps;

        // This project's directional and torch lights originally see layer 0.
        // Unlink the casting mask, leaving their illumination exactly as authored.
        // If a light has a custom mask, keep the original draw path instead.
        bool Extend(Light light)
        {
            if(!light || !light.isActiveAndEnabled || light.shadows==LightShadows.None)return true;
            foreach(var entry in extended)
                if(entry.light==light)return entry.hd && entry.hd.GetShadowLayers()==(1u|DistantShadow);
            if(!light.TryGetComponent<HDAdditionalLightData>(out var hd) || hd.GetShadowLayers()!=1)return false;
            extended.Add((light,hd,hd.linkShadowLayers));
            hd.SetLightLayer(hd.lightlayersMask,(UnityEngine.Rendering.HighDefinition.RenderingLayerMask)(1u|DistantShadow));
            return true;
        }

        void RestoreLayers()
        {
            foreach(var entry in extended){
                var hd=entry.hd;
                if(!entry.light || !hd || hd.GetShadowLayers()!=(1u|DistantShadow))continue;
                hd.SetShadowLightLayer((UnityEngine.Rendering.HighDefinition.RenderingLayerMask)1u);
                hd.linkShadowLayers=entry.linked;
            }
            extended.Clear();
        }

        internal bool BeginVegetationPass()
        {
            lamps=PartitionedBatches=PartitionedSlots=ExcludedInstances=0;
            if(!partitionVegetation || lastCount==0){
                if(extended.Count!=0)RestoreLayers();
                return false;
            }
            if(!weather)weather=GetComponent<AlderWeather>();
            if(!weather || !weather.sun)return false;
            for(int j=0;j<lastCount;j++){
                var fixture=fixtures[previous[j]];
                var light=fixture.source;
                if(!light || !light.isActiveAndEnabled || light.shadows==LightShadows.None)continue;
                if(light.type!=LightType.Point || !fixture.hd || fixture.hd.GetShadowLayers()!=1)return false;
                centres[lamps]=light.transform.position;
                float reach=light.range+.125f;
                radius2[lamps++]=reach*reach;
            }
            if(lamps==0)return false;
            for(int j=extended.Count-1;j>=0;j--)if(!extended[j].light)extended.RemoveAt(j);
            if(!Extend(weather.sun) || !Extend(weather.torch))return false;
            foreach(var player in ReachPlayer.Walkers)
                if(player && !Extend(player.beam))return false;
            return true;
        }

        bool TouchesAnyLamp(in Bounds box)
        {
            var c=box.center;
            var e=box.extents;
            for(int i=0;i<lamps;i++){
                var d=c-centres[i];
                float x=Mathf.Max(0,Mathf.Abs(d.x)-e.x);
                float y=Mathf.Max(0,Mathf.Abs(d.y)-e.y);
                float z=Mathf.Max(0,Mathf.Abs(d.z)-e.z);
                if(x*x+y*y+z*z<=radius2[i])return true;
            }
            return false;
        }

        // Called once for the complete mesh, before submitting its submeshes.
        // AABB extents use the full absolute transform, including wind shear and
        // nonuniform scales. Never rely on the stem position or camera distance.
        internal bool Partition(in Bounds local,Matrix4x4[] frames,int count)
        {
            if(count<2)return false;
            var e=local.extents;
            var middle=local.center;
            Bounds whole=default;
            for(int i=0;i<count;i++){
                ref readonly var m=ref frames[i];
                var r=new Vector3(
                    Mathf.Abs(m.m00)*e.x+Mathf.Abs(m.m01)*e.y+Mathf.Abs(m.m02)*e.z,
                    Mathf.Abs(m.m10)*e.x+Mathf.Abs(m.m11)*e.y+Mathf.Abs(m.m12)*e.z,
                    Mathf.Abs(m.m20)*e.x+Mathf.Abs(m.m21)*e.y+Mathf.Abs(m.m22)*e.z);
                var box=new Bounds(m.MultiplyPoint3x4(middle),2f*r);
                if(i==0)whole=box;else whole.Encapsulate(box);
                // A single possible intersection keeps the entire original draw.
                // Never split a mixed batch or alter its culling bounds.
                if(TouchesAnyLamp(in box))return false;
            }
            if(!TouchesAnyLamp(in whole))return false;
            PartitionedBatches++;
            ExcludedInstances+=count;
            return true;
        }

        internal void DrawPartition(RenderParams draw,Mesh mesh,int slot,Matrix4x4[] frames,int count)
        {
            // Keep the original camera draw, ordering, material and rendering
            // layers. Each transform is then used exactly once for shadows.
            if((draw.renderingLayerMask&1u)==0){
                Graphics.RenderMeshInstanced(draw,mesh,slot,frames,count);
                return;
            }
            PartitionedSlots++;
            draw.shadowCastingMode=ShadowCastingMode.Off;
            Graphics.RenderMeshInstanced(draw,mesh,slot,frames,count);
            draw.shadowCastingMode=ShadowCastingMode.ShadowsOnly;
            draw.renderingLayerMask=DistantShadow;
            Graphics.RenderMeshInstanced(draw,mesh,slot,frames,count);
        }

        void OnEnable(){next=-1f;}
        void OnDisable()
        {
            for(int j=0;j<lastCount;j++)Disable(previous[j]);
            lastCount=Active=0;
            RestoreLayers();
        }

        void Disable(int i)
        {
            if(i>=fixtures.Length)return;
            var l=fixtures[i];
            if(l.source && l.hd) l.hd.EnableShadows(false);
        }

        void LateUpdate()
        {
            var eye=transform.position;
            if(Time.unscaledTime<next && (last-eye).sqrMagnitude<.64f)return;
            next=Time.unscaledTime+.097f;
            last=eye;
            int lim=Mathf.Clamp(budget,1,8),count=0;
            for(int i=0;i<fixtures.Length;i++){
                var data=fixtures[i];var light=data.source;
                if(!light||!light.isActiveAndEnabled||light.intensity<=1f||!data.hd)continue;
                float d=(eye-light.transform.position).sqrMagnitude;
                if(d>data.reach*data.reach)continue;
                // Hysteresis near the cutoff. A low shelf light behind a wall
                // should not evict the ceiling pendant currently lighting a room.
                float bias=light.shadows!=LightShadows.None?.78f:1;
                float score=d*bias*(light.range<2.8f?1.31f:1);
                if(count==lim&&score>=distance[count-1])continue;
                int slot=Mathf.Min(count,lim-1);
                while(slot>0&&distance[slot-1]>score){
                    selected[slot]=selected[slot-1];
                    distance[slot]=distance[slot-1];slot--;
                }
                selected[slot]=i;distance[slot]=score;
                count=Mathf.Min(lim,count+1);
            }
            for(int i=0;i<lastCount;i++){
                bool keep=false;
                for(int j=0;j<count;j++)if(previous[i]==selected[j]){keep=true;break;}
                if(!keep)Disable(previous[i]);
            }
            for(int j=0;j<count;j++){
                var data=fixtures[selected[j]];
                float d=Vector3.Distance(eye,data.source.transform.position);
                float weight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(data.reach,data.reach*.56f,d));
                data.hd.shadowDimmer=data.strength*weight;
                if(data.source.shadows==LightShadows.None)data.hd.EnableShadows(true);
                previous[j]=selected[j];
            }
            lastCount=Active=count;
        }
    }
}
