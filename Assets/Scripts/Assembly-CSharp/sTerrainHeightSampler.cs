using UnityEngine;

public class sTerrainHeightSampler : MonoBehaviour
{
	public Terrain terrain;

	private float[,,] splatData;

	private int splatHeight;

	public static sTerrainHeightSampler instance;

	private void Awake()
	{
		if ((bool)instance)
		{
			Object.Destroy(instance);
		}
		instance = this;
	}

	private void Start()
	{
		splatHeight = terrain.terrainData.alphamapHeight;
		splatData = terrain.terrainData.GetAlphamaps(0, 0, splatHeight, splatHeight);
	}

	public static Vector3 PointOnTerrain(Vector3 point)
	{
		if (instance == null)
		{
			return point;
		}
		return new Vector3(point.x, instance.terrain.SampleHeight(point), point.z);
	}

	public static float Sample(Vector3 point)
	{
		if (instance == null)
		{
			return point.y;
		}
		return instance.terrain.SampleHeight(point);
	}

	public static int SampleMaterial(Vector3 point)
	{
		Vector3 zero = Vector3.zero;
		Vector3 position = instance.terrain.transform.position;
		zero.x = Mathf.Clamp01((point.x - position.x) / instance.terrain.terrainData.size.x) * (float)instance.splatHeight;
		zero.z = Mathf.Clamp01((point.z - position.z) / instance.terrain.terrainData.size.z) * (float)instance.splatHeight;
		int result = 0;
		float num = 0f;
		for (int i = 0; i < 3; i++)
		{
			if (num < instance.splatData[(int)zero.z, (int)zero.x, i])
			{
				result = i;
				num = instance.splatData[(int)zero.z, (int)zero.x, i];
			}
		}
		return result;
	}
}
