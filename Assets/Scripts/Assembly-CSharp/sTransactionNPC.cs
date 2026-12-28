using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class sTransactionNPC : MonoBehaviour
{
	[Serializable]
	public class Dialog
	{
		[TextArea(2, 10)]
		public string text;

		public float duration;
	}

	public AudioClip talkSound;

	public float price;

	public string callback;

	public bool partialPayments;

	private sCharacterInteraction guy;

	private sHUD hud;

	private sItemManager itemManager;

	private sDayNightCycle sky;

	private Animator anim;

	private AudioSource source;

	[Header("Dialog")]
	public Dialog[] dialog;

	public bool dialogStarted;

	private InteractionPoint actionPoint;

	private InteractionPoint itemActionPoint;

	private void Awake()
	{
		guy = UnityEngine.Object.FindFirstObjectByType<sCharacterInteraction>();
		hud = UnityEngine.Object.FindFirstObjectByType<sHUD>();
		itemManager = UnityEngine.Object.FindObjectOfType<sItemManager>();
		sky = UnityEngine.Object.FindObjectOfType<sDayNightCycle>();
		anim = GetComponent<Animator>();
		source = GetComponent<AudioSource>();
		actionPoint = new GameObject("pay").AddComponent<InteractionPoint>();
		actionPoint.transform.parent = base.transform;
		actionPoint.transform.position = base.transform.position + Vector3.up * 0.5f + Vector3.forward * 0.5f;
		actionPoint.callback = "ButtonPressed";
		actionPoint.listener = base.gameObject;
		itemActionPoint = new GameObject("buy").AddComponent<InteractionPoint>();
		itemActionPoint.transform.parent = base.transform;
		itemActionPoint.transform.position = base.transform.position + Vector3.up * 0.5f + Vector3.forward * 0.5f;
		itemActionPoint.validItemInteractions = new List<int>();
		for (int i = 0; i < itemManager.itemInfo.Length; i++)
		{
			itemActionPoint.validItemInteractions.Add(i);
		}
		itemActionPoint.callback = "ButtonPressedWithItem";
		itemActionPoint.listener = base.gameObject;
		sNPCInformation sNPCInformation2 = UnityEngine.Object.FindFirstObjectByType<sNPCInformation>();
		talkSound = sNPCInformation2.GetVoice(GetComponent<sNPCAppearence>().npcIndex);
	}

	private void Update()
	{
		sky.SetTemperatureBuff(3f);
	}

	public IEnumerator DoAltDialog(Dialog[] dialog)
	{
		sCharacterController cc = guy.GetComponent<sCharacterController>();
		cc.enabled = false;
		actionPoint.gameObject.SetActive(value: false);
		anim.SetBool("Talking", value: true);
		for (int i = 0; i < dialog.Length; i++)
		{
			string text = dialog[i].text;
			hud.dialog.DoDialog(text, talkSound);
			while (hud.dialog.dialogStarted)
			{
				anim.SetBool("Talking", !hud.dialog.lineComplete);
				yield return null;
			}
		}
		cc.enabled = true;
		actionPoint.gameObject.SetActive(value: true);
		dialogStarted = false;
	}

	private IEnumerator DoDialog()
	{
		yield return null;
		sCharacterController cc = guy.GetComponent<sCharacterController>();
		cc.enabled = false;
		actionPoint.gameObject.SetActive(value: false);
		bool canPay = true;
		float currentCost = price;
		float payment = currentCost;
		if (currentCost > hud.money)
		{
			canPay = partialPayments && hud.money > 0f;
			payment = hud.money;
		}
		for (int i = 0; i < dialog.Length; i++)
		{
			string text = dialog[i].text;
			bool noPay = false;
			if (currentCost > 0f && text.Contains("$noPay "))
			{
				continue;
			}
			if (text.Contains("$noPay "))
			{
				noPay = true;
			}
			if ((!canPay || !text.Contains("$cantPay ")) && ((canPay && currentCost != payment) || !text.Contains("$partial")))
			{
				text = text.Replace("$cantPay ", "");
				text = text.Replace("$noPay ", "");
				text = text.Replace("$partial", ToMoney(payment));
				text = text.Replace("$price", ToMoney(currentCost));
				yield return null;
				hud.dialog.DoDialog(text, talkSound);
				while (hud.dialog.dialogStarted)
				{
					anim.SetBool("Talking", !hud.dialog.lineComplete);
					yield return null;
				}
				if (noPay)
				{
					canPay = false;
					break;
				}
			}
		}
		cc.enabled = true;
		actionPoint.gameObject.SetActive(value: true);
		dialogStarted = false;
		if (canPay)
		{
			SendMessage("MakePayment", payment);
		}
		if (!canPay)
		{
			SendMessage("PutItemsAway", SendMessageOptions.DontRequireReceiver);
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

	private void SpeakWords(string s)
	{
		int num = CountVowels(s) + 1;
		for (int i = 0; i < num; i++)
		{
			Invoke("PlayWordSFX", (float)i * talkSound.length);
		}
	}

	private void PlayWordSFX()
	{
		source.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
		source.PlayOneShot(talkSound);
	}

	private int CountVowels(string t)
	{
		List<char> list = new char[5] { 'a', 'e', 'i', 'o', 'u' }.ToList();
		int num = 0;
		for (int i = 0; i < t.Length; i++)
		{
			if (list.Contains(t[i]))
			{
				num++;
			}
		}
		return num;
	}

	public void ButtonPressed()
	{
		dialogStarted = true;
		StartCoroutine(DoDialog());
	}

	public void ButtonPressedWithItem(int index)
	{
		itemManager.PutAway();
		ButtonPressed();
	}
}
