using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class sItemManager : MonoBehaviour
{
	[Serializable]
	public class ItemInfo
	{
		public string name;

		public string description;

		public float price;

		public GameObject prefab;

		public int itemInfoIndex;
	}

	[HideInInspector]
	public sCharacterInteraction guy;

	[HideInInspector]
	public sCarController car;

	[HideInInspector]
	public InventoryDisplay display;

	private sHUD hud;

	public float interactRange = 1.5f;

	public float interactDelay = 0.5f;

	public bool holdingItem;

	public GameObject heldItem;

	public int heldItemIndex;

	public Transform hands;

	[Space]
	public bool useSaveData;

	[Header("Inventory")]
	public List<int> inventory;

	[HideInInspector]
	public List<int> inventoryBackup;

	[Header("Item Information")]
	public ItemInfo[] itemInfo;

	private bool itemInUse;

	private float handScale;

	private float handsY;

	private ItemID closestItem;

	private InteractionPoint closestInteraction;

	private float searchDelay;

	[HideInInspector]
	public bool interacted;

	private bool inventoryLoaded;

	private float interactTimer;

	private bool inputActive;

	private void Awake()
	{
		hud = UnityEngine.Object.FindObjectOfType<sHUD>();
		guy = UnityEngine.Object.FindFirstObjectByType<sCharacterInteraction>();
		car = UnityEngine.Object.FindAnyObjectByType<sCarController>();
		display = GetComponentInChildren<InventoryDisplay>();
		guy.OnButtonPressed += ButtonPressed;
		handsY = hands.transform.localPosition.y;
		inventoryBackup = null;
	}

	private void Start()
	{
	}

	private void PrintInventoryDebug()
	{
		string text = "inventory";
		for (int i = 0; i < itemInfo.Length; i++)
		{
			int num = 0;
			for (int j = 0; j < inventory.Count; j++)
			{
				if (inventory[j] == i)
				{
					num++;
				}
			}
			text = text + " ,  " + itemInfo[i].name + " : " + num;
		}
		Debug.Log(text);
	}

	public void SaveInventory()
	{
		if (!useSaveData)
		{
			return;
		}
		if (inventoryBackup != null)
		{
			inventory = new List<int>(inventoryBackup);
			inventoryBackup = null;
		}
		if (holdingItem)
		{
			inventory.Add(heldItemIndex);
		}
		for (int i = 0; i < itemInfo.Length; i++)
		{
			int num = 0;
			for (int j = 0; j < inventory.Count; j++)
			{
				if (inventory[j] == i)
				{
					num++;
				}
			}
			PlayerPrefs.SetInt("deliveryItemCount" + itemInfo[i].name, num);
		}
	}

	public void LoadInventory()
	{
		if (!useSaveData)
		{
			return;
		}
		inventory.Clear();
		for (int i = 0; i < itemInfo.Length; i++)
		{
			int num = PlayerPrefs.GetInt("deliveryItemCount" + itemInfo[i].name, 0);
			for (int j = 0; j < num; j++)
			{
				inventory.Add(i);
			}
		}
	}

	private void OnDestroy()
	{
		SaveInventory();
	}

	private void Update()
	{
		DoInput();
		AnimateHands();
		if (Time.time - searchDelay > 0.05f)
		{
			searchDelay = Time.time;
			closestItem = FindClosestItem();
			closestInteraction = FindClosestInteraction();
		}
		if (InteractionIsCloser())
		{
			DoInteractions();
		}
		else
		{
			DoItemPickup();
		}
		if (!inventoryLoaded)
		{
			inventoryLoaded = true;
			LoadInventory();
		}
		interactTimer = Mathf.Max(0f, interactTimer - Time.deltaTime);
	}

	private void LateUpdate()
	{
		interacted = false;
	}

	private void DoInteractions()
	{
		if (display.inventoryOpen || !CanInteract() || closestInteraction == null)
		{
			return;
		}
		InteractionPoint interactionPoint = closestInteraction;
		if (!(Vector3.Distance(hands.position, interactionPoint.transform.position) < interactRange))
		{
			return;
		}
		interactionPoint.UpdateDisplay();
		if ((bool)hud)
		{
			if (interactionPoint.useIcon)
			{
				hud.DrawWorldPointSprite(interactionPoint.transform.position, interactionPoint.icon.x, interactionPoint.icon.y, interactionPoint.icon.width, interactionPoint.icon.height);
			}
			else
			{
				hud.DrawWorldPointLabel(interactionPoint.transform.position, interactionPoint.gameObject.name);
			}
		}
	}

	private InteractionPoint FindClosestInteraction()
	{
		InteractionPoint[] array = UnityEngine.Object.FindObjectsOfType<InteractionPoint>();
		InteractionPoint interactionPoint = null;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].enabled && (!holdingItem || array[i].ignoreItems || (array[i].validItemInteractions != null && array[i].validItemInteractions.Contains(heldItemIndex))) && (holdingItem || array[i].validItemInteractions == null || array[i].validItemInteractions.Count <= 0))
			{
				Vector3 position = hands.position;
				if (interactionPoint == null || Vector3.Distance(position, array[i].transform.position) < Vector3.Distance(position, interactionPoint.transform.position))
				{
					interactionPoint = array[i];
				}
			}
		}
		return interactionPoint;
	}

	private void DoItemPickup()
	{
		if (!display.inventoryOpen && !holdingItem && CanInteract() && !(closestItem == null) && Vector3.Distance(hands.position, closestItem.transform.position) < interactRange)
		{
			hud.DrawWorldPointSprite(closestItem.transform.position, 80f, 32f, 12f, 12f);
		}
	}

	private bool InteractionIsCloser()
	{
		if (closestInteraction == null)
		{
			return false;
		}
		if (closestItem == null || holdingItem)
		{
			return true;
		}
		float num = Vector3.Distance(hands.position, closestInteraction.transform.position);
		float num2 = Vector3.Distance(hands.position, closestItem.transform.position);
		return num < num2;
	}

	private ItemID FindClosestItem()
	{
		ItemID[] array = UnityEngine.Object.FindObjectsOfType<ItemID>();
		ItemID itemID = null;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 position = hands.position;
			if (itemID == null || Vector3.Distance(position, array[i].transform.position) < Vector3.Distance(position, itemID.transform.position))
			{
				itemID = array[i];
			}
		}
		return itemID;
	}

	private void AnimateHands()
	{
		float num = 0.2f;
		handScale = Mathf.Clamp(handScale + Time.deltaTime * (1f / num) * (float)(holdingItem ? 1 : (-1)), 0f, 1f);
		float num2 = display.easeInOut.Evaluate(handScale) * 1.33f;
		hands.localScale = Vector3.one * num2;
		hands.localPosition = (Vector3.up - Vector3.forward * 1.3f) * 0.5f + (handsY - 0.5f) * num2 * Vector3.up;
	}

	public void EquipItem(int info)
	{
		holdingItem = true;
		heldItemIndex = info;
		heldItem = UnityEngine.Object.Instantiate(itemInfo[heldItemIndex].prefab, hands);
		heldItem.SendMessage("PlaySound");
		searchDelay = Time.time;
		closestInteraction = null;
	}

	private void EquipFromInventory(int itemIndex)
	{
		if (!holdingItem && itemIndex >= 0)
		{
			EquipItem(itemIndex);
			inventory.Remove(itemIndex);
		}
	}

	public void PutAway()
	{
		inventory.Insert(0, heldItemIndex);
		display.selectedItem = 0;
		heldItem.SendMessage("PlaySound");
		UnityEngine.Object.Destroy(heldItem, 0.2f);
		heldItem = null;
		holdingItem = false;
		SetItemBusy(busy: false);
	}

	public void RemoveItem()
	{
		UnityEngine.Object.Destroy(heldItem, 0.2f);
		heldItem = null;
		holdingItem = false;
		SetItemBusy(busy: false);
	}

	public void DetachItem()
	{
		heldItem.transform.parent = null;
		heldItem.AddComponent<ItemID>().id = heldItemIndex;
		heldItem = null;
		holdingItem = false;
		SetItemBusy(busy: false);
	}

	public void Swap()
	{
		StartCoroutine(DoSwap(display.GetIndex()));
	}

	private IEnumerator DoSwap(int index)
	{
		if (index >= 0)
		{
			bool equip = inventory.Count > 0;
			int itemIndex = inventory[index];
			if ((bool)heldItem)
			{
				PutAway();
			}
			yield return new WaitForSeconds(0.2f);
			if (equip)
			{
				EquipFromInventory(itemIndex);
			}
		}
	}

	public void SetItemBusy(bool busy)
	{
		itemInUse = busy;
	}

	private bool CanInteract()
	{
		if (!guy.holdingPackage && car.GuyActive && !itemInUse)
		{
			if (display.percentOpened != 0f)
			{
				return display.percentOpened == 1f;
			}
			return true;
		}
		return false;
	}

	private void DoInput()
	{
		if (sInputManager.players[0].backPressed && holdingItem && !itemInUse)
		{
			PutAway();
		}
		if (sInputManager.players[0].inventoryPressed && car.GuyActive && !display.inventoryOpen)
		{
			if (holdingItem)
			{
				display.selectedItem = -1;
			}
			display.OpenInventory();
		}
		if (sInputManager.players[0].inventoryReleased && car.GuyActive && display.inventoryOpen)
		{
			display.CloseInventory();
			if (display.selectedItem < 0 && (bool)heldItem)
			{
				PutAway();
			}
			else if (inventory.Count > 0)
			{
				Swap();
			}
		}
		SetItemSelect(sInputManager.players[0].playerInput);
	}

	public void BackButtonPress(InputAction.CallbackContext context)
	{
		if (context.performed && !PauseSystem.paused && holdingItem && !itemInUse)
		{
			PutAway();
		}
	}

	public void SetInventoryOpen(InputAction.CallbackContext context)
	{
		if (!car.GuyActive)
		{
			return;
		}
		if (context.started && !display.inventoryOpen)
		{
			if (holdingItem)
			{
				display.selectedItem = -1;
			}
			display.OpenInventory();
		}
		if (context.canceled && display.inventoryOpen)
		{
			display.CloseInventory();
			if (display.selectedItem < 0 && (bool)heldItem)
			{
				PutAway();
			}
			else if (inventory.Count > 0)
			{
				Swap();
			}
		}
	}

	public void SetItemSelect(InputAction.CallbackContext context)
	{
		SetItemSelect(context.ReadValue<Vector2>());
	}

	public void SetItemSelect(Vector2 input)
	{
		if (inventory.Count == 0)
		{
			inputActive = false;
			return;
		}
		if (input.x > 0.5f)
		{
			if (!inputActive)
			{
				display.ChangeSelection(1);
			}
		}
		else
		{
			if (!(input.x < -0.5f))
			{
				inputActive = false;
				return;
			}
			if (!inputActive)
			{
				display.ChangeSelection(-1);
			}
		}
		inputActive = true;
	}

	private void ButtonPressed()
	{
		if (!CanInteract() || interactTimer > 0f || (display.inventoryOpen && inventory.Count > 0) || !display.cc.enabled)
		{
			return;
		}
		if (holdingItem)
		{
			if (closestInteraction != null && Vector3.Distance(hands.position, closestInteraction.transform.position) < interactRange)
			{
				closestInteraction.DoAction(heldItemIndex);
				closestInteraction = null;
				searchDelay = Time.time - interactDelay;
				interactTimer = interactDelay;
			}
			else if ((bool)heldItem)
			{
				heldItem.SendMessage("ButtonPressed", this);
			}
			return;
		}
		interacted = true;
		if (InteractionIsCloser())
		{
			if (Vector3.Distance(hands.position, closestInteraction.transform.position) < interactRange)
			{
				closestInteraction.DoAction();
				closestInteraction = null;
				searchDelay = Time.time - interactDelay;
				interactTimer = interactDelay;
			}
		}
		else if (closestItem != null && Vector3.Distance(hands.position, closestItem.transform.position) < interactRange)
		{
			EquipItem(closestItem.id);
			UnityEngine.Object.Destroy(closestItem.gameObject);
			closestItem = null;
			searchDelay = Time.time - interactDelay;
			interactTimer = interactDelay;
		}
	}
}
