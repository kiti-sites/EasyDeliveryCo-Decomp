using System.Collections.Generic;
using UnityEngine;

public class SnowTracks : MonoBehaviour
{
	private MiniRenderer R;

	public sCarController car;

	public Transform guy;

	private List<Vector3> positions;

	private List<Vector3> staticPositions;

	private Vector3[] wheelPositions;

	private Vector3 guyPosition;

	public int maxPositions = 4000;

	public float diameter = 20f;

	public Terrain terrain;

	public Material mat;

	private int t;

	private void Start()
	{
		MeshRenderer componentInChildren = GetComponentInChildren<MeshRenderer>();
		mat = componentInChildren.material;
		mat.SetTexture("_TerrainHeightMap", terrain.terrainData.heightmapTexture);
		wheelPositions = new Vector3[4];
	}

	private void Init(MiniRenderer R)
	{
		this.R = R;
		positions = new List<Vector3>();
		staticPositions = new List<Vector3>();
		mat.SetTexture("_HeightMap", R.rt);
	}

	private void Update()
	{
		mat.SetVector("_HeightMapPosition", base.transform.position);
	}

	private void FixedUpdate()
	{
		t++;
		if (t == 2)
		{
			AddSnowTracks();
			t = 0;
		}
	}

	public void FrameUpdate()
	{
		for (int num = positions.Count - ((positions.Count % 2 == 0) ? 1 : 2); num >= 0; num -= 2)
		{
			Vector2 vector = WorldToTexturePosition(positions[num]);
			vector += new Vector2(R.width / 2, R.height / 2);
			if (vector.x > -16f && vector.x < (float)(R.width + 16) && vector.y > -16f && vector.y < (float)(R.height + 16))
			{
				if (positions[num].y < 1f)
				{
					R.spr(96f, 0f, vector.x - 8f, vector.y - 8f, 16f, 16f);
				}
				else
				{
					R.spr(48f, 0f, vector.x - 16f, vector.y - 16f, 32f, 32f);
				}
			}
		}
		while (positions.Count > maxPositions)
		{
			positions.Remove(positions[0]);
			positions.Remove(positions[1]);
		}
		for (int num2 = staticPositions.Count - 1; num2 >= 0; num2--)
		{
			Vector2 vector2 = WorldToTexturePosition(staticPositions[num2]);
			vector2 += new Vector2(R.width / 2, R.height / 2);
			if (vector2.x > -16f && vector2.x < (float)(R.width + 16) && vector2.y > -16f && vector2.y < (float)(R.height + 16))
			{
				R.spr(48f, 0f, vector2.x - 16f, vector2.y - 16f, 32f, 32f);
			}
		}
		staticPositions.Clear();
		R.Display();
	}

	private void AddSnowTracks()
	{
		List<int> list = new List<int> { 0, 1, 2, 3 };
		for (int i = 0; i < 4; i++)
		{
			int num = list[Random.Range(0, list.Count)];
			list.Remove(num);
			if ((double)car.wheels[num].suspention.offset > 0.01 && Vector3.Distance(car.wheels[num].view.position, wheelPositions[num]) > 0.05f)
			{
				Vector3 position = car.wheels[num].view.position;
				position.y = 2f;
				positions.Add(position);
				wheelPositions[num] = car.wheels[num].view.position;
			}
		}
		if (car.GuyActive && Vector3.Distance(guy.position, guyPosition) > 0.1f)
		{
			Vector3 position2 = guy.position;
			position2.y = 0f;
			positions.Add(position2);
			guyPosition = guy.position;
		}
	}

	public void AddDepression(Vector3 point, int size)
	{
		if (Mathf.Abs(sTerrainHeightSampler.Sample(point) - point.y) < 0.5f)
		{
			staticPositions.Add(point);
		}
	}

	private Vector2 WorldToTexturePosition(Vector3 pos)
	{
		Vector3 vector = pos - base.transform.position;
		float num = (float)R.width / diameter;
		return new Vector2(0f - vector.x, vector.z) * num;
	}
}
