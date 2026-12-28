using UnityEngine;

public class JobsCompleteGoal : MonoBehaviour
{
	public int total;

	public int count;

	private float timer;

	private void Start()
	{
		for (int i = 0; i < total; i++)
		{
			GameObject obj = new GameObject("child");
			obj.transform.parent = base.transform;
			obj.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (Time.time - timer > 1f)
		{
			timer = Time.time;
			count = PlayerPrefs.GetInt("deliveryPackagesDelivered", 0);
			for (int i = 0; i < Mathf.Min(count, total); i++)
			{
				base.transform.GetChild(i).gameObject.SetActive(value: true);
			}
		}
	}
}
