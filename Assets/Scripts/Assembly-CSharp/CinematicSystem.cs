using UnityEngine;

public class CinematicSystem : MonoBehaviour
{
	[SerializeField]
	private Transform cam;

	[SerializeField]
	private GameObject[] cameraPositions;

	[SerializeField]
	private float duration;

	[SerializeField]
	private float delay;

	private float timer;

	private int index;

	private void Start()
	{
		cameraPositions = GameObject.FindGameObjectsWithTag("Guide");
		for (int i = 0; i < cameraPositions.Length; i++)
		{
			cameraPositions[i].transform.LookAt(cameraPositions[i].transform.parent);
			Renderer component = cameraPositions[i].GetComponent<Renderer>();
			if ((bool)component)
			{
				component.enabled = false;
			}
		}
		SetRandomCamera();
		timer = Time.time + delay;
	}

	private void Update()
	{
		if (Time.time - timer > duration)
		{
			SetRandomCamera();
			timer = Time.time;
		}
	}

	private void SetRandomCamera()
	{
		int num = index;
		do
		{
			index = Random.Range(0, cameraPositions.Length);
		}
		while (index == num);
		cam.transform.parent = cameraPositions[index].transform;
		cam.transform.localPosition = default;
		cam.transform.localRotation = Quaternion.identity;
	}
}
