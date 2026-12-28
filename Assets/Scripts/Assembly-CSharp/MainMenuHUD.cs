using UnityEngine;

public class MainMenuHUD : MonoBehaviour
{
	private MiniRenderer R;

	public void Init(MiniRenderer R)
	{
		this.R = R;
	}

	public void FrameUpdate()
	{
		Vector2 vector = new Vector2(0f, R.height - 32);
		R.put("delivery game\nv0.1", vector.x, vector.y - 128f);
		R.put("hold any button to start", vector.x, vector.y);
		R.Display();
	}
}
