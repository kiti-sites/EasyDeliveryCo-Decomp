using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class sRadioSystem : MonoBehaviour
{
	public static sRadioSystem instance;

	[Range(0f, 1f)]
	public float signalStrength;

	public AnimationCurve musicFade;

	public AnimationCurve noiseFade;

	public float modulation = 500f;

	[Space]
	public List<RadioChannel> channels;

	[Space]
	public int currentChannelIndex;

	[Space]
	public float frequency = 88.1f;

	public float frequencyMin = 88.1f;

	public float frequencyMax = 107.9f;

	[Space]
	public float channelsPerSecond = 4f;

	public float scanPauseDuration = 3f;

	public sCarController car;

	private Headlights headlights;

	[SerializeField]
	private float outsideVolume;

	public AudioSource source;

	private AudioLowPassFilter lowPass;

	private AudioLowPassFilter noiseLowPass;

	private AudioHighPassFilter highPass;

	private AudioSource noise;

	private float targetVolume;

	private float radioVolume;

	private bool scanning;

	private bool scanningPaused;

	private float scanDirection = 1f;

	private bool stopScanningAtChannel;

	private int frameCount;

	private void Awake()
	{
		if ((bool)instance)
		{
			Object.Destroy(instance);
		}
		instance = this;
	}

	private void Start()
	{
		source = GetComponent<AudioSource>();
		lowPass = GetComponent<AudioLowPassFilter>();
		highPass = GetComponent<AudioHighPassFilter>();
		source.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
		noiseLowPass = base.transform.GetChild(0).GetComponent<AudioLowPassFilter>();
		noise = base.transform.GetChild(0).GetComponent<AudioSource>();
		if ((bool)car)
		{
			headlights = car.GetComponentInChildren<Headlights>();
		}
		foreach (RadioChannel channel in channels)
		{
			channel.queue = channel.GetRandomizedClone();
		}
		frequency = 91.1f;
		currentChannelIndex = GetCurrentChannel();
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		if (sInputManager.players[0].radioPressed)
		{
			SetInput(sInputManager.players[0].radioInput);
		}
		if (!car || car.GuyActive)
		{
			source.spatialBlend = 1f;
			targetVolume = outsideVolume;
			lowPass.enabled = true;
		}
		else
		{
			targetVolume = 1f;
			source.spatialBlend = 0f;
			lowPass.enabled = false;
		}
		noiseLowPass.enabled = lowPass.enabled;
		noiseLowPass.cutoffFrequency = lowPass.cutoffFrequency;
		noiseLowPass.lowpassResonanceQ = lowPass.lowpassResonanceQ;
		if ((bool)car)
		{
			base.transform.position = car.transform.position;
		}
		radioVolume = Mathf.Lerp(radioVolume, targetVolume, Time.deltaTime * 4f);
		DoScanning();
		DoSignal();
	}

	public string Frequency()
	{
		string text = (Mathf.Round(frequency * 100f) / 100f).ToString() ?? "";
		if (!text.Contains("."))
		{
			text += ".0";
		}
		return text;
	}

	public bool IsScanning()
	{
		if (!scanning)
		{
			return scanningPaused;
		}
		return true;
	}

	private void DoScanning()
	{
		if (!scanning)
		{
			return;
		}
		frequency += Mathf.Max(Time.deltaTime * channelsPerSecond * scanDirection, 0.1f);
		WrapFrequency();
		currentChannelIndex = GetCurrentChannel();
		if (currentChannelIndex >= 0)
		{
			scanDirection = 1f;
			scanning = false;
			if (!stopScanningAtChannel)
			{
				scanningPaused = true;
				Invoke("ResumeScan", scanPauseDuration);
			}
			else
			{
				stopScanningAtChannel = false;
			}
		}
	}

	private void ResumeScan()
	{
		scanning = true;
		scanningPaused = false;
	}

	public int GetCurrentChannel()
	{
		for (int i = 0; i < channels.Count; i++)
		{
			if (Mathf.Round(frequency * 100f) == Mathf.Round(channels[i].frequency * 100f) && channels[i].signal > 0.5f)
			{
				return i;
			}
		}
		return -1;
	}

	private void WrapFrequency()
	{
		if (frequency > frequencyMax)
		{
			frequency = frequencyMin;
		}
		if (frequency < frequencyMin)
		{
			frequency = frequencyMax;
		}
	}

	private void DoSignal()
	{
		float num = signalStrength;
		if (currentChannelIndex >= 0 && num > 0f)
		{
			num *= channels[currentChannelIndex].signal;
		}
		num -= Mathf.PerlinNoise1D(Time.time * modulation) * (1f - signalStrength);
		num = Mathf.Clamp01(num);
		highPass.cutoffFrequency = noiseFade.Evaluate(1f - num) * 2000f;
		noise.volume = noiseFade.Evaluate(1f - num) * radioVolume;
		source.volume = musicFade.Evaluate(num) * radioVolume;
	}

	private void FixedUpdate()
	{
		if (currentChannelIndex < 0)
		{
			signalStrength = 0f;
			source.Stop();
			return;
		}
		signalStrength = 1f;
		ChangeChannel(0, source.isPlaying, syncTime: false);
		frameCount++;
		if (frameCount > 300)
		{
			frameCount = 0;
			ChangeChannel(0, source.isPlaying, syncTime: true);
		}
	}

	public void SetInput(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			SetInput(context.ReadValue<Vector2>());
		}
	}

	public void SetInput(Vector2 v)
	{
		if (car.GuyActive)
		{
			return;
		}
		if (Mathf.Abs(v.x) > 0f)
		{
			if (!source.enabled)
			{
				return;
			}
			scanning = true;
			scanningPaused = false;
			scanDirection = ((!(v.x < 0f)) ? 1 : (-1));
			stopScanningAtChannel = true;
		}
		if (v.y < 0f)
		{
			ToggleRadio();
		}
		if (v.y > 0f && source.enabled)
		{
			if ((bool)car)
			{
				headlights.PlaySound(source.enabled);
			}
			if (scanningPaused)
			{
				ResumeScan();
				CancelInvoke();
			}
			scanning = !scanning;
		}
	}

	public void ToggleRadio()
	{
		source.enabled = !source.enabled;
		noise.enabled = source.enabled;
		scanning = false;
		if ((bool)car)
		{
			headlights.PlaySound(source.enabled);
		}
		radioVolume = 0f;
	}

	private void ChangeChannel(int delta, bool ignoreSameTrack, bool syncTime)
	{
		if (source.enabled)
		{
			currentChannelIndex += delta;
			currentChannelIndex = (currentChannelIndex % channels.Count + channels.Count) % channels.Count;
			float startTimeAndClip = GetStartTimeAndClip(channels[currentChannelIndex], out var clip);
			if (syncTime)
			{
				source.time = startTimeAndClip;
			}
			if (!ignoreSameTrack || !(clip == source.clip))
			{
				source.time = startTimeAndClip;
				source.clip = clip;
				source.time = startTimeAndClip;
				source.Play();
				radioVolume = 0f;
			}
		}
	}

	private float GetStartTimeAndClip(RadioChannel channel, out AudioClip clip)
	{
		float num = 0f;
		for (int i = 0; i < channel.queue.Length; i++)
		{
			num += channel.queue[i].length;
		}
		float num2 = Time.unscaledTime % num;
		for (int j = 0; j < channel.queue.Length; j++)
		{
			if (num2 <= channel.queue[j].length)
			{
				clip = channel.queue[j];
				return num2;
			}
			num2 -= channel.queue[j].length;
		}
		clip = null;
		return -1f;
	}
}
