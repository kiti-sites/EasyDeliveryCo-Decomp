using System;
using UnityEngine;

public class SEF_Equalizer : MonoBehaviour
{
	public struct EQSTATE
	{
		public float lf;

		public float f1p0;

		public float f1p1;

		public float f1p2;

		public float f1p3;

		public float hf;

		public float f2p0;

		public float f2p1;

		public float f2p2;

		public float f2p3;

		public float sdm1;

		public float sdm2;

		public float sdm3;

		public float lg;

		public float mg;

		public float hg;
	}

	public bool filterOn = true;

	[Range(0f, 2f)]
	public float lowFreq = 1f;

	[Range(0f, 2f)]
	public float midFreq = 1f;

	[Range(0f, 2f)]
	public float highFreq = 1f;

	private static float vsa = 2.3283064E-10f;

	private EQSTATE eq;

	private void Start()
	{
		init_3band_state(ref eq, 880, 5000, 44100);
		eq.lg = 1f;
		eq.mg = 1f;
		eq.hg = 1f;
	}

	private void Update()
	{
		eq.lg = lowFreq;
		eq.mg = midFreq;
		eq.hg = highFreq;
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (filterOn)
		{
			for (int i = 0; i < data.Length; i++)
			{
				data[i] = do_3band(ref eq, data[i]);
			}
		}
	}

	private void init_3band_state(ref EQSTATE es, int lowfreq, int highfreq, int mixfreq)
	{
		es.lg = 1f;
		es.mg = 1f;
		es.hg = 1f;
		es.lf = 2f * Mathf.Sin(MathF.PI * ((float)lowfreq / (float)mixfreq));
		es.hf = 2f * Mathf.Sin(MathF.PI * ((float)highfreq / (float)mixfreq));
	}

	private float do_3band(ref EQSTATE es, float sample)
	{
		es.f1p0 += es.lf * (sample - es.f1p0) + vsa;
		es.f1p1 += es.lf * (es.f1p0 - es.f1p1);
		es.f1p2 += es.lf * (es.f1p1 - es.f1p2);
		es.f1p3 += es.lf * (es.f1p2 - es.f1p3);
		float f1p = es.f1p3;
		es.f2p0 += es.hf * (sample - es.f2p0) + vsa;
		es.f2p1 += es.hf * (es.f2p0 - es.f2p1);
		es.f2p2 += es.hf * (es.f2p1 - es.f2p2);
		es.f2p3 += es.hf * (es.f2p2 - es.f2p3);
		float num = es.sdm3 - es.f2p3;
		float num2 = es.sdm3 - (num + f1p);
		f1p *= es.lg;
		num2 *= es.mg;
		num *= es.hg;
		es.sdm3 = es.sdm2;
		es.sdm2 = es.sdm1;
		es.sdm1 = sample;
		return f1p + num2 + num;
	}
}
