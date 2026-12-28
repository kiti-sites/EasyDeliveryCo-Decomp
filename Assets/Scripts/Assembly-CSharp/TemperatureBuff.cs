using UnityEngine;

public class TemperatureBuff : MonoBehaviour
{
	public float temperature = 60f;

	private sDayNightCycle sky;

	private void Start()
	{
		sky = Object.FindObjectOfType<sDayNightCycle>();
	}

	private void Update()
	{
		sky.SetTemperatureBuff(temperature);
	}
}
