using System.Collections.Generic;
using UnityEngine;

public class OnboardManager : MonoBehaviour
{
	private sHUD hud;

	private sCharacterInteraction guy;

	private jobBoard jobs;

	private MailManager mailManager;

	private sItemManager inventory;

	private bool startGame = true;

	public sInputManager defaultInput;

	[Space]
	public GameObject[] townResetVolumes;

	[Space]
	public GameObject[] resetables;

	[Space]
	public GameObject energyMail;

	public GameObject fuelMail;

	public GameObject coldMail;

	public GameObject cameraMail;

	[Space]
	public List<int> startingInventory;

	[Space]
	public DeathManager death;

	[Space]
	public int phase;

	private float cameraStartTimer = -1f;

	private void Awake()
	{
		hud = Object.FindObjectOfType<sHUD>();
		guy = Object.FindObjectOfType<sCharacterInteraction>();
		jobs = Object.FindObjectOfType<jobBoard>();
		mailManager = Object.FindObjectOfType<MailManager>();
		inventory = Object.FindObjectOfType<sItemManager>();
		if (PlayerPrefs.GetInt("deliveryStartGame", 0) == 1)
		{
			PlayerPrefs.SetInt("deliveryStartGame", 0);
			startGame = true;
		}
		else
		{
			startGame = false;
		}
		phase = -1;
		if (startGame)
		{
			defaultInput.lockInput = true;
			mailManager.ResetMail();
			hud.gameObject.BroadcastMessage("ResetSaveData");
			BroadcastMessage("ResetSaveData");
			for (int i = 0; i < resetables.Length; i++)
			{
				resetables[i].BroadcastMessage("ResetSaveData");
			}
			guy.cam.firstPerson = true;
			guy.cam.firstPersonMode = guy.cam.firstPerson;
		}
		death.intro = true;
		hud.hasPaused = true;
	}

	private void Start()
	{
		if (startGame)
		{
			inventory.inventory.Clear();
			for (int i = 0; i < startingInventory.Count; i++)
			{
				inventory.inventory.Add(startingInventory[i]);
			}
			inventory.SaveInventory();
		}
	}

	private void Update()
	{
		if (startGame && PauseSystem.paused)
		{
			defaultInput.lockInput = false;
			if (!cameraMail.activeSelf)
			{
				cameraStartTimer = 0f;
			}
		}
		if (startGame && !PauseSystem.paused && cameraStartTimer > -1f)
		{
			cameraStartTimer += Time.deltaTime;
			if (cameraStartTimer > 2f)
			{
				cameraStartTimer = -1f;
				cameraMail.SetActive(value: true);
			}
			else if (cameraStartTimer > 0.5f)
			{
				guy.cam.firstPerson = false;
				guy.cam.firstPersonMode = guy.cam.firstPerson;
			}
		}
		if (phase < 2)
		{
			ManageDeliveries();
		}
		if (hud.LowFuel())
		{
			fuelMail.SetActive(value: true);
		}
		if (hud.LowEnergy() && hud.navigation.car.GuyActive)
		{
			energyMail.SetActive(value: true);
		}
		if (hud.temperature < hud.temperatureLimit / 2f)
		{
			coldMail.SetActive(value: true);
		}
	}

	private void ManageDeliveries()
	{
		int num = phase;
		if (phase < 0)
		{
			phase = 0;
		}
		if (phase < 1 && hud.money > inventory.itemInfo[5].price)
		{
			phase = 1;
		}
		if (!hud.navigation.car.GuyActive && phase == 1 && hud.money < inventory.itemInfo[5].price)
		{
			phase = 0;
		}
		if (phase < 1 && (inventory.inventory.Contains(5) || (inventory.holdingItem && inventory.heldItemIndex == 5)))
		{
			phase = 1;
		}
		if (!townResetVolumes[0].activeInHierarchy)
		{
			phase = 2;
		}
		if (num == phase)
		{
			return;
		}
		if (phase == 0)
		{
			jobs.sameTownDeliveries = true;
			jobs.jobCount = 1;
			hud.navigation.towns[0].gameObject.SetActive(value: true);
			hud.navigation.towns[1].gameObject.SetActive(value: false);
			hud.navigation.towns[2].gameObject.SetActive(value: false);
			if (num == 1)
			{
				jobs.CancelDelivery();
			}
		}
		else if (phase == 1)
		{
			jobs.sameTownDeliveries = false;
			jobs.jobCount = 1;
			hud.navigation.towns[0].gameObject.SetActive(value: true);
			hud.navigation.towns[1].gameObject.SetActive(value: false);
			hud.navigation.towns[2].gameObject.SetActive(value: true);
		}
		else
		{
			jobs.sameTownDeliveries = true;
			jobs.jobCount = 5;
			hud.navigation.towns[0].gameObject.SetActive(value: true);
			hud.navigation.towns[1].gameObject.SetActive(value: true);
			hud.navigation.towns[2].gameObject.SetActive(value: true);
			death.intro = false;
		}
		jobs.ClearJobs();
	}

	public void CheckTownResetVolumes()
	{
		for (int i = 0; i < hud.navigation.towns.Length; i++)
		{
			hud.navigation.towns[i].gameObject.SetActive(value: true);
			if (townResetVolumes[i] != null && townResetVolumes[i].activeInHierarchy)
			{
				hud.navigation.towns[i].gameObject.SetActive(value: false);
			}
		}
	}
}
