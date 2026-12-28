using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sGoals : MonoBehaviour
{
	public class Particle
	{
		public Vector2 p;

		public Vector2 v;

		public Particle(Vector2 pos)
		{
			p = pos;
			v = UnityEngine.Random.insideUnitCircle * 64f;
		}
	}

	[Serializable]
	public class Goal
	{
		public string name;

		public string description;

		[Space]
		public Vector2 icon;

		public bool visible;

		public bool complete;

		[Space]
		public Transform[] items;

		public bool useChildren;

		public bool inverse;
	}

	private DesktopDotExe M;

	private MiniRenderer R;

	private DesktopDotExe.WindowView view;

	public Goal[] goals;

	private Goal hoveredGoal;

	public Goal selectedGoal;

	private int size = 48;

	private List<Particle> particles;

	private void Start()
	{
		particles = new List<Particle>();
		StartCoroutine(CheckProgress());
		selectedGoal = goals[0];
	}

	private void Update()
	{
	}

	public void FrameUpdate(DesktopDotExe.WindowView view)
	{
		M = view.M;
		R = view.R;
		this.view = view;
		Rect rect = new Rect(view.position * 8f, view.size * 8f);
		rect.position += new Vector2(8f, 8f);
		hoveredGoal = null;
		List<Goal> list = new List<Goal>();
		List<Goal> list2 = new List<Goal>();
		List<Goal> list3 = new List<Goal>();
		Goal[] array = goals;
		foreach (Goal goal in array)
		{
			if (goal.visible)
			{
				list.Add(goal);
			}
		}
		foreach (Goal item in list)
		{
			if (item.complete)
			{
				list3.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		if (M.mouseButtonDown)
		{
			selectedGoal = null;
		}
		float y = rect.y;
		y = Shelf("in progress", list2, rect.x, y, rect.width);
		Shelf("complete", list3, rect.x, y, rect.width);
		Goal goal2 = selectedGoal;
		if (hoveredGoal != null)
		{
			goal2 = hoveredGoal;
		}
		if (goal2 != null)
		{
			float num = rect.width / 8f - 2f;
			M.drawBox(rect.x / 8f, (rect.y + rect.height) / 8f - 8f, num, 6f, hasTop: false, goal2.name);
			string s = FormatLine(goal2.description, num - 2f);
			M.put(s, rect.x / 8f + 1f, (rect.y + rect.height) / 8f - 7f);
		}
		for (int num2 = particles.Count - 1; num2 >= 0; num2--)
		{
			DrawParticle(particles, particles[num2]);
		}
	}

	private float Shelf(string title, List<Goal> goals, float x, float y, float w)
	{
		for (int i = 0; (float)i < w / 8f - 1f; i++)
		{
			R.spr(8f, 0f, x + (float)(i * 8), y, 8f, 8f);
		}
		R.put(title, x + 8f, y);
		for (int j = 0; j < goals.Count; j++)
		{
			Vector2 p = new Vector2(j % (int)(w / (float)size) * size, j / (int)(w / (float)size) * size);
			p += new Vector2(x, y + 8f);
			DrawGoal(goals[j], p);
		}
		return y + 8f + (float)((goals.Count - 1) / (int)(w / (float)size) * size) + (float)size;
	}

	private void DrawGoal(Goal goal, Vector2 p)
	{
		M.drawBox(p.x / 8f, p.y / 8f, size / 8 - 1, size / 8 - 1);
		if (selectedGoal == goal)
		{
			R.spr(192f, 32f, p.x + (float)(size / 2) - 16f, p.y + (float)(size / 2) - 20f, 32f, 32f);
		}
		R.spr(goal.icon.x, goal.icon.y, p.x + (float)(size / 2) - 8f, p.y + (float)(size / 2) - 12f, 16f, 16f);
		float progress = GetProgress(goal, out var count, out var total);
		if (!goal.complete && progress == 1f)
		{
			R.spr(80f, 120f, p.x + (float)(size / 2) + 8f - 4f, p.y + (float)(size / 2) - 12f - 4f, 8f, 8f);
		}
		string text = count + "/" + total;
		R.put(text, p.x + (float)(size / 2) - (float)(text.Length * 4), p.y + (float)(size / 2) + 9f);
		if (!M.MouseOver((int)p.x, (int)p.y, size, size))
		{
			return;
		}
		M.mouseIcon = 128;
		if (M.mouseButton)
		{
			M.mouseIcon = 160;
		}
		hoveredGoal = goal;
		if (M.mouseButtonDown)
		{
			selectedGoal = goal;
		}
		if (M.mouseButtonUp && !goal.complete && progress == 1f)
		{
			goal.complete = true;
			view.PlaySound();
			for (int i = 0; i < 30; i++)
			{
				particles.Add(new Particle(new Vector2(p.x + (float)(size / 2) - 8f, p.y + (float)(size / 2) - 8f - 4f)));
			}
		}
	}

	private float GetProgress(Goal goal, out int count, out int total)
	{
		List<Transform> list = new List<Transform>(goal.items);
		if (goal.useChildren)
		{
			list = new List<Transform>();
			Transform[] items = goal.items;
			foreach (Transform transform in items)
			{
				for (int j = 0; j < transform.childCount; j++)
				{
					list.Add(transform.GetChild(j));
				}
			}
		}
		count = 0;
		total = list.Count;
		foreach (Transform item in list)
		{
			if (item.gameObject.activeInHierarchy == !goal.inverse)
			{
				count++;
			}
		}
		return Mathf.Clamp01(count / total);
	}

	private IEnumerator CheckProgress()
	{
		yield return null;
		for (int i = 0; i < goals.Length; i++)
		{
			if (GetProgress(goals[i], out var _, out var _) == 1f)
			{
				goals[i].complete = true;
			}
		}
	}

	public string FormatLine(string input, float w)
	{
		string[] array = input.Split(" ");
		string text = array[0];
		string text2 = "";
		for (int i = 1; i < array.Length; i++)
		{
			if ((float)(text.Length + array[i].Length) <= w)
			{
				text = text + " " + array[i];
				continue;
			}
			text2 = text2 + "\n" + text;
			text = array[i];
		}
		return text2 + "\n" + text;
	}

	private void DrawParticle(List<Particle> ps, Particle p)
	{
		p.v += new Vector2(0f, 128f) * Time.unscaledDeltaTime;
		p.p += p.v * Time.unscaledDeltaTime;
		int num = (int)(Time.unscaledTime * 8f) % 4;
		Vector2[] array = new Vector2[4]
		{
			new Vector2(80f, 112f),
			new Vector2(84f, 112f),
			new Vector2(80f, 116f),
			new Vector2(84f, 116f)
		};
		R.spr(array[num].x, array[num].y, p.p.x - 4f, p.p.y - 4f, 4f, 4f, flip: false, 8f, 8f);
		if (p.p.y > (float)(R.height + 8))
		{
			ps.Remove(p);
		}
	}
}
