using UnityEngine;

public class ShopInfo : MonoBehaviour
{
	public GameObject storeFront;

	public Texture shopOwnerTexture;

	public AudioClip shopKeeperVoice;

	public int shopKeeperIndex;

	[Header("Payloads")]
	public GameObject[] payloads;

	[HideInInspector]
	public sMapNode node;

	private void Awake()
	{
		node = GetComponent<sMapNode>();
	}
}
