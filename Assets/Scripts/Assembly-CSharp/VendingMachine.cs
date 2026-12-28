using System.Collections;
using UnityEngine;

public class VendingMachine : MonoBehaviour
{
	public GameObject prefab;

	public int itemIndex;

	public float cost = 5f;

	public AudioClip insertCashSFX;

	public AudioClip rejectCashSFX;

	public AudioClip dispenseSFX;

	public AudioClip dropSFX;

	public AudioClip hitSFX;

	public Transform buttonPosition;

	public Transform dispensorPosition;

	private sHUD hud;

	private sItemManager itemManager;

	private AudioSource source;

	private Animator animator;

	private bool dispensing;

	private bool itemDispensed;

	private bool itemStuck;

	private InteractionPoint interactionPoint;

	private void Awake()
	{
		hud = Object.FindObjectOfType<sHUD>();
		itemManager = Object.FindObjectOfType<sItemManager>();
		source = GetComponent<AudioSource>();
		animator = GetComponent<Animator>();
		interactionPoint = new GameObject("buy").AddComponent<InteractionPoint>();
		interactionPoint.transform.SetParent(base.transform);
		interactionPoint.listener = base.gameObject;
		interactionPoint.callback = "ButtonPressed";
	}

	private void Update()
	{
		UpdateInteractionPoint();
	}

	private void UpdateInteractionPoint()
	{
		if (CanBuy())
		{
			interactionPoint.gameObject.SetActive(value: true);
			interactionPoint.transform.position = buttonPosition.position;
			interactionPoint.gameObject.name = "buy";
		}
		if (itemDispensed)
		{
			interactionPoint.gameObject.SetActive(value: true);
			interactionPoint.transform.position = dispensorPosition.position;
			interactionPoint.gameObject.name = "take";
		}
		if (itemStuck)
		{
			interactionPoint.gameObject.SetActive(value: true);
			interactionPoint.transform.position = dispensorPosition.position;
			interactionPoint.gameObject.name = "kick";
		}
	}

	private void SpawnPrefab()
	{
		Object.Instantiate(prefab, dispensorPosition.position, dispensorPosition.rotation);
	}

	private void TakeItem()
	{
		itemDispensed = false;
		itemManager.EquipItem(itemIndex);
	}

	private void Kick()
	{
		itemStuck = false;
	}

	private IEnumerator Purchase()
	{
		dispensing = true;
		source.PlayOneShot(insertCashSFX);
		float cash = Mathf.Min(hud.money, cost);
		hud.SendPayment(cash);
		yield return new WaitForSeconds(2f);
		if (cash >= cost && Random.Range(0f, 1f) > 0.01f)
		{
			source.PlayOneShot(dispenseSFX);
			animator.Play("Dispense");
			yield return new WaitForSeconds(0.7f);
			while (Random.Range(0f, 1f) < 0.33f)
			{
				itemStuck = true;
				yield return new WaitUntil(() => !itemStuck);
				animator.Play("Shake");
				source.PlayOneShot(hitSFX);
				yield return new WaitForSeconds(0.4f);
			}
			animator.Play("Fall");
			yield return new WaitForSeconds(0.9f);
			if ((bool)prefab)
			{
				SpawnPrefab();
			}
			else
			{
				itemDispensed = true;
			}
		}
		else
		{
			source.PlayOneShot(rejectCashSFX);
			yield return new WaitForSeconds(0.5f);
			hud.ReceivePayment(cash);
		}
		yield return new WaitUntil(() => !itemDispensed);
		yield return new WaitForSeconds(1f);
		dispensing = false;
	}

	public void PlayDropSFX()
	{
		source.PlayOneShot(dropSFX);
	}

	private bool CanBuy()
	{
		if (!dispensing)
		{
			return hud.money > 0f;
		}
		return false;
	}

	private void ButtonPressed()
	{
		if (itemDispensed)
		{
			Invoke("TakeItem", 0.1f);
			itemDispensed = false;
			interactionPoint.gameObject.SetActive(value: false);
		}
		if (itemStuck)
		{
			Kick();
			interactionPoint.gameObject.SetActive(value: false);
		}
		if (CanBuy())
		{
			interactionPoint.gameObject.SetActive(value: false);
			dispensing = true;
			StartCoroutine(Purchase());
		}
	}
}
