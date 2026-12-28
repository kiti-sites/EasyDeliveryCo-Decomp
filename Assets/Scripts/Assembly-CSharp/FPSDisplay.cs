using TMPro;
using UnityEngine;

public class FPSDisplay : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private GameObject lowFPSSprite;

	private void Start()
	{
		((Component)(object)text).gameObject.SetActive(value: false);
		lowFPSSprite.SetActive(value: false);
		InvokeRepeating("ChangeFrameRate", 1f, 0.5f);
	}

	private void Update()
	{
		if (1f / Time.deltaTime < 30f && !lowFPSSprite.activeSelf)
		{
			lowFPSSprite.SetActive(value: true);
		}
		if (1f / Time.deltaTime > 30f && lowFPSSprite.activeSelf)
		{
			lowFPSSprite.SetActive(value: false);
		}
		if (Input.GetKeyDown(KeyCode.R))
		{
			((Component)(object)text).gameObject.SetActive(!((Component)(object)text).gameObject.activeSelf);
		}
	}

	private void ChangeFrameRate()
	{
		text.text = "FPS: " + Mathf.Floor(1f / Time.deltaTime * 100f) / 100f;
	}
}
