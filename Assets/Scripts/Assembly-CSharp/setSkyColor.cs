using UnityEngine;

public class setSkyColor : MonoBehaviour
{
	private Camera cam;

	private ReflectionProbe probe;

	private void Start()
	{
		cam = GetComponent<Camera>();
	}

	private void Update()
	{
		if ((bool)cam)
		{
			cam.backgroundColor = RenderSettings.fogColor;
		}
	}
}
