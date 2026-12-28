using System;
using System.Collections.Generic;
using UnityEngine;

public class sDevTools : MonoBehaviour
{
	private DesktopDotExe M;

	private MiniRenderer R;

	private sHUD hud;

	private sDayNightCycle sky;

	private sWeatherSystem weather;

	private sItemManager inventory;

	public sFreeCam freeCam;

	public MeshRenderer hudDisplay;

	public List<GameObject> payloads;

	private int selectedPayload;

	private int selectedItem;

	private bool coldImmunity;

	private float page;

	private void Start()
	{
		hud = UnityEngine.Object.FindObjectOfType<sHUD>();
		sky = UnityEngine.Object.FindObjectOfType<sDayNightCycle>();
		weather = sky.gameObject.GetComponent<sWeatherSystem>();
		inventory = UnityEngine.Object.FindObjectOfType<sItemManager>();
	}

	private void Update()
	{
		if (coldImmunity)
		{
			hud.temperature = hud.temperatureLimit;
		}
	}

	public void FrameUpdate(DesktopDotExe.WindowView view)
	{
		M = view.M;
		R = view.R;
		Rect rect = new Rect(view.position * 8f, view.size * 8f);
		float num = rect.x + rect.width / 2f;
		float num2 = rect.y + 8f;
		Adjustable("page", page.ToString() ?? "", 1f, num - 84f, num2, (float value) =>
		{
			page = Mathf.Clamp(page + value, 0f, 1f);
		});
		num2 += 32f;
		if (page == 0f)
		{
			Toggle("free cam", freeCam.freeCamEnabled, num, num2, freeCam.ToggleFreeCam);
			Toggle("movement (M)", freeCam.freeMove, num, num2 + 16f, () =>
			{
				freeCam.freeMove = !freeCam.freeMove;
			});
			num2 += 40f;
			Slider("time of day", sky.time, num, num2, (float value) =>
			{
				sky.time = value;
			});
			Slider("weather", weather.intensity, num, num2 + 16f, (float value) =>
			{
				weather.intensity = value;
			});
			Toggle("random weather", sky.randomWeather, num, num2 + 32f, () =>
			{
				sky.randomWeather = !sky.randomWeather;
			});
			num2 += 56f;
			Toggle("HUD", hudDisplay.enabled, num, num2, (bool _) =>
			{
				hudDisplay.enabled = !hudDisplay.enabled;
			}, "shown", "hidden");
			Button("save data", "delete", num, num2 + 48f, ResetSaveData);
		}
		else if (page == 1f)
		{
			List<string> list = new List<string>();
			for (int num3 = 0; num3 < inventory.itemInfo.Length; num3++)
			{
				list.Add(inventory.itemInfo[num3].name);
			}
			int num4 = 0;
			for (int num5 = 0; num5 < inventory.inventory.Count; num5++)
			{
				if (inventory.inventory[num5] == selectedItem)
				{
					num4++;
				}
			}
			Options("item", selectedItem, list.ToArray(), num - 64f, num2, (int value) =>
			{
				selectedItem = value;
			});
			Adjustable("", num4.ToString() ?? "", 1f, num - 64f, num2 + 16f, GiveSelectedItem);
			num2 += 40f;
			Adjustable("money", ToMoney(hud.money), 100f, num, num2, (float _) =>
			{
				hud.money = Mathf.Max(0f, hud.money + _);
			});
			Button("fuel", "refill", num, num2 + 16f, () =>
			{
				hud.fuel = hud.fuelCapacity;
			});
			Button("energy", "refill", num, num2 + 32f, () =>
			{
				hud.energy = hud.energyCapacity;
			});
			Toggle("cold", coldImmunity, num, num2 + 48f, (bool _) =>
			{
				coldImmunity = !coldImmunity;
			}, "immune", "effected");
			num2 += 80f;
			List<string> list2 = new List<string>();
			for (int num6 = 0; num6 < payloads.Count; num6++)
			{
				list2.Add(payloads[num6].name.Replace("PAYLOAD ", ""));
			}
			Options("payload", selectedPayload, list2.ToArray(), num - 56f, num2, (int value) =>
			{
				selectedPayload = value;
			});
			Button("", "spawn", num - 56f, num2 + 16f, SpawnPayload);
			Button("", "remove", num - 56f, num2 + 32f, RemovePayload);
		}
		else if (page == 2f)
		{
			R.put("// todo:\ncheckpoint teleport", num, num2);
		}
	}

	private void ResetSaveData()
	{
		hud.money = 0f;
		hud.fuel = hud.fuelCapacity;
		hud.timePlayed = 0.0;
		hud.energy = hud.energyCapacity;
		PlayerPrefs.DeleteKey("deliveryMoney");
		PlayerPrefs.DeleteKey("deliveryFuel");
		PlayerPrefs.DeleteKey("deliveryTimePlayed");
		PlayerPrefs.DeleteKey("deliveryPackagesDelivered");
		PlayerPrefs.DeleteKey("deliveryEnergy");
		PlayerPrefs.SetInt("deliveryStartGame", 1);
		PauseSystem.pauseSystem.ReloadScene();
	}

	private void SpawnPayload()
	{
		jobBoard jobBoard2 = UnityEngine.Object.FindObjectOfType<jobBoard>();
		RemovePayload();
		UnityEngine.Object.Instantiate(payloads[selectedPayload], jobBoard2.payloadParent);
		jobBoard2.SpawnPoofParticles(jobBoard2.payloadParent);
		Rigidbody[] componentsInChildren = jobBoard2.payloadParent.GetComponentsInChildren<Rigidbody>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.tag = "Package";
		}
	}

	private void RemovePayload()
	{
		jobBoard jobBoard2 = UnityEngine.Object.FindObjectOfType<jobBoard>();
		jobBoard2.CancelDelivery();
		for (int i = 0; i < jobBoard2.payloadParent.childCount; i++)
		{
			UnityEngine.Object.Destroy(jobBoard2.payloadParent.GetChild(i).gameObject);
		}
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

	private void GiveSelectedItem(float delta)
	{
		if (delta > 0f)
		{
			inventory.inventory.Add(selectedItem);
		}
		else if (inventory.inventory.Contains(selectedItem))
		{
			inventory.inventory.Remove(selectedItem);
		}
	}

	private void Adjustable(string name, string value, float delta, float x, float y, Action<float> action)
	{
		Button(name, "-", x, y, () =>
		{
			action(0f - delta);
		});
		x += 32f;
		R.put(value, x, y);
		x += (float)(value.Length * 8 + 4);
		string text = "+";
		Button(text, x, y, () =>
		{
			action(delta);
		});
	}

	private void Button(string name, string label, float x, float y, Action action)
	{
		string[] options = new string[1] { label };
		Options(name, 0, options, x, y, (int _) =>
		{
			action();
		});
	}

	private void Button(string name, float x, float y, Action action)
	{
		string[] options = new string[1] { name };
		Options("", 0, options, x, y, (int _) =>
		{
			action();
		});
	}

	private void Options(string name, int value, string[] options, float x, float y, Action<int> action)
	{
		R.put(name, x - (float)(name.Length * 8) - 4f, y);
		string text = "[" + options[value] + "]";
		R.put(text, x + 4f, y);
		if (M.MouseOver((int)x - 2, (int)y - 2, text.Length * 8 + 4, 12))
		{
			M.mouseIcon = 128;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonUp)
			{
				action((value + 1) % options.Length);
			}
		}
	}

	private void Toggle(string name, bool state, float x, float y, Action action)
	{
		Toggle(name, state, x, y, (bool _) =>
		{
			action();
		});
	}

	private void Toggle(string name, bool state, float x, float y, Action<bool> action)
	{
		Toggle(name, state, x, y, action, "on", "off");
	}

	private void Toggle(string name, bool state, float x, float y, Action<bool> action, string on, string off)
	{
		R.put(name, x - (float)(name.Length * 8) - 4f, y);
		string text = "[" + (state ? on : off) + "]";
		R.put(text, x + 4f, y);
		if (M.MouseOver((int)x - 2, (int)y - 2, text.Length * 8 + 4, 12))
		{
			M.mouseIcon = 128;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonUp)
			{
				action(!state);
			}
		}
	}

	private void Slider(string name, float value, float x, float y, Action<float> action)
	{
		R.put(name, x - (float)(name.Length * 8) - 4f, y);
		int num = 10;
		for (int i = 0; i < num; i++)
		{
			R.spr(32f, 0f, x + 4f + (float)(i * 8), y, 8f, 8f);
		}
		float x2 = x + value * (float)num * 8f;
		R.spr(0f, 24f, x2, y, 8f, 8f);
		if (M.MouseOver((int)x - 4, (int)y - 2, num * 8 + 4, 16))
		{
			M.mouseIcon = 128;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
				value = Mathf.InverseLerp(x + 4f, x + 4f + (float)(num * 8), M.mouse.x);
				action(value);
			}
		}
	}
}
