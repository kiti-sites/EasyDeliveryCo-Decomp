using UnityEngine;

public class spin : MonoBehaviour
{
	public float speed;

	public float sum;

	private void Start()
	{
		sum = 0f;
	}

	private void Update()
	{
		Vector3 localEulerAngles = base.transform.localEulerAngles;
		localEulerAngles.y += speed * Time.deltaTime;
		sum += speed * Time.deltaTime;
		if (sum >= 360f)
		{
			localEulerAngles.y = 0f;
		}
		base.transform.localEulerAngles = localEulerAngles;
		if (Input.GetMouseButtonDown(0))
		{
			sum = 0f;
		}
	}
}
