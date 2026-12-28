using UnityEngine;

public class sDogGuyManager : MonoBehaviour
{
	public DogGuy[] dogGuys;

	private void Awake()
	{
		for (int i = 1; i < dogGuys.Length; i++)
		{
			dogGuys[i].gameObject.SetActive(value: false);
		}
	}
}
