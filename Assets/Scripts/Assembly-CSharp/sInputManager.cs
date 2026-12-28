using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class sInputManager : MonoBehaviour
{
	public static sInputManager[] players;

	private PlayerInput input;

	private InputAction _movement;

	private InputAction _altMovement;

	private InputAction _select;

	private InputAction _back;

	private InputAction _pause;

	private InputAction _map;

	private InputAction _inventory;

	private InputAction _cameraLook;

	private InputAction _camera;

	private InputAction _reset;

	private InputAction _mouse;

	private InputAction _radio;

	private InputAction _headlights;

	private InputAction _horn;

	public Vector2 driveInput;

	public Vector2 playerInput;

	public Vector2 mouseInput;

	public Vector2 radioInput;

	public float cameraLook;

	public bool radioPressed;

	public bool selectPressed;

	public bool backPressed;

	public bool selectReleased;

	public bool backReleased;

	public bool inventoryPressed;

	public bool inventoryReleased;

	public bool headlightsPressed;

	public bool cameraPressed;

	public bool resetPressed;

	public bool resetHeld;

	public bool pausePressed;

	public bool mapPressed;

	public bool hornPressed;

	[Space]
	public bool lockInput;

	private void Awake()
	{
		List<sInputManager> list = ((players == null) ? new List<sInputManager>() : new List<sInputManager>(players));
		list.Add(this);
		players = list.ToArray();
	}

	private void OnDestroy()
	{
		List<sInputManager> list = new List<sInputManager>(players);
		list.Remove(this);
		players = list.ToArray();
	}

	private void Start()
	{
		input = GetComponent<PlayerInput>();
		AssignActions();
	}

	private void Update()
	{
		GetInput();
		if (lockInput)
		{
			LockInput();
		}
	}

	public bool OnController()
	{
		return input.currentControlScheme != "Keyboard";
	}

	public void AssignActions()
	{
		_movement = input.actions["Movement"];
		_altMovement = input.actions["AltMovement"];
		_select = input.actions["Click"];
		_back = input.actions["Break"];
		_pause = input.actions["Pause"];
		_map = input.actions["Map"];
		_inventory = input.actions["Inventory"];
		_cameraLook = input.actions["Camera"];
		_camera = input.actions["ChangeCamera"];
		_reset = input.actions["Reset"];
		_mouse = input.actions["Mouse"];
		_radio = input.actions["Radio"];
		_headlights = input.actions["Headlights"];
		_horn = input.actions["Horn"];
	}

	private void GetInput()
	{
		driveInput = _movement.ReadValue<Vector2>();
		playerInput = _altMovement.ReadValue<Vector2>();
		mouseInput = _mouse.ReadValue<Vector2>();
		radioInput = _radio.ReadValue<Vector2>();
		cameraLook = _cameraLook.ReadValue<float>();
		radioPressed = _radio.WasPerformedThisFrame();
		selectPressed = _select.WasPressedThisFrame();
		selectReleased = _select.WasReleasedThisFrame();
		backPressed = _back.WasPressedThisFrame();
		backReleased = _back.WasReleasedThisFrame();
		inventoryPressed = _inventory.WasPressedThisFrame();
		inventoryReleased = _inventory.WasReleasedThisFrame();
		headlightsPressed = _headlights.WasPressedThisFrame();
		cameraPressed = _camera.WasPressedThisFrame();
		resetPressed = _reset.WasPressedThisFrame();
		resetHeld = _reset.WasPerformedThisFrame();
		pausePressed = _pause.WasPerformedThisFrame();
		mapPressed = _map.WasPressedThisFrame();
		hornPressed = _horn.WasPerformedThisFrame();
	}

	private void LockInput()
	{
		driveInput = Vector2.zero;
		playerInput = Vector2.zero;
		mouseInput = Vector2.zero;
		radioInput = Vector2.zero;
		cameraLook = 0f;
		radioPressed = false;
		selectPressed = false;
		selectReleased = false;
		backPressed = false;
		backReleased = false;
		inventoryPressed = false;
		inventoryReleased = false;
		headlightsPressed = false;
		cameraPressed = false;
		resetPressed = false;
		resetHeld = false;
		pausePressed = _pause.WasPerformedThisFrame();
		mapPressed = false;
	}

	public string DebugInputs()
	{
		string text = "Inputs:";
		text = text + "\n driveInput - " + driveInput.x + " , " + driveInput.y;
		text = text + "\n playerInput - " + playerInput.x + " , " + playerInput.y;
		text = text + "\n mouseInput - " + mouseInput.x + " , " + mouseInput.y;
		text = text + "\n radioInput - " + radioInput.x + " , " + radioInput.y;
		text = text + "\n cameraLook - " + cameraLook + " , " + cameraLook;
		text += "\n";
		text = text + "\n select - " + _select.IsPressed();
		text = text + "\n back - " + _back.IsPressed();
		text = text + "\n inventory - " + _inventory.IsPressed();
		text = text + "\n headlights - " + _headlights.IsPressed();
		text = text + "\n camera - " + _camera.IsPressed();
		text = text + "\n reset - " + _reset.IsPressed();
		text = text + "\n pause - " + _pause.IsPressed();
		return text + "\n map - " + _map.IsPressed();
	}
}
