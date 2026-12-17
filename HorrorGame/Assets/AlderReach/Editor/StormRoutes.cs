using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using System.Collections.Generic;
using System.Linq;
using static Alder.Kit;
using static Alder.Builder;
using static Alder.Landscape;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class StormRoutes
    {
        sealed class Surfaces
        {
            public readonly Material macadam, trail, grit, stripe, edge;
            public Surfaces()
            {
                var oil=M("494743","asphalt",.715f);
                var black=M("434346","asphalt",.965f);
                black.SetFloat("_SmoothnessRemapMin",.927f);
                black.SetFloat("_NormalScale",.066f);
                oil.SetFloat("_NormalScale",.6f);
                var aggregate=M("695e50","gravel",.61f);
                var duff=M("4e4339","dirt",.615f);
                var earth=M("6c573f","dirt",.52f);
                var wet=M("42382c","dirt",.92f);
                wet.SetFloat("_SmoothnessRemapMin",.805f);
                wet.SetFloat("_NormalScale",.115f);
                var seam=M("474933","grass",.423f);
                macadam=BanksBuilder.Layered("Rain • rolled asphalt, depressions, hard shoulder",oil,black,aggregate,duff);
                grit=BanksBuilder.Layered("Rain • limestone screenings and ruts",aggregate,wet,duff,seam);
                trail=BanksBuilder.Layered("Rain • duff, mud and bracken",earth,wet,aggregate,seam);
                stripe=M("b38845","paint",.612f);
                edge=M("817e73","paint",.538f);
            }
        }

        static float N(float x,float z)=>PerlinNoise(x+1431.92f,z+724.63f);
        static float T(float a,float b,float x)=>SmoothStep(0,1,InverseLerp(a,b,x));
        static bool InTown(float z)=>z>=-115&&z<=309;
        static bool AtJunction(float z)=>Abs(z+77)<3.2f||Abs(z+31)<3.2f||Abs(z-432)<3.8f||Abs(z+286)<4.3f||Abs(z-498)<2.5f||Abs(z-589)<2.9f;

        static void Streets(Transform root)
        {
            // Keep the existing site geography. Replace the old painted boxes with
            // independent walks, drop kerbs, and surface courses on the same datum.
            var old=GameObject.Find("Alder Valley").transform.Find("River Road");
            if(!old)throw new InvalidOperationException("The original road datum is missing.");
            old.gameObject.SetActive(false);
            var curb=M("827e76","concrete",.55f);
            var slab=M("80796e","concrete",.582f);
            var joint=M("47433e","gravel",.59f);
            var gutter=M("48484a","asphalt",.85f);
            var stone=M("72726a","concrete",.68f);
            var stripe=M("aca597","paint",.69f);
            Group("Main street  /  apron, kerbs and gutter pans");
            foreach(var span in new[]{(-115f,170f),(270f,309f)})
            for(int side=-1;side<=1;side+=2){
                var knots=new List<float>{span.Item1,span.Item2};
                for(float z=span.Item1+2.5f;z<span.Item2-.10f;z+=2.5f)knots.Add(z);
                if(span.Item1<0)foreach(int z in new[]{-77,-31}) {
                    knots.RemoveAll(k=>Abs(k-z)<4.75f);
                    foreach(float v in new[]{-4.2f,-2.9f,2.9f,4.2f})knots.Add(v+z);
                }
                knots.Sort();
                for(int i=1;i<knots.Count;i++){
                    float a=knots[i-1],b=knots[i],mid=(a+b)*.5f,len=b-a;
                    if(Abs(mid+77)<2.9f||Abs(mid+31)<2.9f)continue;
                    float Ramp(float z)=>Min(T(2.89f,4.18f,Abs(z+77)),T(2.89f,4.18f,Abs(z+31)));
                    float h1=.027f+.113f*Ramp(a),h2=.027f+.113f*Ramp(b);
                    float h=(h1+h2)*.5f;
                    var pitch=V(-Atan2(h2-h1,len)*Rad2Deg,0,0);
                    Box(V(6.00f*side,h-.162f,mid),V(3,.288f,len),joint,pitch);
                    Box(V(6.09f*side,h-.022f,mid),V(2.81f,.044f,len-.012f),i%7==0?stone:slab,pitch);
                    Box(V(4.59f*side,h-.061f,mid),V(.175f,.132f,len-.018f),curb,pitch);
                    Box(V(4.386f*side,-.038f,mid),V(.225f,.079f,len-.005f),gutter);
                }
                if(span.Item1<0)foreach(int z in new[]{-77,-31})
                    for(int q=-3;q<=3;q++)Box(V(side*6.015f,.030f,z+q*.686f),V(2.64f,.006f,.292f),stripe);
            }
            Flush();
        }

        static void Roadway(Way way,Surfaces mats)
        {
            var points=way.points;
            bool main=way.bed==Bed.Highway;
            bool street=way.bed==Bed.Lane||way.bed==Bed.Spine;
            bool tar=main||street||way.bed==Bed.Paved;
            bool path=way.bed==Bed.Forest;
            bool ranger=way.name=="Ranger bend";
            float w=way.width;
            var sample=new List<Vector3>();
            for(int i=1;i<points.Count;i++){
                var a=points[i-1];var b=points[i];
                int n=CeilToInt(Vector3.Distance(a,b)/(path?.68f:.90f));
                for(int j=0;j<n;j++)sample.Add(Vector3.Lerp(a,b,j/(float)n));
            }
            sample.Add(points[points.Count-1]);
            var bands=new List<float>();
            float apron=street?.46f:path?.73f:1.14f;
            bands.Add(-w-apron);bands.Add(-w-apron*.57f);bands.Add(-w-.10f);
            int cross=CeilToInt(w*2/.52f);
            for(int i=0;i<=cross;i++)bands.Add(Lerp(-w,w,i/(float)cross));
            bands.Add(w+.10f);bands.Add(w+apron*.57f);bands.Add(w+apron);
            int count=bands.Count,total=count*sample.Count;
            var xyz=new Vector3[total];var uv=new Vector2[total];var blend=new Color32[total];
            var idx=new List<int>(6*total);
            var sideVectors=new Vector3[sample.Count];var markY=new float[sample.Count];
            for(int j=0;j<sample.Count;j++){
                var at=sample[j];var tangent=(sample[Min(j+1,sample.Count-1)]-sample[Max(j-1,0)]);
                var side=Vector3.Cross(Vector3.up,tangent).normalized;
                if(ranger)side=Quaternion.Euler(0,headings[9],0)*Vector3.right;
                if(main&&InTown(at.z))side=Vector3.right;
                if(ranger||way.name=="Forest service road"||way.name=="South approach"){
                    bool south=ranger?j<sample.Count/2:way.name=="South approach";
                    bool first=south;
                    float distance=Vector3.Distance(at,sample[first?0:sample.Count-1]);
                    var branch=Ways.First(x=>x.name==(south?"South approach":"Forest service road")).points;
                    var bend=Ways.First(x=>x.name=="Ranger bend").points;
                    Vector3 local=south?bend[1]-bend[0]:bend[bend.Count-1]-bend[bend.Count-2];
                    Vector3 direction=south?branch[1]-branch[0]:branch[branch.Count-1]-branch[branch.Count-2];
                    var join=Vector3.Cross(Vector3.up,local.normalized-direction.normalized).normalized;
                    side=Vector3.Slerp(ranger?join:-join,side,T(0,7,distance));
                }
                sideVectors[j]=side;
                float intoMain=main||street||ranger?0:T(6.3f,4.5f,Abs(at.x-MainX(at.z)));
                float crown=street||ranger?0:main?.021f*Max(T(-115,-137,at.z),T(309,332,at.z)):tar?.021f:.015f;
                if(way.bed==Bed.Lane&&(Abs(at.z+77)<1||Abs(at.z+31)<1))w=Lerp(2.9f,2.5f,T(7,25,Abs(at.x)));
                if(ranger)w=Lerp(3.85f,4,T(0,7,Min(Vector3.Distance(at,sample[0]),Vector3.Distance(at,sample[sample.Count-1]))));
                markY[j]=at.y+crown+.006f-intoMain*.083f;
                for(int i=0;i<count;i++){
                    int k=j*count+i;
                    float distance=bands[i];
                    if(w!=way.width)distance*=w/way.width;
                    float across=Abs(distance)/w;
                    float variation=(N(at.x*.53f+Sign(distance)*16,at.z*.51f)-.5f);
                    float offset=(ranger||way.bed==Bed.Paved?0:variation)*Pow(Min(across,1),2)*(street?.06f:path?.46f:main&&InTown(at.z)?0:.19f);
                    var p=at+side*(distance+Sign(distance)*offset);
                    float alongEdge=Abs(distance)-w;
                    float grass=T(0,apron,alongEdge);
                    float rut=tar?0:(.007f+.009f*N(p.z*1.7f,p.x*.6f))*T(.4f,.07f,Abs(across-.49f));
                    float shoulder=Lerp(0,.20f,grass);
                    if(main&&InTown(at.z))shoulder=Max(shoulder,.22f*T(0,.21f,alongEdge));
                    // Intersections are inset under one continuous running surface.
                    if(street&&alongEdge>0)shoulder=Max(shoulder,.155f*T(0,.29f,alongEdge));
                    if(way.bed==Bed.Spine){
                        float nearest=Abs(Repeat(p.z-15+23,46)-23);
                        if(nearest<2.51f)shoulder=Max(shoulder,.018f);
                    }
                    p.y+=crown*(1-Min(1,across*across))-shoulder-rut-intoMain*.083f;
                    if(!tar)p.y+=(N(p.x*2.7f,p.z*2.7f)-.5f)*.022f;
                    float mottling=N(.193f*p.x,.162f*p.z);
                    float bump=N(.932f*p.x,1.1f*p.z);
                    float pools=T(.445f,.629f,mottling*.56f+bump*.18f+N(p.z*.61f,p.x*.46f)*.26f+rut*3);
                    float torn=T(-.26f,.26f,alongEdge+variation*.43f);
                    var dye=tar?new Color(pools*.96f*(1-torn),torn*(1-grass),grass,1):
                        new Color(pools*.82f*(1-torn),(.22f+.32f*bump)*(1-grass)*(1-pools*.75f),T(-.18f,.65f,alongEdge+variation*.74f)*.85f,1);
                    if(main&&InTown(at.z))dye=new Color(pools*.90f+.045f,0,0,1);
                    xyz[k]=p;blend[k]=dye;
                    uv[k]=new Vector2(p.x*.281f+p.z*.072f+.066f*mottling,p.z*.281f-p.x*.072f+.08f*mottling);
                    if(i==0||j==0)continue;
                    idx.Add(k-count-1);idx.Add(k-1);idx.Add(k);idx.Add(k);idx.Add(k-count);idx.Add(k-count-1);
                }
            }
            var mesh=new Mesh{name=way.name+" • wearing course",indexFormat=total>65534?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.SetVertices(xyz);mesh.SetUVs(0,uv);mesh.SetColors(blend);mesh.SetTriangles(idx,0);mesh.RecalculateNormals();mesh.RecalculateTangents();Save(mesh);
            var obj=new GameObject(mesh.name);obj.transform.SetParent(Kit.parent,false);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=tar?mats.macadam:path?mats.trail:mats.grit;
            obj.AddComponent<MeshCollider>().sharedMesh=mesh;
            if(!tar||street)return;
            Group(way.name+" • worn thermoplastic");
            for (int j=1;j<sample.Count;j++){
                Vector3 a=sample[j-1],b=sample[j];a.y=markY[j-1];b.y=markY[j];
                if((!main&&!ranger&&Abs(a.x-MainX(a.z))<5.6f)||main&&(a.z>705||a.z< -525))continue;
                foreach(float shift in new[]{-.114f,.114f,-w+.29f,w-.29f}){
                    bool rim=Abs(shift)>.5f;
                    if(rim&&main&&AtJunction(a.z))continue;
                    if(!rim&&N(a.x*.69f+shift*26,a.z*.73f)<.104f)continue;
                    float width=.051f*(.86f+.16f*N(a.z*2,a.x*.7f));
                    var e=sideVectors[j-1];var f=sideVectors[j];
                    if(rim){
                        a.y=sample[j-1].y+.005f;b.y=sample[j].y+.005f;
                    }
                    Panel(a+e*(shift-width),b+f*(shift-width),b+f*(shift+width),a+e*(shift+width),rim?mats.edge:mats.stripe,j*.16f,shift,.17f,.089f);
                }
            }
            Flush(false);
        }

        public static void Build(Transform root)
        {
            Prepare();
            Streets(root);
            var ranger=GameObject.Find("Alder Valley").transform.Find("Ranger bend");
            if(!ranger)throw new InvalidOperationException("Missing ranger road");
            // The first 72 slices are the old roadway. Retain the lamp standards and verges.
            var filter=ranger.GetComponent<MeshFilter>();
            var mod=Object.Instantiate(filter.sharedMesh);
            int begin=72*(4+4*24);
            for(int i=0;i<mod.subMeshCount;i++)mod.SetTriangles(mod.GetTriangles(i).Where(index=>index>=begin).ToArray(),i);
            mod.name="Ranger bend • retained fixtures";Save(mod);filter.sharedMesh=mod;
            if(ranger.TryGetComponent<MeshCollider>(out var mc))mc.sharedMesh=mod;
            var surfaces=new Surfaces();
            foreach(var way in Ways)Roadway(way,surfaces);
            Status("Paved and graded "+Ways.Count+" road sections including the two bridge landings.");
        }
    }
}