using System;
using UnityEngine;

public class pixelPerfectView : MonoBehaviour
{
	public float menuWidth = 320f;

	public float menuHeight = 256f;

	private Camera gameCamera;

	private void Start()
	{
		gameCamera = GetComponentInParent<Camera>();
	}

	private void LateUpdate()
	{
		AdjustViewPlane();
	}

	private void AdjustViewPlane()
	{
		float num = 2f * base.transform.localPosition.z * Mathf.Tan(gameCamera.fieldOfView * 0.5f * (MathF.PI / 180f));
		float num2 = menuHeight / (float)Screen.height * num;
		num2 *= (float)Screen.height / menuHeight;
		base.transform.localScale = new Vector3(num2 * menuWidth / menuHeight, num2, 1f);
	}
}
