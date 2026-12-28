using System.Collections.Generic;
using UnityEngine;

public class ProximityToggle : MonoBehaviour
{
	public Transform target;

	public float distanceThreashold;

	public List<GameObject> toDisable;

	public List<GameObject> toEnable;

	private bool hasToggled;

	private void Start()
	{
		if (!(Vector3.Distance(base.transform.position, target.position) > distanceThreashold))
		{
			return;
		}
		foreach (GameObject item in toEnable)
		{
			item.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (Vector3.Distance(base.transform.position, target.position) < distanceThreashold && !hasToggled)
		{
			hasToggled = true;
			foreach (GameObject item in toDisable)
			{
				item.SetActive(value: false);
			}
			foreach (GameObject item2 in toEnable)
			{
				item2.SetActive(value: true);
			}
		}
		if (!(Vector3.Distance(base.transform.position, target.position) > distanceThreashold) || !hasToggled)
		{
			return;
		}
		hasToggled = false;
		foreach (GameObject item3 in toDisable)
		{
			item3.SetActive(value: true);
		}
		foreach (GameObject item4 in toEnable)
		{
			item4.SetActive(value: false);
		}
	}
}
