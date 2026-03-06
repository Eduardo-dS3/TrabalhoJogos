using Godot;

public partial class Player : CharacterBody3D
{
	[Export] public float LateralSpeed = 8.0f;
	[Export] public float MaxLateralPosition = 3.0f;

	private float _gravity;
	private Vector3 _initialPosition;

	public override void _Ready()
	{
		_gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
		_initialPosition = GlobalPosition;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
		{
			Velocity = Vector3.Zero;
			return;
		}

		Vector3 velocity = Velocity;
		velocity.Z = -GameManager.Instance.CurrentSpeed;

		float lateralInput = Input.GetAxis("ui_left", "ui_right");
		float targetLateralVelocity = lateralInput * LateralSpeed;
		velocity.X = Mathf.Lerp(velocity.X, targetLateralVelocity, (float)delta * 10.0f);

		if (!IsOnFloor())
		{
			velocity.Y -= _gravity * (float)delta;
		}
		else
		{
			velocity.Y = 0.0f;
		}

		Velocity = velocity;
		MoveAndSlide();

		Vector3 clampedPosition = GlobalPosition;
		clampedPosition.X = Mathf.Clamp(clampedPosition.X, -MaxLateralPosition, MaxLateralPosition);
		GlobalPosition = clampedPosition;

		CheckObstacleCollision();
	}

	public void ResetPlayer()
	{
		GlobalPosition = _initialPosition;
		Velocity = Vector3.Zero;
	}

	private void CheckObstacleCollision()
	{
		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision3D collision = GetSlideCollision(i);
			if (collision.GetCollider() is Node colliderNode && colliderNode.IsInGroup("obstacle"))
			{
				GameManager.Instance?.OnPlayerHitObstacle();
				return;
			}
		}
	}
}
