using UnityEngine;

public class DaylightSensor : MonoBehaviour
{
	public GameObject[] nightTime;

	public GameObject[] dayTime;

	public float threashold;

	private sDayNightCycle cycle;

	private bool dark = true;

	private void Start()
	{
		cycle = Object.FindAnyObjectByType<sDayNightCycle>();
		dark = 1f - Mathf.Abs(cycle.time * 2f - 1f) > threashold;
	}

	private void Update()
	{
		float num = 1f - Mathf.Abs(cycle.time * 2f - 1f);
		if (num < threashold && !dark)
		{
			dark = true;
			GameObject[] array = nightTime;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			array = dayTime;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
		}
		if (num > threashold && dark)
		{
			dark = false;
			GameObject[] array = nightTime;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			array = dayTime;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
		}
	}
}
