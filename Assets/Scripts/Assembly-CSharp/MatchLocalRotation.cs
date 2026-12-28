using UnityEngine;

public class MatchLocalRotation : MonoBehaviour
{
	public Transform target;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.localEulerAngles = target.localEulerAngles;
	}
}
