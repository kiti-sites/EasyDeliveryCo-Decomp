using UnityEngine;

public class sToggleSave : MonoBehaviour
{
	public string id;

	private bool isActive = true;

	public bool startActive = true;

	[Space]
	public bool isInteractable;

	private InteractionPoint actionPoint;

	public string toggleOnLabel;

	public string toggleOffLabel;

	[Space]
	public bool reusable;

	public float reuseDelay = 1f;

	public GameObject[] targetObjects;

	private bool canToggle = true;

	private AudioSource source;

	private void Start()
	{
		isActive = PlayerPrefs.GetInt("deliveryToggle" + id, startActive ? 1 : 0) == 1;
		UpdateTargetObjects();
		if (!reusable && isActive != startActive)
		{
			Object.Destroy(this);
			return;
		}
		if (isInteractable)
		{
			actionPoint = base.gameObject.AddComponent<InteractionPoint>();
			actionPoint.listener = base.gameObject;
			actionPoint.callback = "DoToggle";
			if (isActive)
			{
				base.gameObject.name = toggleOffLabel;
			}
			else
			{
				base.gameObject.name = toggleOnLabel;
			}
		}
		source = GetComponent<AudioSource>();
	}

	public void ResetSaveData()
	{
		PlayerPrefs.DeleteKey("deliveryToggle" + id);
	}

	private void Toggle()
	{
		isActive = !isActive;
		PlayerPrefs.SetInt("deliveryToggle" + id, isActive ? 1 : 0);
		if (isActive)
		{
			base.gameObject.name = toggleOffLabel;
		}
		else
		{
			base.gameObject.name = toggleOnLabel;
		}
		UpdateTargetObjects();
	}

	private void UpdateTargetObjects()
	{
		for (int i = 0; i < targetObjects.Length; i++)
		{
			targetObjects[i].SetActive(isActive);
		}
	}

	private void DoToggle()
	{
		if (canToggle)
		{
			canToggle = false;
			Debug.Log("Toggle Save Toggled!");
			if ((bool)source)
			{
				source.Play();
			}
			Toggle();
			if (!reusable)
			{
				base.enabled = false;
				Object.Destroy(this);
			}
			else
			{
				Invoke("Reenable", reuseDelay);
			}
		}
	}

	private void Reenable()
	{
		canToggle = true;
	}

	private void OnTriggerExit(Collider other)
	{
		DoToggle();
	}
}
