using System.Collections.Generic;
using UnityEngine;

public class Checkout : MonoBehaviour
{
	private sTransactionNPC npc;

	private sHUD hud;

	private sItemManager inventory;

	public GameObject exit;

	private InteractionPoint theftTrigger;

	public sTransactionNPC.Dialog[] theftDialog;

	private void Start()
	{
		npc = GetComponent<sTransactionNPC>();
		hud = Object.FindFirstObjectByType<sHUD>();
		if (!inventory)
		{
			inventory = Object.FindFirstObjectByType<sItemManager>();
		}
		theftTrigger = new GameObject("leave").AddComponent<InteractionPoint>();
		theftTrigger.transform.position = exit.transform.position;
		theftTrigger.callback = "DoTheftMessage";
		theftTrigger.listener = base.gameObject;
		theftTrigger.enabled = false;
	}

	private void Update()
	{
		float num = 0f;
		for (int i = 0; i < inventory.inventory.Count; i++)
		{
			num += inventory.itemInfo[inventory.inventory[i]].price;
		}
		npc.price = num;
		exit.SetActive(inventory.inventory.Count == 0);
		theftTrigger.enabled = inventory.inventory.Count > 0;
	}

	public void DoTheftMessage()
	{
		StartCoroutine(npc.DoAltDialog(theftDialog));
	}

	public void MakePayment(float cost)
	{
		for (int i = 0; i < inventory.inventory.Count; i++)
		{
			inventory.inventoryBackup.Add(inventory.inventory[i]);
		}
		inventory.inventory.Clear();
		hud.SendPayment(cost);
	}

	public void PutItemsAway()
	{
		base.transform.parent.BroadcastMessage("Putback", -1, SendMessageOptions.DontRequireReceiver);
		inventory.inventory = new List<int>();
	}

	private void OnEnable()
	{
		if (!inventory)
		{
			inventory = Object.FindObjectOfType<sItemManager>();
		}
		inventory.inventoryBackup = new List<int>(inventory.inventory);
		inventory.inventory = new List<int>();
	}

	private void OnDisable()
	{
		if (!inventory)
		{
			inventory = Object.FindObjectOfType<sItemManager>();
		}
		if (inventory.inventoryBackup != null)
		{
			inventory.inventory = new List<int>(inventory.inventoryBackup);
		}
		inventory.inventoryBackup = null;
	}
}
