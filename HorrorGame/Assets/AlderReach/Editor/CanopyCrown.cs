using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using static Alder.WoodInventory;

namespace Alder
{
    // Shared mesh library. The close and middle crowns are produced from the
    // same woody skeleton and seed, including missing and storm-torn branches.
    internal sealed partial class WoodMeshes
    {
        Material spray,alderBark,wetWood,scar,lichenGrey;
        static Rect LeafUV(int kind)=>new Rect(.002f+(kind%2)*.5f,.002f+(kind/2)*.5f,.496f,.496f);
        Material SprayMaterial()
        {
            var atlas=new Texture2D(CanopyLeaves.Size,CanopyLeaves.Size,TextureFormat.RGBA32,true,false){
                name="November • leaf, seed and needle sprays",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,anisoLevel=4};
            sprayBytes=new CanopyLeaves().Raster();atlas.SetPixelData(sprayBytes,0);
            PreserveOpacity(atlas,1.46f);Save(atlas);
            var m=new Material(M("ffffff","twig",.432f)){
                name="Canopy • windward spray and winter catkins",enableInstancing=true};
            m.SetColor("_BaseColor",C("c4c7b5"));m.SetTexture("_BaseColorMap",atlas);
            m.SetFloat("_AlphaCutoff",.315f);m.SetFloat("_Smoothness",.495f);
            m.SetFloat("_DoubleSidedNormalMode",1);
            HDMaterial.ValidateMaterial(m);Save(m);
            return m;
        }

        // Rebuild the existing conifers with their previous trunk dimensions,
        // irregular drooping secondary fans, fewer needleless holes at middle
        // distances, and compatible three-plane crowns through distant haze.
        internal void Enrich(WoodInventory bank)
        {
            models.AddRange(bank.models);
            var species=new List<Specimen>(bank.trees);
            if(species.Count!=6)throw new InvalidOperationException("Canopy needs the first timber survey. Found "+species.Count+" species.");
            bark=M("584a3d","bark",.523f);groove=M("3b3932","bark",.626f);
            burl=M("634e3d","bark",.574f);lichen=M("565c35","grass",.51f);
            heart=M("967b4b","wood",.47f);fern=M("adbd95","fern",.487f);
            alderBark=M("81796d","bark",.59f);wetWood=M("57483b","bark",.68f);
            scar=M("897462","wood",.386f);lichenGrey=M("76775c","rock",.55f);
            spray=SprayMaterial();
            for(int k=0;k<5;k++){
                twig=M(new[]{"94ab97","93ab96","839e8a","97ad90","a9ae83"}[k],"twig",.39f);
                var s=species[k];
                for(int lod=0;lod<2;lod++){
                    dice=new System.Random(1118+k*751);Tree(k,lod);
                    UnderBoughs(k,lod);
                    int id=lod==0?s.mature:s.young;
                    int created=Finish(models[id].mesh.name+" • rain fringe",true);
                    models[id]=models[created];models.RemoveAt(created);
                }
            }
            string[] names={"Red alder • open crown","Vine maple • rust and amber","Riparian alder • catkin and snag",
                "Mountain hemlock • downturned sprays","Sitka spruce • wind-flagged","Western hemlock • young skirts"};
            for(int k=0;k<names.Length;k++){
                float radius=k==0?.294f:k==1?.392f:k==2?.223f:k==3?.349f:k==4?.386f:.427f;
                int BuildTree(int lod){
                    dice=new System.Random(891341+2413*k);
                    if(k<3)Forked(k,lod,radius);else Pacific(k,lod,radius);
                    return Finish(names[k]+" / "+lod,lod<2);
                }
                species.Add(new Specimen{mature=BuildTree(0),young=BuildTree(1),distant=-1,radius=radius});
            }
            Backdrop(species);
            bank.trees=species.ToArray();bank.models=models.ToArray();
        }

        void UnderBoughs(int type,int lod)
        {
            dice=new System.Random(4141+type*73);
            int count=type==4?85:type==2?96:109;
            float bottom=type==1?.293f:type==2?.224f:type==4?.24f:.194f;
            var lean=Dir(type*2.3f)*(type==4?1.32f:.42f);
            for(int i=0;i<count;i++){
                float t=Lerp(bottom,.997f,(i+R(-.32f,.32f))/count);
                float theta=i*2.399963f+R(-.21f,.21f);
                var dir=Dir(theta);var side=Vector3.Cross(dir,up);
                float length=(type==1?4.16f:type==4?2.88f:3.91f)*Pow(1-t,.72f)*R(.72f,1.26f)+.28f;
                float droop=R(.01f,.29f)+(type==2?.16f:type==0?.071f:0);
                var root=up*(20*t)+lean*(t*t)+Dir(9*t+type)*(.08f*t);
                var tip=root+dir*length+side*R(-.11f,.09f)*length+up*length*(-droop+Lerp(.016f,.31f,t*t));
                if(i%4==1||t>.91f)continue;
                var state=dice;dice=new System.Random(2669+1523*type+i*7);
                var axis=Vector3.LerpUnclamped(root,tip,.131f);
                var end=tip+dir*length*R(-.08f,.18f)-up*length*R(.01f,.14f);
                var wide=(side*R(.23f,.39f)+up*R(-.236f,.276f))*length;
                Leaf(axis,end,wide,-up*.148f*length,spray,lod==0?3:2,LeafUV(0),lod==0);
                if(lod==0&&i%3==0){
                    float sign=i%2==0?1:-1;
                    var a=Vector3.Lerp(root,tip,.6f)-up*(length*.072f);
                    var b=a+dir*length*.356f+side*length*.19f*sign-up*length*R(.19f,.34f);
                    Leaf(a,b,side*length*.145f,-dir*.05f*length,spray,2,LeafUV(0),true);
                }
                dice=state;
            }
        }

        static Vector3 Curve(Vector3 a,Vector3 m,Vector3 b,float t)
        {
            float u=1-t;
            return a*(u*u)+m*(2*t*u)+b*(t*t);
        }

        void BaseRoots(float radius,Material wood,bool near)
        {
            if(!near)return;
            var save=dice;
            Roots(radius,wood);
            for(int n=0;n<14;n++){
                float angle=n*2.39996f;
                float h=R(.19f,2.98f);
                var d=Dir(angle);var side=Vector3.Cross(d,up);
                float r=radius*(h<.57f?1.34f:h<1?1.11f:1-h*.031f);
                var p=d*r+up*h;
                float w=R(.012f,.036f);
                var low=p+side*w+up*R(.066f,.25f);
                var high=p-side*(w*.37f)+up*R(.41f,1.1f);
                Tube(new[]{p,low,high},new[]{.004f,w,.002f},n%3==0?lichenGrey:groove,4,.224f);
            }
            dice=save;
        }

        void Forked(int k,int lod,float radius)
        {
            bool near=lod==0;
            bool maple=k==1,leaning=k==2;
            var wood=maple?wetWood:alderBark;
            var drift=Dir(1.49f*k+2.61f)*(leaning?2.78f:maple?1.61f:.921f);
            float stem=maple?2.32f:leaning?6.68f:4.38f;
            var junction=up*stem+drift*.069f;
            var p=new[]{-up*1.36f,up*.11f,up*.74f+Dir(2.31f*k)*.056f,junction};
            Tube(p,new[]{radius*1.39f,radius*1.49f,radius*1.1f,radius*.82f},wood,near?15:7,
                .112f,false,near?groove:null);
            BaseRoots(radius,wood,near);
            int forks=maple?6:leaning?3:4;
            for(int i=0;i<forks;i++){
                dice=new System.Random(27469+9373*k+251*i);
                float a=i*2.39996f+R(-.41f,.34f);
                var d=Dir(a);var side=Vector3.Cross(d,up);
                float reach=i==0?1.45f:R(2.45f,maple?6.93f:4.85f);
                var tip=d*reach+up*(i==0?19.8f:R(maple?10.9f:13.1f,19.22f))+drift;
                var elbow=junction+(tip-junction)*.49f+d*(reach*.361f)+side*R(-1.58f,1.58f);
                Vector3 Main(float t)=>Curve(junction,elbow,tip,t)+side*(Sin(t*9)*.089f);
                float shaft=radius*(i==0?.74f:maple?.48f:.46f);
                var trunk=new List<Vector3>();var sizes=new List<float>();
                int nodes=near?9:5;
                for(int j=0;j<=nodes;j++){
                    float u=j/(float)nodes;trunk.Add(Main(u));sizes.Add(Lerp(shaft,.011f,u));
                }
                Tube(trunk.ToArray(),sizes.ToArray(),wood,near?9:5,.097f,false,near?groove:null);
                int stems=leaning?14:maple?10:12;
                for(int j=0;j<stems;j++){
                    // Separate streams keep every branch rooted on the same
                    // stem even when the preceding branches change detail.
                    dice=new System.Random(1729+7319*k+1369*i+97*j);
                    float t=Lerp(.106f,.989f,(j+R(.23f,.94f))/stems);
                    float angle=a+j*2.3999f+R(-.47f,.47f);
                    var dir=Dir(angle);var cross=Vector3.Cross(dir,up);
                    var from=Main(t);
                    float width=R(1.18f,maple?4.22f:3.47f)*(1.21f-t*.64f);
                    var branch=dir*width+up*width*R(-.21f,.96f)+drift*.27f;
                    var to=from+branch;
                    var bend=from+branch*.59f-up*R(.18f,.57f)+cross*R(-.38f,.38f);
                    int variant=leaning?3:maple?2:1;
                    bool bare=leaning?R(0,1)<.57f:R(0,1)<.156f;
                    if(bare)variant=3;
                    float thickness=Lerp(.073f,.024f,t)*(maple?1.17f:.91f);
                    Tube(new[]{from,Curve(from,bend,to,.5f),to},new[]{thickness,.026f,.005f},wood,near?5:3);
                    int shoots=near?7:3;
                    for(int l=0;l<shoots;l++){
                        float u=.173f+l*(.764f/(shoots-1));
                        int sign=l%2==0?-1:1;
                        var q=Curve(from,bend,to,u);
                        var extension=(dir*R(.32f,.94f)+side*.12f+cross*R(.393f,.742f)*sign+up*R(-.21f,.954f)).normalized;
                        float length=R(.62f,1.67f)*(maple?1.41f:1f);
                        if(!near)length*=1.27f;
                        var end=q+extension*length;
                        var flare=Vector3.Cross(extension,up).normalized;
                        if(near){
                            var jnt=q+extension*(length*.55f)+Jitter(.081f);
                            Tube(new[]{q,jnt,end},new[]{.025f,.011f,.003f},wetWood,3);
                            var off=jnt+extension*length*.41f+flare*length*.42f*sign+up*.14f;
                            Leaf(jnt,off,(flare+up*.44f)*(.274f*length),-up*.097f,spray,2,LeafUV(variant));
                        }
                        float c=near?.416f:.56f;
                        var span=(flare*c+up*R(-.31f,.39f))*length;
                        Leaf(q,end,span,-up*.134f*length,spray,near?3:2,LeafUV(variant),near);
                    }
                }
                var fan=side*1.024f+up*.23f;
                Leaf(Main(.914f),tip+up*.72f,fan,up*.31f,spray,near?3:1,LeafUV(leaning?3:maple?2:1),near);
            }
        }

        void Pacific(int k,int lod,float radius)
        {
            bool near=lod==0,wind=k==4,sapling=k==5;
            var wood=wind?burl:bark;
            var lean=Dir(k*1.742f)*(wind?2.169f:sapling?1.123f:.734f);
            Vector3 Axis(float t)=>up*(20*t)+lean*(t*t)+Dir(t*8+k)*(.146f*t);
            {
                var trunk=new List<Vector3>();var sizes=new List<float>();
                foreach(float h in new[]{-1.44f,.092f,.597f,1.42f,3.66f,6.15f,9.4f,12.7f,15.2f,18.97f,20f}){
                    trunk.Add(Axis(h/20));
                    sizes.Add(radius*(h<.27f?1.55f:h<.9f?1.19f:h<1.76f?.99f:Max(.058f,1-h*.0477f)));
                }
                Tube(trunk.ToArray(),sizes.ToArray(),wood,near?16:7,.14f,false,near?groove:null);
            }
            BaseRoots(radius,wood,near);
            int tiers=wind?16:sapling?18:19;
            float low=wind?.29f:sapling?.079f:.151f;
            for(int level=0;level<tiers;level++){
                int rays=wind?6:sapling?5:7;
                for(int b=0;b<rays;b++){
                    dice=new System.Random(17401+k*1349+level*23+b);
                    float t=Lerp(low,.986f,(level+R(.014f,.94f))/tiers);
                    float theta=level*.763f+b*PI*2/rays+R(-.33f,.339f);
                    var d=Dir(theta);var side=Vector3.Cross(d,up);
                    float sidewind=wind?Lerp(.35f,1.12f,.5f+.5f*Vector3.Dot(lean.normalized,d)):1f;
                    float length=(sapling?5.39f:wind?5.02f:4.51f)*Pow(1-t,.67f)*R(.69f,1.19f)*sidewind+.196f;
                    float fall=R(.067f,.27f)+(wind?.014f:sapling?.043f:.14f);
                    var root=Axis(t);
                    var elbow=root+d*length*.55f-up*length*fall*1.26f;
                    var point=root+d*length+side*length*R(-.13f,.131f)-up*length*(fall-t*t*.264f)+lean*length*(wind?.127f:.029f);
                    bool broken=R(0,1)<(wind?.206f:.089f);
                    var wing=side*R(.22f,.4f)*length+up*(length*R(-.24f,.286f));

                    float thick=radius*(.131f-.073f*t);
                    if(broken){
                        if(near)Tube(new[]{root,Vector3.Lerp(root,elbow,.53f)},new[]{thick,.017f},wood,5,.127f,true);
                        continue;
                    }
                    if(near||b%3==0)
                        Tube(new[]{root,Curve(root,elbow,point,.54f),point},new[]{thick,.021f,.008f},wood,near?5:3);
                    Leaf(root,point+d*(length*.13f),wing,-up*length*fall*.6f,spray,near?3:2,LeafUV(0),near);
                    int sprays=near?6:2;
                    for(int s=0;s<sprays;s++){
                        int sign=s%2==1?1:-1;
                        float u=near?.172f+s*.134f:.364f+s*.092f;
                        var q=Curve(root,elbow,point,u);
                        float reach=length*R(.237f,.419f)*(1-u*.34f)*(near?1:1.32f);
                        var aim=d*.69f+side*(sign*R(.51f,.91f))-up*R(.21f,wind?.47f:.97f);
                        var end=q+aim*reach;
                        var fan=Vector3.Cross(aim.normalized,up).normalized;
                        var w=(fan*.428f+up*R(-.29f,.31f))*reach;
                        Leaf(q,end,w,-up*(reach*.067f),spray,near?2:1,LeafUV(0),near&&s%2==1);
                        if(near&&s%2==0){
                            var tip=Vector3.Lerp(q,end,.51f);
                            Leaf(tip,end-up*(reach*.35f),fan*(reach*.233f),-up*(reach*.07f),spray,2,LeafUV(0));
                        }
                    }
                }
            }
            if(near)for(int i=0;i<13;i++){
                var p=Axis(R(.044f,low+.08f));
                var b=p+Dir(i*2.4f)*R(.32f,1.14f)-up*R(.01f,.38f);
                Tube(new[]{p,b},new[]{R(.038f,.077f),.019f},groove,6,.19f,true);
                if(i%3==1)Shoot(Vector3.Lerp(p,b,.64f),b+Jitter(.18f),.021f,.004f,scar,3);
            }
        }
    }
}
