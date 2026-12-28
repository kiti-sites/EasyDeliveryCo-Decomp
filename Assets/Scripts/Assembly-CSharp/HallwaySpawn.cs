using UnityEngine;

public class HallwaySpawn : MonoBehaviour
{
	public GameObject hallwayPrefab;

	public float activeDistance;

	private sCharacterInteraction guy;

	private HallwaySpawn[] spawnPoints;

	public HallwaySpawn parent;

	public HallwaySpawn child;

	private void Start()
	{
		guy = Object.FindObjectOfType<sCharacterInteraction>();
	}

	private void Update()
	{
		if (Vector3.Distance(guy.transform.position - guy.transform.forward * 2f, base.gameObject.transform.position) < activeDistance)
		{
			SpawnHallwaySegment(this);
		}
	}

	private void SpawnHallwaySegment(HallwaySpawn spawnPoint)
	{
		if (!(child != null) && (!parent || !(base.transform.position == parent.transform.position)))
		{
			CheckForwards(spawnPoint.transform, -1f, 1f);
			CheckForwards(spawnPoint.transform, 0f, 1f);
			CheckForwards(spawnPoint.transform, 1f, 1f);
			CheckForwards(spawnPoint.transform, 0f, 2f);
			GameObject gameObject = Object.Instantiate(hallwayPrefab);
			Transform transform = gameObject.transform.GetChild(Random.Range(0, gameObject.transform.childCount));
			transform.gameObject.SetActive(value: true);
			transform.parent = null;
			Object.Destroy(gameObject);
			HallwaySpawn[] componentsInChildren = transform.GetComponentsInChildren<HallwaySpawn>();
			int num = Random.Range(0, componentsInChildren.Length);
			Transform transform2 = componentsInChildren[num].transform;
			transform2.parent = null;
			transform.parent = transform2;
			transform2.parent = spawnPoint.transform;
			transform2.localPosition = Vector3.zero;
			transform2.localEulerAngles = new Vector3(0f, 180f, 0f);
			transform.parent = null;
			transform2.parent = transform;
			child = componentsInChildren[num];
			componentsInChildren[num].parent = this;
		}
	}

	private void CheckForwards(Transform spawnPoint, float direction, float scale)
	{
		Vector3 vector = spawnPoint.position - spawnPoint.forward * hallwayPrefab.transform.localScale.x * scale + direction * hallwayPrefab.transform.localScale.x * spawnPoint.right;
		Collider[] array = Physics.OverlapSphere(vector, 4f);
		Debug.DrawLine(vector, vector + Vector3.forward * 7f, Color.red);
		Debug.DrawLine(vector, vector - Vector3.forward * 7f, Color.red);
		Debug.DrawLine(vector, vector + Vector3.left * 7f, Color.red);
		Debug.DrawLine(vector, vector - Vector3.left * 7f, Color.red);
		for (int i = 0; i < array.Length; i++)
		{
			if ((bool)array[i] && !(array[i].transform.parent == base.transform.parent) && array[i].CompareTag("Hallway"))
			{
				Object.Destroy(array[i].transform.parent.gameObject);
			}
		}
	}
}
