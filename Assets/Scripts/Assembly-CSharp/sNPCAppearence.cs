using UnityEngine;

public class sNPCAppearence : MonoBehaviour
{
	[SerializeField]
	private Transform head;

	[SerializeField]
	private Transform body;

	private sCarController car;

	private sCharacterController guy;

	[Space]
	public bool changeTexture = true;

	[Space]
	public Texture texture;

	public int npcIndex;

	private void Start()
	{
		car = Object.FindAnyObjectByType<sCarController>();
		guy = Object.FindAnyObjectByType<sCharacterController>();
		if (changeTexture)
		{
			sNPCInformation sNPCInformation2 = Object.FindObjectOfType<sNPCInformation>();
			texture = sNPCInformation2.npcData[npcIndex].texture;
			head.GetComponentInChildren<Renderer>().material.SetTexture("_BaseMap", texture);
			body.GetComponent<Renderer>().material.SetTexture("_BaseMap", texture);
		}
	}

	private void Update()
	{
		if (car.GuyActive)
		{
			head.LookAt(guy.transform.position + Vector3.up);
		}
		else
		{
			head.LookAt(car.transform);
		}
	}
}
