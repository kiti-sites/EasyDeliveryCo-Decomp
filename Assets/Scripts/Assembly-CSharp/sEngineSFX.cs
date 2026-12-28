using UnityEngine;

public class sEngineSFX : MonoBehaviour
{
	public AudioClip idleLoop;

	public AudioClip idleLowFuelLoop;

	public AudioClip driveLoop;

	public AudioClip intenseLoop;

	private AudioSource idle;

	private AudioSource idleLowFuel;

	private AudioSource drive;

	private AudioSource intense;

	private AudioDistortionFilter distortionFilter;

	private sCarController car;

	[Space]
	[Range(0f, 1f)]
	public float blend;

	[Range(0f, 1f)]
	public float intensity;

	[Space]
	public float blendPoint = 0.2f;

	public float blendWidth = 0.1f;

	public AnimationCurve blendCurve;

	[Space]
	public float idlePitchStart = 1f;

	public float idlePitchRange = 0.1f;

	[Space]
	public float drivePitchStart = 0.6f;

	public float drivePitchRange = 0.6f;

	public float offset = -0.2f;

	[Space]
	[Range(0f, 1f)]
	public float rpm;

	[Range(0f, 1f)]
	public float rpmFloor;

	[Space]
	public AnimationCurve rpmCurve;

	public AnimationCurve intensityCurve;

	public AnimationCurve wobbleCurve;

	[Space]
	public float rpmWobbleFrequency = 30f;

	public float rpmWobbleFrequencyRange = 5f;

	public float rpmWobbleAmplitude = 0.2f;

	[Space]
	public float maxSpeed = 30f;

	[Space]
	[Range(0f, 1f)]
	public float speed;

	[Space]
	public float engineVolumeMax = 0.5f;

	private float engineVolume = 1f;

	[Space]
	public bool doShifting;

	private void Start()
	{
		car = GetComponentInParent<sCarController>();
		idle = newSFX(idleLoop, 1f);
		idleLowFuel = newSFX(idleLowFuelLoop, 1f);
		drive = newSFX(driveLoop, 0.4f);
		intense = newSFX(intenseLoop, 0.5f);
		distortionFilter = intense.gameObject.AddComponent<AudioDistortionFilter>();
	}

	private void Update()
	{
		float magnitude = Vector3.Project(car.rb.velocity, car.transform.forward).magnitude;
		float num = car.tireSpinThreashold * car.drivePowerScale;
		float b = car.input.y * Mathf.Clamp01((num - Mathf.Abs(magnitude)) / num);
		if (car.Airbourne())
		{
			b = car.input.y / 2f;
		}
		float num2 = magnitude / maxSpeed;
		num2 *= Mathf.Clamp01(Mathf.Abs(car.input.y) + 0.2f);
		speed = Mathf.Lerp(speed, num2, Time.deltaTime * 8f);
		float num3 = 0f;
		for (int i = 0; i < car.wheels.Length; i++)
		{
			if (car.wheels[i].slide > num3)
			{
				num3 = car.wheels[i].slide;
				_ = car.rb.GetPointVelocity(car.wheels[i].suspention.position).magnitude;
			}
		}
		float num4 = Mathf.Clamp(num3 / 10f, 0f, 1f);
		if (num4 > 0.5f && drive.time > Mathf.Max(0.5f, (1f - num4) * 2f) && speed < 0.9f)
		{
			drive.time = 0.04f + Random.Range(0f, 1f);
			intense.time = 0.04f + Random.Range(0f, 1f);
		}
		intensity = Mathf.Lerp(intensity, car.Airbourne() ? 0f : intensityCurve.Evaluate(Mathf.Max(rpm)), Time.deltaTime * 2f);
		distortionFilter.distortionLevel = intensityCurve.Evaluate(Mathf.Max(speed)) * 0.5f;
		rpmFloor = Mathf.Lerp(rpmFloor, rpmCurve.Evaluate(Mathf.Max(speed, b)) - 0.05f, Time.deltaTime * 1f);
		if (doShifting)
		{
			rpm = Mathf.Lerp(rpm, rpmCurve.Evaluate(Mathf.Max(speed * 2f, b)), Time.deltaTime * 0.5f);
			if ((double)rpm > 0.95)
			{
				rpm = rpmFloor;
				drive.time = Random.Range(0f, 1f);
				intense.time = Random.Range(0f, 1f);
			}
		}
		else
		{
			rpm = rpmFloor;
		}
		blend = rpm;
		float num5 = rpm;
		num5 += Mathf.Sin(Time.time * (rpmWobbleFrequency + wobbleCurve.Evaluate(rpm) * rpmWobbleFrequencyRange)) * (wobbleCurve.Evaluate(rpm) * rpmWobbleAmplitude);
		float b2 = (PauseSystem.paused ? 0f : engineVolumeMax);
		engineVolume = Mathf.Lerp(engineVolume, b2, Time.unscaledDeltaTime * 2f);
		Blend();
		idle.pitch = GetPitch(num5, idlePitchStart, idlePitchRange, 0f, blendPoint);
		idleLowFuel.pitch = idle.pitch;
		drive.pitch = GetPitch(num5, drivePitchStart, drivePitchRange, blendPoint, 1f);
		intense.pitch = drive.pitch + offset;
	}

	private float GetPitch(float rpm, float start, float range, float blendStart, float blendEnd)
	{
		float t = Mathf.Clamp((rpm - blendStart) / (blendEnd - blendStart), 0f, 1.1f);
		return Mathf.Lerp(start, start + range, t);
	}

	private void Blend()
	{
		float time = Mathf.Clamp01((blend - (blendPoint - blendWidth / 2f)) / blendWidth);
		float num = blendCurve.Evaluate(time) * engineVolume;
		idle.volume = engineVolume / engineVolumeMax;
		idleLowFuel.volume = engineVolume / engineVolumeMax * (1f - car.drivePowerScale) * 0.5f;
		drive.volume = num * (1f - blendCurve.Evaluate(intensity));
		intense.volume = num * blendCurve.Evaluate(intensity);
	}

	private AudioSource newSFX(AudioClip clip, float startingVolume)
	{
		GameObject gameObject = new GameObject("AudioSource");
		gameObject.transform.SetParent(base.transform, worldPositionStays: false);
		return SetupAudioSource(gameObject, clip, startingVolume);
	}

	private AudioSource SetupAudioSource(GameObject g, AudioClip clip, float startingVolume)
	{
		AudioSource audioSource = g.AddComponent<AudioSource>();
		audioSource.outputAudioMixerGroup = PauseSystem.pauseSystem.masterMix.FindMatchingGroups("Engine")[0];
		audioSource.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
		audioSource.clip = clip;
		audioSource.volume = startingVolume;
		audioSource.spatialBlend = 1f;
		audioSource.loop = true;
		audioSource.dopplerLevel = 1f;
		audioSource.time = Random.Range(0f, clip.length);
		audioSource.Play();
		audioSource.minDistance = 5f;
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.spread = 0f;
		audioSource.maxDistance = 100f;
		return audioSource;
	}
}
