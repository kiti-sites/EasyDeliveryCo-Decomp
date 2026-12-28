using UnityEngine;

public class DisableOnPause : MonoBehaviour
{
	public GameObject[] toDisable;

	private void Update()
	{
		if (PauseSystem.paused)
		{
			for (int i = 0; i < toDisable.Length; i++)
			{
				toDisable[i].SetActive(value: false);
			}
		}
		else
		{
			for (int j = 0; j < toDisable.Length; j++)
			{
				toDisable[j].SetActive(value: true);
			}
		}
	}
}
