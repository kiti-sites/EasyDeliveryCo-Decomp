using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sHUD : MonoBehaviour
{
	public class Marker
	{
		private Vector2 p;

		private string label;

		private MiniRenderer R;

		private bool isSprite;

		private Rect spr;

		public Marker(sHUD H, MiniRenderer R, Vector3 point, string label, Vector2 offset)
		{
			this.R = R;
			p = H.WorldToHUDPoint(point) + offset;
			this.label = label;
			H.markers.Add(this);
		}

		public Marker(sHUD H, MiniRenderer R, Vector3 point, string label)
		{
			this.R = R;
			p = H.WorldToHUDPoint(point);
			this.label = label;
			H.markers.Add(this);
		}

		public Marker(sHUD H, MiniRenderer R, Vector3 point, float x, float y, float w, float h)
		{
			this.R = R;
			p = H.WorldToHUDPoint(point);
			spr = new Rect(x, y, w, h);
			isSprite = true;
			H.markers.Add(this);
		}

		public void Draw()
		{
			if (isSprite)
			{
				R.spr(spr.x, spr.y, (float)(int)p.x - spr.width / 2f, (float)(int)p.y - spr.height / 2f, spr.width, spr.height);
			}
			else if (label == null)
			{
				R.spr(48f, 32f, (int)p.x - 1, (int)p.y - 1);
			}
			else
			{
				R.put(label, p.x, p.y - 8f);
			}
		}
	}

	public abstract class Particles
	{
		public abstract void Draw();
	}

	public class NotificationParticles : Particles
	{
		private sHUD H;

		private MiniRenderer R;

		private string s;

		private float lifeTime;

		private float lifeSpan = 2f;

		public NotificationParticles(sHUD H, string text, float delay)
		{
			this.H = H;
			R = H.R;
			lifeSpan = delay;
			s = text;
			H.particles.Add(this);
		}

		public override void Draw()
		{
			lifeTime += Time.deltaTime;
			float num = Mathf.Min(24f, 80f - 96f * (lifeTime / lifeSpan));
			float num2 = Mathf.Max(0f, (float)(16 + s.Length * 8) - lifeTime / lifeSpan * 8f * (float)(16 + s.Length * 8));
			num2 += (float)(R.width - 68 - (16 + s.Length * 8));
			R.put(s, num2 + 16f, num);
			R.spr(160f, 0f, (int)num2, (int)num - 4);
			H.controls.DrawControl(R, 3, "", num2, num);
			if (lifeTime > lifeSpan)
			{
				Kill();
			}
		}

		public void Kill()
		{
			H.particles.Remove(this);
		}
	}

	public class TextParticles : Particles
	{
		private sHUD H;

		private MiniRenderer R;

		public float value;

		private string s;

		private Vector2 pos;

		private float sign;

		private float lifeTime;

		private float lifeSpan = 2f;

		public TextParticles(sHUD H, float payment)
		{
			this.H = H;
			R = H.R;
			value = Mathf.Abs(payment);
			sign = 0f - Mathf.Sign(payment);
			pos = new Vector2(16f, 16f * sign);
			s = ((sign < 0f) ? "+ " : "- ") + H.ToMoney(value);
			H.particles.Add(this);
		}

		public TextParticles(sHUD H, string text, float delay)
		{
			this.H = H;
			R = H.R;
			lifeSpan = delay;
			sign = -1f;
			pos = new Vector2(-80f, 16f * sign);
			s = text;
			H.particles.Add(this);
		}

		public override void Draw()
		{
			lifeTime += Time.deltaTime;
			pos.y += sign * Time.deltaTime * 10f;
			R.put(s, (float)(R.width / 2) + pos.x, (float)(R.height / 2) + pos.y);
			if (lifeTime > lifeSpan)
			{
				Kill();
			}
		}

		public void Kill()
		{
			H.particles.Remove(this);
		}
	}

	[Serializable]
	public class Dialog
	{
		[TextArea(2, 2)]
		public string text;

		public float duration;
	}

	public sMapNode quickResetNode;

	public sPathFinder navigation;

	public sRadioSystem radio;

	public GameObject sky;

	public SpriteRenderer backdrop;

	[HideInInspector]
	public sControlsDisplay controls;

	[Space]
	public Transform target;

	private sWeatherSystem weather;

	[HideInInspector]
	public sDayNightCycle dayNightCycle;

	private sItemManager itemManager;

	[Header("Stats")]
	public float money;

	public float fuel;

	public float temperature;

	public float energy;

	[Space]
	public double timePlayed;

	[Header("Fuel System")]
	public float fuelCapacity = 34f;

	[SerializeField]
	private AnimationCurve fuelConsumption;

	[SerializeField]
	private float fuelConsumptionScale = 14f;

	[SerializeField]
	private float KmScale = 10f;

	[Header("Energy System")]
	public float energyCapacity = 720f;

	public int energyBars = 4;

	[Header("Temperature")]
	public float temperatureLimit;

	public float temperatureRate;

	public float temperatureScale;

	private FrostEffect frostEffect;

	private AudioSource audioSource;

	[Header("Audio")]
	public AudioClip paySFX;

	public AudioClip earnSFX;

	public AudioClip notificationSFX;

	public AudioClip speedChime;

	[Header("Tutorial")]
	public bool skipTutorial = true;

	public Dialog[] tutorial;

	private MiniRenderer R;

	[HideInInspector]
	public sDialog dialog;

	private List<Particles> particles;

	[HideInInspector]
	public bool hasPaused = true;

	private bool showFPS;

	private float fps;

	private float lastFrameTime;

	private float[] lastFrameRates;

	private List<Marker> markers;

	private List<string> warnings;

	private bool carExists;

	public bool playSpeedChime = true;

	private float carCheckTimer;

	public Vector2 highestCarPos = Vector2.zero;

	public Vector2 lowestCarPos = new Vector2(0f, 400f);

	private float tutorialTimer = -1f;

	private int tutorialIndex = -1;

	public void Init(MiniRenderer R)
	{
		this.R = R;
		weather = sky.GetComponent<sWeatherSystem>();
		dayNightCycle = sky.GetComponent<sDayNightCycle>();
		itemManager = UnityEngine.Object.FindObjectOfType<sItemManager>();
		frostEffect = GetComponent<FrostEffect>();
		controls = UnityEngine.Object.FindObjectOfType<sControlsDisplay>();
		dialog = GetComponentInChildren<sDialog>();
		particles = new List<Particles>();
		InvokeRepeating("UpdateFPS", 0f, 0.25f);
		lastFrameRates = new float[60];
		markers = new List<Marker>();
		warnings = new List<string>();
		money = PlayerPrefs.GetFloat("deliveryMoney", 0f);
		fuel = PlayerPrefs.GetFloat("deliveryFuel", fuelCapacity);
		timePlayed = PlayerPrefs.GetInt("deliveryTimePlayed", 0);
		energy = PlayerPrefs.GetFloat("deliveryEnergy", energyCapacity);
		playSpeedChime = PlayerPrefs.GetInt("SpeedChime", 1) == 1;
		temperature = temperatureLimit;
		audioSource = GetComponent<AudioSource>();
		StartCoroutine(DoSpeedChime());
	}

	public void Update()
	{
		timePlayed += Time.deltaTime;
		if (!carExists)
		{
			CheckForCar();
			return;
		}
		DoFuelMath();
		DoTemperature();
		LowerEnergy(Time.deltaTime);
		if (Input.GetKey(KeyCode.RightShift) && Input.GetKeyDown(KeyCode.L))
		{
			energy = energyCapacity;
			fuel = fuelCapacity - 1f;
			dayNightCycle.time = 0.3f;
			navigation.previousClosestNode = quickResetNode;
			navigation.currentClosestNode = quickResetNode;
			navigation.ResetCar();
		}
	}

	private void OnDestroy()
	{
		PlayerPrefs.SetFloat("deliveryMoney", money);
		PlayerPrefs.SetFloat("deliveryFuel", fuel);
		PlayerPrefs.SetInt("deliveryTimePlayed", (int)timePlayed);
		PlayerPrefs.SetFloat("deliveryEnergy", (int)energy);
	}

	public void FrameUpdate()
	{
		if (carExists)
		{
			R.lset(0);
			RadioDisplay();
			R.lset(1);
			Vector2 offset = new Vector2(0f, 0f);
			FuelDisplay(offset);
			EnergyDisplay(offset);
			if (Input.GetKeyDown(KeyCode.I))
			{
				showFPS = !showFPS;
			}
			if (showFPS)
			{
				float num = push(lastFrameRates, 1f / (Time.unscaledTime - lastFrameTime));
				R.put("FPS: " + (int)(1f / Time.smoothDeltaTime) + "\n - low: " + (int)num + "\n - avg: " + (int)avg(lastFrameRates), 70f, 8f);
				lastFrameTime = Time.unscaledTime;
			}
			for (int num2 = particles.Count - 1; num2 >= 0; num2--)
			{
				particles[num2].Draw();
			}
			Vector2 vector = new Vector2(68f, R.height - 64);
			R.put(ToMoney(money), vector.x, vector.y - 2f);
			R.put(GetTime(), vector.x, vector.y + 10f);
			if (!skipTutorial)
			{
				DoTutorial();
			}
			if (PauseSystem.paused)
			{
				hasPaused = true;
			}
			if (!hasPaused)
			{
				controls.DrawControl(R, 3, "show desktop", R.width / 2, 8f);
			}
			R.spr(8f, 8f, 0f, 0f, 8f, 8f, flip: false, 68f, R.height);
			R.spr(8f, 8f, R.width - 68, 0f, 8f, 8f, flip: false, 68f, R.height);
			dialog.FrameUpdate();
			for (int i = 0; i < markers.Count; i++)
			{
				markers[i].Draw();
			}
			markers.Clear();
			DrawWarnings();
			R.Display();
		}
	}

	private void CheckForCar()
	{
		if (Time.time - carCheckTimer > 1f)
		{
			carCheckTimer = Time.time;
			sPathFinder sPathFinder2 = UnityEngine.Object.FindFirstObjectByType<sPathFinder>();
			if (sPathFinder2 != null)
			{
				navigation = sPathFinder2;
				carExists = true;
			}
		}
	}

	private void SpeedDisplay(float x, float y)
	{
		float f = navigation.car.rb.velocity.magnitude * 3.6f;
		R.put(Mathf.Floor(f), x, y);
	}

	private IEnumerator DoSpeedChime()
	{
		while (true)
		{
			if (navigation.car.rb.velocity.magnitude * 3.6f < 100f || !playSpeedChime)
			{
				yield return null;
				continue;
			}
			audioSource.PlayOneShot(speedChime, 0.25f);
			yield return new WaitForSeconds(1f);
		}
	}

	private void EnergyDisplay(Vector2 offset)
	{
		if (navigation.car.GuyActive)
		{
			if (LowEnergy())
			{
				AddWarning("low energy");
			}
			Vector2 vector = new Vector2(71f, R.height / 2 + 41) + offset;
			R.spr(192f, 40f, vector.x, vector.y, 8f, 8f);
			float num = energy / energyCapacity * (float)energyBars;
			for (int i = 0; (float)i < num && (!(num - (float)i < 0.5f) || !(Time.time % 1f > 0.5f)); i++)
			{
				R.spr(192f, 32f, vector.x, vector.y - (float)((i + 1) * 6), 8f, 8f);
			}
		}
	}

	public bool LowEnergy()
	{
		return energy / energyCapacity * (float)energyBars < 1f;
	}

	public void ResetEnergy()
	{
		energy = energyCapacity;
	}

	public void LowerEnergy(float delta)
	{
		energy = Mathf.Max(0f, energy - delta);
	}

	public void IncreaseEnergy(float delta)
	{
		energy = Mathf.Min(energyCapacity, energy + delta);
	}

	private void DoTemperature()
	{
		if (!navigation.car.GuyActive)
		{
			dayNightCycle.SetTemperatureBuff(3f);
		}
		float num = temperatureRate;
		if (LowEnergy())
		{
			num = temperatureRate * 2f;
		}
		if (dayNightCycle.temperatureBuff > 0f)
		{
			num = temperatureRate - dayNightCycle.temperatureBuff;
		}
		temperature -= Time.deltaTime * num;
		temperature = Mathf.Clamp(temperature, 0f, temperatureLimit);
		dayNightCycle.temperatureBuff = 0f;
		if (num > 0f && temperature < temperatureLimit / 2f)
		{
			AddWarning("seek shelter");
		}
		frostEffect.intensity = Mathf.Clamp01(1f - temperature / temperatureLimit);
	}

	private void DoFuelMath()
	{
		Vector3 velocity = navigation.car.rb.velocity;
		velocity.y = 0f;
		float num = Mathf.Max(3f, velocity.magnitude);
		float time = num / navigation.car.maxSpeed * Mathf.Ceil(Mathf.Abs(navigation.car.input.y));
		float num2 = Mathf.Max(6f, fuelConsumption.Evaluate(time) * fuelConsumptionScale);
		num2 = num2 / (KmScale * 1000f) * num;
		fuel = Mathf.Max(0f, fuel - num2 * Time.deltaTime);
		if (LowFuel())
		{
			navigation.car.drivePowerScale = Mathf.Max(0.5f, Mathf.Clamp01(fuel / fuelCapacity / 0.25f));
		}
		else
		{
			navigation.car.drivePowerScale = 1f;
		}
	}

	public bool LowFuelMode()
	{
		if (LowFuel())
		{
			return money > 0f;
		}
		return false;
	}

	public bool LowFuel()
	{
		return fuel / fuelCapacity < 0.25f;
	}

	private void FuelDisplay(Vector2 offset)
	{
		if (navigation.car.GuyActive)
		{
			return;
		}
		float num = (float)(R.height / 2 + 48) + offset.y;
		if (LowFuel())
		{
			R.spr(64f, 48f, 68f + offset.x, num, 16f, 16f);
			if (!navigation.car.GuyActive)
			{
				AddWarning("low fuel");
			}
		}
		R.spr(192f, 0f, 72f + offset.x, num - 32f, 8f, 32f);
		float y = Mathf.Lerp(num - 32f, num, 1f - fuel / fuelCapacity);
		R.spr(184f, 0f, 68f + offset.x, y, 7f, 10f);
	}

	private void RadioDisplay()
	{
		if (!radio || !radio.source.enabled || navigation.car.GuyActive)
		{
			return;
		}
		Vector2 vector = new Vector2(R.width - 64 - 68, R.height - 64);
		if (radio.IsScanning())
		{
			R.put("scan", vector.x, vector.y - 10f);
		}
		R.put("FM " + radio.Frequency(), vector.x, vector.y);
		string text = "";
		if (radio.source.isPlaying && (bool)radio.source.clip)
		{
			text = radio.source.clip.name;
		}
		if (!(text == ""))
		{
			float num = (float)text.Length * 0.2f;
			float num2 = Time.time % num / num;
			float num3 = 1.2f / num;
			num2 = ((!(num2 < num3)) ? ((num2 - num3) * 2f) : 0f);
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			R.put(text, vector.x - Mathf.Max(0f, num2 * (float)(text.Length * 8 - 72)) - 8f, vector.y + 16f);
			R.spr(8f, 8f, 0f, vector.y + 16f, 8f, 8f, flip: false, vector.x - 8f, 8f);
		}
	}

	private void TrackCar()
	{
		if (navigation.car.GuyActive)
		{
			CancelInvoke("ResetCarTracking");
			Invoke("ResetCarTracking", 2f);
			return;
		}
		Vector2 vector = WorldToHUDPoint(navigation.car.transform.position);
		if (vector.y > highestCarPos.y)
		{
			highestCarPos.y = vector.y;
		}
		if (vector.y < lowestCarPos.y)
		{
			lowestCarPos.y = vector.y;
		}
		R.spr(48f, 32f, (int)vector.x - 1, (int)vector.y - 1);
		R.spr(48f, 32f, (int)vector.x - 1, (int)lowestCarPos.y - 1);
		R.spr(48f, 32f, (int)vector.x - 1, (int)highestCarPos.y - 1);
	}

	private void ResetCarTracking()
	{
		lowestCarPos = new Vector2(0f, 400f);
		highestCarPos = Vector2.zero;
	}

	private Vector2 WorldToHUDPoint(Vector3 worldPoint)
	{
		if (Vector3.Dot(navigation.car.carCamera.transform.forward, worldPoint - navigation.car.carCamera.transform.position) < 0f)
		{
			return new Vector2(-100f, -100f);
		}
		Vector3 vector = navigation.car.carCamera.WorldToScreenPoint(worldPoint);
		vector.z = 0f;
		vector.y = 256f - vector.y;
		vector -= new Vector3(228f, 128f, 0f);
		return new Vector2(vector.x + (float)(R.width / 2), vector.y + (float)(R.height / 2));
	}

	public void DrawWorldPointMarker(Vector3 point)
	{
		new Marker(this, R, point, null);
	}

	public void DrawWorldPointLabel(Vector3 point, string label)
	{
		new Marker(this, R, point, label);
	}

	public void DrawWorldPointLabel(Vector3 point, string label, Vector2 offset)
	{
		new Marker(this, R, point, label, offset);
	}

	public void DrawWorldPointSprite(Vector3 point, float sx, float sy, float w, float h)
	{
		new Marker(this, R, point, sx, sy, w, h);
	}

	public void ReceivePayment(float payment)
	{
		money += payment;
		new TextParticles(this, payment);
	}

	public void SendPayment(float payment)
	{
		money -= payment;
		new TextParticles(this, 0f - payment);
		audioSource.PlayOneShot(paySFX, 1f);
	}

	private string ToMoney(float n)
	{
		float num = (int)n;
		string text = Mathf.Abs((int)(n * 100f) % 100).ToString() ?? "";
		if (text.Length < 2)
		{
			text += "0";
		}
		return "$" + num + "." + text;
	}

	private string GetTime()
	{
		float time = dayNightCycle.time;
		float num = time * 24f;
		float num2 = (num - (float)(int)num) * 60f;
		string text = ((int)(num % 12f)).ToString() ?? "";
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		if (text == "00")
		{
			text = "12";
		}
		string text2 = ((int)num2).ToString() ?? "";
		if (text2.Length < 2)
		{
			text2 = "0" + text2;
		}
		return text + ":" + text2 + "\n" + ((time < 0.5f) ? "AM" : "PM   ");
	}

	private void DrawWeather(float x, float y)
	{
		R.spr(208f, 0f, x + 8f, y + 16f, 40f, 64f);
		float num = Mathf.Min(weather.intensity, 0.999f);
		int num2 = 32 + (int)(num * 4f) * 32;
		R.spr(num2, 0f, 12f + x, 15f + y, 32f, 32f);
		string text = Mathf.Abs(Mathf.Round(dayNightCycle.Temperature())).ToString() ?? "";
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		R.put("-" + text, 18f + x, 48f + y);
		R.spr(48f, 32f, 42f + x, 48f + y);
		R.put(GetTime(), 8f + x, 60f + y);
	}

	private void UpdateFPS()
	{
		fps = (int)(1f / Time.deltaTime);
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

	public void DisplayText(string text, float delay)
	{
		new TextParticles(this, text, delay);
	}

	public void NewMail(string s)
	{
		audioSource.PlayOneShot(notificationSFX, 1f);
		new NotificationParticles(this, "new mail \"" + s + "\"", 5f);
	}

	public void DipToBlack(float duration)
	{
		StopCoroutine("DipToBlack");
		StartCoroutine(DipToBlack(0.1f, duration, 0.1f));
	}

	private IEnumerator DipToBlack(float fadeIn, float hold, float fadeOut)
	{
		float t = 0f;
		while (t < fadeIn)
		{
			t += Time.deltaTime;
			backdrop.color = Color.Lerp(Color.clear, Color.black, t / fadeIn);
			yield return null;
		}
		backdrop.color = Color.black;
		yield return new WaitForSeconds(hold);
		t = 0f;
		while (t < fadeOut)
		{
			t += Time.deltaTime;
			backdrop.color = Color.Lerp(Color.black, Color.clear, t / fadeOut);
			yield return null;
		}
		backdrop.color = Color.clear;
	}

	public void AddWarning(string message)
	{
		warnings.Add(message);
	}

	public void DrawWarnings()
	{
		float num = 70f;
		for (int i = 0; i < warnings.Count; i++)
		{
			float num2 = 8 + i * 16;
			R.spr(64f, 32f, num, num2 - 2f);
			R.put(warnings[i], num + 16f, num2);
		}
		warnings.Clear();
	}

	private bool DoTutorial()
	{
		if (tutorialIndex >= tutorial.Length)
		{
			return false;
		}
		if (Time.time - tutorialTimer > ((tutorialIndex < 0) ? 3f : tutorial[tutorialIndex].duration))
		{
			tutorialTimer = Time.time;
			tutorialIndex++;
			if (tutorialIndex >= tutorial.Length)
			{
				return false;
			}
			new TextParticles(this, tutorial[tutorialIndex].text, 5f);
		}
		return true;
	}
}
