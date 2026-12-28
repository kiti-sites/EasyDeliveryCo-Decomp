using UnityEngine;

public class SEF_biquad : MonoBehaviour
{
	public bool filterOn = true;

	[Range(20f, 10000f)]
	public float cutoffFrequency = 1000f;

	[Range(-25f, 25f)]
	public float resonance;

	private float mX1;

	private float mX2;

	private float mY1;

	private float mY2;

	private float pi = 3.142857f;

	private float cutoff = 20f;

	private float res;

	private float mA0;

	private float mA1;

	private float mA2;

	private float mB1;

	private float mB2;

	private void Start()
	{
		cutoff = cutoffFrequency;
		res = resonance;
		biquad();
	}

	private void Update()
	{
		cutoff = cutoffFrequency;
		res = resonance;
		biquad();
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (filterOn)
		{
			for (int i = 0; i < data.Length; i++)
			{
				float num = data[i];
				data[i] = mA0 * data[i] + mA1 * mX1 + mA2 * mX2 - mB1 * mY1 - mB2 * mY2;
				mX2 = mX1;
				mX1 = num;
				mY2 = mY1;
				mY1 = data[i];
			}
		}
	}

	private void biquad()
	{
		cutoff = 2f * cutoffFrequency / (float)AudioSettings.outputSampleRate;
		res = Mathf.Pow(10f, 0.05f * (0f - resonance));
		float num = 0.5f * res * Mathf.Sin(pi * cutoff);
		float num2 = 0.5f * (1f - num) / (1f + num);
		float num3 = (0.5f + num2) * Mathf.Cos(pi * cutoff);
		float num4 = (0.5f + num2 - num3) * 0.25f;
		mA0 = 2f * num4;
		mA1 = 4f * num4;
		mA2 = 2f * num4;
		mB1 = 2f * (0f - num3);
		mB2 = 2f * num2;
	}
}
