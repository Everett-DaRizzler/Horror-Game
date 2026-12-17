using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using static Alder.Kit;
using static Alder.Portrait;
using Object=UnityEngine.Object;

namespace Alder
{
    internal static class WalkerBuilder
    {
        const string Source="Assets/AlderReach/Player";
        public const string Valley="Assets/AlderReach/Valley/Alder Reach.unity";
        static Dictionary<string,Transform> Skeleton(Transform rig)
        {
            var b=new Dictionary<string,Transform>();
            void Joint(string name,string parent,float x,float y,float z)
            {
                var t=Node(name,parent==null?rig:b[parent]);t.position=V(x,y,z);b.Add(name,t);
            }
            Joint("Hips",null,0,.966f,0);Joint("Spine","Hips",0,1.13f,0);
            Joint("Chest","Spine",0,1.39f,0);Joint("Neck","Chest",0,1.53f,.015f);
            Joint("Head","Neck",0,1.592f,.036f);
            foreach(int k in new[]{-1,1})
            {
                string d=k==1?"R":"L";
                Joint(d+"UpperArm","Chest",.196f*k,1.452f,0);
                Joint(d+"Forearm",d+"UpperArm",.307f*k,1.172f,-.016f);
                Joint(d+"Hand",d+"Forearm",.361f*k,.93f,.044f);
                Joint(d+"Thigh","Hips",.096f*k,.943f,0);
                Joint(d+"Shin",d+"Thigh",.103f*k,.538f,.024f);
                Joint(d+"Foot",d+"Shin",.11f*k,.1f,0);
                Joint(d+"Toe",d+"Foot",.11f*k,.04f,.16f);
            }
            return b;
        }
        static ReachPlayer Make(string folder)
        {
            var root=new GameObject("Alder Walker");
            try
            {
                root.AddComponent<NetworkObject>();
                var character=root.AddComponent<ReachPlayer>();
                var cc=character.motor=root.AddComponent<CharacterController>();
                cc.radius=.29f;cc.height=1.8f;cc.center=V(0,.901f,0);cc.skinWidth=.028f;
                cc.slopeLimit=49;cc.stepOffset=.31f;cc.minMoveDistance=0;cc.enabled=false;
                var rig=Node("Skeleton",root.transform);var bones=Skeleton(rig);
                var pose=character.body=root.AddComponent<PlayerPose>();pose.joints=bones.Values.ToArray();
                var wardrobe=Node("Wardrobe",root.transform);
                Clothing.Build(wardrobe,bones,Save);
                var artist=new Portrait();
                var head=artist.Head(bones["Head"]);
                character.expression=head.GetComponentInChildren<SkinnedMeshRenderer>();
                character.garments=wardrobe.GetComponentsInChildren<SkinnedMeshRenderer>();
                artist.Hands(bones["LHand"],bones["RHand"],out character.fingers);
                character.hideInside=bones["Neck"].GetComponentsInChildren<Renderer>()
                    .Concat(wardrobe.GetComponentsInChildren<Renderer>().Where(x=>x.name=="Pullover")).ToArray();
                pose.torch=artist.Prop("Flashlight",rig);
                pose.radio=artist.Prop("Radio",rig);
                pose.torch.localPosition=V(.327f,.848f,.044f);
                pose.radio.localPosition=V(-.108f,.91f,-.134f);
                var led=Node("Warm white LED",pose.torch);led.localPosition=V(0,0,.109f);
                var beam=character.beam=led.gameObject.AddComponent<Light>();
                beam.type=LightType.Spot;led.gameObject.AddComponent<HDAdditionalLightData>();
                beam.range=35;beam.spotAngle=45;beam.innerSpotAngle=15;beam.color=C("ffe4bc");
                beam.lightUnit=LightUnit.Lumen;beam.intensity=1350;beam.shadows=LightShadows.Soft;
                beam.shadowNearPlane=.035f;
                Kit.parent=pose.torch;Group("Optical diffuser");
                Rod(V(0,0,.098f),V(0,0,.1002f),.0207f,Glow("fff1d9",5000),32);
                character.lens=Flush(false).GetComponent<Renderer>();
                character.lens.shadowCastingMode=ShadowCastingMode.Off;
                var f=character.foley=root.AddComponent<PlayerFoley>();
                f.clips=AssetDatabase.FindAssets("t:AudioClip",new[]{Source+"/Foley"}).Select(g=>AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g))).OrderBy(c=>c.name).ToArray();
                if(f.clips.Length<60)throw new Exception("Missing foley");
                character.voice=root.AddComponent<RadioVoice>();
                root.GetComponent<AudioSource>().playOnAwake=false;
                AssetDatabase.SaveAssets();
                string pf=folder+"/Alder Walker.prefab";
                PrefabUtility.SaveAsPrefabAsset(root,pf,out var ok);
                if(!ok)throw new Exception("Failed to save prefab");
                AssetDatabase.ImportAsset(pf,ImportAssetOptions.ForceSynchronousImport);
                var saved=AssetDatabase.LoadAssetAtPath<GameObject>(pf);
                var id=saved.GetComponent<NetworkObject>().PrefabIdHash;
                Builder.Status("Baked "+pf+" / network id "+id+" / "+f.clips.Length+" sound clips");
                return saved.GetComponent<ReachPlayer>();
            }
            finally{Object.DestroyImmediate(root);}
        }
        // Separate the actual glazed leaf from its original combined mesh. Never edit the source mesh.
        static Transform SplitDoor()
        {
            var store=GameObject.Find("River Road | Alder Market masonry and storefront");
            var mf=store.GetComponent<MeshFilter>();var src=mf.sharedMesh;
            var original=src.vertices;
            var pivot=V(10,.192f,8.57f);var closed=Quaternion.Euler(0,-55,0);
            var inv=Quaternion.Inverse(closed);
            bool Inside(Vector3 v)
            {
                var a=inv*(store.transform.TransformPoint(v)-pivot);
                return Mathf.Abs(a.x)<.128f&&a.y>=.001f&&a.y<2.159f&&a.z>=-1.042f&&a.z<.003f;
            }
            var rest=Object.Instantiate(src);rest.name="Alder Market   /   door opening";
            var id=new Dictionary<int,int>();var vtx=new List<Vector3>();var ns=new List<Vector3>();var uv=new List<Vector2>();
            var norms=src.normals;var coords=src.uv;
            int Map(int old)
            {
                if(id.TryGetValue(old,out var fresh))return fresh;
                int index=vtx.Count;id.Add(old,index);
                vtx.Add(inv*(store.transform.TransformPoint(original[old])-pivot));
                ns.Add(inv*store.transform.TransformDirection(norms[old]));uv.Add(coords[old]);return index;
            }
            var subsets=new List<int[]>();var materials=new List<Material>();
            var all=store.GetComponent<MeshRenderer>().sharedMaterials;
            for(int j=0;j<src.subMeshCount;j++)
            {
                int[] tris=src.GetTriangles(j);var keep=new List<int>();var leaf=new List<int>();
                for(int q=0;q<tris.Length;q+=3)
                {
                    int a=tris[q],b=tris[q+1],c=tris[q+2];
                    if(Inside(original[a])&&Inside(original[b])&&Inside(original[c]))
                    {leaf.Add(Map(a));leaf.Add(Map(b));leaf.Add(Map(c));}
                    else{keep.Add(a);keep.Add(b);keep.Add(c);}
                }
                rest.SetTriangles(keep,j);
                if(leaf.Count==0)continue;
                subsets.Add(leaf.ToArray());materials.Add(all[j]);
            }
            if(vtx.Count<180)throw new Exception("Could not locate market leaf "+vtx.Count);
            Save(rest);mf.sharedMesh=rest;
            if(store.TryGetComponent<MeshCollider>(out var mc))mc.sharedMesh=rest;
            var panel=new Mesh{name="Glazed shop door"};panel.SetVertices(vtx);panel.SetNormals(ns);panel.SetUVs(0,uv);
            panel.subMeshCount=subsets.Count;for(int i=0;i<subsets.Count;i++)panel.SetTriangles(subsets[i],i);
            panel.RecalculateBounds();panel.RecalculateTangents();Save(panel);
            var t=Node("Alder Market   /   hinged door",null);t.SetPositionAndRotation(pivot,closed);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=panel;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
            var box=t.gameObject.AddComponent<BoxCollider>();box.center=V(0,1.079f,-.515f);box.size=V(.076f,2.136f,1.03f);
            Builder.Status("Market door "+vtx.Count+" vertices, "+materials.Count+" materials, "+panel.bounds);
            return t;
        }
        // These three platforms share a mesh with non-solid foliage.
        // Match just their visible top surfaces and leave the brush passable.
        public static void PlaceFootings()
        {
            void Pad(int i,string label,Vector3 center,Vector3 dimensions)
            {
                string name="Footing   /   "+label;
                if(GameObject.Find(name))return;
                var t=Node(name,null);
                t.SetPositionAndRotation(Builder.World(i,center),Quaternion.Euler(0,Builder.headings[i],0));
                t.gameObject.AddComponent<BoxCollider>().size=dimensions;
            }
            Pad(3,"Hall asphalt",V(-2,-.171f,-4),V(23,.342f,38));
            Pad(5,"Lookout stone",V(-1.77f,-.402f,-.82f),V(8.85f,.566f,6.11f));
            Pad(7,"Relay gravel",V(6,-.16f,7),V(17.4f,.32f,33));
        }
        [MenuItem("Alder Reach/Player/Check player references")]
        internal static void ValidateWalker()
        {
            var game=Object.FindAnyObjectByType<AlderGame>();
            if(!game||!game.player||!game.chart||!game.marketDoor||!game.marketDoor.GetComponent<Collider>())
                throw new InvalidOperationException("Open the equipped Alder Reach valley. Check the walker, map and entrance.");
            var p=game.player;
            var net=p.GetComponent<NetworkObject>();
            if(!net||net.PrefabIdHash==0||!p.voice||!p.body||!p.body.torch||!p.body.radio||!p.lens||!p.beam||
                !p.expression||!p.motor||!p.fingers||!p.foley||p.foley.clips.Length<64||p.foley.clips.Any(c=>!c)||
                p.body.joints.Length!=19||p.body.joints.Any(t=>!t)||p.hideInside.Any(r=>!r)||p.garments.Any(r=>!r)||
                p.GetComponentInChildren<Camera>()||p.GetComponentInChildren<AudioListener>()||
                Object.FindObjectsByType<AudioListener>().Length!=1)
                throw new InvalidOperationException("Incomplete character or camera assignment.");
            foreach(var t in p.GetComponentsInChildren<Transform>(true))
                if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)
                    throw new InvalidOperationException("Missing script on "+t.name);
            var renders=p.GetComponentsInChildren<Renderer>(true);
            long count=0;
            foreach(var r in renders)
            {
                var skin=r as SkinnedMeshRenderer;
                var mesh=skin?skin.sharedMesh:r.GetComponent<MeshFilter>().sharedMesh;
                if(!mesh||mesh.subMeshCount!=r.sharedMaterials.Length||r.sharedMaterials.Any(m=>!m||!m.shader||!m.shader.isSupported)
                    ||(skin&&(skin.bones.Any(b=>!b)||skin.bones.Length!=mesh.bindposes.Length)))
                    throw new InvalidOperationException("Incomplete mesh or material assignment on "+r.name);
                for(int i=0;i<mesh.subMeshCount;i++)count+=mesh.GetIndexCount(i)/3;
            }
            string result=AssetDatabase.GetAssetPath(p)+" | network prefab "+net.PrefabIdHash+", "+p.body.joints.Length+
                " joints, "+renders.Length+" renderers, "+count+" triangles, "+p.foley.clips.Length+" clips, one listener, all player references present.";
            Debug.Log(result);Builder.Status(result);
        }
        [MenuItem("Alder Reach/Player/Bake a new walker and equip the valley")]
        public static void Equip()
        {
            var sc=SceneManager.GetActiveScene();
            if(Application.isPlaying||sc.isDirty||sc.path!=Valley||SceneManager.sceneCount!=1)
                throw new InvalidOperationException("Open the saved Alder Reach valley in Edit Mode.");
            var survey=Object.FindAnyObjectByType<AlderSurvey>();
            if(!survey)throw new Exception("No survey camera");
            string folder=AssetDatabase.GenerateUniqueAssetPath(Source+"/Walker");
            AssetDatabase.CreateFolder(Source,System.IO.Path.GetFileName(folder));
            Kit.Start(folder);
            try{
                var actor=Make(folder);
                var game=survey.GetComponent<AlderGame>();
                if(!game)
                {
                    game=survey.gameObject.AddComponent<AlderGame>();
                    game.marketDoor=SplitDoor();
                }
                PlaceFootings();
                game.player=actor;game.chart=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/AlderReach/Art/Map.png");
                if(!game.chart||!game.marketDoor)throw new Exception("Incomplete scene links");
                EditorUtility.SetDirty(game);EditorSceneManager.MarkSceneDirty(sc);
                AssetDatabase.SaveAssets();
                if(!EditorSceneManager.SaveScene(sc))throw new Exception("Could not save valley.");
                Builder.Status("Equipped "+sc.path+" with "+folder);
            }
            catch{if(sc.isDirty)EditorSceneManager.OpenScene(Valley,OpenSceneMode.Single);throw;}
        }
    }
}

