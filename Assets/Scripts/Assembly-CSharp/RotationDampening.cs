using UnityEngine;

public class RotationDampening : MonoBehaviour
{
	public float maxAngle = 10f;

	public AnimationCurve curve;

	private void Start()
	{
	}

	private void Update()
	{
		Vector3 directionWithinLimit = GetDirectionWithinLimit(base.transform.parent.up, Vector3.up, maxAngle);
		float time = Vector3.Angle(directionWithinLimit, base.transform.parent.up) / maxAngle;
		directionWithinLimit = Vector3.Slerp(directionWithinLimit, base.transform.parent.up, curve.Evaluate(time));
		base.transform.LookAt(base.transform.position + base.transform.parent.forward, directionWithinLimit);
	}

	private Vector3 GetDirectionWithinLimit(Vector3 initialDirection, Vector3 targetDirection, float maxAngle)
	{
		float num = Vector3.Angle(initialDirection, targetDirection);
		float t = maxAngle / num;
		return Vector3.Slerp(initialDirection, targetDirection, t);
	}
}
