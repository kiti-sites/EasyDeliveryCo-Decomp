using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class jobBoard : ScreenProgram
{
	public class MapIcon
	{
		public Vector2 pos;

		public Vector2 sp;

		public Vector2 ss;

		public string label;

		public bool flip;

		public float bobAmplitude;

		public float bobFrequency = 1f;

		public MapIcon(string name, Vector3 mapPos, Vector2 p, Vector2 s, bool flip, float a, float f)
		{
			this.flip = flip;
			label = name;
			pos = mapPos;
			sp = p;
			ss = s;
			bobAmplitude = a;
			bobFrequency = f;
		}
	}

	[Serializable]
	public class Job
	{
		public ShopInfo shop;

		public sMapNode from;

		public sMapNode to;

		public GameObject payloadPrefab;

		public float distance;

		public float price;

		public float mass;

		public ChallengeManager.Challenge challenge;

		public bool isChallenge;

		public List<sPathFinder.Link> path;

		public string name;

		private float duration;

		private float timeStart;

		public Job(ShopInfo shop, sMapNode t)
			: this(shop, t, null)
		{
			name = shop.name;
			isChallenge = false;
		}

		public Job(ShopInfo shop, sMapNode t, GameObject payload)
		{
			this.shop = shop;
			from = shop.node;
			to = t;
			path = sPathFinder.FindPath(from, to, new List<sMapNode>(), 0);
			distance = sPathFinder.PathLength(path) / 1000f;
			timeStart = Time.time;
			duration = UnityEngine.Random.Range(30, 120);
			if ((bool)payload)
			{
				payloadPrefab = payload;
			}
			else
			{
				payloadPrefab = shop.payloads[UnityEngine.Random.Range(0, shop.payloads.Length)];
			}
			mass = 0f;
			Rigidbody[] componentsInChildren = payloadPrefab.GetComponentsInChildren<Rigidbody>();
			foreach (Rigidbody rigidbody in componentsInChildren)
			{
				mass += rigidbody.mass;
			}
		}

		public Job(ChallengeManager.Challenge challenge)
			: this(challenge.shop, challenge.destination, challenge.payloadPrefab)
		{
			isChallenge = true;
			this.challenge = challenge;
			name = challenge.name + " " + (challenge.index + 1);
		}

		public bool Expired()
		{
			return Time.time - timeStart > duration;
		}

		public Job Clone()
		{
			return new Job(shop, to, payloadPrefab)
			{
				isChallenge = isChallenge,
				challenge = challenge,
				name = name,
				price = price
			};
		}
	}

	[Space]
	public Transform payloadParent;

	public sPathFinder navigation;

	public GameObject sky;

	public Transform carCam;

	public Transform gasStationLocation;

	[Space]
	public float priceBase = 3f;

	public float pricePerKM = 1f;

	public float priceDeviance = 2f;

	[Space]
	public int jobCount = 5;

	public bool sameTownDeliveries = true;

	public List<Job> jobs;

	private sWeatherSystem weather;

	private sDayNightCycle dayNightCycle;

	[Space]
	private Job selectedJob;

	public int progress;

	public int tip;

	public int maxTip = 3;

	public float tipPrice = 1f;

	[Space]
	public float tiredWeightLimitThreashold = 200f;

	[Space]
	public GameObject shopOwnerPrefab;

	[Header("VFX")]
	public GameObject poofPrefab;

	public sHUD hud;

	private ChallengeManager challengeManager;

	private float newJobTimer;

	private bool pickNewJobs = true;

	private float maxCapacity;

	private GameObject currentPayload;

	private GameObject currentShopOwner;

	private bool wasPaused;

	private bool mapOpen;

	private AudioSource audioSource;

	public AudioClip payout;

	public AudioClip jingle;

	public AudioClip confirm;

	public AudioClip cancel;

	public AudioClip select;

	private int pmouseIcon;

	private List<MapIcon> mapIcons;

	private bool resetting;

	private int tab;

	private List<Job> jobsBackup;

	private Job jobPreview;

	private float offset;

	private float mouseStart;

	public override void Setup()
	{
		mouseIcon = 144;
		weather = sky.GetComponent<sWeatherSystem>();
		dayNightCycle = sky.GetComponent<sDayNightCycle>();
		challengeManager = GetComponent<ChallengeManager>();
		audioSource = GetComponent<AudioSource>();
		selectedJob = null;
		mapIcons = new List<MapIcon>();
	}

	public override void Resume()
	{
		maxCapacity = navigation.car.rb.mass / 2f;
		if (tab == 1)
		{
			tab = 0;
			Tab2();
		}
	}

	private void Update()
	{
		MapInput();
		DrawMarkers();
		if (progress == 2 && !resetting && !navigation.car.GuyActive && payloadParent.childCount == 0)
		{
			resetting = true;
			Invoke("ResetPayload", 1f);
		}
	}

	public void MapInput()
	{
		if (!PauseSystem.paused && navigation.car.GuyActive)
		{
			return;
		}
		if (sInputManager.players[0].inventoryPressed)
		{
			if (!PauseSystem.paused)
			{
				screenSystem.SetMenu(0);
				screenSystem.OpenMenu();
				wasPaused = false;
			}
			mapOpen = true;
		}
		else if (sInputManager.players[0].inventoryReleased)
		{
			if (!wasPaused)
			{
				screenSystem.SetMenu(0);
				screenSystem.OpenMenu();
			}
			wasPaused = true;
			mapOpen = false;
		}
	}

	public void OpenMap(InputAction.CallbackContext context)
	{
		if (!PauseSystem.paused && navigation.car.GuyActive)
		{
			return;
		}
		if (context.started)
		{
			if (!PauseSystem.paused)
			{
				screenSystem.SetMenu(0);
				screenSystem.OpenMenu();
				wasPaused = false;
			}
			mapOpen = true;
		}
		else if (context.canceled)
		{
			if (!wasPaused)
			{
				screenSystem.SetMenu(0);
				screenSystem.OpenMenu();
			}
			wasPaused = true;
			mapOpen = false;
		}
	}

	private void DrawMarkers()
	{
		if ((bool)currentPayload && currentPayload.activeSelf && !currentPayload.transform.parent && Vector3.Distance(navigation.car.transform.position, currentPayload.transform.position) < 60f)
		{
			hud.DrawWorldPointMarker(currentPayload.transform.position + Vector3.up);
		}
		if (progress > 1 && (bool)navigation.dest)
		{
			if (Vector3.Distance(navigation.car.transform.position, navigation.dest.transform.position) < 20f)
			{
				hud.DrawWorldPointSprite(navigation.dest.transform.position, 48f, 48f, 14f, 14f);
			}
			else if (Vector3.Distance(navigation.car.transform.position, navigation.dest.transform.position) < 60f)
			{
				hud.DrawWorldPointSprite(navigation.dest.transform.position + Vector3.up, 48f, 48f, 14f, 14f);
			}
		}
	}

	public override void Draw()
	{
		if (mouseButtonDown)
		{
			audioSource.PlayOneShot(select);
		}
		if (backButtonDown && !mapOpen && PauseSystem.paused)
		{
			PauseSystem.pauseSystem.TogglePaused();
		}
		mouseIcon = 112;
		if (selectedJob == null && !mapOpen)
		{
			if (hud.LowFuelMode())
			{
				DrawMap(16f, 18f, 256f, gasStationLocation.position, gasStationLocation.position, "low fuel");
				DrawWeather(256f, 64f);
				put("Running out of fuel.\nHead to the nearest fueling station", 2, 28);
				return;
			}
			if (pickNewJobs && Time.unscaledTime - newJobTimer > 1f)
			{
				newJobTimer = Time.unscaledTime - UnityEngine.Random.Range(0f, 1f);
				PickJobs();
			}
			ModeTabs();
			DrawJobList();
			return;
		}
		if (selectedJob == null)
		{
			DrawMap(16f, 18f, 256f, Vector3.zero, Vector3.zero, "");
			DrawWeather(256f, 64f);
			put("Start a job", 2, 28);
			return;
		}
		string text = "delivery";
		if (selectedJob.isChallenge)
		{
			text = "challenge: " + selectedJob.name;
		}
		Vector3 position = selectedJob.from.transform.position;
		if ((bool)currentPayload)
		{
			position = currentPayload.transform.position;
		}
		DrawMap(16f, 18f, 256f, position, selectedJob.to.transform.position, text);
		DrawWeather(256f, 64f);
		if (progress == 1)
		{
			put("Pick up the package from " + selectedJob.shop.name, 2, 28);
		}
		else if (progress > 2)
		{
			put("Pick up the package", 2, 28);
			Button("reset", 8f, 25f, "ResetDelivery");
		}
		else if (progress > 1)
		{
			string text2 = "Deliver the package ";
			if (selectedJob.isChallenge)
			{
				text2 = text2 + "in " + GetMinutes(selectedJob.challenge.timeToBeat) + " or less";
			}
			put(text2, 2, 28);
			Button("reset", 12f, 25f, "ResetDelivery");
		}
		Button("abort", 3f, 25f, "CancelDelivery");
		Button("close", 26f, 25f, "Unpause");
	}

	public void ResetDelivery()
	{
		PauseSystem.pauseSystem.TogglePaused();
		Job job = selectedJob.Clone();
		CancelDelivery();
		jobPreview = job;
		ConfirmJob();
		navigation.previousClosestNode = selectedJob.from;
		navigation.ResetCar();
	}

	public void CancelDelivery()
	{
		jobs.Clear();
		if (selectedJob != null)
		{
			StopAllCoroutines();
			if ((bool)currentShopOwner)
			{
				SpawnPoofParticles(currentShopOwner.transform);
				UnityEngine.Object.Destroy(currentShopOwner);
				currentShopOwner = null;
			}
			if ((bool)currentPayload)
			{
				currentPayload.name = "Delivered";
				SpawnPoofParticles(currentPayload.transform);
				UnityEngine.Object.Destroy(currentPayload);
				currentPayload = null;
			}
			if (selectedJob.to.transform.childCount > 0)
			{
				UnityEngine.Object.Destroy(selectedJob.to.transform.GetChild(0).gameObject);
			}
			SpawnPoofParticles(selectedJob.to.transform);
			if (selectedJob.isChallenge)
			{
				SendMessage("CancelChallenge", selectedJob.challenge);
			}
			navigation.dest = null;
			progress = 0;
			selectedJob = null;
			for (int i = 0; i < payloadParent.childCount; i++)
			{
				UnityEngine.Object.Destroy(payloadParent.GetChild(i).gameObject);
				SpawnPoofParticles(payloadParent);
			}
			if (tab == 1)
			{
				tab = 0;
				Tab2();
			}
			if (PauseSystem.paused)
			{
				PauseSystem.pauseSystem.TogglePaused();
				PauseSystem.pauseSystem.Invoke("TogglePaused", 0.1f);
			}
			audioSource.PlayOneShot(cancel, 1f);
		}
	}

	public void Unpause()
	{
		PauseSystem.pauseSystem.TogglePaused();
	}

	public void ResetPayload()
	{
		for (int i = 0; i < payloadParent.childCount; i++)
		{
			UnityEngine.Object.Destroy(payloadParent.GetChild(i).gameObject);
		}
		Vector3 position = navigation.previousClosestNode.transform.position;
		GameObject gameObject = GameObject.FindWithTag("Package");
		if ((bool)gameObject)
		{
			position = FindPointOnRoad(gameObject.transform.position);
			position.y += 0.2f;
		}
		UnityEngine.Object.Destroy(currentPayload);
		currentPayload = SpawnTempPackages(position);
		Invoke("RemovePhysics", 0.2f);
	}

	public Vector3 FindPointOnRoad(Vector3 start)
	{
		Vector3 point = navigation.ClosestPointOnGraph(start).point;
		Vector3 vector = point;
		start.y = point.y;
		_ = point - start;
		float num = 10f;
		if (Physics.SphereCast(point + Vector3.up * num, num, Vector3.down, out var hitInfo, num, LayerMask.GetMask("Road")))
		{
			vector = hitInfo.point;
		}
		float num2 = sTerrainHeightSampler.Sample(vector);
		if (vector.y < num2)
		{
			vector.y = num2;
		}
		return vector;
	}

	public void StartPayload()
	{
		UnityEngine.Object.Instantiate(selectedJob.payloadPrefab, payloadParent);
		SpawnPoofParticles(payloadParent);
		Rigidbody[] componentsInChildren = payloadParent.GetComponentsInChildren<Rigidbody>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.tag = "Package";
		}
		resetting = false;
	}

	public void ClearJobs()
	{
		jobs.Clear();
		jobPreview = null;
	}

	public void CompleteJob()
	{
		jobs.Clear();
		audioSource.PlayOneShot(jingle, 1f);
		StartCoroutine(DoPayment(selectedJob.price, 1f));
		if (tip > 0)
		{
			StartCoroutine(DoPayment((float)tip * tipPrice, 2f));
		}
		UnityEngine.Object.FindObjectOfType<sNPCInformation>().StepLine(selectedJob.shop.shopKeeperIndex);
		int num = PlayerPrefs.GetInt("deliveryPackagesDelivered", 0);
		PlayerPrefs.SetInt("deliveryPackagesDelivered", num + 1);
		if (selectedJob.isChallenge)
		{
			SendMessage("CompleteChallenge", selectedJob.challenge);
		}
		ClearJobs();
		selectedJob = null;
		dayNightCycle.SetRandomWeather();
	}

	private IEnumerator DoPayment(float price, float delay)
	{
		yield return new WaitForSeconds(delay);
		hud.ReceivePayment(price);
		audioSource.PlayOneShot(payout, 1f);
	}

	private IEnumerator CheckJobProgress()
	{
		progress = 1;
		tip = maxTip;
		navigation.SetDestination(selectedJob.from);
		yield return ShopOwnerInteraction();
		GameObject payload = SpawnTempPackages();
		yield return new WaitForSeconds(0.2f);
		RemovePhysics(payload);
		currentPayload = payload;
		while (true)
		{
			if (progress == 2)
			{
				if (!navigation.car.GuyActive)
				{
					tip = Mathf.Max(0, tip - 1);
				}
				progress = 3;
			}
			yield return new WaitUntil(() => !currentPayload.activeSelf || (Vector3.Distance(currentPayload.transform.position, selectedJob.to.transform.position) < 2f && currentPayload.transform.parent == null));
			if (Vector3.Distance(currentPayload.transform.position, selectedJob.to.transform.position) < 2f)
			{
				break;
			}
			StartPayload();
			if (progress == 1)
			{
				UnityEngine.Object.Destroy(navigation.dest.transform.GetChild(0).gameObject);
				navigation.SetDestination(selectedJob.to);
				if (selectedJob.isChallenge)
				{
					SendMessage("StartChallenge", selectedJob.challenge);
				}
			}
			progress = 2;
			yield return new WaitUntil(() => currentPayload.activeSelf);
			for (int num = 0; num < payloadParent.childCount; num++)
			{
				UnityEngine.Object.Destroy(payloadParent.GetChild(num).gameObject);
			}
		}
		UnityEngine.Object.Destroy(selectedJob.to.transform.GetChild(0).gameObject);
		Vector3 position = currentPayload.transform.position + Vector3.up * 0.5f;
		UnityEngine.Object.Destroy(currentPayload);
		GameObject obj = SpawnTempPackages(position);
		obj.name = "Delivered";
		UnityEngine.Object.Destroy(obj.GetComponentInChildren<InteractionPoint>());
		UnityEngine.Object.Destroy(obj, 60f);
		currentPayload = null;
		currentShopOwner = null;
		navigation.dest = null;
		progress = 0;
		CompleteJob();
	}

	private IEnumerator ShopOwnerInteraction()
	{
		GameObject owner = UnityEngine.Object.Instantiate(shopOwnerPrefab, selectedJob.from.transform);
		owner.GetComponent<sNPCAppearence>().npcIndex = selectedJob.shop.shopKeeperIndex;
		sShopNPC npc = owner.GetComponent<sShopNPC>();
		npc.npcDataIndex = selectedJob.shop.shopKeeperIndex;
		currentShopOwner = owner;
		yield return new WaitUntil(() => !npc.camTarget.activeSelf);
		StartCoroutine(DestroyOnceOutOfSight(owner));
		yield return null;
	}

	private IEnumerator DestroyOnceOutOfSight(GameObject g)
	{
		yield return new WaitUntil(() => Vector3.Dot(g.transform.position - carCam.position, carCam.forward) < 0f);
		UnityEngine.Object.Destroy(g);
	}

	private IEnumerator WaitUntilCarInRange(sMapNode node)
	{
		float timer = 0f;
		while (true)
		{
			if (Vector3.Distance(navigation.car.transform.position, node.transform.position) < 4f)
			{
				if (navigation.car.rb.velocity.magnitude < 0.2f)
				{
					timer += Time.deltaTime;
				}
			}
			else
			{
				timer = 0f;
			}
			if (!(timer > 1f))
			{
				yield return null;
				continue;
			}
			break;
		}
	}

	public void SpawnPoofParticles(Transform t)
	{
		UnityEngine.Object.Instantiate(poofPrefab, t).transform.parent = null;
	}

	private GameObject SpawnTempPackages()
	{
		return SpawnTempPackages(selectedJob.from.transform.position);
	}

	private GameObject SpawnTempPackages(Vector3 position)
	{
		GameObject gameObject = new GameObject("Payload");
		gameObject.transform.position = position;
		gameObject.transform.localScale *= 1.5f;
		gameObject.transform.parent = null;
		UnityEngine.Object.Instantiate(selectedJob.payloadPrefab, gameObject.transform);
		SpawnPoofParticles(gameObject.transform);
		return gameObject;
	}

	private void RemovePhysics()
	{
		RemovePhysics(currentPayload);
	}

	private void RemovePhysics(GameObject ob)
	{
		SpringJoint[] componentsInChildren = ob.GetComponentsInChildren<SpringJoint>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UnityEngine.Object.Destroy(componentsInChildren[i]);
		}
		Rigidbody[] componentsInChildren2 = ob.GetComponentsInChildren<Rigidbody>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			UnityEngine.Object.Destroy(componentsInChildren2[i]);
		}
		Vector3 position = ob.transform.position;
		float num = sTerrainHeightSampler.Sample(position);
		if (position.y < num)
		{
			position.y = num;
		}
		ob.transform.position = position;
	}

	private void ModeTabs()
	{
		int layer = R.lget();
		R.lset(1);
		for (int i = 0; i < 38; i++)
		{
			R.spr(8f, 0f, 8 + i * 8, 24f, 8f, 8f);
		}
		TabButton("endless", 16f, 8f, "Tab1", tab == 0);
		R.lset(layer);
	}

	private float TabButton(string name, float x, float y, string callback, bool focused)
	{
		Vector2 vector = new Vector2(x, y);
		float num = (name.Length + 2) * 8;
		if (MouseOver((int)x / 8, (int)y / 8, (int)num / 8, 3))
		{
			mouseIcon = 128;
			if (mouseButton)
			{
				mouseIcon = 160;
			}
			y++;
		}
		if (focused)
		{
			R.lset(1);
		}
		else
		{
			R.lset(0);
		}
		R.spr(0f, 0f, x, y, 8f, 8f);
		R.spr(0f, 8f, x, y + 8f, 8f, 8f);
		R.spr(0f, 24f, x, vector.y + 16f, 8f, 8f);
		for (int i = 8; (float)i < num - 8f; i += 8)
		{
			R.spr(8f, 0f, x + (float)i, y, 8f, 8f);
		}
		R.spr(16f, 0f, x + num - 8f, y, 8f, 8f);
		R.spr(16f, 8f, x + num - 8f, y + 8f, 8f, 8f);
		R.spr(16f, 24f, x + num - 8f, vector.y + 16f, 8f, 8f);
		for (int j = 8; (float)j < num - 8f; j += 8)
		{
			R.spr(8f, 8f, x + (float)j, vector.y + 16f, 8f, 8f);
		}
		R.put(name, x + 8f, y + 8f);
		if (MouseOver((int)x / 8, (int)y / 8, (int)num / 8, 3) && mouseButtonDown)
		{
			Invoke(callback, 0f);
		}
		return x + num;
	}

	private void Tab1()
	{
		if (tab == 0)
		{
			return;
		}
		tab = 0;
		ClearJobs();
		foreach (Job item in jobsBackup)
		{
			jobs.Add(item);
		}
		pickNewJobs = true;
	}

	private void Tab2()
	{
		if (tab == 1)
		{
			return;
		}
		tab = 1;
		jobsBackup = new List<Job>();
		foreach (Job job2 in jobs)
		{
			jobsBackup.Add(job2);
		}
		ClearJobs();
		foreach (ChallengeManager.Challenge closestChallenge in challengeManager.GetClosestChallenges(3))
		{
			Job job = new Job(closestChallenge);
			job.price = job.distance * pricePerKM * (job.mass + 1f) + priceBase;
			jobs.Add(job);
		}
		pickNewJobs = false;
	}

	public void DrawJobList()
	{
		put("available jobs", 1.5f, 4.5f);
		Vector3 vector = new Vector3(1f, 6f);
		for (int num = jobs.Count - 1; num >= 0; num--)
		{
			Job job = jobs[num];
			int num2 = (int)(job.mass / maxCapacity * 350f);
			string text = job.from.town.name + "-" + job.to.town.name;
			if (job.from.town.name == job.to.town.name)
			{
				text = job.from.town.name;
			}
			float num3 = 3f;
			if (job.isChallenge)
			{
				num3 = 5f;
			}
			float num4 = vector.y + (float)num * (num3 + 1f);
			float num5 = vector.x;
			if (jobPreview == jobs[num])
			{
				num5++;
			}
			drawBox(num5, num4, 15f, num3, hasTop: false, text);
			put(Round(job.distance) + "km", num5 + 1f, num4 + 1f);
			put(num2 + "kg", num5 + 1f, num4 + 2f);
			if (!job.isChallenge)
			{
				put(ToMoney(job.price), num5 + 8.5f, num4 + 1.5f);
				if ((float)num2 > tiredWeightLimitThreashold && hud.LowEnergy())
				{
					Crossout(ToMoney(job.price), num5 + 8.5f, num4 + 1.5f);
				}
			}
			else
			{
				string text2 = "";
				for (int i = 0; i < job.challenge.difficulty; i++)
				{
					text2 += "*";
				}
				while (text2.Length < 5)
				{
					text2 += " ";
				}
				put(text2, num5 + 8.5f, num4 + 1.5f);
				if (job.challenge.set.complete)
				{
					put("complete", num5 + 3f, num4 + 3.5f);
				}
				else
				{
					put("deliver in", num5 + 4f, num4 + 3f);
					put(GetMinutes(job.challenge.timeToBeat) + " or less", num5 + 2f, num4 + 4f);
				}
			}
			if (MouseOver((int)num5, (int)num4, 16, (int)num3 + 1))
			{
				mouseIcon = 128;
				R.lset(1);
				if (jobPreview == null)
				{
					put(job.name, 18, 4);
				}
				if ((float)num2 > tiredWeightLimitThreashold && hud.LowEnergy())
				{
					put("not enough energy", mouse.x / 8f, mouse.y / 8f - 1f);
				}
				R.lset(0);
				if (mouseButton)
				{
					mouseIcon = 160;
				}
				if (mouseButtonDown)
				{
					if (jobPreview == jobs[num])
					{
						jobPreview = null;
					}
					else
					{
						jobPreview = jobs[num];
						offset = 0f;
					}
				}
			}
			if (job.Expired())
			{
				if (jobPreview == jobs[num])
				{
					jobPreview = null;
				}
				jobs.Remove(jobs[num]);
			}
		}
		if (jobPreview == null)
		{
			drawBox(17f, 4f, 21f, 25f);
			return;
		}
		DrawMap(144f, 40f, 160f, jobPreview.from.transform.position, jobPreview.to.transform.position, jobPreview.name);
		if (jobPreview.isChallenge)
		{
			drawBox(18f, 6f, 10f, 2f, hasTop: false, "best time");
			put("         ", 19, 7);
			string s = ((jobPreview.challenge.set.bestTime == 0f) ? "not set" : (" " + GetMinutes((int)jobPreview.challenge.set.bestTime)));
			put(s, 19, 7);
		}
		if (!(jobPreview.mass / maxCapacity * 350f > tiredWeightLimitThreashold) || !hud.LowEnergy())
		{
			Button("start job", 15f, 28f, "ConfirmJob");
		}
	}

	private void Crossout(string s, float x, float y)
	{
		for (int i = 0; i < s.Length; i++)
		{
			tile(24f, 8f, x + (float)i, y);
		}
	}

	private void ConfirmJob()
	{
		selectedJob = jobPreview;
		Debug.Log(selectedJob);
		StartCoroutine(CheckJobProgress());
		jobPreview = null;
		if (PauseSystem.paused)
		{
			PauseSystem.pauseSystem.TogglePaused();
			PauseSystem.pauseSystem.Invoke("TogglePaused", 0.1f);
			audioSource.PlayOneShot(confirm, 1f);
		}
	}

	private void Button(string title, float x, float y, string callback)
	{
		Vector2 vector = new Vector2(x, y);
		float num = title.Length + 1;
		if (MouseOver((int)vector.x + 1, (int)vector.y, (int)num - 1, 3))
		{
			mouseIcon = 128;
			num += 2f;
			vector.x--;
			if (mouseButton)
			{
				mouseIcon = 160;
				vector.x++;
				num = 8f;
			}
			if (mouseButtonUp)
			{
				Invoke(callback, 0f);
			}
		}
		title = " " + title + " ";
		put(title, vector.x + num / 2f - ((float)title.Length - 1f) / 2f, vector.y + 1f);
		drawBox(vector.x, vector.y, num, 2f);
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

	public void DrawMap(float x, float y, float w, Vector3 fromPosition, Vector3 toPosition, string name)
	{
		drawBox(x / 8f - 1f, y / 8f - 1f, w / 8f + 1f, 25f, hasTop: false, name);
		Vector2 vector = WorldToMapPoint(fromPosition);
		int num = (int)Mathf.Clamp(vector.x + offset - w / 2f, 0f, 256f - w);
		offset = (float)num + w / 2f - vector.x;
		if (MouseOver((int)(x / 8f - 1f), (int)(y / 8f - 1f), (int)(w / 8f + 1f), 26, playSound: false))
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
		bool flip = Vector3.Dot(navigation.car.transform.forward, Vector3.right) < 0f;
		NewMapIcon("you", navigation.car.transform.position, 0, 32, 16, 12, 1f, 6f, flip);
		if (fromPosition != Vector3.zero || toPosition != Vector3.zero)
		{
			if (progress == 0 || progress > 1)
			{
				if (name == "low fuel")
				{
					NewMapIcon("fuel", toPosition, 64, 48, 14, 14, 5f, 2f);
				}
				else
				{
					NewMapIcon("delivery", toPosition, 16, 48, 14, 14, 5f, 2f);
				}
			}
			if (progress != 2 && name != "low fuel")
			{
				NewMapIcon("pick up", fromPosition, 0, 48, 14, 14, -5f, 2f);
			}
		}
		for (int i = 0; i < mapIcons.Count; i++)
		{
			MapIcon mapIcon = mapIcons[i];
			Vector2 vector2 = mapIcon.pos + new Vector2(x - (float)num, y);
			float x2 = vector2.x;
			vector2.x = Mathf.Clamp(vector2.x, x + 8f, x + w - 8f);
			if (x2 < vector2.x)
			{
				R.spr(32f, 48f, x - 7f, (int)vector2.y - 12, 7f, 10f, flip: true);
			}
			if (x2 > vector2.x)
			{
				R.spr(32f, 48f, x + w, (int)vector2.y - 12, 7f, 10f);
			}
			float num2 = Mathf.Abs(Mathf.Sin(Time.unscaledTime * mapIcon.bobFrequency) * mapIcon.bobAmplitude);
			R.spr((int)mapIcon.sp.x, (int)mapIcon.sp.y, (int)(vector2.x - mapIcon.ss.x / 2f), (float)(int)(vector2.y - mapIcon.ss.y / 2f) - num2, (int)mapIcon.ss.x, (int)mapIcon.ss.y, mapIcon.flip);
		}
		R.lset(1);
		for (int j = 0; j < mapIcons.Count; j++)
		{
			MapIcon mapIcon2 = mapIcons[j];
			Vector2 vector3 = mapIcon2.pos + new Vector2(x - (float)num, y);
			vector3.x = Mathf.Clamp(vector3.x, x + 8f, x + w - 8f);
			if (MouseOver(vector3.x / 8f, vector3.y / 8f))
			{
				put(mapIcon2.label, mouse.x / 8f - 1.5f, mouse.y / 8f + 1f);
			}
		}
		R.lset(0);
		mapIcons.Clear();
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

	private Vector2 WorldToMapPoint(Vector3 point)
	{
		return new Vector2(500f - point.x, point.z + 500f) / 1000f * 256f;
	}

	private bool MouseOver(int x, int y, int w, int h)
	{
		return MouseOver(x, y, w, h, playSound: false);
	}

	private bool MouseOver(int x, int y, int w, int h, bool playSound)
	{
		bool flag = mouse.x > (float)(x * 8) && mouse.x < (float)((x + w) * 8);
		bool flag2 = mouse.y > (float)(y * 8) && mouse.y < (float)((y + h) * 8);
		if (playSound & flag & flag2)
		{
			SelectSound(x, y, w, h);
		}
		return flag & flag2;
	}

	private void SelectSound(int x, int y, int w, int h)
	{
		bool num = pmouse.x > (float)(x * 8) && pmouse.x < (float)((x + w) * 8);
		bool flag = pmouse.y > (float)(y * 8) && pmouse.y < (float)((y + h) * 8);
		if (!num || !flag)
		{
			audioSource.PlayOneShot(select, 1f);
		}
	}

	private float Round(float n)
	{
		return Mathf.Round(n * 100f) / 100f;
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

	public void PickJobs()
	{
		int num = UnityEngine.Random.Range(Mathf.Max(0, jobCount - 1), jobCount + 1);
		if (jobs.Count < num)
		{
			Job job = GenerateJob();
			if (job != null)
			{
				jobs.Add(job);
			}
		}
	}

	public Job GenerateJob()
	{
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < navigation.towns.Length; i++)
		{
			if (navigation.towns[i].gameObject.activeSelf)
			{
				list.Add(navigation.towns[i]);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		float[] array = new float[list.Count];
		float num = 0f;
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = navigation.DistanceOnGraph(list[j].position, navigation.car.transform.position);
			array[j] *= array[j];
			num += Mathf.Max(array[j], 1f);
		}
		float num2 = 0f;
		for (int k = 0; k < array.Length; k++)
		{
			float num3 = array[k] / num;
			num2 = (array[k] = num2 + (1f - num3) / (float)(array.Length - 1));
		}
		float num4 = UnityEngine.Random.Range(0f, num2);
		int num5 = -1;
		for (int l = 0; l < array.Length; l++)
		{
			if (num4 <= array[l])
			{
				num5 = l;
				break;
			}
		}
		if (num5 < 0)
		{
			Debug.Log("Picking random town :/");
			num5 = UnityEngine.Random.Range(0, array.Length);
		}
		Transform transform = list[num5];
		ShopInfo shopInfo;
		do
		{
			shopInfo = navigation.shopNodes[UnityEngine.Random.Range(0, navigation.shopNodes.Count)];
		}
		while (shopInfo.node.town != transform);
		sMapNode sMapNode2;
		do
		{
			sMapNode2 = navigation.destinationNodes[UnityEngine.Random.Range(0, navigation.destinationNodes.Count)];
		}
		while (sMapNode2 == shopInfo.node || (!sameTownDeliveries && sMapNode2.town == shopInfo.node.town) || !list.Contains(sMapNode2.town));
		Job job = new Job(shopInfo, sMapNode2);
		job.price = job.distance * pricePerKM * (job.mass + 1f) + priceBase;
		return job;
	}

	public void NewMapIcon(string label, Vector3 point, int sx, int sy, int sw, int sh, float a, float f)
	{
		NewMapIcon(label, point, sx, sy, sw, sh, a, f, flip: false);
	}

	public void NewMapIcon(string label, Vector3 point, int sx, int sy, int sw, int sh, float a, float f, bool flip)
	{
		mapIcons.Add(new MapIcon(label, WorldToMapPoint(point), new Vector2(sx, sy), new Vector2(sw, sh), flip, a, f));
	}
}
