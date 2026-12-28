using UnityEngine;

[CreateAssetMenu(fileName = "New Button Map", menuName = "ButtonMap")]
public class ButtonMap : ScriptableObject
{
	public KeyCode[] a;

	public KeyCode[] b;

	public KeyCode[] up;

	public KeyCode[] down;

	public KeyCode[] left;

	public KeyCode[] right;

	public KeyCode[] start;

	public KeyCode[] select;

	public KeyCode[][] ToArray()
	{
		return new KeyCode[8][] { a, b, up, down, left, right, start, select };
	}
}
