using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwapControls : MonoBehaviour
{
	public PlayerInput input;

	public bool swapAB;

	private bool oldSwapAB;

	private sControlsDisplay display;

	private void Start()
	{
		swapAB = PlayerPrefs.GetInt("SwapAB", 0) == 1;
		input.actionEvents.ToList();
		display = Object.FindObjectOfType<sControlsDisplay>();
	}

	private void Update()
	{
		if (oldSwapAB != swapAB)
		{
			if (swapAB)
			{
				input.SwitchCurrentActionMap("PlayerABSwap");
			}
			else
			{
				input.SwitchCurrentActionMap("Player");
			}
			List<Rect> frames = display.mappings[0].frames.ToList();
			display.mappings[0].frames = display.mappings[1].frames.ToList();
			display.mappings[1].frames = frames;
			GetComponent<sInputManager>().AssignActions();
		}
		oldSwapAB = swapAB;
	}
}
