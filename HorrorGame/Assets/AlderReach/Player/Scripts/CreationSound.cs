using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class CreationPassage
    {
        AudioSource drone,wet,mechanics,call;
        readonly AudioClip[] banks=new AudioClip[9];
        bool beds;
        int heardDeath;
        void BeginSound(){
            if(!eye.enabled||beds)return;
            if(!drone){
                AudioSource Voice(string name,bool local=true){
                    var src=Node(transform,name,Vector3.zero).gameObject.AddComponent<AudioSource>();
                    src.playOnAwake=false;src.spatialBlend=local?0:1;src.dopplerLevel=0;
                    src.reverbZoneMix=1;src.minDistance=3;src.maxDistance=34;src.rolloffMode=AudioRolloffMode.Linear;
                    return src;
                }
                drone=Voice("Silt and pressure");wet=Voice("Drops in the pipe");mechanics=Voice("Latch");
                call=Voice("Brood",false);
                for(int j=0;j<banks.Length;j++)banks[j]=Compose(j);
            }
            PrepareEcho();heardDeath=walker.Deaths;
            drone.clip=banks[5];wet.clip=banks[6];drone.loop=wet.loop=true;
            drone.volume=.245f;wet.volume=.185f;drone.Play();wet.Play();beds=true;
        }
        void StopSound(){
            if(!beds)return;beds=false;
            if(drone)drone.Stop();if(wet)wet.Stop();if(call)call.Stop();if(mechanics)mechanics.Stop();
        }
        void Sound(int id){
            if(mechanics&&eye.enabled)mechanics.PlayOneShot(banks[id],id==4?.35f:.78f);
        }
        void CallBelow(Vector3 p,int kind){
            if(!call)return;
            call.transform.position=p+Vector3.up;
            call.pitch=kind==0?.79f:kind==1?.69f:.96f;
            if(kind==0&&heel||kind==1&&arc){
                if(!call.isPlaying)call.PlayOneShot(kind==0?heel:arc,.71f);
            }else call.PlayOneShot(banks[kind==1?7:8],.87f);
        }
        void Ambience(){
            if(!beds||!walker)return;
            drone.pitch=.81f+.032f*cave.Zone(walker.transform.position)+.02f*Sin(Now*.086f);
            drone.volume=MoveTowards(drone.volume,Threatened?.51f:Busy?.162f:.29f,.4f*Time.deltaTime);
            wet.volume=.135f+Clamp01(walker.WaterDepth)*.39f;
        }
        AudioClip Compose(int kind){
            const int hz=24000;
            float duration=kind switch{5=>14,6=>9,4=>.26f,8=>1.12f,7=>1.45f,_=>2.65f};
            float[] a=new float[RoundToInt(duration*hz)];
            float damp=0,low=0,rattle=.2f,last=0;
            var dice=new System.Random(562+kind);
            for(int i=0;i<a.Length;i++){
                float t=i/(float)hz,n=(float)dice.NextDouble()*2-1;
                damp+=.193f*(n-damp);low+=.021f*(damp-low);
                if(kind==6&&n>.99983f&&t-last>.14f){last=t;rattle=1;}
                float ring=Sin(t*5191)+.58f*Sin(t*7732)+.25f*Sin(t*11073);
                float v=kind switch{
                    0=>.67f*Sin(2*PI*51*t+12*Sin(t*2))*Exp(-1.4f*t)+.2f*ring*Exp(-3*t),
                    1=>Exp(-1.6f*t)*(.17f*ring+Sin(344*t+8*Sin(t*6))*.34f+damp*1.25f),
                    2=>(.48f*Sin(141*t+6*Sin(t*15))+damp*1.85f+n*.35f)*Exp(-2.8f*t),
                    3=>(.2f*Sin(2667*t)+.14f*Sin(3989*t)+damp)*Exp(-4*t),
                    4=>(.43f*ring+damp)*Exp(-38*t)+.46f*Sin(1470*t)*Exp(-26*t),
                    5=>.26f*Sin(2*PI*43*t)+.168f*Sin(2*PI*44*t)+.16f*Sin(2*PI*65*t+1.48f*Sin(t*.88f))+.031f*Sin(2*PI*959*t)*Pow(.5f+.5f*Sin(t*1.82f),8)+low,
                    6=>.41f*low+.28f*rattle*Sin((t-last)*2053-8*Cos((t-last)*45)),
                    7=>.17f*(Sin(4231*t+41*Sin(t*39))+Sin(3671*t+59*Sin(t*29)))*Sin(t*12)+damp,
                    _=>.5f*Sin(t*482+Sin(t*88)*1.83f)*Sin(t*28)+damp*1.03f
                };
                float early=kind>=5?Min(1,14*t):Min(1,t*930);
                rattle*=.9986f;
                if(i>3621)v+=.267f*a[i-3621];
                if(i>5819)v+=.199f*a[i-5819];
                a[i]=Clamp(v*early*Min(1,(duration-t)*9),-.91f,.91f);
            }
            var clip=Keep(AudioClip.Create("Intake / "+kind,a.Length,1,hz,false));clip.SetData(a,0);return clip;
        }
    }
}
