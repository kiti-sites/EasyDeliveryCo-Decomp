using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    /// <summary>
    /// Headless playmode smoke test using the runtime SmokeRunner (quits by itself).
    /// -executeMethod EasyDeliveryRecovery.EditorTools.SmokeTest.RunMountainTown
    /// </summary>
    public static class SmokeTest
    {
        public static void RunMountainTown() => Run("Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity", "smoke_mountaintown.txt");
        public static void RunTitleScreen() => Run("Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity", "smoke_titlescreen.txt");
        public static void RunTrainIntro() => Run("Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity", "smoke_train.txt", 2.5f);

        public static void RunMountainTownNight()
        {
            EditorSceneManager.OpenScene("Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity", OpenSceneMode.Single);
            var go = new GameObject("SmokeRunner");
            var runner = go.AddComponent<SmokeRunner>();
            runner.OutFile = "smoke_night.txt";
            runner.Mode = "night";
            runner.Seconds = 8f;
            Debug.Log("[Smoke] entering playmode MountainTown NIGHT");
            EditorApplication.delayCall += () => EditorApplication.EnterPlaymode();
        }

        public static void RunFlow()
        {
            EditorSceneManager.OpenScene("Assets/sweatersDrive/Scenes/Menu/TitleScreen.unity", OpenSceneMode.Single);
            var go = new GameObject("SmokeRunner");
            var runner = go.AddComponent<SmokeRunner>();
            runner.OutFile = "smoke_flow.txt";
            runner.Mode = "flow";
            runner.Seconds = 20f;
            Debug.Log("[Smoke] entering playmode FLOW TitleScreen->MountainTown");
            EditorApplication.delayCall += () => EditorApplication.EnterPlaymode();
        }

        private static void Run(string scenePath, string outName, float seconds = 8f)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var go = new GameObject("SmokeRunner");
            var runner = go.AddComponent<SmokeRunner>();
            runner.OutFile = outName;
            runner.Seconds = seconds;
            Debug.Log($"[Smoke] entering playmode {scenePath} -> {outName}");
            // delayCall so playmode starts before batchmode auto-quit is processed.
            EditorApplication.delayCall += () => EditorApplication.EnterPlaymode();
        }
    }
}
