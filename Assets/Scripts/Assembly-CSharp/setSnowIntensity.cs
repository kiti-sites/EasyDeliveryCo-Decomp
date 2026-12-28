using UnityEngine;

public class setSnowIntensity : MonoBehaviour
{
	public ParticleSystem percipitation;

	private sWeatherSystem weather;

	private float snowStartEmission;

	private ParticleSystem.EmissionModule snowEmission;

	private ParticleSystem.MainModule snow;

	private void Start()
	{
		weather = Object.FindObjectOfType<sWeatherSystem>();
		snowEmission = percipitation.emission;
		snow = percipitation.main;
		snowStartEmission = snowEmission.rateOverTime.constant;
	}

	private void Update()
	{
		snow.startSpeed = weather.intensity * weather.snowSlope;
		snowEmission.rateOverTime = weather.snowEmissionCurve.Evaluate(weather.intensity) * snowStartEmission;
		snow.simulationSpeed = 1f + (weather.snowSpeedMultiplier - 1f) * weather.intensity;
	}
}
