using UnityEngine;

public class CheckpointVisual : MonoBehaviour
{
	public float restingSpinVelocity;

	public float spinVelocity = 360f;

	public float hitSpinForce = 360f;

	private Transform icon;

	private void Start()
	{
		icon = base.transform.GetChild(0);
	}

	private void Update()
	{
		spinVelocity = Mathf.Lerp(spinVelocity, restingSpinVelocity, Time.deltaTime);
		icon.Rotate(Vector3.down, spinVelocity * Time.deltaTime);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Car"))
		{
			spinVelocity += hitSpinForce;
		}
	}
}
