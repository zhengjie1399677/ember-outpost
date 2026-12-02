using Godot;

namespace EmberOutpost.Player;

/// <summary>
/// Basic top-down 3D player movement controller on the XZ plane.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
	[Export]
	public float MoveSpeed { get; set; } = 7.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Vector3 velocity = Velocity;

		if (input != Vector2.Zero)
		{
			Vector3 direction = new Vector3(input.X, 0.0f, input.Y).Normalized();
			velocity.X = direction.X * MoveSpeed;
			velocity.Z = direction.Z * MoveSpeed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0.0f, MoveSpeed);
			velocity.Z = Mathf.MoveToward(velocity.Z, 0.0f, MoveSpeed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
