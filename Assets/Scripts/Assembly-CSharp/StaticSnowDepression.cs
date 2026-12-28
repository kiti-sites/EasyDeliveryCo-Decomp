using UnityEngine;

public class StaticSnowDepression : MonoBehaviour
{
	private SnowTracks tracks;

	private void Start()
	{
		tracks = Object.FindObjectOfType<SnowTracks>();
	}

	private void Update()
	{
		tracks.AddDepression(base.transform.position, 0);
	}
}
