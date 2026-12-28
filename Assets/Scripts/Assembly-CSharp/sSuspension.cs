using UnityEngine;

public class sSuspension : MonoBehaviour
{
	public float spring;

	public float dampen;

	public float offset;

	public Vector3 position;

	public string contactTag;

	public float frictionScale = 1f;

	public float maxCompression = 0.75f;

	public float snowSink = 0.05f;

	private Rigidbody rb;

	private Vector3 homePosition;

	private Vector3 sinkPosition;

	private void Start()
	{
		rb = FindRootParent(base.transform).GetComponentInChildren<Rigidbody>();
		homePosition = base.transform.localPosition;
		sinkPosition = base.transform.localPosition + base.transform.up * snowSink;
	}

	private void FixedUpdate()
	{
		DoSuspention();
	}

	private void DoSuspention()
	{
		Vector3 vector = base.transform.position - base.transform.localPosition.y * rb.transform.up * 1.5f;
		Vector3 vector2 = base.transform.position - vector;
		if (Physics.Raycast(vector, vector2, out var hitInfo, vector2.magnitude, ~LayerMask.GetMask("Car", "Players"), QueryTriggerInteraction.Ignore))
		{
			contactTag = hitInfo.transform.tag;
			position = hitInfo.point;
			Debug.DrawRay(vector, vector2, Color.green);
			base.transform.localPosition = homePosition;
			if (contactTag == "offRoad")
			{
				base.transform.localPosition = sinkPosition;
			}
			float num = Vector3.Dot(base.transform.up, rb.GetPointVelocity(base.transform.position));
			offset = Vector3.Distance(base.transform.position, hitInfo.point);
			float num2 = offset * spring - dampen * num;
			rb.AddForceAtPosition(num2 * base.transform.up * Time.fixedDeltaTime, base.transform.position);
		}
		else
		{
			Debug.DrawRay(vector, vector2, Color.white);
			offset = 0f;
			position = base.transform.position;
		}
		frictionScale = offset / maxCompression;
		float num3 = frictionScale;
		frictionScale = Mathf.Clamp(frictionScale, 0f, 1f);
		if (num3 > 1f)
		{
			frictionScale += (num3 - frictionScale) * 0.1f;
		}
	}

	private Transform FindRootParent(Transform child)
	{
		if ((bool)child.parent)
		{
			return FindRootParent(child.parent);
		}
		return child;
	}
}
