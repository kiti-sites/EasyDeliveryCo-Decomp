using UnityEngine;

public class FuelPrice : MonoBehaviour
{
	public float costPerLiter = 1.5f;

	private sTransactionNPC npc;

	private sHUD hud;

	private void Start()
	{
		npc = GetComponent<sTransactionNPC>();
		hud = Object.FindFirstObjectByType<sHUD>();
	}

	private void Update()
	{
		npc.price = Mathf.Floor(hud.fuelCapacity - hud.fuel) * costPerLiter;
	}

	public void MakePayment(float cost)
	{
		hud.fuel += cost / costPerLiter;
		hud.SendPayment(cost);
	}
}
