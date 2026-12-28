using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sBird : MonoBehaviour
{
	public Terrain terrain;

	[SerializeField]
	private List<Transform> pois;

	public float height;

	public sPathFinder navigation;

	public Transform currentPoi;

	private Animator animator;

	[Header("Settings")]
	public float speed = 1f;

	public float flySpeed = 2f;

	public float peckRange = 4f;

	public float fleeRange = 20f;

	public float gravity;

	[Header("Audio")]
	public AudioClip flap;

	public AudioClip[] caw;

	private AudioSource source;

	private float heightVelocity;

	private Vector3 targetPosition;

	public GameObject targetSeed;

	[HideInInspector]
	public bool seedBird;

	private bool paused;

	private Vector3 previousPosition;

	private void Start()
	{
		source = GetComponent<AudioSource>();
		source.pitch = Random.Range(0.9f, 1.1f);
		previousPosition = base.transform.position;
		animator = GetComponent<Animator>();
		if (pois.Count == 0 && navigation != null)
		{
			for (int i = 0; i < navigation.nodes.Length; i++)
			{
				if (i % 3 == 0 && !navigation.destinationNodes.Contains(navigation.nodes[i]))
				{
					pois.Add(navigation.nodes[i].transform);
				}
			}
		}
		currentPoi = pois[Random.Range(0, pois.Count)];
		if (!seedBird)
		{
			targetPosition = currentPoi.position;
			base.transform.position = targetPosition;
		}
		StartCoroutine(Idle());
		StartCoroutine(Flee());
	}

	private void FixedUpdate()
	{
		if (seedBird)
		{
			paused = false;
		}
		if (Vector3.Distance(navigation.car.transform.position, base.transform.position) > 100f && Vector3.Distance(navigation.car.transform.position, currentPoi.transform.position) > 100f && !seedBird)
		{
			if (!paused)
			{
				paused = true;
				StopAllCoroutines();
				Move();
				animator.enabled = false;
				targetPosition = GetNewPeckTarget(1f);
				base.transform.position = targetPosition;
			}
			return;
		}
		if (paused)
		{
			paused = false;
			animator.enabled = true;
			StartCoroutine(Flee());
			StartCoroutine(Idle());
		}
		if (targetSeed != null)
		{
			targetPosition = targetSeed.transform.position;
		}
		Move();
		Animate();
	}

	private IEnumerator Idle()
	{
		targetPosition = GetNewPeckTarget(1f);
		yield return new WaitUntil(AtTarget);
		while (true)
		{
			targetPosition = GetNewPeckTarget(0.2f);
			yield return new WaitUntil(() => height < 0.5f);
			yield return new WaitUntil(AtTarget);
			yield return new WaitForSeconds(Random.Range(0.5f, 2f));
			int timesToPeck = Random.Range(0, 10);
			for (int i = 0; i < timesToPeck; i++)
			{
				animator.SetTrigger("Peck");
				yield return new WaitForSeconds(Random.Range(0.1f, 2f));
			}
			if (targetSeed != null)
			{
				Object.Destroy(targetSeed);
				targetSeed = null;
			}
			yield return new WaitForSeconds(Random.Range(0.1f, 0.5f));
			if (Random.Range(0f, 1f) < 0.1f)
			{
				source.PlayOneShot(caw[Random.Range(0, caw.Length)]);
			}
		}
	}

	private IEnumerator Flee()
	{
		yield return null;
		while (true)
		{
			yield return new WaitUntil(() =>
			{
				bool flag = Vector3.Distance(base.transform.position, navigation.car.transform.position) < 10f;
				return (navigation.car.rb.velocity.magnitude > 2f) & flag;
			});
			source.PlayOneShot(flap, 0.1f);
			StopCoroutine(Idle());
			if (height < 2f)
			{
				heightVelocity = 20f;
			}
			Vector3 onUnitSphere = Random.onUnitSphere;
			onUnitSphere.y = 0f;
			if (seedBird)
			{
				targetPosition = PointOnTerrain(onUnitSphere.normalized * fleeRange);
			}
			else
			{
				targetPosition = PointOnTerrain(onUnitSphere.normalized * fleeRange + currentPoi.position);
			}
			if (Random.Range(0f, 1f) > 0.05f)
			{
				currentPoi = pois[Random.Range(0, pois.Count)];
			}
			yield return new WaitUntil(() => heightVelocity < 0f && height < 3f);
			StartCoroutine(Idle());
		}
	}

	public void Die()
	{
		StopAllCoroutines();
		StartCoroutine(Leave());
	}

	private IEnumerator Leave()
	{
		yield return null;
		targetPosition = PointOnTerrain(base.transform.position + Random.onUnitSphere * 40f);
		heightVelocity = 20f;
		yield return new WaitUntil(AtTarget);
		Object.Destroy(base.gameObject);
	}

	private Vector3 GetNewPeckTarget(float newSpotChance)
	{
		if (seedBird && targetSeed != null)
		{
			return targetSeed.transform.position;
		}
		if (Random.Range(0f, 1f) < newSpotChance)
		{
			Vector3 result = PointOnTerrain(Random.insideUnitSphere * peckRange + currentPoi.position);
			if (Vector3.Distance(PointOnTerrain(base.transform.position), targetPosition) > 4f)
			{
				heightVelocity = 5f;
			}
			return result;
		}
		Vector3 vector = PointOnTerrain(Random.insideUnitSphere * 2f + base.transform.position) - currentPoi.position;
		return currentPoi.position + Vector3.ClampMagnitude(vector, peckRange);
	}

	private bool AtTarget()
	{
		return Vector3.Distance(base.transform.position, targetPosition) < 0.5f;
	}

	private void Move()
	{
		heightVelocity -= 0.5f * gravity * Time.fixedDeltaTime;
		height += Mathf.Clamp(heightVelocity, -5f, 10f) * Time.fixedDeltaTime;
		heightVelocity -= 0.5f * gravity * Time.fixedDeltaTime;
		if (height < 0f)
		{
			height = 0f;
			heightVelocity = 0f;
		}
		if (Vector3.Distance(PointOnTerrain(base.transform.position), targetPosition) > 8f && heightVelocity < 0f && height < 5f)
		{
			heightVelocity = 5f;
		}
		if (!AtTarget())
		{
			Vector3 vector = targetPosition - base.transform.position;
			float num = ((height > 0f) ? flySpeed : speed);
			base.transform.position += Time.deltaTime * num * vector.normalized;
		}
	}

	private void Animate()
	{
		animator.SetBool("Flying", height > 0f);
		base.transform.position = new Vector3(base.transform.position.x, terrain.SampleHeight(base.transform.position) + height, base.transform.position.z);
		Vector3 position = base.transform.position;
		position.y = 0f;
		if (Vector3.Distance(position, previousPosition) > 0.1f)
		{
			Vector3 vector = position - previousPosition;
			base.transform.LookAt(base.transform.position - vector);
			previousPosition = position;
			animator.SetBool("Moving", value: true);
			CancelInvoke("StopHopping");
		}
		else
		{
			Invoke("StopHopping", 0.1f);
		}
	}

	private void StopHopping()
	{
		animator.SetBool("Moving", value: false);
	}

	private Vector3 PointOnTerrain(Vector3 point)
	{
		return new Vector3(point.x, terrain.SampleHeight(point), point.z);
	}
}
