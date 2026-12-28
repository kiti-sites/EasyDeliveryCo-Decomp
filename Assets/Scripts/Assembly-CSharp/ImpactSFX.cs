using UnityEngine;

public class ImpactSFX : MonoBehaviour
{
	public AudioClip[] impactSounds;

	public float minVelocity;

	public float maxVelocity;

	public bool playSoundOnStart = true;

	private AudioSource source;

	public void Start()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (base.enabled)
		{
			if (!source)
			{
				source = SetupAudioSource(base.gameObject, impactSounds[0], 1f);
			}
			float magnitude = collision.relativeVelocity.magnitude;
			if (magnitude > minVelocity)
			{
				source.pitch = 0.9f + Mathf.Clamp01(magnitude / maxVelocity) * 0.3f;
				source.PlayOneShot(impactSounds[Random.Range(0, impactSounds.Length)], Mathf.Clamp01(magnitude / maxVelocity));
			}
		}
	}

	private AudioSource SetupAudioSource(GameObject g, AudioClip clip, float startingVolume)
	{
		AudioSource audioSource = g.AddComponent<AudioSource>();
		audioSource.outputAudioMixerGroup = PauseSystem.pauseSystem.masterMix.FindMatchingGroups("SFX")[0];
		audioSource.clip = clip;
		audioSource.volume = startingVolume;
		audioSource.spatialBlend = 1f;
		audioSource.loop = false;
		audioSource.dopplerLevel = 0f;
		if (playSoundOnStart)
		{
			audioSource.Play();
		}
		audioSource.minDistance = 5f;
		audioSource.spread = 0f;
		audioSource.priority = 200;
		return audioSource;
	}
}
