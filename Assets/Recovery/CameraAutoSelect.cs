using UnityEngine;

/// <summary>
/// Reconstruction utility (NOT original game code), added at the user's request:
/// automatically selects the correct gameplay camera, with fallback.
///
/// Background: the AssetRipper export lost builtin tag names, so no camera was
/// tagged MainCamera. Also, the editor Game view only displays cameras WITHOUT
/// a target texture (the gameplay camera renders into the MiniRenderer "Screen"
/// RT, so in the editor the visible display path is the "Camera Persp" rig
/// camera viewing the screen quad, e.g. the TitleScreen menus). Disabling it
/// leaves the editor with "no cameras rendering".
///
/// Behavior (per scene, on the CameraMover object), never disabling any camera:
///  1. Activates/enables the gameplay camera (child Camera of CameraMover) and
///     tags it "MainCamera" (Camera.main resolves to it; scripts that look up
///     Camera.main keep working).
///  2. Fallback ("mostrar o que tiver"): if no enabled camera without a target
///     texture exists (nothing would render in the Game view / a player build),
///     enable the "Camera Persp" display camera if present, otherwise enable
///     the first camera found in the scene.
///  3. Editor-only (gameplay scenes, not TitleScreen): clears the gameplay
///     camera's target texture so the editor Game view displays the 3D view
///     directly, and draws the MiniRenderer HUD RT (transparent background:
///     HUD/menus/prompts) over it via OnGUI. Player builds are unaffected
///     (the RT chain works as originally designed there).
/// </summary>
public sealed class CameraAutoSelect : MonoBehaviour
{
    private Camera _gameplayCam;
#if UNITY_EDITOR
    private RenderTexture _hudRt;
    private RenderTexture _pauseRt;
#endif

    private void Awake()
    {
        Apply();
    }

    private void Start()
    {
        Apply();
    }

    private void Apply()
    {
        var gameplayCam = GetComponentInChildren<Camera>(true);
        if (gameplayCam != null)
        {
            gameplayCam.gameObject.SetActive(true);
            gameplayCam.enabled = true;
            if (gameplayCam.gameObject.tag != "MainCamera")
                gameplayCam.gameObject.tag = "MainCamera";
            _gameplayCam = gameplayCam;
#if UNITY_EDITOR
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (sceneName != "TitleScreen" && gameplayCam.targetTexture != null)
            {
                // HUD/pause RTs are separate from the gameplay camera's RT:
                // overlay those (transparent background) over the direct view.
                foreach (var mr in FindObjectsByType<MiniRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (mr.rt == null) continue;
                    if (mr.rendererName != null && mr.rendererName.Contains("HUD")) _hudRt = mr.rt;
                    // Pause menus live in the "MiniMenu" RT (320x256) on the PauseMenuURP rig.
                    if (mr.rendererName != null && (mr.rendererName.Contains("Pause") || mr.rendererName.Contains("MiniMenu"))) _pauseRt = mr.rt;
                    if (mr.gameObject.name.Contains("HUD")) _hudRt ??= mr.rt;
                }
                Debug.Log($"[CameraAutoSelect] editor-only: gameplay camera now renders direct in scene '{sceneName}' (HUD overlay RT: {(_hudRt != null ? _hudRt.name : "none")}, pause RT: {(_pauseRt != null ? _pauseRt.name : "none")})");
                gameplayCam.targetTexture = null;
            }
#endif
        }

        // Fallback: guarantee at least one displayable camera (enabled, active,
        // no target texture) so the Game view / player always shows something.
        bool anyDisplayable = false;
        Camera firstCamera = null;
        Camera perspCamera = null;
        foreach (var c in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c == null) continue;
            firstCamera ??= c;
            if (c.gameObject.name == "Camera Persp") perspCamera = c;
            if (c.enabled && c.gameObject.activeInHierarchy && c.targetTexture == null)
                anyDisplayable = true;
        }

        if (!anyDisplayable)
        {
            var fallback = perspCamera != null ? perspCamera : firstCamera;
            if (fallback != null)
            {
                fallback.gameObject.SetActive(true);
                fallback.enabled = true;
                Debug.Log($"[CameraAutoSelect] no displayable camera found; enabled fallback '{fallback.gameObject.name}'");
            }
        }
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        // Editor-only HUD/menus overlay over the direct camera view.
        if (_gameplayCam == null) return;
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (sceneName == "TitleScreen") return;
        if (_hudRt != null) DrawFit(_hudRt);
        if (_pauseRt != null && PauseSystem.paused)
        {
            // Dim the scene behind the pause menu (the in-game backdrop sprite
            // lives on the rig and is not part of the RT feed).
            Color prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = prev;
            DrawFit(_pauseRt);
        }
    }

    private static void DrawFit(RenderTexture rt)
    {
        // Preserve the RT aspect instead of stretching it to the Game view.
        float screenAspect = (float)Screen.width / Screen.height;
        float rtAspect = (float)rt.width / rt.height;
        Rect rect;
        if (screenAspect > rtAspect)
        {
            float w = Screen.height * rtAspect;
            rect = new Rect((Screen.width - w) / 2f, 0, w, Screen.height);
        }
        else
        {
            float h = Screen.width / rtAspect;
            rect = new Rect(0, (Screen.height - h) / 2f, Screen.width, h);
        }
        GUI.DrawTexture(rect, rt);
    }
#endif
}
