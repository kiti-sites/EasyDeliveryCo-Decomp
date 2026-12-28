using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class sCarController : MonoBehaviour
{
	[Serializable]
	public class Wheel
	{
		public sSuspension suspention;

		public Transform view;

		[HideInInspector]
		public ParticleSystem dustParticles;

		[HideInInspector]
		public ParticleSystem skidParticles;

		[HideInInspector]
		public ParticleSystem snowTireParticles;

		[HideInInspector]
		public ParticleSystem snowSkidParticles;

		[HideInInspector]
		public float viewRotationVelocity;

		public bool steering;

		public bool drive;

		public float currentFriction;

		public float slide;

		[Space]
		public float maxFrictionForce = 500f;

		public float speedScale;

		public AnimationCurve frictionCurve;
	}

	[Serializable]
	public class Material
	{
		public string name;

		public float drivePowerScale = 1f;

		public float frictionScale = 1f;

		public float speedLimitScale = 1f;

		public bool enforceSpeedLimit;
	}

	[HideInInspector]
	public Rigidbody rb;

	public Vector3 centerOfMass;

	public Transform centerOfMassVisual;

	public float wheelOffset = 0.5f;

	public Transform payloadPivot;

	[Header("Dust")]
	public Color dirtColor;

	public Color smokeColor;

	[Header("Wheels")]
	public Wheel[] wheels;

	[Header("Materials")]
	public Material[] materials;

	[Space]
	public float maxDrivePower = 600f;

	public float maxSpeed = 100f;

	public float drivePowerScale = 1f;

	public float speedLimitForce;

	[Space]
	public float downForce;

	public AnimationCurve powerCurve;

	public float tireSpinThreashold;

	public float decelerationForce;

	[Space]
	public float steeringAngle = 45f;

	public AnimationCurve steeringCurve;

	public AnimationCurve throttleCurve;

	public float steeringSensetivity;

	public Vector2 input;

	private Vector2 targetInput;

	private bool breaking;

	private float drag;

	private float angularDrag;

	private bool guyActive;

	public Camera carCamera;

	[HideInInspector]
	public sPathFinder navigation;

	[HideInInspector]
	public Headlights headlights;

	[HideInInspector]
	public float airTime;

	private float freezeTimer;

	public int player;

	public bool GuyActive
	{
		get
		{
			return guyActive;
		}
		set
		{
			guyActive = value;
		}
	}

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		rb.centerOfMass = new Vector3(0f, -0.6f, 0f);
		for (int i = 0; i < wheels.Length; i++)
		{
			ParticleSystem[] componentsInChildren = wheels[i].view.GetComponentsInChildren<ParticleSystem>();
			wheels[i].dustParticles = componentsInChildren[0];
			wheels[i].skidParticles = componentsInChildren[1];
			wheels[i].snowSkidParticles = componentsInChildren[2];
			wheels[i].snowTireParticles = ((componentsInChildren.Length > 3) ? componentsInChildren[3] : null);
		}
		drag = rb.drag;
		angularDrag = rb.angularDrag;
		headlights = GetComponentInChildren<Headlights>();
		steeringSensetivity = PlayerPrefs.GetFloat("SteeringSensitivity", 0.5f);
	}

	private void Update()
	{
		if (player >= 0)
		{
			SetInput(sInputManager.players[player].driveInput);
			if (sInputManager.players[player].backPressed)
			{
				SetBreaking(b: true);
			}
			if (sInputManager.players[player].backReleased)
			{
				SetBreaking(b: false);
			}
		}
		if (!PauseSystem.paused)
		{
			float num = Mathf.Max(1f, 6f * steeringSensetivity);
			input.x = Mathf.Lerp(input.x, targetInput.x, Time.deltaTime * (((double)Mathf.Abs(targetInput.x) < 0.01) ? 10f : num));
			input.y = targetInput.y;
			Move();
			if (Airbourne())
			{
				airTime += Time.deltaTime;
			}
			else
			{
				airTime = 0f;
			}
			centerOfMassVisual.localPosition = rb.centerOfMass;
		}
	}

	public void InvokeFlipCar(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			Invoke("FlipCar", 0.1f);
		}
	}

	public void FlipCar()
	{
		Vector3 forward = base.transform.forward;
		forward.y = 0f;
		ResetFreeze();
		base.transform.rotation = Quaternion.identity;
		float num = Vector3.SignedAngle(forward, base.transform.forward, base.transform.up);
		base.transform.eulerAngles = new Vector3(0f, 0f - num, 0f);
		base.transform.position += Vector3.up * 2f;
		rb.rotation = base.transform.rotation;
		rb.position = base.transform.position;
		rb.angularVelocity = default;
		rb.velocity = default;
	}

	public void SetInput(InputAction.CallbackContext context)
	{
		SetInput(context.ReadValue<Vector2>());
	}

	public void SetInput(Vector2 input)
	{
		targetInput = input;
		targetInput.x = steeringCurve.Evaluate(Mathf.Abs(targetInput.x)) * Mathf.Sign(targetInput.x);
		targetInput.y = throttleCurve.Evaluate(Mathf.Abs(targetInput.y)) * Mathf.Sign(targetInput.y);
	}

	public void SetBreak(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			SetBreaking(b: true);
		}
		if (context.canceled)
		{
			SetBreaking(b: false);
		}
	}

	public void SetBreaking(bool b)
	{
		breaking = b;
		headlights.Break(b);
	}

	private void Move()
	{
		if (guyActive)
		{
			input = Vector2.zero;
			SetBreaking(b: true);
		}
		Vector3 dir = Quaternion.AngleAxis(GetSteeringAngle(), base.transform.up) * base.transform.forward;
		Debug.DrawRay(base.transform.position + base.transform.forward, dir);
		if (!Airbourne())
		{
			rb.centerOfMass = Vector3.Lerp(new Vector3(0f, -0.2f, 0f), centerOfMass, Mathf.Clamp01(rb.velocity.magnitude / 10f));
			rb.AddForce(Time.deltaTime * Mathf.Lerp(0f, downForce, rb.velocity.magnitude / maxSpeed) * -base.transform.up);
		}
		else
		{
			rb.centerOfMass = new Vector3(0f, -0.1f, 0f);
			rb.AddTorque(Time.deltaTime * base.transform.right * (0f - input.y) * 100f);
			rb.AddTorque(Time.deltaTime * base.transform.up * input.x * 100f);
		}
		if (rb.velocity.magnitude < 2f)
		{
			rb.centerOfMass = Vector3.Lerp(centerOfMass, new Vector3(0f, -0.2f, 0f), Mathf.Max(input.y));
		}
		float num = 0f;
		for (int i = 0; i < wheels.Length; i++)
		{
			DoWheelPhysics(wheels[i]);
			UpdateWheelView(wheels[i]);
			if (i > 1)
			{
				num += wheels[i].currentFriction / wheels[i].maxFrictionForce;
			}
		}
		Vector3 velocity = rb.velocity;
		velocity.y = 0f;
		if (Mathf.Abs(input.y) < 0.01f && velocity.magnitude < 1f)
		{
			float t = (1f - velocity.magnitude) * 1000f * Time.deltaTime;
			if ((double)velocity.magnitude < 0.01)
			{
				t = 1f;
			}
			if (!rb.isKinematic)
			{
				rb.velocity = Vector3.Lerp(rb.velocity, new Vector3(0f, rb.velocity.y, 0f), t);
			}
		}
		if (Mathf.Abs(input.y) < 0.01f && Vector3.Dot(Vector3.up, base.transform.up) > 0.5f && (double)rb.velocity.magnitude < 0.1)
		{
			freezeTimer += Time.deltaTime;
			if (freezeTimer > 2f)
			{
				rb.isKinematic = true;
			}
		}
		else
		{
			freezeTimer = 0f;
			rb.isKinematic = false;
		}
	}

	public void ResetFreeze()
	{
		freezeTimer = 0f;
		rb.isKinematic = false;
	}

	private float GetSteeringAngle()
	{
		return steeringAngle * input.x;
	}

	private void DoWheelPhysics(Wheel wheel)
	{
		Vector3 vector = Quaternion.AngleAxis(GetSteeringAngle(), base.transform.up) * base.transform.forward;
		Vector3 vector2 = (wheel.steering ? vector : base.transform.forward);
		if (!GetIsGrounded(wheel.suspention))
		{
			ParticleSystem.EmissionModule emission = wheel.dustParticles.emission;
			emission.rateOverDistance = 0f;
			ParticleSystem.MainModule main = wheel.skidParticles.main;
			main.startColor = Color.clear;
			ParticleSystem.EmissionModule emission2 = wheel.snowSkidParticles.emission;
			emission2.rateOverDistance = 0f;
			if ((bool)wheel.snowTireParticles)
			{
				ParticleSystem.EmissionModule emission3 = wheel.snowTireParticles.emission;
				emission3.rateOverDistance = 0f;
			}
			wheel.slide = 0f;
			return;
		}
		Vector3 pointVelocity = rb.GetPointVelocity(wheel.suspention.position);
		int materialIndex = GetMaterialIndex(wheel);
		Material material = materials[materialIndex];
		float num = powerCurve.Evaluate(pointVelocity.magnitude / maxSpeed) * maxDrivePower * material.drivePowerScale * drivePowerScale;
		if (input.y < 0f)
		{
			num *= 0.5f;
		}
		if (wheel.drive)
		{
			rb.AddForceAtPosition(num * input.y * Time.deltaTime * vector2, wheel.suspention.position);
		}
		ApplyFriction(wheel);
		if (material.enforceSpeedLimit)
		{
			float num2 = Mathf.Max(0f, (pointVelocity.magnitude / maxSpeed - material.speedLimitScale) / (1f - material.speedLimitScale));
			Vector3 force = num2 * speedLimitForce * Time.deltaTime * pointVelocity.normalized;
			wheel.slide = Mathf.Max(wheel.slide, num2 * 20f);
			rb.AddForceAtPosition(force, wheel.suspention.position);
		}
		float num3 = 1f;
		Vector3 rhs = base.transform.forward * input.y;
		float num4 = 0f - Mathf.Min(Vector3.Dot(pointVelocity.normalized, rhs), 0f);
		num3 += num4 * 3f;
		if (breaking && Mathf.Abs(input.y) > 0.1f)
		{
			num3 = 0.5f;
		}
		else if (breaking)
		{
			num3 = 10f;
			if (!wheel.steering)
			{
				num3 = 2f;
			}
		}
		Vector3 force2 = decelerationForce * num3 * Time.deltaTime * Vector3.Project(pointVelocity, base.transform.forward);
		if (Mathf.Abs(input.y) < 0.01f || breaking || num4 > 0f)
		{
			rb.AddForceAtPosition(force2, wheel.suspention.position);
		}
	}

	private void ApplyFriction(Wheel wheel)
	{
		Vector3 vector = Quaternion.AngleAxis(GetSteeringAngle(), base.transform.up) * base.transform.forward;
		Vector3 onNormal = (wheel.steering ? vector : base.transform.forward);
		Vector3 position = wheel.suspention.position;
		Vector3 pointVelocity = rb.GetPointVelocity(position);
		int materialIndex = GetMaterialIndex(wheel);
		Material material = materials[materialIndex];
		Vector3 vector2 = Vector3.Project(pointVelocity, onNormal);
		Vector3 vector3 = pointVelocity - vector2;
		float num = vector3.magnitude;
		float num2 = 0f;
		if (wheel.drive)
		{
			num2 = Mathf.Abs(input.y) * tireSpinThreashold * drivePowerScale;
			num += Mathf.Max(0f, num2 - vector2.magnitude);
		}
		float num3 = wheel.frictionCurve.Evaluate(num / wheel.speedScale) * wheel.maxFrictionForce * material.frictionScale;
		num3 *= wheel.suspention.frictionScale;
		if (breaking && Mathf.Abs(input.y) > 0.1f)
		{
			num3 *= 0.25f;
		}
		else if (breaking)
		{
			num3 *= 0.5f;
		}
		wheel.currentFriction = num3;
		rb.AddForceAtPosition(Time.deltaTime * wheel.currentFriction * -vector3, position);
		Debug.DrawRay(position, -vector3, Color.red);
		ParticleSystem.EmissionModule emission = wheel.dustParticles.emission;
		ParticleSystem.MainModule main = wheel.dustParticles.main;
		ParticleSystem.MainModule main2 = wheel.skidParticles.main;
		ParticleSystem.EmissionModule emission2 = wheel.snowSkidParticles.emission;
		ParticleSystem.MainModule main3 = wheel.snowSkidParticles.main;
		float num4 = Vector3.SignedAngle(wheel.view.forward, pointVelocity, wheel.view.up);
		wheel.snowSkidParticles.transform.parent.parent.localEulerAngles = Vector3.up * num4;
		float num5 = 0.5f;
		float num6 = 0.1f;
		float num7 = Mathf.Abs(Vector3.Dot(pointVelocity.normalized, vector3.normalized));
		if (breaking)
		{
			num7 = 1f;
		}
		if (wheel.suspention.contactTag == "offRoad")
		{
			main.startColor = dirtColor;
			num6 = 1f;
		}
		else
		{
			main.startColor = smokeColor;
			num5 = 0.25f;
		}
		GetIsGrounded(wheel.suspention, out var hit, out var alignment);
		float num8 = Mathf.Max(0f, Vector3.Dot(Vector3.up, hit.normal)) * alignment * alignment;
		float num9 = Mathf.Max(0f, num7 * num5 + Mathf.Max(0f, num2 - vector2.magnitude) / 2f + 2f);
		emission.rateOverDistance = num9 * alignment * wheel.suspention.frictionScale;
		emission2.rateOverTime = 0f;
		emission2.rateOverDistance = num6 * num7 * 50f * Mathf.Clamp01(pointVelocity.magnitude - 0.2f) * wheel.suspention.frictionScale / 2f;
		main3.startSpeed = Mathf.Min(pointVelocity.magnitude, 10f) / 2f;
		num7 = num7 * 10f * Mathf.Min(pointVelocity.magnitude, 1f);
		wheel.slide = Mathf.Max(0f, num7 + Mathf.Max(0f, num2 - vector2.magnitude) / 2f) * alignment * wheel.suspention.frictionScale;
		main2.startColor = Color.Lerp(Color.clear, new Color(1f, 1f, 1f, 0.5f), Mathf.Min(1f, (num9 - 2f) / (tireSpinThreashold * drivePowerScale)) * num8 * num8);
		if ((bool)wheel.snowTireParticles)
		{
			ParticleSystem.EmissionModule emission3 = wheel.snowTireParticles.emission;
			ParticleSystem.MainModule main4 = wheel.snowTireParticles.main;
			float num10 = num6 * Mathf.Max(0f, num2 - vector2.magnitude);
			emission3.rateOverTime = 0f;
			emission3.rateOverDistance = num10 * 4f;
			main4.startSpeed = num10;
		}
	}

	private void UpdateWheelView(Wheel wheel)
	{
		bool isGrounded = GetIsGrounded(wheel.suspention);
		Vector3 vector = Quaternion.AngleAxis(GetSteeringAngle(), base.transform.up) * base.transform.forward;
		Vector3 rhs = (wheel.steering ? vector : base.transform.forward);
		float num = wheelOffset;
		if (wheel.suspention.contactTag == "offRoad")
		{
			num += 0.05f;
		}
		float y = wheel.suspention.transform.localPosition.y + wheel.suspention.offset * 0.75f - num;
		wheel.view.localPosition = new Vector3(wheel.view.localPosition.x, y, wheel.view.localPosition.z);
		if (wheel.steering)
		{
			wheel.view.localEulerAngles = new Vector3(wheel.view.localEulerAngles.x, GetSteeringAngle(), wheel.view.localEulerAngles.z);
		}
		float num2 = Vector3.Dot(rb.GetPointVelocity(wheel.suspention.position), rhs);
		if (!wheel.steering)
		{
			num2 += input.y * Mathf.Max(0f, tireSpinThreashold * drivePowerScale - Mathf.Abs(num2));
		}
		float num3 = 0.3f;
		float b = num2 / num3;
		if (isGrounded)
		{
			wheel.viewRotationVelocity = Mathf.Lerp(wheel.viewRotationVelocity, b, Time.deltaTime * 10f);
		}
		else
		{
			wheel.viewRotationVelocity = Mathf.Lerp(wheel.viewRotationVelocity, 0f, Time.deltaTime * 2f);
		}
		wheel.view.GetChild(0).Rotate(new Vector3(1f, 0f, 0f), wheel.viewRotationVelocity * 57.29578f * Time.deltaTime);
	}

	private bool GetIsGrounded(sSuspension wheel)
	{
		RaycastHit hit;
		float alignment;
		return GetIsGrounded(wheel, out hit, out alignment);
	}

	private bool GetIsGrounded(sSuspension wheel, out RaycastHit hit, out float alignment)
	{
		Vector3 vector = wheel.transform.position - wheel.transform.localPosition.y * rb.transform.up;
		Vector3 direction = wheel.transform.position - vector;
		bool result = Physics.Raycast(vector, direction, out hit, direction.magnitude, ~LayerMask.GetMask("Car"));
		alignment = Mathf.Max(0f, Vector3.Dot(-direction.normalized, hit.normal));
		return result;
	}

	private int GetMaterialIndex(Wheel wheel)
	{
		if (wheel.suspention.contactTag != "offRoad")
		{
			return 1;
		}
		return Mathf.Min(sTerrainHeightSampler.SampleMaterial(wheel.suspention.position), materials.Length - 1);
	}

	public bool Airbourne()
	{
		for (int i = 0; i < wheels.Length; i++)
		{
			sSuspension suspention = wheels[i].suspention;
			if (GetIsGrounded(suspention))
			{
				return false;
			}
		}
		return true;
	}

	public bool Airbourne(float time)
	{
		return airTime >= time;
	}
}
