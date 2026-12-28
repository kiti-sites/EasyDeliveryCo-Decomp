using UnityEngine;
using UnityEngine.InputSystem;

public class sCameraController : MonoBehaviour
{
	public sCarController car;

	public Transform target;

	public Transform carTarget;

	public float rotationSpeed = 2f;

	private float startingRotationSpeed;

	public float verticleDampener = 2f;

	public float downwardVerticleLimit = 2f;

	public float upwardVerticleLimit = 2f;

	public float horizontalSpeed = 4f;

	private float horizontalSpeedBackup;

	[HideInInspector]
	public Camera cam;

	private Vector3 camEulerAngles;

	private float camStartingDistance;

	private float fov;

	private float newFov;

	public float camDistance;

	public float velocityScaleDistance = 0.05f;

	public float velocityScaleFOV = 1f;

	public Vector3 targetFacing;

	private Vector3 facing;

	public bool fixedPerspective;

	private float offset;

	public float fixedCameraOffset = 2.5f;

	private float maxFixedCameraOffset;

	private bool cameraObscured;

	private Vector3 camDirection;

	private float targetLookInput;

	private float lookInput;

	public bool firstPerson;

	public Transform firstPersonPivot;

	[HideInInspector]
	public bool firstPersonMode;

	private float firstPersonCrashTimer;

	private void Start()
	{
		targetFacing = base.transform.forward;
		base.transform.parent = base.transform.parent.parent;
		startingRotationSpeed = rotationSpeed;
		cam = GetComponentInChildren<Camera>();
		camEulerAngles = cam.transform.localEulerAngles;
		camStartingDistance = camDistance;
		camDirection = cam.transform.localPosition.normalized;
		fov = cam.fieldOfView;
		horizontalSpeedBackup = horizontalSpeed;
		maxFixedCameraOffset = fixedCameraOffset;
		firstPersonMode = firstPerson;
	}

	private void Update()
	{
		LookInput(sInputManager.players[0].cameraLook);
	}

	private void LateUpdate()
	{
		lookInput = Mathf.Lerp(lookInput, targetLookInput, Time.deltaTime * 4f);
		DoCameraTracking();
		if (!firstPerson || fixedPerspective)
		{
			ObjectAvoidance();
		}
		firstPersonCrashTimer = Mathf.Max(0f, firstPersonCrashTimer - Time.deltaTime);
		if (firstPersonCrashTimer <= 0f && firstPersonMode)
		{
			firstPerson = true;
		}
	}

	private void ObjectAvoidance()
	{
		Vector3 position = base.transform.position;
		Vector3 vector = (cam.transform.position - base.transform.position).normalized * camDistance;
		Debug.DrawRay(position, vector);
		if (cameraObscured = Physics.SphereCast(position, 0.5f, vector, out var hitInfo, vector.magnitude, ~LayerMask.GetMask("Car", "Players")))
		{
			Debug.DrawLine(position, hitInfo.point, Color.blue);
			float num = Mathf.Clamp(Vector3.Distance(position, hitInfo.point) - 0.5f, 1f, camDistance);
			float t = Mathf.Clamp01(num / camDistance);
			fixedCameraOffset = Mathf.Lerp(1f, maxFixedCameraOffset, t);
			cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Mathf.Lerp(100f, newFov, t), Time.deltaTime * 4f);
			cam.transform.localPosition = Vector3.Lerp(cam.transform.localPosition, camDirection * num, Time.deltaTime * 4f);
		}
		else
		{
			fixedCameraOffset = Mathf.Lerp(fixedCameraOffset, maxFixedCameraOffset, Time.deltaTime * 4f);
		}
	}

	private void DoCameraTracking()
	{
		Vector3 vector = target.position + offset * Vector3.up;
		if (firstPerson && !fixedPerspective)
		{
			vector = firstPersonPivot.position;
		}
		Vector3 b = vector;
		b.y = Mathf.Lerp(base.transform.position.y, vector.y, Time.deltaTime * verticleDampener);
		float num = vector.y - b.y;
		float num2 = ((num < 0f) ? downwardVerticleLimit : upwardVerticleLimit);
		if (firstPerson && !fixedPerspective)
		{
			num2 = 0f;
		}
		if (!fixedPerspective && Mathf.Abs(num) > num2)
		{
			b.y = vector.y - num2 * Mathf.Sign(num);
		}
		base.transform.position = Vector3.Lerp(new Vector3(base.transform.position.x, b.y, base.transform.position.z), b, Time.deltaTime * horizontalSpeed);
		Vector3 velocity = car.rb.velocity;
		velocity.y = 0f;
		Vector3 forward = car.transform.forward;
		forward.y = 0f;
		if (!car.Airbourne() && Vector3.Dot(velocity, forward) < 0f)
		{
			velocity -= Vector3.Project(velocity, forward.normalized) * 2f;
		}
		Quaternion rotation = cam.transform.rotation;
		newFov = fov;
		if (velocity.magnitude > 0.5f)
		{
			targetFacing = velocity.normalized;
		}
		if (fixedPerspective)
		{
			targetFacing = -Vector3.forward;
			horizontalSpeed = horizontalSpeedBackup;
			newFov = 50f;
			cam.transform.localEulerAngles = new Vector3(35f, 0f, 0f) + Vector3.up * lookInput * 45f;
			offset = fixedCameraOffset;
		}
		else
		{
			horizontalSpeed = Mathf.Lerp(horizontalSpeed, 1000f, Time.deltaTime * 0.1f);
			if (horizontalSpeed > 30f)
			{
				horizontalSpeed = 1000f;
			}
			cam.transform.localEulerAngles = camEulerAngles + Vector3.up * lookInput * 45f;
			if (Vector3.Distance(carTarget.position, car.transform.position) > 2f)
			{
				targetFacing = (car.transform.position - cam.transform.position).normalized;
			}
			offset = 0f;
		}
		cam.transform.rotation = Quaternion.Lerp(rotation, cam.transform.rotation, Time.deltaTime * 4f);
		rotationSpeed = Mathf.Lerp(rotationSpeed, Mathf.Clamp01(car.rb.velocity.magnitude / 5f) * startingRotationSpeed, Time.deltaTime * 10f);
		if (fixedPerspective)
		{
			rotationSpeed = startingRotationSpeed;
		}
		if (Vector3.Angle(firstPersonPivot.up, Vector3.up) > 60f)
		{
			firstPerson = false;
			firstPersonCrashTimer = 1f;
		}
		car.Airbourne(0.2f);
		if (firstPersonCrashTimer > 0f && Vector3.Angle(facing, firstPersonPivot.forward) > 30f)
		{
			firstPersonCrashTimer = Mathf.Max(firstPersonCrashTimer, 0.1f);
		}
		if (firstPerson && !fixedPerspective)
		{
			targetFacing = firstPersonPivot.forward;
			facing = Vector3.Slerp(facing, targetFacing, Time.deltaTime * 8f);
			facing = GetDirectionWithinLimit(firstPersonPivot.forward, facing, 30f);
			Vector3 directionWithinLimit = GetDirectionWithinLimit(firstPersonPivot.up, Vector3.up, 10f);
			base.transform.LookAt(base.transform.position + facing, directionWithinLimit);
			newFov = 90f;
		}
		else
		{
			facing = Vector3.Slerp(facing, targetFacing, Time.deltaTime * rotationSpeed);
			base.transform.LookAt(base.transform.position + facing);
		}
		cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, newFov + velocity.magnitude * velocityScaleFOV, Time.deltaTime * 4f);
		if (!cameraObscured || (firstPerson && !fixedPerspective))
		{
			Vector3 b2 = camDirection * (camDistance + velocity.magnitude * velocityScaleDistance);
			if (firstPerson && !fixedPerspective)
			{
				b2 = Vector3.zero;
			}
			cam.transform.localPosition = Vector3.Lerp(cam.transform.localPosition, b2, Time.deltaTime * 4f);
		}
	}

	public void ClampRotation()
	{
		Vector3 localEulerAngles = base.transform.localEulerAngles;
		localEulerAngles.x = (localEulerAngles.x + 180f) % 360f - 180f;
		localEulerAngles.x = ClampEuler(localEulerAngles.x, -10f, 10f);
		localEulerAngles.z = ClampEuler(localEulerAngles.z, -10f, 10f);
		localEulerAngles.y = ClampEuler(localEulerAngles.y, -45f, 45f);
		base.transform.localEulerAngles = localEulerAngles;
	}

	public void ResetFacing()
	{
		facing = (car.transform.forward - car.transform.up).normalized;
	}

	private Vector3 GetDirectionWithinLimit(Vector3 initialDirection, Vector3 targetDirection, float maxAngle)
	{
		float num = Vector3.Angle(initialDirection, targetDirection);
		float t = maxAngle / num;
		return Vector3.Slerp(initialDirection, targetDirection, t);
	}

	private float ClampEuler(float a, float min, float max)
	{
		return Mathf.Clamp((a + 180f) % 360f - 180f, min, max);
	}

	public void LookInput(InputAction.CallbackContext context)
	{
		LookInput(context.ReadValue<float>());
	}

	public void LookInput(float input)
	{
		targetLookInput = input;
	}
}
