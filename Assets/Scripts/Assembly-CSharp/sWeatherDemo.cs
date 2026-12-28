using System;
using System.Collections.Generic;
using UnityEngine;

public class sWeatherDemo : MonoBehaviour
{
	[Serializable]
	public class Weather
	{
		public float time;

		public float stormIntensity;
	}

	public float weatherDuration;

	public List<Weather> weather;

	private sDayNightCycle dayNightCycle;

	private int index;

	private float timer;

	private void Start()
	{
		dayNightCycle = GetComponent<sDayNightCycle>();
		timer = Time.time;
	}

	private void Update()
	{
		if (Time.time - timer > weatherDuration)
		{
			timer = Time.time;
			dayNightCycle.time = weather[index].time;
			sWeatherSystem.instance.intensity = weather[index].stormIntensity;
			index = (index + 1) % weather.Count;
		}
	}
}
