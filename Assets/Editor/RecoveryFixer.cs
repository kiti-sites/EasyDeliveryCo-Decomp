using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EasyDeliveryRecovery.EditorTools
{
    /// <summary>
    /// One-time reconstruction fixes for the AssetRipper-exported project.
    /// 1) Remaps materials whose shader is an AssetRipper dummy stub to the
    ///    equivalent package shader of the same name (URP/TMP built-ins).
    ///    Game-specific ShaderGraph shaders have no package equivalent and
    ///    are kept as exported (documented limitation).
    /// 2) Deletes the exported URP global-settings assets (URP 14 format;
    ///    Unity regenerates URP 17 defaults).
    /// 3) Rewrites Build Settings scene GUIDs (export had a duplicate GUID).
    /// </summary>
    public static class RecoveryFixer
    {
        private static bool IsDummyStub(Shader shader)
        {
            if (shader == null) return false;
            string path = AssetDatabase.GetAssetPath(shader);
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) return false;
            try
            {
                string text = File.ReadAllText(path);
                return text.Contains("DummyShaderTextExporter");
            }
            catch { return false; }
        }

        [MenuItem("Tools/Recovery/Fix Exported Project")]
        public static void FixAll()
        {
            // ---- 1. Remap dummy-stub materials to package shaders where possible
            var remappedNames = new HashSet<string>();
            int remapped = 0, keptDummy = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Material"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == null) continue;
                if (!IsDummyStub(mat.shader)) continue;

                string shaderName = mat.shader.name;
                // Explicit TMP equivalents from TMP Essential Resources (same shader names).
                var tmpMap = new Dictionary<string, string>
                {
                    { "TextMeshPro/Distance Field", "Assets/TextMesh Pro/Shaders/TMP_SDF.shader" },
                    { "TextMeshPro/Mobile/Distance Field", "Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile.shader" },
                    { "TextMeshPro/Sprite", "Assets/TextMesh Pro/Shaders/TMP_Sprite.shader" },
                    { "TextMeshPro/Bitmap", "Assets/TextMesh Pro/Shaders/TMP_Bitmap.shader" },
                    { "TextMeshPro/Mobile/Bitmap", "Assets/TextMesh Pro/Shaders/TMP_Bitmap-Mobile.shader" },
                    { "TextMeshPro/Bitmap Custom Atlas", "Assets/TextMesh Pro/Shaders/TMP_Bitmap-Custom-Atlas.shader" },
                };
                Shader pkg = null;
                if (tmpMap.TryGetValue(shaderName, out string tmpPath))
                    pkg = AssetDatabase.LoadAssetAtPath<Shader>(tmpPath);
                pkg ??= Shader.Find(shaderName);
                // Equivalent real shader: found, and not the dummy stub itself
                // (package shaders live under Packages/, TMP essentials under Assets/TextMesh Pro/).
                bool pkgIsPackage = pkg != null && pkg != mat.shader;
                if (pkgIsPackage)
                {
                    mat.shader = pkg;
                    EditorUtility.SetDirty(mat);
                    remapped++;
                    remappedNames.Add(shaderName);
                }
                else keptDummy++;
            }
            Debug.Log($"[RecoveryFixer] Materials remapped to package shaders: {remapped}; kept dummy (no package equivalent): {keptDummy}");
            foreach (var n in remappedNames) Debug.Log($"[RecoveryFixer]   remapped shader name: {n}");
            AssetDatabase.SaveAssets();

            // ---- 2. Delete only the duplicate exported URP global settings.
            // Unity regenerates a proper URP 17 asset at Assets/UniversalRenderPipelineGlobalSettings.asset
            // when the map entry is missing; that regenerated asset must be kept.
            foreach (string p in new[]
            {
                "Assets/MonoBehaviour/UniversalRenderPipelineGlobalSettings.asset",
            })
            {
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p) != null)
                {
                    AssetDatabase.DeleteAsset(p);
                    Debug.Log($"[RecoveryFixer] Deleted exported global settings: {p}");
                }
            }

            // ---- 3. Delete now-unused dummy stub shader files for remapped names
            int deletedShaders = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Shader"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.StartsWith("Assets/Shader/")) continue;
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                if (shader != null && remappedNames.Contains(shader.name) && IsDummyStub(shader))
                {
                    AssetDatabase.DeleteAsset(path);
                    deletedShaders++;
                }
            }
            Debug.Log($"[RecoveryFixer] Deleted dummy stub shaders: {deletedShaders}");

            // ---- 4. Rewrite build settings with correct scene GUIDs
            string[] scenePaths =
            {
                "Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity",
                "Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity",
                "Assets/sweatersDrive/Scenes/EndlessHalls/EndlessHalls.unity",
                "Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity",
            };
            var scenes = new List<EditorBuildSettingsScene>();
            foreach (string sp in scenePaths)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(sp) == null)
                    Debug.LogError($"[RecoveryFixer] Scene missing: {sp}");
                else
                    scenes.Add(new EditorBuildSettingsScene(sp, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[RecoveryFixer] FixAll done.");
        }

        /// <summary>Imports TMP Essential Resources (real TMP SDF shaders/fonts) from the UGUI package.</summary>
        [MenuItem("Tools/Recovery/Import TMP Essentials")]
        public static void ImportTmpEssentials()
        {
            string[] dirs = Directory.GetDirectories("Library/PackageCache", "com.unity.ugui@*");
            if (dirs.Length == 0) { Debug.LogError("[RecoveryFixer] UGUI package cache not found."); return; }
            string pkg = Path.Combine(dirs[0], "Package Resources", "TMP Essential Resources.unitypackage");
            if (!File.Exists(pkg)) { Debug.LogError($"[RecoveryFixer] TMP package not found: {pkg}"); return; }
            AssetDatabase.ImportPackage(pkg.Replace('\\', '/'), false);
            Debug.Log("[RecoveryFixer] TMP Essential Resources imported.");
        }

        /// <summary>Opens every build scene and reports missing scripts/components and root object counts.</summary>
        [MenuItem("Tools/Recovery/Validate Scenes")]
        public static void ValidateScenes()
        {
            string[] scenePaths =
            {
                "Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity",
                "Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity",
                "Assets/sweatersDrive/Scenes/EndlessHalls/EndlessHalls.unity",
                "Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity",
            };
            foreach (string sp in scenePaths)
            {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(sp, UnityEditor.SceneManagement.OpenSceneMode.Single);
                int roots = scene.rootCount;
                int missingScripts = 0, missingComponents = 0, totalComponents = 0;
                foreach (var go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    foreach (var c in go.GetComponents<Component>())
                    {
                        totalComponents++;
                        // Missing scripts surface as null entries in GetComponents results.
                        if (c == null) missingComponents++;
                    }
                }
                Debug.Log($"[RecoveryValidate] {sp}: roots={roots} components={totalComponents} nullComponents={missingComponents} nullScripts={missingScripts}");
            }
        }
    }
}
