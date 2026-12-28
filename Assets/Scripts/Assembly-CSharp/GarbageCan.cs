using System.Collections.Generic;
using UnityEngine;

public class GarbageCan : MonoBehaviour
{
	private InteractionPoint actionPoint;

	public List<int> trashableItems;

	private void Start()
	{
		actionPoint = new GameObject("throw away").AddComponent<InteractionPoint>();
		actionPoint.transform.parent = base.transform;
		actionPoint.transform.position = base.transform.position + Vector3.up;
		actionPoint.listener = base.gameObject;
		actionPoint.callback = "ThrowOut";
		actionPoint.validItemInteractions = new List<int>(trashableItems);
	}

	private void ThrowOut(int itemIndex)
	{
		sItemManager obj = Object.FindObjectOfType<sItemManager>();
		obj.RemoveItem();
		GameObject obj2 = Object.Instantiate(obj.itemInfo[itemIndex].prefab, base.transform);
		obj2.SendMessage("PlaySound");
		Object.Destroy(obj2, 1f);
		GetComponent<AudioSource>().Play();
		GetComponent<Animator>().Play("ThrowOut");
	}
}
