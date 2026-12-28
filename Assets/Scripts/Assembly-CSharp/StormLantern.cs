using UnityEngine;

public class StormLantern : MonoBehaviour
{
	public AudioClip creakSFX;

	public AudioClip lightSFX;

	[Space]
	public GameObject flame;

	[Space]
	public int state;

	private sDayNightCycle sky;

	private AudioSource source;

	private Light pointLight;

	private float startingIntensity;

	public float intensity;

	private void Awake()
	{
		sky = Object.FindObjectOfType<sDayNightCycle>();
		source = GetComponent<AudioSource>();
		pointLight = GetComponentInChildren<Light>();
		startingIntensity = pointLight.intensity;
		pointLight.intensity = 0f;
	}

	private void Update()
	{
		if (state == 1 && (bool)sky)
		{
			sky.SetTemperatureBuff(0.3333334f);
		}
		intensity = Mathf.Clamp01(intensity + Time.deltaTime * 8f * (float)((state != 0) ? 1 : (-1)));
		pointLight.intensity = intensity * startingIntensity;
		flame.transform.localScale = Vector3.one * intensity;
	}

	private void PlaySound()
	{
		source.pitch = Random.Range(0.8f, 1.2f);
		source.Play();
	}

	private void ButtonPressed(sItemManager inventory)
	{
		if (state == 0)
		{
			source.pitch = Random.Range(0.8f, 1.2f);
			source.PlayOneShot(lightSFX);
			state = 1;
			if (Random.Range(0f, 1f) < 0.2f)
			{
				Invoke("TurnOff", 0.1f);
			}
		}
		else if (state == 1)
		{
			source.pitch = Random.Range(0.8f, 1.2f);
			source.PlayOneShot(creakSFX);
			TurnOff();
		}
	}

	private void TurnOff()
	{
		state = 0;
	}
}
