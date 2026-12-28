using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EasyDeliveryRecovery.EditorTools
{
    public static class LightingProbe
    {
        public static void Probe()
        {
            var rp = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            Debug.Log($"[LightProbe] RP asset: {(rp != null ? rp.name : "NULL")}");
            if (rp != null)
            {
                var so = new SerializedObject(rp);
                foreach (string prop in new[] { "m_MainLightShadowmapResolution", "m_AdditionalLightsShadowResolutionTier", "m_SupportsMainLightShadows", "m_SupportsAdditionalLightShadows", "m_ShadowDistance", "m_ShadowCascadeCount", "m_OpaqueDownsampling", "m_RenderScale", "m_MSAA", "m_EnableLODCrossFade" })
                {
                    var p = so.FindProperty(prop);
                    Debug.Log($"[LightProbe] RP {prop} = {(p != null ? p.intValue.ToString() + "/" + p.floatValue : "NOTFOUND")}");
                }
            }

            string[] scenes =
            {
                "Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity",
                "Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity",
            };
            foreach (string sp in scenes)
            {
                EditorSceneManager.OpenScene(sp, OpenSceneMode.Single);
                Debug.Log($"[LightProbe] SCENE {sp} fog={RenderSettings.fog} fogColor={RenderSettings.fogColor} fogStart={RenderSettings.fogStartDistance} fogEnd={RenderSettings.fogEndDistance} ambMode={RenderSettings.ambientMode} amb={RenderSettings.ambientLight} skybox={(RenderSettings.skybox != null ? RenderSettings.skybox.name + " shader=" + (RenderSettings.skybox.shader != null ? RenderSettings.skybox.shader.name : "null") : "null")}");
                foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (l.type == LightType.Directional)
                        Debug.Log($"[LightProbe]  DIR '{l.gameObject.name}' intensity={l.intensity} shadows={l.shadows} shadowStrength={l.shadowStrength} color={l.color} rot={l.transform.rotation.eulerAngles}");
                }
                foreach (var v in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    string comps = v.profile != null ? string.Join(",", v.profile.components) : "nullprofile";
                    Debug.Log($"[LightProbe]  VOL '{v.gameObject.name}' profile={(v.profile != null ? v.profile.name : "null")} weight={v.weight} isGlobal={v.isGlobal} comps={comps}");
                }
            }
        }
    }
}
