using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class PauseSystem : MonoBehaviour
{
	public static PauseSystem pauseSystem;

	public static bool paused;

	public Camera mainCamera;

	[Header("Settings")]
	[Range(40f, 80f)]
	public static float FOV = 70f;

	public float FOVmin = 40f;

	public float FOVmax = 80f;

	[Range(2f, 6f)]
	public static float mouseSensitivity = 4f;

	public float mouseSensitivityMin = 1f;

	public float mouseSensitivityMax = 7f;

	public static float musicVol = 0.5f;

	public static float sfxVol = 0.5f;

	public static float masterVol = 0.5f;

	public AudioMixer masterMix;

	[Space]
	public bool pauseTime = true;

	public static bool IsMouseOverGameWindow
	{
		get
		{
			Vector3 mousePosition = Input.mousePosition;
			if (!(0f > mousePosition.x) && !(0f > mousePosition.y) && !((float)Screen.width < mousePosition.x))
			{
				return !((float)Screen.height < mousePosition.y);
			}
			return false;
		}
	}

	private void Awake()
	{
		if (pauseSystem == null)
		{
			pauseSystem = this;
		}
	}

	private void Start()
	{
		mainCamera = Camera.main;
		LoadSettings();
		UpdateMasterVolume(masterVol);
		UpdateMusicVolume(musicVol);
		UpdateSfxVolume(sfxVol);
	}

	private void Update()
	{
		if (IsMouseOverGameWindow)
		{
			Cursor.visible = false;
		}
		else
		{
			Cursor.visible = true;
		}
	}

	public void QuitGame()
	{
		Application.Quit();
	}

	public void GotoMainMenu()
	{
		if (paused)
		{
			TogglePaused();
		}
		SceneTransition.LoadScene(0);
	}

	public void ReloadScene()
	{
		if (paused)
		{
			TogglePaused();
		}
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}

	public void CloseGame()
	{
		Application.Quit();
	}

	public void TogglePaused()
	{
		Cursor.visible = true;
		if (pauseTime)
		{
			Time.timeScale = (paused ? 1 : 0);
		}
		paused = !paused;
	}

	public void SetActivePause(bool state)
	{
	}

	private void SaveSetting(string setting)
	{
		float value = (float)GetType().GetField(setting).GetValue(this);
		PlayerPrefs.SetFloat(setting, value);
	}

	private void SaveSettings()
	{
		SaveSetting("FOV");
		SaveSetting("mouseSensitivity");
		SaveSetting("masterVol");
		SaveSetting("musicVol");
		SaveSetting("sfxVol");
	}

	private void LoadSetting(string setting)
	{
		float num = PlayerPrefs.GetFloat(setting, (float)GetType().GetField(setting).GetValue(this));
		GetType().GetField(setting).SetValue(this, num);
	}

	private void LoadSettings()
	{
		LoadSetting("FOV");
		LoadSetting("mouseSensitivity");
		LoadSetting("masterVol");
		LoadSetting("musicVol");
		LoadSetting("sfxVol");
	}

	public void SetFullscreen(bool value)
	{
		Resolution resolution = Screen.resolutions[Screen.resolutions.Length - 2];
		if (!value)
		{
			resolution = Screen.resolutions[Screen.resolutions.Length - 4];
		}
		Screen.SetResolution(resolution.width, resolution.height, value);
	}

	public void SetResolution(float value)
	{
		if (value == 1f)
		{
			value = 0.999f;
		}
		Resolution[] resolutions = Screen.resolutions;
		Resolution resolution = resolutions[(int)(value * (float)resolutions.Length)];
		Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
	}

	public void UpdateSfxVolume(float value)
	{
		sfxVol = value;
		masterMix.FindMatchingGroups("SFX")[0].audioMixer.SetFloat("volumeSFX", 10f * Mathf.Log10(value + 0.0001f));
		SaveSetting("sfxVol");
	}

	public void UpdateMusicVolume(float value)
	{
		musicVol = value;
		masterMix.FindMatchingGroups("Music")[0].audioMixer.SetFloat("volumeMusic", 10f * Mathf.Log10(value + 0.0001f));
		SaveSetting("musicVol");
	}

	public void UpdateMasterVolume(float value)
	{
		masterVol = value;
		masterMix.FindMatchingGroups("Master")[0].audioMixer.SetFloat("volumeMaster", 10f * Mathf.Log10(value + 0.0001f));
		SaveSetting("masterVol");
	}

	public void UpdateSensitivity(float value)
	{
		SaveSetting("mouseSensitivity");
	}

	public void UpdateFOV(float value)
	{
		FOV = Mathf.Lerp(pauseSystem.FOVmin + 0.1f, pauseSystem.FOVmax, value);
		pauseSystem.mainCamera.fieldOfView = FOV;
		SaveSetting("FOV");
	}
}
