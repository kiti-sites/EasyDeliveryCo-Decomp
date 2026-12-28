using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCameraHack : MonoBehaviour
{
	public sCameraController realCamera;

	public GameObject[] toDisable;

	public GameObject[] toEnable;

	private sHUD hud;

	private bool isFirstPerson;

	private bool setToFirstPerson;

	private void Start()
	{
		hud = Object.FindObjectOfType<sHUD>();
		setToFirstPerson = realCamera.firstPerson;
	}

	private void Update()
	{
		if (sInputManager.players[0].cameraPressed)
		{
			ChangePerspective();
		}
		if (isFirstPerson && (realCamera.fixedPerspective || !realCamera.firstPerson))
		{
			isFirstPerson = false;
			Invoke("Toggle", 0.25f);
		}
		if (!isFirstPerson && !realCamera.fixedPerspective && realCamera.firstPerson)
		{
			isFirstPerson = true;
			Invoke("Toggle", 0.25f);
		}
	}

	public void ChangePerspective(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			ChangePerspective();
		}
	}

	private void ChangePerspective()
	{
		setToFirstPerson = !setToFirstPerson;
		realCamera.firstPerson = setToFirstPerson;
		realCamera.firstPersonMode = realCamera.firstPerson;
	}

	private void Toggle()
	{
		for (int i = 0; i < toDisable.Length; i++)
		{
			toDisable[i].SetActive(!isFirstPerson);
		}
		for (int j = 0; j < toEnable.Length; j++)
		{
			toEnable[j].SetActive(isFirstPerson);
		}
	}
}
