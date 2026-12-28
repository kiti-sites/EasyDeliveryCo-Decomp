using System.Collections.Generic;
using UnityEngine;

public class WireConnection : MonoBehaviour
{
	public bool isBuilding;

	public GameObject transformer;

	[Space]
	public Material wireMaterial;

	public AnimationCurve wireCurve;

	public float hangHeight;

	public int segments = 5;

	[Space]
	public float distanceCutoff = 40f;

	public int level;

	[Space]
	public List<WireConnection> connections;

	private void Start()
	{
		if (!isBuilding)
		{
			Invoke("FormConnections", Mathf.Abs((base.transform.position.x - 500f) / 500f));
		}
		else
		{
			Invoke("FormConnections", 3f);
		}
		if (transformer != null)
		{
			transformer.SetActive(value: false);
		}
	}

	private void FormConnections()
	{
		if (connections.Count == 0)
		{
			WireConnection closestConnection = GetClosestConnection();
			if (closestConnection != null)
			{
				connections.Add(closestConnection);
				CreateWire(closestConnection.transform.position);
				if (isBuilding && closestConnection.transformer != null)
				{
					closestConnection.transformer.SetActive(value: true);
				}
			}
		}
		else
		{
			for (int i = 0; i < connections.Count; i++)
			{
				CreateWire(connections[i].transform.position);
			}
		}
	}

	private void CreateWire(Vector3 other)
	{
		hangHeight += Random.Range(0f, 0.2f);
		GameObject obj = new GameObject("wire");
		obj.transform.position = base.transform.position;
		obj.transform.parent = base.transform;
		LineRenderer lineRenderer = obj.AddComponent<LineRenderer>();
		lineRenderer.material = wireMaterial;
		lineRenderer.startWidth = 0.15f;
		Vector3 vector = other - base.transform.position;
		lineRenderer.positionCount = segments + 1;
		for (int i = 0; i < segments; i++)
		{
			Vector3 position = base.transform.position + vector.normalized * (vector.magnitude / (float)segments * (float)i);
			position += (1f - wireCurve.Evaluate((float)i / (float)segments)) * hangHeight * Vector3.down;
			lineRenderer.SetPosition(i, position);
		}
		lineRenderer.SetPosition(segments, other);
	}

	private WireConnection GetClosestConnection()
	{
		WireConnection result = null;
		float num = distanceCutoff;
		WireConnection[] array = Object.FindObjectsOfType<WireConnection>();
		for (int i = 0; i < array.Length; i++)
		{
			if ((isBuilding || level == array[i].level) && !(base.transform.parent == array[i].transform.parent) && !array[i].isBuilding && (isBuilding || array[i].connections.Count <= 0))
			{
				float num2 = Vector3.Distance(array[i].transform.position, base.transform.position);
				if (!(num2 > distanceCutoff) && num2 < num && !array[i].connections.Contains(this))
				{
					result = array[i];
					num = num2;
				}
			}
		}
		return result;
	}
}
