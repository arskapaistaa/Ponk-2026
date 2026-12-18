using Godot;

namespace GA.Ponk
{
	public partial class Paddle : CharacterBody2D
	{
		[Export] public string UpAction = "up";
		[Export] public string DownAction = "down";
		[Export] public float Speed = 420f;

		private Vector2 _startPosition;

		public override void _Ready()
		{
			_startPosition = Position;
			MotionMode = MotionModeEnum.Floating;
		}

		public override void _PhysicsProcess(double delta)
		{
			float direction = Input.GetAxis(UpAction, DownAction);
			Velocity = new Vector2(0f, direction * Speed);
			MoveAndSlide();

			Position = new Vector2(_startPosition.X, Position.Y);
		}
	}
}