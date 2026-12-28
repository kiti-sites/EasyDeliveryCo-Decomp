using UnityEngine;

public class RotationRounding : MonoBehaviour
{
	public float percision = 3f;

	private Vector3 startAngles;

	private int frameCount;

	private void Start()
	{
		startAngles = base.transform.localEulerAngles;
	}

	private void FixedUpdate()
	{
		frameCount++;
		if (frameCount >= 4)
		{
			frameCount = 0;
			float num = Mathf.Round(base.transform.parent.eulerAngles.x / percision);
			float num2 = Mathf.Round(base.transform.parent.eulerAngles.y / percision);
			float num3 = Mathf.Round(base.transform.parent.eulerAngles.z / percision);
			base.transform.eulerAngles = new Vector3(num * percision, num2 * percision, num3 * percision) + startAngles;
		}
	}
}
