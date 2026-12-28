using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Reconstruction smoke-test runner (runtime). Added to the scene only by SmokeTest in the editor; not part of gameplay.</summary>
public sealed class SmokeRunner : MonoBehaviour
{
    public float Seconds = 8f;
    public string OutFile = "smoke_runtime.txt";
    public string Mode = "";

    private float _t;
    private bool _done;
    private bool _loaded, _shot1, _shot2, _createdPlayer, _nightSet;

    private void LogTransitionState(string tag)
    {
        foreach (var scc in FindObjectsByType<sCameraController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var tf = typeof(sCameraController).GetField("target");
            var tgt = tf != null ? tf.GetValue(scc) as Transform : null;
            _logs.Add($"[Flow:{tag}] sCameraController GO={scc.gameObject.name} enabled={scc.enabled} activeHier={scc.gameObject.activeInHierarchy} target={(tgt != null ? tgt.name : "NULL")} pos={scc.transform.position}");
        }
        var st = FindObjectsByType<SceneTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (st.Length == 0) { _logs.Add($"[Flow:{tag}] no SceneTransition instance"); return; }
        var f = typeof(SceneTransition).GetField("sr", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var sr = f != null ? f.GetValue(st[0]) as SpriteRenderer : null;
        _logs.Add($"[Flow:{tag}] SceneTransition GO={st[0].gameObject.name} active={st[0].gameObject.activeInHierarchy} srColor={(sr != null ? sr.color.ToString() : "null")} srSprite={(sr != null && sr.sprite != null ? sr.sprite.name : "null")} loading={SceneTransition.loadingScene}");
    }
    private readonly List<string> _logs = new List<string>();

    private void Awake()
    {
        Application.logMessageReceived += OnLog;
        DontDestroyOnLoad(gameObject);
    }

    private void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception)
        {
            string first = "";
            if (!string.IsNullOrEmpty(stackTrace))
            {
                int i = stackTrace.IndexOf('\n');
                first = i >= 0 ? stackTrace.Substring(0, i) : stackTrace;
            }
            _logs.Add($"[{type}] {condition} | {first}");
        }
    }

    private bool _testedPause;

    private void Update()
    {
        if (_done) return;
        _t += Time.unscaledDeltaTime;
        if (_t >= 4f && !_testedPause)
        {
            _testedPause = true;
            try
            {
                var ss = FindObjectsByType<ScreenSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                _logs.Add($"[SmokePauseTest] ScreenSystems found={ss.Length} pausedBefore={PauseSystem.paused}");
                if (ss.Length > 0)
                {
                    ss[0].OpenMenu();
                    _logs.Add($"[SmokePauseTest] after OpenMenu paused={PauseSystem.paused} timeScale={Time.timeScale}");
                    ss[0].OpenMenu();
                    _logs.Add($"[SmokePauseTest] after OpenMenu#2 paused={PauseSystem.paused} timeScale={Time.timeScale}");
                }
            }
            catch (Exception e) { _logs.Add($"[SmokePauseTest] EXCEPTION {e.Message}"); }
        }
        if (Mode == "night" && _t >= 1f && !_nightSet)
        {
            _nightSet = true;
            foreach (var dn in FindObjectsByType<sDayNightCycle>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                dn.time = 0.92f;
                _logs.Add($"[NightTest] set sDayNightCycle.time=0.92 on {dn.gameObject.name}");
            }
        }
        if (_t >= 5f && !_createdPlayer)
        {
            _createdPlayer = true;
            try
            {
                var pms = FindObjectsByType<PlayerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                _logs.Add($"[CreatePlayerTest] PlayerManagers={pms.Length} keyboard={(Keyboard.current != null ? "ok" : "null")}");
                if (pms.Length > 0 && Keyboard.current != null)
                {
                    var created = pms[0].CreatePlayer(Keyboard.current);
                    _logs.Add($"[CreatePlayerTest] created={(created != null ? created.name : "NULL")}");
                }
            }
            catch (Exception e) { _logs.Add($"[CreatePlayerTest] EXCEPTION {e}"); }
        }
        if (Mode == "flow")
        {
            if (_t >= 3f && !_loaded)
            {
                _loaded = true;
                var intros = FindObjectsByType<IntroDotExe>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                _logs.Add($"[Flow] t={_t:F1} IntroDotExe found={intros.Length} activeScene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}");
                if (intros.Length > 0)
                {
                    var mi = typeof(IntroDotExe).GetMethod("LoadIntro", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    _logs.Add($"[Flow] invoking LoadIntro via reflection: {mi != null}");
                    mi?.Invoke(intros[0], null);
                }
                else SceneTransition.LoadScene(1);
            }
            if (_t >= 6f && !_shot1)
            {
                _shot1 = true;
                _logs.Add($"[Flow] t={_t:F1} capture1 scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}");
                LogTransitionState("t6");
                CaptureShots();
            }
            if (_t >= 11f && !_shot2)
            {
                _shot2 = true;
                _logs.Add($"[Flow] t={_t:F1} capture2 scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}");
                LogTransitionState("t11");
                CaptureShots();
            }
        }
        if (_t < Seconds) return;
        _done = true;
        Collect();
        string path = Path.Combine(Application.dataPath, "..", OutFile);
        try { File.WriteAllLines(path, _logs); } catch (Exception e) { Debug.LogError($"[SmokeRunner] write failed {e.Message}"); }
        Application.logMessageReceived -= OnLog;
        Application.Quit();
    }

    private void CaptureShots()
    {
        string dir = Path.Combine(Application.dataPath, "..", "shots");
        try { Directory.CreateDirectory(dir); } catch { return; }
        int idx = 0;
        // MiniRenderer render textures (the in-game screen)
        foreach (var mr in FindObjectsByType<MiniRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (mr.rt == null) { _logs.Add($"SHOT MiniRenderer '{mr.name}' rt=NULL"); continue; }
            SaveRT(mr.rt, Path.Combine(dir, $"minirenderer_{idx}_{mr.name}.png"));
            _logs.Add($"SHOT minirenderer_{idx}_{mr.name}.png rt={mr.rt.width}x{mr.rt.height}");
            idx++;
        }
        // Each active camera rendered to a temp target
        foreach (var cam in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!cam.enabled || !cam.gameObject.activeInHierarchy) continue;
            var tmp = new RenderTexture(640, 360, 24);
            var prev = cam.targetTexture;
            cam.targetTexture = tmp;
            cam.Render();
            SaveRT(tmp, Path.Combine(dir, $"cam_{idx}_{cam.gameObject.name}.png"));
            _logs.Add($"SHOT cam_{idx}_{cam.gameObject.name}.png pos={cam.transform.position} fov={cam.fieldOfView} culling={Convert.ToString(cam.cullingMask, 2)} prevTarget={(prev != null ? prev.name : "null")}");
            cam.targetTexture = prev;
            tmp.Release();
            Destroy(tmp);
            idx++;
        }
    }

    private static void SaveRT(RenderTexture rt, string path)
    {
        var prevActive = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        RenderTexture.active = prevActive;
        Destroy(tex);
    }

    private void Collect()
    {
        _logs.Insert(0, $"SCENE {UnityEngine.SceneManagement.SceneManager.GetActiveScene().path} paused={PauseSystem.paused} timeScale={Time.timeScale}");
        int goCount = 0, rend = 0, activeRend = 0;
        var keywords = new[] { "car", "truck", "dog", "cat", "player", "shop" };
        foreach (var go in FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            goCount++;
            foreach (var r in go.GetComponents<Renderer>()) { rend++; if (r.enabled && go.activeInHierarchy) activeRend++; }
            string lower = go.name.ToLowerInvariant();
            foreach (string k in keywords)
            {
                if (!lower.Contains(k)) continue;
                var rends = go.GetComponentsInChildren<Renderer>(true);
                string sh = (rends.Length > 0 && rends[0].sharedMaterial != null && rends[0].sharedMaterial.shader != null) ? rends[0].sharedMaterial.shader.name : "-";
                _logs.Add($"OBJ '{go.name}' activeSelf={go.activeSelf} activeHier={go.activeInHierarchy} pos={go.transform.position} renderers={rends.Length} firstShader={sh}");
                break;
            }
        }
        _logs.Add($"TOTAL GO={goCount} Renderers={rend} ActiveRenderers={activeRend}");
        _logs.Add($"Camera.main={(Camera.main != null ? Camera.main.transform.position.ToString() : "NULL")}");
        foreach (var c in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            _logs.Add($"CAM '{c.gameObject.name}' enabled={c.enabled} activeHier={c.gameObject.activeInHierarchy} targetTex={(c.targetTexture != null ? c.targetTexture.name : "null")} depth={c.depth} fov={c.fieldOfView} pos={c.transform.position}");
        _logs.Add($"sInputManager.players={(sInputManager.players != null ? sInputManager.players.Length.ToString() : "NULL")}");
        CaptureShots();
        foreach (var t in FindObjectsByType<Terrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            _logs.Add($"TERRAIN {t.gameObject.name} data={(t.terrainData != null ? t.terrainData.name : "NULL")}");
    }
}
