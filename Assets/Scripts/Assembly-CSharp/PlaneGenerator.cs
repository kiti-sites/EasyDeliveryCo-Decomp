using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class PlaneGenerator : MonoBehaviour
{
	private Mesh myMesh;

	private MeshFilter meshFilter;

	[SerializeField]
	private Vector2 planeSize = new Vector2(1f, 1f);

	[SerializeField]
	private int planeResolution = 1;

	private List<Vector3> vertices;

	private List<int> triangles;

	private void Awake()
	{
		myMesh = new Mesh();
		meshFilter = GetComponent<MeshFilter>();
		planeResolution = Mathf.Clamp(planeResolution, 1, 256);
		GeneratePlane(planeSize, planeResolution);
		AssignMesh();
		meshFilter.mesh = myMesh;
	}

	private void Update()
	{
	}

	private void GeneratePlane(Vector2 size, int resolution)
	{
		vertices = new List<Vector3>();
		float num = size.x / (float)resolution;
		float num2 = size.y / (float)resolution;
		for (int i = 0; i < resolution + 1; i++)
		{
			for (int j = 0; j < resolution + 1; j++)
			{
				vertices.Add(new Vector3((float)j * num, 0f, (float)i * num2));
			}
		}
		triangles = new List<int>();
		for (int k = 0; k < resolution; k++)
		{
			for (int l = 0; l < resolution; l++)
			{
				int num3 = k * resolution + k + l;
				triangles.Add(num3);
				triangles.Add(num3 + resolution + 1);
				triangles.Add(num3 + resolution + 2);
				triangles.Add(num3);
				triangles.Add(num3 + resolution + 2);
				triangles.Add(num3 + 1);
			}
		}
	}

	private void AssignMesh()
	{
		myMesh.Clear();
		myMesh.vertices = vertices.ToArray();
		myMesh.triangles = triangles.ToArray();
	}
}
