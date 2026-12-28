using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EasyDeliveryRecovery.EditorTools
{
    public static class LightDumpProbe
    {
        public static void Probe()
        {
            var rp = GraphicsSettingsHelper.Rp();
            if (rp != null)
            {
                var so = new SerializedObject(rp);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                {
                    string n = it.propertyPath.ToLowerInvariant();
                    if (n.Contains("light") && n.Contains("intens") || n.Contains("legacy") || n.Contains("physical"))
                        Debug.Log($"[LightDump] RP {it.propertyPath} = {it.intValue}/{it.floatValue}/{it.boolValue}");
                }
            }
            foreach (string sp in new[]
            {
                "Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity",
                "Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity",
            })
            {
                EditorSceneManager.OpenScene(sp, OpenSceneMode.Single);
                Debug.Log($"[LightDump] SCENE {sp}");
                foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (!l.gameObject.activeInHierarchy) continue;
                    Debug.Log($"[LightDump]  {l.type} '{l.gameObject.name}' int={l.intensity} range={l.range} color={l.color} pos={l.transform.position}");
                }
                foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (!c.enabled || !c.gameObject.activeInHierarchy) continue;
                    var uac = c.GetComponent<UniversalAdditionalCameraData>();
                    string camType = "noUAC";
                    if (uac != null)
                    {
                        var so2 = new SerializedObject(uac);
                        var pt = so2.FindProperty("m_CameraType");
                        camType = pt != null ? pt.enumValueIndex.ToString() : "?";
                    }
                    Debug.Log($"[LightDump]  CAM '{c.gameObject.name}' parent={(c.transform.parent != null ? c.transform.parent.name : "-")} near={c.nearClipPlane} far={c.farClipPlane} type={camType} target={(c.targetTexture != null ? c.targetTexture.name : "null")}");
                }
            }
        }

        private static class GraphicsSettingsHelper
        {
            public static UniversalRenderPipelineAsset Rp() => GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
        }
    }
}
