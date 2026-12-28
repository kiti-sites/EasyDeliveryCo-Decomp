using UnityEngine;
using UnityEngine.Audio;

public class sAmbiance : MonoBehaviour
{
	[SerializeField]
	private AudioSource strongWind;

	[SerializeField]
	private AudioSource baseWind;

	[SerializeField]
	private AnimationCurve baseWindVolume;

	[SerializeField]
	private AnimationCurve strongWindVolume;

	[SerializeField]
	private sCarController car;

	[Space]
	[SerializeField]
	private float inCarLowpass;

	[SerializeField]
	private float outsideVoume;

	[SerializeField]
	private AudioMixerGroup sfxGroup;

	[SerializeField]
	private GameObject playerInside;

	public float volume;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		strongWind.volume = strongWindVolume.Evaluate(sWeatherSystem.instance.intensity) * volume;
		baseWind.volume = baseWindVolume.Evaluate(sWeatherSystem.instance.intensity) * volume;
		if ((bool)car && car.GuyActive && !playerInside.activeSelf)
		{
			sfxGroup.audioMixer.SetFloat("LowpassFilter", 22000f);
			sfxGroup.audioMixer.SetFloat("volumeOutside", outsideVoume);
		}
		else
		{
			float value = (playerInside.activeSelf ? 1000f : inCarLowpass);
			sfxGroup.audioMixer.SetFloat("LowpassFilter", value);
			sfxGroup.audioMixer.SetFloat("volumeOutside", 1f);
		}
	}
}
