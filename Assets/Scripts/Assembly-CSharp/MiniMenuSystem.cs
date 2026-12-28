using System.Collections.Generic;
using UnityEngine;

public class MiniMenuSystem : ScreenProgram
{
	public class Window
	{
		private MiniMenuSystem M;

		private Vector2 pos;

		private Vector2 size;

		public string title;

		public List<MiniMenu.Settings> settings;

		public List<Adjustable> adjustables;

		private string oldRes;

		public Window(MiniMenuSystem M, List<MiniMenu.Settings> settings, string title, int x, int y, int w, int h)
		{
			this.settings = settings;
			this.title = title;
			this.M = M;
			pos = new Vector2(x, y);
			size = new Vector2(w, h);
			Refresh();
		}

		public void Draw()
		{
			string text = Screen.currentResolution.width + "x" + Screen.currentResolution.height;
			if (oldRes != text)
			{
				oldRes = text;
				Refresh();
			}
			for (int i = 0; i < adjustables.Count; i++)
			{
				adjustables[i].Draw((int)(pos.x + size.x / 2f) + 1, 3 + i * 2);
			}
			M.drawBox(pos.x, pos.y, size.x, size.y, hasTop: true);
			M.put(title, pos.x + 2f, pos.y);
			M.put("x", pos.x + size.x - 2f, pos.y);
			if (M.MouseOver(pos.x + size.x - 2f, pos.y))
			{
				M.mouseIcon = 128;
			}
			if (M.MouseOver(pos.x + size.x - 2f, pos.y) && M.mouseButtonDown)
			{
				M.window = null;
			}
		}

		public void Refresh()
		{
			adjustables = new List<Adjustable>();
			foreach (MiniMenu.Settings setting in settings)
			{
				adjustables.Add(SpawnAdjustable(setting));
			}
		}

		public Adjustable SpawnAdjustable(MiniMenu.Settings setting)
		{
			return setting.type switch
			{
				MiniMenu.SettingsType.Slider => new Slider(M, setting), 
				MiniMenu.SettingsType.Checkbox => new Checkbox(M, setting), 
				MiniMenu.SettingsType.Dropdown => new Dropdown(M, setting), 
				MiniMenu.SettingsType.Info => new Info(M, setting), 
				_ => null, 
			};
		}
	}

	public class Button
	{
		private MiniMenuSystem M;

		private MiniMenu.Page page;

		private float titleX;

		public Button(MiniMenuSystem M, MiniMenu.Page page)
		{
			this.M = M;
			this.page = page;
		}

		public void Draw(int y)
		{
			if (MouseOver(y))
			{
				titleX += (1f - titleX) / 4f;
			}
			else
			{
				titleX -= titleX / 4f;
			}
			M.drawBox(2f, y, (M.window != null && M.window.title == page.title) ? 12 : 11, 2f);
			M.put(page.title, 3f + titleX, y + 1);
			if (MouseOver(y))
			{
				M.mouseIcon = 128;
			}
			if (MouseOver(y) && M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonDown && MouseOver(y))
			{
				Toggle();
			}
		}

		public void Toggle()
		{
			if (M.window == null || M.window.title != page.title)
			{
				if (page.settings.Count > 0)
				{
					M.window = new Window(M, page.settings, page.title, 14, 1, 24, 29);
				}
				if (page.onClick.Length > 0)
				{
					M.listener.SendMessage(page.onClick);
				}
			}
			else
			{
				M.window = null;
			}
		}

		public bool MouseOver(int y)
		{
			if (M.mouse.x > 8f && M.mouse.x < 112f && M.mouse.y > (float)(y * 8))
			{
				return M.mouse.y < (float)((y + 3) * 8);
			}
			return false;
		}
	}

	public abstract class Adjustable
	{
		public string title;

		public string callback;

		public MiniMenu.Settings setting;

		public MiniMenuSystem M;

		public Adjustable(MiniMenuSystem M, MiniMenu.Settings setting)
		{
			this.M = M;
			this.setting = setting;
		}

		public abstract void Draw(int x, int y);
	}

	public class Slider : Adjustable
	{
		private float value;

		private bool holding;

		public Slider(MiniMenuSystem M, MiniMenu.Settings setting)
			: base(M, setting)
		{
			if (setting.title == "mouse")
			{
				value = Mathf.InverseLerp(PauseSystem.pauseSystem.mouseSensitivityMin, PauseSystem.pauseSystem.mouseSensitivityMax, PauseSystem.mouseSensitivity);
			}
			else if (setting.title == "FOV")
			{
				value = Mathf.InverseLerp(PauseSystem.pauseSystem.FOVmin, PauseSystem.pauseSystem.FOVmax, PauseSystem.FOV);
			}
			else if (setting.title == "music")
			{
				value = PauseSystem.musicVol;
			}
			else if (setting.title == "sfx")
			{
				value = PauseSystem.sfxVol;
			}
			else if (setting.title == "master")
			{
				value = PauseSystem.masterVol;
			}
			else
			{
				if (!(setting.title == "resolution"))
				{
					return;
				}
				value = 0.999f;
				Resolution[] resolutions = Screen.resolutions;
				setting.content = new string[resolutions.Length];
				for (int i = 0; i < setting.content.Length; i++)
				{
					setting.content[i] = resolutions[i].width + "x" + resolutions[i].height;
					if (resolutions[i].width + "x" + resolutions[i].height == Screen.currentResolution.width + "x" + Screen.currentResolution.height)
					{
						value = (float)i / (float)setting.content.Length + 0.001f;
					}
				}
			}
		}

		public override void Draw(int x, int y)
		{
			string text = setting.title;
			if (MouseOver(x, y) && setting.content.Length != 0)
			{
				if (value >= 1f)
				{
					value = 0.999f;
				}
				text = setting.content[(int)(value * (float)setting.content.Length)];
			}
			M.put(text, x - text.Length - 1, y);
			for (int i = 0; i < 10; i++)
			{
				M.tile(24 + ((value * 10f <= (float)i) ? 8 : 0), 0, x + i, y);
			}
			if (MouseOver(x, y))
			{
				M.mouseIcon = 144;
			}
			if (M.mouseButtonDown && MouseOver(x, y))
			{
				holding = true;
			}
			if (holding)
			{
				value = Mathf.InverseLerp(x * 8, (x + 10) * 8, M.mouse.x);
				if (value < 0f)
				{
					value = 0f;
				}
				if (value > 1f)
				{
					value = 1f;
				}
				if (setting.callBack.Contains("Update"))
				{
					M.listener.SendMessage(setting.callBack, value);
				}
				else if (M.mouseButtonUp)
				{
					M.listener.SendMessage(setting.callBack, value);
				}
			}
			if (M.mouseButton)
			{
				if (holding)
				{
					M.mouseIcon = 160;
				}
			}
			else
			{
				holding = false;
			}
		}

		private bool MouseOver(int x, int y)
		{
			if (M.mouse.x / 8f > (float)x && M.mouse.x / 8f < (float)(x + 10) && M.mouse.y / 8f > (float)y - 0.5f)
			{
				return M.mouse.y / 8f < (float)y + 1.5f;
			}
			return false;
		}
	}

	public class Checkbox : Adjustable
	{
		private bool value;

		public Checkbox(MiniMenuSystem M, MiniMenu.Settings setting)
			: base(M, setting)
		{
			if (setting.title == "fullscreen")
			{
				value = Screen.fullScreen;
			}
		}

		public override void Draw(int x, int y)
		{
			M.put(setting.title, x - setting.title.Length - 1, y);
			M.tile(24 + (value ? 8 : 0), 8, x, y);
			if (M.MouseOver(x, y))
			{
				M.mouseIcon = 128;
			}
			if (M.MouseOver(x, y) && M.mouseButton)
			{
				M.mouseIcon = 160;
			}
			if (M.mouseButtonDown && M.MouseOver(x, y))
			{
				value = !value;
				M.listener.SendMessage(setting.callBack, value);
			}
		}
	}

	public class Dropdown : Adjustable
	{
		public Dropdown(MiniMenuSystem M, MiniMenu.Settings setting)
			: base(M, setting)
		{
		}

		public override void Draw(int x, int y)
		{
			M.put(setting.title, x - setting.title.Length - 1, y);
		}
	}

	public class Info : Adjustable
	{
		private string[] options;

		public Info(MiniMenuSystem M, MiniMenu.Settings setting)
			: base(M, setting)
		{
			options = new string[setting.content.Length];
			for (int i = 0; i < options.Length; i++)
			{
				options[i] = FixParagraph(string.Copy(setting.content[i]), 21);
			}
		}

		public override void Draw(int x, int y)
		{
			M.put(setting.title, x - setting.title.Length - 1, y);
			y++;
			for (int i = 0; i < options.Length; i++)
			{
				M.put(options[i], x - 11, y);
				y += Count(options[i], '\n') + 2;
			}
		}

		private int Count(string s, char c)
		{
			int num = 0;
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == c)
				{
					num++;
				}
			}
			return num;
		}

		private string FixParagraph(string s, int w)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < s.Length; i++)
			{
				num++;
				if (s[i] == '\n')
				{
					num = 0;
				}
				if (s[i] == ' ')
				{
					num2 = i;
				}
				if (num >= w)
				{
					string text = s.Substring(0, num2);
					string text2 = s;
					int num3 = num2 + 1;
					s = text + "\n" + text2.Substring(num3, text2.Length - num3);
					i = num2;
					num = 0;
				}
			}
			return s;
		}
	}

	public MiniMenu menu;

	public GameObject listener;

	private List<Button> buttons;

	private Window window;

	public override void Setup()
	{
		buttons = new List<Button>();
		foreach (MiniMenu.Page page in menu.pages)
		{
			buttons.Add(new Button(this, page));
		}
	}

	public override void Resume()
	{
	}

	public override void Draw()
	{
		mouseIcon = 112;
		if (backButtonDown)
		{
			screenSystem.SetMenu(1);
			screenSystem.OpenMenu();
		}
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].Draw(2 + i * 3);
		}
		drawBox(14f, 1f, 24f, 29f);
		int num = ((!controller) ? 96 : 0);
		R.spr(num, 32f, 14f, 161f, 96f, 80f);
		window?.Draw();
	}
}
