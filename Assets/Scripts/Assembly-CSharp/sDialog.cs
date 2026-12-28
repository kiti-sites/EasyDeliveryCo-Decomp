using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class sDialog : MonoBehaviour
{
	[Serializable]
	public class Dialog
	{
		[TextArea(2, 10)]
		public string text;

		public Dialog(string text)
		{
			this.text = text;
		}
	}

	private MiniRenderer R;

	private sHUD hud;

	private AudioSource source;

	public bool dialogStarted;

	public bool lineComplete;

	public string currentLine;

	private bool continuePressed;

	public float lettersPerSecond = 10f;

	public int textBoxWidth = 32;

	public int textBoxHeight = 4;

	private AudioClip currentVoice;

	private void Start()
	{
		hud = GetComponentInParent<sHUD>();
		R = GetComponentInParent<MiniRenderer>();
		source = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (sInputManager.players[0].selectPressed)
		{
			Continue();
		}
	}

	public void FrameUpdate()
	{
		if (dialogStarted)
		{
			hud.dayNightCycle.SetTemperatureBuff(2f);
			float num = 64f;
			R.put(currentLine, R.width / 2 - textBoxWidth * 4, num);
			if (lineComplete)
			{
				R.spr(24f, 0f, R.width / 2 + textBoxWidth * 4, num + (float)(textBoxHeight * 8) + 8f + Mathf.Sin(Time.time * 4f) * 2f, 8f, 8f);
			}
		}
	}

	public void DoDialog(string text, AudioClip voice)
	{
		if (dialogStarted)
		{
			return;
		}
		currentVoice = voice;
		string[] array = text.Split('\n');
		List<Dialog> list = new List<Dialog>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == "")
			{
				continue;
			}
			string[] array2 = FormatLine(array[i], textBoxWidth).Split('\n');
			List<string> list2 = new List<string>();
			for (int j = 0; j < array2.Length; j++)
			{
				if (!(array2[j] == "") && !(array2[j] == " "))
				{
					list2.Add(array2[j]);
					if (list2.Count == textBoxHeight - 1)
					{
						list.Add(new Dialog(string.Join(" ", list2)));
						list2 = new List<string>();
					}
				}
			}
			if (list2.Count > 0)
			{
				list.Add(new Dialog(string.Join(" ", list2)));
			}
		}
		StartCoroutine(DoDialog(list));
	}

	private IEnumerator DoDialog(List<Dialog> lines)
	{
		dialogStarted = true;
		for (int i = 0; i < lines.Count; i++)
		{
			string line = FormatLine(lines[i].text, textBoxWidth);
			int letters = line.Length;
			lineComplete = false;
			Debug.Log(line);
			for (int j = 0; j < letters; j++)
			{
				currentLine = line.Substring(0, j);
				if (continuePressed)
				{
					continuePressed = false;
					break;
				}
				Speak();
				yield return new WaitForSeconds(1f / lettersPerSecond);
			}
			currentLine = line;
			yield return new WaitForSeconds(0.2f);
			lineComplete = true;
			yield return new WaitUntil(() => continuePressed);
			continuePressed = false;
			currentLine = "";
		}
		lineComplete = true;
		dialogStarted = false;
	}

	public void Speak()
	{
		if (currentVoice == null || currentLine.Length < 1)
		{
			return;
		}
		char c = currentLine[currentLine.Length - 1];
		if (char.IsDigit(c))
		{
			PlayClip(1f);
			return;
		}
		switch (char.ToLower(c))
		{
		case 'a':
			PlayClip(1f);
			break;
		case 'e':
			PlayClip(1.1f);
			break;
		case 'i':
			PlayClip(1.2f);
			break;
		case 'o':
			PlayClip(0.8f);
			break;
		case 'u':
			PlayClip(0.9f);
			break;
		}
	}

	private void PlayClip(float pitch)
	{
		source.pitch = pitch;
		source.PlayOneShot(currentVoice);
	}

	public string FormatLine(string input, float w)
	{
		string[] array = input.Split(" ");
		string text = array[0];
		string text2 = "";
		for (int i = 1; i < array.Length; i++)
		{
			if ((float)(text.Length + array[i].Length) <= w)
			{
				text = text + " " + array[i];
				continue;
			}
			text2 = text2 + "\n" + text;
			text = array[i];
		}
		return text2 + "\n" + text;
	}

	public void Continue()
	{
		if (dialogStarted && !PauseSystem.paused)
		{
			continuePressed = true;
		}
	}

	public void Skip()
	{
		if (dialogStarted && !PauseSystem.paused)
		{
			continuePressed = true;
		}
	}

	public void ContinuePressed(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			Continue();
		}
	}

	public void SkipPressed(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			Skip();
		}
	}
}
