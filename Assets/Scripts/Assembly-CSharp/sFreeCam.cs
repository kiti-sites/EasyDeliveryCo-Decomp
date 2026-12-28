using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class sFreeCam : MonoBehaviour
{
	public Camera cam;

	private GameObject snow;

	public GameObject hudDisplay;

	private sCameraController controller;

	private Camera gameCam;

	public PlayerInput playerInput;

	public bool freeCamEnabled;

	public float mouseSensitivity = 4f;

	public float moveSpeed = 4f;

	private float cameraVerticalRotation;

	private float targetCameraVerticalRotation;

	public bool freeMove;

	private Transform target;

	private void Start()
	{
		snow = GetComponentInChildren<ParticleSystem>().gameObject;
		cam.gameObject.SetActive(value: false);
		snow.SetActive(value: false);
		controller = UnityEngine.Object.FindAnyObjectByType<sCameraController>();
		gameCam = controller.GetComponentInChildren<Camera>();
		target = new GameObject("freeCamTarget").transform;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F9))
		{
			SaveTextureToFileUtility.SaveTextureToFile(cam.targetTexture, Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/edc_screenshot_" + Time.unscaledTime + ".png", -1, -1);
		}
		Cursor.lockState = ((freeCamEnabled && !PauseSystem.paused) ? CursorLockMode.Locked : CursorLockMode.None);
		playerInput.enabled = !freeCamEnabled || !freeMove;
		if (freeMove && Input.GetKeyDown(KeyCode.Escape))
		{
			PauseSystem.pauseSystem.TogglePaused();
		}
		if (freeMove && Input.GetKeyDown(KeyCode.P))
		{
			PauseSystem.pauseSystem.TogglePaused();
		}
		if (!freeCamEnabled || PauseSystem.paused)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.M))
		{
			freeMove = !freeMove;
		}
		float num = mouseSensitivity;
		if (PauseSystem.paused)
		{
			num = 0f;
		}
		float num2 = Input.GetAxis("Mouse X") * num;
		float num3 = Input.GetAxis("Mouse Y") * num;
		targetCameraVerticalRotation -= num3;
		targetCameraVerticalRotation = Mathf.Clamp(targetCameraVerticalRotation, -85f, 85f);
		cameraVerticalRotation = Mathf.Lerp(cameraVerticalRotation, targetCameraVerticalRotation, Time.deltaTime * 4f);
		cam.transform.localEulerAngles = Vector3.right * cameraVerticalRotation;
		target.Rotate(Vector3.up * num2);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, target.rotation, Time.deltaTime * 4f);
		base.transform.position = Vector3.Lerp(base.transform.position, target.position, Time.deltaTime * 4f);
		cam.fieldOfView -= Input.mouseScrollDelta.y;
		cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, 30f, 70f);
		if (freeMove)
		{
			float num4 = 0f;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				num4--;
			}
			if (Input.GetKey(KeyCode.Space))
			{
				num4++;
			}
			Vector3 vector = new Vector3(Input.GetAxis("Horizontal"), num4, Input.GetAxis("Vertical"));
			target.Translate(moveSpeed * Time.deltaTime * vector);
		}
	}

	public void ToggleFreeCam()
	{
		freeCamEnabled = !freeCamEnabled;
		controller.gameObject.SetActive(!freeCamEnabled);
		cam.gameObject.SetActive(freeCamEnabled);
		snow.SetActive(freeCamEnabled);
		hudDisplay.GetComponent<MeshRenderer>().enabled = !freeCamEnabled;
		Cursor.visible = !freeCamEnabled;
		if (freeCamEnabled)
		{
			base.transform.position = gameCam.transform.position;
			target.position = gameCam.transform.position;
			cameraVerticalRotation = gameCam.transform.localEulerAngles.x;
			targetCameraVerticalRotation = gameCam.transform.localEulerAngles.x;
			cam.transform.localEulerAngles = Vector3.right * cameraVerticalRotation;
			base.transform.rotation = controller.transform.rotation;
			target.rotation = controller.transform.rotation;
			cam.fieldOfView = gameCam.fieldOfView;
		}
	}
}
