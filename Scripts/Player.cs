using Godot;

public partial class Player : CharacterBody3D
{
	[Export]
	public float Speed { get; set; } = 5.0f;
	[Export]
	public float JumpVelocity { get; set; } = 4.5f;
	[Export]
	public float MouseSensitivity { get; set; } = 0.002f;

	private Node3D _head;
	private float _gravity;

	public override void _Ready()
	{
		_head = GetNode<Node3D>("Head");
		_gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			RotateY(-motion.Relative.X * MouseSensitivity);

			Vector3 rot = _head.Rotation;
			rot.X -= motion.Relative.Y * MouseSensitivity;
			rot.X = Mathf.Clamp(rot.X, Mathf.DegToRad(-89f), Mathf.DegToRad(89f));
			_head.Rotation = rot;
		}

		if (@event.IsActionPressed("ui_cancel"))
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;
		Vector3 vel = Velocity;

		if (!IsOnFloor())
		{
			vel.Y -= _gravity * dt;
		}

		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			vel.Y = JumpVelocity;
		}

		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			vel.X = direction.X * Speed;
			vel.Z = direction.Z * Speed;
		}
		else
		{
			vel.X = Mathf.MoveToward(vel.X, 0f, Speed);
			vel.Z = Mathf.MoveToward(vel.Z, 0f, Speed);
		}

		Velocity = vel;
		MoveAndSlide();
	}
}
