using UnityEngine;

public class NoChildrenKiller : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (base.transform.childCount == 0)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
