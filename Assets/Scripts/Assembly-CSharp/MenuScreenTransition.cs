using UnityEngine;

public class MenuScreenTransition : MonoBehaviour
{
	public float transitionDuration;

	public GameObject screen;

	public SpriteRenderer backdrop;

	public AnimationCurve backdropTransition;

	public Color backdropStart;

	public Color backdropEnd;

	private float transitonTimer;

	private void Update()
	{
		if (PauseSystem.paused)
		{
			transitonTimer += 1f / transitionDuration * Time.unscaledDeltaTime;
		}
		else
		{
			transitonTimer -= 1f / transitionDuration * Time.unscaledDeltaTime;
		}
		if (transitonTimer < 0f)
		{
			transitonTimer = 0f;
		}
		if (transitonTimer > transitionDuration)
		{
			transitonTimer = transitionDuration;
		}
		if (transitonTimer < transitionDuration * 0.5f && screen.activeSelf)
		{
			screen.SetActive(value: false);
		}
		if (transitonTimer > transitionDuration * 0.5f && !screen.activeSelf)
		{
			screen.SetActive(value: true);
		}
		backdrop.color = Color.Lerp(backdropStart, backdropEnd, backdropTransition.Evaluate(transitonTimer / transitionDuration));
	}
}
