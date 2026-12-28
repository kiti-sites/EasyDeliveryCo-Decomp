using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathManager : MonoBehaviour
{
	private sCharacterInteraction guy;

	public bool dying;

	[Space]
	public float deathTime = 4f;

	public float variation;

	[Space]
	public int nextScene;

	[Space]
	public Transform playerSpawn;

	private bool spawn;

	public bool intro;

	private void Start()
	{
		guy = Object.FindObjectOfType<sCharacterInteraction>();
		deathTime += Random.Range(0f - variation, variation);
		if (dying || PlayerPrefs.GetInt("deliveryHasDied", 0) == 1)
		{
			spawn = true;
		}
	}

	private void Update()
	{
		if (spawn)
		{
			spawn = false;
			guy.car.transform.position = base.transform.position;
			guy.car.rb.position = base.transform.position;
			guy.SetActive(a: true);
			guy.GetComponent<sCharacterController>().MoveTo(playerSpawn.position);
			guy.cam.transform.position = playerSpawn.position;
			PlayerPrefs.SetInt("deliveryHasDied", 0);
		}
		if (!dying && (bool)guy && (bool)guy.hud && guy.hud.temperature == 0f)
		{
			dying = true;
			guy.GetComponent<Animator>().SetBool("Dead", value: true);
			guy.GetComponent<sCharacterController>().enabled = false;
		}
		if (dying)
		{
			deathTime -= Time.deltaTime;
		}
		if (deathTime <= 0f)
		{
			deathTime = 100f;
			if (intro)
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
				return;
			}
			SceneManager.LoadScene(nextScene);
			PlayerPrefs.SetInt("deliveryHasDied", 1);
		}
	}
}
