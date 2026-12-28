using UnityEngine;

public class ResetVolume : MonoBehaviour
{
	public sPathFinder navigation;

	private bool canReset = true;

	private void OnTriggerEnter(Collider other)
	{
		if (canReset && other.gameObject.layer == LayerMask.NameToLayer("Car") && !(other.gameObject.GetComponent<SpringJoint>() != null))
		{
			sCarController carController = GetCarController(other.transform);
			if (!(carController == null))
			{
				carController.navigation.ResetCar();
				canReset = false;
				Invoke("RestCanReset", 1f);
			}
		}
	}

	private void RestCanReset()
	{
		canReset = true;
	}

	private sCarController GetCarController(Transform t)
	{
		if (t == null)
		{
			return null;
		}
		sCarController component = t.GetComponent<sCarController>();
		if (component == null)
		{
			return GetCarController(t.parent);
		}
		return component;
	}
}
