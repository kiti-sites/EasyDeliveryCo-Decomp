using UnityEngine;

public class SEF_delay : MonoBehaviour
{
	public bool filterOn = true;

	[Range(0f, 150f)]
	public int sampesInDelay = 70;

	[Range(0f, 2f)]
	public float delayBlend = 0.7f;

	[Range(0f, 2f)]
	public float delayVolume = 0.7f;

	[Range(0f, 1f)]
	public float feedbackVolume = 0.5f;

	private int delayReader;

	private int delayWriter;

	private static int bufferSize = 64000;

	private float[] dataBuffer = new float[bufferSize];

	private void Start()
	{
		delayWriter = bufferSize - 1;
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (filterOn && sampesInDelay != 0)
		{
			for (int i = 0; i < data.Length; i++)
			{
				data[i] = performDelay(data[i]);
			}
		}
	}

	private float performDelay(float dataIn)
	{
		delayReader = delayWriter - sampesInDelay;
		if (delayReader < 0)
		{
			delayReader += bufferSize - 1;
		}
		int num = delayReader;
		int num2 = delayReader - 1;
		if (num2 < 0)
		{
			num2 += bufferSize - 1;
		}
		float num3 = dataBuffer[num];
		float num4 = dataIn + num3 * feedbackVolume;
		dataBuffer[delayWriter] = num4;
		float result = num4 * delayBlend + num3 * delayVolume;
		delayWriter++;
		if (delayWriter > bufferSize - 1)
		{
			delayWriter = 0;
		}
		return result;
	}
}
