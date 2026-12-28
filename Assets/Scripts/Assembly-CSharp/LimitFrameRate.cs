using UnityEngine;

public class LimitFrameRate : MonoBehaviour
{
	public int fps = 60;

	private void Start()
	{
	}

	private void Update()
	{
		Application.targetFrameRate = fps;
	}
}
