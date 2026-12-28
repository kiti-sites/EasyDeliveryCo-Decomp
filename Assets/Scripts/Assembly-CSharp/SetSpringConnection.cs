using UnityEngine;

public class SetSpringConnection : MonoBehaviour
{
	public SpringJoint[] joints;

	public SpringJoint joint;

	private sCarController car;

	private void Start()
	{
		car = GetParentInHierarchy(base.transform).GetComponentInChildren<sCarController>();
		if (car == null)
		{
			base.enabled = false;
			return;
		}
		joint = GetComponent<SpringJoint>();
		if ((bool)joint && joint.connectedBody == null)
		{
			joint.connectedBody = car.rb;
			Rigidbody component = GetComponent<Rigidbody>();
			if ((bool)component)
			{
				component.centerOfMass = new Vector3(0f, -0.1f, 0f);
			}
		}
		for (int i = 0; i < joints.Length; i++)
		{
			if (joints[i].connectedBody == null)
			{
				joints[i].connectedBody = car.rb;
			}
		}
	}

	private Transform GetParentInHierarchy(Transform t)
	{
		if ((bool)t.parent)
		{
			return GetParentInHierarchy(t.parent);
		}
		return t;
	}

	private void Update()
	{
		if (joint == null && base.transform.localPosition.magnitude > 3f)
		{
			base.transform.parent = null;
			Object.Destroy(base.gameObject, 2f);
			Object.Destroy(this);
		}
		Vector3 vector = base.transform.position - (car.transform.position - car.transform.up / 2f);
		if (Vector3.Dot(car.transform.up, vector.normalized) < 0f)
		{
			Object.Destroy(joint);
		}
	}
}
