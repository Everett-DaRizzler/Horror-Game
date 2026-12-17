using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
namespace Alder
{
    // Mill observation sash. All sections share the same grain and runoff.
    // Two taps, then adjacent pieces of one continuous swipe, top to bottom.
    public static class FoggedGlass
    {
        const int N=640;
        const float Left=-.469f,Floor=-.58f,W=.914f,H=1.014f;
        static float Grain(float z,float y,float scale)=>PerlinNoise(15.2f+z*scale,7.4f+y*scale);
        static float Ellipse(float z,float y,float x,float h,float rx,float ry){
            float a=(z-x+(y-h)*.164f)/rx,b=(y-h)/ry;
            return Sqrt(a*a+b*b);
        }
        static Material Map(bool touched,bool sides=false){
            string label=sides?"Sash / edges":touched?"Sash / two taps and the drag":"Sash / fine condensation";
            var texture=new Texture2D(N,N,TextureFormat.RGBA32,true){name=label,wrapMode=TextureWrapMode.Clamp};
            var px=new Color32[N*N];
            var seed=new System.Random(51279);
            for(int row=0;row<N;row++)for(int col=0;col<N;col++){
                float y=Floor+H*(row+.5f)/N,z=Left+W*(col+.5f)/N;
                float n=(float)seed.NextDouble(),fine=Grain(z,y,147),coarse=Grain(z,y,10);
                float stripe=PerlinNoise(139.8f+z*178,y*8+22.13f);
                float v=Clamp01(.55f*coarse+.26f*stripe+.13f*fine+.12f*n);
                if(!touched){
                    float cold=InverseLerp(.17f,.51f,Max(Abs(z),Abs(y+.08f)*.85f));
                    float breath=1-InverseLerp(.083f,.43f,Ellipse(z,y,.006f,.013f,1,1.25f)+.084f*coarse);
                    float a=.022f+v*v*.13f+cold*.114f+(sides?0:breath*(.047f+.105f*v));
                    float drop=InverseLerp(.739f,.943f,Grain(z,y,259));
                    px[row*N+col]=new Color(.62f,.70f,.709f,a+drop*.32f);
                    continue;
                }
                // Damp, irregular finger pads. The ring and little fingers make
                // diverging tracks ending at two different heights.
                float d=Min(Ellipse(z,y,.074f,.021f,.0144f,.021f),Ellipse(z,y,.033f,.050f,.0152f,.024f));
                float tip=999;
                for(int j=0;j<2;j++){
                    float top=j==0?.057f:.028f,span=j==0?.385f:.314f;
                    float t=Clamp01((top-y)/span);
                    float s=(j==0?-.012f:-.052f)-.062f*t-(j==0?.091f:.076f)*t*t+.005f*Sin(t*6)+.0016f*Sin(t*19+j);
                    float width=Lerp(j==0?.014f:.0106f,j==0?.0085f:.005f,t)+.0018f*Sin(t*6);
                    float pad=Ellipse(z,y,s,top-span*t,width,.019f);
                    float track=Abs(z-s);
                    tip=Min(tip,pad);
                    float run=1.7f+track*210;
                    if(t>.997f&&y>top-span-(j==0?.073f:.106f))
                        d=Min(d,run-1.3f+Sin(y*76)*.24f);
                }
                d=Min(d,tip);
                float grain=(fine-.5f)*.42f+(n-.5f)*.21f+(coarse-.5f)*.25f;
                float edge=d+grain;
                float inside=1-InverseLerp(.79f,1.21f,edge);
                float water=1-Clamp01(Abs(edge-1.04f)*3.1f);
                float streak=.58f+.23f*PerlinNoise(z*714+271,y*17+15)+.1f*stripe;
                float aDark=inside*streak*(.82f+.14f*fine);
                float aLight=water*(.31f+.55f*fine)+.29f*InverseLerp(.944f,1,n)*(1-InverseLerp(1,2.19f,d));
                var rgb=Color.Lerp(new Color(.055f,.077f,.065f),new Color(.82f,.89f,.86f),Clamp01(aLight*1.46f));
                rgb.a=Clamp01(Max(aDark,aLight));px[row*N+col]=rgb;
            }
            texture.SetPixels32(px);texture.Apply(true,true);Save(texture);
            var m=new Material(Shader.Find("HDRP/Lit")){name=label,renderQueue=3013};
            m.SetColor("_BaseColor",Color.white);m.SetTexture("_BaseColorMap",texture);
            m.SetFloat("_SurfaceType",1);m.SetFloat("_BlendMode",0);m.SetFloat("_DoubleSidedEnable",1);
            m.SetFloat("_TransparentZWrite",0);m.SetFloat("_EnableFogOnTransparent",1);
            m.SetFloat("_EnableBlendModePreserveSpecularLighting",0);
            m.SetFloat("_Smoothness",.222f);m.SetFloat("_TransparentSortPriority",touched?14:13);
            HDMaterial.ValidateMaterial(m);Save(m);return m;
        }

        public static void Fit(LastService end,Transform root){
            var plain=Map(false);var wipe=Map(true);
            var rotation=Quaternion.Euler(0,Builder.headings[6],0);
            Renderer Pane(float x0,float y0,float x1,float y1,int id){
                string name=id<0?"Condensation on the inside":"Inside the glass / "+id;
                float z=id<0?0:.0011f;
                Vector2 UV(float x,float y)=>new Vector2((x-Left)/W,(y-Floor)/H);
                var mesh=new Mesh{name=name,vertices=new[]{V(z,y0,x0),V(z,y1,x0),V(z,y1,x1),V(z,y0,x1)},
                    uv=new[]{UV(x0,y0),UV(x0,y1),UV(x1,y1),UV(x1,y0)},triangles=new[]{0,1,2,2,3,0}};
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();Save(mesh);
                GameObject go;
                if(id>=0&&end.glass[id])go=end.glass[id].gameObject;
                else{
                    go=new GameObject(name);go.transform.SetParent(root,false);
                    go.AddComponent<MeshFilter>();go.AddComponent<MeshRenderer>();
                }
                go.name=name;go.transform.SetPositionAndRotation(end.window,rotation);
                go.GetComponent<MeshFilter>().sharedMesh=mesh;
                var r=go.GetComponent<MeshRenderer>();r.sharedMaterials=new[]{id<0?plain:wipe};r.enabled=id<0;
                r.shadowCastingMode=ShadowCastingMode.Off;return r;
            }
            if(end.glass==null||end.glass.Length==0)end.glass=new Renderer[18];
            Pane(Left,Floor,Left+W,Floor+H,-1);
            var sides=Map(false,true);
            foreach(int index in new[]{-2,-1,1}){
                var r=Pane(Left,Floor,Left+W,Floor+H,-1);
                r.sharedMaterial=sides;
                r.transform.position+=rotation*V(0,0,index*.98375f);
                if(index==-1)r.transform.Rotate(Vector3.up,180,Space.Self);
                if(index==-2)r.transform.Rotate(Vector3.right,180,Space.Self);
                if(index==-2)r.transform.position+=rotation*V(0,-.146f,-.024f);
                if(index==-1)r.transform.position+=rotation*V(0,0,-.024f);
            }
            end.glass[0]=Pane(.054f,-.046f,.14f,.121f,0);
            end.glass[1]=Pane(.008f,-.046f,.054f,.121f,1);
            for(int j=0;j<16;j++){
                float Top(int i)=>i==0?.121f:i==16?-.469f:.087f-i*.0274f;
                end.glass[j+2]=Pane(-.25f,Top(j+1),.008f,Top(j),j+2);
            }
            EditorUtility.SetDirty(end);
        }
    }
}
