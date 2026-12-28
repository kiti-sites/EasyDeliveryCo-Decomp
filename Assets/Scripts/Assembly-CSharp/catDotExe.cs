using UnityEngine;

public class catDotExe : ScreenProgram
{
	private int t;

	private Vector2 catPos;

	private Vector2 offset;

	private bool catGrabbed;

	private float lastFrameTime;

	private float[] lastFrameRates;

	public override void Setup()
	{
		mouseIcon = 144;
		catPos = new Vector2(R.width / 2, R.height / 2);
		lastFrameRates = new float[60];
	}

	public override void Resume()
	{
	}

	public override void Draw()
	{
		if ((mouse - catPos).magnitude < 8f)
		{
			mouseIcon = 144;
			if (mouseButtonDown)
			{
				offset = mouse - catPos;
				catGrabbed = true;
			}
		}
		else
		{
			mouseIcon = 112;
		}
		if (mouseButton)
		{
			mouseIcon = 160;
			if (catGrabbed)
			{
				catPos = mouse - offset;
			}
		}
		else
		{
			catGrabbed = false;
		}
		t++;
		float num = push(lastFrameRates, 1f / (Time.unscaledTime - lastFrameTime));
		put("FPS: " + (int)lastFrameRates[lastFrameRates.Length - 1] + "\n - low: " + (int)num + "\n - avg: " + (int)avg(lastFrameRates), 2, 2);
		lastFrameTime = Time.unscaledTime;
		put("frames: " + t, 2, 5);
		int[] array = new int[6] { 0, 16, 32, 48, 32, 16 };
		R.spr(array[(int)((float)t / 10f) % array.Length], 0f, catPos.x - 8f, catPos.y - 8f - (float)(catGrabbed ? 4 : 0), 16f, 16f);
	}

	private float push(float[] a, float b)
	{
		float num = 10000f;
		for (int i = 0; i < a.Length - 1; i++)
		{
			a[i] = a[i + 1];
			if (a[i] < num)
			{
				num = a[i];
			}
		}
		a[^1] = b;
		return num;
	}

	private float avg(float[] a)
	{
		float num = 0f;
		for (int i = 0; i < a.Length - 1; i++)
		{
			num += a[i];
		}
		return num / (float)a.Length;
	}
}
