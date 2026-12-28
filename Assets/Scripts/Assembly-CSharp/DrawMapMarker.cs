using UnityEngine;

public class DrawMapMarker : MonoBehaviour
{
	private jobBoard jobs;

	public Vector2 spritePosition;

	public Vector2 spriteSize;

	private void Start()
	{
		jobs = Object.FindObjectOfType<jobBoard>();
	}

	private void Update()
	{
		jobs.NewMapIcon(base.name, base.transform.position, (int)spritePosition.x, (int)spritePosition.y, (int)spriteSize.x, (int)spriteSize.y, 0f, 1f);
	}
}
