using System.Collections.Generic;
using UnityEngine;

public class InteractionPoint : MonoBehaviour
{
	public GameObject listener;

	public string callback;

	public string displayUpdateCallback;

	public bool ignoreItems;

	public List<int> validItemInteractions;

	public Rect icon;

	public bool useIcon;

	public void DoAction()
	{
		listener.SendMessage(callback);
	}

	public void DoAction(int itemInteraction)
	{
		listener.SendMessage(callback, itemInteraction);
	}

	public void UpdateDisplay()
	{
		if (displayUpdateCallback != null)
		{
			listener.SendMessage(displayUpdateCallback);
		}
	}
}
