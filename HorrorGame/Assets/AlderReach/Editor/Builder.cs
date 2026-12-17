using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static Alder.Kit;

namespace Alder
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Builder
    {
        public static Vector3[] origins =
        {
            V(0, 0, 0),
            Vector3.zero,
            V(0, 0, 220),
            V(-189, 11, -130),
            V(-329, 27, -148),
            V(-587, 149, -542),
            V(-43, 1, 390),
            V(-624, 177, 679),
            V(463, 9, 707),
            V(538, 31, -386)
        };
        public static float[] headings =
        {
            0,
            0,
            180,
            -90,
            -90,
            44,
            165,
            151,
            -124,
            -45
        };
        static string[] names =
        {
            "Route 6",
            "Alder Market",
            "River truss",
            "Community Hall",
            "Fern Creek",
            "Hemlock Lookout",
            "Mill Yard",
            "North Spur Relay",
            "Pump House",
            "Ranger Office"
        };
        public static Vector3 World(int i, Vector3 localPos) => origins[i] + Quaternion.Euler(0, headings[i], 0) * localPos;
        static string folder;
        public static void Status(string s) => File.AppendAllText("Library/AlderStatus.txt", DateTime.Now + " " + s + "\n");
        static Transform Node(string name, Transform parent = null)
        {
            var g = new GameObject(name).transform;
            if (parent)
                g.SetParent(parent, false);
            return g;
        }

        static Transform[] views;
        static void View(int i, Vector3 p, Vector3 euler, float fov)
        {
            var t = views[i];
            t.position = World(i, p);
            t.rotation = Quaternion.Euler(0, headings[i], 0) * Quaternion.Euler(euler);
            t.localScale = Vector3.one * fov;
        }

        static void Look(int i, Vector3 p, Vector3 target, float fov) => View(i, p, Quaternion.LookRotation(target - p).eulerAngles, fov);
        static void Cameras()
        {
            View(0, V(-5.245f, 1.503f, -3.41f), V(-1.65f, 10.8f, 0), 48);
            View(1, V(13.78f, 1.59f, 7.55f), V(2.5f, -108.7f, 0), 44);
            View(2, V(5.82f, 1.74f, -5.5f), V(6, -3.35f, 0), 55);
            Look(3, V(-8.8f, 1.67f, -12.55f), V(-.28f, 2.39f, 0), 45);
            Look(4, V(0, 1.43f, 0), V(-1.5f, .35f, 6), 54);
            Look(5, V(.045f, 1.757f, .43f), V(.13f, 1.19f, 6), 53);
            View(6, V(0, 1.64f, 0), V(3, 20, 0), 54);
            View(7, V(-1.15f, 1.78f, -.56f), V(3.35f, 7.15f, 0), 56);
            View(8, V(0, 1.58f, -1.7f), V(-1, -24, 0), 54);
            Look(9, V(-.58f, 1.46f, -2.35f), V(-.15f, 1.229f, 0), 50);
        }

        static void Site(int i, Action fn)
        {
            var root = Node((i + 1).ToString("00") + "   " + names[i]);
            root.position = origins[i];
            root.rotation = Quaternion.Euler(0, headings[i], 0);
            parent = root;
            Group(names[i]);
            fn();
            Flush();
            Status(names[i] + " made");
        }

        internal static void Map()
        {
            var mat = M("ffffff", "Map", .25f);
            Panel(V(-.155f, .824f, -.967f), V(.695f, .824f, -.967f), V(.695f, .824f, -.393f), V(-.155f, .824f, -.393f), mat, 0, 0, 1, 1);
        }

        static VolumeProfile Profile(int i)
        {
            var prof = ScriptableObject.CreateInstance<VolumeProfile>();
            prof.name = names[i];
            AssetDatabase.CreateAsset(prof, folder + "/Weather " + (i + 1).ToString("00") + ".asset");
            var env = prof.Add<VisualEnvironment>();
            env.skyType.Override((int)SkyType.HDRI);
            env.skyAmbientMode.Override(SkyAmbientMode.Dynamic);
            string src = i == 0 ? "skySun" : i == 5 ? "skyDusk" : "skyRain";
            var sky = prof.Add<HDRISky>();
            var cube = AssetDatabase.LoadAssetAtPath<Cubemap>(Pack.Art + src + ".hdr");
            if (!cube)
                throw new Exception(src + " missing");
            sky.hdriSky.Override(cube);
            sky.skyIntensityMode.Override(SkyIntensityMode.Lux);
            sky.upperHemisphereLuxValue.Override(i == 0 ? 3.805f : i == 5 ? 3.754f : 4.034f);
            sky.desiredLuxValue.Override(new float[] { 17100, 3420, 2590, 1910, 334, 753, 1140, 294, 58, 53 }[i]);
            sky.rotation.Override(i == 0 ? 170 : i == 5 ? 63 : i == 7 ? 176 : 190);
            var ev = prof.Add<Exposure>();
            ev.mode.Override(ExposureMode.Fixed);
            ev.fixedExposure.Override(new float[] { 11.91f, 9.53f, 9.55f, 9.03f, 6.63f, 8.14f, 8.39f, 6.56f, 4.12f, 5.13f }[i]);
            var shadows = prof.Add<HDShadowSettings>();
            shadows.maxShadowDistance.Override(i == 5 || i == 7 ? 286 : 132);
            var fog = prof.Add<Fog>();
            fog.enabled.Override(true);
            fog.colorMode.Override(FogColorMode.SkyColor);
            fog.tint.Override(C(i == 0 ? "fff3d2" : i == 5 ? "cbc7d3" : i > 6 || i == 4 ? "adbdcd" : "c5cfd6"));
            fog.meanFreePath.Override(new float[] { 662, 245, 222, 158, 74, 1510, 154, 1350, 62, 88 }[i]);
            fog.baseHeight.Override(i == 5 || i == 7 ? 52 : origins[i].y + 19);
            fog.maximumHeight.Override(i == 5 || i == 7 ? 1200 : origins[i].y + 600);
            fog.enableVolumetricFog.Override(true);
            fog.albedo.Override(new Color(.63f, .68f, .75f));
            fog.anisotropy.Override(.18f);
            fog.depthExtent.Override(86);
            var ao = prof.Add<ScreenSpaceAmbientOcclusion>();
            ao.intensity.Override(2.45f);
            ao.radius.Override(1.18f);
            ao.directLightingStrength.Override(.48f);
            ao.temporalAccumulation.Override(false);
            var ssr = prof.Add<ScreenSpaceReflection>();
            ssr.enabled.Override(true);
            ssr.SetAllOverridesTo(true);
            ssr.minSmoothness = .46f;
            ssr.smoothnessFadeStart = .73f;
            ssr.screenFadeDistance.Override(.035f);
            var tone = prof.Add<Tonemapping>();
            tone.mode.Override(TonemappingMode.ACES);
            var adj = prof.Add<ColorAdjustments>();
            adj.saturation.Override(i == 0 ? -5 : -11);
            adj.contrast.Override(i == 0 ? 6 : 13);
            adj.colorFilter.Override(C(i == 0 ? "fffaf6" : i == 4 || i >= 7 ? "dceaff" : i == 5 ? "fff2eb" : i == 1 ? "fff9ed" : "f4f8ff"));
            var vign = prof.Add<Vignette>();
            vign.intensity.Override(.24f);
            vign.smoothness.Override(.61f);
            var bloom = prof.Add<Bloom>();
            bloom.intensity.Override(.235f);
            bloom.threshold.Override(1.1f);
            foreach (var c in prof.components)
            {
                c.name = c.GetType().Name;
                AssetDatabase.AddObjectToAsset(c, prof);
            }

            EditorUtility.SetDirty(prof);
            return prof;
        }

        static Camera Main()
        {
            var cam = Node("Alder Reach   /   Survey camera").gameObject.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.nearClipPlane = .04f;
            cam.farClipPlane = 3500;
            var hd = cam.gameObject.AddComponent<HDAdditionalCameraData>();
            hd.volumeLayerMask = 1;
            hd.antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;
            var weather = cam.gameObject.AddComponent<AlderWeather>();
            var ctrl = cam.gameObject.AddComponent<AlderSurvey>();
            var rain = cam.gameObject.AddComponent<AlderRain>();
            rain.rainMaterial = Atmosphere.Rain();
            var light = Node("Daylight").gameObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.gameObject.AddComponent<HDAdditionalLightData>();
            light.lightUnit = LightUnit.Lux;
            light.shadows = LightShadows.Soft;
            weather.sun = light;
            RenderSettings.sun = light;
            weather.sunDisc = Atmosphere.Sun(cam);
            var spot = Node("Flashlight", cam.transform).gameObject.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.gameObject.AddComponent<HDAdditionalLightData>();
            spot.range = 24;
            spot.spotAngle = 41;
            spot.innerSpotAngle = 13;
            spot.color = C("ffe2ad");
            spot.lightUnit = LightUnit.Lumen;
            spot.shadows = LightShadows.Soft;
            weather.torch = spot;
            weather.sky = Node("Atmosphere").gameObject.AddComponent<Volume>();
            weather.sky.isGlobal = true;
            weather.sky.priority = 10;
            weather.states = Enumerable.Range(0, 10).Select(Profile).ToArray();
            var dr = mats.Where(k => k.Key.StartsWith("asphalt") || k.Key.StartsWith("gravel")).Select(k => k.Value).ToArray();
            SurfaceWeather.Fit(dr);
            weather.damp = dr;
            weather.pavement = dr.Select(m => m.GetColor("_BaseColor")).ToArray();
            weather.dry = dr.Select(m => new Vector2(m.GetFloat("_SmoothnessRemapMin"), m.GetFloat("_SmoothnessRemapMax"))).ToArray();
            var book = Node("Reference viewpoints");
            ctrl.views = views = names.Select(n => Node(n, book)).ToArray();
            Cameras();
            ctrl.Go(0);
            return cam;
        }

        [MenuItem("Alder Reach/Build new scene")]
        public static void Build()
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
                throw new Exception("Save open scenes before building.");
            folder = AssetDatabase.GenerateUniqueAssetPath("Assets/AlderReach/World");
            AssetDatabase.CreateFolder("Assets/AlderReach", Path.GetFileName(folder));
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Kit.Start(folder);
            Site(0, Town.Build);
            Site(2, Industry.Truss);
            Site(3, ForestSites.Hall);
            Site(4, ForestSites.Footbridge);
            Site(5, ForestSites.Lookout);
            Site(6, Industry.Mill);
            Site(7, Industry.Relay);
            Site(8, Industry.Pump);
            Site(9, () =>
            {
                ForestSites.Ranger();
                Map();
            });
            Landscape.Build();
            var cam = Main();
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(sc, folder + "/Alder Reach.unity");
            Status(folder + " saved");
            Frame(cam);
        }

        static void Frame(Camera cam)
        {
            if (SceneView.lastActiveSceneView)
                SceneView.lastActiveSceneView.LookAtDirect(cam.transform.position + cam.transform.forward * 8, cam.transform.rotation, 4f);
        }

        static int[] queue;
        static int node, width;
        const string target = "Assets/AlderReach/Valley/Alder Reach.unity";
        [MenuItem("Alder Reach/Open the valley")]
        static void OpenValley()
        {
            if (EditorApplication.isPlaying || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            EditorSceneManager.OpenScene(target);
            var camera = UnityEngine.Object.FindAnyObjectByType<AlderSurvey>();
            if (camera)
                Frame(camera.GetComponent<Camera>());
        }

        [MenuItem("Alder Reach/Check scene references")]
        static void CheckReferences()
        {
            var scene = SceneManager.GetActiveScene();
            var objects = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToArray();
            var models = objects.Select(t => t.GetComponent<MeshFilter>()).Where(m => m).ToArray();
            var renderers = objects.Select(t => t.GetComponent<MeshRenderer>()).Where(m => m).ToArray();
            var materials = renderers.SelectMany(r => r.sharedMaterials).Distinct().ToArray();
            var c = UnityEngine.Object.FindAnyObjectByType<AlderSurvey>();
            var w = UnityEngine.Object.FindAnyObjectByType<AlderWeather>();
            var currents = UnityEngine.Object.FindAnyObjectByType<AlderCurrent>();
            var broken = objects.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t)) + models.Count(m => !m.sharedMesh) + materials.Count(m => !m || !m.shader || !m.shader.isSupported || m.shader.name == "Hidden/InternalErrorShader") + models.Count(m => m.sharedMesh && m.GetComponent<MeshRenderer>().sharedMaterials.Length != m.sharedMesh.subMeshCount);
            if (!c || !w || !currents || currents.channels.Length < 2 || currents.channels.Any(ch => !ch.target) || c.views.Length != 10 || c.views.Any(t => !t) || w.states.Length != 10 || w.states.Any(p => !p || p.components.Any(e => !e)) || !c.GetComponent<AlderRain>().rainMaterial || !w.sun || !w.sunDisc || !w.torch)
                broken++;
            var meshes = models.Select(m => m.sharedMesh).Where(m => m).ToArray();
            var all = AssetDatabase.GetDependencies(scene.path, true);
            var stale = all.Where(p => p.StartsWith("Assets/AlderReach/World") && !p.StartsWith(Path.GetDirectoryName(scene.path).Replace('\\', '/') + "/")).ToArray();
            string result = scene.path + " | " + models.Length + " mesh renderers, " + materials.Length + " materials, " + meshes.Sum(m => m.vertexCount) + " vertices, " + meshes.Sum(m => Enumerable.Range(0, m.subMeshCount).Sum(i => (long)m.GetIndexCount(i) / 3)) + " triangles, " + objects.Count(g => g.GetComponent<Light>()) + " lights, " + objects.Count(g => g.GetComponent<MeshCollider>()) + " mesh colliders, " + all.Length + " dependencies, " + stale.Length + " draft references, " + broken + " invalid references";
            Status(result);
            if (broken + stale.Length > 0)
                throw new Exception(result);
            Debug.Log(result);
        }

        [MenuItem("Alder Reach/Capture ten views in Play Mode")]
        static void Capture()
        {
            if (!EditorApplication.isPlaying)
                throw new Exception("Open the valley and enter Play Mode first.");
            var c = UnityEngine.Object.FindAnyObjectByType<AlderSurvey>();
            if (!c || c.views == null || c.views.Length != 10)
                throw new Exception("Open Alder Reach first.");
            if (c.TryGetComponent<AlderGame>(out var game))
            {
                if (game.Session)
                    throw new InvalidOperationException("Leave co-op before using the survey camera.");
                if (!game.Surveying)
                    game.Survey(true);
            }
            width = 1920;
            queue = Enumerable.Range(0, 10).ToArray();
            node = 0;
            EndCapture();
            AssemblyReloadEvents.beforeAssemblyReload += EndCapture;
            EditorApplication.playModeStateChanged += CancelOnExit;
            EditorApplication.update += Step;
        }

        static Camera viewCamera;
        static RenderTexture viewBuffer, previousTarget;
        static int started;

        static void ReleaseView()
        {
            if (viewCamera && viewCamera.targetTexture == viewBuffer)
                viewCamera.targetTexture = previousTarget;
            if (viewBuffer)
            {
                viewBuffer.Release();
                UnityEngine.Object.DestroyImmediate(viewBuffer);
            }
            viewBuffer = previousTarget = null;
            viewCamera = null;
        }

        static void EndCapture()
        {
            EditorApplication.update -= Step;
            AssemblyReloadEvents.beforeAssemblyReload -= EndCapture;
            EditorApplication.playModeStateChanged -= CancelOnExit;
            ReleaseView();
        }

        static void CancelOnExit(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode) EndCapture();
        }

        // Use the regular HDRP camera render. A separate render request can omit
        // the instanced trees, meadow and wet debris submitted by LateUpdate.
        static void Step()
        {
            if (!EditorApplication.isPlaying || EditorApplication.isCompiling)
            {
                EndCapture();
                return;
            }
            if (EditorApplication.isPaused) return;
            try
            {
                var survey = UnityEngine.Object.FindAnyObjectByType<AlderSurvey>();
                if (!survey || !survey.enabled)
                {
                    EndCapture();
                    return;
                }
                int i = queue[node];
                if (!viewBuffer)
                {
                    survey.Go(i);
                    viewCamera = survey.GetComponent<Camera>();
                    previousTarget = viewCamera.targetTexture;
                    viewBuffer = new RenderTexture(width, width * 9 / 16, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                    {
                        hideFlags = HideFlags.HideAndDontSave,
                        name = "Alder Reach survey"
                    };
                    viewBuffer.Create();
                    viewCamera.targetTexture = viewBuffer;
                    started = Time.frameCount;
                    EditorApplication.QueuePlayerLoopUpdate();
                    return;
                }
                if (Time.frameCount - started < 30)
                {
                    EditorApplication.QueuePlayerLoopUpdate();
                    return;
                }
                var previous = RenderTexture.active;
                Texture2D image = null;
                try
                {
                    RenderTexture.active = viewBuffer;
                    image = new Texture2D(viewBuffer.width, viewBuffer.height, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, image.width, image.height), 0, 0, false);
                    Directory.CreateDirectory("Library/AlderViews");
                    File.WriteAllBytes("Library/AlderViews/" + (i + 1).ToString("00") + ".png", image.EncodeToPNG());
                    var field = survey.GetComponent<DownpourField>();
                    Status("Shot " + (i + 1) + " · " + (field ? field.Streaks : 0) + " rain streaks");
                }
                finally
                {
                    RenderTexture.active = previous;
                    if (image) UnityEngine.Object.DestroyImmediate(image);
                    ReleaseView();
                }
                if (++node >= queue.Length)
                {
                    EndCapture();
                    survey.Go(0);
                    Status("Done");
                }
                EditorApplication.QueuePlayerLoopUpdate();
            }
            catch (Exception e)
            {
                EndCapture();
                Status(e.ToString());
                Debug.LogException(e);
            }
        }
    }
}

