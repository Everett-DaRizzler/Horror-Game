using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Karst.FinishType;

namespace Alder
{
    public sealed partial class Karst
    {

        // Near the shaft and broken pressure pipes the drips and ripples share
        // an impact clock. The shader is also used on the chapter-one eaves.
        sealed class Drips
        {
            const int Count=28,Segments=32;
            readonly Vector3[] vertices=new Vector3[Count*(4+2*Segments)];
            readonly Vector2[] coords=new Vector2[Count*(4+2*Segments)];
            readonly Vector3[] targets=new Vector3[Count];
            readonly Vector3[] radial=new Vector3[Segments];
            readonly Vector4[] harmonics=new Vector4[Segments];
            readonly Vector4[] lamps=new Vector4[4];
            readonly Mesh mesh;
            readonly Material glint,wave;
            readonly bool well;
            public Drips(Karst cave,Transform group,Vector3 centre,Shader shader)
            {
                well=centre.z==0;
                glint=new Material(shader){hideFlags=HideFlags.DontSave};
                wave=new Material(shader){hideFlags=HideFlags.DontSave};
                cave.owned.Add(glint);cave.owned.Add(wave);
                wave.SetFloat("_Wave",1);
                mesh=new Mesh{name="Water threads and catch rings",hideFlags=HideFlags.DontSave};
                cave.owned.Add(mesh);
                mesh.MarkDynamic();
                for(int i=0;i<Segments;i++){
                    float a=i*(2*PI/Segments);
                    radial[i]=V(Cos(a),0,Sin(a));
                    harmonics[i]=new Vector4(Sin(a*5),Cos(a*5),Sin(a*9),Cos(a*9));
                }
                var streaks=new int[Count*6];var rings=new int[Count*Segments*6];
                for(int i=0;i<Count;i++){
                    int n=i*4;
                    int m=i*6;
                    float lane=(i%8)*.125f;
                    coords[n]=new Vector2(lane,2);coords[n+1]=new Vector2(lane+.125f,2);
                    coords[n+2]=new Vector2(lane+.125f,3);coords[n+3]=new Vector2(lane,3);
                    streaks[m]=n;streaks[m+1]=n+1;streaks[m+2]=n+2;
                    streaks[m+3]=n+2;streaks[m+4]=n+3;streaks[m+5]=n;
                    float a=i*2.39996f,r=2.21f+(i%5==0?i*.247f:i*.078f);
                    targets[i]=centre+(well?V(r*Cos(a),0,r*Sin(a)):
                        V(i%2==0?-2.57f:2.57f,0,10.54f*Sin(a)));
                    for(int s=0;s<Segments;s++){
                        int index=(i*Segments+s)*6;
                        int v=Count*4+(i*Segments+s)*2;
                        int next=s==Segments-1?v-2*(Segments-1):v+2;
                        rings[index]=v;rings[index+1]=v+1;rings[index+2]=next+1;
                        rings[index+3]=next+1;rings[index+4]=next;rings[index+5]=v;
                    }
                }
                mesh.vertices=vertices;mesh.uv=coords;mesh.subMeshCount=2;
                mesh.SetTriangles(streaks,0,false);mesh.SetTriangles(rings,1,false);
                mesh.bounds=new Bounds(centre+Y*7,V(34,35,39));
                var obj=Child(group,"Seepage   /   falling water").gameObject;
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                var rd=obj.AddComponent<MeshRenderer>();
                rd.sharedMaterials=new[]{glint,wave};
                rd.shadowCastingMode=ShadowCastingMode.Off;rd.receiveShadows=false;
                rd.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
                rd.lightProbeUsage=LightProbeUsage.Off;
                for(int i=0;i<4;i++){
                    var w=cave.transform.TransformPoint(centre+V((i%2)*4-2,3,(i/2)*9-4));
                    lamps[i]=new Vector4(w.x,w.y,w.z,.052f);
                }
                foreach(var material in new[]{glint,wave}){
                    material.SetVectorArray("_Street",lamps);
                    material.SetFloat("_Night",.64f);
                }
            }
            public void Tick(float now,Camera eye)
            {
                var camera=eye.transform;
                var w=camera.position;var axis=camera.forward;
                var owner=eye.GetComponent<AlderGame>();
                bool lit=owner&&owner.Local&&owner.Local.BeamOn;
                var bezel=new Vector4(w.x,w.y,w.z,lit?.36f:0);
                var beam=new Vector4(axis.x,axis.y,axis.z,.71f);
                glint.SetVector("_Bezel",bezel);glint.SetVector("_Beam",beam);
                wave.SetVector("_Bezel",bezel);wave.SetVector("_Beam",beam);
                Vector3 side=camera.right*.009f;
                float ca=Cos(now)*.058f,sa=Sin(now)*.058f;
                for(int i=0;i<Count;i++){
                    var p=targets[i];float fall=well?2:1.44f;
                    float t=Repeat(now+i*.91972f,fall+1.33f+i*.018f);
                    int n=i*4;
                    float h=Min(fall,t);
                    var drop=p+Y*(4.905f*(fall*fall-h*h));
                    var tail=t<fall?Y*(.14f+1.9f*h*.036f):Vector3.zero;
                    vertices[n]=drop-side;vertices[n+1]=drop+side;
                    vertices[n+2]=drop+side+tail;vertices[n+3]=drop-side+tail;
                    float age=t<fall?1:Clamp01((t-fall)*1.17f);
                    float radius=.041f+.315f*age;
                    float d=.75f*now+i,sd=.137f*Sin(d),cd=.137f*Cos(d);
                    float blur=1-(1-age)*.71f;
                    for(int j=0;j<Segments;j++){
                        var vec=radial[j];
                        var basis=harmonics[j];
                        int index=4*Count+(i*Segments+j)*2;
                        float fragment=Clamp01(blur+cd*basis.x+sd*basis.y+ca*basis.w+sa*basis.z);
                        var rim=p+radius*(1+.064f*Sin(j*(6*PI/Segments)+i+age))*vec;
                        rim.y+=Surge.Chop(rim,now)+.009f;
                        vertices[index]=rim-.017f*vec;
                        vertices[index+1]=rim+.017f*vec;
                        float opacity=age>=1?1:fragment;
                        coords[index]=new Vector2(0,opacity);coords[index+1]=new Vector2(1,opacity);
                    }
                }
                mesh.SetVertices(vertices,0,vertices.Length,MeshUpdateFlags.DontRecalculateBounds);mesh.uv=coords;
            }
        }

        sealed class Surge
        {
            public Drips drips;
            public Mesh mesh;
            public Vector3[] sheet;
            public float z,level,next;
            Vector3 last;
            float disturbed=-3;
            public static float Chop(Vector3 p,float now){
                float a=Sin(3.66f*p.x+1.16f*p.z-now*2.1f);
                float b=Sin(.63f*p.x-2.74f*p.z-1.84f*now);
                return a*.014f+b*.018f+.006f*Sin(5.9f*p.z+a+now*3);
            }
            public void Tick(float now,Vector3 eye,Camera view)
            {
                if(now<next)return;
                float distance=Abs(eye.z-z);
                if(distance<32)drips?.Tick(now,view);
                next=now+(distance<27?1/24f:1/9f);
                // The camera is roughly .42 m above water when buoyancy wins.
                if(eye.y<level+1.76f&&eye.y>level&&now-disturbed>.76f&&(last-eye).sqrMagnitude>.072f)
                {
                    disturbed=now;last=eye;
                }
                float age=now-disturbed;
                for(int i=0;i<sheet.Length;i++)
                {
                    var p=sheet[i];
                    float r=0;
                    if(age<2.4f)
                    {
                        float dx=p.x-last.x,dz=p.z-last.z;
                        float w=Sqrt(dx*dx+dz*dz)-age*1.55f;
                        r=Cos(w*8)*Max(0,1-w*w)*.071f*(1-age/2.4f);
                    }
                    p.y=level+Chop(p,now)+r;
                    sheet[i]=p;
                }
                mesh.SetVertices(sheet,0,sheet.Length,MeshUpdateFlags.DontRecalculateBounds);
                mesh.RecalculateNormals(MeshUpdateFlags.DontRecalculateBounds);
            }
        }
        void Water(Transform group,Vector3 centre,float width,float length)
        {
            int cols=CeilToInt(width/.36f),rows=CeilToInt(length/.36f);
            var cut=new Cut();
            for(int j=0;j<=rows;j++)
            for(int i=0;i<=cols;i++)
            {
                float x=(i/(float)cols-.5f)*width,z=(j/(float)rows-.5f)*length;
                int index=cut.Add(centre+V(x,0,z),x*.46f,z*.46f);
                if(i>0&&j>0)cut.Quad(Tarn,index-cols-2,index-1,index,index-cols-1);
            }
            var water=Cast(group,cut,"Pressure ripples",false,false,true);
            var mesh=water.GetComponent<MeshFilter>().sharedMesh;
            mesh.bounds=new Bounds(centre,V(width,1,length));
            var shader=Resources.Load<Shader>("Downpour/Glints");
            var drips=shader&&shader.isSupported?new Drips(this,group,centre,shader):null;
            pools.Add(new Surge{mesh=mesh,sheet=cut.points.ToArray(),z=centre.z,level=centre.y,drips=drips});
        }

        struct Filament
        {
            public Light bulb;
            public float phase,power;
            public Vector3 position;
        }
        void Glow(Transform root,Vector3 origin,Color tint,float power,float radius,float phase=-1,bool shaft=false,bool fixture=false)
        {
            var bone=Child(root,shaft?"Shaft light":"Inspection pool");
            bone.localPosition=origin;
            var lamp=bone.gameObject.AddComponent<Light>();
            lamp.type=shaft?LightType.Spot:LightType.Point;
            if(shaft){bone.localRotation=Quaternion.Euler(90,0,0);lamp.spotAngle=21;lamp.innerSpotAngle=14;}
            lamp.color=tint;lamp.range=radius;lamp.shadows=LightShadows.None;
            lamp.lightUnit=LightUnit.Candela;lamp.intensity=power;
            var hd=bone.gameObject.AddComponent<HDAdditionalLightData>();
            // Let working lamps light the rock without turning the mist into
            // a bright veil. Keep the scattered shaft and mineral light separate.
            hd.affectSpecular=true;hd.volumetricDimmer=fixture?.15f:shaft?.31f:.32f;
            lamp.shapeRadius=fixture?.31f:shaft?.64f:.217f;
            lamps.Add(new Filament{bulb=lamp,position=origin,power=power,phase=phase});
        }
        static void Vapour(Transform root,Vector3 origin,Vector3 size,float density)
        {
            var bone=Child(root,"Suspended mineral mist");bone.localPosition=origin;
            var fog=bone.gameObject.AddComponent<LocalVolumetricFog>();
            var p=new LocalVolumetricFogArtistParameters(new Color(.66f,.79f,.83f),density,.23f){
                size=size,positiveFade=V(.28f,.43f,.39f),negativeFade=V(.28f,.42f,.31f),
                distanceFadeStart=52,distanceFadeEnd=76
            };
            fog.parameters=p;
        }

        void Cage(Cut cut,Transform root,Vector3 foot,bool cool,bool unsteady=false,bool dark=false,bool span=false)
        {
            var core=foot+2.18f*Y;
            cut.Pipe(Steel,foot-.41f*Y,core+.26f*Y,.051f);
            cut.Pipe(Rust,foot-.21f*Y,foot+.37f*Y,.092f);
            cut.Pipe(Ochre,foot+.41f*Y,foot+.69f*Y,.056f);
            cut.Pipe(Rust,core+.28f*Y,core+.28f*Y-.38f*Z,.05f);
            core-=Z*.32f;
            cut.Pipe(Pitch,core+.33f*Y,core+.119f*Y,.069f,13,.237f);
            cut.Pipe(Rust,core+.125f*Y,core+.095f*Y,.238f,13,.243f);
            cut.Pipe(dark?Coal:cool?Guide:Amber,core+.116f*Y,core-.125f*Y,.064f,12);
            cut.Pipe(Steel,foot+.351f*Y,foot+.39f*Y,.124f,10);
            cut.Pipe(Steel,core-.144f*Y,core-.165f*Y,.12f,12);
            for(int i=0;i<7;i++){
                float a=i*2*PI/7;
                var wire=core+.111f*(Cos(a)*X+Sin(a)*Z);
                cut.Pipe(Steel,wire-.14f*Y,wire+.148f*Y,.009f,5,-1,false);
            }
            // Most of the feeder cable has failed. Only the landing lamps
            // and a few maintenance pools survive between the amber pilots.
            if(!dark)Glow(root,core-.09f*Y,cool?new Color(.53f,.71f,.78f):new Color(1,.532f,.217f),
                span?4230:cool?3700:4810,span?13.75f:13,unsteady?1+Repeat(foot.z*.417f,17):-1,fixture:true);
        }
    }
}
