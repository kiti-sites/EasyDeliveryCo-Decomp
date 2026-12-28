using UnityEngine;

public class TiredEffect : MonoBehaviour
{
	private sCharacterInteraction guy;

	private sCharacterController controller;

	private Animator animator;

	private float startingAcceleration;

	public float speedReduction = 2f;

	private void Start()
	{
		guy = Object.FindObjectOfType<sCharacterInteraction>();
		animator = guy.GetComponent<Animator>();
		controller = guy.GetComponent<sCharacterController>();
		startingAcceleration = controller.acceleration;
	}

	private void Update()
	{
		animator.SetBool("Tired", guy.hud.LowEnergy());
		controller.acceleration = startingAcceleration / (guy.hud.LowEnergy() ? speedReduction : 1f);
	}
}
