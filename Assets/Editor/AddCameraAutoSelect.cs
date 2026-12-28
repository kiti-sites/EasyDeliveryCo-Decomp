using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    public static class AddCameraAutoSelect
    {
        [MenuItem("Tools/Recovery/Add Camera AutoSelect To Scenes")]
        public static void Run()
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
                GameObject mover = null;
                foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (go.name == "CameraMover") { mover = go; break; }
                if (mover == null) { Debug.LogError($"[AddCameraAutoSelect] CameraMover not found in {sp}"); continue; }
                if (mover.GetComponent<CameraAutoSelect>() == null)
                    mover.AddComponent<CameraAutoSelect>();
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[AddCameraAutoSelect] added to CameraMover in {sp}");
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[AddCameraAutoSelect] done");
        }
    }
}
