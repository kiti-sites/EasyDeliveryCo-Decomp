using UnityEngine;

public class Deer : MonoBehaviour
{
	private FlipBookAnimate anim;

	private sCarController car;

	private int state;

	public float direction = 1f;

	public Transform spawnpoints;

	private int frameRate = 6;

	private float frameTimer;

	private float velocity;

	private void Start()
	{
		anim = GetComponentInChildren<FlipBookAnimate>();
		car = Object.FindObjectOfType<sCarController>();
		direction = Random.Range(0, 2) * 2 - 1;
	}

	private void Update()
	{
		Vector3 vector = car.transform.position - base.transform.position;
		base.transform.LookAt(base.transform.position + vector * direction);
		base.transform.position = sTerrainHeightSampler.PointOnTerrain(base.transform.position);
		if (state == 0 && vector.magnitude < 50f)
		{
			state = 1;
		}
		if (state == 1 && vector.magnitude < 40f)
		{
			state = 2;
		}
		if (state == 2 && anim.frame >= 6)
		{
			velocity += Time.deltaTime * 50f;
			velocity = Mathf.Min(velocity, 30f);
			Vector3 vector2 = base.transform.right - vector.normalized * 0.25f;
			base.transform.position += vector2 * Time.deltaTime * velocity;
		}
		else
		{
			velocity = Mathf.Lerp(velocity, 0f, Time.deltaTime);
		}
		Animate();
		if (state == 2 && Vector3.Dot(car.carCamera.transform.forward, -vector) < 0.2f)
		{
			do
			{
				Transform child = spawnpoints.GetChild(Random.Range(0, spawnpoints.childCount));
				base.transform.position = child.position;
			}
			while (Vector3.Distance(base.transform.position, car.transform.position) < 200f);
			base.transform.position += Random.insideUnitSphere * 5f;
			state = 0;
			direction = Random.Range(0, 2) * 2 - 1;
		}
	}

	private void Animate()
	{
		if (Time.time - frameTimer < 1f / (float)frameRate)
		{
			return;
		}
		frameTimer = Time.time;
		if (state == 1)
		{
			frameRate = 6;
			if (anim.frame < 4)
			{
				anim.frame++;
			}
		}
		else if (state == 2)
		{
			frameRate = 12;
			if (anim.frame < 6)
			{
				anim.frame++;
				return;
			}
			anim.frame++;
			if (anim.frame > 11)
			{
				anim.frame = 6;
			}
		}
		else
		{
			frameRate = 6;
			if (anim.frame > 0)
			{
				anim.frame--;
			}
		}
	}
}
