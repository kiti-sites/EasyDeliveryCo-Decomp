using UnityEngine;

public class SnowStuck : MonoBehaviour
{
	[SerializeField]
	private float forceScale = 100f;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		Vector3 rhs = base.transform.position - other.transform.position;
		float num = Mathf.Max(0.5f, Vector3.Dot(attachedRigidbody.velocity, rhs));
		attachedRigidbody.velocity = Vector3.Lerp(attachedRigidbody.velocity, Vector3.zero, Time.deltaTime * forceScale * num);
		attachedRigidbody.angularVelocity = Vector3.Lerp(attachedRigidbody.angularVelocity, Vector3.zero, Time.deltaTime * forceScale);
	}
}
