using UnityEngine;

public class GiveItem : MonoBehaviour
{
	public int itemIndex;

	private sHUD hud;

	private sItemManager inventory;

	private void OnEnable()
	{
		base.transform.parent = null;
	}

	private void Start()
	{
		hud = Object.FindObjectOfType<sHUD>();
		if ((bool)hud && (bool)hud.dialog && hud.dialog.dialogStarted)
		{
			inventory = Object.FindObjectOfType<sItemManager>();
			inventory.EquipItem(itemIndex);
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		Object.Destroy(base.gameObject);
	}
}
