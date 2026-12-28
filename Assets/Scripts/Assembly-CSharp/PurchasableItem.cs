using System.Collections.Generic;
using UnityEngine;

public class PurchasableItem : MonoBehaviour
{
	public int itemIndex;

	public GameObject display;

	public bool allowDuplicates = true;

	private InteractionPoint pickup;

	private InteractionPoint putback;

	private sItemManager inventory;

	private sHUD hud;

	private void Start()
	{
		inventory = Object.FindObjectOfType<sItemManager>();
		hud = Object.FindObjectOfType<sHUD>();
		base.name = ToMoney(inventory.itemInfo[itemIndex].price);
		pickup = base.gameObject.AddComponent<InteractionPoint>();
		pickup.callback = "Pickup";
		pickup.listener = base.gameObject;
		pickup.displayUpdateCallback = "UpdateLabel";
		putback = base.gameObject.AddComponent<InteractionPoint>();
		putback.callback = "Putback";
		putback.listener = base.gameObject;
		putback.enabled = false;
		putback.validItemInteractions = new List<int> { itemIndex };
	}

	private void UpdateLabel()
	{
		hud.DrawWorldPointLabel(base.transform.position, inventory.itemInfo[itemIndex].name, new Vector2(0f, -8f));
	}

	private void OnEnable()
	{
		if ((bool)inventory)
		{
			display.SetActive(value: true);
			if (pickup != null)
			{
				pickup.enabled = true;
			}
			if (putback != null)
			{
				putback.enabled = false;
			}
			Invoke("DisableIfDuplicate", 0.1f);
			base.name = ToMoney(inventory.itemInfo[itemIndex].price);
		}
	}

	private void DisableIfDuplicate()
	{
		if (!allowDuplicates && inventory.inventoryBackup != null && inventory.inventoryBackup.Contains(itemIndex))
		{
			display.SetActive(value: false);
			if (pickup != null)
			{
				pickup.enabled = false;
			}
			if (putback != null)
			{
				putback.enabled = false;
			}
		}
	}

	private string ToMoney(float n)
	{
		float num = (int)n;
		string text = Mathf.Abs((int)(n * 100f) % 100).ToString() ?? "";
		if (text.Length < 2)
		{
			text += "0";
		}
		return "$" + num + "." + text;
	}

	private void Pickup()
	{
		pickup.enabled = false;
		putback.enabled = true;
		display.SetActive(value: false);
		inventory.EquipItem(itemIndex);
		base.name = "put back";
	}

	private void Putback(int index)
	{
		pickup.enabled = true;
		putback.enabled = false;
		display.SetActive(value: true);
		inventory.RemoveItem();
		base.name = ToMoney(inventory.itemInfo[itemIndex].price);
	}
}
