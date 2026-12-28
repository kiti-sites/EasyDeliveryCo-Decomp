using System.Collections.Generic;
using UnityEngine;

public class MiniRenderer : MonoBehaviour
{
	private struct Spr
	{
		public float sx;

		public float sy;

		public float x;

		public float y;

		public float sw;

		public float sh;

		public float w;

		public float h;

		public bool flip;

		public Texture texture;

		public Spr(float sx, float sy, float x, float y, float sw, float sh, bool flip, float w, float h, Texture texture)
		{
			this = default;
			this.sx = sx;
			this.sy = sy;
			this.x = x;
			this.y = y;
			this.sw = sw;
			this.sh = sh;
			this.flip = flip;
			this.w = w;
			this.h = h;
			this.texture = texture;
		}
	}

	private ScreenSystem screenSystem;

	public Texture spriteSheet;

	[SerializeField]
	private Texture fontSheet;

	[SerializeField]
	public int frameRate = 60;

	[SerializeField]
	public int width = 256;

	[SerializeField]
	public int height = 256;

	[SerializeField]
	private int layers = 10;

	[SerializeField]
	private Color backgroundColor;

	public RenderTexture rt;

	public Material mat;

	private Renderer m_Renderer;

	public string rendererName = "Grass";

	public int rendererCount = 4;

	[HideInInspector]
	public static Dictionary<string, RenderTexture> renderers;

	private int currentLayer;

	private Stack<Spr>[] spr_buffer;

	private void Awake()
	{
		screenSystem = Object.FindObjectOfType<ScreenSystem>();
	}

	private void OnDestroy()
	{
		renderers.Remove(rendererName);
	}

	private void Start()
	{
		if (renderers == null)
		{
			renderers = new Dictionary<string, RenderTexture>();
		}
		rendererName += Random.Range(0, rendererCount - 1);
		bool flag = true;
		if (rt == null)
		{
			flag = false;
			if (!renderers.ContainsKey(rendererName))
			{
				rt = new RenderTexture(width, height, 32);
				rt.filterMode = FilterMode.Point;
				renderers.Add(rendererName, rt);
				flag = true;
			}
			else
			{
				rt = renderers[rendererName];
			}
		}
		if (mat != null)
		{
			mat.SetTexture("_MainTex", rt);
			mat.SetTexture("_AlphaTex", rt);
		}
		else
		{
			m_Renderer = GetComponent<Renderer>();
			m_Renderer.material.SetTexture("_MainTex", rt);
			m_Renderer.material.SetTexture("_AlphaTex", rt);
		}
		if (!flag)
		{
			base.enabled = false;
		}
		if (width == 0)
		{
			width = 256;
		}
		if (height == 0)
		{
			height = 256;
		}
		spr_buffer = new Stack<Spr>[layers];
		for (int i = 0; i < spr_buffer.Length; i++)
		{
			spr_buffer[i] = new Stack<Spr>();
		}
		SendMessage("Init", this);
	}

	private void Update()
	{
		Render();
	}

	private void Render()
	{
		if (base.gameObject.activeInHierarchy)
		{
			RenderTexture.active = rt;
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, width, height, 0f);
			SendMessage("FrameUpdate");
			GL.PopMatrix();
			RenderTexture.active = null;
		}
	}

	public void Display()
	{
		GL.Clear(clearDepth: true, clearColor: true, backgroundColor);
		for (int i = 0; i < spr_buffer.Length; i++)
		{
			Stack<Spr> stack = new Stack<Spr>();
			while (spr_buffer[i].Count > 0)
			{
				stack.Push(spr_buffer[i].Pop());
			}
			while (stack.Count > 0)
			{
				drawSprite(stack.Pop());
			}
		}
	}

	public void lset(int layer)
	{
		currentLayer = layer;
	}

	public int lget()
	{
		return currentLayer;
	}

	public void put(float n, float x, float y)
	{
		put(n.ToString(), x, y);
	}

	public void put(int n, float x, float y)
	{
		put(n.ToString(), x, y);
	}

	public void put(string str, float X, float Y)
	{
		float num = X - 8f;
		float num2 = Y;
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] == '\n')
			{
				num = X - 8f;
				num2 += 8f;
				continue;
			}
			int num3 = str[i] - 32;
			if (num3 < 0 || num3 >= 96)
			{
				break;
			}
			int num4 = num3 % 32 * 8;
			int num5 = num3 / 32 * 8;
			spr(fontSheet, num4, num5, num += 8f, num2, 8f, 8f, flip: false, 8f, 8f);
		}
	}

	public void spr(float sx, float sy, float x, float y)
	{
		spr(spriteSheet, sx, sy, x, y, 16f, 16f, flip: false, 16f, 16f);
	}

	public void spr(float sx, float sy, float x, float y, float sw, float sh)
	{
		spr(spriteSheet, sx, sy, x, y, sw, sh, flip: false, sw, sh);
	}

	public void spr(float sx, float sy, float x, float y, float sw, float sh, bool flip)
	{
		spr(spriteSheet, sx, sy, x, y, sw, sh, flip, sw, sh);
	}

	public void spr(float sx, float sy, float x, float y, float sw, float sh, bool flip, float w, float h)
	{
		spr(spriteSheet, sx, sy, x, y, sw, sh, flip, w, h);
	}

	public void spr(Texture texture, float sx, float sy, float x, float y, float sw, float sh, bool flip, float w, float h)
	{
		spr_buffer[lget()].Push(new Spr(sx, sy, x, y, sw, sh, flip, w, h, texture));
	}

	private void drawSprite(Spr s)
	{
		int num = s.texture.width;
		int num2 = s.texture.height;
		Rect sourceRect = new Rect(s.sx / (float)num, ((float)num2 - s.sy - s.sh) / (float)num2, s.sw / (float)num, s.sh / (float)num2);
		Rect screenRect = new Rect(s.x, s.y, s.w, s.h);
		if (s.flip)
		{
			screenRect = new Rect(s.x + s.sw, s.y, 0f - s.sw, s.sh);
		}
		Graphics.DrawTexture(screenRect, s.texture, sourceRect, 0, 0, 0, 0, null, -1);
	}
}
