using UnityEngine;

public class sTeleporter : MonoBehaviour
{
	private sCharacterInteraction guy;

	private sCharacterController cc;

	public sTeleporter link;

	public string interactText = "enter";

	public string label = "";

	public AudioClip sfx;

	private AudioSource source;

	private InteractionPoint actionPoint;

	public bool canUseWithItem = true;

	private void Start()
	{
		guy = Object.FindObjectOfType<sCharacterInteraction>();
		cc = guy.GetComponent<sCharacterController>();
		source = GetComponent<AudioSource>();
		actionPoint = new GameObject(interactText).AddComponent<InteractionPoint>();
		actionPoint.transform.parent = base.transform;
		actionPoint.transform.position = base.transform.position + Vector3.up;
		actionPoint.callback = "Teleport";
		actionPoint.listener = base.gameObject;
		actionPoint.ignoreItems = canUseWithItem;
	}

	private void Update()
	{
		float num = Vector3.Distance(guy.transform.position, base.transform.position);
		if (guy.car.GuyActive && num > 2f && num < 20f)
		{
			guy.hud.DrawWorldPointLabel(base.transform.position + Vector3.up, label);
		}
		num = Vector3.Distance(guy.car.transform.position, base.transform.position);
		if (!guy.car.GuyActive && num < 20f)
		{
			guy.hud.DrawWorldPointMarker(base.transform.position + Vector3.up);
		}
	}

	private void Teleport()
	{
		guy.hud.DipToBlack(1f);
		Invoke("DoTeleport", 0.15f);
	}

	private void DoTeleport()
	{
		if (guy.car.GuyActive)
		{
			cc.MoveTo(link.transform.position);
			guy.cam.transform.position = link.transform.position;
			link.PlaySFX();
		}
	}

	public void PlaySFX()
	{
		if ((bool)sfx)
		{
			source.PlayOneShot(sfx);
		}
	}
}
