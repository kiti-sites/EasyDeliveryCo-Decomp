using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sBirdFeeder : MonoBehaviour
{
	private class Bird
	{
		public Vector2 p;

		public Vector2 v;

		public Seed seed;

		public float h = 16f;

		public float vh = 64f;

		public float peckTimer;

		public bool dead;

		public bool flip;

		public bool spooked;

		public Bird(Vector2 p)
		{
			this.p = p;
		}
	}

	private class Seed
	{
		public Vector2 p;

		public Vector2 v;

		public float h = 16f;

		public float vh = 16f;

		public float vf = 16f;

		public float f = Random.Range(0, 4);

		public Seed(Vector2 pos)
		{
			p = pos;
			v = Random.insideUnitCircle * 32f;
			h = 16f;
		}
	}

	private MiniRenderer R;

	private DesktopDotExe M;

	public Texture spriteSheet;

	private List<Seed> seeds;

	private List<Seed> takenSeeds;

	private List<Bird> birds;

	private Vector2 pmouse;

	private void Start()
	{
		seeds = new List<Seed>();
		takenSeeds = new List<Seed>();
		birds = new List<Bird>();
		for (int i = 0; i < 6; i++)
		{
			seeds.Add(new Seed(new Vector2(170f, 96f)));
		}
	}

	public void FrameUpdate(DesktopDotExe.WindowView view)
	{
		M = view.M;
		R = view.R;
		Rect r = new Rect(view.position * 8f, view.size * 8f);
		Rect r2 = new Rect(r.position + Vector2.one * 16f, r.size - Vector2.one * 32f);
		Texture texture = R.spriteSheet;
		R.spriteSheet = spriteSheet;
		if (birds.Count < seeds.Count / 5)
		{
			birds.Add(NewBird(r));
		}
		if (InRect(M.mouse, r2) && M.mouseButtonDown)
		{
			seeds.Add(new Seed(M.mouse + Vector2.up * (16f - r.y)));
		}
		for (int num = seeds.Count - 1; num >= 0; num--)
		{
			DrawSeed(seeds[num], r.y);
		}
		for (int num2 = takenSeeds.Count - 1; num2 >= 0; num2--)
		{
			DrawSeed(takenSeeds[num2], r.y);
		}
		for (int num3 = birds.Count - 1; num3 >= 0; num3--)
		{
			DrawBird(birds[num3], r);
		}
		R.spriteSheet = texture;
		pmouse = new Vector2(M.mouse.x, M.mouse.y);
	}

	private bool InRect(Vector2 p, Rect r)
	{
		bool num = p.x > r.x && p.x < r.x + r.width;
		bool flag = p.y > r.y && p.y < r.y + r.height;
		return num & flag;
	}

	private void DrawBird(Bird b, Rect r)
	{
		b.vh -= 32f * Time.unscaledDeltaTime;
		if (b.dead)
		{
			b.vh = 16f;
		}
		b.h += b.vh * Time.unscaledDeltaTime;
		if (b.h < 0f)
		{
			b.h = 0f;
		}
		if (!b.dead && !b.spooked)
		{
			b.v = (b.seed.p - b.p).normalized * 48f;
			if (Vector2.Distance(b.p, b.seed.p) <= 4f)
			{
				b.v = Vector2.zero;
			}
		}
		if (b.spooked)
		{
			b.v = (b.seed.p - b.p).normalized * -16f;
			if (b.h == 0f)
			{
				b.spooked = false;
			}
		}
		if ((pmouse - M.mouse).magnitude > 0f && Vector2.Distance(M.mouse - Vector2.up * r.y, b.p) < 32f && !b.spooked)
		{
			b.spooked = true;
			b.vh = 32f;
		}
		b.p += b.v * Time.unscaledDeltaTime;
		if (b.v.x < -0.1f)
		{
			b.flip = true;
		}
		if (b.v.x > 0.1f)
		{
			b.flip = false;
		}
		int num = 0;
		if (b.h > 0f)
		{
			int[] array = new int[2] { 7, 8 };
			num = array[(int)(Time.unscaledTime * 12f) % array.Length];
		}
		else if ((double)b.v.magnitude > 0.1)
		{
			int[] array2 = new int[4] { 2, 3, 4, 5 };
			num = array2[(int)(Time.unscaledTime * 12f) % array2.Length];
		}
		else if (b.peckTimer > 0f)
		{
			b.peckTimer -= Time.unscaledDeltaTime;
			num = 1;
		}
		R.spr(16 + num * 16, 0f, (int)b.p.x - 8, (int)(b.p.y - b.h + r.y - 16f), 16f, 16f, b.flip);
		if (b.dead && Vector2.Distance(b.p, new Vector2(R.width / 2, r.height / 2f)) > 256f)
		{
			birds.Remove(b);
		}
	}

	private IEnumerator DoBird(Bird b)
	{
		while (seeds.Count > 0)
		{
			Seed seed = seeds[Random.Range(0, seeds.Count)];
			seeds.Remove(seed);
			takenSeeds.Add(seed);
			b.seed = seed;
			yield return new WaitUntil(() => Vector2.Distance(b.p, seed.p) < 4f);
			int pecks = Random.Range(2, 6);
			for (int i = 0; i < pecks; i++)
			{
				float time = Random.Range(0.2f, 1f);
				yield return new WaitForSecondsRealtime(time);
				b.peckTimer = 0.1f;
			}
			takenSeeds.Remove(seed);
			yield return new WaitForSecondsRealtime(1f);
		}
		b.dead = true;
		b.v = Random.insideUnitCircle.normalized * 64f;
		b.v.y = 0f - Mathf.Abs(b.v.y);
	}

	private Bird NewBird(Rect r)
	{
		Bird bird = new Bird(Random.insideUnitCircle.normalized * 256f + new Vector2(R.width / 2, r.height / 2f));
		StartCoroutine(DoBird(bird));
		return bird;
	}

	private void DrawSeed(Seed s, float y)
	{
		s.vh -= 64f * Time.unscaledDeltaTime;
		s.h += s.vh * Time.unscaledDeltaTime;
		if (s.h < 0f)
		{
			s.h = 0f;
			s.vh = Mathf.Abs(s.vh * 0.5f);
			s.vf *= 0.5f;
			s.v *= 0.6f;
		}
		s.p += s.v * Time.unscaledDeltaTime;
		s.f += s.vf * Time.unscaledDeltaTime;
		int num = 160 + (int)s.f % 4 * 16;
		R.spr(num, 0f, (int)(s.p.x - 2f), (int)(s.p.y - 2f - s.h + y), 16f, 16f);
	}
}
