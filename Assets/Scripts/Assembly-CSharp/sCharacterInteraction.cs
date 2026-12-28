using UnityEngine;
using UnityEngine.InputSystem;

public class sCharacterInteraction : MonoBehaviour
{
	public delegate void ButtonPressed();

	public sCarController car;

	public Transform payloadPivot;

	public GameObject tailgate;

	public HingeJoint tailgateJoint;

	private float tailgateStartAngle;

	public sCameraController cam;

	public Transform packagePoint;

	public GameObject packagePlatform;

	public sHUD hud;

	private sCharacterController cc;

	private sItemManager itemManager;

	private bool active = true;

	private float camDistance;

	private Transform camTarget;

	private bool targetChanged;

	public bool holdingPackage;

	public bool tailgateOpen;

	private InteractionPoint[] doorsInteraction;

	private InteractionPoint truckBedInteraction;

	private InteractionPoint payloadInteraction;

	private InteractionPoint[] flipInteraction;

	public event ButtonPressed OnButtonPressed;

	private void Start()
	{
		cc = GetComponent<sCharacterController>();
		itemManager = GetComponentInChildren<sItemManager>();
		camDistance = cam.camDistance;
		SetActive(a: false);
		camTarget = base.transform;
		doorsInteraction = new InteractionPoint[2];
		doorsInteraction[0] = MakeActionPoint("get in", "ToggleActive", car.transform.position + car.transform.right * 0.7f + car.transform.forward * 0.9f);
		doorsInteraction[1] = MakeActionPoint("get in", "ToggleActive", car.transform.position + car.transform.right * -0.7f + car.transform.forward * 0.9f);
		doorsInteraction[0].ignoreItems = true;
		doorsInteraction[1].ignoreItems = true;
		truckBedInteraction = MakeActionPoint("open", "ToggleTailgate", payloadPivot.position - car.transform.forward / 4f);
		flipInteraction = new InteractionPoint[2];
		flipInteraction[0] = MakeActionPoint("flip", "FlipCar", car.transform.position + car.transform.forward * 1f);
		flipInteraction[1] = MakeActionPoint("flip", "FlipCar", car.transform.position + car.transform.forward * -1f);
		if ((bool)tailgate)
		{
			tailgateJoint = tailgate.GetComponent<HingeJoint>();
		}
		if ((bool)tailgateJoint)
		{
			tailgateStartAngle = tailgateJoint.limits.min;
		}
	}

	private void Update()
	{
		if (sInputManager.players[0].selectPressed)
		{
			ButtonPress();
		}
		if (camTarget == null)
		{
			camTarget = base.transform;
		}
		if (packagePoint.childCount == 0)
		{
			packagePlatform.SetActive(value: false);
			if ((bool)truckBedInteraction && truckBedInteraction.name != "close" && tailgateOpen)
			{
				truckBedInteraction.name = "close";
				truckBedInteraction.callback = "ToggleTailgate";
			}
		}
		if (active)
		{
			cam.target = camTarget;
		}
		else
		{
			cam.target = cam.carTarget;
		}
		if (targetChanged && active)
		{
			cam.camDistance = camDistance * 1.25f;
		}
		else if (active)
		{
			cam.camDistance = camDistance * 2f;
		}
		else
		{
			cam.camDistance = camDistance;
		}
		if (!active && tailgateOpen)
		{
			hud.AddWarning("tailgate open");
		}
		if ((bool)tailgate)
		{
			DoUpsideDown();
		}
		if (active)
		{
			if (!cc.enabled)
			{
				cc.animator.SetBool("Move", value: false);
			}
			DrawMarkers();
			holdingPackage = packagePlatform.activeSelf;
			if ((bool)tailgateJoint && !tailgateOpen && tailgateJoint.angle > tailgateJoint.limits.max - 2f)
			{
				JointLimits limits = tailgateJoint.limits;
				limits.min = limits.max;
				tailgateJoint.limits = limits;
				tailgateJoint.useMotor = false;
			}
		}
	}

	public void SetActive(bool a)
	{
		active = !a;
		ToggleActive();
	}

	private InteractionPoint MakeActionPoint(string name, string callback, Vector3 position, Transform parent)
	{
		InteractionPoint interactionPoint = new GameObject(name).AddComponent<InteractionPoint>();
		interactionPoint.transform.parent = parent;
		interactionPoint.transform.position = position;
		interactionPoint.listener = base.gameObject;
		interactionPoint.callback = callback;
		return interactionPoint;
	}

	private InteractionPoint MakeActionPoint(string name, string callback, Vector3 position)
	{
		return MakeActionPoint(name, callback, position, car.transform);
	}

	private void FixedUpdate()
	{
		targetChanged = false;
		camTarget = base.transform;
	}

	private void DoUpsideDown()
	{
		if (Vector3.Dot(car.transform.up, Vector3.up) < 0.1f)
		{
			flipInteraction[0].gameObject.SetActive(value: true);
			flipInteraction[1].gameObject.SetActive(value: true);
			doorsInteraction[0].gameObject.SetActive(value: false);
			doorsInteraction[1].gameObject.SetActive(value: false);
			truckBedInteraction.gameObject.SetActive(value: false);
		}
		else
		{
			flipInteraction[0].gameObject.SetActive(value: false);
			flipInteraction[1].gameObject.SetActive(value: false);
			doorsInteraction[0].gameObject.SetActive(value: true);
			doorsInteraction[1].gameObject.SetActive(value: true);
			truckBedInteraction.gameObject.SetActive(value: true);
		}
	}

	private void FlipCar()
	{
		car.FlipCar();
	}

	public void ToggleTailgate()
	{
		if (tailgateJoint == null)
		{
			return;
		}
		car.ResetFreeze();
		tailgateOpen = !tailgateOpen;
		tailgateJoint.useMotor = !tailgateOpen;
		if (tailgateOpen)
		{
			tailgate.GetComponent<Rigidbody>().AddForceAtPosition(-tailgate.transform.forward, tailgate.transform.position + tailgate.transform.up, ForceMode.Impulse);
			JointLimits limits = tailgateJoint.limits;
			limits.min = tailgateStartAngle;
			tailgateJoint.limits = limits;
		}
		base.gameObject.SendMessage("Tailgate", tailgateOpen);
		if (tailgateOpen)
		{
			if (packagePoint.childCount > 0)
			{
				truckBedInteraction.name = "pick up";
				truckBedInteraction.callback = "PickupFromTruck";
			}
			else
			{
				truckBedInteraction.name = "close";
				truckBedInteraction.callback = "ToggleTailgate";
			}
		}
		if (!tailgateOpen)
		{
			truckBedInteraction.name = "open";
			truckBedInteraction.callback = "ToggleTailgate";
		}
	}

	public void DrawMarkers()
	{
		_ = car.transform.position + car.transform.right * 0.5f + car.transform.forward * 0.5f;
		if (packagePlatform.activeSelf)
		{
			DrawPlaceMarkers();
		}
		else if (payloadInteraction == null)
		{
			GameObject gameObject = GameObject.Find("Payload");
			if (gameObject != null)
			{
				payloadInteraction = MakeActionPoint("pick up", "PickupPackage", gameObject.transform.position, gameObject.transform);
				payloadInteraction.icon = new Rect(80f, 32f, 12f, 12f);
				payloadInteraction.useIcon = true;
			}
		}
	}

	public void DrawPlaceMarkers()
	{
		Vector3 vector = base.transform.position - base.transform.forward * 1.5f + base.transform.up * 6f;
		bool flag = Physics.SphereCast(vector, 0.5f, Vector3.down, out var hitInfo, 10f, -1, QueryTriggerInteraction.Ignore);
		Debug.DrawRay(vector, Vector3.down * 15f);
		if (flag && !(Vector3.Distance(base.transform.position, hitInfo.point) > 3f))
		{
			if ((bool)hitInfo.rigidbody && hitInfo.rigidbody.name == "Car")
			{
				hud.DrawWorldPointLabel(payloadPivot.position, tailgateOpen ? "place" : "open");
			}
			else
			{
				hud.DrawWorldPointMarker(hitInfo.point);
			}
		}
	}

	public void ButtonPress(InputAction.CallbackContext context)
	{
		if (context.performed && !PauseSystem.paused)
		{
			ButtonPress();
		}
	}

	public void ButtonPress()
	{
		if (!PauseSystem.paused && !PlacePackage() && (active || !ToggleActive()))
		{
			OnButtonPressed?.Invoke();
		}
	}

	private void PickupPackage()
	{
		GameObject obj = payloadInteraction.transform.parent.gameObject;
		obj.transform.parent = packagePoint;
		obj.transform.localPosition = Vector3.zero;
		Collider[] componentsInChildren = obj.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		packagePlatform.SetActive(value: true);
		Object.Destroy(payloadInteraction.gameObject);
		payloadInteraction = null;
		base.gameObject.SendMessage("Package", false);
		cc.animator.Play("pickup");
	}

	private void PickupFromTruck()
	{
		packagePoint.GetChild(0).gameObject.SetActive(value: true);
		packagePoint.GetChild(0).gameObject.name = "Payload";
		packagePlatform.SetActive(value: true);
		base.gameObject.SendMessage("Package", false);
		cc.animator.Play("pickup");
		car.ResetFreeze();
		truckBedInteraction.name = "close";
		truckBedInteraction.callback = "ToggleTailgate";
	}

	private bool PlacePackage()
	{
		if (!packagePlatform.activeSelf)
		{
			return false;
		}
		Vector3 vector = base.transform.position - base.transform.forward * 1.5f + base.transform.up * 6f;
		bool flag = Physics.SphereCast(vector, 0.5f, Vector3.down, out var hitInfo, 10f, -1, QueryTriggerInteraction.Ignore);
		Debug.DrawRay(vector, Vector3.down * 15f);
		if (flag)
		{
			if (Vector3.Distance(base.transform.position, hitInfo.point) > 3f)
			{
				return false;
			}
			if ((bool)hitInfo.rigidbody && hitInfo.rigidbody.name == "Car")
			{
				if (!tailgateOpen)
				{
					ToggleTailgate();
					return true;
				}
				packagePoint.GetChild(0).gameObject.name = "Placed In Truck";
				packagePoint.GetChild(0).gameObject.SetActive(value: false);
				truckBedInteraction.name = "close";
				truckBedInteraction.callback = "ToggleTailgate";
				car.ResetFreeze();
			}
			else
			{
				Transform child = packagePoint.GetChild(0);
				child.parent = null;
				child.position = hitInfo.point;
				child.localScale = car.transform.localScale;
				Collider[] componentsInChildren = child.GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = true;
				}
			}
			packagePlatform.SetActive(value: false);
			base.gameObject.SendMessage("Package", true);
			return true;
		}
		return false;
	}

	private bool GetOut()
	{
		if (car.rb.velocity.magnitude > 10f)
		{
			return false;
		}
		Vector3[] array = new Vector3[2]
		{
			car.transform.position + car.transform.right * 1.2f + car.transform.forward * 0.5f,
			car.transform.position + car.transform.right * -1.2f + car.transform.forward * 0.5f
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (!ExitObstructed(array[i]))
			{
				cc.MoveTo(array[i]);
				return true;
			}
		}
		return false;
	}

	private bool ExitObstructed(Vector3 exitPoint)
	{
		return Physics.CheckSphere(exitPoint, 0.5f, ~LayerMask.GetMask("Car"), QueryTriggerInteraction.Ignore);
	}

	private bool ToggleActive()
	{
		if (active)
		{
			Invoke("HideGuy", 0.35f);
			active = false;
			cam.targetFacing = new Vector3(car.transform.forward.x, 0f, car.transform.forward.z).normalized;
			cam.camDistance = camDistance;
			cam.target = cam.carTarget;
			car.SetBreaking(b: false);
		}
		else
		{
			if (!GetOut())
			{
				return false;
			}
			CancelInvoke();
			active = true;
			cam.camDistance = camDistance * 2f;
			base.transform.LookAt(base.transform.position - Vector3.forward);
		}
		camTarget = base.transform;
		targetChanged = false;
		cc.animator.Play("pickup");
		base.gameObject.SendMessage("DoorOpen");
		cc.enabled = active;
		car.GuyActive = active;
		cam.fixedPerspective = active;
		return true;
	}

	public void HideGuy()
	{
		cc.MoveTo(Vector3.zero);
	}

	public void ResetGuy()
	{
		if (active)
		{
			active = false;
			ToggleActive();
		}
	}

	public bool LookingAt(Vector3 point)
	{
		Vector3 lhs = point - base.transform.position;
		lhs.y = 0f;
		return Vector3.Dot(lhs, -base.transform.forward) > 0.2f;
	}

	private void OnTriggerStay(Collider other)
	{
		if (active && other.CompareTag("CamTarget") && !itemManager.display.inventoryOpen)
		{
			camTarget = other.transform;
			targetChanged = true;
		}
	}
}
