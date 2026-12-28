using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ScreenSystem : MonoBehaviour
{
	[HideInInspector]
	public MiniRenderer R;

	private Texture RspriteSheet;

	[Header("Programs")]
	public ScreenProgram[] programs;

	public int programIndex;

	public int targetIndex;

	[Header("Transition")]
	public Camera menuCamera;

	private CameraPause gameCameraPause;

	public static Vector2 mouse;

	public static Vector2 oldMouse;

	[HideInInspector]
	public bool pmouseButton;

	[HideInInspector]
	public bool mouseButton;

	[HideInInspector]
	public bool mouseButtonDown;

	[HideInInspector]
	public bool mouseButtonUp;

	[HideInInspector]
	public float mouseScrollDelta;

	[HideInInspector]
	public bool pbackButton;

	[HideInInspector]
	public bool backButton;

	[HideInInspector]
	public bool backButtonDown;

	private bool willResume;

	public VolumeProfile effects;

	private LensDistortion distortionEffect;

	private bool distortionEffectActive;

	public SpriteRenderer backdrop;

	public bool pauseGameCamera;

	[Space]
	public float transitionDuration;

	public AnimationCurve distortionTransition;

	public AnimationCurve backdropTransition;

	public Color backdropStart;

	public Color backdropEnd;

	private float transition;

	private float deltaTime;

	private Vector2 joystickInput;

	public bool joyStickControlling;

	public Vector2 dpadInput;

	public TextAsset versionNumberFile;

	[HideInInspector]
	public string versionNumber;

	private ScreenProgram program => programs[programIndex];

	private void Awake()
	{
		// Reconstruction fix: effects profile may be unassigned in exported scenes.
		distortionEffectActive = effects != null && effects.TryGet<LensDistortion>(out distortionEffect);
	}

	private void Update()
	{
		deltaTime = Time.unscaledDeltaTime;
		AssignInput();
		if (!joyStickControlling)
		{
			mouseButton = Input.GetMouseButton(0);
		}
		mouseScrollDelta += Input.mouseScrollDelta.y;
		// Reconstruction fix: version file may be unassigned in exported scenes.
		versionNumber = versionNumberFile != null ? versionNumberFile.text : versionNumber;
	}

	public void Init(MiniRenderer mr)
	{
		R = mr;
		RspriteSheet = R.spriteSheet;
		for (int i = 0; i < programs.Length; i++)
		{
			programs[i].R = R;
			programs[i].Setup();
			programs[i].screenSystem = this;
		}
	}

	public void FrameUpdate()
	{
		mouseButtonDown = mouseButton && !pmouseButton;
		mouseButtonUp = pmouseButton && !mouseButton;
		backButtonDown = backButton && !pbackButton;
		DoTransition();
		if (PauseSystem.paused)
		{
			Vector2 vector = GetMouse();
			if (vector != oldMouse)
			{
				oldMouse = vector;
				mouse = vector;
				joyStickControlling = false;
			}
			if (joyStickControlling)
			{
				mouse += 200f * Time.unscaledDeltaTime * joystickInput;
				mouse.x = Mathf.Clamp(mouse.x, 0f, R.width);
				mouse.y = Mathf.Clamp(mouse.y, 0f, R.height);
			}
			if (mouse.x > 0f && mouse.x < (float)R.width && mouse.y > 0f && mouse.y < (float)R.height)
			{
				Cursor.visible = false;
			}
			else
			{
				Cursor.visible = true;
			}
			ScreenProgram[] array = programs;
			foreach (ScreenProgram obj in array)
			{
				obj.mouse = mouse;
				obj.mouseButton = mouseButton;
				obj.mouseButtonDown = mouseButtonDown;
				obj.mouseButtonUp = mouseButtonUp;
				obj.mouseScrollDelta = mouseScrollDelta * 4f;
				obj.dpad = dpadInput;
				obj.controller = joyStickControlling;
				obj.backButtonDown = backButtonDown;
			}
			mouseScrollDelta = 0f;
			if (program.spriteSheet != null)
			{
				R.spriteSheet = program.spriteSheet;
			}
			if (willResume)
			{
				program.Resume();
				willResume = false;
			}
			program.Draw();
			R.spriteSheet = RspriteSheet;
			program.DrawWindow();
			R.Display();
			program.pmouse = mouse;
			pbackButton = backButton;
			pmouseButton = mouseButton;
			dpadInput = default;
		}
	}

	private void DoTransition()
	{
		if (PauseSystem.paused)
		{
			if (transition < transitionDuration)
			{
				transition += deltaTime;
			}
			else
			{
				transition = transitionDuration;
			}
		}
		else if (transition > 0f)
		{
			transition -= deltaTime;
		}
		else
		{
			transition = 0f;
		}
		// Reconstruction fixes: distortion effect / backdrop may be missing after export.
		if (distortionEffect != null && distortionTransition != null)
		{
			float b = distortionTransition.Evaluate(transition / transitionDuration) * 1.5f;
			float a = (float)distortionEffect.intensity;
			float num = 35f;
			distortionEffect.intensity.Override(Mathf.Lerp(a, b, deltaTime * num));
		}
		if (backdrop != null && backdropTransition != null)
		{
			backdrop.color = Color.Lerp(backdropStart, backdropEnd, backdropTransition.Evaluate(transition / transitionDuration));
		}
	}

	private Vector2 GetMouse()
	{
		Vector3 position = menuCamera.ScreenToWorldPoint(Input.mousePosition + Vector3.forward * base.transform.localPosition.z);
		Vector3 vector = base.transform.InverseTransformPoint(position);
		return new Vector2((vector.x + 0.5f) * (float)R.width, (0f - vector.y + 0.5f) * (float)R.height);
	}

	private void AssignInput()
	{
		// Reconstruction fix: player may not be registered yet / at all in exported scenes.
		if (sInputManager.players == null || sInputManager.players.Length == 0 || sInputManager.players[0] == null)
		{
			return;
		}
		joystickInput = sInputManager.players[0].mouseInput;
		joystickInput.y *= -1f;
		if ((double)joystickInput.magnitude > 0.1)
		{
			joyStickControlling = true;
		}
		if (sInputManager.players[0].selectPressed)
		{
			mouseButton = true;
		}
		if (sInputManager.players[0].selectReleased)
		{
			mouseButton = false;
		}
		if (sInputManager.players[0].backPressed)
		{
			backButton = true;
		}
		if (sInputManager.players[0].backReleased)
		{
			backButton = false;
		}
		if (sInputManager.players[0].mapPressed)
		{
			SetMenu(0);
			OpenMenu();
		}
		if (sInputManager.players[0].pausePressed)
		{
			SetMenu(1);
			OpenMenu();
		}
	}

	public void Resume(int index)
	{
		programIndex = index;
		willResume = true;
	}

	public void OpenMenu(InputAction.CallbackContext context)
	{
		if (context.canceled)
		{
			OpenMenu();
		}
	}

	public void OpenMenu()
	{
		if (!PauseSystem.paused)
		{
			PauseSystem.pauseSystem.TogglePaused();
		}
		else if (targetIndex == programIndex)
		{
			PauseSystem.pauseSystem.TogglePaused();
		}
		else
		{
			PauseSystem.pauseSystem.TogglePaused();
			PauseSystem.pauseSystem.Invoke("TogglePaused", 0.1f);
		}
		Resume(targetIndex);
	}

	public void SetMenu(int index)
	{
		targetIndex = index;
	}
}
