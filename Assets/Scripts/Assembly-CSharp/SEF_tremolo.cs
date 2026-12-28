using UnityEngine;

public class SEF_tremolo : MonoBehaviour
{
	public bool filterOn = true;

	[Range(0f, 3f)]
	public float depth = 1f;

	[Range(2000f, 8000f)]
	public int effectRate = 4000;

	private static int counter;

	private static int tester;

	private static float offset;

	private void Start()
	{
		counter = 1;
		tester = 0;
		offset = 1f - depth;
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (filterOn)
		{
			for (int i = 0; i < data.Length; i++)
			{
				data[i] = performTremolo(data[i]);
				tremoloShift();
			}
		}
	}

	private float performTremolo(float xin)
	{
		return ((float)tester * depth / (float)effectRate + offset) * xin;
	}

	private void tremoloShift()
	{
		tester += counter;
		if (tester > effectRate)
		{
			counter = -1;
		}
		else if (tester == 0)
		{
			counter = 1;
		}
	}
}
