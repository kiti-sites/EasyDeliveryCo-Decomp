using UnityEngine;
using UnityEngine.InputSystem;

public class Headlights : MonoBehaviour
{
	[SerializeField]
	private GameObject headLights;

	private Material carMat;

	[SerializeField]
	private GameObject model;

	[SerializeField]
	private Texture emissiveBreaking;

	[SerializeField]
	private Texture emissiveRegular;

	[Space]
	[SerializeField]
	private AudioClip headlightsOn;

	[SerializeField]
	private AudioClip headlightsOff;

	[SerializeField]
	private AudioClip horn;

	private AudioSource source;

	private sCarController car;

	private void Start()
	{
		source = GetComponent<AudioSource>();
		car = GetComponentInParent<sCarController>();
		carMat = model.GetComponent<MeshRenderer>().material;
	}

	private void Update()
	{
		if (sInputManager.players[car.player].headlightsPressed && !car.GuyActive)
		{
			Toggle();
		}
		if (sInputManager.players[car.player].hornPressed && !car.GuyActive)
		{
			source.PlayOneShot(horn);
		}
	}

	public void Toggle(InputAction.CallbackContext context)
	{
		if (context.performed && !car.GuyActive)
		{
			Toggle();
		}
	}

	public void Toggle()
	{
		headLights.SetActive(!headLights.activeSelf);
		PlaySound(headLights.activeSelf);
	}

	public void PlaySound(bool turningON)
	{
		if (turningON)
		{
			source.PlayOneShot(headlightsOn);
		}
		else
		{
			source.PlayOneShot(headlightsOff);
		}
	}

	public void Break(bool breaking)
	{
		if ((bool)carMat)
		{
			if (breaking)
			{
				carMat.SetTexture("_EmissionMap", emissiveBreaking);
			}
			else if (!breaking)
			{
				carMat.SetTexture("_EmissionMap", emissiveRegular);
			}
		}
	}

	private void OnDestroy()
	{
		carMat.SetTexture("_EmissionMap", emissiveRegular);
	}
}
