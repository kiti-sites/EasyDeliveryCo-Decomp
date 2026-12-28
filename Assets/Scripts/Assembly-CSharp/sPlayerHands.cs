using UnityEngine;

public class sPlayerHands : MonoBehaviour
{
	public GameObject leftHand;

	public GameObject rightHand;

	private sItemManager inventory;

	private sCharacterController cc;

	private sCharacterInteraction guy;

	private Vector3 target;

	private Transform leftHandTarget;

	private Transform startPivot;

	private void Start()
	{
		inventory = GetComponentInChildren<sItemManager>();
		guy = GetComponent<sCharacterInteraction>();
		cc = GetComponent<sCharacterController>();
		startPivot = new GameObject("handRestTarget").transform;
		startPivot.parent = rightHand.transform.parent;
		startPivot.localPosition = rightHand.transform.localPosition;
	}

	private void Update()
	{
		if (guy.holdingPackage)
		{
			target = guy.packagePoint.position + base.transform.right * -0.4f - base.transform.up * 0.2f;
		}
		else if (inventory.holdingItem)
		{
			target = inventory.heldItem.transform.position + base.transform.right * -0.15f + base.transform.forward * 0.1f;
		}
		else if (cc.animator.GetBool("Move"))
		{
			target = startPivot.position + base.transform.right * -0.1f + base.transform.up * 0.2f;
		}
		else if (inventory.interacted)
		{
			target = inventory.hands.transform.position + base.transform.right * -0.2f + base.transform.up * 0.1f + base.transform.forward * -1f;
		}
		else
		{
			target = startPivot.position;
		}
		float num = (inventory.holdingItem ? 40 : 4);
		rightHand.transform.position = Vector3.Lerp(rightHand.transform.position, target, Time.deltaTime * num);
		Vector3 localPosition = rightHand.transform.localPosition;
		localPosition.x *= -1f;
		if ((bool)leftHandTarget)
		{
			leftHand.transform.position = leftHandTarget.position;
		}
		else
		{
			leftHand.transform.localPosition = localPosition;
		}
	}

	public void DisableLeftHand()
	{
		leftHandTarget = null;
	}

	public void SetLeftHand(Transform point)
	{
		leftHandTarget = point;
	}
}
