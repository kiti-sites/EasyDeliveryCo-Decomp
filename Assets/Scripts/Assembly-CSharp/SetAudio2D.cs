using UnityEngine;

public class SetAudio2D : MonoBehaviour
{
	private void Update()
	{
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].spatialBlend = 0.5f;
		}
		Object.Destroy(this);
	}
}
