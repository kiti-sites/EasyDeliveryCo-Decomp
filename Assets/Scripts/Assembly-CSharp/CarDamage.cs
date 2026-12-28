using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarDamage : MonoBehaviour
{
	public float minVelocity;

	public float maxVelocity;

	public float damagePerHit;

	public float damage;

	public float deadVelocity = 50f;

	private Material carMat;

	[SerializeField]
	private GameObject model;

	[SerializeField]
	private GameObject destroyedView;

	[SerializeField]
	private Transform camTarget;

	private Vector3 camTargetStartPosition;

	[SerializeField]
	private AudioClip explodeSound;

	private Color carColor;

	private bool destroyed;

	private sCarController car;

	private void Start()
	{
		carMat = model.GetComponent<MeshRenderer>().material;
		carColor = carMat.GetColor("_BaseColor");
		camTargetStartPosition = camTarget.localPosition;
		car = GetComponent<sCarController>();
	}

	private void Update()
	{
		if (sInputManager.players[0].resetHeld)
		{
			Kill();
		}
		damage = Mathf.Clamp01(damage);
		carMat.SetFloat("_Damage", damage * 0.15f);
		if (damage >= 1f && !destroyed)
		{
			destroyed = true;
			StartCoroutine(DoDestroy());
		}
	}

	public void Kill(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			Kill();
		}
	}

	public void Kill()
	{
		damage = 1f;
	}

	private IEnumerator DoDestroy()
	{
		destroyedView.SetActive(value: true);
		carMat.SetColor("_BaseColor", Color.black);
		destroyedView.GetComponentInChildren<AudioSource>().PlayOneShot(explodeSound);
		sCameraController cam = car.carCamera.GetComponentInParent<sCameraController>();
		bool wasFirstPerson = cam.firstPerson;
		cam.firstPersonMode = false;
		cam.firstPerson = false;
		camTarget.parent = null;
		yield return new WaitForSeconds(1f);
		Object.FindObjectOfType<sPathFinder>().ResetCar();
		yield return new WaitForSeconds(0.5f);
		destroyedView.SetActive(value: false);
		carMat.SetColor("_BaseColor", carColor);
		damage = 0f;
		camTarget.parent = car.transform;
		camTarget.localPosition = camTargetStartPosition;
		cam.firstPerson = wasFirstPerson;
		cam.firstPersonMode = wasFirstPerson;
		cam.ResetFacing();
		destroyed = false;
	}

	private bool CheckDeadVelocity(Vector3 vel)
	{
		vel = new Vector3(vel.x * 0.5f, vel.y, vel.z * 0.5f);
		float num = Vector3.Dot(base.transform.up, Vector3.up);
		float num2 = deadVelocity + 5f * num - car.rb.angularVelocity.magnitude + (float)((!car.Airbourne()) ? 5 : 0);
		return vel.magnitude > num2;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (base.enabled)
		{
			float magnitude = collision.relativeVelocity.magnitude;
			if (CheckDeadVelocity(collision.relativeVelocity))
			{
				damage = 1f;
			}
			if (magnitude > minVelocity)
			{
				float num = Mathf.Clamp01(magnitude / maxVelocity) * damagePerHit;
				carMat.SetFloat("_NoiseSeed", carMat.GetFloat("_NoiseSeed") + num);
				damage += num;
			}
		}
	}
}
