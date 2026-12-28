using UnityEngine;

public class AnimateRotation : MonoBehaviour
{
	public Vector3 axis;

	public float speed;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.Rotate(axis, speed * Time.deltaTime);
	}
}
