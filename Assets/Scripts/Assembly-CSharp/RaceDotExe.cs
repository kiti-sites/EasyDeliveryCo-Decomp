using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaceDotExe : ScreenProgram
{
	public class Player
	{
		public int index;

		public InputDevice device;

		public bool isCOM;

		public float lastFinishTime;

		public float[] bestFinishTimes;

		public float lastRank;

		public float score;

		public bool isHuman => device != null;

		public Player(RaceDotExe E, int index)
		{
			this.index = index;
			device = null;
			bestFinishTimes = new float[E.races.Count];
			for (int i = 0; i < bestFinishTimes.Length; i++)
			{
				bestFinishTimes[i] = float.PositiveInfinity;
			}
		}
	}

	private PlayerManager playerManager;

	public RaceManager raceManager;

	[Space]
	[SerializeField]
	private GameObject ambientCam;

	[Header("Races")]
	[SerializeField]
	private List<Race> races;

	private int phase;

	private bool raceStarted;

	private Player[] players;

	private sDayNightCycle dayNightCycle;

	private Race selectedRace;

	private float timeAtEndOfRace;

	private int nLaps;

	private int timeOfDay;

	private int weatherIntensity;

	private bool hasCatchUp;

	private float offset;

	private float mouseStart;

	public void Start()
	{
		screenSystem.Resume(1);
		PauseSystem.pauseSystem.TogglePaused();
		playerManager = GetComponent<PlayerManager>();
		StartCoroutine(StayPaused());
		dayNightCycle = Object.FindAnyObjectByType<sDayNightCycle>();
	}

	public override void Setup()
	{
		players = new Player[4];
		for (int i = 0; i < players.Length; i++)
		{
			players[i] = new Player(this, i);
		}
	}

	public override void Resume()
	{
	}

	private void Update()
	{
		if (raceManager.raceFinished)
		{
			EndRace();
		}
		ambientCam.SetActive(!raceStarted);
	}

	public override void Draw()
	{
		mouseIcon = 112;
		if (raceStarted)
		{
			RaceInProgress();
			return;
		}
		if (phase == 0)
		{
			PlayerSettings();
		}
		else if (phase == 1)
		{
			RaceSelect();
		}
		else if (phase == 2)
		{
			RaceSettings();
		}
		else if (phase == 3)
		{
			RaceResults();
		}
		if (backButtonDown)
		{
			if (phase == 1)
			{
				GoToPlayerSetup();
			}
			else if (phase == 2)
			{
				GoToRaceSelection();
			}
			else if (phase == 3)
			{
				GoToRaceSetup();
			}
		}
	}

	public void StartRace()
	{
		StopAllCoroutines();
		PauseSystem.pauseSystem.TogglePaused();
		raceStarted = true;
		int num = 0;
		Player[] array = players;
		foreach (Player player in array)
		{
			if (player.isCOM && !player.isHuman)
			{
				num++;
			}
		}
		GameObject[] playerObjects = playerManager.StartPlayers(num);
		raceManager.StartRace(selectedRace, playerObjects);
		raceManager.hasCatchUp = hasCatchUp;
	}

	public void EndRace()
	{
		screenSystem.Resume(1);
		StartCoroutine(StayPaused());
		int num = races.IndexOf(selectedRace);
		Player[] array = players;
		foreach (Player player in array)
		{
			if (player.isCOM || player.isHuman)
			{
				RaceManager.Player player2 = raceManager.players[player.index];
				player.lastFinishTime = player2.finishTime;
				player.lastRank = player2.placment;
				if (player.lastFinishTime < player.bestFinishTimes[num])
				{
					player.bestFinishTimes[num] = player.lastFinishTime;
				}
				if (selectedRace.bestTime > 0f)
				{
					selectedRace.bestTime = Mathf.Min(selectedRace.bestTime, player.bestFinishTimes[num]);
				}
				else
				{
					selectedRace.bestTime = player.bestFinishTimes[num];
				}
				float[] array2 = new float[4] { 20f, 15f, 10f, 5f };
				player.score += array2[(int)player.lastRank];
			}
		}
		phase = 3;
		raceStarted = false;
		raceManager.ResetRace();
		timeAtEndOfRace = Time.unscaledTime;
	}

	private void GoToRaceSelection()
	{
		phase = 1;
	}

	private void GoToPlayerSetup()
	{
		phase = 0;
	}

	private void GotoMainMenu()
	{
		PauseSystem.pauseSystem.GotoMainMenu();
	}

	private void GoToRaceSetup()
	{
		phase = 2;
	}

	private void RaceInProgress()
	{
		DrawMap(16f, 20f, 256f, selectedRace, selectedRace.name);
		DrawWeather(256f, 64f);
		Button("quit", 28f, R.height - 32, 48f, 16f, "CancelRace");
		Button("reset", R.width / 2 - 24, R.height - 32, 48f, 16f, "ResetRace");
	}

	private void CancelRace()
	{
		StartCoroutine(StayPaused());
		phase = 2;
		raceStarted = false;
		raceManager.ResetRace();
	}

	private void ResetRace()
	{
		raceManager.ResetRace();
		StartRace();
	}

	private void RaceResults()
	{
		R.put("Race Results", R.width / 2 - 48, 32f);
		R.put(selectedRace.name, R.width / 2 - selectedRace.name.Length * 4, 42f);
		if (nLaps > 0)
		{
			R.put(nLaps + 1 + " laps", R.width / 2 - 24, 52f);
		}
		if (nLaps == 0)
		{
			R.put("best time: " + raceManager.GetTime(selectedRace.bestTime), R.width / 2 - 76, 66f);
		}
		int num = races.IndexOf(selectedRace);
		List<Player> list = new List<Player>();
		Player[] array = players;
		foreach (Player player in array)
		{
			if (player.isCOM || player.isHuman)
			{
				AddSorted(list, player);
			}
		}
		float num2 = R.width / 2 - 32;
		float num3 = R.height / 2 - list.Count * 8;
		for (int j = 0; j < list.Count; j++)
		{
			if (Time.unscaledTime - timeAtEndOfRace < (float)j / 2f + 0.5f)
			{
				continue;
			}
			Player player2 = list[j];
			string text = (player2.isHuman ? ("p" + (player2.index + 1)) : "com") + " -";
			R.put(text, num2 - (float)(text.Length * 8), num3 + (float)(j * 16));
			R.put(" " + raceManager.GetTime(player2.lastFinishTime), num2, num3 + (float)(j * 16));
			if (player2.isHuman && Time.unscaledTime % 1f < 0.5f)
			{
				if (player2.lastFinishTime == selectedRace.bestTime)
				{
					R.put("new record!", num2 + 72f, num3 + (float)(j * 16));
				}
				else if (player2.lastFinishTime == player2.bestFinishTimes[num] && list.Count > 1)
				{
					R.put("new pb!", num2 + 72f, num3 + (float)(j * 16));
				}
			}
		}
		Button("retry", R.width / 2 - 24, R.height - 32, 48f, 16f, "StartRace");
		Button("back", 28f, R.height - 32, 48f, 16f, "GoToRaceSelection");
	}

	private void AddSorted(List<Player> participants, Player p)
	{
		int num = -1;
		for (int i = 0; i < participants.Count; i++)
		{
			if (p.lastRank < participants[i].lastRank)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			participants.Insert(num, p);
		}
		else
		{
			participants.Add(p);
		}
	}

	private void RaceSelect()
	{
		playerManager.menuInput.SwitchCurrentControlScheme(players[0].device);
		Button("back", 28f, R.height - 32, 48f, 16f, "GoToPlayerSetup");
		Vector3 vector = new Vector3(1f, 4f);
		put("Select a race", 2f, 1.5f);
		for (int i = 0; i < races.Count; i++)
		{
			Race race = races[i];
			float num = 3f;
			float num2 = vector.y + (float)i * (num + 1f);
			float num3 = vector.x;
			if (selectedRace == race)
			{
				num3++;
			}
			drawBox(num3, num2, 10f, num, hasTop: false, "Race " + (i + 1));
			put(Round(race.distance) + "km", num3 + 1f, num2 + 1f);
			put((int)(race.mass / 1.5f * 350f) + "kg", num3 + 1f, num2 + 2f);
			if (!MouseOver((int)num3, (int)num2, 10, (int)num + 1))
			{
				continue;
			}
			mouseIcon = 128;
			R.lset(1);
			if (selectedRace == null)
			{
				put(race.name, 13, 3);
			}
			R.lset(0);
			if (mouseButton)
			{
				mouseIcon = 160;
			}
			if (mouseButtonDown)
			{
				if (selectedRace == races[i])
				{
					selectedRace = null;
					continue;
				}
				selectedRace = races[i];
				offset = 0f;
			}
		}
		if (selectedRace == null)
		{
			drawBox(12f, 3f, 26f, 25f);
			return;
		}
		DrawMap(104f, 32f, 200f, selectedRace, selectedRace.name);
		drawBox(13f, 6f, 10f, 2f, hasTop: false, "best time");
		put("         ", 14, 7);
		string s = ((selectedRace.bestTime == 0f) ? "not set" : (" " + raceManager.GetTime(selectedRace.bestTime)));
		put(s, 14, 7);
		Button("next", R.width / 2 - 20, R.height - 32, 40f, 16f, "GoToRaceSetup");
	}

	private void RaceSettings()
	{
		R.put("Race Settings", R.width / 2 - 52, 32f);
		Vector2 vector = new Vector2(R.width / 2, 64f);
		float[] array = new float[3] { 0.26f, 0.6f, 0f };
		dayNightCycle.time = array[timeOfDay];
		string[] array2 = new string[3] { "morning", "day", "night" };
		if (Setting("time of day", array2[timeOfDay], vector.x, vector.y))
		{
			timeOfDay = (timeOfDay + 1) % array2.Length;
		}
		float[] array3 = new float[3] { 0.1f, 0.33f, 1f };
		if (weatherIntensity < array3.Length)
		{
			dayNightCycle.randomWeather = false;
			sWeatherSystem.instance.intensity = array3[weatherIntensity];
		}
		else
		{
			dayNightCycle.randomWeather = true;
		}
		string[] array4 = new string[4] { "clear", "moderate", "instense", "variable" };
		if (Setting("weather", array4[weatherIntensity], vector.x, vector.y + 16f))
		{
			weatherIntensity = (weatherIntensity + 1) % array4.Length;
		}
		if (Setting("race balancing", hasCatchUp ? "on" : "off", vector.x, vector.y + 40f))
		{
			hasCatchUp = !hasCatchUp;
		}
		if (selectedRace.checkpoints[0] == selectedRace.checkpoints[selectedRace.checkpoints.Length - 1])
		{
			if (Setting("laps", (nLaps + 1).ToString() ?? "", vector.x, vector.y + 56f))
			{
				nLaps = (nLaps + 1) % 5;
			}
		}
		else
		{
			nLaps = 0;
		}
		raceManager.totalLaps = nLaps + 1;
		Button("back", 28f, R.height - 32, 48f, 16f, "GoToRaceSelection");
		Button("start", R.width / 2 - 24, R.height - 32, 48f, 16f, "StartRace");
	}

	private bool Setting(string label, string value, float x, float y)
	{
		float num = x;
		value = "[ " + value + " ]";
		if (MouseOver(x + 8f, y, Mathf.Max(value.Length, 8) * 8, 8f))
		{
			mouseIcon = 128;
			num += 4f;
			if (mouseButton)
			{
				mouseIcon = 160;
				num -= 4f;
			}
			if (mouseButtonDown)
			{
				return true;
			}
		}
		R.put(label, x - (float)(label.Length * 8), y);
		R.put(value, num + 8f, y);
		return false;
	}

	public void DrawMap(float x, float y, float w, Race race, string name)
	{
		drawBox(x / 8f - 1f, y / 8f - 1f, w / 8f + 1f, 25f, hasTop: false, name);
		Vector2 pos = WorldToMapPoint(race.transform.position);
		int num = (int)Mathf.Clamp(pos.x + offset - w / 2f, 0f, 256f - w);
		offset = (float)num + w / 2f - pos.x;
		if (MouseOver((int)(x / 8f - 1f), (int)(y / 8f - 1f), (int)(w / 8f + 1f), 26))
		{
			mouseIcon = 144;
			if (mouseButtonDown)
			{
				mouseStart = mouse.x + offset;
			}
			else if (mouseButton)
			{
				mouseIcon = 160;
				offset = mouseStart - mouse.x;
			}
		}
		R.spr(num, 64f, x, y, w, 188f);
		for (int i = 1; i < race.checkpoints.Length - 1; i++)
		{
			MapIcon(new Vector2(112f, 48f), WorldToMapPoint(race.checkpoints[i].transform.position), num, x, y + 8f, w, -1f);
		}
		float t = Time.unscaledTime % (race.distance * 2f + 1f) / (race.distance * 2f);
		MapIcon(new Vector2(32f, 32f), WorldToMapPoint(race.PointOnPath(t)), num, x, y + 8f, w, -0.5f);
		MapIcon(new Vector2(0f, 48f), pos, num, x, y, w, 2f);
		MapIcon(new Vector2(16f, 48f), WorldToMapPoint(race.checkpoints[race.checkpoints.Length - 1].transform.position), num, x, y, w, -2f);
	}

	private void MapIcon(Vector2 icon, Vector2 pos, float sx, float x, float y, float w, float o)
	{
		Vector2 vector = pos + new Vector2(x - sx, y);
		float x2 = vector.x;
		vector.x = Mathf.Clamp(vector.x, x + 8f, x + w - 8f);
		if (x2 < vector.x)
		{
			R.spr(32f, 48f, x - 7f, (int)vector.y - 12, 7f, 10f, flip: true);
		}
		if (x2 > vector.x)
		{
			R.spr(32f, 48f, x + w, (int)vector.y - 12, 7f, 10f);
		}
		R.spr(icon.x, icon.y, (int)(vector.x - 7f), (float)((int)vector.y - 14) + Mathf.Sin(Time.unscaledTime * 4f) * o, 14f, 14f);
	}

	private void PlayerSettings()
	{
		for (int i = 0; i < players.Length; i++)
		{
			players[i].device = null;
		}
		for (int j = 0; j < playerManager.devices.Count; j++)
		{
			players[j].device = playerManager.devices[j];
			if (j < players.Length - 1 && players[j].isCOM)
			{
				players[j + 1].isCOM = true;
			}
			players[j].isCOM = false;
		}
		if (players[0].isHuman)
		{
			playerManager.menuInput.SwitchCurrentControlScheme(players[0].device);
		}
		ShuffleCOM();
		int num = players.Length;
		for (int k = 0; k < num; k++)
		{
			float num2 = 32f;
			float x = (float)(R.width / 2) - num2 * (float)num / 2f + (float)k * num2 + num2 / 2f;
			float y = R.height / 2;
			PlayerSlot(x, y, players[k]);
		}
		string text = "Press button to join";
		R.put(text, R.width / 2 - text.Length * 4, R.height / 2 - 48);
		if (players[0].isHuman)
		{
			Button("next", R.width / 2 - 20, R.height - 32, 40f, 16f, "GoToRaceSelection");
		}
		Button("quit", 28f, R.height - 32, 48f, 16f, "GotoMainMenu");
	}

	public void PlayerSlot(float x, float y, Player player)
	{
		Vector2 vector = new Vector2(96f, 48f);
		string text = " ";
		if (MouseOver(x - 10f, y - 10f, 20f, 20f))
		{
			y -= 4f;
			mouseIcon = 128;
			string str = "remove";
			if (!player.isHuman && !player.isCOM)
			{
				str = "add com";
			}
			R.lset(1);
			R.put(str, R.width / 2 - 32 * players.Length / 2, R.height / 2 + 48);
			if (mouseButton)
			{
				mouseIcon = 160;
			}
			if (mouseButtonUp)
			{
				if (player.isHuman)
				{
					playerManager.devices.Remove(player.device);
					player.isCOM = false;
				}
				else
				{
					player.isCOM = !player.isCOM;
				}
			}
		}
		R.lset(0);
		if (player.isHuman)
		{
			vector = new Vector2(0f, 32f);
			text = "p" + (player.index + 1);
		}
		else if (player.isCOM)
		{
			vector = new Vector2(80f, 48f);
			text = "COM";
		}
		R.spr(vector.x, vector.y, x - 8f, y - 8f, 16f, 16f);
		R.put(text, x - (float)(text.Length * 4), y + 10f);
	}

	private void ShuffleCOM()
	{
		for (int i = 0; i < players.Length - 1; i++)
		{
			if (!players[i].isCOM && !players[i].isHuman)
			{
				players[i].isCOM = players[i + 1].isCOM;
				players[i + 1].isCOM = false;
			}
		}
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
		drawBox(x / 8f, y / 8f + 1f, 6f, 9f);
		R.spr(208f, 0f, x + 8f, y + 16f, 40f, 64f);
		float num = Mathf.Min(sWeatherSystem.instance.intensity, 0.999f);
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

	private bool MouseOver(float x, float y, float w, float h)
	{
		bool num = mouse.x > x && mouse.x < x + w;
		bool flag = mouse.y > y && mouse.y < y + h;
		return num & flag;
	}

	private bool MouseOver(int x, int y, int w, int h)
	{
		bool num = mouse.x > (float)(x * 8) && mouse.x < (float)((x + w) * 8);
		bool flag = mouse.y > (float)(y * 8) && mouse.y < (float)((y + h) * 8);
		return num & flag;
	}

	private float Round(float n)
	{
		return Mathf.Round(n * 100f) / 100f;
	}

	private Vector2 WorldToMapPoint(Vector3 point)
	{
		return new Vector2(500f - point.x, point.z + 500f) / 1000f * 256f;
	}

	private void Button(string title, float x, float y, float w, float h, string callBack)
	{
		if (MouseOver(x, y, w, h))
		{
			y -= 4f;
			mouseIcon = 128;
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
	}

	private IEnumerator StayPaused()
	{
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
