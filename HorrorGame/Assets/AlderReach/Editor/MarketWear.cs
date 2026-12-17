using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    sealed partial class Market
    {
        Texture2D WearMap()
        {
            const int n=512;
            var map=new Color32[n*n];
            for(int i=0;i<n;i++)for(int j=0;j<n;j++){
                float u=i/(float)n,v=j/(float)n;
                float Noise(float f){
                    float x=73+u*f,y=19+v*f;
                    return Lerp(Lerp(PerlinNoise(x,y),PerlinNoise(x-f,y),u),
                        Lerp(PerlinNoise(x,y-f),PerlinNoise(x-f,y-f),u),v);
                }
                float body=Noise(3.94f),edge=Noise(21.21f),tooth=Noise(129.47f);
                float water=Sat(.45f+(body-.5f)*5.27f+(edge-.5f)*1.43f+(tooth-.5f)*.75f);
                float dirt=Sat(.91f-.29f*water+(.4f-tooth)*.43f);
                map[j*n+i]=new Color32(0,Byte(dirt),0,Byte(.035f+.947f*water));
            }
            return Map("tracked water, aggregate and old polish",n,map,true);
        }
        static Material Polish(string hex,Texture2D tracking,float from,float to,float scale)
        {
            var m=new Material(M(hex,"concrete",.629f)){
                name="Alder floor • wet polish "+hex};
            m.SetTexture("_MaskMap",tracking);
            m.SetFloat("_SmoothnessRemapMin",from);
            m.SetFloat("_SmoothnessRemapMax",to);
            m.SetFloat("_NormalScale",scale);
            HDMaterial.ValidateMaterial(m);
            Save(m);
            return m;
        }
        static void Tread(float x0,float x1,float z0,float z1,float y,Material m)
        {
            const float factor=.203f;
            Panel(V(x0,y,z0),V(x0,y,z1),V(x1,y,z1),V(x1,y,z0),m,z0*factor,x0*factor,(z1-z0)*factor,(x1-x0)*factor);
        }

        public void Wear()
        {
            Layer("arcade • tracked water and expansion joints");
            for(int j=0;j<10;j++){
                float z=1.6f+2.48f*j;
                Tread(7.502f,9.987f,z+.006f,z+2.474f,.1437f,concourse);
                B(8.746f,.1434f,z,2.482f,.002f,.011f,wet);
            }
            for(int i=0;i<21;i++){
                float x=i%2==0?F(10.46f,24.9f):F(21.906f,25.791f);
                float z=i%2==0?F(-.62f,1.484f):F(2.813f,25.487f);
                var pt=V(x,.1074f,z);
                for(int j=0;j<7;j++){
                    var p=pt+V(F(-.063f,.102f),0,F(-.021f,.081f));
                    Quad(pt,pt+V(.003f,0,-.005f),p+V(.003f,0,-.005f),p,wet);
                    pt=p;
                }
            }
            End();
            Layer("blown leaves • pooled against the service wall and curb");
            var leafA=M("89512b","plain",.63f);
            var leafB=M("6d4727","plain",.56f);
            var leafC=M("a67a39","plain",.59f);
            var leafD=M("433d21","plain",.54f);
            for(int clump=0;clump<78;clump++){
                int zone=clump%4;
                float x=zone==0?F(7.755f,9.34f):zone==1?F(10.484f,25.408f):zone==2?F(22.069f,25.614f):F(10.655f,25.418f);
                float z=zone==0?F(2.06f,25.784f):zone==1?F(-.852f,1.224f):zone==2?F(2.407f,25.409f):F(26.32f,27.615f);
                if(zone==0&&x>8.42f&&z>6.8f&&z<9.1f)continue;
                if(clump%3==1){
                    if(zone==0)x=7.776f;
                    if(zone==1)z=1.454f;
                    if(zone==2)x=22.047f;
                }
                float y=zone==0?.1452f:.108f;
                int count=4+Pick(13);
                for(int j=0;j<count;j++){
                    float r=F(.012f,.376f),a=F(0,PI*2);
                    Push(V(x+Cos(a)*r,y+F(.0004f,.0024f),z+.55f*r*Sin(a)),V(0,F(0,360),0));
                    float len=F(.044f,.131f),w=len*F(.235f,.395f);
                    var shade=j%4==0?leafA:j%4==1?leafB:j%4==2?leafC:leafD;
                    var root=V(0,0,-len*.341f);
                    var tip=V(w*.193f,.002f,len*.587f);
                    var center=V(.004f,.006f,0);
                    foreach(int s in Both){
                        var mid=V(s*w,.0009f,0);
                        Tri(root,mid,center,shade);
                        Tri(center,mid,tip,shade);
                        if(j%3==0)Tri(mid,tip,V(s*w*.87f,.003f,len*.28f),shade);
                    }
                    Tri(root+V(-.002f,0,0),root+V(.001f,0,.004f),V(-.003f,0,-len*.594f),umber);
                    Pop();
                }
            }
            End(37);
            Noticeboard();
        }
        void Noticeboard()
        {
            Layer("community bill case and corner handrail");
            Push(V(9.844f,1.691f,24.395f),V(0,90,0));
            B(0,0,.009f,1.898f,1.26f,.11f,umber);
            B(0,0,-.053f,1.805f,1.164f,.02f,timber);
            B(0,.513f,-.074f,1.777f,.123f,.026f,enamel);
            Text("C O M M U N I T Y    N O T I C E S",V(0,.515f,-.096f),.065f,paper);
            foreach(int s in Both){
                B(.923f*s,0,-.088f,.074f,1.224f,.092f,enamel);
                B(0,.603f*s,-.089f,1.902f,.063f,.094f,enamel);
                B(.852f*s,0,-.144f,.014f,.967f,.012f,galvanized);
                foreach(int r in Both)Stud(.923f*s,.545f*r,-.14f,brass,.009f);
            }
            B(0,.667f,-.063f,2.056f,.074f,.315f,iron,-6);
            B(0,.638f,-.231f,2.07f,.043f,.023f,galvanized);
            for(int j=0;j<4;j++){
                float x=-.651f+j*.428f,y=j==2?.019f:-.079f;
                Push(V(x,y,-.079f-.002f*j),V(0,0,j==2?-6:1+j));
                int id=j==0?26:j==1?28:j==2?24:27;
                float h=j==2?.415f:.633f;
                B(0,0,0,.373f,h,.013f,paper);
                Card(id,0,0,-.008f,.354f,h-.024f);
                foreach(int sign in Both)Stud(.16f*sign,h*.5f-.019f,-.012f,burgundy,.008f);
                Pop();
            }
            B(0,-.073f,-.144f,1.748f,.966f,.009f,Glass("a1b7ae",.127f));
            Pane(0,-.073f,-.153f,1.742f,.96f,0,.331f);
            B(0,-.566f,-.13f,1.777f,.028f,.103f,galvanized);
            Pop();
            End();
        }
    }
}
