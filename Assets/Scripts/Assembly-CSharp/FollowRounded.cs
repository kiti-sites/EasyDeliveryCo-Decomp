using UnityEngine;

public class FollowRounded : MonoBehaviour
{
	public Transform target;

	public float steps = 0.25f;

	private void Start()
	{
	}

	private void LateUpdate()
	{
		Vector3 position = target.position;
		position.x = Mathf.Round(position.x * (1f / steps)) / (1f / steps);
		position.z = Mathf.Round(position.z * (1f / steps)) / (1f / steps);
		base.transform.position = position;
	}
}
