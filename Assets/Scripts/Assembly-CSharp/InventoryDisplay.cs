using System.Collections.Generic;
using UnityEngine;

public class InventoryDisplay : MonoBehaviour
{
	private sItemManager itemManager;

	private sHUD hud;

	private Camera cam;

	public Transform labelPoint;

	public Transform itemsTransform;

	public AnimationCurve sizeFalloff;

	public AnimationCurve easeInOut;

	[HideInInspector]
	public sCharacterController cc;

	public int selectedItem;

	public bool inventoryOpen;

	public float percentOpened;

	private float localY;

	private Light inventorylight;

	private List<int> items;

	private void Start()
	{
		itemManager = GetComponentInParent<sItemManager>();
		hud = Object.FindObjectOfType<sHUD>();
		cam = itemManager.car.carCamera;
		cc = itemManager.guy.GetComponent<sCharacterController>();
		inventorylight = GetComponentInChildren<Light>();
		localY = base.transform.localPosition.y;
	}

	private void LateUpdate()
	{
		Vector3 vector = cam.transform.position - base.transform.position;
		base.transform.LookAt(base.transform.position - vector);
		UpdateItems();
		UpdateDisplay();
		if (inventoryOpen && (bool)hud)
		{
			if (itemManager.inventoryBackup == null)
			{
				hud.DrawWorldPointLabel(labelPoint.position, "inventory", new Vector2(-2f, -10f));
			}
			else
			{
				hud.DrawWorldPointLabel(labelPoint.position, "shopping cart", new Vector2(-2f, -10f));
			}
			if (selectedItem >= 0)
			{
				int num = CountItem(items[selectedItem]);
				string label = itemManager.itemInfo[items[selectedItem]].name + ((num > 1) ? (" (" + num + ")") : "");
				hud.DrawWorldPointLabel(labelPoint.position, label);
			}
			else if (itemManager.holdingItem)
			{
				hud.DrawWorldPointLabel(labelPoint.position, "put away");
			}
			else
			{
				hud.DrawWorldPointLabel(labelPoint.position, "cancel");
			}
		}
	}

	private void UpdateDisplay()
	{
		float num = 0.25f;
		percentOpened = Mathf.Clamp(percentOpened + Time.deltaTime * (1f / num) * (float)(inventoryOpen ? 1 : (-1)), 0f, 1f);
		float num2 = easeInOut.Evaluate(percentOpened);
		inventorylight.intensity = num2;
		base.transform.localScale = Vector3.one * num2;
		base.transform.localPosition = Vector3.up * 1.5f + (localY - 1.5f) * num2 * Vector3.up;
		if (!inventoryOpen && percentOpened < 0.1f && itemsTransform.childCount > 0)
		{
			Object.Destroy(itemsTransform.GetChild(0).gameObject);
		}
	}

	public int GetIndex()
	{
		if (selectedItem < 0)
		{
			return -1;
		}
		int item = items[selectedItem];
		return itemManager.inventory.IndexOf(item);
	}

	public void OpenInventory()
	{
		if (cc.enabled && !itemManager.guy.holdingPackage)
		{
			cc.enabled = false;
			inventoryOpen = true;
			SetupItems();
		}
	}

	public void CloseInventory()
	{
		cc.enabled = true;
		inventoryOpen = false;
	}

	public void ChangeSelection(int delta)
	{
		if (inventoryOpen)
		{
			selectedItem += delta;
			if (selectedItem >= items.Count)
			{
				selectedItem = -1;
			}
			if (selectedItem < -1)
			{
				selectedItem = items.Count - 1;
			}
			if (selectedItem >= 0)
			{
				itemsTransform.GetChild(selectedItem).GetChild(0).SendMessage("PlaySound");
			}
		}
	}

	private void UpdateItems()
	{
		int num = selectedItem;
		for (int i = 0; i < itemsTransform.childCount; i++)
		{
			Transform child = itemsTransform.GetChild(i);
			float x = (float)(i - num) * 0.75f;
			child.localPosition = Vector3.Lerp(child.localPosition, new Vector3(x, 0f, 0f), Time.deltaTime * 4f);
			float num2 = sizeFalloff.Evaluate(Mathf.Clamp(Mathf.Abs(child.localPosition.x / 1.5f), 0f, 1f));
			child.localScale = Vector3.one * num2;
			child.localEulerAngles += new Vector3(0f, Time.deltaTime * 180f, 0f);
		}
	}

	private int CountItem(int item)
	{
		int num = 0;
		for (int i = 0; i < itemManager.inventory.Count; i++)
		{
			if (item == itemManager.inventory[i])
			{
				num++;
			}
		}
		return num;
	}

	private void SetupItems()
	{
		selectedItem = Mathf.Clamp(selectedItem, -1, itemManager.inventory.Count - 1);
		for (int i = 0; i < itemsTransform.childCount; i++)
		{
			Object.Destroy(itemsTransform.GetChild(i).gameObject);
		}
		items = new List<int>();
		for (int j = 0; j < itemManager.inventory.Count; j++)
		{
			if (!items.Contains(itemManager.inventory[j]))
			{
				items.Add(itemManager.inventory[j]);
			}
		}
		for (int k = 0; k < items.Count; k++)
		{
			GameObject gameObject = new GameObject("Item");
			gameObject.transform.parent = itemsTransform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = new Vector3(10f, 0f, 0f);
			GameObject gameObject2 = Object.Instantiate(itemManager.itemInfo[items[k]].prefab, gameObject.transform);
			gameObject2.transform.localScale *= 2f;
			Light[] componentsInChildren = gameObject2.GetComponentsInChildren<Light>();
			for (int l = 0; l < componentsInChildren.Length; l++)
			{
				componentsInChildren[l].enabled = false;
			}
			if (k == selectedItem)
			{
				gameObject2.SendMessage("PlaySound");
			}
		}
	}
}
