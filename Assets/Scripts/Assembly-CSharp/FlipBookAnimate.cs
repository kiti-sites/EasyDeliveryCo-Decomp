using UnityEngine;

public class FlipBookAnimate : MonoBehaviour
{
	private MeshRenderer mr;

	private Material mat;

	public int frames = 1;

	public int frame;

	private void Start()
	{
		mr = GetComponent<MeshRenderer>();
		mat = mr.material;
		mat.mainTextureScale = new Vector2(1f / (float)frames, 1f);
	}

	private void Update()
	{
		mat.mainTextureOffset = new Vector2((float)frame * (1f / (float)frames), 0f);
	}
}
