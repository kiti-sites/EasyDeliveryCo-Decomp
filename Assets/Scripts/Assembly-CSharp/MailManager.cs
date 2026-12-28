using System;
using System.Collections.Generic;
using UnityEngine;

public class MailManager : MonoBehaviour
{
	[Serializable]
	public class Mail
	{
		public string name;

		[TextArea(2, 10)]
		public string text;

		public GameObject activation;
	}

	public AudioClip paperSound;

	public List<Mail> mail;

	public List<DesktopDotExe.File> files;

	private sHUD hud;

	private DesktopDotExe desktop;

	private DesktopDotExe.Folder trash;

	private float timer;

	private void Start()
	{
		hud = UnityEngine.Object.FindObjectOfType<sHUD>();
		desktop = UnityEngine.Object.FindObjectOfType<DesktopDotExe>();
		trash = desktop.trash;
		LoadMail();
		timer = Time.time;
	}

	private void Update()
	{
		if (PauseSystem.paused)
		{
			foreach (DesktopDotExe.File file in files)
			{
				int value = 1;
				if (file.type == DesktopDotExe.FileType.txt)
				{
					value = 2;
				}
				if (trash.files.Contains(file))
				{
					value = 3;
				}
				PlayerPrefs.SetInt("deliveryMail" + file.name, value);
			}
		}
		if (!(Time.time - timer > 3f))
		{
			return;
		}
		timer = Time.time;
		foreach (Mail item in mail)
		{
			if (item.activation.activeInHierarchy)
			{
				AddMail(item);
				break;
			}
		}
	}

	private void AddMail(Mail m)
	{
		switch (PlayerPrefs.GetInt("deliveryMail" + m.name, 0))
		{
		case 0:
			MailToFile(m, DesktopDotExe.FileType.env, desktop.files);
			hud.NewMail(m.name);
			break;
		case 1:
			MailToFile(m, DesktopDotExe.FileType.env, desktop.files);
			break;
		case 2:
			MailToFile(m, DesktopDotExe.FileType.txt, desktop.files);
			break;
		}
		mail.Remove(m);
	}

	private void MailToFile(Mail mail, DesktopDotExe.FileType type, List<DesktopDotExe.File> fileList)
	{
		DesktopDotExe.File file = new DesktopDotExe.File(desktop.R, desktop);
		file.name = mail.name;
		file.data = mail.text;
		file.type = type;
		switch (type)
		{
		case DesktopDotExe.FileType.env:
			file.icon = 3;
			file.iconHover = 4;
			file.cantFolder = true;
			break;
		case DesktopDotExe.FileType.txt:
			file.icon = 2;
			file.iconHover = 9;
			file.cantFolder = false;
			break;
		}
		file.position = new Vector2(2.75f, 2f) + UnityEngine.Random.insideUnitCircle;
		file.openSound = paperSound;
		files.Add(file);
		fileList.Add(file);
	}

	public void ResetMail()
	{
		for (int i = 0; i < mail.Count; i++)
		{
			PlayerPrefs.DeleteKey("deliveryMail" + mail[i].name);
		}
	}

	public void LoadMail()
	{
		for (int num = this.mail.Count - 1; num >= 0; num--)
		{
			Mail mail = this.mail[num];
			if (PlayerPrefs.GetInt("deliveryMail" + mail.name, 0) > 0)
			{
				AddMail(mail);
			}
		}
	}
}
