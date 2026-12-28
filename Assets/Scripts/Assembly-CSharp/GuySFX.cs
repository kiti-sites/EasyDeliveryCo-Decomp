using UnityEngine;

public class GuySFX : MonoBehaviour
{
	private sCharacterController cc;

	[SerializeField]
	private AudioSource source;

	[Space]
	[SerializeField]
	private AudioClip doorOpen;

	[SerializeField]
	private AudioClip doorClose;

	[SerializeField]
	private AudioClip pickup;

	[SerializeField]
	private AudioClip putdown;

	[SerializeField]
	private AudioClip tailgateOpen;

	[SerializeField]
	private AudioClip tailgateClose;

	[SerializeField]
	private AudioClip[] footsteps;

	private void Start()
	{
		cc = GetComponentInParent<sCharacterController>();
		source.volume = 0f;
	}

	private void Update()
	{
		source.volume = Mathf.Clamp01(source.volume + Time.deltaTime);
	}

	public void DoorOpen()
	{
		source.PlayOneShot(doorOpen);
		Invoke("DoorClose", 0.15f);
	}

	public void DoorClose()
	{
		source.PlayOneShot(doorClose);
	}

	public void Tailgate(bool state)
	{
		if (state)
		{
			source.PlayOneShot(tailgateOpen);
		}
		else
		{
			source.PlayOneShot(tailgateClose);
		}
	}

	public void Package(bool place)
	{
		if (place)
		{
			source.PlayOneShot(putdown);
		}
		else
		{
			source.PlayOneShot(pickup);
		}
	}

	public void Step()
	{
		source.PlayOneShot(footsteps[Random.Range(0, footsteps.Length)]);
	}
}
