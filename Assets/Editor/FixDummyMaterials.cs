using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    /// <summary>
    /// Remaps materials whose shader is an AssetRipper dummy stub (renders flat
    /// white, ignoring lights/textures) to the closest real URP shader, copying
    /// every property that exists on both shaders (textures, colors, floats).
    /// This restores readable differing surfaces for the game-specific
    /// ShaderGraphs that the free AssetRipper cannot decompile (TestingShader,
    /// FluffySnow, SnowDeform, CarDamage, EasyRoads surfaces, Fire,
    /// AlphaMask). Original shader effects (snow deformation, car damage
    /// shading, road fade) are lost — documented adaptation, no new assets.
    /// Run via: Tools/Recovery/Fix Dummy Materials
    /// </summary>
    public static class FixDummyMaterials
    {
        private static readonly Dictionary<string, string> RemapTargets = new Dictionary<string, string>
        {
            { "Shader Graphs/TestingShader", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "Shader Graphs/FluffySnow", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "Shader Graphs/SnowDeform", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "Shader Graphs/CarDamage", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "EasyRoads3D/ER Road", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "EasyRoads3D/Dirt Road Fade In - Outd Fade In - Out", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "EasyRoads3D/ER Edit Mode Surface", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            { "Shader Graphs/Fire", "Packages/com.unity.render-pipelines.universal/Shaders/Unlit.shader" },
            { "Unlit/AlphaMask", "Packages/com.unity.render-pipelines.universal/Shaders/Unlit.shader" },
        };

        private static bool IsDummy(Shader shader)
        {
            if (shader == null) return false;
            string path = AssetDatabase.GetAssetPath(shader);
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) return false;
            try { return File.ReadAllText(path).Contains("DummyShaderTextExporter"); }
            catch { return false; }
        }

        [MenuItem("Tools/Recovery/Fix Dummy Materials")]
        public static void FixAll()
        {
            int fixedCount = 0;
            var perShader = new Dictionary<string, int>();
            foreach (string guid in AssetDatabase.FindAssets("t:Material"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == null || !IsDummy(mat.shader)) continue;
                if (!RemapTargets.TryGetValue(mat.shader.name, out string targetPath)) continue;
                var target = AssetDatabase.LoadAssetAtPath<Shader>(targetPath);
                if (target == null) { Debug.LogWarning($"[FixDummyMaterials] target shader missing: {targetPath}"); continue; }

                string oldName = mat.shader.name;
                // Snapshot source property values by name.
                var values = new Dictionary<string, object>();
                int propCount = ShaderUtil.GetPropertyCount(mat.shader);
                for (int i = 0; i < propCount; i++)
                {
                    string pname = ShaderUtil.GetPropertyName(mat.shader, i);
                    var ptype = ShaderUtil.GetPropertyType(mat.shader, i);
                    object v = ptype switch
                    {
                        ShaderUtil.ShaderPropertyType.Color => (object)mat.GetColor(pname),
                        ShaderUtil.ShaderPropertyType.Vector => (object)mat.GetVector(pname),
                        ShaderUtil.ShaderPropertyType.Float => (object)mat.GetFloat(pname),
                        ShaderUtil.ShaderPropertyType.Range => (object)mat.GetFloat(pname),
                        ShaderUtil.ShaderPropertyType.TexEnv => (object)mat.GetTexture(pname),
                        _ => null,
                    };
                    if (v != null) values[pname] = v;
                }

                mat.shader = target;

                int destCount = ShaderUtil.GetPropertyCount(target);
                for (int i = 0; i < destCount; i++)
                {
                    string pname = ShaderUtil.GetPropertyName(target, i);
                    if (!values.TryGetValue(pname, out object v)) continue;
                    var ptype = ShaderUtil.GetPropertyType(target, i);
                    switch (ptype)
                    {
                        case ShaderUtil.ShaderPropertyType.Color when v is Color c: mat.SetColor(pname, c); break;
                        case ShaderUtil.ShaderPropertyType.Vector when v is Vector4 vec: mat.SetVector(pname, vec); break;
                        case ShaderUtil.ShaderPropertyType.Float when v is float f: mat.SetFloat(pname, f); break;
                        case ShaderUtil.ShaderPropertyType.Range when v is float rf: mat.SetFloat(pname, rf); break;
                        case ShaderUtil.ShaderPropertyType.TexEnv when v is Texture tex: mat.SetTexture(pname, tex); break;
                    }
                }

                EditorUtility.SetDirty(mat);
                fixedCount++;
                perShader[oldName] = perShader.TryGetValue(oldName, out int n) ? n + 1 : 1;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            foreach (var kv in perShader)
                Debug.Log($"[FixDummyMaterials] {kv.Key} -> URP shader : {kv.Value} materials");
            Debug.Log($"[FixDummyMaterials] done. Total remapped: {fixedCount}. Re-enter Play mode to see the result.");
        }
    }
}
