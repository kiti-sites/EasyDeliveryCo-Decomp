using UnityEngine;

public class SpriteAnim : MonoBehaviour
{
	public enum AnimType
	{
		Random = 0,
		PingPong = 1,
		Forward = 2
	}

	[HideInInspector]
	public MiniRenderer R;

	public AnimType type;

	public float nextFrameChance;

	public string[] frames;

	public int variants = 1;

	public int variantSpacing = 16;

	private int spry;

	private int[][] fs;

	private int t;

	private int f;

	private void Init(MiniRenderer mr)
	{
		R = mr;
		fs = new int[frames.Length][];
		for (int i = 0; i < frames.Length; i++)
		{
			frames[i].Replace(" ", "");
			string[] array = frames[i].Split(",");
			fs[i] = new int[2];
			fs[i][0] = int.Parse(array[0]);
			fs[i][1] = int.Parse(array[1]);
		}
		spry = Random.Range(0, variants) * variantSpacing;
		nextFrame();
	}

	private void FrameUpdate()
	{
		if (Random.Range(0f, 1f) < nextFrameChance)
		{
			nextFrame();
		}
		R.spr(fs[f][0], fs[f][1] + spry, 0f, 0f, R.width, R.height);
		R.Display();
	}

	private void nextFrame()
	{
		switch (type)
		{
		case AnimType.Random:
			t = Random.Range(0, fs.Length);
			f = t;
			break;
		case AnimType.PingPong:
			t = (t + 1) % (fs.Length * 2);
			f = t;
			if (f >= fs.Length)
			{
				f = fs.Length - (f - fs.Length) - 1;
			}
			break;
		case AnimType.Forward:
			t = (t + 1) % fs.Length;
			f = t;
			break;
		}
	}
}
