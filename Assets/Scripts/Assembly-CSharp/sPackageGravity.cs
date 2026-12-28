using UnityEngine;

public class sPackageGravity : MonoBehaviour
{
	public float downForce = 10f;

	public AnimationCurve forceCurve;

	private Rigidbody rb;

	private Vector3 startingLocalPosition;

	public GameObject breakParticles;

	public Transform target;

	private bool dead;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		startingLocalPosition = base.transform.localPosition;
		if (GetParentRecursive(base.transform).gameObject.layer != LayerMask.NameToLayer("Car"))
		{
			Object.Destroy(this);
			dead = true;
		}
		target = base.transform.parent;
		GetBodyBelow();
	}

	private void Update()
	{
		if (rb == null)
		{
			Object.Destroy(this);
			return;
		}
		_ = (base.transform.localPosition - startingLocalPosition).magnitude;
		_ = 2f;
		if (base.transform.parent != null)
		{
			if (target == null)
			{
				target = base.transform.parent;
			}
			Vector3 vector = target.position - base.transform.position;
			float num = forceCurve.Evaluate(vector.magnitude) * 3f;
			rb.AddForceAtPosition(vector.normalized * num * downForce * Time.deltaTime, base.transform.position);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!dead && collision.gameObject.layer != LayerMask.NameToLayer("Car"))
		{
			if (base.transform.parent.childCount == 1)
			{
				Invoke("Kill", 1.01f);
			}
			else
			{
				Invoke("Kill", 0.1f);
			}
			base.transform.parent = null;
			dead = true;
		}
	}

	private void Kill()
	{
		Object.Instantiate(breakParticles, base.gameObject.transform).GetComponent<AudioSource>().pitch = Random.Range(0.4f, 0.8f);
		base.transform.parent = null;
		Object.Destroy(base.gameObject);
	}

	private void GetBodyBelow()
	{
		if (Physics.Raycast(base.transform.position, -base.transform.up, out var hitInfo, 1f, LayerMask.GetMask("Car")) && hitInfo.transform.CompareTag("Package"))
		{
			target = hitInfo.transform;
		}
	}

	private Transform GetParentRecursive(Transform t)
	{
		if (t.parent == null)
		{
			return t;
		}
		return GetParentRecursive(t.parent);
	}
}
