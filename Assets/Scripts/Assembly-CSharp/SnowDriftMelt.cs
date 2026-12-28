using System.Collections;
using UnityEngine;

public class SnowDriftMelt : MonoBehaviour
{
	public float lifeSpan;

	private void Start()
	{
		lifeSpan = Random.Range(60f, lifeSpan * 60f);
		StartCoroutine(Melt());
	}

	private IEnumerator Melt()
	{
		while (lifeSpan > 0f)
		{
			lifeSpan -= Time.deltaTime;
			yield return null;
		}
		Vector3 startScale = base.transform.localScale;
		float duration = 10f;
		float timer = 0f;
		while (timer < duration)
		{
			timer += Time.deltaTime;
			base.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, timer / duration);
			yield return null;
		}
	}
}
