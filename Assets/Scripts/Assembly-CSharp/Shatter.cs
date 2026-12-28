using UnityEngine;
using UnityEngine.SceneManagement;

public class Shatter : MonoBehaviour
{
	private Rigidbody rb;

	public float threashold = 20f;

	public GameObject toEnable;

	private void Start()
	{
		toEnable.SetActive(value: false);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		Debug.Log("Hit!!!");
		if (collision.relativeVelocity.magnitude > threashold)
		{
			toEnable.SetActive(value: true);
		}
	}
}
