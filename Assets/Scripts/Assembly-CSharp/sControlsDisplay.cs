using System;
using System.Collections.Generic;
using UnityEngine;

public class sControlsDisplay : MonoBehaviour
{
	[Serializable]
	public class Mapping
	{
		public string label;

		public List<Rect> frames;

		public string keyboard;
	}

	public Mapping[] mappings;

	private MiniRenderer R;

	private DesktopDotExe M;

	public Texture spriteSheet;

	private ScreenSystem screenSystem;

	private void Start()
	{
		screenSystem = UnityEngine.Object.FindObjectOfType<ScreenSystem>();
	}

	public void FrameUpdate(DesktopDotExe.WindowView view)
	{
		M = view.M;
		R = view.R;
		Rect rect = new Rect(view.position * 8f, view.size * 8f);
		rect.y += 16f;
		for (int i = 0; i < mappings.Length; i++)
		{
			float x = rect.x + rect.width / 2f;
			float y = rect.y + (float)(i * 16);
			DrawControl(R, i, x, y);
		}
	}

	public bool OnController()
	{
		return sInputManager.players[0].OnController();
	}

	public void DrawControllerIcon(MiniRenderer R, int index, float x, float y)
	{
		Texture texture = R.spriteSheet;
		R.spriteSheet = spriteSheet;
		Mapping mapping = mappings[index];
		Rect rect = mapping.frames[(int)(Time.unscaledTime % (float)mapping.frames.Count)];
		R.spr(rect.x, rect.y, x, y - 4f, rect.width, rect.height);
		R.spriteSheet = texture;
	}

	public void DrawControl(MiniRenderer R, int index, float x, float y)
	{
		DrawControl(R, index, mappings[index].label, x, y);
	}

	public void DrawControl(MiniRenderer R, int index, string label, float x, float y)
	{
		Texture texture = R.spriteSheet;
		R.spriteSheet = spriteSheet;
		Mapping mapping = mappings[index];
		R.put(label, x, y);
		if (OnController())
		{
			Rect rect = mapping.frames[(int)(Time.unscaledTime % (float)mapping.frames.Count)];
			R.spr(rect.x, rect.y, x - rect.width - 8f, y - 4f, rect.width, rect.height);
		}
		else
		{
			R.put(mapping.keyboard, x - (float)(mapping.keyboard.Length * 8) - 8f, y);
		}
		R.spriteSheet = texture;
	}
}
