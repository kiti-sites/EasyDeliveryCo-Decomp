using System.Collections.Generic;
using UnityEngine;

public class Race : MonoBehaviour
{
	public GameObject payload;

	public sMapNode[] checkpoints;

	public float[] checkpointDistances;

	public float distance;

	public float mass;

	public List<List<sPathFinder.Link>> paths;

	public List<sPathFinder.Link> racePath;

	public float bestTime;

	[HideInInspector]
	public Transform[] startLocations;

	private void Start()
	{
		startLocations = new Transform[base.transform.childCount];
		for (int i = 0; i < base.transform.childCount; i++)
		{
			startLocations[i] = base.transform.GetChild(i);
		}
		paths = new List<List<sPathFinder.Link>>();
		checkpointDistances = new float[checkpoints.Length];
		distance = 0f;
		for (int j = 0; j < checkpoints.Length - 1; j++)
		{
			List<sPathFinder.Link> list = sPathFinder.FindPath(checkpoints[j], checkpoints[j + 1], new List<sMapNode>(), 0);
			checkpointDistances[j] = sPathFinder.PathLength(list);
			distance += checkpointDistances[j] / 1000f;
			Debug.Log(checkpointDistances[j]);
			paths.Add(list);
		}
		racePath = new List<sPathFinder.Link>();
		foreach (List<sPathFinder.Link> path in paths)
		{
			racePath.AddRange(path);
		}
		Rigidbody[] componentsInChildren = payload.GetComponentsInChildren<Rigidbody>();
		foreach (Rigidbody rigidbody in componentsInChildren)
		{
			mass += rigidbody.mass;
		}
		bestTime = PlayerPrefs.GetFloat("raceBestTime" + base.name, 0f);
	}

	public void OnDestroy()
	{
		PlayerPrefs.SetFloat("raceBestTime" + base.name, bestTime);
	}

	public Vector3 PointOnPath(float t)
	{
		if (t > 0.99f)
		{
			t = 0.99f;
		}
		float num = t * distance * 1000f;
		sPathFinder.Link link = null;
		float num2 = 0f;
		for (int i = 0; i < racePath.Count; i++)
		{
			sPathFinder.Link link2 = racePath[i];
			num2 += link2.distance;
			if (num2 > num)
			{
				link = link2;
				return Vector3.Lerp(link.to.transform.position, link.from.transform.position, (num2 - num) / link.distance);
			}
		}
		return default;
	}
}
