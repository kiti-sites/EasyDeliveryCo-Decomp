using System.Collections;
using UnityEngine;

public class sInfoDialog : MonoBehaviour
{
	[TextArea(2, 10)]
	public string text;

	public AudioClip sound;

	private InteractionPoint action;

	private sHUD hud;

	private sCharacterController cc;

	private void Start()
	{
		action = base.gameObject.AddComponent<InteractionPoint>();
		action.listener = base.gameObject;
		action.callback = "ButtonPressed";
		hud = Object.FindObjectOfType<sHUD>();
	}

	private void ButtonPressed()
	{
		if (!hud.dialog.dialogStarted)
		{
			StartCoroutine(DoDialog());
		}
	}

	private IEnumerator DoDialog()
	{
		yield return null;
		cc = Object.FindObjectOfType<sCharacterController>();
		cc.enabled = false;
		hud.dialog.DoDialog(text, sound);
		yield return new WaitUntil(() => !hud.dialog.dialogStarted);
		cc.enabled = true;
	}
}
