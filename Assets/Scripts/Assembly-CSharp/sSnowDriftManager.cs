using System.Collections.Generic;
using UnityEngine;

public class sSnowDriftManager : MonoBehaviour
{
	public GameObject snowDriftPrefab;

	public List<GameObject> snowDrifts;

	[Space]
	public int count;

	private sPathFinder navigation;

	private sCarController car;

	private sWeatherSystem weather;

	private float spawnTimer;

	private void Start()
	{
		navigation = Object.FindObjectOfType<sPathFinder>();
		car = Object.FindObjectOfType<sCarController>();
		weather = Object.FindObjectOfType<sWeatherSystem>();
		snowDrifts = new List<GameObject>();
	}

	private void Update()
	{
		for (int num = snowDrifts.Count - 1; num >= 0; num--)
		{
			if (!snowDrifts[num].activeInHierarchy)
			{
				Object.Destroy(snowDrifts[num]);
				snowDrifts.Remove(snowDrifts[num]);
				spawnTimer = Time.time;
			}
		}
		if (weather.intensity > 0.95f && snowDrifts.Count < count && Time.time - spawnTimer > 5f)
		{
			spawnTimer = Time.time;
			snowDrifts.Add(SpawnSnowDrift());
		}
	}

	private GameObject SpawnSnowDrift()
	{
		sMapNode sMapNode2;
		do
		{
			sMapNode2 = navigation.nodes[Random.Range(0, navigation.nodes.Length)];
		}
		while (navigation.destinationNodes.Contains(sMapNode2) || Vector3.Distance(sMapNode2.transform.position, car.transform.position) < 100f);
		GameObject obj = Object.Instantiate(snowDriftPrefab, sMapNode2.transform);
		obj.transform.LookAt(sMapNode2.connections[0].transform.position);
		obj.transform.parent = base.transform;
		obj.name = "obstruction";
		return obj;
	}
}
