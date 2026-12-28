using UnityEngine;

public class StateTween : MonoBehaviour
{
	[SerializeField]
	private Transform actor;

	[SerializeField]
	private Transform[] states;

	[Header("Settings")]
	[SerializeField]
	private AnimationCurve curve;

	[SerializeField]
	private float duration = 1f;

	[SerializeField]
	private bool loop;

	private float timer;

	private int currentState;

	private void Start()
	{
		timer = Time.time;
	}

	private void Update()
	{
		if (Time.time - timer > duration)
		{
			if (loop)
			{
				currentState = (currentState + 1) % states.Length;
			}
			timer = Time.time;
		}
		float t = curve.Evaluate((Time.time - timer) / duration);
		Transform transform = states[currentState];
		Transform transform2 = states[(currentState + 1) % states.Length];
		actor.localPosition = Vector3.Lerp(transform.localPosition, transform2.localPosition, t);
		actor.localRotation = Quaternion.Lerp(transform.localRotation, transform2.localRotation, t);
	}
}
