using UnityEngine;

public abstract class ScreenProgram : MonoBehaviour
{
	[HideInInspector]
	public MiniRenderer R;

	[HideInInspector]
	public Vector2 mouse;

	[HideInInspector]
	public Vector3 pmouse;

	[HideInInspector]
	public bool mouseButton;

	[HideInInspector]
	public bool mouseButtonDown;

	[HideInInspector]
	public bool mouseButtonUp;

	[HideInInspector]
	public float mouseScrollDelta;

	[HideInInspector]
	public bool backButtonDown;

	[HideInInspector]
	public Vector2 dpad;

	public const int ARROW = 112;

	public const int HAND_OPEN = 144;

	public const int HAND_CLOSED = 160;

	public const int HAND_POINTER = 128;

	public const int IBEAM = 176;

	[HideInInspector]
	public int mouseIcon = 112;

	[HideInInspector]
	public bool controller;

	public string title = "ScreenProgram";

	public Texture spriteSheet;

	[HideInInspector]
	public int WIDTH = 39;

	[HideInInspector]
	public int HEIGHT = 31;

	public ScreenSystem screenSystem;

	public bool MouseOver(float x, float y)
	{
		return (new Vector2((x + 0.5f) * 8f, (y + 0.5f) * 8f) - mouse).magnitude < 8f;
	}

	public void drawBox(float x, float y, float w, float h)
	{
		drawBox(x, y, w, h, hasTop: false);
	}

	public void drawBox(float x, float y, float w, float h, bool hasTop)
	{
		int num = (hasTop ? 24 : 0);
		int num2 = (hasTop ? 16 : 0);
		for (int i = (int)x + 1; (float)i < x + w; i++)
		{
			tile(8 + num, num2, i, y);
			tile(8f, 16f, i, y + h);
		}
		for (int j = (int)y + 1; (float)j < y + h; j++)
		{
			tile(0f, 8f, x, j);
			tile(16f, 8f, x + w, j);
		}
		tile(0f, 16f, x, y + h);
		tile(16f, 16f, x + w, y + h);
		tile(num, num2, x, y);
		tile(16 + num, num2, x + w, y);
	}

	public void drawBox(float x, float y, float w, float h, bool hasTop, string title)
	{
		drawBox(x, y, w, h, hasTop);
		put(title, x + 1f, y);
	}

	public void tile(float sx, float sy, float x, float y)
	{
		R.spr(sx, sy, x * 8f, y * 8f, 8f, 8f);
	}

	public void tile(int sx, int sy, int x, int y)
	{
		R.spr(sx, sy, x * 8, y * 8, 8f, 8f);
	}

	public void put(string s, float x, float y)
	{
		R.put(s, x * 8f, y * 8f);
	}

	public void put(string s, int x, int y)
	{
		R.put(s, x * 8, y * 8);
	}

	public void DrawWindow()
	{
		drawBox(0f, 0f, WIDTH, HEIGHT, hasTop: true);
		put(title, 2, 0);
		put(screenSystem.versionNumber, WIDTH - 2 - screenSystem.versionNumber.Length, HEIGHT);
		put("x", WIDTH - 1, 0);
		if (MouseOver(WIDTH - 1, 0f))
		{
			mouseIcon = 128;
		}
		if (MouseOver(WIDTH - 1, 0f) && mouseButtonDown)
		{
			if (screenSystem.programIndex != 1)
			{
				screenSystem.SetMenu(1);
				screenSystem.OpenMenu();
			}
			else
			{
				PauseSystem.pauseSystem.TogglePaused();
			}
		}
		R.lset(3);
		R.spr(mouseIcon, 0f, mouse.x - 8f, mouse.y - 8f, 16f, 16f);
		R.lset(0);
	}

	public abstract void Setup();

	public abstract void Resume();

	public abstract void Draw();
}
