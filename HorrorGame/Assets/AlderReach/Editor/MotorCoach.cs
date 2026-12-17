using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class MotorCar
    {
        const float endZ=2.271f;
        float axle=>pickup?1.464f:1.396f;
        float tireR=>pickup?.363f:.329f;
        float belt=>pickup?1.019f:sedan?.873f:.899f;
        float roof=>pickup?1.625f:sedan?1.393f:1.471f;
        float rearBase=>pickup?-.462f:sedan?-1.613f:-2.209f;
        float rearTop=>pickup?-.396f:sedan?-.971f:-1.981f;
        float frontBase=>pickup?1.376f:1.371f;
        float frontTop=>pickup?.889f:sedan?.702f:.815f;
        float sill=>pickup?.373f:.279f;
        float arch=>tireR+.055f;
        float Waist(float z)=>belt+.012f*Bell((z+1.46f)/.745f)-.019f*Ease(1.497f,2.27f,z);
        float Low(float z){
            float t=Abs(Abs(z)-axle);
            return t<arch?tireR+SqrtSafe(arch*arch-t*t):sill;
        }
        float Width(float z,float y){
            float t=Clamp01((y-sill)/(Waist(z)-sill));
            return .87f+.053f*Sin(t*2.88f)+.0083f*Bell((t-.69f)/.17f)-.021f*Ease(.895f,1,t)
                -.047f*Ease(2.194f,endZ,Abs(z))-.009f*Ease(2.052f,endZ,Abs(z));
        }
        Vector3 SidePanel(int s,float z,float y,float extra=0)=>V(s*(Width(z,y)+extra),y,z);
        Vector3 Frame(int s,float z,float v,float outwards=0){
            float x=.857f-.115f*v+.01f*Sin(PI*v);
            return V(s*(x+outwards),Lerp(Waist(z),roof,v),z);
        }
        Vector3 Screen(int end,float u,float v,float stand=0){
            float x=2*u-1;
            float z=Lerp(end<0?rearBase:frontBase,end<0?rearTop:frontTop,v);
            float bulge=(1-x*x)*(.041f+.014f*Sin(PI*v));
            float y=Lerp(Waist(z),roof,v)+(.018f+.023f*v)*(1-x*x);
            return V(x*(.857f-.115f*v+.01f*Sin(PI*v)),y,z+end*(bulge+stand));
        }
        void Shell(){
            foreach(int s in signs){
                // Actual open wheel wells. The apron and return lip follow the circular cutout.
                for(int j=-2;j<=2;j++){
                    int section=j;
                    float Zline(float u){
                        if(section==-2)return Lerp(-endZ,-axle-arch,u);
                        if(section==-1)return -axle-arch*Cos(PI*u);
                        if(section==0)return Lerp(-axle+arch,axle-arch,u);
                        if(section==1)return axle-arch*Cos(PI*u);
                        return Lerp(axle+arch,endZ,u);
                    }
                    Grid(f.body,near?(Abs(j)==1?30:Abs(j)==2?13:19):Abs(j)==1?10:5,near?12:5,(u,v)=>{
                        float z=Zline(u);
                        float y0=Abs(section)==1?tireR+arch*Sin(u*PI):sill;
                        return SidePanel(s,z,Lerp(y0,Waist(z),v));
                    },s>0,false,Abs(j)==0?1.8f:.67f,.54f);
                    if(Abs(j)==1){
                        Vector3 Lip(float u,float rad,float stand){
                            float z=section*axle-(arch+rad)*Cos(u*PI);
                            float y=tireR+(arch+rad)*Sin(u*PI);
                            return SidePanel(s,z,y,stand);
                        }
                        Grid(f.body,near?40:12,3,(u,v)=>Lip(u,v*.041f,.001f+.014f*Sin(v*PI)),s>0);
                        Grid(f.black,near?36:12,2,(u,v)=>{
                            var p=Lip(u,0,0);p.x=Lerp(p.x,s*.603f,v);return p;
                        },s<0);
                        if(near){
                            Pipe(f.steel,t=>Lip(t,.008f,.011f),.0056f,42);
                            Pipe(f.rubber,t=>Lip(t,.002f,.002f),.0064f,38);
                        }
                    }else{
                        Grid(f.vinyl,near?13:4,2,(u,v)=>{
                            var p=SidePanel(s,Zline(u),sill);
                            p.x=Lerp(p.x,s*.617f,v);p.y-=.037f*v;return p;
                        },s>0);
                    }
                }
                // Door skin shoulder, upper sill rail, rocker and brightwork.
                Grid(f.body,near?49:18,4,(u,v)=>{
                    float z=Lerp(-endZ,endZ,u);
                    var a=SidePanel(s,z,Waist(z));return Vector3.Lerp(a,V(.798f*s,a.y-.01f,z),v);
                },s>0);
                Pipe(f.steel,t=>{
                    float z=Lerp(rearBase+.025f,frontBase,t);return SidePanel(s,z,Waist(z)-.009f,.002f);
                },.013f,near?40:9,near?7:4);
                B(f.rubber,.876f*s,sill+.014f,0,.043f,.062f,2*(axle-arch-.018f),.012f);
                if(near){
                    Pipe(f.steel,t=>SidePanel(s,Lerp(-axle+arch,axle-arch,t),sill+.058f,.002f),.0069f,25);
                    for(int k=-1;k<=1;k++){
                        int index=k;
                        float Start()=>index==-1?-endZ+.055f:index==0?-axle+arch+.02f:axle+arch+.02f;
                        float Stop()=>index==-1?-axle-arch-.02f:index==0?axle-arch-.02f:endZ-.055f;
                        Grid(f.rubber,12,3,(u,v)=>SidePanel(s,Lerp(Start(),Stop(),u),sill+.161f+v*.038f,.005f+.006f*Sin(v*PI)),s>0);
                        Pipe(f.steel,t=>SidePanel(s,Lerp(Start(),Stop(),t),sill+.199f,.007f),.005f,16);
                    }
                }
            }
            foreach(int e in signs){
                Grid(f.body,near?30:10,near?11:4,(u,v)=>{
                    float x=2*u-1,y=Lerp(sill,Waist(endZ*e),v);
                    return V(Width(endZ*e,y)*x,y,e*(endZ+.028f*(1-x*x)));
                },e<0);
            }
            void Deck(int e){
                float a=e==1?frontBase:rearBase;
                Grid(f.body,near?32:10,near?21:5,(u,v)=>{
                    float x=u*2-1,z=Lerp(a,e*endZ,v);
                    float y=Waist(z)+(.019f+.023f*Sin(v*PI))*(1-x*x)+.008f*Bell((Abs(x)-.7f)/.087f)*Sin(v*PI);
                    return V(x*Width(z,Waist(z)),y,z+e*(.041f-.013f*v)*(1-x*x));
                },e>0);
                if(near)foreach(int s in signs){
                    Pipe(f.black,t=>{
                        float z=Lerp(a,e*endZ,t),x=.844f;
                        return V(s*x*Width(z,Waist(z)),Waist(z)+(.019f+.023f*Sin(t*PI))*(1-x*x)+.0016f,
                            z+e*(.041f-.013f*t)*(1-x*x));
                    },.00265f,36);
                }
            }
            Deck(1);
            if(!pickup)Deck(-1);
            else Bed();
            // Solid curved roof with rolled edges and an independent interior liner.
            Vector3 Crown(float u,float v,float delta){
                float x=2*u-1;
                float z=Lerp(rearTop,frontTop,v)+.041f*(v*2-1)*(1-x*x);
                return V(.742f*x,roof+delta+.042f*(1-x*x)+.023f*Sin(PI*v)*(1-x*x),z);
            }
            Grid(f.body,near?32:10,near?26:6,(u,v)=>Crown(u,v,0),true);
            if(near)Grid(f.lining,19,15,(u,v)=>Crown(u,v,-.039f));
            foreach(int s in signs){
                float u=s==1?1:0;
                Pipe(f.body,t=>Crown(u,t,-.012f),.031f,near?30:7,near?10:5);
                Pipe(f.steel,t=>Crown(u,t,-.016f)+X*(s*.026f),.009f,near?25:6);
                if(near)Pipe(f.rubber,t=>Crown(u,t,-.042f),.012f,18);
                if(wagon){
                    B(f.metal,s*.617f,roof+.131f,-.644f,.041f,.041f,2.413f,.013f);
                    foreach(float z in new[]{-1.69f,-.656f,.449f}){
                        B(f.rubber,s*.617f,roof+.03f,z,.086f,.046f,.168f,.019f);
                        B(f.metal,s*.617f,roof+.083f,z,.043f,.095f,.074f,.012f);
                    }
                }
            }
            if(wagon)foreach(float z in new[]{-1.69f,.449f})
                B(f.steel,0,roof+.147f,z,1.248f,.023f,.051f,.008f);
            Windows(false);
            // Exterior floor and sealed engine bay leave the passenger cell open down to its carpet.
            B(f.black,0,sill+.007f,0,1.346f,.113f,4.427f,.037f);
            B(f.charcoal,0,(sill+belt)*.5f,1.722f,1.382f,belt-sill-.077f,1.011f,.06f);
            if(!pickup)B(f.charcoal,0,sill+.13f,-1.693f,1.344f,.22f,1.076f,.039f);
            if(!near){
                B(f.charcoal,0,belt-.117f,.838f,1.643f,.263f,.443f);
                foreach(int s in signs)B(f.vinyl,.395f*s,belt-.004f,-.081f,.507f,.694f,.163f,0,-10);
            }
        }
        void Bed(){
            B(f.body,0,belt-.036f,rearBase,1.717f,.113f,.104f,.021f);
            B(f.body,0,sill+.211f,-1.367f,1.623f,.11f,1.778f,.032f);
            B(f.body,0,(sill+belt)*.5f,-2.223f,1.648f,belt-sill,.084f,.015f);
            B(f.black,0,(sill+belt)*.5f,rearBase+.016f,1.603f,belt-sill,.062f);
            foreach(int s in signs){
                B(f.body,s*.798f,belt-.179f,-1.362f,.071f,.367f,1.81f,.022f);
                B(f.black,s*.83f,belt+.015f,-1.341f,.089f,.03f,1.82f,.012f);
                B(f.body,s*.682f,sill+.344f,-axle,.269f,.333f,.89f,.105f);
            }
            if(!near)return;
            for(int i=-9;i<=9;i++)B(f.body,i*.078f,sill+.273f,-1.366f,.034f,.025f,1.591f,.01f);
            foreach(int s in signs)foreach(float z in new[]{-.68f,-2.039f}){
                B(f.metal,.778f*s,belt-.071f,z,.076f,.068f,.138f,.016f);
                Rim(f.steel,V(.728f*s,belt-.083f,z),Y,Z,.042f,.006f,14);
            }
            B(f.body,0,belt,-2.243f,1.603f,.047f,.091f,.012f);
            B(f.rubber,0,belt-.092f,-2.298f,.296f,.075f,.022f,.012f);
        }
        void Windows(bool clearPass){
            foreach(int s in signs){
                float[] lo=pickup?new[]{rearBase,1.007f,frontBase}:sedan?new[]{rearBase,-1.078f,-.109f,frontBase}:new[]{rearBase,-1.105f,-.113f,frontBase};
                float[] hi=pickup?new[]{rearTop,.612f,frontTop}:sedan?new[]{rearTop,-.735f,-.16f,frontTop}:new[]{rearTop,-1.064f,-.161f,frontTop};
                for(int i=0;i<lo.Length;i++){
                    int j=i;
                    Vector3 Post(float t,float stand)=>Frame(s,Lerp(lo[j],hi[j],t),t,stand);
                    if(!clearPass){
                        float r=j==0?(sedan?.105f:.081f):j==lo.Length-1?.054f:pickup?.021f:.041f;
                        bool outside=j==0||j==lo.Length-1;
                        // Boxed-in posts grow out of the pressed shoulder and turn under the roof gutter.
                        // The rear return overlaps the hatch seal all the way to the rear valance.
                        Vector3 Pillar(float angle,float t){
                            float h=Clamp01((t-.103f)/.833f);
                            float low=Ease(.11f,0,t),top=Ease(.927f,1,t);
                            float z=Lerp(lo[j],hi[j],h)+(j==0?.016f:0);
                            var p=Frame(s,z,h,-.013f);
                            p.y+=-.066f*low+.021f*top;
                            p.x+=s*(.014f*low-.009f*top);
                            float rx=(outside?.035f:.029f)*(1-.32f*low-.578f*top);
                            float rz=r*(1+.107f*low-.353f*top);
                            return p+V(s*rx*Round(Cos(angle),.499f),0,rz*Round(Sin(angle),.539f));
                        }
                        Grid(j==1&&pickup?f.black:f.body,near?22:8,near?20:6,(u,v)=>Pillar(Tau*u,v),s>0,true);
                        foreach(float h in new[]{0f,1f})
                            Grid(f.body,near?22:8,1,(u,v)=>Vector3.Lerp((Pillar(0,h)+Pillar(PI,h))*.5f,Pillar(u*Tau,h),v),s>0?h==0:h==1,true);
                        if(near){
                            foreach(int e in signs){
                                Pipe(f.rubber,t=>Pillar(e*1.1f,.119f+.792f*t),.0094f,20);
                                Pipe(f.steel,t=>Pillar(e*.866f,.113f+.797f*t)+X*(s*.003f),.00481f,20);
                            }
                            Pipe(f.lining,t=>Post(t,-.047f),outside?.029f:.024f,16);
                        }
                    }
                    if(j==lo.Length-1)continue;
                    Vector3 Pane(float t,float v){
                        float a=Lerp(lo[j],hi[j],v),b=Lerp(lo[j+1],hi[j+1],v);
                        return Frame(s,Lerp(a,b,t),v,.0055f*Sin(t*PI)*Sin(v*PI));
                    }
                    if(clearPass)Grid(f.glass,near?13:3,near?8:2,Pane,s>0);
                    else if(near){
                        foreach(float e in new[]{.024f,.965f}){
                            Pipe(f.rubber,t=>Pane(t,e)+X*s*.003f,.0117f,20);
                            Pipe(f.steel,t=>Pane(t,e)+X*s*.013f,.0057f,20);
                        }
                        foreach(float e in new[]{.039f,.961f})Pipe(f.rubber,t=>Pane(e,t),.009f,14);
                    }
                }
            }
            foreach(int e in signs){
                if(clearPass){
                    Grid(f.glass,near?28:8,near?14:4,(u,v)=>Screen(e,u,v),e<0);
                    continue;
                }
                foreach(float edge in new[]{.0f,1f}){
                    Pipe(f.body,t=>Screen(e,t,edge),edge<.5f?.022f:.03f,near?35:10,near?9:4);
                    if(near){
                        float v=edge<.5f?.036f:.954f;
                        Pipe(f.rubber,t=>Screen(e,t,v,.005f),.012f,34);
                        Pipe(f.steel,t=>Screen(e,t,v,.015f),.0056f,34);
                        Pipe(f.rubber,t=>Screen(e,Lerp(edge,1-edge,.022f),t,.005f),.012f,18);
                    }
                }
                if(e<0&&near&&!pickup)for(int j=0;j<11;j++){
                    float v=.123f+.0687f*j;
                    Pipe(f.brake,t=>Screen(e,.072f+.856f*t,v,-.001f),.00111f,21,4);
                }
            }
        }
        void Glazing(){
            Windows(true);
            if(near)foreach(int s in signs){
                B(f.lens,s*.628f,belt-.176f,endZ+.083f,.329f,.151f,.008f,.003f);
            }
        }
    }
}
