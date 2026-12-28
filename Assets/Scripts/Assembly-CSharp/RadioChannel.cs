using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Radio Channel", menuName = "ScriptableObjects/NewRadioChannel", order = 1)]
public class RadioChannel : ScriptableObject
{
	public float frequency = 99.9f;

	public float signal = 1f;

	[SerializeField]
	private AudioClip[] tracks;

	public AudioClip[] queue;

	public AudioClip[] GetRandomizedClone()
	{
		List<AudioClip> list = tracks.ToList();
		List<AudioClip> list2 = new List<AudioClip>();
		while (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			list2.Add(list[index]);
			list.RemoveAt(index);
		}
		return list2.ToArray();
	}
}
