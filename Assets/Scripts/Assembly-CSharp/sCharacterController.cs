using UnityEngine;
using UnityEngine.InputSystem;

public class sCharacterController : MonoBehaviour
{
	public float acceleration;

	public float deceleration;

	public float gravity;

	private Vector2 input;

	private Vector3 velocity;

	private CharacterController cc;

	[HideInInspector]
	public Animator animator;

	private void Awake()
	{
		cc = GetComponent<CharacterController>();
		animator = GetComponent<Animator>();
		base.transform.parent = null;
	}

	private void Update()
	{
		input = sInputManager.players[0].playerInput;
		Vector3 vector = Vector3.ClampMagnitude(new Vector3(0f - input.x, 0f, 0f - input.y), 1f);
		Vector3 vector2 = default;
		vector2 += Vector3.down * gravity;
		vector2 += vector * acceleration;
		velocity += vector2 / 2f * Time.deltaTime;
		cc.Move(velocity * Time.deltaTime);
		velocity += vector2 / 2f * Time.deltaTime;
		float num = deceleration;
		if (input.magnitude < 0.1f)
		{
			num *= 4f;
		}
		velocity = Vector3.Lerp(velocity, new Vector3(0f, velocity.y, 0f), Time.deltaTime * num);
		Quaternion rotation = base.transform.rotation;
		if (vector.magnitude > 0.1f)
		{
			base.transform.LookAt(base.transform.position - vector);
		}
		base.transform.rotation = Quaternion.Slerp(rotation, base.transform.rotation, Time.deltaTime * 15f);
		animator.SetBool("Move", vector.magnitude > 0.01f);
	}

	public void MoveTo(Vector3 position)
	{
		cc.enabled = false;
		base.transform.position = position;
		cc.enabled = true;
	}

	public void SetVelocity(Vector3 vel)
	{
		velocity = vel;
	}

	public void SetInput(InputAction.CallbackContext context)
	{
		input = context.ReadValue<Vector2>();
	}

	public void OnControllerColliderHit(ControllerColliderHit hit)
	{
		velocity -= Vector3.Project(velocity, hit.normal);
	}
}
