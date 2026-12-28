using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PlayerManager : MonoBehaviour
{
	public List<GameObject> players;

	public GameObject playerPrefab;

	public PlayerInput menuInput;

	public List<InputDevice> devices;

	private void Start()
	{
		InputSystem.onAnyButtonPress.Call(OnAnyButtonPress);
		devices = new List<InputDevice>();
	}

	private void Update()
	{
	}

	public GameObject[] StartPlayers(int autoPilotCount)
	{
		foreach (GameObject player in players)
		{
			Object.Destroy(player);
		}
		players.Clear();
		for (int i = 0; i < devices.Count; i++)
		{
			players.Add(CreatePlayer(devices[i]));
		}
		for (int j = 0; j < Mathf.Min(autoPilotCount, 4 - devices.Count); j++)
		{
			players.Add(CreatePlayer(null));
		}
		SetupCameras();
		menuInput.SwitchCurrentControlScheme(devices[0]);
		return players.ToArray();
	}

	private void OnAnyButtonPress(InputControl control)
	{
		if (!(control.device.name == "Mouse") && !devices.Contains(control.device) && devices.Count <= 4)
		{
			Debug.Log("Added " + control.device.name);
			devices.Add(control.device);
		}
	}

	public GameObject CreatePlayer(InputDevice device)
	{
		GameObject gameObject = Object.Instantiate(playerPrefab);
		PlayerInput componentInChildren = gameObject.GetComponentInChildren<PlayerInput>();
		if (device != null)
		{
			componentInChildren.SwitchCurrentControlScheme(device);
		}
		else
		{
			gameObject.GetComponentInChildren<sAutopilot>().autoPilotEnabled = true;
		}
		return gameObject;
	}

	private void SetupCameras()
	{
		for (int i = 0; i < players.Count; i++)
		{
			Camera componentInChildren = players[i].GetComponentInChildren<Camera>();
			if (i != 0)
			{
				componentInChildren.GetComponent<AudioListener>().enabled = false;
			}
			float num = ((players.Count > 1) ? 0.5f : 1f);
			float num2 = ((players.Count > 2) ? 0.5f : 1f);
			float x = (float)(i % 2) * num;
			float y = 1f - ((float)(i / 2) * num2 + num2);
			componentInChildren.rect = new Rect(x, y, num, num2);
		}
	}
}
