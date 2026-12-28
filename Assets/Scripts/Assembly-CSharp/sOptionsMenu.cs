using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class sOptionsMenu : MonoBehaviour
{
	private DesktopDotExe M;

	private MiniRenderer R;

	private DesktopDotExe.WindowView view;

	private PauseSystem pauseSystem;

	private float mouseYLock;

	public bool showQuit = true;

	public sCarController car;

	public SwapControls swapControls;

	public sControlsDisplay controlsDisplay;

	public sHUD hud;

	public Volume volume;

	private void Start()
	{
		pauseSystem = PauseSystem.pauseSystem;
		volume.weight = PlayerPrefs.GetFloat("CRTEffect", 1f);
		controlsDisplay = UnityEngine.Object.FindObjectOfType<sControlsDisplay>();
		hud = UnityEngine.Object.FindObjectOfType<sHUD>();
	}

	private void FrameUpdate(DesktopDotExe.WindowView view)
	{
		M = view.M;
		R = view.R;
		this.view = view;
		Rect p = new Rect(view.position * 8f, view.size * 8f);
		p.position += new Vector2(8f, 8f);
		if (M.mouseButtonUp)
		{
			mouseYLock = 0f;
		}
		if (mouseYLock > 0f)
		{
			M.mouse.y = mouseYLock;
		}
		DrawMenu(p);
	}

	private void DrawMenu(Rect p)
	{
		float num = p.x + p.width / 2f - 16f;
		float num2 = p.y + 10f;
		float num3 = 12f;
		Label("Volume", num2);
		num2 += num3;
		Slider("master", PauseSystem.masterVol, num, num2, pauseSystem.UpdateMasterVolume);
		num2 += num3;
		Slider("sfx", PauseSystem.sfxVol, num, num2, pauseSystem.UpdateSfxVolume);
		num2 += num3;
		Slider("music", PauseSystem.musicVol, num, num2, pauseSystem.UpdateMusicVolume);
		if ((bool)hud)
		{
			num2 += num3;
			Toggle("speed chime", hud.playSpeedChime, num, num2, (bool _) =>
			{
				PlayerPrefs.SetInt("SpeedChime", _ ? 1 : 0);
				hud.playSpeedChime = _;
			});
		}
		num2 += num3 + num3 / 2f;
		Label("Graphics", num2);
		num2 += num3;
		Resolution[] resolutions = Screen.resolutions;
		int value = resolutions.Length - 1;
		List<string> list = new List<string>();
		for (int num4 = 0; num4 < resolutions.Length; num4++)
		{
			if (resolutions[num4].width == Screen.width && resolutions[num4].height == Screen.height)
			{
				value = num4;
			}
			list.Add(resolutions[num4].width + "x" + resolutions[num4].height);
		}
		Options("resolution", value, list.ToArray(), num, num2, (int _) =>
		{
			Screen.SetResolution(resolutions[_].width, resolutions[_].height, Screen.fullScreen);
		});
		num2 += num3;
		Toggle("fullscreen", Screen.fullScreen, num, num2, pauseSystem.SetFullscreen);
		num2 += num3;
		Slider("CRT effect", PlayerPrefs.GetFloat("CRTEffect", 1f), num, num2, (float _) =>
		{
			PlayerPrefs.SetFloat("CRTEffect", _);
			volume.weight = _;
		});
		num2 += num3 + num3 / 2f;
		Label("Controls", num2);
		num2 += num3;
		Slider("steering", PlayerPrefs.GetFloat("SteeringSensitivity", 0.5f), num, num2, (float _) =>
		{
			PlayerPrefs.SetFloat("SteeringSensitivity", _);
			if ((bool)car)
			{
				car.steeringSensetivity = _;
			}
		});
		num2 += num3;
		string[] options = new string[2] { "  /  ", "  /  " };
		Options("confirm/back", swapControls.swapAB ? 1 : 0, options, num, num2, (int _) =>
		{
			PlayerPrefs.SetInt("SwapAB", _);
			swapControls.swapAB = _ == 1;
		});
		controlsDisplay.DrawControllerIcon(R, 0, num + 12f, num2);
		controlsDisplay.DrawControllerIcon(R, 1, num + 12f + 24f, num2);
		num2 += num3;
		num2 += num3 + num3 / 2f;
		if (showQuit)
		{
			SimpleButton("quit to menu", num - 32f, num2, pauseSystem.GotoMainMenu);
		}
		num2 += num3;
		SimpleButton("quit to desktop", num - 32f, num2, pauseSystem.QuitGame);
	}

	private void Label(string name, float y)
	{
		R.put(name, R.width / 2 - name.Length * 4, y);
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

	private void SimpleButton(string name, float x, float y, Action action)
	{
		if (M.MouseOver((int)x - 2, (int)y, Mathf.Max(name.Length * 8, 64) + 4, 8))
		{
			M.mouseIcon = 128;
			R.put(">", x - 8f, y);
			x += 4f;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonUp)
			{
				action();
			}
		}
		R.put(name, x, y);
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
		string text = "[" + options[value] + "]";
		R.put(text, x + 4f, y);
		if (M.MouseOver((int)x - 2, (int)y, text.Length * 8 + 4, 8))
		{
			M.mouseIcon = 128;
			name = ">" + name;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonUp)
			{
				action((value + 1) % options.Length);
			}
		}
		R.put(name, x - (float)(name.Length * 8) - 4f, y);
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
		string text = "[" + (state ? on : off) + "]";
		R.put(text, x + 4f, y);
		if (M.MouseOver((int)x - 2, (int)y, text.Length * 8 + 4, 8))
		{
			M.mouseIcon = 128;
			name = ">" + name;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonUp)
			{
				action(!state);
			}
		}
		R.put(name, x - (float)(name.Length * 8) - 4f, y);
	}

	private void Slider(string name, float value, float x, float y, Action<float> action)
	{
		int num = 10;
		for (int i = 0; i < num; i++)
		{
			R.spr(32f, 0f, x + 4f + (float)(i * 8), y, 8f, 8f);
		}
		float x2 = x + value * (float)num * 8f;
		R.spr(0f, 24f, x2, y, 8f, 8f);
		if (M.MouseOver((int)x - 8, (int)y, num * 8 + 16, 8))
		{
			M.mouseIcon = 128;
			name = ">" + name;
			if (M.mouseButton)
			{
				M.mouseIcon = 160;
				value = Mathf.InverseLerp(x + 4f, x + 4f + (float)(num * 8), M.mouse.x);
				value = Mathf.Clamp01(value);
				action(value);
				if (mouseYLock == 0f)
				{
					mouseYLock = M.mouse.y;
				}
			}
		}
		R.put(name, x - (float)(name.Length * 8) - 4f, y);
	}
}
