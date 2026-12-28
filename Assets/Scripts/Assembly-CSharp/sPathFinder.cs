using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class sPathFinder : MonoBehaviour
{
	public class PointAndNode
	{
		public Vector3 point;

		public sMapNode node;

		public PointAndNode(Vector3 point, sMapNode node)
		{
			this.point = point;
			this.node = node;
		}
	}

	[Serializable]
	public class Link
	{
		public sMapNode from;

		public sMapNode to;

		public float distance;

		public Link(sMapNode from, sMapNode to)
		{
			this.from = from;
			this.to = to;
			distance = Vector3.Distance(from.transform.position, to.transform.position);
		}

		public Link()
		{
			distance = float.PositiveInfinity;
		}
	}

	public Transform[] towns;

	public int nTowns = 1;

	public GameObject directionGuide;

	public GameObject destinationMarker;

	public sCarController car;

	[HideInInspector]
	public sMapNode[] nodes;

	public List<ShopInfo> shopNodes;

	public List<sMapNode> destinationNodes;

	[Space]
	public sMapNode start;

	public sMapNode dest;

	public List<Link> currentPath;

	public sMapNode currentClosestNode;

	public sMapNode previousClosestNode;

	private bool resettingCar;

	private void Awake()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Node");
		nodes = new sMapNode[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			nodes[i] = array[i].GetComponent<sMapNode>();
		}
		if (towns.Length == 0)
		{
			GameObject[] array2 = GameObject.FindGameObjectsWithTag("Town");
			towns = new Transform[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				towns[j] = array2[j].transform;
			}
		}
		shopNodes = new List<ShopInfo>();
		destinationNodes = new List<sMapNode>();
		for (int k = 0; k < nodes.Length; k++)
		{
			if (nodes[k].destination)
			{
				destinationNodes.Add(nodes[k]);
			}
			ShopInfo component = nodes[k].transform.GetComponent<ShopInfo>();
			if ((bool)component)
			{
				shopNodes.Add(component);
			}
			nodes[k].town = ClosestTown(nodes[k].transform.position);
		}
		GetRandomPath();
		car.navigation = this;
	}

	private void Update()
	{
		PointAndNode pointAndNode = ClosestPointOnGraph(car.transform.position);
		if (pointAndNode.node != currentClosestNode && !car.Airbourne())
		{
			previousClosestNode = currentClosestNode;
			currentClosestNode = pointAndNode.node;
			if (previousClosestNode == null)
			{
				previousClosestNode = currentClosestNode;
			}
			PathTowardsDestination();
		}
	}

	public void InvokeResetCar(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			ResetCar();
		}
	}

	public void ResetCar()
	{
		if (!resettingCar)
		{
			resettingCar = true;
			sHUD sHUD2 = UnityEngine.Object.FindFirstObjectByType<sHUD>();
			if ((bool)sHUD2)
			{
				sHUD2.DipToBlack(1f);
			}
			Invoke("DoResetCar", 0.15f);
		}
	}

	private void DoResetCar()
	{
		currentClosestNode = previousClosestNode;
		car.transform.position = currentClosestNode.transform.position;
		if (currentClosestNode.GetComponent<ShopInfo>() != null)
		{
			car.transform.position += Vector3.forward * 4f;
		}
		car.rb.position = currentClosestNode.transform.position;
		PathTowardsDestination();
		if (currentPath.Count > 0)
		{
			car.transform.LookAt(currentPath[0].to.transform.position);
		}
		car.FlipCar();
		sCharacterInteraction sCharacterInteraction2 = UnityEngine.Object.FindFirstObjectByType<sCharacterInteraction>();
		if ((bool)sCharacterInteraction2)
		{
			sCharacterInteraction2.ResetGuy();
		}
		resettingCar = false;
	}

	public Transform ClosestTown(Vector3 point)
	{
		Transform transform = towns[0];
		for (int i = 1; i < towns.Length; i++)
		{
			if (Vector3.Distance(point, towns[i].position) < Vector3.Distance(point, transform.position))
			{
				transform = towns[i];
			}
		}
		return transform;
	}

	public float DistanceOnGraph(Vector3 point1, Vector3 point2)
	{
		sMapNode node = ClosestPointOnGraph(point1).node;
		sMapNode node2 = ClosestPointOnGraph(point2).node;
		if (node == node2)
		{
			return 0f;
		}
		return PathLength(FindPath(node, node2, new List<sMapNode>(), 0));
	}

	private void GetRandomPath()
	{
		start = shopNodes[0].node;
		dest = destinationNodes[0];
		currentPath = FindPath(start, dest, new List<sMapNode>(), 0);
	}

	public void PathTowardsDestination()
	{
		if (!(dest == null) && !(currentClosestNode == dest))
		{
			currentPath = FindPath(currentClosestNode, dest, new List<sMapNode>(), 0);
		}
	}

	public void SetDestination(sMapNode node)
	{
		if (!(dest == node))
		{
			if (dest != null && dest.transform.childCount > 0)
			{
				UnityEngine.Object.Destroy(dest.transform.GetChild(0).gameObject);
			}
			dest = node;
			UnityEngine.Object.Instantiate(destinationMarker, dest.transform);
		}
	}

	public float DistanceToDestination()
	{
		float num = PathLength(currentPath);
		Link link = currentPath[0];
		sMapNode sMapNode2 = link.from;
		if (Vector3.Distance(car.transform.position, link.to.transform.position) < link.distance)
		{
			sMapNode2 = link.to;
			num -= link.distance;
		}
		return num + Vector3.Distance(car.transform.position, sMapNode2.transform.position);
	}

	public PointAndNode ClosestPointOnGraph(Vector3 point)
	{
		Vector3 vector = new Vector3(0f, float.PositiveInfinity, 0f);
		sMapNode node = null;
		sMapNode[] array = nodes;
		foreach (sMapNode node2 in array)
		{
			PointAndNode pointAndNode = ClosestPointOnNodePath(point, node2);
			if (Vector3.Distance(point, pointAndNode.point) < Vector3.Distance(point, vector))
			{
				vector = pointAndNode.point;
				node = pointAndNode.node;
			}
		}
		return new PointAndNode(vector, node);
	}

	private PointAndNode ClosestPointOnNodePath(Vector3 point, sMapNode node)
	{
		Vector3 vector = point - node.transform.position;
		Vector3 vector2 = new Vector3(0f, float.PositiveInfinity, 0f);
		sMapNode node2 = node;
		for (int i = 0; i < node.connections.Count; i++)
		{
			Vector3 vector3 = node.connections[i].transform.position - node.transform.position;
			Vector3 vector4 = Vector3.Project(vector, vector3.normalized);
			vector4 = Vector3.ClampMagnitude(vector4, vector3.magnitude);
			if (Vector3.Dot(vector3.normalized, vector4.normalized) < 0f)
			{
				vector4 *= 0f;
			}
			Vector3 vector5 = vector4 + node.transform.position;
			if (Vector3.Distance(point, vector5) < Vector3.Distance(point, vector2))
			{
				vector2 = vector5;
				node2 = ((vector4.magnitude < vector3.magnitude / 2f) ? node : node.connections[i]);
			}
		}
		return new PointAndNode(vector2, node2);
	}

	public static List<Link> FindPath(sMapNode start, sMapNode dest, List<sMapNode> visited, int depth)
	{
		if (depth > 2000)
		{
			Debug.LogError("Max depth reached :(");
			return new List<Link>
			{
				new Link()
			};
		}
		visited = new List<sMapNode>(visited);
		visited.Add(start);
		List<Link>[] array = new List<Link>[start.connections.Count];
		for (int i = 0; i < start.connections.Count; i++)
		{
			sMapNode sMapNode2 = start.connections[i];
			if (!visited.Contains(sMapNode2))
			{
				array[i] = new List<Link>
				{
					new Link(start, sMapNode2)
				};
				if (sMapNode2 != dest)
				{
					array[i].AddRange(FindPath(sMapNode2, dest, visited, depth + 1));
				}
			}
		}
		List<Link> list = new List<Link>
		{
			new Link()
		};
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] != null && PathLength(array[j]) < PathLength(list))
			{
				list = array[j];
			}
		}
		return list;
	}

	public static float PathLength(List<Link> path)
	{
		float num = 0f;
		foreach (Link item in path)
		{
			num += item.distance;
		}
		return num;
	}
}
