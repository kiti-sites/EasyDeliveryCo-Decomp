using System.Collections;
using UnityEngine;

public class TrainIntro : MonoBehaviour
{
	private ScreenSystem screenSystem;

	private sDayNightCycle dayNightCycle;

	public int nextSceneIndex;

	private MiniRenderer R;

	private float money;

	private TrainPass trainPass;

	private void Start()
	{
		screenSystem = Object.FindObjectOfType<ScreenSystem>();
		dayNightCycle = Object.FindObjectOfType<sDayNightCycle>();
		trainPass = Object.FindObjectOfType<TrainPass>();
		StartCoroutine(LoadNextScene());
	}

	public void Init(MiniRenderer R)
	{
		this.R = R;
	}

	public void FrameUpdate()
	{
		new Vector2(0f, 0f);
		Vector2 vector = new Vector2(68f, R.height - 64);
		R.put(ToMoney(money), vector.x, vector.y - 2f);
		R.put(GetTime(), vector.x, vector.y + 10f);
		R.Display();
	}

	private void Update()
	{
	}

	private IEnumerator LoadNextScene()
	{
		while (trainPass.transform.position.x < trainPass.endX - 2f)
		{
			yield return null;
		}
		SceneTransition.LoadScene(nextSceneIndex);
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

	private void EnergyDisplay(Vector2 offset)
	{
		Vector2 vector = new Vector2(71f, R.height / 2 + 41) + offset;
		R.spr(192f, 40f, vector.x, vector.y, 8f, 8f);
		float num = 5f;
		for (int i = 0; (float)i < num && (!(num - (float)i < 0.5f) || !(Time.time % 1f > 0.5f)); i++)
		{
			R.spr(192f, 32f, vector.x, vector.y - (float)((i + 1) * 6), 8f, 8f);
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
