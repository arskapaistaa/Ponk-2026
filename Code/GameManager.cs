using Godot;

namespace GA.Ponk
{
	public partial class GameManager : Node
	{
		public static GameManager Instance { get; private set; }

		public int LeftScore { get; private set; }
		public int RightScore { get; private set; }

		public GameManager()
		{
			if (Instance == null)
			{
				Instance = this;
			}
			else if (Instance != this)
			{
				QueueFree();
				return;
			}
		}

		public void AddPoint(bool leftScored)
		{
			if (leftScored)
			{
				LeftScore++;
			}
			else
			{
				RightScore++;
			}
		}

		public void ResetGame()
		{
			LeftScore = 0;
			RightScore = 0;
		}
	}
}