using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

namespace Alder
{
    // Compact break-top signal pistol. Dimensions in mm, measured from the
    // clenched fist. One combined mesh for the frame, one for the pivot.
    internal sealed class SignalPistol : MonoBehaviour
    {
        Transform hammer;
        Mesh frameMesh,hammerMesh;
        Material[] palette;
        Texture2D finishGrain;
        const int Orange=0,Oxide=1,Steel=2,Brass=3,Rubber=4,Ivory=5,Deep=6;

        public static SignalPistol Create(Transform hand)
        {
            var root=new GameObject("Signal pistol   /   Rescue orange");
            root.transform.SetParent(hand,false);
            var gun=root.AddComponent<SignalPistol>();
            gun.Build();
            return gun;
        }
        Material Finish(string label,Color32 srgb,float metal,float smooth,float glow=0f)
        {
            var mat=new Material(Shader.Find("HDRP/Lit")){name=label,hideFlags=HideFlags.DontSave};
            Color color=srgb;
            mat.SetColor("_BaseColor",color);
            mat.SetFloat("_Smoothness",smooth);
            mat.SetFloat("_Metallic",metal);
            mat.SetTexture("_BaseColorMap",finishGrain);
            mat.SetColor("_EmissiveColor",color.linear*glow);
            return mat;
        }
        static Texture2D Grain()
        {
            // Cast polymer fouling, fine dents and shallow scratches. Local
            // repeat is 12 cm, so millimetre scuffs stay visible in the hand.
            const int size=256;
            var grain=new Texture2D(size,size,TextureFormat.RGBA32,true,true)
                {name="Mould texture and rain",hideFlags=HideFlags.DontSave,anisoLevel=6};
            var rng=new System.Random(3576);
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)
                for(int x=0;x<size;x++){
                    int value=RoundToInt(187+51*PerlinNoise(x/14f,y/14f)+38f*(float)rng.NextDouble());
                    if(rng.NextDouble()<.013)value=85;
                    byte n=(byte)Min(255,value);
                    pixels[y*size+x]=new Color32(n,n,n,255);
                }
            for(int i=0;i<79;i++){
                int x=rng.Next(size),y=rng.Next(size),len=rng.Next(4,27);
                float angle=(float)rng.NextDouble()*PI;
                byte value=(byte)rng.Next(63,183);
                for(int j=0;j<len;j++){
                    int u=(x+RoundToInt(Cos(angle)*j))&255,v=(y+RoundToInt(Sin(angle)*j))&255;
                    if(rng.NextDouble()>.28)pixels[u+size*v]=new Color32(value,value,value,255);
                }
            }
            grain.SetPixels32(pixels);grain.Apply(true,true);
            return grain;
        }
        void Wrap(string label,Vector3 offset,Color color,float energy,float falloff)
        {
            var bounce=new GameObject(label);
            bounce.transform.SetParent(transform,false);bounce.transform.localPosition=offset;
            var lit=bounce.AddComponent<Light>();lit.type=LightType.Point;lit.color=color;
            lit.range=falloff;lit.shadows=LightShadows.None;
            var data=bounce.AddComponent<HDAdditionalLightData>();
            data.volumetricDimmer=0;data.affectSpecular=true;
            lit.lightUnit=LightUnit.Candela;lit.intensity=energy;
        }
        void Build()
        {
            finishGrain=Grain();
            // Tiny cool fill above the wrist and a warm reflected rim at
            // the breech. They follow the hand and die out before the set.
            Wrap("Cloud bounce",new Vector3(-.174f,.196f,-.129f),new Color(.85f,.923f,1f),6.3f,.401f);
            Wrap("Brass rim",new Vector3(.108f,.109f,.173f),new Color(1f,.716f,.461f),1.36f,.318f);
            palette=new[]{
                Finish("Faded vermilion",new Color32(244,81,21,255),.12f,.544f,1.68f),
                Finish("Parkerized steel",new Color32(87,89,93,255),.65f,.49f,2.08f),
                Finish("Rubbed edges",new Color32(169,162,148,255),.74f,.69f,1.95f),
                Finish("Tarnished brass",new Color32(214,157,81,255),.68f,.59f,1.87f),
                Finish("Vulcanized grip",new Color32(63,61,56,255),.035f,.295f,.67f),
                Finish("Reflector",new Color32(246,214,150,255),.13f,.34f,2.68f),
                Finish("Recess",new Color32(12,11,9,255),.18f,.31f)
            };
            var p=new Stamp();
            Vector3 axis=new Vector3(0,62,0);
            // Turned steel liner, deep bore, muzzle shoulder and brass rim.
            p.Lathe(axis,Vector3.forward,Deep,48,(3,0),(3,17),(156,17));
            p.Lathe(axis,Vector3.forward,Steel,48,(156,17),(157,17.7f),(157,19),(156,20),(149,20));
            p.Lathe(axis,Vector3.forward,Oxide,48,(-25,0),(-25,18),(-22,21),(-20,21),(150,20),(150,17));
            p.Lathe(axis,Vector3.forward,Orange,48,(17,19),(17,22),(19,23),(50,23),(53,22),(144,22),(147,20));
            p.Lathe(axis,Vector3.forward,Brass,48,(145,20),(146,21.5f),(149,21.5f),(150,20));
            for(int i=0;i<4;i++)
                p.Lathe(axis,Vector3.forward,Oxide,48,(117+6*i,21),(118+6*i,22.8f),(120+6*i,22.8f),(121+6*i,21));
            p.Lathe(axis,Vector3.forward,Oxide,48,(-10,20),(-10,22),(-8,23),(15,23),(17,21));
            p.Lathe(axis,Vector3.forward,Brass,48,(13,23),(15,23.45f),(16,23.45f),(17,22));
            p.Lathe(axis,Vector3.forward,Steel,48,(-23,19),(-22,21.3f),(-21,21.3f),(-21,20));
            // Breech, frame spine and checkered bulb grip.
            p.Plate(Orange,0,37,2,(-34,60),(-29,73),(-13,75),(0,59),(43,48),(45,31),(25,24),(9,17),(-10,-63),(-44,-62),(-49,-55),(-27,29));
            p.Plate(Oxide,0,39,1,(-33,63),(-25,78),(-9,77),(6,62),(30,52),(32,37),(0,34),(-30,38));
            p.Plate(Rubber,0,39,1,(-49,-51),(-10,-51),(-11,-63),(-45,-65),(-51,-61));
            p.Plate(Oxide,0,26,1,(13,35),(32,48),(104,42),(104,35),(64,32),(45,27));
            p.Plate(Orange,0,19,1,(70,37),(126,42),(137,43),(128,39),(113,35),(86,33));
            // Guard in front of the index finger, curved trigger and release.
            p.Plate(Orange,0,13,.8f,(49,29),(57,33),(71,20),(70,5),(65,-1),(62,3),(65,19));
            p.Plate(Orange,0,13,.8f,(10,-12),(59,-9),(68,1),(64,4),(55,-3),(14,-6));
            p.Plate(Oxide,0,8,.7f,(25,30),(39,29),(33,14),(38,5),(32,6),(26,16));
            p.Plate(Steel,0,5,.5f,(37,24),(39,24),(35,15),(38,6),(34,8),(32,15));
            for(int side=-1;side<=1;side+=2)
            {
                p.Plate(Rubber,18*side,7,1.3f,(-45,-48),(-13,-46),(3,12),(-4,22),(-22,25),(-26,15));
                for(int i=0;i<10;i++){
                    float y=-40+i*5.8f,z=.25f*y;
                    p.Plate(Oxide,21.45f*side,1.35f,.32f,(z-24,y),(z-6,y+2),(z-6,y+3),(z-24,y+1));
                }
                p.Plate(Orange,18*side,5,1,(-33,57),(-20,65),(-8,56),(24,47),(29,35),(-9,27),(-23,37));
                p.Plate(Oxide,21*side,3,.5f,(59,54),(109,54),(109,70),(59,70));
                // Inlaid emergency chevrons and gauge witness lines.
                for(int i=0;i<3;i++){
                    float z=63+i*7;
                    p.Plate(Ivory,side*22.65f,.6f,.1f,(z,57),(z+3,57),(z+7,67),(z+4,67));
                }
                for(int i=0;i<6;i++)p.Plate(Brass,side*22.65f,.6f,.12f,(88+i*3,58),(89+i*3,58),(89+i*3,62+i%3),(88+i*3,62+i%3));
                // Backstrap ribs, exposed hinge and slotted fasteners.
                for(int i=0;i<6;i++){
                    int z=-24+i*3;
                    p.Plate(Oxide,side*20.55f,1,.25f,(z,46),(z+1,46),(z+4,57),(z+3,57));
                }
                foreach(var pin in new[]{new Vector3(19,38,18),new Vector3(21,12,-14),new Vector3(21,-36,-26),new Vector3(19,65,-21)}){
                    var at=new Vector3(pin.x*side,pin.y,pin.z);
                    float r=pin.y==38?6:3.3f;
                    p.Lathe(at,Vector3.right*side,Oxide,24,(-2,r+1),(2,r+1),(3,r),(3,0));
                    p.Lathe(at,Vector3.right*side,pin.y==38?Brass:Steel,24,(3,r*.84f),(3.6f,r*.78f),(3.6f,0));
                    float y=pin.y,z=pin.z;
                    p.Plate(Deep,(pin.x+3.63f)*side,.24f,.03f,(z-r*.61f,y+.4f),(z+r*.61f,y-1),(z+r*.61f,y-.4f),(z-r*.61f,y+1));
                }
                p.Plate(Oxide,side*7,5,.6f,(-8,83),(1,83),(2,91),(-7,91));
                p.Plate(Ivory,side*7,2.4f,.18f,(-8.4f,87),(-7,87),(-7,90),(-8.4f,90));
            }
            // Front sight post with a tiny luminous bead.
            p.Plate(Oxide,0,4,.35f,(128,82),(142,82),(138,91),(133,91));
            p.Lathe(new Vector3(0,88,133),Vector3.back,Ivory,16,(0,1.6f),(2,1.6f),(2,0));
            // The shooting hand sees the rear of the pistol. Detail the
            // backstrap, breech release and cartridge witness, not only the sides.
            p.Plate(Rubber,0,29,1.2f,(-50,-53),(-45,-51),(-21,35),(-26,34),(-29,28));
            for(int i=0;i<13;i++){
                float y=-47+i*5.85f,z=-50+i*1.47f;
                p.Plate(Oxide,0,26,.46f,(z,y),(z+5,y),(z+5,y+2.6f),(z+.66f,y+2.6f));
                p.Plate(Rubber,0,7,.43f,(z-.36f,y-.35f),(z+3,y),(z+3,y+3),(z+.27f,y+3));
            }
            p.Plate(Orange,0,33,1.5f,(-34,42),(-31,37),(-25,36),(-24,50),(-27,53),(-35,49));
            p.Plate(Oxide,0,26,.94f,(-34,42),(-31,37),(-31,50),(-36,49));
            for(int i=0;i<5;i++)
                p.Plate(Steel,0,22,.2f,(-35.5f-i*.3f,41+i*2),(-33,41+i*2),(-33,42+i*2),(-35.5f-i*.3f,42+i*2));
            for(int side=-1;side<=1;side+=2){
                p.Plate(Steel,side*13,3,.5f,(-35,59),(-32,51),(-27,57),(-21,78),(-28,75));
                p.Plate(Oxide,side*13,1.3f,.44f,(-36,59),(-32,52),(-26,72),(-30,73));
                var pin=new Vector3(10*side,55,-33);
                p.Lathe(pin,Vector3.back,Brass,20,(0,2.7f),(2.2f,2.7f),(2.5f,2),(2.5f,0));
                p.Plate(Deep,side*10,.65f,.12f,(-36,53),(-35,53),(-35,57),(-36,57));
                p.Plate(Steel,side*6,1,.22f,(21,84),(22,82),(111,82),(112,83));
            }
            // Serrated hinge lug and a circumferential brass witness line.
            for(int i=0;i<7;i++){
                int z=23+i*3;
                p.Lathe(axis,Vector3.forward,Orange,48,(z,22),(z+.5f,23.7f),(z+1,23.7f),(z+1.4f,22));
            }
            p.Lathe(axis,Vector3.forward,Brass,48,(48,22),(48.4f,23.3f),(49.6f,23.3f),(50,22));
            p.Lathe(axis,Vector3.forward,Steel,48,(-14,21),(-13,22.2f),(-12,22.2f),(-11,21));
            frameMesh=p.Make(gameObject,palette);
            var pivot=new GameObject("Cock and striker");
            hammer=pivot.transform;hammer.SetParent(transform,false);
            hammer.localPosition=new Vector3(0,.054f,-.027f);
            p=new Stamp();
            p.Plate(Oxide,0,11,1,(-7,0),(1,-4),(8,7),(5,22),(-3,31),(-17,31),(-20,25),(-7,22));
            p.Plate(Steel,0,13,.6f,(-20,25),(-4,29),(-6,33),(-22,29));
            for(int i=0;i<6;i++)
                p.Plate(Deep,0,13,.15f,(-22+2.6f*i,29+i*.64f),(-21+2.6f*i,29+i*.64f),(-21+2.6f*i,30+i*.64f),(-22+2.6f*i,30+i*.64f));
            hammerMesh=p.Make(pivot,palette);
        }
        public void SetHammer(bool fired,float kick)
        {
            hammer.localRotation=Quaternion.Euler(fired?3f+6f*kick:-30f,0,0);
        }
        void OnDestroy()
        {
            if(palette!=null)foreach(var m in palette)if(m)Destroy(m);
            if(finishGrain)Destroy(finishGrain);
            if(frameMesh)Destroy(frameMesh);
            if(hammerMesh)Destroy(hammerMesh);
        }
        sealed class Stamp
        {
            readonly List<Vector3> vertices=new List<Vector3>();
            readonly List<int>[] index=new List<int>[7];
            public Stamp(){for(int i=0;i<index.Length;i++)index[i]=new List<int>();}
            void Face(int m,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outward)
            {
                bool flip=Vector3.Dot(Vector3.Cross(b-a,c-a)+Vector3.Cross(c-a,d-a),outward)<0;
                int start=vertices.Count;
                vertices.Add(a*.001f);vertices.Add((flip?d:b)*.001f);vertices.Add(c*.001f);vertices.Add((flip?b:d)*.001f);
                var t=index[m];
                if((vertices[start+1]-vertices[start]).sqrMagnitude>1e-15f){
                    t.Add(start);t.Add(start+1);t.Add(start+2);
                }
                if((vertices[start+2]-vertices[start+3]).sqrMagnitude>1e-15f){
                    t.Add(start);t.Add(start+2);t.Add(start+3);
                }
            }
            public void Lathe(Vector3 center,Vector3 axis,int m,int sides,params (float z,float r)[] rim)
            {
                Vector3 x=Vector3.Cross(Vector3.up,axis);
                Vector3 Around(float theta)=>x*Cos(theta)+Vector3.up*Sin(theta);
                for(int i=0;i<sides;i++){
                    var a=Around(2*PI*i/sides);var b=Around(2*PI*(i+1)/sides);
                    for(int j=1;j<rim.Length;j++){
                        var p=rim[j-1];var q=rim[j];
                        var cross=.5f*(a+b)*(q.z-p.z)-axis*(q.r-p.r);
                        Face(m,center+axis*p.z+a*p.r,center+axis*p.z+b*p.r,center+axis*q.z+b*q.r,center+axis*q.z+a*q.r,cross);
                    }
                }
            }
            public void Plate(int m,float x,float width,float bevel,params (float z,float y)[] contour)
            {
                int n=contour.Length;
                var center=Vector3.zero;
                foreach(var pt in contour)center+=new Vector3(0,pt.y,pt.z)/n;
                Vector3 At(int i)=>new Vector3(0,contour[i].y,contour[i].z);
                var mid=Vector3.right*x+center;
                var h=Vector3.right*(width*.5f-bevel);
                for(int i=0;i<n;i++){
                    var a=At(i)-center;var b=At((i+1)%n)-center;
                    Face(m,mid+a-h,mid+a+h,mid+b+h,mid+b-h,a+b);
                    for(int side=-1;side<=1;side+=2){
                        var edge=mid+h*side;var sideCenter=mid+Vector3.right*(side*width*.5f);
                        var l=sideCenter+a-a.normalized*bevel;var r=sideCenter+b-b.normalized*bevel;
                        Face(m,edge+a,edge+b,r,l,Vector3.right*side);
                        Face(m,sideCenter,l,r,r,Vector3.right*side);
                    }
                }
            }
            public Mesh Make(GameObject go,Material[] palette)
            {
                var mesh=new Mesh {name=go.name,hideFlags=HideFlags.DontSave};
                mesh.SetVertices(vertices);mesh.subMeshCount=index.Length;
                for(int i=0;i<index.Length;i++)mesh.SetTriangles(index[i],i,false);
                mesh.RecalculateNormals();mesh.RecalculateBounds();
                var normals=mesh.normals;
                var coords=new Vector2[vertices.Count];
                for(int i=0;i<vertices.Count;i++){
                    var p=vertices[i]*8.33f;
                    var n=normals[i];
                    if(Abs(n.y)>.68f)coords[i]=new Vector2(p.x,p.z);
                    else if(Abs(n.x)>.68f)coords[i]=new Vector2(p.z,p.y);
                    else coords[i]=new Vector2(p.x,p.y);
                }
                mesh.uv=coords;mesh.RecalculateTangents();
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterials=palette;
                return mesh;
            }
        }
    }
}
