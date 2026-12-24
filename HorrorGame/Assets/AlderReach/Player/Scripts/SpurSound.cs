using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    internal sealed partial class SpurWagon
    {
        AudioSource engine,wash;
        AudioClip crank,thump;
        float nextImpact;

        AudioSource Speaker(string name,Vector3 anchor,float range)
        {
            var item=new GameObject(name);
            item.transform.SetParent(car.transform,false);
            item.transform.localPosition=anchor;
            var source=item.AddComponent<AudioSource>();
            source.playOnAwake=false;source.loop=true;
            source.spatialBlend=1;source.dopplerLevel=.17f;
            source.rolloffMode=AudioRolloffMode.Logarithmic;
            source.minDistance=3;source.maxDistance=range;source.volume=0;
            return source;
        }

        AudioClip Loop(string name,float[] pcm,bool seamless)
        {
            const int fade=1024;
            if(seamless)for(int i=0;i<fade;i++)
                pcm[i]=Lerp(pcm[pcm.Length-fade+i],pcm[i],SmoothStep(0,1,i/(float)fade));
            var clip=Keep(AudioClip.Create(name,pcm.Length-(seamless?fade:0),1,24000,false));
            if(seamless)System.Array.Resize(ref pcm,clip.samples);
            clip.SetData(pcm,0);return clip;
        }

        // Two firing strokes per revolution, uneven compression on no. 3,
        // panel resonance, an overrun knock and filtered road spray. Pitch
        // follows the automatic gearbox independently of the wet tyre bed.
        void MakeMotor()
        {
            engine=Speaker("Iron four  /  block and exhaust",new Vector3(0,.66f,1.63f),104);
            wash=Speaker("Radials  /  spray",new Vector3(0,.28f,-.83f),48);
            int n=48000+1024;
            var idle=new float[n];var rain=new float[n];var starter=new float[18100];var knock=new float[12000];
            var rng=new System.Random(6127);
            float noise=0,low=0,rush=0;
            const float tau=PI*2;
            for(int i=0;i<n;i++){
                float t=i/24000f;
                float grain=(float)rng.NextDouble()*2-1;
                noise=Lerp(noise,grain,.31f);low=Lerp(low,noise,.025f);
                float pulse=t*26+.036f*Sin(t*tau*3.5f)+.013f*Sin(t*tau*8);
                float phase=tau*pulse;
                float strike=Exp(-9*Repeat(pulse,1));
                float block=.23f*Sin(phase)+.29f*Sin(phase*2.0f+.61f)+.143f*Sin(phase*3f-.32f)+
                    .076f*Sin(phase*5f)+.07f*Sin(phase*8f+.71f)+.018f*Sin(phase*14f);
                idle[i]=Clamp(block*(.94f+.06f*Sin(.25f*phase))+strike*noise*.24f+low*.4f,-.95f,.95f);
                rush=Max(rush*.9986f,grain>.998f?.9f:0f);
                rain[i]=Clamp(low*.91f+(noise-low)*(.28f+rush*.23f)+grain*.064f,-.93f,.93f);
                if(i<starter.Length){
                    float fade=1-SmoothStep(0,1,InverseLerp(.27f,.75f,t));
                    float grind=Sin(tau*(93*t+79*t*t))*.18f+noise*.33f;
                    starter[i]=Clamp((grind*(.47f+.45f*Sin(t*62f))+grain*.48f*Exp(-68*t))*fade,-.9f,.9f);
                }
                if(i<knock.Length)
                    knock[i]=Clamp(.38f*Sin(tau*(49*t+2*(1-Exp(-25*t))))*Exp(-10*t)+noise*.54f*Exp(-23*t),-.9f,.9f);
            }
            engine.clip=Loop("Four cylinder  /  780 rpm",idle,true);
            wash.clip=Loop("Storm  /  grease and grit",rain,true);
            crank=Loop("Ignition  /  starter",starter,false);
            thump=Loop("Axle  /  shock",knock,false);
        }

        void MotorSound(float dt,float previous)
        {
            if(!engine){
                if(!pose.running)return;
                MakeMotor();
            }
            float speed=Abs(pose.speed);
            bool inside=game.Local&&game.Local.Car==car;
            if(pose.running&&!engine.isPlaying){
                engine.Play();engine.PlayOneShot(crank,.76f);
            }
            if(speed>.3f&&!wash.isPlaying)wash.Play();
            float ratio=speed<5.4f?.254f:speed<10.2f?.148f:.108f;
            float pitch=1f+speed*ratio-.108f*(pose.braking?1:0);
            engine.pitch=Lerp(engine.pitch,pitch,1-Exp(-8f*dt));
            float blend=inside?.22f:1;
            engine.spatialBlend=wash.spatialBlend=blend;
            engine.volume=MoveTowards(engine.volume,pose.running?(inside?.143f:.238f):0,.89f*dt);
            wash.volume=MoveTowards(wash.volume,Clamp01(speed/12f)*(inside?.177f:.3f),.98f*dt);
            wash.pitch=.8f+.038f*speed;
            if(Abs(previous)>3&&speed<.04f&&Time.unscaledTime>=nextImpact){
                engine.PlayOneShot(thump,1.33f);
                nextImpact=Time.unscaledTime+.65f;
            }
            if(engine.volume==0&&engine.isPlaying)engine.Stop();
            if(wash.volume==0&&wash.isPlaying)wash.Stop();
        }
    }
}
