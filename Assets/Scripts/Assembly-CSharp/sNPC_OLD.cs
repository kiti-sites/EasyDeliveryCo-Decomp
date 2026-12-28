using System;
using System.Collections;
using UnityEngine;

public class sNPC_OLD : MonoBehaviour
{
	[Serializable]
	public class Dialog
	{
		[TextArea(2, 10)]
		public string text;

		public float duration;

		public int[] frames;

		public GameObject[] waitFor;

		public GameObject[] toEnable;

		public GameObject[] toDisable;
	}

	public sHUD hud;

	[Space]
	public Transform trigger;

	public sCarCamera carCamera;

	public Transform cameraTarget;

	[Header("Dialog")]
	public Dialog[] dialog;

	public int dialogIndex;

	private MiniRenderer R;

	private Vector3 carPos;

	private bool camActive;

	[Header("Sprite")]
	public Vector2[] framePositions;

	public float frameSpeed = 0.16f;

	private int[] frames;

	private int frame;

	private float sprAnimTimer;

	private int oldCamSettingsIndex;

	private Transform oldCameraTarget;

	public void Init(MiniRenderer R)
	{
		this.R = R;
		StartCoroutine(StartDialog());
	}

	private void FrameUpdate()
	{
		if (camActive)
		{
			hud.navigation.car.rb.position = carPos;
			hud.navigation.car.rb.velocity = default;
			hud.navigation.car.rb.angularVelocity = default;
		}
		frames = dialog[Mathf.Min(dialogIndex, dialog.Length - 1)].frames;
		frame %= frames.Length;
		if (Time.time - sprAnimTimer > frameSpeed)
		{
			frame = (frame + 1) % frames.Length;
			sprAnimTimer = Time.time;
		}
		Vector2 vector = framePositions[frames[frame]];
		R.spr(vector.x, vector.y, 0f, 0f, R.width, R.height);
		R.Display();
	}

	private IEnumerator StartDialog()
	{
		yield return WaitUntilCarInRange(trigger, 0.5f);
		EnableCamera();
		while (dialogIndex < dialog.Length)
		{
			yield return DoDialog();
		}
	}

	private IEnumerator DoDialog()
	{
		while (true)
		{
			if (!camActive)
			{
				yield return WaitUntilCarInRange(trigger, 0.5f);
				EnableCamera();
			}
			hud.DisplayText(dialog[dialogIndex].text, dialog[dialogIndex].duration);
			if (CheckActive(dialog[dialogIndex].waitFor))
			{
				break;
			}
			yield return new WaitForSeconds(dialog[dialogIndex].duration);
			DisableCamera();
			yield return new WaitUntil(() => CarNotInRange(trigger));
		}
		yield return new WaitForSeconds(dialog[dialogIndex].duration);
		EnableGameObjects(dialog[dialogIndex].toEnable);
		DisableGameObjects(dialog[dialogIndex].toDisable);
		yield return null;
		dialogIndex++;
		if (dialogIndex >= dialog.Length)
		{
			dialogIndex = dialog.Length - 1;
			DisableCamera();
			yield return new WaitUntil(() => CarNotInRange(trigger));
		}
	}

	private IEnumerator WaitUntilCarInRange(Transform t, float delay)
	{
		float timer = 0f;
		while (true)
		{
			if (Vector3.Distance(hud.navigation.car.transform.position, t.position) < 5f)
			{
				if (hud.navigation.car.rb.velocity.magnitude < 0.2f)
				{
					timer += Time.deltaTime;
				}
			}
			else
			{
				timer = 0f;
			}
			if (!(timer > delay))
			{
				yield return null;
				continue;
			}
			break;
		}
	}

	private bool CarNotInRange(Transform t)
	{
		return Vector3.Distance(hud.navigation.car.transform.position, t.position) > 6f;
	}

	private void EnableCamera()
	{
		carPos = hud.navigation.car.rb.position;
		oldCamSettingsIndex = carCamera.settingsIndex;
		oldCameraTarget = carCamera.cameraSettings[carCamera.settingsIndex].target;
		carCamera.settingsIndex = 3;
		carCamera.cameraSettings[carCamera.settingsIndex].target = cameraTarget;
		camActive = true;
	}

	private void DisableCamera()
	{
		carCamera.settingsIndex = oldCamSettingsIndex;
		carCamera.cameraSettings[carCamera.settingsIndex].target = oldCameraTarget;
		camActive = false;
	}

	private bool CheckActive(GameObject[] gameObjects)
	{
		for (int i = 0; i < gameObjects.Length; i++)
		{
			if (!gameObjects[i].activeSelf)
			{
				return false;
			}
		}
		return true;
	}

	private void DisableGameObjects(GameObject[] gameObjects)
	{
		for (int i = 0; i < gameObjects.Length; i++)
		{
			gameObjects[i].SetActive(value: false);
		}
	}

	private void EnableGameObjects(GameObject[] gameObjects)
	{
		for (int i = 0; i < gameObjects.Length; i++)
		{
			gameObjects[i].SetActive(value: true);
		}
	}
}
