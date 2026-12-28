using System.Collections.Generic;
using UnityEngine;

public class sMapNode : MonoBehaviour
{
	public List<sMapNode> connections;

	public bool destination;

	[HideInInspector]
	public Transform town;
}
