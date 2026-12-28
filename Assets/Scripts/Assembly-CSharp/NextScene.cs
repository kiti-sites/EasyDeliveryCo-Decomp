using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
	public void LoadNextScene(InputAction.CallbackContext context)
	{
		if (context.performed && !PauseSystem.paused)
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
		}
	}
}
