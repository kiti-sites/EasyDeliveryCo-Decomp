using System.Collections.Generic;
using UnityEngine;

public class CombineItem : MonoBehaviour
{
	private InteractionPoint actionPoint;

	public GameObject outcomePrefab;

	public AudioClip combineSFX;

	private sItemManager inventory;

	private void Start()
	{
		inventory = Object.FindObjectOfType<sItemManager>();
		actionPoint = null;
	}

	private void Update()
	{
		if (!actionPoint && base.transform.parent == null)
		{
			actionPoint = new GameObject("build fire").AddComponent<InteractionPoint>();
			actionPoint.transform.parent = base.transform;
			actionPoint.transform.position = base.transform.position;
			actionPoint.callback = "Combine";
			actionPoint.listener = base.gameObject;
			actionPoint.validItemInteractions = new List<int> { 4 };
		}
	}

	private void Combine(int itemIndex)
	{
		Object.Destroy(inventory.heldItem.gameObject, 0.2f);
		Invoke("SpawnOutcome", 0.2f);
		inventory.heldItem.SendMessage("ButtonPressed", inventory);
	}

	private void SpawnOutcome()
	{
		AudioSource component = Object.Instantiate(outcomePrefab, base.transform.position, Quaternion.identity).GetComponent<AudioSource>();
		if ((bool)component)
		{
			component.PlayOneShot(combineSFX, 1f);
		}
		Object.Destroy(base.gameObject);
	}
}
