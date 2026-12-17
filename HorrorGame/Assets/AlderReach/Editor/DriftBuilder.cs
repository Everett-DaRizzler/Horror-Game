using UnityEngine;
using UnityEngine.Rendering;
using System;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class DriftBuilder
    {
        public static void Build(Transform parent)
        {
            var shelf=new GameObject("Freshet / drift lines and strand wood").transform;
            shelf.SetParent(parent,false);
            var system=shelf.gameObject.AddComponent<BranchDrift>();
            system.channels=Object.FindObjectsByType<RiverFlow>();
            system.view=Object.FindAnyObjectByType<AlderWeather>().GetComponent<Camera>();
            const int count=13;
            system.wood=new Rigidbody[count];
            system.lengths=new float[count];system.thickness=new float[count];
            var skin=new[]{M("5b4737","bark",.86f),M("453a2e","bark",.9f),M("695446","bark",.772f)};
            var lichen=M("747054","rock",.78f);
            var heart=M("c69a61","wood",.609f);
            var sap=M("927451","wood",.81f);
            var old=M("392d24","bark",.742f);
            var tint=new[]{M("b76d21","paint",.78f),M("96431e","paint",.881f),M("b47936","paint",.825f)};
            var die=new System.Random(0x2f4c1b);
            float Rf(float a,float b)=>Lerp(a,b,(float)die.NextDouble());
            for(int k=0;k<count;k++){
                int variant=k%4;
                float length=Rf(.59f,1.27f)*(variant==2?.51f:1);
                float radius=Rf(.036f,.055f)*(variant==2?.56f:1);
                Group("Runoff / "+new[]{"split alder","cedar fork","windrow","beaver cut"}[variant]+" "+k);
                var bark=skin[k%skin.Length];
                int divisions=5+k%3;
                float angle=Rf(-.8f,.8f);
                Vector3 Axis(float t)=>V(radius*Cos(3.71f*t+angle)*.51f,radius*Sin(6.17f*t+angle)*.53f,(t-.5f)*length);
                void Shoot(Vector3 a,Vector3 b,float size,int tier){
                    Cone(a,b,size,size*.53f,bark,7);
                    Vector3 along=(b-a).normalized;
                    Cone(b,b+along*.007f,size*.53f,size*.257f,sap,7);
                    if(tier<1)return;
                    for(int j=0;j<2;j++){
                        float t=Rf(.38f,.82f);
                        var q=a+(b-a)*t;
                        var v=Quaternion.Euler(Rf(25,53)*(j==1?-1:1),Rf(-57,68),Rf(-48,53))*along;
                        var p=q+v*Rf(.055f,.172f);
                        Shoot(q,p,size*.424f,tier-1);
                        if(k%3!=0||tier>1)continue;
                        var wide=Quaternion.Euler(Rf(-45,45),Rf(-65,65),Rf(-45,45))*Vector3.right*.027f;
                        var mid=p+v*.026f;var tip=p+v*.07f;
                        var mat=tint[die.Next(3)];
                        Tri(p,mid+wide,tip,mat);Tri(tip,mid-wide,p,mat);
                    }
                }
                for(int j=0;j<divisions;j++){
                    float a=j/(float)divisions,b=(j+1f)/divisions;
                    Cone(Axis(a),Axis(b),radius*(1.12f-.42f*a),radius*(1.12f-.42f*b),bark,13);
                    if(j==0)Cone(Axis(0)-V(0,0,.003f),Axis(0),radius*.855f,radius*.883f,sap,12);
                    if((j+variant)%2==0&&j>0){
                        var branch=Axis(a);
                        float u=Rf(-1,1);
                        var v=V((j+variant)%4==0?1:-1,u,Rf(.68f,1.4f)).normalized;
                        Shoot(branch,branch+v*length*Rf(.126f,.328f),radius*Rf(.32f,.59f),variant==1?2:1);
                    }
                    for(int i=0;i<4;i++){
                        float u=Rf(0,PI*2),d=radius*(1.105f-.42f*a);
                        var radial=V(Sin(u),Cos(u),0);
                        var q=Vector3.Lerp(Axis(a),Axis(b),Rf(.12f,.88f))+radial*d;
                        Cone(q-radial*.002f,q+radial*.0032f,radius*.247f,radius*Rf(.124f,.224f),i==0?lichen:old,7);
                    }
                }
                var end=Axis(1);
                for(int j=0;j<13;j++){
                    float h=2*PI*j/13;
                    var q=end+V(Cos(h),Sin(h),0)*radius*.43f;
                    Cone(q,q+V(Rf(-.019f,.019f),Rf(-.019f,.019f),Rf(.015f,.12f)),radius*.215f,.001f,j%3==0?sap:heart,4);
                }
                if(variant==2){
                    for(int j=0;j<4;j++){
                        float y=Rf(0,.013f),x=Rf(-.08f,.09f),z=Rf(-.17f,.13f);
                        var rot=Quaternion.Euler(0,Rf(-180,180),0);
                        var mid=V(x,y,z);var m=tint[j%3];
                        var c=mid+V(0,.022f,0);
                        Vector3 Petal(int n){
                            float ang=n*PI/7;float reach=n%2==0?.041f:.075f;
                            return mid+rot*V(Cos(ang)*reach,Sin(ang)*.0098f,Sin(ang)*reach*.94f);
                        }
                        for(int i=0;i<14;i++)Tri(c,Petal(i+1),Petal(i),m);
                        Rod(c,c+rot*V(.069f,-.013f,0),.0023f,sap,5);
                    }
                }
                var go=Flush(false);go.transform.SetParent(shelf,false);
                go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
                var collider=go.AddComponent<CapsuleCollider>();collider.direction=2;
                collider.height=length;collider.radius=radius*1.075f;
                var body=go.AddComponent<Rigidbody>();
                body.useGravity=false;body.mass=Max(.38f,630*PI*radius*radius*length);
                body.interpolation=RigidbodyInterpolation.Interpolate;
                body.maxAngularVelocity=3.5f;
                body.linearDamping=.17f;body.angularDamping=.39f;
                go.SetActive(false);system.wood[k]=body;system.lengths[k]=length;system.thickness[k]=radius;
            }
            Builder.Status("Seasonal flood wood • "+system.wood.Length+" rigid bodies, "+system.channels.Length+" channels.");
        }
    }
}