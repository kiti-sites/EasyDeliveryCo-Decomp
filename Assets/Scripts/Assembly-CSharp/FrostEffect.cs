using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FrostEffect : MonoBehaviour
{
	public Material frost;

	public VolumeProfile effects;

	private Vignette vignette;

	private ChromaticAberration chromaticAberration;

	[Space]
	public AnimationCurve vignetteCurve;

	[Space]
	public float startVignette = 0.139f;

	public float endVignette = 0.5f;

	public float startChromaticAberration = 0.972f;

	public float endChromaticAberration = 2f;

	[Space]
	public float frostStart = 3f;

	private bool effectsActive;

	[Space]
	[Range(0f, 1f)]
	public float intensity;

	[Space]
	public AnimationCurve lowPassCurve;

	public AudioLowPassFilter lowPass;

	private void Start()
	{
		effectsActive = effects.TryGet<Vignette>(out vignette) && effects.TryGet<ChromaticAberration>(out chromaticAberration);
		frost.SetFloat("_intensity", 1000f);
	}

	private void Update()
	{
		if (effectsActive)
		{
			vignette.intensity.Override(Mathf.Lerp(startVignette, endVignette, vignetteCurve.Evaluate(intensity)));
			chromaticAberration.intensity.Override(Mathf.Lerp(startChromaticAberration, endChromaticAberration, intensity));
		}
		frost.SetFloat("_Intensity", frostStart + 1f / intensity * (1f / intensity));
		if ((bool)lowPass)
		{
			lowPass.cutoffFrequency = Mathf.Lerp(22000f, 0f, lowPassCurve.Evaluate(intensity));
		}
	}

	private void OnDestroy()
	{
		if (effectsActive)
		{
			vignette.intensity.Override(startVignette);
			chromaticAberration.intensity.Override(startChromaticAberration);
		}
		frost.SetFloat("_Intensity", 1000f);
	}
}
