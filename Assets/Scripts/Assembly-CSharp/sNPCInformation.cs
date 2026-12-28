using System;
using System.Collections.Generic;
using UnityEngine;

public class sNPCInformation : MonoBehaviour
{
	[Serializable]
	public class NPC
	{
		public string name;

		public Texture texture;

		public AudioClip voice;

		public List<string> dialog;

		[HideInInspector]
		public string greeting;

		[HideInInspector]
		public string signOff;

		public int dialogLine;
	}

	public TextAsset dialogAsset;

	private string[][] dialogData;

	[Header("NPC Data")]
	public List<NPC> npcData;

	private void Start()
	{
		dialogData = sSpreadsheet.GetData(dialogAsset);
		AssignDialog();
	}

	private void Update()
	{
	}

	public void UndoLine(int index)
	{
		NPC nPC = npcData[index];
		nPC.dialogLine--;
		PlayerPrefs.SetInt("deliveryNPC" + nPC.name, nPC.dialogLine);
	}

	public void StepLine(int index)
	{
		NPC nPC = npcData[index];
		nPC.dialogLine = Mathf.Min(nPC.dialogLine + 1, nPC.dialog.Count - 1);
		PlayerPrefs.SetInt("deliveryNPC" + nPC.name, nPC.dialogLine);
	}

	public string GetLine(int index, bool hasGreeting)
	{
		NPC nPC = npcData[index];
		string text = nPC.dialog[nPC.dialogLine];
		if (hasGreeting)
		{
			text = nPC.greeting + "\n" + text;
		}
		text = text.Replace(". ", ".\n");
		text = text.Replace("? ", "?\n");
		text = text.Replace("! ", "!\n");
		text = text.Replace("’", "'");
		return text.Replace("…", "...");
	}

	public string GetLine(int index)
	{
		return GetLine(index, hasGreeting: true);
	}

	public AudioClip GetVoice(int index)
	{
		return npcData[index].voice;
	}

	public void ResetSaveData()
	{
		for (int i = 0; i < npcData.Count; i++)
		{
			PlayerPrefs.DeleteKey("deliveryNPC" + npcData[i].name);
		}
	}

	private void AssignDialog()
	{
		for (int i = 0; i < npcData.Count; i++)
		{
			NPC nPC = npcData[i];
			int num = i + 1;
			nPC.greeting = dialogData[2][num];
			nPC.signOff = dialogData[3][num];
			for (int j = 5; j < dialogData.Length; j++)
			{
				string item = dialogData[j][num];
				nPC.dialog.Add(item);
			}
			nPC.dialogLine = PlayerPrefs.GetInt("deliveryNPC" + nPC.name, 0);
		}
	}
}
