using System.Collections;
using UnityEngine;

public class ProximityPay : MonoBehaviour
{
	public sHUD hud;

	public float price;

	public GameObject[] toEnable;

	private void Start()
	{
		if (hud.money >= price)
		{
			Pay();
		}
		else
		{
			StartCoroutine(WaitToPay());
		}
	}

	private void Update()
	{
	}

	private IEnumerator WaitToPay()
	{
		yield return new WaitUntil(() => CarNotInRange(base.transform));
		yield return new WaitUntil(() => hud.money >= price);
		yield return WaitUntilCarInRange(base.transform, 0.5f);
		Pay();
	}

	private IEnumerator WaitUntilCarInRange(Transform t, float delay)
	{
		float timer = 0f;
		while (true)
		{
			if (Vector3.Distance(hud.navigation.car.transform.position, t.position) < 5f)
			{
				if (hud.navigation.car.rb.velocity.magnitude < 0.2f)
				{
					timer += Time.deltaTime;
				}
			}
			else
			{
				timer = 0f;
			}
			if (!(timer > delay))
			{
				yield return null;
				continue;
			}
			break;
		}
	}

	private void Pay()
	{
		Invoke("SendPayment", 1f);
		hud.navigation.nTowns++;
		EnableGameObjects(toEnable);
	}

	private void SendPayment()
	{
		hud.SendPayment(price);
	}

	private bool CarNotInRange(Transform t)
	{
		return Vector3.Distance(hud.navigation.car.transform.position, t.position) > 6f;
	}

	private void EnableGameObjects(GameObject[] gameObjects)
	{
		for (int i = 0; i < gameObjects.Length; i++)
		{
			gameObjects[i].SetActive(value: true);
		}
	}
}
