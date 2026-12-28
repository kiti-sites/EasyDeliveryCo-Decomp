using UnityEngine;

public class sSuspensionSFX : MonoBehaviour
{
	[SerializeField]
	private AudioClip[] squeakIn;

	[SerializeField]
	private AudioClip[] squeakOut;

	[SerializeField]
	private float threashold = 0.01f;

	[SerializeField]
	private float maxVelocity = 0.2f;

	private AudioSource source;

	private sCarController car;

	private float previousOffset;

	private void Start()
	{
		source = SetupAudioSource(base.gameObject, squeakIn[0], 1f);
		car = GetComponentInParent<sCarController>();
	}

	private void FixedUpdate()
	{
		float num = 0f;
		for (int i = 0; i < car.wheels.Length; i++)
		{
			if (num < car.wheels[i].suspention.offset)
			{
				num = car.wheels[i].suspention.offset;
			}
		}
		float num2 = num - previousOffset;
		previousOffset = num;
		float volumeScale = Mathf.Clamp01(Mathf.Abs(num2) / maxVelocity);
		if (num2 > threashold)
		{
			source.PlayOneShot(squeakIn[Random.Range(0, squeakIn.Length)], volumeScale);
		}
		if (num2 < 0f - threashold)
		{
			source.PlayOneShot(squeakOut[Random.Range(0, squeakOut.Length)], volumeScale);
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
		audioSource.time = Random.Range(0f, clip.length);
		audioSource.Play();
		audioSource.minDistance = 5f;
		audioSource.spread = 360f;
		return audioSource;
	}
}
