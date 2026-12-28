using System.Collections;
using UnityEngine;

public class DogGuy : MonoBehaviour
{
	public string id;

	public GameObject dog;

	public GameObject dogHead;

	[Space]
	public GameObject campfire;

	public GameObject camTarget;

	private sCharacterInteraction guy;

	private sHUD hud;

	private sItemManager inventory;

	public bool lookingAtGuy;

	private Vector3 lookTarget;

	public float lookSpeed = 2f;

	public AudioClip talkSound;

	[Space]
	[TextArea(2, 10)]
	public string[] dialog;

	public int dialogIndex;

	[Space]
	[TextArea(2, 10)]
	public string successDialog;

	[Space]
	public GameObject[] inlineEnable;

	[Space]
	public float disableDistance = 150f;

	public int lastRequiredDialog;

	public bool talkRequired = true;

	public int requiredItem = -1;

	public bool itemRequired;

	public GameObject[] areEnabled;

	public GameObject[] areDisabled;

	public bool conditionsRequired;

	[Space]
	public GameObject[] toEnable;

	public GameObject[] toDisable;

	private InteractionPoint actionPoint;

	private Animator anim;

	private AudioSource humming;

	private bool finished;

	private bool hasTalked;

	private void Start()
	{
		if (IsFinished())
		{
			Toggle();
			for (int i = 0; i < inlineEnable.Length; i++)
			{
				Object.Destroy(inlineEnable[i], 1f);
			}
			Object.Destroy(base.gameObject);
			return;
		}
		hud = Object.FindObjectOfType<sHUD>();
		guy = Object.FindObjectOfType<sCharacterInteraction>();
		inventory = Object.FindObjectOfType<sItemManager>();
		actionPoint = new GameObject("talk").AddComponent<InteractionPoint>();
		actionPoint.transform.parent = base.transform.GetChild(0);
		actionPoint.transform.localPosition = Vector3.up;
		actionPoint.listener = base.gameObject;
		actionPoint.callback = "Talk";
		anim = GetComponentInChildren<Animator>();
		humming = GetComponentInChildren<AudioSource>();
		for (int j = 0; j < toEnable.Length; j++)
		{
			toEnable[j].SetActive(value: false);
		}
	}

	private void Update()
	{
		DogLook();
		if (ConditionsMet())
		{
			if (!finished)
			{
				finished = true;
				SetFinished(finished: true);
				Toggle();
			}
			Vector3 position = guy.car.transform.position;
			if (guy.car.GuyActive)
			{
				position = guy.transform.position;
			}
			if (Vector3.Distance(base.transform.position, position) > disableDistance || !hud.radio.gameObject.activeInHierarchy)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	private bool ConditionsMet()
	{
		bool flag = hasTalked;
		bool flag2 = requiredItem < 0 || inventory.inventory.Contains(requiredItem);
		bool flag3 = true;
		for (int i = 0; i < areEnabled.Length; i++)
		{
			flag3 &= areEnabled[i].activeInHierarchy;
		}
		for (int j = 0; j < areDisabled.Length; j++)
		{
			flag3 &= !areDisabled[j].activeInHierarchy;
		}
		bool flag4 = true;
		if (talkRequired)
		{
			flag4 &= flag;
		}
		if (itemRequired)
		{
			flag4 &= flag2;
		}
		if (conditionsRequired)
		{
			flag4 &= flag3;
		}
		return flag4;
	}

	private void Toggle()
	{
		for (int i = 0; i < toEnable.Length; i++)
		{
			toEnable[i].SetActive(value: true);
		}
		for (int j = 0; j < toDisable.Length; j++)
		{
			toDisable[j].SetActive(value: false);
		}
		if (hasTalked)
		{
			return;
		}
		for (int k = 0; k < inlineEnable.Length; k++)
		{
			if ((bool)inlineEnable[k])
			{
				inlineEnable[k].SetActive(value: true);
			}
		}
	}

	private bool IsFinished()
	{
		return PlayerPrefs.GetInt("deliveryDog" + id, 0) == 1;
	}

	private void SetFinished(bool finished)
	{
		PlayerPrefs.SetInt("deliveryDog" + id, finished ? 1 : 0);
	}

	private void ResetSaveData()
	{
		PlayerPrefs.DeleteKey("deliveryDog" + id);
	}

	private void Talk()
	{
		StopAllCoroutines();
		StartCoroutine(DoDialog());
		if (dialogIndex >= lastRequiredDialog)
		{
			hasTalked = true;
		}
	}

	private IEnumerator DoDialog()
	{
		lookingAtGuy = true;
		actionPoint.gameObject.SetActive(value: false);
		sCharacterController cc = guy.GetComponent<sCharacterController>();
		cc.enabled = false;
		humming.gameObject.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		yield return null;
		string separator = "@doInline";
		string text = dialog[dialogIndex];
		if (ConditionsMet() && successDialog != "")
		{
			text = successDialog;
		}
		string[] lines = text.Split(separator);
		for (int i = 0; i < lines.Length; i++)
		{
			hud.dialog.DoDialog(lines[i], talkSound);
			while (hud.dialog.dialogStarted)
			{
				if ((bool)anim)
				{
					anim.SetBool("Talking", !hud.dialog.lineComplete);
				}
				yield return null;
			}
			if (i != lines.Length - 1 && (bool)inlineEnable[i])
			{
				inlineEnable[i].SetActive(value: true);
			}
		}
		cc.enabled = true;
		dialogIndex = Mathf.Min(dialog.Length - 1, dialogIndex + 1);
		lookingAtGuy = false;
		yield return new WaitForSeconds(1f);
		actionPoint.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(4f);
		humming.gameObject.SetActive(value: true);
	}

	private void DogLook()
	{
		if (lookingAtGuy)
		{
			if (guy.car.GuyActive)
			{
				lookTarget = guy.transform.position + Vector3.up;
			}
			else
			{
				lookTarget = guy.car.transform.position;
			}
		}
		else
		{
			lookTarget = campfire.transform.position + Vector3.up * 0.5f;
		}
		Quaternion rotation = dogHead.transform.rotation;
		dogHead.transform.LookAt(lookTarget);
		dogHead.transform.rotation = Quaternion.Lerp(rotation, dogHead.transform.rotation, Time.deltaTime * lookSpeed);
	}
}
