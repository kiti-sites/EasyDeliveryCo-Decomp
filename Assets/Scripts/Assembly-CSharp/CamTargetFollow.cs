using UnityEngine;

public class CamTargetFollow : MonoBehaviour
{
	private Vector3 startPosition;

	private Vector3 center;

	private BoxCollider box;

	private sCharacterController guy;

	public bool lockX;

	public bool lockY;

	public bool lockZ;

	private void Start()
	{
		startPosition = base.transform.position;
		box = GetComponent<BoxCollider>();
		center = box.center;
		guy = Object.FindAnyObjectByType<sCharacterController>();
	}

	private void Update()
	{
		Vector3 vector = startPosition;
		Vector3 vector2 = guy.transform.position - center;
		base.transform.position = new Vector3(lockX ? vector.x : vector2.x, lockY ? vector.y : vector2.y, lockZ ? vector.z : vector2.z);
		box.center = startPosition - base.transform.position + center;
	}
}
