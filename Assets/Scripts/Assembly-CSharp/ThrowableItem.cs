using UnityEngine;

public class ThrowableItem : MonoBehaviour
{
	private Collider[] colliders;

	public int itemInfoIndex = 1;

	public bool startWithPhysics;

	private void Awake()
	{
		colliders = GetComponentsInChildren<Collider>();
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i].enabled = false;
		}
		if (startWithPhysics)
		{
			MakeRigidbody();
		}
	}

	private void Update()
	{
	}

	private void PlaySound()
	{
		AudioSource component = GetComponent<AudioSource>();
		component.pitch = Random.Range(0.8f, 1.2f);
		component.Play();
	}

	private void ButtonPressed(sItemManager inventory)
	{
		if (inventory.inventoryBackup == null)
		{
			if (inventory != null)
			{
				inventory.DetachItem();
			}
			Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
			if (inventory != null)
			{
				rigidbody.AddForce(-base.transform.forward * 4f, ForceMode.Impulse);
			}
			rigidbody.mass = 0.2f;
			for (int i = 0; i < colliders.Length; i++)
			{
				colliders[i].enabled = true;
			}
		}
	}

	private void MakeRigidbody()
	{
		base.gameObject.AddComponent<ItemID>().id = itemInfoIndex;
		ButtonPressed(null);
	}
}
