using UnityEngine;

public class InteriorInteraction : MonoBehaviour
{
	public Transform steeringWheel;

	public Transform hand;

	public Transform handRest;

	private Transform handPivot;

	private Vector3[] handRestLocalPositions;

	private sCarController car;

	private void Start()
	{
		handPivot = new GameObject("Hand Pivot").transform;
		handPivot.parent = steeringWheel;
		handPivot.position = hand.position;
		hand.parent = base.transform;
		car = GetComponentInParent<sCarController>();
		handRestLocalPositions = new Vector3[2];
		handRestLocalPositions[0] = handRest.localPosition;
		handRestLocalPositions[1] = new Vector3(0.2f, handRest.localPosition.y, 0.35f);
	}

	private void Update()
	{
		AnimateSteeringWheel();
	}

	private void AnimateSteeringWheel()
	{
		float num = car.steeringCurve.Evaluate(Mathf.Abs(car.input.x)) * Mathf.Sign(car.input.x) * 420f;
		steeringWheel.localEulerAngles = Vector3.up * num;
		float t = Mathf.Clamp01((Mathf.Abs(num) - 30f) / 60f);
		handRest.localPosition = handRestLocalPositions[(!(num < 0f)) ? 1u : 0u];
		hand.transform.position = Vector3.Lerp(handPivot.position, handRest.position, t);
	}
}
