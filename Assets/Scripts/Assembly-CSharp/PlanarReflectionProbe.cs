using UnityEngine;

public class PlanarReflectionProbe : MonoBehaviour
{
	public Camera gameCamera;

	public Camera reflectionCamera;

	public Transform reflectionPoint;

	public Vector3 offset;

	private void Start()
	{
	}

	private void Update()
	{
		SetCameraTransform();
	}

	private void SetCameraTransform()
	{
		reflectionCamera.transform.parent = null;
		reflectionCamera.transform.SetPositionAndRotation(gameCamera.transform.position, gameCamera.transform.rotation);
		base.transform.position = reflectionPoint.position - offset;
		base.transform.localScale = Vector3.one;
		reflectionCamera.transform.parent = base.transform;
		base.transform.localScale = new Vector3(1f, -1f, 1f);
		reflectionCamera.fieldOfView = gameCamera.fieldOfView;
	}
}
