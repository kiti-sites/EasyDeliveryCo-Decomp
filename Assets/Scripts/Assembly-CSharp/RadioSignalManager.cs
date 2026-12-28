using UnityEngine;

public class RadioSignalManager : MonoBehaviour
{
	private sRadioSystem radio;

	public float lowSignal = 0.1f;

	public GameObject[] signalActivators;

	private void Start()
	{
		radio = Object.FindObjectOfType<sRadioSystem>();
	}

	private void Update()
	{
		for (int i = 0; i < signalActivators.Length; i++)
		{
			if (!signalActivators[i] || signalActivators[i].activeInHierarchy)
			{
				if (radio.channels[i].signal != 1f)
				{
					radio.channels[i].signal = 1f;
					if (!radio.source.enabled)
					{
						radio.ToggleRadio();
					}
					radio.frequency = radio.channels[i].frequency;
					radio.currentChannelIndex = radio.GetCurrentChannel();
				}
			}
			else
			{
				radio.channels[i].signal = lowSignal;
			}
		}
	}
}
