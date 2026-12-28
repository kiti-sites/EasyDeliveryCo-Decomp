using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace EasyDeliveryRecovery.EditorTools
{
    /// <summary>
    /// Rebuilds the 4 TerrainData assets from GLB heightfields exported by
    /// AssetRipper PrimaryContent (the binary .asset exports do not load in
    /// Unity 6000.7). Geometry is exact (validated against scene object
    /// heights); GUIDs are preserved so scene/prefab references keep working.
    /// Splat alphamaps are approximated with a single base snow layer because
    /// the binary splat databases are unreadable (documented limitation).
    /// Heights file order: rows of z, x fastest (validated: Car height ~1m diff).
    /// </summary>
    public static class RebuildTerrains
    {
        private static readonly (string Prefix, string AssetPath)[] Terrains =
        {
            ("24fb932e", "Assets/TerrainData/New Terrain.asset"),
            ("54c99858", "Assets/TerrainData/TerrainData_0508ff04-c2fa-4004-a1ba-e24028da4715.asset"),
            ("8aaea87f", "Assets/TerrainData/TerrainData_106aa939-d786-4155-91cb-139483a65319.asset"),
            ("68785c99", "Assets/TerrainData/TerrainData_8edb8e35-af03-4e17-93e8-7518a724cf02.asset"),
        };

        private static TerrainLayer MakeLayer(string path, string diffusePath, string normalPath, Vector2 tile, float normalScale)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if (existing != null) return existing;
            var layer = new TerrainLayer
            {
                diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(diffusePath),
                normalMapTexture = normalPath != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath) : null,
                tileSize = tile,
                tileOffset = Vector2.zero,
                normalScale = normalScale,
                specular = Color.black,
                metallic = 0f,
                smoothness = 0f,
            };
            AssetDatabase.CreateAsset(layer, path);
            return layer;
        }

        [MenuItem("Tools/Recovery/Rebuild TerrainData From GLB Heights")]
        public static void Rebuild()
        {
            const int res = 513;
            string dir = "Assets/TerrainData";

            // Exported .terrainlayer YAMLs do not load in 6000.7; recreate equivalent
            // layer assets from the same exported textures/values (documented).
            var layers = new[]
            {
                MakeLayer("Assets/TerrainData/Layer_NewSnow.asset", "Assets/Texture2D/snow01.png", "Assets/Texture2D/12837-normal.png", new Vector2(10, 10), 0.1f),
                MakeLayer("Assets/TerrainData/Layer_GrassRock.asset", "Assets/Texture2D/snow-road_ao_1k.png", "Assets/Texture2D/12837-normal.png", new Vector2(10, 10), 0.25f),
                MakeLayer("Assets/TerrainData/Layer_Cliff.asset", "Assets/Texture2D/Cliff (Layered Rock) Snowy.png", null, new Vector2(40, 20), 1f),
            };

            foreach (var (prefix, assetPath) in Terrains)
            {
                string f32 = AssetDatabase.GUIDToAssetPath(AssetDatabase.AssetPathToGUID(assetPath));
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
                string heightsFile = Path.Combine(Directory.GetCurrentDirectory(), dir, prefix + ".f32");
                string metaJson = Path.Combine(Directory.GetCurrentDirectory(), dir, prefix + ".meta.json");
                if (!File.Exists(heightsFile)) { Debug.LogError($"[RebuildTerrains] missing {heightsFile}"); continue; }

                float sizeY = 500f;
                if (File.Exists(metaJson))
                {
                    var m = Regex.Match(File.ReadAllText(metaJson), "\"sizeY\"\\s*:\\s*([0-9.]+)");
                    if (m.Success) sizeY = float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                }

                byte[] raw = File.ReadAllBytes(heightsFile);
                var heights = new float[res, res];
                // SetHeights indexes the array as [z, x] in Unity 6000.7 (validated empirically).
                for (int z = 0; z < res; z++)
                    for (int x = 0; x < res; x++)
                    {
                        float y = BitConverter.ToSingle(raw, (z * res + x) * 4);
                        heights[z, x] = Mathf.Clamp01(y / sizeY);
                    }

                string oldGuid = AssetDatabase.AssetPathToGUID(assetPath);
                AssetDatabase.DeleteAsset(assetPath);
                var td = new TerrainData();
                td.heightmapResolution = res;
                td.size = new Vector3(1000f, sizeY, 1000f);
                td.SetHeights(0, 0, heights);

                var validLayers = new System.Collections.Generic.List<TerrainLayer>();
                foreach (var l in layers) if (l != null) validLayers.Add(l);
                if (validLayers.Count > 0)
                {
                    td.terrainLayers = validLayers.ToArray();
                    int aRes = td.alphamapResolution;
                    var alphamaps = new float[aRes, aRes, validLayers.Count];
                    // Slope-based blend (original splat data is in the unreadable binary):
                    // flat = snow layer, mid = grass/rock, steep = cliff. Derived from
                    // the exact GLB geometry, using only the original exported layers.
                    const float worldSize = 1000f;
                    float cell = worldSize / (res - 1);
                    float H(int x, int z)
                    {
                        x = Mathf.Clamp(x, 0, res - 1); z = Mathf.Clamp(z, 0, res - 1);
                        return heights[z, x] * sizeY;
                    }
                    for (int z = 0; z < aRes; z++)
                        for (int x = 0; x < aRes; x++)
                        {
                            float u = (x + 0.5f) / aRes * (res - 1);
                            float v = (z + 0.5f) / aRes * (res - 1);
                            int ix = Mathf.Clamp(Mathf.RoundToInt(u), 1, res - 2);
                            int iz = Mathf.Clamp(Mathf.RoundToInt(v), 1, res - 2);
                            float dx = (H(ix + 1, iz) - H(ix - 1, iz)) / (2f * cell);
                            float dz = (H(ix, iz + 1) - H(ix, iz - 1)) / (2f * cell);
                            float ny = 1f / Mathf.Sqrt(dx * dx + 1f + dz * dz); // normal.y
                            float slope = 1f - ny;
                            float cliffW = Mathf.SmoothStep(0.22f, 0.42f, slope);
                            float midW = Mathf.SmoothStep(0.05f, 0.22f, slope) * (1f - cliffW);
                            float snowW = Mathf.Clamp01(1f - cliffW - midW);
                            float sum = snowW + midW + cliffW;
                            if (validLayers.Count > 0) alphamaps[x, z, 0] = snowW / sum;
                            if (validLayers.Count > 1) alphamaps[x, z, 1] = midW / sum;
                            if (validLayers.Count > 2) alphamaps[x, z, 2] = cliffW / sum;
                        }
                    td.SetAlphamaps(0, 0, alphamaps);
                }

                AssetDatabase.CreateAsset(td, assetPath);

                // Restore original GUID so scene Terrain/Collider references keep resolving.
                string metaPath = fullPath + ".meta";
                if (!string.IsNullOrEmpty(oldGuid) && File.Exists(metaPath))
                {
                    string meta = File.ReadAllText(metaPath);
                    meta = Regex.Replace(meta, "guid: [0-9a-f]{32}", "guid: " + oldGuid);
                    File.WriteAllText(metaPath, meta);
                }
                Debug.Log($"[RebuildTerrains] rebuilt {assetPath} sizeY={sizeY} guid={oldGuid}");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Validation: Car sits on "New Terrain" tile at local (50.11, 152.44), worldY 327.99.
            var check = AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/TerrainData/New Terrain.asset");
            if (check != null)
            {
                float h = check.GetInterpolatedHeight(50.11f / 1000f, 152.44f / 1000f);
                Debug.Log($"[RebuildTerrains] VALIDATION carTileHeight={h:F1} expected~328 size={check.size} alphaRes={check.alphamapResolution} layers={check.terrainLayers.Length}");
            }
            else Debug.LogError("[RebuildTerrains] VALIDATION FAILED: New Terrain still null");
        }
    }
}
