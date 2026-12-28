using UnityEngine;

public class SetFogColor : MonoBehaviour
{
	private Material mat;

	private void Start()
	{
		mat = GetComponent<Renderer>().material;
	}

	private void Update()
	{
		mat.SetColor("_FogColor", RenderSettings.fogColor);
	}
}
