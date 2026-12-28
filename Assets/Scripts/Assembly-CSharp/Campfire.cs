using System.Collections.Generic;
using UnityEngine;

public class Campfire : MonoBehaviour
{
	public FireIntensity fire;

	public GameObject log;

	public AudioClip fireWoosh;

	public AudioClip woodSound;

	public AudioClip extinguish;

	public int state;

	public float lifeTime;

	public float lifeSpan = 360f;

	private InteractionPoint addWood;

	private InteractionPoint lightFire;

	private InteractionPoint breakDown;

	private sItemManager inventory;

	private sDayNightCycle sky;

	private AudioSource source;

	[Space]
	public bool permanent;

	private void Awake()
	{
		log.SetActive(value: false);
		if (!permanent)
		{
			addWood = MakeInteractionPoint("add wood", "AddWood", "UpdateWoodLabel", 4);
			lightFire = MakeInteractionPoint("", "Ignite", "UpdateIgniteLabel", 3);
			breakDown = MakeInteractionPoint("", "Breakdown", "UpdateBreakLabel", -1);
		}
		inventory = Object.FindObjectOfType<sItemManager>();
		sky = Object.FindObjectOfType<sDayNightCycle>();
		source = GetComponent<AudioSource>();
		fire.intensity = 0f;
	}

	private InteractionPoint MakeInteractionPoint(string name, string callback, string updateCallback, int validItem)
	{
		InteractionPoint interactionPoint = new GameObject(name).AddComponent<InteractionPoint>();
		interactionPoint.transform.parent = base.transform;
		interactionPoint.transform.position = base.transform.position + Vector3.up;
		interactionPoint.callback = callback;
		interactionPoint.displayUpdateCallback = updateCallback;
		interactionPoint.listener = base.gameObject;
		if (validItem >= 0)
		{
			interactionPoint.validItemInteractions = new List<int> { validItem };
		}
		return interactionPoint;
	}

	private void Update()
	{
		if (state < 2)
		{
			if (state == 0)
			{
				fire.intensity = 0f;
			}
			else
			{
				fire.intensity = Mathf.Lerp(fire.intensity, 0f, Time.deltaTime * 3f);
			}
		}
		else if (state == 2)
		{
			if (!permanent)
			{
				lifeTime += Time.deltaTime;
			}
			fire.intensity = Mathf.Lerp(fire.intensity, Mathf.Abs(lifeSpan - lifeTime) / lifeSpan, Time.deltaTime * 2f);
			if (lifeTime > lifeSpan)
			{
				state = 3;
			}
		}
		else if (state == 3)
		{
			fire.intensity = 0f;
		}
		float num = Vector3.Distance(base.transform.position, inventory.transform.position);
		if (state == 2 && num < 6f)
		{
			float num2 = 1f - num / 6f;
			sky.SetTemperatureBuff(num2 * 3f);
		}
	}

	private void UpdateWoodLabel()
	{
		if (state == 0 || state == 2)
		{
			addWood.name = "add wood";
		}
		else
		{
			addWood.name = "";
		}
	}

	private void UpdateIgniteLabel()
	{
		if (state == 1 && inventory.heldItem.GetComponent<Lighter>().state == 2)
		{
			lightFire.name = "light";
		}
		else
		{
			lightFire.name = "";
		}
	}

	private void UpdateBreakLabel()
	{
		if (state == 0)
		{
			breakDown.name = "dismantle";
		}
		else if (state == 1)
		{
			breakDown.name = "take wood";
		}
		else if (state == 2)
		{
			breakDown.name = "";
		}
	}

	private void AddWood(int itemIndex)
	{
		if (state == 0 || state == 2)
		{
			Object.Destroy(inventory.heldItem.gameObject, 0.2f);
			Invoke("AddWood", 0.2f);
			inventory.heldItem.SendMessage("ButtonPressed", inventory);
		}
	}

	private void AddWood()
	{
		if (state == 0)
		{
			state = 1;
		}
		else if (state == 2)
		{
			source.pitch = 1f + Mathf.Clamp01(fire.intensity - 1f) * 0.2f;
			source.PlayOneShot(source.clip, 1f);
			lifeTime -= lifeSpan / 3f;
		}
		source.pitch = Random.Range(0.9f, 1.1f);
		source.PlayOneShot(woodSound, 1f);
	}

	private void Ignite(int itemIndex)
	{
		if (state == 1 && inventory.heldItem.GetComponent<Lighter>().state == 2)
		{
			state = 2;
			source.PlayOneShot(fireWoosh, 1f);
		}
		else
		{
			inventory.heldItem.SendMessage("ButtonPressed", inventory);
		}
	}

	private void Breakdown()
	{
		if (state == 1)
		{
			state = 0;
		}
		if (state == 0)
		{
			inventory.EquipItem(4);
			inventory.heldItem.transform.parent = null;
			inventory.heldItem.transform.localScale = Vector3.one;
			inventory.heldItem.transform.position = base.transform.position + Vector3.up * 0.1f;
			inventory.heldItem.transform.LookAt(inventory.heldItem.transform.position + Vector3.up);
			inventory.heldItem.SendMessage("ButtonPressed", inventory);
			inventory.EquipItem(4);
			Object.Destroy(base.gameObject);
		}
		else if (state == 1)
		{
			inventory.EquipItem(4);
			state = 0;
			log.SetActive(value: false);
		}
		else if (state == 2)
		{
			state = 1;
			source.PlayOneShot(extinguish, 1f);
		}
	}
}
