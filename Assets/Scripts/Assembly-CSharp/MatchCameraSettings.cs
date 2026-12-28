using UnityEngine;

public class MatchCameraSettings : MonoBehaviour
{
	public Camera otherCam;

	private Camera cam;

	private void Start()
	{
		cam = GetComponent<Camera>();
	}

	private void Update()
	{
		cam.fieldOfView = otherCam.fieldOfView;
	}
}
