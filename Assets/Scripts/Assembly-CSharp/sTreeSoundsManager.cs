using System.Collections.Generic;
using UnityEngine;

public class sTreeSoundsManager : MonoBehaviour
{
	public Terrain terrain;

	public sPathFinder navigation;

	public float distanceThreashold = 30f;

	public float proximityCull = 15f;

	public GameObject testingPrefab;

	private TerrainData data;

	private List<TreeInstance> relavantTrees;

	private void Start()
	{
		data = terrain.terrainData;
		relavantTrees = new List<TreeInstance>();
		GetRelevantTrees();
		CullTrees();
		for (int i = 0; i < relavantTrees.Count; i++)
		{
			GameObject obj = Object.Instantiate(testingPrefab, TreeToWorldPoint(relavantTrees[i].position) + Vector3.up * 10f, Quaternion.identity);
			obj.transform.parent = base.transform;
			obj.GetComponent<sTreeSounds>().target = navigation.car.transform;
		}
	}

	private void Update()
	{
	}

	private void GetRelevantTrees()
	{
		for (int i = 0; i < data.treeInstanceCount; i++)
		{
			if (InRange(data.treeInstances[i]))
			{
				relavantTrees.Add(data.treeInstances[i]);
			}
		}
	}

	private void CullTrees()
	{
		List<TreeInstance> list = new List<TreeInstance>();
		for (int i = 0; i < relavantTrees.Count; i++)
		{
			if (i % 3 == 0)
			{
				list.Add(relavantTrees[i]);
			}
		}
		List<TreeInstance> list2 = new List<TreeInstance>();
		list2.AddRange(list);
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			if (list.Contains(list2[num]))
			{
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					if (!list2[num].Equals(list[num2]) && Vector3.Distance(TreeToWorldPoint(list2[num].position), TreeToWorldPoint(list[num2].position)) < proximityCull)
					{
						list.Remove(list[num2]);
					}
				}
			}
		}
		relavantTrees.Clear();
		relavantTrees.AddRange(list);
	}

	private bool InRange(TreeInstance instance)
	{
		for (int i = 0; i < navigation.nodes.Length; i++)
		{
			Vector3 b = TreeToWorldPoint(instance.position);
			if (Vector3.Distance(navigation.nodes[i].transform.position, b) < distanceThreashold)
			{
				return true;
			}
		}
		return false;
	}

	private Vector3 TreeToWorldPoint(Vector3 treePos)
	{
		Vector3 position = new Vector3(treePos.x * data.size.x, treePos.y * data.size.y, treePos.z * data.size.z);
		return terrain.transform.TransformPoint(position);
	}
}
