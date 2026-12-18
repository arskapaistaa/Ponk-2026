using Godot;

namespace GA.Ponk
{
	public partial class Ball : CharacterBody2D
	{
		[Export] public float Speed = 400f;

		private const float PaddleHalfHeight = 48f;

		private Vector2 _startPosition;

		public override void _Ready()
		{
			_startPosition = Position;
		}

		public override void _PhysicsProcess(double delta)
		{
			if (Velocity == Vector2.Zero)
				return;

			KinematicCollision2D collision = MoveAndCollide(Velocity * (float)delta);
			if (collision == null)
				return;

			Vector2 normal = collision.GetNormal();

			if (collision.GetCollider() is Paddle paddle && Mathf.Abs(normal.X) > 0.5f)
				BounceOffPaddle(paddle, normal);
			else
				Velocity = Velocity.Bounce(normal);
		}

		public void ServeBall(int direction)
		{
			float randomY = (float)GD.RandRange(-0.5, 0.5);
			Velocity = new Vector2(direction, randomY).Normalized() * Speed;
		}

		public void ResetBall()
		{
			Position = _startPosition;
			Velocity = Vector2.Zero;
		}

		private void BounceOffPaddle(Paddle paddle, Vector2 normal)
		{
			float hitOffset = (GlobalPosition.Y - paddle.GlobalPosition.Y) / PaddleHalfHeight;
			hitOffset = Mathf.Clamp(hitOffset, -1f, 1f);

			Velocity = new Vector2(normal.X, hitOffset * 0.75f).Normalized() * Speed;
		}
	}
}