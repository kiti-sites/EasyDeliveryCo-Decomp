using UnityEngine;

public class Follow : MonoBehaviour
{
	public Transform target;

	public float speed;

	private Vector3 offset;

	public bool fixedY = true;

	private void Start()
	{
		offset = base.transform.position - target.transform.position;
	}

	private void Update()
	{
		float y = base.transform.position.y;
		base.transform.position = Vector3.Lerp(base.transform.position, target.transform.position + offset, Time.deltaTime * speed);
		if (fixedY)
		{
			base.transform.position = new Vector3(base.transform.position.x, y, base.transform.position.z);
		}
	}
}
