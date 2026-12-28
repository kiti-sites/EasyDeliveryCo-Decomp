using UnityEngine;

public class ShrinkDestroy : MonoBehaviour
{
	private Vector3 startingScale;

	public float threashold;

	private void Start()
	{
		startingScale = base.transform.localScale;
	}

	private void Update()
	{
		if (base.transform.localScale.magnitude / startingScale.magnitude < threashold)
		{
			ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].transform.parent = null;
				componentsInChildren[i].Emit(2000);
				Object.Destroy(componentsInChildren[i].gameObject, 1f);
			}
			base.gameObject.SetActive(value: false);
		}
	}
}
