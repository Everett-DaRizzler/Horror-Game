using System;
using UnityEngine;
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

        void OnEnable(){next=-1f;}
        void OnDisable()
        {
            for(int j=0;j<lastCount;j++)Disable(previous[j]);
            lastCount=Active=0;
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
