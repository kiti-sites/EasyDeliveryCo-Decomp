using UnityEngine;

public class CarDrift : MonoBehaviour
{
	public sCarController car;

	private float timer;

	private float direction = 1f;

	private float targetDirection = 1f;

	private void Start()
	{
		timer = Time.time;
	}

	private void Update()
	{
		if (Time.time - timer > 10f)
		{
			timer = Time.time;
			targetDirection *= -1f;
		}
		direction = Mathf.Lerp(direction, targetDirection, Time.deltaTime * 4f);
		car.SetInput(new Vector2(direction, 1f));
	}
}
