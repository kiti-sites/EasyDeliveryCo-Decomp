using UnityEngine;

public class LightFlicker : MonoBehaviour
{
	private Light pointLight;

	public float baseIntensity = 1f;

	public float intensityVariation = 0.5f;

	public float flickerSpeed = 1f;

	private void Start()
	{
		pointLight = GetComponent<Light>();
	}

	private void Update()
	{
		float num = Mathf.PerlinNoise1D(Time.time * flickerSpeed);
		pointLight.intensity = baseIntensity + intensityVariation * num;
	}
}
