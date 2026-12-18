using Godot;

namespace GA.Ponk
{
	public partial class Game : Node2D
	{
		[Export] private Ball _ball;
		[Export] private Label _scoreLabel;
		[Export] private Label _statusLabel;
		[Export] private TextureRect _brazil;

		private bool _ballInPlay = false;
		private bool _gameOver = false;
		private int _serveDirection = 1;

		public override void _Ready()
		{
			UpdateScoreLabel();
			_statusLabel.Text = "Press Space to serve";
		}

		public override void _Process(double delta)
		{
			if (_ballInPlay)
			{
				CheckForGoal();
			}
			else if (_gameOver && Input.IsActionJustPressed("ui_accept"))
			{
				GameManager.Instance.ResetGame();
				UpdateScoreLabel();
				_gameOver = false;
				_statusLabel.Text = "Press Space to serve";
			}
			else if (!_gameOver && Input.IsActionJustPressed("ui_accept"))
			{
				_ball.ServeBall(_serveDirection);
				_statusLabel.Text = "";
				_ballInPlay = true;
			}

			// Google Brazil - Germany 2014
			// In the Rocket League community, when the score reaches 7-1, the leading team usually spams "BRAZIIIL"
			if ((GameManager.Instance.LeftScore == 7 && GameManager.Instance.RightScore == 1) || (GameManager.Instance.LeftScore == 1 && GameManager.Instance.RightScore == 7))
			{
				_brazil.Visible = true;
			}
			else
				_brazil.Visible = false;
			
			CheckForWin();
		}

		private void CheckForGoal()
		{
			float screenWidth = GetViewport().GetVisibleRect().Size.X;

			if (_ball.GlobalPosition.X < 0f)
				Goal(false);
			else if (_ball.GlobalPosition.X > screenWidth)
				Goal(true);
		}

		private void Goal(bool leftPlayerScored)
		{
			GameManager.Instance.AddPoint(leftPlayerScored);
			UpdateScoreLabel();

			_ball.ResetBall();
			_ballInPlay = false;

			_serveDirection = leftPlayerScored ? 1 : -1;
			_statusLabel.Text = "Press Space to serve";
		}

		private void UpdateScoreLabel()
		{
			string leftScore;
			if (GameManager.Instance.LeftScore < 10)
				leftScore = "0" + GameManager.Instance.LeftScore;
			else
				leftScore = GameManager.Instance.LeftScore.ToString();

			string rightScore;
			if (GameManager.Instance.RightScore < 10)
				rightScore = "0" + GameManager.Instance.RightScore;
			else
				rightScore = GameManager.Instance.RightScore.ToString();

			_scoreLabel.Text = leftScore + "    :    " + rightScore;
		}
		private void CheckForWin()
		{
			if (GameManager.Instance.LeftScore >= 10 || GameManager.Instance.RightScore >= 10)
			{
				_statusLabel.Text = "Game Over\nPress Space to Restart";
				_ballInPlay = false;
				_gameOver = true;
			}
		}
	}
}