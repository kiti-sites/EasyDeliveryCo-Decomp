using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class sDayNightCycle : MonoBehaviour
{
	[Range(0f, 1f)]
	public float time = 0.25f;

	[Space]
	public Color dayTime;

	public Color nightTime;

	public Gradient skyColor;

	public AnimationCurve dayLight;

	[Space]
	public GameObject headLights;

	private float localYRotation;

	private Light lightSource;

	[Header("Time")]
	public float weatherSpeed = 0.01f;

	public float dayDuration = 60f;

	[Header("Temperature")]
	public float lowTemp = -20f;

	public float highTemp = -8f;

	public float windChill = -10f;

	public float tempFluctuation = 2f;

	public float noiseSpeed = 1f;

	public AnimationCurve tempOverTime;

	public float temperatureBuff;

	[Space]
	public ReflectionProbe reflectionProbe;

	public bool randomWeather = true;

	public bool oldLighting = true;

	private float weatherTarget;

	private Coroutine weatherCycle;

	private bool firstStarted = true;

	private void Start()
	{
		localYRotation = base.transform.localEulerAngles.y;
		lightSource = GetComponentInChildren<Light>();
		StartCoroutine(UpdateSkyReflection());
		SetRandomWeather();
		sHUD sHUD2 = Object.FindAnyObjectByType<sHUD>();
		if (sHUD2 != null)
		{
			time = ((float)(sHUD2.timePlayed % (double)dayDuration) / dayDuration + 0.251f) % 1f;
		}
	}

	private void Update()
	{
		base.transform.localEulerAngles = new Vector3(Mathf.Lerp(-180f, 180f, time), localYRotation, 0f);
		float num = 1f - Mathf.Abs(time * 2f - 1f);
		Color fogColor = ((!oldLighting) ? skyColor.Evaluate(1f - dayLight.Evaluate(num)) : Color.Lerp(nightTime, dayTime, dayLight.Evaluate(num)));
		RenderSettings.fogColor = fogColor;
		RenderSettings.ambientLight = RenderSettings.fogColor;
		lightSource.intensity = Mathf.Min(dayLight.Evaluate(num), 1f - sWeatherSystem.instance.intensity);
		if (!oldLighting)
		{
			lightSource.intensity = 0f;
		}
		lightSource.shadowStrength = lightSource.intensity;
		float num2 = Mathf.PerlinNoise1D(Time.unscaledTime * weatherSpeed) * 0.2f - 0.1f;
		float value = weatherTarget + num2;
		if (!randomWeather)
		{
			value = sWeatherSystem.instance.intensity;
		}
		sWeatherSystem.instance.intensity = Mathf.MoveTowards(sWeatherSystem.instance.intensity, Mathf.Clamp(value, 0f, 1f), Time.unscaledDeltaTime / 20f);
		time = (time + Time.deltaTime * (1f / dayDuration)) % 1f;
	}

	public void SetRandomWeather()
	{
		if (weatherCycle != null)
		{
			StopCoroutine(weatherCycle);
		}
		weatherCycle = StartCoroutine(WeatherCycle());
	}

	private IEnumerator WeatherCycle()
	{
		float[] weathers = new float[3] { 0f, 0.4f, 1f };
		while (true)
		{
			weatherTarget = weathers[Random.Range(0, weathers.Length)];
			if (firstStarted)
			{
				weatherTarget = 0f;
				firstStarted = false;
			}
			float num = Random.Range(0, 480);
			yield return new WaitForSecondsRealtime(num);
		}
	}

	private IEnumerator UpdateSkyReflection()
	{
		while (true)
		{
			if (oldLighting)
			{
				reflectionProbe.clearFlags = ReflectionProbeClearFlags.Skybox;
			}
			else
			{
				reflectionProbe.clearFlags = ReflectionProbeClearFlags.SolidColor;
			}
			reflectionProbe.backgroundColor = RenderSettings.fogColor;
			reflectionProbe.RenderProbe();
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	public void SetTemperatureBuff(float temperature)
	{
		temperatureBuff = Mathf.Max(temperature, temperatureBuff);
	}

	public float Temperature()
	{
		return Mathf.Lerp(lowTemp, highTemp, tempOverTime.Evaluate(time)) + windChill * sWeatherSystem.instance.intensity + (Mathf.PerlinNoise1D(Time.time * noiseSpeed) * tempFluctuation - tempFluctuation / 2f);
	}
}
