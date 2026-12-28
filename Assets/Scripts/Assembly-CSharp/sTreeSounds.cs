using UnityEngine;

public class sTreeSounds : MonoBehaviour
{
	private AudioSource source;

	public Transform target;

	private void Start()
	{
		source = GetComponent<AudioSource>();
		source.time = Random.Range(0f, source.clip.length);
	}

	private void FixedUpdate()
	{
		if (Vector3.Distance(target.position, base.transform.position) > 80f)
		{
			source.enabled = false;
		}
		else
		{
			source.enabled = true;
		}
		source.volume = 0.5f + sWeatherSystem.instance.intensity * 0.5f;
	}
}
