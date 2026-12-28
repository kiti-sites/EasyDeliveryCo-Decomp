using UnityEngine;

public class GiveProgram : MonoBehaviour
{
	public string programName;

	private sHUD hud;

	private DesktopDotExe desktop;

	private void OnEnable()
	{
		base.transform.parent = null;
	}

	private void Start()
	{
		hud = Object.FindObjectOfType<sHUD>();
		desktop = Object.FindObjectOfType<DesktopDotExe>();
		int num = -1;
		for (int i = 0; i < desktop.files.Count; i++)
		{
			if (desktop.files[i].name == programName)
			{
				num = i;
			}
		}
		if (num < 0)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		desktop.files[num].visible = true;
		if ((bool)hud && (bool)hud.dialog && hud.dialog.dialogStarted)
		{
			desktop.Preview(programName, 4f);
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		Object.Destroy(base.gameObject);
	}
}
