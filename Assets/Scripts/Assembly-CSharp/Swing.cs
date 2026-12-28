using UnityEngine;

public class Swing : MonoBehaviour
{
	private Vector3 follower;

	private Vector3 velocity;

	private Vector3 pPosition;

	private Vector3 pVelocity;

	public float spring;

	public float dampen;

	private AudioSource source;

	private bool canSqueak = true;

	public GameObject visual;

	private void Start()
	{
		follower = Vector3.zero;
		source = GetComponent<AudioSource>();
	}

	private void FixedUpdate()
	{
		Vector3 vector = base.transform.position - pPosition;
		pPosition = base.transform.position;
		Vector3 vector2 = vector - pVelocity;
		velocity += spring * Time.fixedDeltaTime * Vector3.down;
		velocity += -vector2 * 2f;
		if (follower.magnitude > 1f)
		{
			velocity -= Vector3.Project(velocity, -follower.normalized);
		}
		follower = Vector3.ClampMagnitude(follower, 1f);
		velocity *= dampen;
		follower += velocity * Time.fixedDeltaTime;
		Vector3 vector3 = -follower;
		Quaternion rotation = Quaternion.FromToRotation(Vector3.up, vector3.normalized);
		base.transform.rotation = rotation;
		base.transform.GetChild(0).localEulerAngles = Vector3.up * Vector3.SignedAngle(Vector3.forward, base.transform.parent.forward, Vector3.up);
		float magnitude = new Vector2(follower.x, follower.z).magnitude;
		if ((magnitude < 0.01f || vector2.magnitude > 0.2f) && canSqueak)
		{
			canSqueak = false;
			float num = Mathf.Clamp01(velocity.magnitude / 3f);
			source.pitch = 1f + num * 0.2f;
			if (!source.isPlaying)
			{
				source.PlayOneShot(source.clip, num);
			}
		}
		if (magnitude >= 0.01f && vector2.magnitude < 0.2f)
		{
			canSqueak = true;
		}
		if (visual != null)
		{
			visual.transform.position = follower + base.transform.position;
		}
	}
}
