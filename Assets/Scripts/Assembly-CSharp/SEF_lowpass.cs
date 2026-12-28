using System;
using UnityEngine;

public class SEF_lowpass : MonoBehaviour
{
	public bool filterOn = true;

	[Range(100f, 5000f)]
	public int cutoffFrequency = 1000;

	[Range(0.1f, 1.41421f)]
	public float resonance = 0.2f;

	private float a1;

	private float a2;

	private float a3;

	private float b1;

	private float b2;

	private float in_1;

	private float in_2;

	private float out_1;

	private float out_2;

	private void Start()
	{
		lowPass();
	}

	private void Update()
	{
		lowPass();
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (filterOn)
		{
			for (int i = 0; i < data.Length; i++)
			{
				float num = data[i];
				data[i] = a1 * data[i] + a2 * in_1 + a3 * in_2 - b1 * out_1 - b2 * out_2;
				in_2 = in_1;
				in_1 = num;
				out_2 = out_1;
				out_1 = data[i];
			}
		}
	}

	private void lowPass()
	{
		float num = 1f / Mathf.Tan(MathF.PI * (float)cutoffFrequency / (float)AudioSettings.outputSampleRate);
		a1 = 1f / (1f + resonance * num + num * num);
		a2 = 2f * a1;
		a3 = a1;
		b1 = 2f * (1f - num * num) * a1;
		b2 = (1f - resonance * num + num * num) * a1;
	}
}
