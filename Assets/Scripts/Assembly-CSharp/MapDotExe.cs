using UnityEngine;

public class MapDotExe : ScreenProgram
{
	public sPathFinder navigation;

	public GameObject sky;

	private sWeatherSystem weather;

	private sDayNightCycle dayNightCycle;

	private Vector2 mapPosition;

	public override void Setup()
	{
		mouseIcon = 144;
		mapPosition = new Vector2(R.width - 256 - 16 + 4, 16f);
		weather = sky.GetComponent<sWeatherSystem>();
		dayNightCycle = sky.GetComponent<sDayNightCycle>();
	}

	public override void Resume()
	{
	}

	public override void Draw()
	{
		R.spr(0f, 64f, mapPosition.x, mapPosition.y, 256f, 192f);
		Vector2 vector = WorldToMapPoint(navigation.car.transform.position);
		bool flip = Vector3.Dot(navigation.car.transform.forward, Vector3.right) < 0f;
		R.spr(0f, 32f, (int)vector.x - 8, (float)((int)vector.y - 7) - Mathf.Sin(Time.unscaledTime * 32f) * 0.5f, 16f, 16f, flip);
		Vector2 vector2 = WorldToMapPoint(navigation.dest.transform.position);
		R.spr(16f, 32f, (int)vector2.x - 6, (float)((int)vector2.y - 12) - Mathf.Sin(Time.unscaledTime * 4f) * 2f, 11f, 12f);
		DrawWeather();
		R.put(GetTime(), 10f, 60f);
	}

	private Vector2 WorldToMapPoint(Vector3 point)
	{
		return new Vector2(500f - point.x, point.z + 500f) / 1000f * 256f + mapPosition;
	}

	private void DrawPath()
	{
		foreach (sPathFinder.Link item in navigation.currentPath)
		{
			Vector2 vector = WorldToMapPoint(item.from.transform.position);
			R.spr(32f, 32f, vector.x - 4f, vector.y - 4f);
		}
	}

	private string GetTime()
	{
		float time = dayNightCycle.time;
		float num = time * 24f;
		float num2 = (num - (float)(int)num) * 60f;
		string text = ((int)(num % 12f)).ToString() ?? "";
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		if (text == "00")
		{
			text = "12";
		}
		string text2 = ((int)num2).ToString() ?? "";
		if (text2.Length < 2)
		{
			text2 = "0" + text2;
		}
		return text + ":" + text2 + "\n" + ((time < 0.5f) ? "AM" : "PM");
	}

	private void DrawWeather()
	{
		float num = Mathf.Min(weather.intensity, 0.999f);
		int num2 = 32 + (int)(num * 4f) * 32;
		R.spr(num2, 0f, 14f, 15f, 32f, 32f);
		string text = Mathf.Abs(Mathf.Round(dayNightCycle.Temperature())).ToString() ?? "";
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		R.put("-" + text, 18f, 48f);
		R.spr(48f, 32f, 42f, 48f);
	}
}
