using System.Collections;
using UnityEngine;

public class sShovel : MonoBehaviour
{
	private Animator anim;

	private AudioSource source;

	private sItemManager inventory;

	private sCharacterInteraction guy;

	public AudioClip[] sounds;

	private sPlayerHands hands;

	public Transform leftHandPoint;

	public AnimationCurve shovelableScale;

	private void Awake()
	{
		anim = GetComponent<Animator>();
		source = GetComponent<AudioSource>();
		hands = Object.FindObjectOfType<sPlayerHands>();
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
		guy = inventory.guy;
		GameObject objectInFront = GetObjectInFront();
		if ((bool)objectInFront && objectInFront.CompareTag("Shovelable"))
		{
			anim.SetTrigger("Shovel");
			this.inventory = inventory;
			inventory.SetItemBusy(busy: true);
			guy.GetComponent<sCharacterController>().enabled = false;
		}
	}

	public void FinishShoveling()
	{
		inventory.SetItemBusy(busy: false);
		hands.DisableLeftHand();
		inventory.guy.GetComponent<sCharacterController>().enabled = true;
	}

	public void PlaySoundWithIndex(int sound)
	{
		source.clip = sounds[sound];
		PlaySound();
	}

	public void SpawnParticles()
	{
		GetComponentInChildren<ParticleSystem>().Play();
	}

	public void DoShovel()
	{
		hands.SetLeftHand(leftHandPoint);
		GameObject objectInFront = GetObjectInFront();
		if ((bool)objectInFront)
		{
			StartCoroutine(ShovelObject(objectInFront));
		}
	}

	private GameObject GetObjectInFront()
	{
		Vector3 vector = guy.transform.position + Vector3.up;
		Vector3 direction = guy.transform.position + guy.transform.forward * -2f - vector;
		if (Physics.Raycast(vector, direction, out var hitInfo, direction.magnitude, ~LayerMask.GetMask("Car")))
		{
			return hitInfo.collider.gameObject;
		}
		return null;
	}

	private IEnumerator ShovelObject(GameObject o)
	{
		float duration = 0.1f;
		float t = 0f;
		Vector3 scale = o.transform.parent.localScale;
		while (t < duration)
		{
			t += Time.deltaTime;
			Vector3 b = scale * 0.8f;
			o.transform.parent.localScale = Vector3.LerpUnclamped(scale, b, shovelableScale.Evaluate(t / duration));
			yield return null;
			if (!o)
			{
				break;
			}
		}
	}
}
