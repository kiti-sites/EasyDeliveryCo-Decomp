using System;
using UnityEngine;

public class sCredits : MonoBehaviour
{
	[Serializable]
	public class Credit
	{
		public string[] names;

		public string description;
	}

	public Credit[] credits;

	private MiniRenderer R;

	private DesktopDotExe M;

	public void FrameUpdate(DesktopDotExe.WindowView view)
	{
		M = view.M;
		R = view.R;
		Rect rect = new Rect(view.position * 8f, view.size * 8f);
		rect.y += 16f;
		float num = rect.y;
		for (int i = 0; i < credits.Length; i++)
		{
			float x = rect.x + rect.width / 2f;
			num += DrawCredit(R, i, x, num);
		}
	}

	public float DrawCredit(MiniRenderer R, int index, float x, float y)
	{
		Credit credit = credits[index];
		R.put(credit.description, x - (float)(credit.description.Length * 8) - 8f, y);
		for (int i = 0; i < credit.names.Length; i++)
		{
			R.put(credit.names[i], x, y + (float)(i * 10));
		}
		return credit.names.Length * 10 + 16;
	}
}
