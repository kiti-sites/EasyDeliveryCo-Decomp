using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaceManager : MonoBehaviour
{
	public class Particle
	{
		public Vector2 pos;

		public Vector2 targetPos;

		public float speed;

		public float duration;

		public Rect sprite;

		public string text = "";

		private RaceManager M;

		private MiniRenderer R;

		private float t;

		public Particle(RaceManager M, Rect sprite, Vector2 pos, Vector2 targetPos, float speed, float duration)
		{
			this.M = M;
			R = this.M.R;
			this.pos = pos;
			this.targetPos = targetPos;
			this.speed = speed;
			this.sprite = sprite;
			this.duration = duration;
			t = duration;
			M.particles.Insert(0, this);
		}

		public Particle(RaceManager M, string text, Vector2 pos, Vector2 targetPos, float speed, float duration)
		{
			this.M = M;
			R = this.M.R;
			this.pos = pos;
			this.targetPos = targetPos;
			this.speed = speed;
			this.text = text;
			this.duration = duration;
			t = duration;
			M.particles.Insert(0, this);
		}

		public void Display()
		{
			pos = Vector2.Lerp(pos, targetPos, Time.deltaTime * speed);
			if (Vector2.Distance(pos, targetPos) < 1f)
			{
				t = 0f;
			}
			if (text != "")
			{
				R.put(text, pos.x, pos.y);
			}
			else
			{
				R.spr(sprite.x, sprite.y, pos.x, pos.y, sprite.width, sprite.height);
			}
			t -= Time.deltaTime;
			if (t <= 0f)
			{
				Kill();
			}
		}

		public void Kill()
		{
			M.particles.Remove(this);
		}
	}

	[Serializable]
	public class Player
	{
		public sCarController car;

		public sPathFinder navigation;

		public sCameraController camController;

		public Camera cam;

		public PlayerInput input;

		public sAutopilot autopilot;

		public int index;

		public int checkpoint;

		public int placment;

		public float distanceLeft;

		public bool finished;

		public float finishTime;

		public float boost;

		public int lapsCompleted;

		public Player(int index, GameObject o, Race race, Color color)
		{
			this.index = index;
			navigation = o.GetComponentInChildren<sPathFinder>();
			car = navigation.car;
			camController = o.GetComponentInChildren<sCameraController>();
			cam = o.GetComponentInChildren<Camera>();
			ParticleSystem componentInChildren = camController.gameObject.GetComponentInChildren<ParticleSystem>();
			int num = 20 + index;
			componentInChildren.gameObject.layer = num;
			cam.cullingMask |= 1 << num;
			autopilot = o.GetComponentInChildren<sAutopilot>();
			input = o.GetComponentInChildren<PlayerInput>();
			checkpoint = 0;
			navigation.SetDestination(race.checkpoints[checkpoint + 1]);
			navigation.currentClosestNode = race.checkpoints[checkpoint];
			navigation.previousClosestNode = navigation.currentClosestNode;
			navigation.PathTowardsDestination();
			car.transform.position = race.startLocations[index].position;
			car.transform.LookAt(car.transform.position + race.transform.forward);
			car.FlipCar();
			car.GetComponentInChildren<RotationRounding>().GetComponentInChildren<Renderer>().material.SetColor("_BaseColor", color);
		}
	}

	public float boostForce = 100f;

	public Color[] playerColors;

	public float[] catchUp;

	public bool hasCatchUp = true;

	public int totalLaps;

	public GameObject poofPrefab;

	public List<Player> players;

	public Race race;

	public GameObject checkpointPrafab;

	public List<GameObject> checkpointVisuals;

	private MiniRenderer R;

	private bool raceStarted;

	public bool raceFinished;

	public float maxSpeed;

	private List<Particle> particles;

	private float raceTimer;

	public void Init(MiniRenderer R)
	{
		this.R = R;
		particles = new List<Particle>();
	}

	private void LateUpdate()
	{
		if (raceFinished || players.Count == 0)
		{
			return;
		}
		UpdateCheckPoints();
		AssignPositions();
		if (raceStarted)
		{
			return;
		}
		foreach (Player player in players)
		{
			player.car.rb.velocity = new Vector3(0f, player.car.rb.velocity.y, 0f);
			player.autopilot.resetTimer = 0f;
			if (player.autopilot.autoPilotEnabled)
			{
				player.car.SetInput(default(Vector2));
			}
			player.boost = Mathf.Lerp(player.boost, player.car.input.y, Time.deltaTime * 2f);
		}
	}

	public void ResetRace()
	{
		StopAllCoroutines();
		foreach (GameObject checkpointVisual in checkpointVisuals)
		{
			UnityEngine.Object.Destroy(checkpointVisual);
		}
		foreach (Player player in players)
		{
			UnityEngine.Object.Destroy(player.navigation.transform.parent.gameObject);
		}
		raceStarted = false;
		raceFinished = false;
		players = new List<Player>();
	}

	public void StartRace(Race race, GameObject[] playerObjects)
	{
		players = new List<Player>();
		for (int i = 0; i < playerObjects.Length; i++)
		{
			Player player = new Player(i, playerObjects[i], race, playerColors[i]);
			players.Add(player);
			StartCoroutine(MonitorPackages(player));
		}
		maxSpeed = players[0].car.maxSpeed;
		sRadioSystem sRadioSystem2 = UnityEngine.Object.FindAnyObjectByType<sRadioSystem>();
		if (sRadioSystem2 != null)
		{
			sRadioSystem2.car = players[0].car;
		}
		this.race = race;
		checkpointVisuals = new List<GameObject>();
		GameObject gameObject = UnityEngine.Object.Instantiate(checkpointPrafab, race.checkpoints[race.checkpoints.Length - 1].transform.position, Quaternion.identity);
		gameObject.transform.LookAt(race.checkpoints[race.checkpoints.Length - 1].connections[1].transform.position);
		checkpointVisuals.Add(gameObject);
		StartCoroutine(StartingCutScene(players[0]));
	}

	public void FrameUpdate()
	{
		for (int num = particles.Count - 1; num >= 0; num--)
		{
			particles[num].Display();
		}
		if (raceStarted)
		{
			foreach (Player player in players)
			{
				DrawPlayerHUD(player);
			}
		}
		R.Display();
	}

	public void DrawPlayerHUD(Player p)
	{
		Rect rect = p.cam.rect;
		Rect rect2 = new Rect(rect.x * (float)R.width, rect.y * (float)R.height, rect.width * (float)R.width, rect.height * (float)R.height);
		rect2.y = (float)R.height - rect2.height - rect2.y;
		string[] array = new string[4] { "1st", "2nd", "3rd", "4th" };
		if (p.finished)
		{
			R.put(array[p.placment], rect2.x + rect2.width / 2f - 12f, rect2.y + rect2.height / 2f - 9f);
			string time = GetTime(p.finishTime);
			if (Time.time % 1f < 0.75f)
			{
				R.put(time, rect2.x + rect2.width / 2f - (float)(time.Length * 4), rect2.y + rect2.height / 2f + 1f);
			}
			return;
		}
		R.put(array[p.placment], rect2.x + 4f, rect2.y + rect2.height - 10f);
		if (totalLaps > 1)
		{
			string text = p.lapsCompleted + 1 + "/" + totalLaps;
			R.put(text, rect2.x + rect2.width - (float)(text.Length * 8) - 4f, rect2.y + rect2.height - 10f);
		}
		DrawDirections(p, rect2);
		if (players.Count == 1)
		{
			R.put(GetTime(Time.time - raceTimer), rect2.x + rect2.width / 2f - 32f, rect2.y + rect2.height - 10f);
		}
	}

	public void DrawDirections(Player p, Rect rect)
	{
		sPathFinder.Link link = p.navigation.currentPath[0];
		sMapNode sMapNode2 = link.from;
		if (Vector3.Distance(p.car.transform.position, link.to.transform.position) < link.distance)
		{
			sMapNode2 = link.to;
		}
		Vector3 normalized = (sMapNode2.transform.position - p.car.transform.position).normalized;
		if (Vector3.Dot(p.car.rb.velocity.normalized, normalized) < -0.5f)
		{
			R.spr(176f, 48f, rect.x + rect.width / 2f - 8f, rect.y + rect.height / 2f - 32f, 16f, 16f);
			return;
		}
		List<sPathFinder.Link> list = new List<sPathFinder.Link>();
		list.AddRange(p.navigation.currentPath);
		for (int i = p.checkpoint; i < race.checkpoints.Length - 1; i++)
		{
			list.AddRange(race.paths[i]);
		}
		sMapNode sMapNode3 = null;
		float num = 0f;
		float num2 = 0f;
		for (int j = 0; j < list.Count; j++)
		{
			Debug.DrawLine(list[j].from.transform.position, list[j].to.transform.position, Color.green);
			if (list[j].from.connections.Count > 2)
			{
				Vector3 vector = ((j == 0) ? p.navigation.previousClosestNode.transform.position : list[j - 1].from.transform.position) - list[j].from.transform.position;
				Vector3 to = list[j].to.transform.position - list[j].from.transform.position;
				sMapNode3 = list[j].from;
				num = Vector3.SignedAngle(vector, to, Vector3.up);
				for (int k = j; k < list.Count; k++)
				{
					num2 += list[k].distance;
					Debug.DrawLine(list[k].from.transform.position, list[k].to.transform.position, Color.red);
				}
				break;
			}
		}
		if (!sMapNode3)
		{
			return;
		}
		num2 = p.distanceLeft - num2;
		if (!(num2 > 50f) && (!(num2 < 20f) || !(Time.time % 0.2f < 0.1f)) && !(num2 < 0f))
		{
			bool flip = num > 0f;
			float num3 = 0f;
			if (Mathf.Abs(num) < 135f)
			{
				num3 = 1f;
			}
			R.spr(176f, 16f + num3 * 16f, rect.x + rect.width / 2f - 8f, rect.y + rect.height / 2f - 32f, 16f, 16f, flip);
		}
	}

	public string GetMinutes(float secconds)
	{
		string text = (int)secconds / 60 + ":";
		string text2 = (secconds % 60f).ToString() ?? "";
		if (text2.Length < 2)
		{
			text2 = "0" + text2;
		}
		return text + text2;
	}

	public string GetMillis(float secconds)
	{
		string text = (Mathf.Floor(secconds * 100f) % 100f).ToString() ?? "";
		if (text.Length < 2)
		{
			text = "0" + text;
		}
		return text;
	}

	public string GetTime(float secconds)
	{
		return GetMinutes(Mathf.Floor(secconds)) + ":" + GetMillis(secconds);
	}

	private IEnumerator StartingCutScene(Player p)
	{
		raceStarted = false;
		Rect oldCamRect = p.cam.rect;
		p.cam.rect = new Rect(0f, 0f, 1f, 1f);
		p.cam.depth++;
		p.camController.enabled = false;
		foreach (Player player in players)
		{
			player.autopilot.enabled = false;
		}
		Vector3 fwd = p.car.transform.forward;
		float angle = 0f;
		while (angle < 360f)
		{
			angle += Time.deltaTime * 360f / 6f;
			fwd.y = 0f;
			Vector3 vector = Quaternion.AngleAxis(angle, Vector3.up) * fwd.normalized;
			p.camController.transform.LookAt(p.camController.transform.position + vector);
			yield return null;
		}
		p.camController.enabled = true;
		float t = 0f;
		float duration = 1f;
		while (t < duration)
		{
			t += Time.deltaTime;
			Vector2 position = Vector2.Lerp(new Vector2(0f, 0f), new Vector2(oldCamRect.x, oldCamRect.y), t / duration);
			Vector2 size = Vector2.Lerp(new Vector2(1f, 1f), new Vector2(oldCamRect.width, oldCamRect.height), t / duration);
			p.cam.rect = new Rect(position, size);
			yield return null;
		}
		float[] boosts = new float[players.Count];
		for (int i = 0; i < 3; i++)
		{
			Rect sprite = new Rect(128 + 16 * i, 48f, 16f, 16f);
			new Particle(this, sprite, new Vector2(R.width / 2 - 8, R.height / 2 - 8), new Vector2(R.width / 2 - 8, R.height / 2 - 32), 1f, 1.5f);
			foreach (Player player2 in players)
			{
				if (UnityEngine.Random.Range(0f, 1f) > 0.5f)
				{
					player2.autopilot.enabled = true;
				}
			}
			if (i == 2)
			{
				foreach (Player player3 in players)
				{
					if (player3.boost > 0f)
					{
						boosts[player3.index] = 1f - player3.boost;
						Debug.Log(player3.boost);
					}
				}
			}
			yield return new WaitForSeconds(1f);
		}
		raceStarted = true;
		raceTimer = Time.time;
		foreach (Player player4 in players)
		{
			player4.autopilot.enabled = true;
		}
		for (int j = 0; j < boosts.Length; j++)
		{
			players[j].car.rb.AddForce(boostForce * boosts[j] * players[j].car.transform.forward, ForceMode.Impulse);
		}
	}

	private void UpdateCheckPoints()
	{
		int num = 0;
		float num2 = 0f;
		foreach (Player player in players)
		{
			if (player.finished)
			{
				num++;
				if (player.finishTime > num2)
				{
					num2 = player.finishTime;
				}
				continue;
			}
			if (players.Count > 1 && hasCatchUp)
			{
				player.car.maxSpeed = Mathf.Lerp(player.car.maxSpeed, maxSpeed + catchUp[player.placment], Time.deltaTime * 2f);
			}
			player.distanceLeft = GetDistanceLeft(player);
			float num3 = Vector3.Distance(player.car.transform.position, race.checkpoints[player.checkpoint].transform.position);
			if (num3 > 8f && player.navigation.currentClosestNode != race.checkpoints[player.checkpoint])
			{
				continue;
			}
			if (player.checkpoint == race.checkpoints.Length - 1)
			{
				if (num3 > 6f)
				{
					continue;
				}
				player.lapsCompleted++;
				if (player.lapsCompleted >= totalLaps)
				{
					player.input.enabled = false;
					player.autopilot.enabled = false;
					player.camController.enabled = false;
					player.car.SetInput(default(Vector2));
					player.finished = true;
					player.distanceLeft = 0f + (float)player.placment * 0.1f;
					player.finishTime = Time.time - raceTimer;
					continue;
				}
				string text = "Lap " + (player.lapsCompleted + 1);
				if (player.lapsCompleted == totalLaps - 1)
				{
					text = "Final Lap";
				}
				TextOnPlayerScreen(text, player);
				player.checkpoint = 0;
			}
			player.checkpoint++;
			player.navigation.SetDestination(race.checkpoints[player.checkpoint]);
			player.navigation.PathTowardsDestination();
		}
		if (num == players.Count && Time.time - raceTimer - num2 > 2f)
		{
			raceFinished = true;
			PauseSystem.pauseSystem.TogglePaused();
		}
	}

	private IEnumerator MonitorPackages(Player p)
	{
		bool spawnedOnce = false;
		while (!p.finished)
		{
			yield return new WaitUntil(() => p.car.payloadPivot.childCount == 0);
			if (spawnedOnce)
			{
				yield return new WaitForSeconds(0.5f);
				p.navigation.ResetCar();
			}
			spawnedOnce = true;
			yield return new WaitForSeconds(1f);
			SpawnPackage(p);
		}
	}

	public void SpawnPackage(Player p)
	{
		UnityEngine.Object.Instantiate(race.payload, p.car.payloadPivot);
		SpawnPoofParticles(p.car.payloadPivot);
	}

	private void SpawnPoofParticles(Transform t)
	{
		UnityEngine.Object.Instantiate(poofPrefab, t).transform.parent = null;
	}

	private void AssignPositions()
	{
		List<Player> list = new List<Player>(players);
		int num = 0;
		while (list.Count > 0)
		{
			Player player = FindFirst(list);
			player.placment = num;
			num++;
			list.Remove(player);
		}
	}

	private Player FindFirst(List<Player> players)
	{
		float num = sPathFinder.PathLength(race.racePath);
		Player player = null;
		foreach (Player player2 in players)
		{
			if (player == null)
			{
				player = player2;
				continue;
			}
			float num2 = player2.distanceLeft + (float)(totalLaps - (player2.lapsCompleted - 1)) * num;
			float num3 = player.distanceLeft + (float)(totalLaps - (player.lapsCompleted - 1)) * num;
			if (num2 < num3)
			{
				player = player2;
			}
		}
		return player;
	}

	private float GetDistanceLeft(Player player)
	{
		float num = 0f;
		for (int i = player.checkpoint; i < race.checkpoints.Length; i++)
		{
			num += race.checkpointDistances[i];
		}
		return num + player.navigation.DistanceToDestination();
	}

	private void TextOnPlayerScreen(string text, Player p)
	{
		Rect rect = p.cam.rect;
		Rect rect2 = new Rect(rect.x * (float)R.width, rect.y * (float)R.height, rect.width * (float)R.width, rect.height * (float)R.height);
		rect2.y = (float)R.height - rect2.height - rect2.y;
		float x = rect2.x + rect2.width / 2f - (float)(text.Length * 4);
		float num = rect2.y + rect2.height / 2f - 8f;
		new Particle(this, text, new Vector2(x, num), new Vector2(x, num - 32f), 1f, 2f);
	}
}
