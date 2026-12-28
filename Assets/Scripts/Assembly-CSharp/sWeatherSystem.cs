using UnityEngine;

public class sWeatherSystem : MonoBehaviour
{
	public static sWeatherSystem instance;

	[Header("Weather")]
	[Range(0f, 1f)]
	[Min(0f)]
	public float intensity;

	[Header("Settings")]
	public float maxFogDensity;

	private float fogStartDensity;

	public Color stormyFogColor;

	private Color fogStartColor;

	[Space]
	public float snowSpeedMultiplier;

	public float snowSlope = 30f;

	public AnimationCurve snowEmissionCurve;

	private float snowStartEmission;

	private ParticleSystem.EmissionModule snowEmission;

	private ParticleSystem.MainModule snow;

	[Header("References")]
	public Light lightSource;

	private float currentIntensity;

	private void Awake()
	{
		if (instance != null)
		{
			Object.Destroy(instance.gameObject);
		}
		instance = this;
	}

	private void Start()
	{
		fogStartDensity = RenderSettings.fogDensity;
		fogStartColor = RenderSettings.fogColor;
		UpdateWeather();
	}

	private void Update()
	{
		if (currentIntensity != intensity)
		{
			currentIntensity = intensity;
			UpdateWeather();
		}
	}

	private void UpdateWeather()
	{
		RenderSettings.fogDensity = Mathf.Lerp(fogStartDensity, maxFogDensity, intensity);
	}
}
