using System.Collections.Generic;
using UnityEngine;

public class sBirdSpawner : MonoBehaviour
{
	public GameObject bird;

	[Space]
	public Terrain terrain;

	public sPathFinder navigation;

	[Space]
	public int numberOfBirds = 50;

	[Space]
	public int seedsPerBird = 5;

	public Transform seeds;

	public Transform takenSeeds;

	public Transform birds;

	public Transform seedBirds;

	public List<sBird> birdList;

	private void Start()
	{
		seeds = new GameObject("seeds").transform;
		seeds.parent = base.transform;
		takenSeeds = new GameObject("takenSeeds").transform;
		takenSeeds.parent = base.transform;
		birds = new GameObject("birds").transform;
		birds.parent = base.transform;
		seedBirds = new GameObject("seedBirds").transform;
		seedBirds.parent = base.transform;
		for (int i = 0; i < numberOfBirds; i++)
		{
			SpawnBird();
		}
		birdList = new List<sBird>();
	}

	private void FixedUpdate()
	{
		float num = seeds.childCount;
		if (num > 0f && (float)seedBirds.childCount < num / (float)seedsPerBird)
		{
			Transform child = seeds.GetChild(Random.Range(0, seeds.childCount));
			sBird sBird2 = SpawnBird();
			sBird2.transform.parent = seedBirds;
			Vector2 vector = Random.insideUnitCircle.normalized * 20f;
			Vector3 point = child.position + new Vector3(vector.x, 0f, vector.y);
			sBird2.transform.position = sTerrainHeightSampler.PointOnTerrain(point);
			sBird2.seedBird = true;
			sBird2.height = 8f;
			birdList.Add(sBird2);
			sBird2.targetSeed = child.gameObject;
			child.parent = takenSeeds;
		}
		for (int num2 = birdList.Count - 1; num2 >= 0; num2--)
		{
			if (birdList[num2].targetSeed == null)
			{
				if (seeds.childCount == 0)
				{
					birdList[num2].Die();
					birdList.Remove(birdList[num2]);
				}
				else
				{
					Transform child2 = seeds.GetChild(Random.Range(0, seeds.childCount));
					birdList[num2].targetSeed = child2.gameObject;
					child2.parent = takenSeeds;
				}
			}
		}
	}

	private sBird SpawnBird()
	{
		sBird component = Object.Instantiate(bird).GetComponent<sBird>();
		component.navigation = navigation;
		component.terrain = terrain;
		component.transform.parent = birds;
		component.seedBird = false;
		return component;
	}
}
