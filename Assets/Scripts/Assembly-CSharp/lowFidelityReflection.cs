using UnityEngine;

public class lowFidelityReflection : MonoBehaviour
{
	private ReflectionProbe probe;

	public float frequency = 5f;

	private void Start()
	{
		probe = GetComponent<ReflectionProbe>();
		InvokeRepeating("UpdateProbe", 0f, frequency);
	}

	private void UpdateProbe()
	{
		probe.backgroundColor = RenderSettings.fogColor;
		probe.RenderProbe();
	}
}
