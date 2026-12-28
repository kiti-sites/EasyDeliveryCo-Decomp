using UnityEngine;

public class deParent : MonoBehaviour
{
	private void Awake()
	{
		base.transform.DetachChildren();
	}
}
