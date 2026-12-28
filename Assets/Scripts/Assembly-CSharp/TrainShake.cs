using UnityEngine;

public class TrainShake : MonoBehaviour
{
	private Vector3 startingLocalPosition;

	public float amplitude;

	public float frequency;

	private void Start()
	{
		startingLocalPosition = base.transform.localPosition;
	}

	private void Update()
	{
		float num = Mathf.PerlinNoise1D(Time.time * frequency) * amplitude;
		base.transform.localPosition = startingLocalPosition + Vector3.up * num;
	}
}
