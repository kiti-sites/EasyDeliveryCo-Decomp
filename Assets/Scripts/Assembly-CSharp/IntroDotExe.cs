using System.Collections;
using UnityEngine;

public class IntroDotExe : ScreenProgram
{
	public GameObject menuCamera;

	private bool introDone;

	private int phase;

	[TextArea(2, 6)]
	public string newGameText;

	[TextArea(2, 6)]
	public string introNonsenseText;

	[Space]
	public AudioClip startupSound;

	public AudioClip select;

	private string status = "initializing...";

	private bool drawTitle;

	private AudioSource source;

	[Space]
	public int introSceneIndex = 4;

	public int deliverySceneIndex = 1;

	public int racingSceneIndex = 2;

	private int titleLogoOffset;

	public override void Setup()
	{
		screenSystem.Resume(1);
		StartCoroutine(StayPaused(delay: true));
		StartCoroutine(IntroSequence());
		menuCamera.SetActive(value: false);
		source = GetComponent<AudioSource>();
		if (Random.Range(0, 10) < 1)
		{
			titleLogoOffset = 176;
		}
	}

	public override void Resume()
	{
	}

	public override void Draw()
	{
		mouseIcon = 112;
		if (!introDone)
		{
			return;
		}
		if (phase == 0)
		{
			DrawTitle();
		}
		else if (phase == 1)
		{
			StartGameScreen();
			if (backButtonDown)
			{
				phase--;
			}
		}
	}

	private void ToNextScreen()
	{
		phase = (phase + 1) % 2;
	}

	private void LoadDelivery()
	{
		LoadScene(deliverySceneIndex);
	}

	private void LoadIntro()
	{
		NewGame();
		LoadScene(introSceneIndex);
	}

	private void LoadRacing()
	{
		LoadScene(racingSceneIndex);
	}

	private void QuitGame()
	{
		PauseSystem.pauseSystem.CloseGame();
	}

	private void LoadScene(int scene)
	{
		StopAllCoroutines();
		PauseSystem.pauseSystem.TogglePaused();
		SceneTransition.LoadScene(scene);
	}

	private void NewGame()
	{
		PlayerPrefs.DeleteKey("deliveryMoney");
		PlayerPrefs.DeleteKey("deliveryFuel");
		PlayerPrefs.DeleteKey("deliveryTimePlayed");
		PlayerPrefs.DeleteKey("deliveryPackagesDelivered");
		PlayerPrefs.DeleteKey("deliveryEnergy");
		PlayerPrefs.SetInt("deliveryStartGame", 1);
		phase = 0;
	}

	private void OpenSettings()
	{
		screenSystem.Resume(0);
		PauseSystem.pauseSystem.TogglePaused();
	}

	private void StartGameScreen()
	{
		if (!PlayerPrefs.HasKey("deliveryMoney"))
		{
			string[] array = newGameText.Split("\n");
			float x = 32f;
			float num = R.height / 2 - array.Length * 5;
			for (int i = 0; i < array.Length; i++)
			{
				R.put(array[i], x, num + (float)(i * 10));
			}
			Button("start", x, num + (float)(array.Length * 10) + 16f, "LoadIntro");
			Button("back", x, num + (float)((array.Length + 1) * 10) + 16f, "ToNextScreen");
			return;
		}
		string text = "";
		Vector2 vector = new Vector2(R.width / 2 - 72, R.height / 2 - 64);
		drawBox(vector.x / 8f, vector.y / 8f, 16f, 8f, hasTop: false, "Resume?");
		R.put(ToMoney(PlayerPrefs.GetFloat("deliveryMoney")), vector.x + 10f, vector.y + 11f);
		R.put(Mathf.Floor(PlayerPrefs.GetFloat("deliveryFuel")) + "L fuel", vector.x + 10f, vector.y + 22f);
		R.put("day " + (PlayerPrefs.GetInt("deliveryTimePlayed") / 1440 + 1), vector.x + 10f, vector.y + 33f);
		R.put(PlayerPrefs.GetInt("deliveryPackagesDelivered") + " deliveries", vector.x + 10f, vector.y + 44f);
		if (Button("ok", vector.x + 96f, vector.y + 64f - 4f, 24f, 16f, "LoadDelivery"))
		{
			text = "resume game";
		}
		if (Button("delete", vector.x + 16f, vector.y + 64f - 4f, 56f, 16f, "NewGame"))
		{
			text = "all progress will be lost!";
		}
		Button("back", vector.x, vector.y + 64f + 32f, "ToNextScreen");
		R.put(text, R.width / 2 - text.Length * 4, R.height - 32);
	}

	private string ToMoney(float n)
	{
		float num = (int)n;
		string text = ((int)(n * 100f) % 100).ToString() ?? "";
		if (text.Length < 2)
		{
			text += "0";
		}
		return "$" + num + "." + text;
	}

	private void DrawTitle()
	{
		if (status != "startup complete")
		{
			string[] array = status.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				R.put(array[i], 32f, 128 + i * 10);
			}
			BlinkingCursor(32f, 128 + array.Length * 10);
			if (mouseButtonUp)
			{
				StopAllCoroutines();
				StartCoroutine(StayPaused(delay: false));
				menuCamera.SetActive(value: true);
				StartCoroutine(LogoSequence());
			}
		}
		else if (drawTitle)
		{
			R.spr(0f, 32 + titleLogoOffset, 32f, 48f, 224f, 64f);
			R.spr(0f, 96 + titleLogoOffset, 32f, 48f, 224f, 64f);
			float x = 32f;
			float num = 160f;
			Button("play", x, num, "ToNextScreen");
			Button("options", x, num + 30f, "OpenSettings");
			Button("quit", x, num + 42f, "QuitGame");
			BlinkingCursor(x, num + 60f);
		}
	}

	private bool Button(string title, float x, float y, float w, float h, string callBack)
	{
		bool result = false;
		if (MouseOver(x, y, w, h))
		{
			y -= 4f;
			mouseIcon = 128;
			result = true;
			if (mouseButton)
			{
				mouseIcon = 160;
				y += 4f;
			}
			if (mouseButtonUp)
			{
				Invoke(callBack, 0f);
			}
		}
		drawBox((x - 4f) / 8f, (y - 4f) / 8f, w / 8f, h / 8f);
		R.put(title, x + w / 2f - (float)(title.Length * 4), y + h / 2f - 4f);
		return result;
	}

	private void Button(string label, float x, float y, string callback)
	{
		if (MouseOver(x, y - 1f, Mathf.Max(label.Length * 8, 160), 10f))
		{
			mouseIcon = 128;
			x += 4f;
			label = ">" + label;
			if (mouseButton)
			{
				x -= 4f;
				mouseIcon = 160;
			}
			if (mouseButtonUp)
			{
				Invoke(callback, 0f);
			}
		}
		R.put(label, x, y);
	}

	private bool MouseOver(float x, float y, float w, float h)
	{
		bool num = mouse.x > x && mouse.x < x + w;
		bool flag = mouse.y > y && mouse.y < y + h;
		return num & flag;
	}

	private IEnumerator IntroSequence()
	{
		for (float t = 0f; t < 3f; t += Time.unscaledDeltaTime)
		{
			if (mouseButtonUp)
			{
				break;
			}
			BlinkingCursor(16f, 16f);
			yield return null;
		}
		yield return null;
		source.Play();
		string[] lines = introNonsenseText.Split('\n');
		for (float t = 0f; t < 5f; t += Time.unscaledDeltaTime)
		{
			if (mouseButtonUp)
			{
				break;
			}
			int num = (int)Mathf.Lerp(0f, lines.Length, t / 5f);
			int num2 = Mathf.Max(0, num - 30);
			for (int i = 0; i < num - num2; i++)
			{
				R.put(lines[i + num2], 0f, 16 + i * 8);
			}
			yield return null;
		}
		yield return null;
		introDone = true;
		yield return null;
		yield return new WaitForSecondsRealtime(1f);
		yield return AddStatus("\ncoreProcessingUnit: ", 1f);
		yield return AddStatus("active", 1f);
		yield return AddStatus("\nopticalSensors: ", 0.5f);
		menuCamera.SetActive(value: true);
		yield return new WaitForSecondsRealtime(0.5f);
		yield return AddStatus("active", 1f);
		yield return AddStatus("\nstatus: ", 1f);
		yield return AddStatus("ready", 1f);
		StartCoroutine(LogoSequence());
	}

	private IEnumerator LogoSequence()
	{
		status = "startup complete";
		source.Stop();
		GetComponent<AudioLowPassFilter>().enabled = false;
		source.PlayOneShot(startupSound, 1f);
		float d = 2f;
		for (float t = 0f; t < d; t += Time.unscaledDeltaTime)
		{
			R.spriteSheet = spriteSheet;
			float num = Mathf.Lerp(0f, 128f, t / d);
			R.spr(0f, 32 + titleLogoOffset, 32f, 48f, 224f, Mathf.Min(64f, num));
			R.spr(0f, 96 + titleLogoOffset, 32f, 48f, 224f, Mathf.Max(0f, num - 64f));
			yield return null;
		}
		drawTitle = true;
	}

	private IEnumerator AddStatus(string s, float delay)
	{
		status += s;
		yield return new WaitForSecondsRealtime(delay);
	}

	private void BlinkingCursor(float x, float y)
	{
		if (Time.unscaledTime % 0.4f < 0.2f)
		{
			R.put("_", x, y);
		}
	}

	private IEnumerator StayPaused(bool delay)
	{
		if (delay)
		{
			yield return new WaitForSecondsRealtime(1f);
		}
		float index = screenSystem.programIndex;
		while (true)
		{
			yield return new WaitUntil(() => !PauseSystem.paused);
			if (index == 0f && screenSystem.programIndex == 0)
			{
				screenSystem.Resume(1);
			}
			yield return new WaitForSecondsRealtime(0.11f);
			if (!PauseSystem.paused)
			{
				PauseSystem.pauseSystem.TogglePaused();
			}
			index = screenSystem.programIndex;
		}
	}
}
