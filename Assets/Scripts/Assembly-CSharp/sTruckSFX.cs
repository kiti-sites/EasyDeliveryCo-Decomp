using UnityEngine;

public class sTruckSFX : MonoBehaviour
{
	private class SFX
	{
		public AudioSource audio;

		public SEF_Equalizer eq;

		public SEF_lowpass lowpass;
	}

	[SerializeField]
	private AudioClip driveClip;

	[SerializeField]
	private AudioClip tireClip;

	[SerializeField]
	private AudioClip tireClipWood;

	[SerializeField]
	private AudioClip slideClip;

	private SFX tire;

	private SFX slide;

	private sCarController car;

	[Header("Drive Settings")]
	public float idlePitch = 0.9f;

	public float maxAcceleration;

	public float maxPitch;

	public AnimationCurve pitchOverAcceleration;

	public float velocityPitchContribution;

	public float midEqLow = 0.35f;

	public float midEqHigh = 1.2f;

	public float pitchDamper;

	public float targetPitch;

	private float acceleration;

	private float lastVelocity;

	public float volumeScale;

	private void Start()
	{
		car = GetComponentInParent<sCarController>();
		tire = newSFX(tireClip, 0f, hasEQ: false);
		slide = newSFX(slideClip, 0f, hasEQ: false);
	}

	private void Update()
	{
		if (PauseSystem.paused)
		{
			volumeScale = Mathf.Lerp(volumeScale, 0f, Time.unscaledDeltaTime * 4f);
		}
		else
		{
			volumeScale = Mathf.Lerp(volumeScale, 1f, Time.deltaTime);
		}
		DrivingSFX();
		SlideSFX();
	}

	private void FixedUpdate()
	{
	}

	private void SlideSFX()
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < car.wheels.Length; i++)
		{
			if (car.wheels[i].slide > num)
			{
				num = car.wheels[i].slide;
				num2 = car.rb.GetPointVelocity(car.wheels[i].suspention.position).magnitude;
			}
		}
		slide.audio.volume = volumeScale * Mathf.Lerp(slide.audio.volume, Mathf.Clamp(num / 10f, 0f, 1f), Time.fixedDeltaTime * 10f) * 0.8f;
		slide.audio.pitch = Mathf.Lerp(slide.audio.pitch, 0.8f + Mathf.Clamp(num2 / 10f, 0f, 1f) * 0.5f, Time.fixedDeltaTime * 10f);
	}

	private void DrivingSFX()
	{
		float num = Vector3.Project(car.rb.velocity, car.transform.forward).magnitude;
		if (car.Airbourne())
		{
			num = 0f;
		}
		acceleration = (num - lastVelocity) / Time.fixedDeltaTime;
		lastVelocity = num;
		tire.audio.volume = volumeScale * Mathf.Lerp(tire.audio.volume, Mathf.Clamp(num / 10f, 0f, 1f), Time.fixedDeltaTime * 4f);
		tire.audio.pitch = Mathf.Lerp(tire.audio.pitch, 1f + Mathf.Clamp(num / car.maxSpeed, 0f, 1f) * 0.5f, Time.fixedDeltaTime * 4f);
		acceleration += Mathf.Max(Mathf.Abs(car.input.y) * car.tireSpinThreashold - num, 0f);
		targetPitch = idlePitch + Mathf.Max(num * velocityPitchContribution, 0f);
		if (acceleration > 0f)
		{
			targetPitch += pitchOverAcceleration.Evaluate(Mathf.Clamp(acceleration / maxAcceleration, 0f, 1f)) * (maxPitch - 1f);
		}
		if (Mathf.Abs(car.input.y) < 0.1f)
		{
			targetPitch = idlePitch;
		}
	}

	private SFX newSFX(AudioClip clip, float startingVolume, bool hasEQ)
	{
		SFX sFX = new SFX();
		GameObject gameObject = new GameObject("AudioSource");
		gameObject.transform.SetParent(base.transform, worldPositionStays: false);
		sFX.audio = SetupAudioSource(gameObject, clip, startingVolume);
		if (hasEQ)
		{
			sFX.eq = gameObject.AddComponent<SEF_Equalizer>();
		}
		return sFX;
	}

	private AudioSource SetupAudioSource(GameObject g, AudioClip clip, float startingVolume)
	{
		AudioSource audioSource = g.AddComponent<AudioSource>();
		audioSource.outputAudioMixerGroup = PauseSystem.pauseSystem.masterMix.FindMatchingGroups("SFX")[0];
		audioSource.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
		audioSource.clip = clip;
		audioSource.volume = startingVolume;
		audioSource.spatialBlend = 1f;
		audioSource.loop = true;
		audioSource.dopplerLevel = 0f;
		audioSource.time = Random.Range(0f, clip.length);
		audioSource.Play();
		audioSource.minDistance = 5f;
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.maxDistance = 30f;
		return audioSource;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Bridge"))
		{
			tire.audio.clip = tireClipWood;
			tire.audio.Play();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Bridge"))
		{
			tire.audio.clip = tireClip;
			tire.audio.Play();
		}
	}
}
