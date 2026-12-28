using UnityEngine;

public class sAutopilot : MonoBehaviour
{
	public sPathFinder navigation;

	private sCarController car;

	public float speed = 0.75f;

	public float speedThreashold = 15f;

	public float turnSpeed = 15f;

	public float overThreasholdSpeed = 0.2f;

	public bool autoPilotEnabled;

	public bool togglable;

	private bool dark;

	private sDayNightCycle cycle;

	public float resetTimer;

	private void Start()
	{
		car = navigation.car;
		cycle = Object.FindAnyObjectByType<sDayNightCycle>();
		dark = false;
	}

	private void Update()
	{
		if (togglable && Input.GetKeyDown(KeyCode.Semicolon))
		{
			autoPilotEnabled = !autoPilotEnabled;
		}
		if (autoPilotEnabled)
		{
			DoAutopilot();
			float num = 1f - Mathf.Abs(cycle.time * 2f - 1f);
			if (num < 0.5f && !dark)
			{
				dark = true;
				car.headlights.Toggle();
			}
			else if (num > 0.5f && dark)
			{
				dark = false;
				car.headlights.Toggle();
			}
		}
	}

	private void DoAutopilot()
	{
		sPathFinder.Link link = navigation.currentPath[0];
		sMapNode sMapNode2 = link.from;
		if (Vector3.Distance(car.transform.position, link.to.transform.position) < link.distance + 6f)
		{
			sMapNode2 = link.to;
			link = navigation.currentPath[1 % navigation.currentPath.Count];
		}
		base.transform.position = sMapNode2.transform.position;
		Vector3 normalized = (link.from.transform.position - car.transform.position).normalized;
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < sMapNode2.connections.Count; i++)
		{
			for (int j = 0; j < sMapNode2.connections.Count; j++)
			{
				Vector3 vector = sMapNode2.connections[i].transform.position - sMapNode2.transform.position;
				Vector3 vector2 = sMapNode2.connections[j].transform.position - sMapNode2.transform.position;
				num += Vector3.Angle(vector.normalized, vector2.normalized);
				num2++;
			}
		}
		num /= (float)num2;
		float num3 = num / 180f;
		num3 *= num3;
		float num4 = speedThreashold;
		if (Vector3.Distance(car.transform.position, sMapNode2.transform.position) < 20f && navigation.currentPath.Count > 1)
		{
			num4 = turnSpeed + (speedThreashold - turnSpeed) * num3;
		}
		car.SetBreaking(b: false);
		float y = speed;
		if (car.rb.velocity.magnitude > num4)
		{
			y = overThreasholdSpeed;
		}
		bool num5 = Vector3.Dot(car.rb.velocity.normalized, -normalized) < -0.5f;
		if (car.Airbourne())
		{
			float value = Vector3.SignedAngle(car.transform.up, Vector3.up, car.transform.right);
			y = Mathf.InverseLerp(-180f, 180f, value);
		}
		Vector2 input = new Vector2(0f, y);
		float num6 = Vector3.SignedAngle(to: sMapNode2.transform.position - car.transform.position, from: car.transform.forward, axis: car.transform.up);
		if (Mathf.Abs(num6) > 5f)
		{
			input.x = num6 / 40f;
		}
		if (!NavigationCast(3.5f, 5f))
		{
			input.x += -0.3f;
		}
		if (!NavigationCast(-3.5f, 5f))
		{
			input.x += 0.3f;
		}
		bool flag = !NavigationCast(2.5f, 4f);
		bool flag2 = !NavigationCast(-2.5f, 4f);
		if ((!num5 & flag) && !flag2)
		{
			input.x = -0.6f;
		}
		if ((!num5 & flag2) && !flag)
		{
			input.x = 0.6f;
		}
		if (car.rb.velocity.magnitude < 0.5f || (flag & flag2))
		{
			resetTimer += Time.deltaTime;
		}
		else if (car.rb.velocity.magnitude > 0.5f && (!flag || !flag2))
		{
			resetTimer = 0f;
		}
		if (resetTimer > (float)(car.Airbourne() ? 6 : 5))
		{
			navigation.ResetCar();
		}
		if (!ObstacleCast(1f, 4f))
		{
			input.x += 0.2f;
		}
		if (!ObstacleCast(2f, 4f))
		{
			input.x += 0.4f;
		}
		if (!ObstacleCast(3f, 4f))
		{
			input.x += 0.6f;
		}
		if (!ObstacleCast(-1f, 4f))
		{
			input.x += -0.2f;
		}
		if (!ObstacleCast(-2f, 4f))
		{
			input.x += -0.4f;
		}
		if (!ObstacleCast(-3f, 4f))
		{
			input.x += -0.6f;
		}
		input.x = Mathf.Clamp(input.x, -1f, 1f);
		car.SetInput(input);
	}

	private bool ObstacleCast(float offset, float distance)
	{
		Vector3 position = car.transform.position;
		Vector3 vector = car.transform.forward * distance + car.transform.right * offset;
		bool flag = Physics.Raycast(position, vector, out var _, vector.magnitude, ~LayerMask.GetMask("Car"));
		Debug.DrawRay(position, vector, flag ? Color.white : Color.red);
		return flag;
	}

	private bool NavigationCast(float offset, float distance)
	{
		Vector3 vector = car.transform.position + car.transform.forward * distance + car.transform.right * offset + Vector3.up * 4f;
		Vector3 vector2 = Vector3.down * 8f;
		bool flag = Physics.Raycast(vector, vector2, out var _, vector2.magnitude, LayerMask.GetMask("Road"));
		Debug.DrawRay(vector, vector2, flag ? Color.white : Color.red);
		return flag;
	}
}
