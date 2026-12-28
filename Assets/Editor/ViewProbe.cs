using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    public static class ViewProbe
    {
        public static void ProbeTrain()
        {
            EditorSceneManager.OpenScene("Assets/sweatersDrive/Scenes/Menu/TrainIntro.unity", OpenSceneMode.Single);
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "shots_train");
            Directory.CreateDirectory(dir);
            RenderAt(dir, "front", new Vector3(-140f, 152f, 60f), new Vector3(-160f, 150f, 30f));
            RenderAt(dir, "inside", new Vector3(-155f, 150.5f, 32f), new Vector3(-140f, 150f, 32f));
            RenderAt(dir, "side", new Vector3(-155f, 160f, 90f), new Vector3(-155f, 150f, 30f));
            RenderAt(dir, "gamecampos", new Vector3(-626f, 156f, 192f), new Vector3(-500f, 156f, 192f));
            Debug.Log("[ViewProbe] done train");
        }

        private static void RenderAt(string dir, string name, Vector3 pos, Vector3 lookAt)
        {
            var go = new GameObject("ViewProbeCam");
            go.transform.position = pos;
            go.transform.LookAt(lookAt);
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 60f;
            var rt = new RenderTexture(640, 360, 24);
            cam.targetTexture = rt;
            cam.Render();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(640, 360, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, 640, 360), 0, 0);
            tex.Apply();
            string path = Path.Combine(dir, name + ".png");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = prev;
            Debug.Log($"[ViewProbe] {name} -> {path}");
            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }
    }
}
