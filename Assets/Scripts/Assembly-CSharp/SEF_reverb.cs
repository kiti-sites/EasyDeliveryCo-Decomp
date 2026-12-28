using UnityEngine;

public class SEF_reverb : MonoBehaviour
{
	public bool filterOn = true;

	[Range(0f, 0.5f)]
	public float delaySeconds = 0.12f;

	[Range(0f, 1f)]
	public float decay = 0.5f;

	[Range(1f, 3f)]
	public int stages = 3;

	private int delaySamples;

	private int delaySamples2;

	private float[] delayBufferLeft;

	private float[] delayBufferRight;

	private float[] delayBufferLeft2;

	private float[] delayBufferRight2;

	private float[] delayBufferLeft3;

	private float[] delayBufferRight3;

	private int bufferIndex;

	private void Start()
	{
		delayBufferLeft = new float[AudioSettings.outputSampleRate];
		delayBufferRight = new float[AudioSettings.outputSampleRate];
		delayBufferLeft2 = new float[AudioSettings.outputSampleRate];
		delayBufferRight2 = new float[AudioSettings.outputSampleRate];
		delayBufferLeft3 = new float[AudioSettings.outputSampleRate];
		delayBufferRight3 = new float[AudioSettings.outputSampleRate];
		for (int i = 0; i < AudioSettings.outputSampleRate; i++)
		{
			delayBufferLeft[i] = 0f;
			delayBufferRight[i] = 0f;
			delayBufferLeft2[i] = 0f;
			delayBufferRight2[i] = 0f;
			delayBufferLeft3[i] = 0f;
			delayBufferRight3[i] = 0f;
		}
		delaySamples = (int)(delaySeconds * (float)AudioSettings.outputSampleRate);
	}

	private void Update()
	{
		delaySamples = (int)(delaySeconds * (float)AudioSettings.outputSampleRate);
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (!filterOn || delaySeconds == 0f || delaySamples == 0)
		{
			return;
		}
		for (int i = 0; i < data.Length; i++)
		{
			float num;
			float num2;
			float num3;
			if (IsOdd(i) || channels == 1)
			{
				num = delayBufferLeft[bufferIndex];
				num2 = delayBufferLeft2[bufferIndex];
				num3 = delayBufferLeft3[bufferIndex];
				delayBufferLeft3[bufferIndex] = delayBufferLeft2[bufferIndex];
				delayBufferLeft2[bufferIndex] = delayBufferLeft[bufferIndex];
				delayBufferLeft[bufferIndex] = data[i];
			}
			else
			{
				num = delayBufferRight[bufferIndex];
				num2 = delayBufferRight2[bufferIndex];
				num3 = delayBufferRight3[bufferIndex];
				delayBufferRight3[bufferIndex] = delayBufferRight2[bufferIndex];
				delayBufferRight2[bufferIndex] = delayBufferRight[bufferIndex];
				delayBufferRight[bufferIndex] = data[i];
			}
			bufferIndex++;
			bufferIndex %= delaySamples;
			switch (stages)
			{
			case 1:
				data[i] += num * decay;
				break;
			case 2:
				data[i] = data[i] + num * decay + num2 * 2f * decay / 3f;
				break;
			case 3:
				data[i] = data[i] + num * decay + num2 * 2f * decay / 3f + num3 * decay / 3f;
				break;
			}
		}
	}

	private bool IsOdd(int value)
	{
		return value % 2 != 0;
	}
}
