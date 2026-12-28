using System;
using System.Collections.Generic;
using UnityEngine;

public class sCarCamera : MonoBehaviour
{
	[Serializable]
	public class Settings
	{
		public string name;

		public float rotationDampening = 10f;

		public float positionDampening = 10f;

		public float cameraLookSpeed = 2f;

		public float velocityContribution = 0.083333f;

		public Transform target;

		public float cameraZoomOut = 3f;

		public bool moveTarget = true;
	}

	public List<Settings> cameraSettings;

	private Vector3 targetStartLocation;

	private Transform carCamera;

	private float cameraDistance;

	private sCarController car;

	private float groundedTimer;

	public int settingsIndex;

	private Settings currentSettings;

	private Quaternion startRotation;

	private void Start()
	{
		currentSettings = cameraSettings[settingsIndex];
		base.transform.parent = null;
		car = currentSettings.target.GetComponentInParent<sCarController>();
		targetStartLocation = currentSettings.target.localPosition;
		carCamera = GetComponentInChildren<Camera>().transform;
		cameraDistance = carCamera.localPosition.magnitude;
		startRotation = base.transform.rotation;
	}

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			settingsIndex = 0;
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			settingsIndex = 1;
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			settingsIndex = 2;
		}
		currentSettings = cameraSettings[settingsIndex];
		UpdateCamera();
	}

	private void UpdateCamera()
	{
		bool flag = car.Airbourne();
		if (car.Airbourne())
		{
			groundedTimer = Mathf.Max(0f, groundedTimer - Time.deltaTime * 2f);
		}
		else
		{
			groundedTimer = Mathf.Min(1f, groundedTimer + Time.deltaTime);
		}
		if (currentSettings.rotationDampening > 0f)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, currentSettings.target.position, Time.deltaTime * currentSettings.positionDampening);
		}
		else
		{
			base.transform.position = Vector3.Lerp(base.transform.position, car.transform.position, Time.deltaTime * currentSettings.positionDampening);
		}
		float num = Mathf.Abs(Vector3.Dot(base.transform.forward, car.transform.forward)) * currentSettings.cameraZoomOut;
		if (currentSettings.velocityContribution == 0f)
		{
			num = Mathf.Abs(Vector3.Dot(base.transform.right, car.transform.forward)) * currentSettings.cameraZoomOut;
		}
		float num2 = 2f;
		if (currentSettings.rotationDampening > 0f)
		{
			num = currentSettings.cameraZoomOut;
			num2 = 10f;
		}
		if (flag)
		{
			num = currentSettings.cameraZoomOut;
			num2 = 0.5f;
		}
		else
		{
			num -= Mathf.Abs(Vector3.Dot(base.transform.right, car.transform.forward)) * car.rb.velocity.magnitude / 64f;
		}
		Vector3 vector = carCamera.transform.position - base.transform.position;
		if (Physics.SphereCast(base.transform.position, 1f, carCamera.transform.position - base.transform.position, out var hitInfo, vector.magnitude, ~LayerMask.GetMask("Car")))
		{
			float num3 = Mathf.Max((hitInfo.point - base.transform.position).magnitude - 2f, 3f);
			if (num3 <= carCamera.localPosition.magnitude)
			{
				carCamera.localPosition = Vector3.Lerp(carCamera.localPosition, carCamera.localPosition.normalized * num3, Time.deltaTime * 4f);
			}
		}
		else
		{
			carCamera.localPosition = Vector3.Lerp(carCamera.localPosition, carCamera.localPosition.normalized * (cameraDistance + num), Time.deltaTime * num2);
		}
		if (currentSettings.moveTarget)
		{
			if (flag)
			{
				currentSettings.target.localPosition = Vector3.Lerp(currentSettings.target.localPosition, Vector3.zero, Time.deltaTime * 10f);
			}
			else
			{
				currentSettings.target.localPosition = Vector3.Lerp(currentSettings.target.localPosition, targetStartLocation + Vector3.forward * car.rb.velocity.magnitude * currentSettings.velocityContribution, Time.deltaTime * 2f);
			}
		}
		if (currentSettings.rotationDampening > 0f)
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, currentSettings.target.rotation, Time.deltaTime * currentSettings.rotationDampening * groundedTimer);
		}
		else
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, startRotation, Time.deltaTime * 2f);
		}
		CameraLook();
	}

	private void CameraLook()
	{
		Quaternion rotation = carCamera.transform.rotation;
		carCamera.transform.LookAt(currentSettings.target);
		Quaternion rotation2 = carCamera.transform.rotation;
		carCamera.transform.rotation = Quaternion.Slerp(rotation, rotation2, Time.deltaTime * currentSettings.cameraLookSpeed);
	}
}
