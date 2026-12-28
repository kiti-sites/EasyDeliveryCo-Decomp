using UnityEngine;

public class sRadioPlayer : MonoBehaviour
{
	[Range(0f, 1f)]
	public float signalStrength;

	private AnimationCurve musicFade;

	private AnimationCurve noiseFade;

	private float modulation = 500f;

	public int currentChannelIndex;

	[Space]
	public float frequency = 88.1f;

	[SerializeField]
	private float outsideVolume;

	public AudioSource source;

	private AudioLowPassFilter lowPass;

	private AudioLowPassFilter noiseLowPass;

	private AudioHighPassFilter highPass;

	private AudioSource noise;

	private float targetVolume;

	private float radioVolume;

	private sRadioSystem radioSystem;

	private int frameCount;

	private void Start()
	{
		source = GetComponent<AudioSource>();
		lowPass = GetComponent<AudioLowPassFilter>();
		highPass = GetComponent<AudioHighPassFilter>();
		source.velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
		noiseLowPass = base.transform.GetChild(0).GetComponent<AudioLowPassFilter>();
		noise = base.transform.GetChild(0).GetComponent<AudioSource>();
		radioSystem = sRadioSystem.instance;
		musicFade = radioSystem.musicFade;
		noiseFade = radioSystem.noiseFade;
		modulation = radioSystem.modulation;
	}

	private void Update()
	{
		source.spatialBlend = 1f;
		targetVolume = outsideVolume;
		lowPass.enabled = true;
		noiseLowPass.enabled = lowPass.enabled;
		noiseLowPass.cutoffFrequency = lowPass.cutoffFrequency;
		noiseLowPass.lowpassResonanceQ = lowPass.lowpassResonanceQ;
		radioVolume = Mathf.Lerp(radioVolume, targetVolume, Time.deltaTime * 4f);
		DoSignal();
	}

	private void OnEnable()
	{
		if ((bool)radioSystem)
		{
			ChangeChannel(0, ignoreSameTrack: false, syncTime: false);
		}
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

	private int GetCurrentChannel()
	{
		for (int i = 0; i < radioSystem.channels.Count; i++)
		{
			if (Mathf.Round(frequency * 100f) == Mathf.Round(radioSystem.channels[i].frequency * 100f))
			{
				return i;
			}
		}
		return -1;
	}

	private void DoSignal()
	{
		float num = signalStrength;
		if (num > 0f)
		{
			num *= radioSystem.channels[currentChannelIndex].signal;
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
		ChangeChannel(0, source.isPlaying, syncTime: false);
		frameCount++;
		if (frameCount > 300)
		{
			frameCount = 0;
			ChangeChannel(0, source.isPlaying, syncTime: true);
		}
	}

	private void ChangeChannel(int delta, bool ignoreSameTrack, bool syncTime)
	{
		if (source.enabled)
		{
			currentChannelIndex += delta;
			currentChannelIndex = (currentChannelIndex % radioSystem.channels.Count + radioSystem.channels.Count) % radioSystem.channels.Count;
			float startTimeAndClip = GetStartTimeAndClip(radioSystem.channels[currentChannelIndex], out var clip);
			if (syncTime)
			{
				source.time = startTimeAndClip;
			}
			if (!ignoreSameTrack || !(clip == source.clip))
			{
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
			if (num2 < channel.queue[j].length)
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
