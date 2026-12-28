using UnityEngine;

public class GiveGoal : MonoBehaviour
{
	public int goalIndex;

	public int goalProgramIndex;

	private sHUD hud;

	private sGoals goals;

	private DesktopDotExe desktop;

	private void OnEnable()
	{
		base.transform.parent = null;
	}

	private void Start()
	{
		hud = Object.FindObjectOfType<sHUD>();
		goals = Object.FindObjectOfType<sGoals>();
		desktop = Object.FindObjectOfType<DesktopDotExe>();
		goals.goals[goalIndex].visible = true;
		goals.selectedGoal = goals.goals[goalIndex];
		if ((bool)hud && (bool)hud.dialog && hud.dialog.dialogStarted)
		{
			desktop.Preview("goals", 4f);
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		Object.Destroy(base.gameObject);
	}
}
