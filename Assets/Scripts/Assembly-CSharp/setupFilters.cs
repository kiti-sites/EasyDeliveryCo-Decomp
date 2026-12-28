using UnityEngine;

public class setupFilters : MonoBehaviour
{
	private SEF_Equalizer myEq;

	private SEF_reverb myRev;

	private SEF_delay myDelay;

	private SEF_tremolo myTremolo;

	private SEF_biquad myBiquad;

	private SEF_highpass myHigh;

	private SEF_lowpass myLow;

	private static string[] stages = new string[3] { "1 stage", "2 stages", "3 stages" };

	private void OnGUI()
	{
		GUI.Box(new Rect(10f, 10f, 170f, 300f), "Equalizer");
		myEq.filterOn = GUI.Toggle(new Rect(15f, 35f, 170f, 20f), myEq.filterOn, "ON/OFF");
		myEq.lowFreq = GUI.VerticalSlider(new Rect(35f, 70f, 10f, 200f), myEq.lowFreq, 2f, 0f);
		myEq.midFreq = GUI.VerticalSlider(new Rect(85f, 70f, 10f, 200f), myEq.midFreq, 2f, 0f);
		myEq.highFreq = GUI.VerticalSlider(new Rect(135f, 70f, 10f, 200f), myEq.highFreq, 2f, 0f);
		GUI.Label(new Rect(25f, 270f, 100f, 25f), "Low");
		GUI.Label(new Rect(75f, 270f, 100f, 25f), "Mid");
		GUI.Label(new Rect(125f, 270f, 100f, 25f), "High");
		GUI.Box(new Rect(200f, 10f, 240f, 150f), "Reverb");
		myRev.filterOn = GUI.Toggle(new Rect(215f, 35f, 240f, 20f), myRev.filterOn, "ON/OFF");
		GUI.Label(new Rect(215f, 60f, 100f, 25f), "Delay");
		myRev.delaySeconds = GUI.HorizontalSlider(new Rect(260f, 65f, 170f, 20f), myRev.delaySeconds, 0f, 0.5f);
		GUI.Label(new Rect(215f, 85f, 100f, 25f), "Decay");
		myRev.decay = GUI.HorizontalSlider(new Rect(260f, 90f, 170f, 20f), myRev.decay, 0f, 1f);
		myRev.stages = GUI.SelectionGrid(new Rect(210f, 120f, 230f, 20f), myRev.stages - 1, stages, stages.Length, GUI.skin.toggle) + 1;
		GUI.Box(new Rect(460f, 10f, 240f, 150f), "Delay");
		myDelay.filterOn = GUI.Toggle(new Rect(475f, 35f, 240f, 20f), myDelay.filterOn, "ON/OFF");
		GUI.Label(new Rect(475f, 60f, 100f, 25f), "Samples");
		myDelay.sampesInDelay = (int)GUI.HorizontalSlider(new Rect(535f, 65f, 150f, 20f), myDelay.sampesInDelay, 0f, 150f);
		GUI.Label(new Rect(475f, 85f, 100f, 25f), "Blend");
		myDelay.delayBlend = GUI.HorizontalSlider(new Rect(535f, 90f, 150f, 20f), myDelay.delayBlend, 0f, 2f);
		GUI.Label(new Rect(475f, 110f, 100f, 25f), "Delay vol");
		myDelay.delayVolume = GUI.HorizontalSlider(new Rect(535f, 115f, 150f, 20f), myDelay.delayVolume, 0f, 2f);
		GUI.Label(new Rect(475f, 135f, 100f, 25f), "Feedback");
		myDelay.feedbackVolume = GUI.HorizontalSlider(new Rect(535f, 140f, 150f, 20f), myDelay.feedbackVolume, 0f, 1f);
		GUI.Box(new Rect(200f, 170f, 240f, 140f), "Tremolo");
		myTremolo.filterOn = GUI.Toggle(new Rect(215f, 195f, 240f, 20f), myTremolo.filterOn, "ON/OFF");
		GUI.Label(new Rect(215f, 220f, 100f, 25f), "Depth");
		myTremolo.depth = GUI.HorizontalSlider(new Rect(260f, 225f, 170f, 20f), myTremolo.depth, 0f, 3f);
		GUI.Label(new Rect(215f, 245f, 100f, 25f), "Rate");
		myTremolo.effectRate = (int)GUI.HorizontalSlider(new Rect(260f, 250f, 170f, 20f), myTremolo.effectRate, 2000f, 8000f);
		GUI.Box(new Rect(460f, 170f, 240f, 140f), "Bi Quad");
		myBiquad.filterOn = GUI.Toggle(new Rect(475f, 195f, 240f, 20f), myBiquad.filterOn, "ON/OFF");
		GUI.Label(new Rect(475f, 220f, 100f, 25f), "Cutoff");
		myBiquad.cutoffFrequency = (int)GUI.HorizontalSlider(new Rect(535f, 225f, 150f, 20f), myBiquad.cutoffFrequency, 20f, 10000f);
		GUI.Label(new Rect(475f, 245f, 100f, 25f), "Reson.");
		myBiquad.resonance = GUI.HorizontalSlider(new Rect(535f, 250f, 150f, 20f), myBiquad.resonance, -25f, 25f);
		GUI.Box(new Rect(720f, 10f, 240f, 150f), "High Pass");
		myHigh.filterOn = GUI.Toggle(new Rect(735f, 35f, 240f, 20f), myHigh.filterOn, "ON/OFF");
		GUI.Label(new Rect(735f, 60f, 100f, 25f), "Cutoff");
		myHigh.cutoffFrequency = (int)GUI.HorizontalSlider(new Rect(795f, 65f, 150f, 20f), myHigh.cutoffFrequency, 5f, 1500f);
		GUI.Label(new Rect(735f, 85f, 100f, 25f), "Reson.");
		myHigh.resonance = GUI.HorizontalSlider(new Rect(795f, 90f, 150f, 20f), myHigh.resonance, 0.1f, 1.41421f);
		GUI.Box(new Rect(720f, 170f, 240f, 140f), "Low Pass");
		myLow.filterOn = GUI.Toggle(new Rect(735f, 195f, 240f, 20f), myLow.filterOn, "ON/OFF");
		GUI.Label(new Rect(735f, 220f, 100f, 25f), "Cutoff");
		myLow.cutoffFrequency = (int)GUI.HorizontalSlider(new Rect(795f, 225f, 150f, 20f), myLow.cutoffFrequency, 100f, 5000f);
		GUI.Label(new Rect(735f, 245f, 100f, 25f), "Reson.");
		myLow.resonance = GUI.HorizontalSlider(new Rect(795f, 250f, 150f, 20f), myLow.resonance, 0.1f, 1.41421f);
	}

	private void Start()
	{
		myEq = base.gameObject.GetComponent<SEF_Equalizer>();
		myEq.filterOn = true;
		myRev = base.gameObject.GetComponent<SEF_reverb>();
		myRev.filterOn = false;
		myDelay = base.gameObject.GetComponent<SEF_delay>();
		myDelay.filterOn = false;
		myTremolo = base.gameObject.GetComponent<SEF_tremolo>();
		myTremolo.filterOn = false;
		myBiquad = base.gameObject.GetComponent<SEF_biquad>();
		myBiquad.filterOn = false;
		myHigh = base.gameObject.GetComponent<SEF_highpass>();
		myHigh.filterOn = false;
		myLow = base.gameObject.GetComponent<SEF_lowpass>();
		myLow.filterOn = false;
		GetComponent<AudioSource>().Play();
	}

	private void Update()
	{
	}
}
