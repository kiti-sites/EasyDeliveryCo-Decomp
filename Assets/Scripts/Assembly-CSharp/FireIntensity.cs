using UnityEngine;

public class FireIntensity : MonoBehaviour
{
	public ParticleSystem flames;

	public ParticleSystem smoke;

	public ParticleSystem sparks;

	public LightFlicker pointLight;

	[Space]
	[Range(0f, 1f)]
	public float intensity = 1f;

	private float flameStartY;

	private float lightIntensity;

	private float lightIntensityVariation;

	private float smokeSpeed;

	private sWeatherSystem weather;

	private AudioSource source;

	private void Start()
	{
		flameStartY = flames.transform.localPosition.y;
		smokeSpeed = smoke.main.startSpeed.constant;
		lightIntensity = pointLight.baseIntensity;
		lightIntensityVariation = pointLight.intensityVariation;
		weather = sWeatherSystem.instance;
		source = GetComponent<AudioSource>();
	}

	private void Update()
	{
		flames.transform.localScale = Vector3.one * intensity;
		flames.transform.localPosition = Vector3.up * (0.1f + (flameStartY - 0.1f) * intensity);
		ParticleSystem.MainModule main = smoke.main;
		main.startColor = Color.Lerp(Color.clear, Color.black, intensity);
		ParticleSystem.EmissionModule emission = smoke.emission;
		emission.rateOverTime = 2f + 2f * weather.intensity;
		main.startSpeed = smokeSpeed + weather.intensity * smokeSpeed * 1f;
		smoke.transform.LookAt(smoke.transform.position + (Vector3.up * 0.5f + Vector3.left * weather.intensity));
		ParticleSystem.EmissionModule emission2 = sparks.emission;
		emission2.rateOverTime = intensity * (5f + 5f * weather.intensity);
		sparks.transform.LookAt(sparks.transform.position + (Vector3.up * 0.5f + Vector3.left * weather.intensity));
		pointLight.baseIntensity = intensity * lightIntensity;
		pointLight.intensityVariation = intensity * lightIntensityVariation;
		source.volume = intensity;
	}
}
