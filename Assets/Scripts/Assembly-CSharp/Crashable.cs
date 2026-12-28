using System.Collections;
using UnityEngine;

public class Crashable : MonoBehaviour
{
	[HideInInspector]
	public bool isClone;

	private bool canCollide;

	public bool destroyChildren;

	private void Awake()
	{
		ImpactSFX component = GetComponent<ImpactSFX>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	private void LateUpdate()
	{
		canCollide = true;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!isClone && canCollide)
		{
			MakeRigidbody(collision);
		}
	}

	private void MakeRigidbody(Collision collision)
	{
		canCollide = false;
		GameObject gameObject = Object.Instantiate(base.gameObject, base.transform.position, base.transform.rotation);
		Crashable component = gameObject.GetComponent<Crashable>();
		component.isClone = true;
		component.CancelInvoke();
		Animator component2 = component.GetComponent<Animator>();
		if ((bool)component2)
		{
			component2.enabled = false;
		}
		if (destroyChildren)
		{
			for (int i = 0; i < component.transform.childCount; i++)
			{
				Object.Destroy(component.transform.GetChild(i).gameObject);
			}
		}
		ImpactSFX component3 = gameObject.GetComponent<ImpactSFX>();
		if (component3 != null)
		{
			component3.enabled = true;
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.mass = 0.5f;
		rigidbody.AddForceAtPosition(collision.relativeVelocity * 0.5f, collision.contacts[0].point, ForceMode.VelocityChange);
		component.StartCoroutine(component.Respawn(base.gameObject));
	}

	private IEnumerator Respawn(GameObject og)
	{
		og.SetActive(value: false);
		yield return new WaitForSeconds(8f);
		og.SetActive(value: true);
		Object.Destroy(base.gameObject);
	}
}
