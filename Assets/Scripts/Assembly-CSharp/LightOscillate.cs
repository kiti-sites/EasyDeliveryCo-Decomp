using UnityEngine;

public class LightOscillate : MonoBehaviour
{
	public float frequency;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.up, Time.deltaTime * frequency);
	}
}
