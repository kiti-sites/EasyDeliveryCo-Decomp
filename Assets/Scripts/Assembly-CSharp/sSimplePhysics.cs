using UnityEngine;

public class sSimplePhysics : MonoBehaviour
{
	public float gravity = 1f;

	public Vector3 velocity;

	public float bounce = 0.5f;

	public float friction = 0.5f;

	public float rotationVelocity = 1f;

	private void Start()
	{
	}

	private void Update()
	{
		velocity += Vector3.up * (0f - gravity) / 2f * Time.deltaTime;
		base.transform.position += Time.deltaTime * velocity;
		velocity += Vector3.up * (0f - gravity) / 2f * Time.deltaTime;
		base.transform.Rotate(Vector3.up, rotationVelocity * Time.deltaTime);
		DoCollision();
	}

	private void DoCollision()
	{
		float num = sTerrainHeightSampler.Sample(base.transform.position);
		if (base.transform.position.y - base.transform.localScale.y / 2f < num)
		{
			base.transform.position = new Vector3(base.transform.position.x, num + base.transform.localScale.y / 2f, base.transform.position.z);
			velocity.y = Mathf.Abs(velocity.y) * bounce;
			velocity.x *= friction;
			velocity.z *= friction;
			rotationVelocity *= friction;
		}
	}
}
