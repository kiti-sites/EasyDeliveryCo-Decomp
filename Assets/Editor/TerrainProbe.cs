using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    public static class TerrainProbe
    {
        public static void Probe()
        {
            string[] paths =
            {
                "Assets/TerrainData/New Terrain.asset",
                "Assets/TerrainData/TerrainData_0508ff04-c2fa-4004-a1ba-e24028da4715.asset",
                "Assets/TerrainData/TerrainData_106aa939-d786-4155-91cb-139483a65319.asset",
                "Assets/TerrainData/TerrainData_8edb8e35-af03-4e17-93e8-7518a724cf02.asset",
            };
            foreach (string p in paths)
            {
                var td = AssetDatabase.LoadAssetAtPath<TerrainData>(p);
                var any = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p);
                var all = AssetDatabase.LoadAllAssetsAtPath(p);
                var imp = AssetImporter.GetAtPath(p);
                Debug.Log($"[TerrainProbe] {p}: TerrainData={(td != null ? ("size=" + td.size + " alphaH=" + td.alphamapHeight) : "NULL")} anyType={(any != null ? any.GetType().FullName : "NULL")} allCount={all.Length} importer={(imp != null ? imp.GetType().Name : "NULL")} mainType={AssetDatabase.GetMainAssetTypeAtPath(p)}");
                foreach (var a in all)
                    Debug.Log($"[TerrainProbe]   subasset {a.GetType().FullName} name={a.name}");
            }

            var scene = EditorSceneManager.OpenScene("Assets/sweatersDrive/Scenes/MountainTown/MountainTown.unity", OpenSceneMode.Single);
            foreach (var t in Object.FindObjectsByType<Terrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Debug.Log($"[TerrainProbe] Terrain GO={t.gameObject.name} terrainData={(t.terrainData != null ? t.terrainData.name : "NULL")} size={(t.terrainData != null ? t.terrainData.size.ToString() : "-")}");
            }
            // Car / player objects presence in edit mode
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string n = go.name;
                if (n == "Car" || n.Contains("DogGuy") || n.Contains("SnowCat") || n.Contains("playerSpawn") || n.Contains("sCarController"))
                {
                    var rends = go.GetComponentsInChildren<Renderer>(true);
                    string sh = (rends.Length > 0 && rends[0].sharedMaterial != null && rends[0].sharedMaterial.shader != null) ? rends[0].sharedMaterial.shader.name : "-";
                    Debug.Log($"[TerrainProbe] OBJ {n} active={go.activeSelf} pos={go.transform.position} renderers={rends.Length} firstShader={sh}");
                }
            }
            Debug.Log("[TerrainProbe] done");
        }
    }
}
