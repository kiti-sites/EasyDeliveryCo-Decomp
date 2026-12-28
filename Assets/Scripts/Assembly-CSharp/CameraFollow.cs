using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	public GameObject target;

	public float followSpeed = 2f;

	private void Start()
	{
	}

	private void Update()
	{
		Quaternion rotation = base.transform.rotation;
		base.transform.LookAt(target.transform);
		Quaternion rotation2 = base.transform.rotation;
		base.transform.rotation = Quaternion.Slerp(rotation, rotation2, Time.deltaTime * followSpeed);
	}
}
