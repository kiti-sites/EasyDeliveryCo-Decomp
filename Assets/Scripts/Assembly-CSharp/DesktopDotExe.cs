using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DesktopDotExe : ScreenProgram
{
	public enum FileType
	{
		txt = 0,
		exe = 1,
		env = 2,
		folder = 3
	}

	public class WindowView
	{
		private Vector2 targetPosition;

		public Vector2 position;

		public Vector2 size;

		private string text;

		private string name;

		public DesktopDotExe M;

		public MiniRenderer R;

		private bool kill;

		private AudioClip sound;

		private bool isProgram;

		private GameObject listener;

		public bool isOpen;

		public WindowView(DesktopDotExe M, File info)
		{
			this.M = M;
			R = M.R;
			if (info.data.Contains("listener_"))
			{
				isProgram = true;
				listener = M.transform.Find(info.data.Replace("listener_", "")).gameObject;
			}
			text = info.data;
			name = info.name;
			size = new Vector2(34f, 27f);
			targetPosition = new Vector2(20f - size.x / 2f, 2f);
			position = new Vector2(20f - size.x / 2f, 32f);
			sound = info.openSound;
		}

		public void Draw()
		{
			position = Vector2.Lerp(position, targetPosition, Time.unscaledDeltaTime * 8f);
			isOpen = Vector2.Distance(position, targetPosition) < 4f;
			R.spr(8f, 8f, position.x * 8f, position.y * 8f, 8f, 8f, flip: false, size.x * 8f, size.y * 8f);
			M.drawBox(position.x, position.y, size.x, size.y, hasTop: true, name);
			M.put("x", position.x + size.x - 1f, position.y);
			if (M.MouseOver(position.x + size.x - 1f, position.y))
			{
				M.mouseIcon = 144;
				if (M.mouseButtonUp)
				{
					Kill();
				}
				if (M.mouseButton)
				{
					M.mouseIcon = 160;
				}
			}
			if (isProgram)
			{
				listener.SendMessage("FrameUpdate", this);
			}
			else
			{
				DisplayText();
			}
			if (kill && position.y > 32f)
			{
				M.SendMessage("KillWindow");
			}
		}

		public void Kill()
		{
			targetPosition = new Vector2(20f - size.x / 2f, 40f);
			kill = true;
			PlaySound();
		}

		public void PlaySound()
		{
			PlaySound(sound);
		}

		public void PlaySound(AudioClip clip)
		{
			M.SendMessage("PlaySound", clip, SendMessageOptions.DontRequireReceiver);
		}

		public void DisplayText()
		{
			Vector2 vector = position + new Vector2(2f, 1f);
			string[] array = this.text.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = FormatLine(array[i]);
				M.put(text, vector.x, vector.y);
				vector.y += (float)text.Split("\n").Length + 0.25f;
			}
		}

		public string FormatLine(string input)
		{
			float num = size.x - 4f;
			string[] array = input.Split(" ");
			string text = array[0];
			string text2 = "";
			for (int i = 1; i < array.Length; i++)
			{
				if ((float)(text.Length + array[i].Length) <= num)
				{
					text = text + " " + array[i];
					continue;
				}
				text2 = text2 + "\n" + text;
				text = array[i];
			}
			return text2 + "\n" + text;
		}
	}

	[Serializable]
	public class File
	{
		[HideInInspector]
		public MiniRenderer R;

		[HideInInspector]
		public DesktopDotExe M;

		public string name;

		public FileType type;

		public bool visible = true;

		[TextArea(2, 10)]
		public string data;

		public int icon;

		public int iconHover;

		public Vector2 position;

		private float dclickTimer;

		private bool selected;

		public bool cantFolder;

		public AudioClip openSound;

		private Vector2 shake;

		private float shakeTimer;

		private bool clickedOn;

		public File(MiniRenderer R, DesktopDotExe M)
		{
			this.R = R;
			this.M = M;
		}

		public bool Draw()
		{
			dclickTimer = Mathf.Max(0f, dclickTimer - Time.unscaledDeltaTime);
			if (shakeTimer <= 0f)
			{
				shakeTimer = 0.1f;
				if (shake.magnitude < 0.1f)
				{
					shake = Vector2.zero;
				}
				else
				{
					shake = UnityEngine.Random.insideUnitCircle.normalized * Mathf.Lerp(shake.magnitude, 0f, 0.5f);
				}
			}
			shakeTimer -= Time.unscaledDeltaTime;
			Vector2 vector = M.TilesToPixels(position) + shake;
			string text = name;
			int num = icon;
			if (M.MouseOver((int)vector.x + 2, (int)vector.y + 2, M.TILE_WIDTH - 2, M.TILE_WIDTH - 2))
			{
				vector.y -= 2f;
				num = iconHover;
			}
			else if (M.mouseButtonDown)
			{
				selected = false;
			}
			if (selected)
			{
				R.spr(192f, 32f, vector.x + (float)(M.TILE_WIDTH / 2) - 16f, vector.y + (float)(M.TILE_WIDTH / 2) - 16f, 32f, 32f);
			}
			R.spr(16 * num, 176f, vector.x + (float)(M.TILE_WIDTH / 2) - 8f, vector.y + (float)(M.TILE_WIDTH / 2) - 8f, 16f, 16f);
			R.put(text, vector.x + (float)(M.TILE_WIDTH / 2) - (float)(text.Length * 4), vector.y + (float)M.TILE_WIDTH * 0.75f);
			string text2 = "." + type;
			if (type == FileType.folder)
			{
				text2 = "";
			}
			R.put(text2, vector.x + (float)(M.TILE_WIDTH / 2) - (float)(text2.Length * 4), vector.y + (float)M.TILE_WIDTH * 0.75f + 8f);
			position.x = Mathf.Clamp(position.x, 0f, (R.width - 16) / M.TILE_WIDTH - 1);
			position.y = Mathf.Clamp(position.y, 0f, (R.height - 16) / M.TILE_WIDTH - 1);
			return M.MouseOver((int)vector.x + 2, (int)vector.y + 2, M.TILE_WIDTH - 2, M.TILE_WIDTH - 2);
		}

		public void DoCollision()
		{
			for (int i = 0; i < M.files.Count; i++)
			{
				File file = M.files[i];
				if (file != this)
				{
					Vector2 vector = file.position - position;
					if (vector.magnitude < 0.05f)
					{
						file.position += UnityEngine.Random.insideUnitCircle * 0.2f;
					}
					if (vector.magnitude < 1f)
					{
						position -= vector * Time.unscaledDeltaTime * 4f;
						file.position += vector * Time.unscaledDeltaTime * 4f;
					}
				}
			}
		}

		public void DoDrag()
		{
			Vector2 vector = M.TilesToPixels(position);
			if (M.mouseButtonUp)
			{
				clickedOn = false;
			}
			if (M.MouseOver((int)vector.x + 2, (int)vector.y + 2, M.TILE_WIDTH - 2, M.TILE_WIDTH - 2))
			{
				if (M.mouseButtonDown)
				{
					clickedOn = true;
				}
			}
			else if (M.mouseButton && clickedOn)
			{
				clickedOn = false;
				M.files.Remove(this);
				M.heldFile = this;
			}
		}

		public bool DoClick()
		{
			Vector2 vector = M.TilesToPixels(position);
			if (M.MouseOver((int)vector.x + 2, (int)vector.y + 2, M.TILE_WIDTH - 2, M.TILE_WIDTH - 2))
			{
				M.mouseIcon = 144;
				if (M.mouseButtonUp && dclickTimer > 0f)
				{
					Execute();
					clickedOn = false;
					dclickTimer = 0f;
					return true;
				}
				if (M.mouseButtonUp)
				{
					dclickTimer = 0.5f;
				}
				if (M.mouseButtonDown)
				{
					selected = true;
				}
				if (M.mouseButton)
				{
					M.mouseIcon = 160;
				}
			}
			return false;
		}

		public void Execute()
		{
			if (type == FileType.exe)
			{
				if (data.Contains("listener_"))
				{
					M.windowViewer = new WindowView(M, this);
				}
				else
				{
					M.screenSystem.SetMenu(int.Parse(data));
					M.screenSystem.OpenMenu();
				}
			}
			else if (type == FileType.env)
			{
				icon = 2;
				iconHover = 9;
				type = FileType.txt;
				cantFolder = false;
				M.StartCoroutine(M.ExecuteAgain(this, 0.5f));
			}
			else if (type == FileType.txt)
			{
				M.windowViewer = new WindowView(M, this);
			}
			else if (type == FileType.folder)
			{
				Folder folder = (Folder)this;
				if (folder.files.Count > 0)
				{
					File file = folder.files[folder.files.Count - 1];
					M.files.Add(file);
					folder.files.Remove(file);
					file.position = new Vector2(position.x, position.y - 1.2f);
				}
			}
			M.source.PlayOneShot(openSound);
			Shake();
		}

		public void Shake()
		{
			shake = new Vector2(0f, 2f);
		}
	}

	[Serializable]
	public class Folder : File
	{
		public List<File> files;

		public Folder(File file)
			: base(file.R, file.M)
		{
			name = file.name;
			icon = file.icon;
			iconHover = file.iconHover;
			position = file.position;
			openSound = file.openSound;
			cantFolder = true;
			files = new List<File>();
			type = FileType.folder;
		}
	}

	private AudioSource source;

	public AudioClip select;

	public List<File> files;

	public Folder trash;

	private int TILE_WIDTH = 48;

	private File heldFile;

	private sWeatherSystem weather;

	private sDayNightCycle dayNightCycle;

	private sControlsDisplay controls;

	public Texture altSpriteSheet;

	private Texture spriteSheetBackup;

	public bool showWeather = true;

	private WindowView windowViewer;

	public void Awake()
	{
		for (int i = 0; i < files.Count; i++)
		{
			if (files[i].type == FileType.folder)
			{
				files[i] = new Folder(files[i]);
			}
		}
		File[] array = trash.files.ToArray();
		if (files[0].type == FileType.folder)
		{
			trash = (Folder)files[0];
		}
		trash.files = array.ToList();
	}

	public override void Setup()
	{
		for (int i = 0; i < files.Count; i++)
		{
			files[i].R = R;
			files[i].M = this;
		}
		for (int j = 0; j < trash.files.Count; j++)
		{
			trash.files[j].R = R;
			trash.files[j].M = this;
		}
		weather = UnityEngine.Object.FindObjectOfType<sWeatherSystem>();
		dayNightCycle = UnityEngine.Object.FindObjectOfType<sDayNightCycle>();
		controls = GetComponentInChildren<sControlsDisplay>();
		spriteSheetBackup = spriteSheet;
		windowViewer = null;
		source = GetComponent<AudioSource>();
	}

	public override void Resume()
	{
		windowViewer = null;
	}

	public override void Draw()
	{
		if (mouseButtonDown)
		{
			source.PlayOneShot(select);
		}
		if (backButtonDown)
		{
			if (windowViewer != null)
			{
				windowViewer.Kill();
			}
			else
			{
				PauseSystem.pauseSystem.TogglePaused();
			}
		}
		mouseIcon = 112;
		if (showWeather)
		{
			R.spriteSheet = altSpriteSheet;
			DrawWeather(R.width - 72, 16f);
			R.spriteSheet = spriteSheetBackup;
		}
		File file = null;
		for (int num = files.Count - 1; num >= 0; num--)
		{
			if (files[num].visible)
			{
				if (files[num].Draw())
				{
					file = files[num];
				}
				if (heldFile == null && windowViewer == null)
				{
					files[num].DoCollision();
					if (files[num].DoClick())
					{
						break;
					}
					files[num].DoDrag();
				}
			}
		}
		if (heldFile != null && windowViewer == null)
		{
			mouseIcon = 160;
			heldFile.Draw();
			Vector2 input = mouse - new Vector2(TILE_WIDTH / 2, TILE_WIDTH / 2);
			heldFile.position = Vector2.Lerp(heldFile.position, PixelsToTiles(input), Time.unscaledDeltaTime * 16f);
			if (mouseButtonUp)
			{
				if (!heldFile.cantFolder && file != null && file.type == FileType.folder)
				{
					((Folder)file).files.Add(heldFile);
					file.Shake();
					source.PlayOneShot(file.openSound);
					heldFile = null;
					return;
				}
				files.Add(heldFile);
				heldFile = null;
			}
		}
		if (windowViewer != null)
		{
			windowViewer.Draw();
		}
		if ((mouseIcon == 144 || mouseIcon == 128) && screenSystem.joyStickControlling)
		{
			controls.DrawControl(R, 0, "click", R.width / 2, R.height - 24);
		}
	}

	public void Preview(string file, float duration)
	{
		StartCoroutine(DoPreview(file, duration));
	}

	private IEnumerator DoPreview(string fileName, float duration)
	{
		int fileIndex = -1;
		for (int i = 0; i < files.Count; i++)
		{
			if (files[i].name == fileName)
			{
				fileIndex = i;
			}
		}
		if (fileIndex >= 0)
		{
			screenSystem.SetMenu(1);
			screenSystem.OpenMenu();
			windowViewer = null;
			yield return new WaitForSecondsRealtime(0.5f);
			files[fileIndex].Execute();
			yield return new WaitForSecondsRealtime(duration);
			if (PauseSystem.paused)
			{
				PauseSystem.pauseSystem.TogglePaused();
			}
		}
	}

	public bool MouseOver(int x, int y, int w, int h)
	{
		bool num = mouse.x > (float)x && mouse.x < (float)(x + w);
		bool flag = mouse.y > (float)y && mouse.y < (float)(y + h);
		return num & flag;
	}

	private Vector2 TilesToPixels(Vector2 input)
	{
		return input * TILE_WIDTH + new Vector2(8f, 8f);
	}

	private Vector2 PixelsToTiles(Vector2 input)
	{
		input = (input - new Vector2(8f, 8f)) / TILE_WIDTH;
		return input;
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

	public void PlaySound(AudioClip sound)
	{
		source.PlayOneShot(sound);
	}

	public void KillWindow()
	{
		windowViewer = null;
	}

	public IEnumerator ExecuteAgain(File file, float delay)
	{
		yield return new WaitForSecondsRealtime(delay);
		file.Execute();
	}
}
