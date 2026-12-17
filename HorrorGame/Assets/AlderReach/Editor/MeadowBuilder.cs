using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class MeadowBuilder
    {
        // Quantise the horizontal path only. The bank is always seated by a query
        // against the solid landscape, including any later terrain corrections.
        static MeadowField.Edge[] Borders()
        {
            Landscape.Prepare();
            var edges=new List<MeadowField.Edge>();
            foreach(var route in Landscape.Ways){
                var pts=route.points;
                float width=route.width+(route.bed==Landscape.Bed.Forest?.126f:.062f);
                Vector2 Plan(int i)=>new Vector2(pts[i].x,pts[i].z);
                void Fit(int start,int end){
                    var a=Plan(start);var d=Plan(end)-a;
                    float inv=1/Max(.000001f,d.sqrMagnitude);int mid=-1;
                    float limit=.042f*.042f;
                    for(int i=start+1;i<end;i++){
                        var p=Plan(i)-a;
                        float cost=(p-d*Clamp01(inv*Vector2.Dot(p,d))).sqrMagnitude;
                        if(cost>limit){mid=i;limit=cost;}
                    }
                    // Keep the search footprint local even on a long diagonal.
                    if(mid<0&&end>start+1&&d.sqrMagnitude>48*48)mid=(start+end)/2;
                    if(mid>=0){Fit(start,mid);Fit(mid,end);}
                    else if(d.sqrMagnitude>.0001f)
                        edges.Add(new MeadowField.Edge{a=a,delta=d,width=width,inverse=inv});
                }
                if(pts.Count>1)Fit(0,pts.Count-1);
            }
            return edges.ToArray();
        }

        public static void Build(Transform parent)
        {
            if(Object.FindAnyObjectByType<MeadowField>())
                throw new InvalidOperationException("The scene already contains a meadow.");
            var wood=Object.FindAnyObjectByType<WoodStand>();
            if(!wood||!wood.inventory||!wood.view)throw new InvalidOperationException("The tree survey must be installed first.");
            var receivers=new List<Collider>();
            foreach(var c in Object.FindObjectsByType<MeshCollider>()){
                if(c.name.StartsWith("Watershed ",StringComparison.Ordinal)||
                   c.name.StartsWith("Flood terrace",StringComparison.Ordinal)||
                   c.name.StartsWith("05 · Graded ravine",StringComparison.Ordinal))receivers.Add(c);
            }
            if(receivers.Count<16)throw new InvalidOperationException("No graded valley.");
            var mat=new MeadowAtlas().Build();
            var forms=new Mesh[MeadowField.Families*MeadowField.Levels];
            int total=0;
            for(int i=0;i<MeadowField.Families;i++){
                var plant=new Bunch(i);
                for(int j=0;j<MeadowField.Levels;j++){
                    var m=plant.Bake(j);total+=(int)m.GetIndexCount(0)/3;
                    forms[i*MeadowField.Levels+j]=m;
                }
            }
            var site=new GameObject("Meadow • roadside and floodplain vegetation");
            site.transform.SetParent(parent,false);
            var meadow=site.AddComponent<MeadowField>();
            meadow.view=wood.view;meadow.wood=wood.inventory;meadow.soil=receivers.ToArray();
            meadow.edges=Borders();meadow.cohorts=forms;meadow.foliage=mat;
            meadow.ResetMeadow();EditorUtility.SetDirty(meadow);
            Builder.Status("Meadow • "+forms.Length+" instanced forms, "+total+" source triangles, "+
                meadow.edges.Length+" graded edges and "+receivers.Count+" receiving surfaces.");
        }

        public static string Check()
        {
            var m=Object.FindAnyObjectByType<MeadowField>();
            if(!m||!m.foliage||!m.foliage.enableInstancing||!m.foliage.shader.isSupported||
               m.cohorts==null||m.cohorts.Length!=MeadowField.Families*MeadowField.Levels||
               !m.view||!m.wood||m.soil==null||m.soil.Length<16||m.edges==null||m.edges.Length<20)
                throw new InvalidOperationException("Incomplete meadow or incorrect instancing.");
            foreach(var f in m.cohorts)
                if(!f||f.vertexCount<6||float.IsNaN(f.bounds.extents.x)||f.bounds.size.y>1.62f)
                    throw new InvalidOperationException("Invalid plant mesh");
            return "Meadow • "+m.Plots+" plots loaded, "+m.Drawn+" swards drawn, "+m.Batches+
                " batches, "+m.Rays+" ground samples, "+m.UpdateMilliseconds.ToString("F2")+" ms";
        }

        sealed class Bunch
        {
            // The same primary fans persist through all three distances. Fine
            // shoots, basal leaves and individual folded tips are added up close.
            static readonly string[] Names={"Bentgrass","Rye","Clover","Sedge","Heath","Vetch","Rush","Needle grass","Cliff garden"};
            static readonly float[] Height={.259f,.353f,.256f,.469f,.31f,.37f,.615f,.353f,.279f};
            static readonly int[][] Mixes={
                new[]{0,0,1,0,6,7,1,0}, new[]{1,2,0,7,2,10,1,0},
                new[]{1,8,0,6,8,11,1,0}, new[]{4,4,6,10,0,1,5,11},
                new[]{7,3,1,12,0,7,1,2}, new[]{6,9,13,0,9,4,1,6},
                new[]{4,6,5,4,10,4,11,1}, new[]{1,6,0,13,6,11,1,0},
                new[]{11,13,6,1,11,0,12,6}
            };
            readonly List<Vector3> vertices=new List<Vector3>(1400);
            readonly List<Vector2> uv=new List<Vector2>(1400);
            readonly List<Vector3> normals=new List<Vector3>(1400);
            readonly List<int> triangles=new List<int>(3200);
            readonly int type;
            readonly float height;
            System.Random dice;
            float R(float a,float b)=>LerpUnclamped(a,b,(float)dice.NextDouble());
            static Vector3 Dir(float angle)=>V(Cos(angle),0,Sin(angle));
            static readonly Vector3 up=Vector3.up;

            public Bunch(int t){type=t;height=Height[type];}
            void Point(Vector3 p,Vector3 normal,int piece,float u,float v)
            {
                vertices.Add(p);normals.Add(normal.normalized);
                uv.Add(new Vector2((piece%4+.023f+.954f*u)*.25f, (piece/4+.023f+.954f*v)*.25f));
            }
            void Quad(int a,int b,int c,int d)
            {
                triangles.Add(a);triangles.Add(c);triangles.Add(b);
                triangles.Add(a);triangles.Add(d);triangles.Add(c);
            }

            void Swath(int i,int level)
            {
                float az=i*2.39996f+R(-.43f,.43f);
                float rad=i<4?R(.08f,.35f):i<11?R(.32f,.68f):R(.27f,.765f);
                var basePos=Dir(az)*rad;
                float bearing=az+R(-1.1f,1.1f);
                var forward=Dir(bearing);var side=Dir(bearing+PI*.5f);
                float fanHeight=height*R(.587f,1.277f);
                float spread=(i<4?R(.739f,1.078f):i<11?R(.508f,.886f):R(.211f,.628f));
                int tile=Mixes[type][(i<4?i:dice.Next(8))];
                if(i<4)spread*=1.23f;
                if(tile==11||tile==12||tile==13)fanHeight*=.72f;
                float bend=R(.117f,.539f)*fanHeight;
                float drape=R(.085f,.302f);
                float lean=R(-.23f,.21f);
                if(i<(level==0?11:level==1?4:0))return;
                int sides=level==0?3:2;
                for(int j=0;j<=sides;j++){
                    float u=j/(float)sides;
                    float x=2*u-1;
                    float bow=(1-x*x)*spread*drape;
                    var row=basePos+side*(x*spread*.5f)+forward*bow;
                    // The buried root line follows the slope of the sampled face.
                    float sink=.059f+fanHeight*.084f;
                    var foot=row-up*sink;
                    var edge=row+forward*bend+side*(lean*fanHeight)+up*(fanHeight*(1-.09f*x*x));
                    var normal=up*.84f+forward*.45f+side*(x*.32f);
                    Point(foot,normal,tile,u,0);
                    Point(edge,normal+up*.31f,tile,u,1);
                    int k=vertices.Count;
                    if(j>0)Quad(k-4,k-2,k-1,k-3);
                }
            }

            void Shoot(Vector3 p,float bearing,float h,float reach,float width,int cell,bool broad)
            {
                var axis=Dir(bearing);var side=Dir(bearing+PI*.5f);
                float twist=R(-.9f,.9f);
                float hang=R(.19f,.69f);
                int rows=broad?5:3;
                for(int j=0;j<=rows;j++){
                    float t=j/(float)rows;
                    var mid=p+axis*(reach*t*(.29f+.71f*t))+up*(h*(t+hang*Sin(t*PI)));
                    var cross=Dir(bearing+PI*.5f+twist*t);
                    float radius=width*(broad?.046f+.954f*Pow(Max(.001f,Sin(PI*t)),.76f):Max(.022f,1-t*t));
                    var n=(up*(.59f+.48f*t)-axis*(.66f-.49f*t)).normalized;
                    if(broad){
                        Point(mid-cross*radius,n-cross*.43f,cell,0,t);
                        Point(mid+n*radius*.298f,n,cell,.5f,t);
                        Point(mid+cross*radius,n+cross*.43f,cell,1,t);
                        int k=vertices.Count;
                        if(j>0){Quad(k-6,k-5,k-2,k-3);Quad(k-5,k-4,k-1,k-2);}
                    }
                    else{
                        Point(mid-cross*radius,n+side*.11f,cell,0,t);
                        Point(mid+cross*radius,n-side*.11f,cell,1,t);
                        int k=vertices.Count;
                        if(j>0)Quad(k-4,k-3,k-1,k-2);
                    }
                }
            }

            // Ground-hugging rosettes fill the space between the vertical blades.
            // Each starts buried and arcs outward into a reclining leaf cluster.
            void Basal(int j)
            {
                float yaw=j*2.39996f+R(-.4f,.4f);
                var axis=Dir(yaw);var across=Dir(yaw+PI*.5f);
                var p=axis*R(.31f,.582f)+across*R(-.173f,.173f);
                int tile=(j+type)%7==2?12:(j+type)%5==1?13:j%3==1?11:j%2==0?6:0;
                float reach=R(.293f,.472f),width=R(.208f,.373f);
                float high=R(.078f,.156f);
                for(int row=0;row<3;row++){
                    float t=.5f*row;var mid=p+axis*(reach*t)+up*(row==0?-.044f:row==1?high*.83f:high*.92f);
                    for(int k=-1;k<=1;k++){
                        var loc=mid+across*k*width*(.72f+.41f*t)+axis*(1-k*k)*.063f;
                        var n=up+axis*(.64f-.52f*t)+across*k*.31f;
                        Point(loc,n,tile,.5f+.5f*k,t);
                        int m=vertices.Count;
                        if(k>-1&&row>0)Quad(m-5,m-4,m-1,m-2);
                    }
                }
            }

            void Detail()
            {
                for(int j=0;j<7;j++){
                    var centre=Dir(j*2.4f+R(-.47f,.47f))*R(.17f,.79f)-up*.038f;
                    bool rosette=(type==2||type==5||type==7||type==8)&&j%3==0;
                    int n=rosette?9:11;
                    for(int i=0;i<n;i++){
                        float yaw=i*2.39996f+R(-.42f,.42f);
                        var p=centre+Dir(yaw)*R(.001f,.061f);
                        float h=height*R(rosette?.29f:.48f,rosette?.74f:1.029f);
                        int cell=R(0,1)<(type==4?.56f:.124f)?15:14;
                        Shoot(p,yaw,h,R(.04f,rosette?.213f:.24f),
                            rosette?R(.014f,.034f):R(.0028f,.0072f),cell,rosette);
                    }
                }
            }

            public Mesh Bake(int level)
            {
                vertices.Clear();uv.Clear();normals.Clear();triangles.Clear();
                dice=new System.Random(9277381+type*781);
                int count=level==0?20:level==1?11:4;
                for(int i=0;i<count;i++)Swath(i,level);
                if(level==0){Detail();for(int i=0;i<9;i++)Basal(i);}
                var mesh=new Mesh{name=Names[type]+" • "+(level==0?"folded leaves":level==1?"crowns":"distance")};
                mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetNormals(normals);mesh.SetTriangles(triangles,0);
                mesh.RecalculateTangents();mesh.RecalculateBounds();Save(mesh);return mesh;
            }
        }
    }
}
