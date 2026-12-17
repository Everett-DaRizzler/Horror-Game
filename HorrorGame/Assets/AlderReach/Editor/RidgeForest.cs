using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.RidgeCourse;

namespace Alder
{
    public sealed partial class RidgeBuilder
    {
        // Columnar joints are separate solids. Their upper bevels carry wet
        // moss caps, with dark seams tapering down individual fractured faces.
        void Column(Geometry g, int seed, Vector3 foot,Vector3 outwards,float half,float depth,float height)
        {
            var tangent=V(outwards.z,0,-outwards.x);
            float spin=Hash(seed,32)*6.283185f;
            int sides=5+FloorToInt(2.93f*Hash(seed,158));
            float shear=(Hash(seed,213)-.5f)*half*.39f;
            float drop=Min(height*.16f,.29f);
            float lean=(Hash(seed,231)-.5f)*depth*.43f;
            float angle=(Hash(seed,83)-.5f)*.48f;
            Vector3 Crown(Vector3 p,float t) => foot+p+t*(Vector3.up*height+tangent*shear+outwards*lean);
            Vector3 Edge(int j,int ring){
                j%=sides;
                float a=spin+2*PI*(j+.23f*(Hash(seed,j+4)-.5f))/sides;
                float radius=.89f+.19f*Hash(seed,j+17);
                var p=(tangent*(half*Cos(a))+outwards*(depth*Sin(a)))*radius;
                if(ring==0)return Crown(p*1.128f,0);
                float h=.27f+.53f*Hash(seed,j+436);
                if(ring==1)return Crown(p*(.965f+.112f*Hash(seed,j+126)),h);
                float cap=angle*Cos(a)*Min(half,.82f)+drop*(Hash(seed,j+35)-.5f);
                if(ring==2)return Crown(p,1)+Vector3.up*(cap-drop);
                return Crown(p*(.69f+.195f*Hash(seed,j+28)),1)+Vector3.up*cap;
            }
            var top=Crown(Vector3.zero,1)+Vector3.up*(drop*.16f);
            int center=g.Put(top,.5f,.5f,Rock(.22f,.53f+.31f*Hash(seed,37),.092f));
            for(int k=0;k<sides;k++){
                int first=g.pos.Count;
                float groove=Hash(seed,93+k);
                float moss=Hash(seed,126+k);
                float gap=.82f+.27f*Hash(seed,144+k);
                for(int j=0;j<4;j++){
                    for(int b=0;b<2;b++){
                        var p=Edge(k+b,j);
                        float u=.27f*seed+(k+b)*gap*Max(half,depth)*.263f;
                        float v=Vector3.Dot(p-foot,Vector3.up)*.308f+.086f*b;
                        g.Put(p,u,v,Rock(.21f+.59f*groove,moss*(j<2?.07f:j==2?.29f:.86f),j==0?.31f:.053f));
                    }
                    int i=first+2*j;
                    if(j>0){g.Tri(i-2,i,i+1);g.Tri(i-2,i+1,i-1);}
                }
                var a=Edge(k+1,3);var b0=Edge(k,3);
                int tip=g.Put(a,.5f+(a.x-top.x)*.32f,.5f+(a.z-top.z)*.32f,Rock(.29f,moss*.92f,.043f));
                g.Put(b0,.5f+(b0.x-top.x)*.32f,.5f+(b0.z-top.z)*.32f,Rock(.14f,moss*.80f,.067f));
                g.Tri(center,tip,tip+1);
            }
            boulders++;
        }

        static void Tuft(Geometry g,Vector3 p,int seed)
        {
            for(int k=0;k<4;k++){
                float a=(k+Hash(seed,54))*.5f*PI;
                float r=.49f+.61f*Hash(seed,30+k);
                Vector3 ray=V(Cos(a),0,Sin(a));
                Vector3 reach=ray*(.56f*r)+Vector3.up*((.39f+.41f*Hash(seed,k))*r);
                Vector3 wing=V(-ray.z,0,ray.x)*(.46f*r);
                var q=p-Vector3.up*.17f;
                g.Card(q-wing*.39f,q+wing*.39f,q+reach+wing,q+reach-wing);
            }
        }
        void Outcrops(Geometry g,Geometry plants,int from,int to)
        {
            for(int i=from;i<to;i++){
                var s=course.sections[i];
                float pack=.129f+.147f*Band(i,201,633)+.115f*s.mouth;
                // Adjacent stacks share their prevailing joint direction, with
                // occasional broken talus outside the vertical faces.
                if(Hash(i,184)>pack)continue;
                var tangent=V(s.across.z,0,-s.across.x);
                int n=1+FloorToInt(2.985f*Hash(i,563));
                float reach=1.07f+Hash(i,2)*1.95f;
                float crown=.67f+.61f*Hash(i,18);
                for(int c=0;c<n;c++){
                    int r=i*7+c;
                    float side=c*(1.13f+Hash(r,25));
                    float dx=c==0?-1.46f*Hash(r,322):-.7f-3.6f*Hash(r,444);
                    Vector3 p=s.At(dx,0)+tangent*side;
                    float baseY=Terrain(p.x,p.z);
                    float width=reach*(.51f+.59f*Hash(r,391));
                    float length=width*(.62f+.34f*Hash(r,118));
                    float h=c==0?Clamp((s.high-baseY)*crown,1.15f,17):(.37f+Hash(r,12)*1.91f)*width;
                    if(c!=0)h=Min(h,Max(.4f,s.high-baseY-2.95f));
                    // The shell begins well below the measured terrain. Downhill
                    // corners do not expose an open base.
                    float burial=Max(1.58f,2.05f*width)+s.mouth*5.51f;
                    p.y=baseY-burial;
                    Column(g,r,p,s.across,width,length,h+burial);
                    if(Hash(r,545)>.66f&&s.mouth<.95f){
                        var q=p-s.across*(length*1.11f)-tangent*(width*.3f);
                        q.y=Terrain(q.x,q.z);
                        Tuft(plants,q,r);
                    }
                }
            }
        }

        // Root a distant stand exactly on the triangular surface of each shelf.
        // The same diagonal test is used to stitch the land mesh in Back().
        Vector3 ShelfPoint(int i,int j,float u,float v)
        {
            var a=course.Outer(i,j);
            var b=course.Outer(i,j+1);
            var c=course.Outer(i+FarStep,j);
            var d=course.Outer(i+FarStep,j+1);
            if((a-d).sqrMagnitude<(b-c).sqrMagnitude){
                if(u<v)return a*(1-v)+b*(v-u)+d*u;
                return a*(1-u)+c*(u-v)+d*v;
            }
            if(u+v<1)return a*(1-u-v)+c*u+b*v;
            return d*(u+v-1)+b*(1-u)+c*(1-v);
        }

        void Treeline(Geometry g,int from,int to)
        {
            // These are across the ravine, beyond the traversable crest. Inside
            // the crest all timber continues to use the playable WoodStand trees.
            int[] stands={4,6,7,11,14,15,19,20,23};
            for(int i=from;i<to;i+=FarStep){
                foreach(int row in stands){
                    int seed=i*31+row;
                    float envelope=Band(i,132,143+row)*.58f+Band(i,474,67+row)*.42f;
                    if(Hash(seed,638)>Clamp01(1.41f*envelope-.19f))continue;
                    int count=1+(Hash(seed,526)<.22f?1:0);
                    for(int j=0;j<count;j++){
                        int k=seed*3+j;
                        float h=10+Hash(k,418)*12.3f+envelope*6.0f;
                        float width=h*(.126f+.125f*Hash(k,223));
                        float u=Hash(k,609),v=Hash(k,84);
                        Vector3 p=ShelfPoint(i,row,u,v)-Vector3.up*h*.075f;
                        Vector3 q=p+V(Hash(k,42)*1.55f-.775f,h,Hash(k,211)-.5f);
                        float angle=Hash(k,365)*PI;
                        bool alt=Hash(k,55)<.45f;
                        for(int l=0;l<2;l++){
                            float a=angle+l*PI*.5f;
                            var w=V(Cos(a),0,Sin(a))*width;
                            g.Card(p-w,p+w,q+w,q-w,alt);
                        }
                        pines++;
                    }
                }
            }
        }

        void Cascades(Transform parent,int first,int last)
        {
            // A few catchments drain over the intermediate steps. These are
            // gravity-driven airborne droplets, separate from the playable river.
            int[] runs={204,556,1260,1716,2480,3384,4336,5036,5736,6316,7320};
            foreach(int col in runs){
                if(col<first||col>=last)continue;
                var lip=course.Outer(col,10);var below=course.Outer(col,9);
                Vector3 path=below-lip;
                float height=-path.y;
                if(height<15||height>80)continue;
                path.y=0;
                if(path.magnitude<.45f||path.magnitude>13)continue;
                float time=Sqrt(2*height/9.81f);
                Vector3 outward=path.normalized;
                var go=GroupAt(parent,"Ridge • rain-fed cascade").gameObject;
                go.SetActive(false);
                go.transform.position=lip+outward*.35f+Vector3.up*.62f;
                go.transform.rotation=Quaternion.LookRotation(outward,Vector3.up);
                var ps=go.AddComponent<ParticleSystem>();
                ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main=ps.main;
                main.loop=true;main.prewarm=true;main.playOnAwake=true;
                main.gravityModifier=1;
                main.maxParticles=152;
                main.duration=6;
                main.startLifetime=new ParticleSystem.MinMaxCurve(time*.92f,time*1.085f);
                main.startSpeed=new ParticleSystem.MinMaxCurve((path.magnitude+.85f)/time,(path.magnitude+2.8f)/time);
                main.startSize=new ParticleSystem.MinMaxCurve(.79f,1.91f);
                main.simulationSpace=ParticleSystemSimulationSpace.Local;
                main.cullingMode=ParticleSystemCullingMode.Pause;
                var shape=ps.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Box;
                shape.scale=V(1.22f,.44f,.43f);
                var em=ps.emission;em.enabled=true;em.rateOverTime=40;
                var renderer=ps.GetComponent<ParticleSystemRenderer>();
                renderer.sharedMaterial=runoff;
                renderer.renderMode=ParticleSystemRenderMode.Stretch;
                renderer.velocityScale=.23f;renderer.lengthScale=2.6f;
                renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
                renderer.lightProbeUsage=LightProbeUsage.Off;
                renderer.maxParticleSize=.035f;
                ps.useAutoRandomSeed=false;ps.randomSeed=(uint)(98751+col);
                go.SetActive(true);
                falls++;
            }
        }
    }
}
