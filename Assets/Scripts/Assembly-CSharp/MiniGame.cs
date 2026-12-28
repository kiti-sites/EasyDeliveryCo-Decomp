using UnityEngine;

public abstract class MiniGame : MonoBehaviour
{
	public class BtnInput
	{
		public bool a;

		public bool b;

		public bool up;

		public bool down;

		public bool left;

		public bool right;

		public bool start;

		public bool select;

		public bool[] input = new bool[8];

		public BtnInput()
		{
			for (int i = 0; i < input.Length; i++)
			{
				input[i] = false;
			}
			SetBools();
		}

		private BtnInput(BtnInput other)
		{
			for (int i = 0; i < input.Length; i++)
			{
				input[i] = other.input[i];
			}
			SetBools();
		}

		public void SetBools()
		{
			a = input[0];
			b = input[1];
			up = input[2];
			down = input[3];
			left = input[4];
			right = input[5];
			start = input[6];
			select = input[7];
		}

		public BtnInput copy()
		{
			return new BtnInput(this);
		}
	}

	[HideInInspector]
	public MiniRenderer R;

	[SerializeField]
	private ButtonMap buttonMap;

	public bool isSelected;

	public BtnInput btn;

	public BtnInput pbtn;

	private int gameState;

	[HideInInspector]
	public int frameCount;

	private bool willPause;

	private void Init(MiniRenderer mr)
	{
		R = mr;
		btn = new BtnInput();
		pbtn = btn.copy();
	}

	private void Update()
	{
		if (!isSelected)
		{
			return;
		}
		KeyCode[][] array = buttonMap.ToArray();
		for (int i = 0; i < btn.input.Length; i++)
		{
			bool flag = false;
			for (int j = 0; j < array[i].Length; j++)
			{
				flag |= Input.GetKey(array[i][j]);
			}
			btn.input[i] = flag;
		}
		btn.SetBools();
	}

	private void FrameUpdate()
	{
		if (gameState == 0)
		{
			frameCount++;
			Title();
			R.Display();
			if ((btn.start && !pbtn.start) || (btn.a && !pbtn.a) || (btn.b && !pbtn.b))
			{
				StartGame();
			}
		}
		else if (gameState == 1)
		{
			frameCount++;
			Draw();
			if (willPause || (btn.start && !pbtn.start))
			{
				willPause = false;
				int layer = R.lget();
				R.lset(9);
				R.put("pause", 12f, 20f);
				R.lset(layer);
				gameState = 2;
			}
			R.Display();
		}
		else if ((btn.start && !pbtn.start) || (btn.a && !pbtn.a) || (btn.b && !pbtn.b))
		{
			gameState--;
		}
		pbtn = btn.copy();
	}

	public void Pause()
	{
		if (gameState == 1)
		{
			willPause = true;
		}
	}

	public void StartGame()
	{
		gameState = 1;
		NewGame();
	}

	public void GameOver()
	{
		gameState = 0;
	}

	public abstract void NewGame();

	public abstract void Title();

	public abstract void Draw();
}
