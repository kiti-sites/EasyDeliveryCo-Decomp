using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
	public static SceneTransition instance;

	public AnimationCurve alpha;

	public float transitionDuration = 1f;

	private SpriteRenderer sr;

	public static bool loadingScene;

	private void Awake()
	{
		instance = this;
		loadingScene = false;
	}

	private void Start()
	{
		sr = GetComponent<SpriteRenderer>();
		StartCoroutine(fadeIn());
	}

	private IEnumerator fadeIn()
	{
		float time = 0f;
		while (time < transitionDuration)
		{
			time += Time.unscaledDeltaTime;
			Color black = Color.black;
			black.a = alpha.Evaluate(time / transitionDuration);
			sr.color = black;
			yield return null;
		}
	}

	private IEnumerable fadeOut()
	{
		yield return fadeOut(-1);
	}

	private IEnumerator fadeOut(int scene)
	{
		AsyncOperation load = null;
		if (scene >= 0)
		{
			load = SceneManager.LoadSceneAsync(scene);
			load.allowSceneActivation = false;
		}
		float time = transitionDuration;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			Color black = Color.black;
			black.a = alpha.Evaluate(time / transitionDuration);
			sr.color = black;
			yield return null;
		}
		if (load != null)
		{
			while (load.progress < 0.9f)
			{
				yield return null;
			}
			if (PauseSystem.paused)
			{
				PauseSystem.pauseSystem.TogglePaused();
			}
			load.allowSceneActivation = true;
		}
	}

	public static void LoadScene(int scene)
	{
		if (!loadingScene && !(instance == null))
		{
			loadingScene = true;
			instance.StartCoroutine(instance.fadeOut(scene));
		}
	}
}
