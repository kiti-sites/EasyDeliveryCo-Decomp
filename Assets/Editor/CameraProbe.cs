using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    public static class CameraProbe
    {
        /// <summary>
        /// Tags the gameplay camera (child of CameraMover) as MainCamera in every scene.
        /// The AssetRipper export lost builtin tag names (all cameras exported Untagged);
        /// without a MainCamera the editor Game view and Camera.main find nothing.
        /// </summary>
        [MenuItem("Tools/Recovery/Tag Main Cameras")]
        public static void TagMainCameras()
        {
            string[] scenes =
            {
                "Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity",
                "Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity",
                "Assets/sweatersDrive/Scenes/EndlessHalls/EndlessHalls.unity",
                "Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity",
            };
            foreach (string sp in scenes)
            {
                var scene = EditorSceneManager.OpenScene(sp, OpenSceneMode.Single);
                int tagged = 0;
                foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (c.transform.parent != null && c.transform.parent.name == "CameraMover")
                    {
                        c.gameObject.tag = "MainCamera";
                        tagged++;
                        Debug.Log($"[CamProbe] tagged MainCamera: {c.gameObject.name} in {sp}");
                    }
                }
                if (tagged == 0) Debug.LogError($"[CamProbe] no CameraMover camera found in {sp}");
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[CamProbe] TagMainCameras done");
        }

        /// <summary>
        /// In-editor diagnostic (run while Play mode shows the black screen):
        /// logs camera/light/day-cycle state and saves PNGs of (a) MainCamera's
        /// own render texture as-is and (b) a fresh render of MainCamera to a
        /// temp RT, so the difference between the RT chain and raw rendering
        /// becomes visible. Menu: Tools/Recovery/Capture Camera Diagnostic.
        /// </summary>
        [MenuItem("Tools/Recovery/Capture Camera Diagnostic")]
        public static void CaptureDiagnostic()
        {
            string root = System.IO.Path.GetDirectoryName(Application.dataPath);
            var lines = new System.Collections.Generic.List<string>();
            void Log(string s) { lines.Add(s); Debug.Log(s); }

            var dn = Object.FindObjectOfType<sDayNightCycle>();
            float dnTime = dn != null ? dn.time : -1f;
            float sunInt = -1f;
            if (dn != null)
            {
                var f = typeof(sDayNightCycle).GetField("lightSource", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (f != null && f.GetValue(dn) is Light dl) sunInt = dl.intensity;
            }
            Log($"[CamDiag] play={EditorApplication.isPlaying} timeScale={Time.timeScale} paused={PauseSystem.paused} dayTime={dnTime:F3} sunIntensity={sunInt:F3} ambient={RenderSettings.ambientLight} fog={RenderSettings.fogColor} fogOn={RenderSettings.fog} skybox={(RenderSettings.skybox != null ? RenderSettings.skybox.name : "null")}");
            Log($"[CamDiag] Camera.main={(Camera.main != null ? Camera.main.gameObject.name : "NULL")}");
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (l.type == LightType.Directional)
                    Log($"[CamDiag] DIR '{l.gameObject.name}' int={l.intensity} shadows={l.shadows} active={l.gameObject.activeInHierarchy} enabled={l.enabled}");

            int idx = 0;
            foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string parent = c.transform.parent != null ? c.transform.parent.name : "-";
                Log($"[CamDiag] CAM '{c.gameObject.name}' parent={parent} enabled={c.enabled} activeSelf={c.gameObject.activeSelf} activeHier={c.gameObject.activeInHierarchy} isMain={Camera.main == c} target={(c.targetTexture != null ? c.targetTexture.name + " " + c.targetTexture.width + "x" + c.targetTexture.height : "null")} pos={c.transform.position} depth={c.depth} culling={System.Convert.ToString(c.cullingMask, 2)}");
                string safeName = c.gameObject.name.Replace("/", "_");
                // (a) texture as-is
                if (c.targetTexture != null)
                    SaveRT(c.targetTexture, System.IO.Path.Combine(root, $"diag_{idx}_asis_{safeName}.png"));
                // (b) fresh render (temporarily activate/enable, restore after)
                bool wasActive = c.gameObject.activeSelf;
                bool wasEnabled = c.enabled;
                c.gameObject.SetActive(true);
                c.enabled = true;
                var tmp = new RenderTexture(640, 360, 24);
                var prev = c.targetTexture;
                c.targetTexture = tmp;
                c.Render();
                SaveRT(tmp, System.IO.Path.Combine(root, $"diag_{idx}_render_{safeName}.png"));
                c.targetTexture = prev;
                c.enabled = wasEnabled;
                c.gameObject.SetActive(wasActive);
                tmp.Release();
                UnityEngine.Object.DestroyImmediate(tmp);
                idx++;
            }
            // Scan: active renderers whose material shader is an AssetRipper dummy stub (renders flat white).
            var dummyCounts = new System.Collections.Generic.Dictionary<string, int>();
            var dummyExamples = new System.Collections.Generic.Dictionary<string, string>();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (r == null || !r.enabled) continue;
                foreach (var mat in r.sharedMaterials)
                {
                    if (mat == null || mat.shader == null) continue;
                    string sp = AssetDatabase.GetAssetPath(mat.shader);
                    if (string.IsNullOrEmpty(sp) || !sp.StartsWith("Assets/")) continue;
                    string content;
                    try { content = System.IO.File.ReadAllText(sp); } catch { continue; }
                    if (!content.Contains("DummyShaderTextExporter")) continue;
                    string key = mat.shader.name;
                    dummyCounts[key] = dummyCounts.TryGetValue(key, out int n) ? n + 1 : 1;
                    if (!dummyExamples.ContainsKey(key)) dummyExamples[key] = r.gameObject.name;
                }
            }
            foreach (var kv in dummyCounts)
                Log($"[CamDiag] DUMMYSHADER '{kv.Key}' renderers={kv.Value} exampleGO='{dummyExamples[kv.Key]}'");
            if (dummyCounts.Count == 0) Log("[CamDiag] DUMMYSHADER none found on active renderers");

            try { System.IO.File.WriteAllLines(System.IO.Path.Combine(root, "diag_log.txt"), lines); } catch (System.Exception e) { Debug.LogError($"[CamDiag] log write failed: {e.Message}"); }
            Log("[CamDiag] PNGs + diag_log.txt saved at project root — tell the agent to read them.");
        }

        private static void SaveRT(RenderTexture rt, string path)
        {
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = prev;
            UnityEngine.Object.DestroyImmediate(tex);
        }

        public static void Probe()
        {
            string[] scenes =
            {
                "Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity",
                "Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity",
                "Assets/sweatersDrive/Scenes/EndlessHalls/EndlessHalls.unity",
                "Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity",
            };
            foreach (string sp in scenes)
            {
                EditorSceneManager.OpenScene(sp, OpenSceneMode.Single);
                Debug.Log($"[CamProbe] SCENE {sp}");
                foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    string parent = c.transform.parent != null ? c.transform.parent.name : "-";
                    Debug.Log($"[CamProbe]  '{c.gameObject.name}' parent={parent} activeSelf={c.gameObject.activeSelf} enabled={c.enabled} targetTex={(c.targetTexture != null ? c.targetTexture.name : "null")} tag={c.gameObject.tag} fov={c.fieldOfView} pos={c.transform.position}");
                }
            }
        }
    }
}
