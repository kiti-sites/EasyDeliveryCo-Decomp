using UnityEngine;

public class birdseedItem : MonoBehaviour
{
	private Animator anim;

	private AudioSource source;

	private sItemManager inventory;

	private sCharacterInteraction guy;

	private sPlayerHands hands;

	public Transform leftHandPoint;

	public GameObject seedPrefab;

	public int seedCount = 20;

	private sBirdSpawner birdSpawner;

	private void Awake()
	{
		anim = GetComponent<Animator>();
		source = GetComponent<AudioSource>();
		hands = Object.FindObjectOfType<sPlayerHands>();
		birdSpawner = Object.FindObjectOfType<sBirdSpawner>();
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
			guy = inventory.guy;
			this.inventory = inventory;
			inventory.SetItemBusy(busy: true);
			guy.GetComponent<sCharacterController>().enabled = false;
			ThrowSeed();
		}
	}

	public void Finish()
	{
		inventory.SetItemBusy(busy: false);
		hands.DisableLeftHand();
		inventory.guy.GetComponent<sCharacterController>().enabled = true;
	}

	public void ThrowSeed()
	{
		hands.SetLeftHand(leftHandPoint);
		anim.Play("Throw");
		Invoke("Finish", 2f);
	}

	public void SpawnSeeds()
	{
		for (int i = 0; i < seedCount; i++)
		{
			Vector3 velocity = -base.transform.forward * 2f + Vector3.up + Random.insideUnitSphere;
			GameObject obj = Object.Instantiate(seedPrefab, leftHandPoint);
			obj.transform.parent = birdSpawner.seeds;
			obj.GetComponent<sSimplePhysics>().velocity = velocity;
		}
	}
}
