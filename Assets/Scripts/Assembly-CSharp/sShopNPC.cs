using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class sShopNPC : MonoBehaviour
{
	public GameObject camTarget;

	public AudioClip talkSound;

	public int npcDataIndex;

	private sCharacterInteraction guy;

	private sCarController car;

	private sHUD hud;

	private Animator anim;

	private AudioSource source;

	[Header("Dialog")]
	[TextArea(2, 10)]
	public string dialog;

	private bool dialogStarted;

	private InteractionPoint actionPoint;

	private void Start()
	{
		guy = Object.FindFirstObjectByType<sCharacterInteraction>();
		car = Object.FindFirstObjectByType<sCarController>();
		hud = Object.FindFirstObjectByType<sHUD>();
		anim = GetComponent<Animator>();
		source = GetComponent<AudioSource>();
		StartCoroutine(DoDialog());
		actionPoint = new GameObject("talk").AddComponent<InteractionPoint>();
		actionPoint.transform.parent = base.transform;
		actionPoint.transform.position = base.transform.position + Vector3.up * 0.5f;
		actionPoint.callback = "ButtonPressed";
		actionPoint.listener = base.gameObject;
		sNPCInformation sNPCInformation2 = Object.FindObjectOfType<sNPCInformation>();
		dialog = sNPCInformation2.GetLine(npcDataIndex);
		talkSound = sNPCInformation2.GetVoice(npcDataIndex);
	}

	private void Update()
	{
		DrawMarkers();
		if (!Physics.Raycast(base.transform.position + Vector3.up, Vector3.up, 2f))
		{
			Debug.DrawRay(base.transform.position + Vector3.up, Vector3.up);
		}
		else
		{
			Debug.DrawRay(base.transform.position + Vector3.up, Vector3.up, Color.red);
		}
	}

	private void DrawMarkers()
	{
		if (!dialogStarted && actionPoint.gameObject.activeSelf)
		{
			_ = car.transform.position;
			if (car.GuyActive)
			{
				_ = guy.transform.position;
			}
			float num = Vector3.Distance(base.transform.position, car.transform.position);
			if (num > 2f && num < 40f)
			{
				hud.DrawWorldPointMarker(base.transform.position + Vector3.up * 2f);
			}
		}
	}

	private IEnumerator DoDialog()
	{
		yield return new WaitUntil(() => dialogStarted);
		yield return null;
		bool hasHit = Physics.Raycast(base.transform.position + Vector3.up, Vector3.up, 2f);
		if (hasHit)
		{
			dialog = "Do you mind?";
		}
		hud.dialog.DoDialog(dialog, talkSound);
		sCharacterController cc = guy.GetComponent<sCharacterController>();
		cc.enabled = false;
		anim.SetBool("Talking", value: true);
		while (hud.dialog.dialogStarted)
		{
			anim.SetBool("Talking", !hud.dialog.lineComplete);
			yield return null;
		}
		anim.SetBool("Talking", value: false);
		cc.enabled = true;
		camTarget.SetActive(value: false);
		sNPCInformation sNPCInformation2 = Object.FindObjectOfType<sNPCInformation>();
		dialog = sNPCInformation2.npcData[npcDataIndex].signOff;
		dialogStarted = false;
		yield return new WaitForSeconds(1f);
		if (!hasHit)
		{
			actionPoint.gameObject.SetActive(value: true);
		}
		StartCoroutine(DoDialog());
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
		source.pitch = Random.Range(0.8f, 1.2f);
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
		actionPoint.gameObject.SetActive(value: false);
	}
}
