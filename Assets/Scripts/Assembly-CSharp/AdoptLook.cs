using UnityEngine;

public class AdoptLook : MonoBehaviour
{
	public ParticleSystem particles;

	public bool deParent;

	private void Awake()
	{
		MeshRenderer componentInChildren = base.transform.parent.GetComponentInChildren<MeshRenderer>();
		Material material = ((componentInChildren != null) ? componentInChildren.material : null);
		Mesh mesh = base.transform.parent.GetComponentInChildren<MeshFilter>().mesh;
		if (deParent)
		{
			base.transform.parent = null;
		}
		if ((bool)mesh && (bool)material)
		{
			ParticleSystem.ShapeModule shape = particles.shape;
			shape.mesh = mesh;
			shape.texture = (Texture2D)material.GetTexture("_BaseMap");
			componentInChildren.enabled = false;
		}
	}

	private void Update()
	{
	}
}
