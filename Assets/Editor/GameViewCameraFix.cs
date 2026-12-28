using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    /// <summary>
    /// Editor-only utility (added at the user's request): when entering Play
    /// mode, forces the Game view's selected camera back to the scene's
    /// MainCamera. The Game view persists a manually selected camera across
    /// scenes; in this project that can leave it on "Camera Persp" (the pause
    /// menu rig camera parked at the origin), which renders black in
    /// MountainTown/TrainIntro while working fine in TitleScreen.
    /// Uses reflection on internal GameView fields and fails silently/logged
    /// if the Unity 6000.7 internal layout differs.
    /// </summary>
    [InitializeOnLoad]
    public static class GameViewCameraFix
    {
        static GameViewCameraFix()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                // Delay one tick so the scene's cameras are awake/tagged.
                EditorApplication.delayCall += SelectMainCameraInGameViews;
            }
        }

        [MenuItem("Tools/Recovery/Select Main Camera In Game View")]
        public static void SelectMainCameraInGameViews()
        {
            var main = Camera.main;
            if (main == null)
            {
                Debug.LogWarning("[GameViewFix] Camera.main is null right now (scene may still be loading); retry in a second.");
                return;
            }

            Type gameViewType = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                gameViewType = asm.GetType("UnityEditor.GameView");
                if (gameViewType != null) break;
            }
            if (gameViewType == null)
            {
                Debug.LogWarning("[GameViewFix] UnityEditor.GameView type not found; do it manually via the Game view camera dropdown.");
                return;
            }

            int fixedCount = 0;
            foreach (var gv in Resources.FindObjectsOfTypeAll(gameViewType))
            {
                if (TrySetSelectedCamera(gv, main)) fixedCount++;
            }
            Debug.Log(fixedCount > 0
                ? $"[GameViewFix] Game view camera set to MainCamera ({main.gameObject.name})."
                : "[GameViewFix] Could not set the Game view camera via reflection on this Unity version; select 'Main Camera' in the Game view dropdown (top-left).");
        }

        private static bool TrySetSelectedCamera(UnityEngine.Object gameView, Camera main)
        {
            Type t = gameView.GetType();
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

            // Common internal layouts across Unity versions: field m_Camera / property camera.
            foreach (string fieldName in new[] { "m_Camera", "selectedCamera" })
            {
                FieldInfo f = t.GetField(fieldName, flags);
                if (f != null && f.FieldType == typeof(Camera))
                {
                    f.SetValue(gameView, main);
                    Repaint(gameView, t);
                    return true;
                }
            }
            foreach (string propName in new[] { "camera", "selectedCamera" })
            {
                PropertyInfo p = t.GetProperty(propName, flags);
                if (p != null && p.CanWrite && p.PropertyType == typeof(Camera))
                {
                    p.SetValue(gameView, main);
                    Repaint(gameView, t);
                    return true;
                }
            }
            return false;
        }

        private static void Repaint(UnityEngine.Object gameView, Type t)
        {
            foreach (string methodName in new[] { "Repaint", "OnGUI" })
            {
                MethodInfo m = t.GetMethod(methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
                if (m != null && methodName == "Repaint") { m.Invoke(gameView, null); return; }
            }
            if (gameView is EditorWindow ew) ew.Repaint();
        }
    }
}
