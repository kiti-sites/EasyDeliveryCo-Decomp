using UnityEngine;

public class sSpreadsheet : MonoBehaviour
{
	public TextAsset textFile;

	[HideInInspector]
	public string[][] data;

	private void Start()
	{
		data = GetData(textFile);
	}

	public static string[][] GetData(TextAsset file)
	{
		string[] array = file.text.Split('\n');
		string[][] array2 = new string[array.Length][];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].Split("\t");
		}
		return array2;
	}
}
