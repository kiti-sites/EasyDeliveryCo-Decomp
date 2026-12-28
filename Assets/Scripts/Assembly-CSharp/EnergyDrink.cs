using UnityEngine;

public class EnergyDrink : MonoBehaviour
{
	private Animator anim;

	private AudioSource source;

	private sItemManager inventory;

	public int crushedCanIndex = 1;

	public AudioClip drink;

	private void Awake()
	{
		anim = GetComponent<Animator>();
		source = GetComponent<AudioSource>();
	}

	private void Update()
	{
	}

	private void PlaySound()
	{
		source.pitch = Random.Range(0.8f, 1.2f);
		source.Play();
	}

	public void ButtonPressed(sItemManager inventory)
	{
		if (inventory.inventoryBackup == null)
		{
			anim.Play("Drink");
			source.clip = drink;
			source.pitch = 1f;
			source.Play();
			this.inventory = inventory;
			inventory.SetItemBusy(busy: true);
			Invoke("FinishDrinking", 2.8f);
		}
	}

	private void FinishDrinking()
	{
		inventory.SetItemBusy(busy: false);
		inventory.RemoveItem();
		inventory.EquipItem(crushedCanIndex);
		sHUD obj = Object.FindObjectOfType<sHUD>();
		obj.IncreaseEnergy(obj.energyCapacity / 2f);
	}
}
