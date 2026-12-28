using System.Collections.Generic;
using UnityEngine;

public class InventorySwap : MonoBehaviour
{
	public List<int> items;

	private void OnEnable()
	{
		sItemManager sItemManager2 = Object.FindObjectOfType<sItemManager>();
		items = new List<int>(sItemManager2.inventory);
		sItemManager2.inventory = new List<int>();
	}

	private void OnDisable()
	{
		Object.FindObjectOfType<sItemManager>().inventory = new List<int>(items);
	}
}
