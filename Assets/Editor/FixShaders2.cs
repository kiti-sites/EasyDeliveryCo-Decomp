using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EasyDeliveryRecovery.EditorTools
{
    /// <summary>
    /// Shader-stub repair pass 2: remaps serialized shader references in ALL
    /// ScriptableObject/MonoBehaviour assets to real package shaders using
    /// Assets/Editor/shader_map.json (declared-name -> Packages/... path),
    /// recreates the URP PostProcessData asset with URP 17 defaults (its
    /// exported refs pointed at deleted stubs), preserving its GUID, then
    /// deletes the shadow stub shader files that were remapped.
    /// Game-specific ShaderGraph/EasyRoads/CTI/SSR stubs have no package
    /// equivalent and are kept (documented limitation).
    /// </summary>
    public static class FixShaders2
    {
        private static Dictionary<string, string> LoadMap()
        {
            var map = new Dictionary<string, string>();
            string file = "Assets/Editor/shader_map.json";
            if (!File.Exists(file)) return map;
            string json = File.ReadAllText(file);
            foreach (Match m in Regex.Matches(json, "\"([^\"]+)\"\\s*:\\s*\"(Packages/[^\"]+)\""))
            {
                string name = m.Groups[1].Value;
                if (name.Contains("CoreBlit")) continue; // documentation example, not the real pass shader
                map[name] = m.Groups[2].Value;
            }
            return map;
        }

        private static bool IsDummy(Shader shader)
        {
            if (shader == null) return false;
            string path = AssetDatabase.GetAssetPath(shader);
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) return false;
            try { return File.ReadAllText(path).Contains("DummyShaderTextExporter"); }
            catch { return false; }
        }

        [MenuItem("Tools/Recovery/Fix Stub Shaders Pass 2")]
        public static void FixAll()
        {
            var map = LoadMap();
            Debug.Log($"[FixShaders2] shader map entries: {map.Count}");

            Shader Resolve(string shaderName)
            {
                if (!map.TryGetValue(shaderName, out string pkgPath)) return null;
                return AssetDatabase.LoadAssetAtPath<Shader>(pkgPath);
            }

            int refs = 0;
            var stray = new HashSet<string>();
            foreach (string typeFilter in new[] { "t:MonoBehaviour", "t:ScriptableObject" })
            {
                foreach (string guid in AssetDatabase.FindAssets(typeFilter))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) continue;
                    var target = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
                    if (target == null) continue;
                    var so = new SerializedObject(target);
                    var it = so.GetIterator();
                    bool changed = false;
                    while (it.Next(true))
                    {
                        if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                        if (it.objectReferenceValue is Shader sh && IsDummy(sh))
                        {
                            var repl = Resolve(sh.name);
                            if (repl != null) { it.objectReferenceValue = repl; changed = true; refs++; }
                            else stray.Add(sh.name);
                        }
                    }
                    if (changed) { so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target); }
                }
            }
            Debug.Log($"[FixShaders2] serialized refs remapped (pass2): {refs}; kept dummy: {string.Join(", ", stray)}");

            // Recreate PostProcessData with URP 17 defaults (exported refs dangling after stub deletion).
            RecreatePostProcessData();

            int deletedStubs = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Shader"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.StartsWith("Assets/Shader/")) continue;
                var sh = AssetDatabase.LoadAssetAtPath<Shader>(path);
                if (sh != null && IsDummy(sh) && Resolve(sh.name) != null)
                {
                    AssetDatabase.DeleteAsset(path);
                    deletedStubs++;
                }
            }
            Debug.Log($"[FixShaders2] deleted shadow stubs (pass2): {deletedStubs}");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[FixShaders2] pass2 done");
        }

        private static void RecreatePostProcessData()
        {
            const string path = "Assets/MonoBehaviour/PostProcessData.asset";
            var existing = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
            if (existing == null) { Debug.LogWarning("[FixShaders2] PostProcessData.asset not found, skipping recreate"); return; }
            string oldGuid = AssetDatabase.AssetPathToGUID(path);
            AssetDatabase.DeleteAsset(path);
            var ppd = ScriptableObject.CreateInstance<PostProcessData>();
            AssetDatabase.CreateAsset(ppd, path);
            string metaPath = Path.Combine(Directory.GetCurrentDirectory(), path) + ".meta";
            if (!string.IsNullOrEmpty(oldGuid) && File.Exists(metaPath))
            {
                string meta = File.ReadAllText(metaPath);
                meta = Regex.Replace(meta, "guid: [0-9a-f]{32}", "guid: " + oldGuid);
                File.WriteAllText(metaPath, meta);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[FixShaders2] recreated PostProcessData with URP17 defaults, guid preserved: {oldGuid}");
        }
    }
}
