using UnityEngine;

public class Lighter : MonoBehaviour
{
	public AudioClip[] sounds;

	private AudioSource source;

	private Animator anim;

	public int state;

	public GameObject flame;

	private Light flameLight;

	private float flameScale;

	private sDayNightCycle sky;

	private void Awake()
	{
		source = GetComponent<AudioSource>();
		anim = GetComponent<Animator>();
		flameLight = flame.GetComponentInChildren<Light>();
		sky = Object.FindObjectOfType<sDayNightCycle>();
	}

	private void Update()
	{
		float num = 0.2f;
		flameScale = Mathf.Clamp(flameScale + Time.deltaTime * (1f / num) * (float)((state == 2) ? 1 : (-1)), 0f, 1f);
		flame.transform.localScale = Vector3.one * flameScale;
		flameLight.intensity = flameScale * 0.5f;
		if (state == 2)
		{
			sky.SetTemperatureBuff(0.333334f);
		}
	}

	private void PlaySound()
	{
		source.pitch = Random.Range(0.8f, 1.2f);
		source.PlayOneShot(sounds[0]);
	}

	private void ButtonPressed(sItemManager inventory)
	{
		state = (state + 1) % 3;
		source.pitch = Random.Range(0.8f, 1.2f);
		if (state == 0)
		{
			source.PlayOneShot(sounds[3]);
			anim.SetBool("Open", value: false);
		}
		else if (state == 1)
		{
			source.PlayOneShot(sounds[1]);
			anim.SetBool("Open", value: true);
		}
		else if (state == 2)
		{
			source.PlayOneShot(sounds[2]);
			if (Random.Range(0f, 1f) < 0.5f)
			{
				Invoke("Fail", 0.1f);
			}
		}
	}

	private void Fail()
	{
		if (state == 2)
		{
			state = 1;
		}
	}
}
