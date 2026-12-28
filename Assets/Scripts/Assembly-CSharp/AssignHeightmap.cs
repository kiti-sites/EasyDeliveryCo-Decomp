using UnityEngine;

public class AssignHeightmap : MonoBehaviour
{
	public Terrain terrain;

	public Material mat;

	private void Start()
	{
		mat.SetTexture("_TerrainHeightMap", terrain.terrainData.heightmapTexture);
	}

	private void Update()
	{
	}
}
