using UnityEngine;

public class TrainPass : MonoBehaviour
{
	public float startX;

	public float startVariation;

	public float endX;

	public float speed;

	private void Start()
	{
		ResetPosition();
	}

	private void Update()
	{
		if (base.transform.position.x > endX)
		{
			ResetPosition();
		}
		base.transform.Translate(speed * Time.deltaTime * Vector3.left);
	}

	private void ResetPosition()
	{
		base.transform.position = new Vector3(startX - Random.Range(0f, startVariation), base.transform.position.y, base.transform.position.z);
	}
}
