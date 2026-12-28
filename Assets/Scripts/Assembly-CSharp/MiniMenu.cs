using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New MiniMenu", menuName = "MiniMenu")]
public class MiniMenu : ScriptableObject
{
	public enum SettingsType
	{
		Slider = 0,
		Checkbox = 1,
		Dropdown = 2,
		Info = 3,
		Input = 4
	}

	[Serializable]
	public class Page
	{
		public string title;

		public string onClick;

		public List<Settings> settings;
	}

	[Serializable]
	public class Settings
	{
		public string title;

		public SettingsType type;

		[TextArea(4, 20)]
		public string[] content;

		public string callBack;
	}

	public string title;

	public string versionNumber;

	public List<Page> pages;
}
