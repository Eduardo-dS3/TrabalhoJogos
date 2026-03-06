using Godot;

public partial class Obstacle : StaticBody3D
{
	public enum ObstacleType
	{
		Normal,
		Wide,
		High
	}

	private MeshInstance3D _meshInstance;
	private CollisionShape3D _collisionShape;
	private BoxMesh _boxMesh;
	private BoxShape3D _boxShape;
	private ObstacleType _currentType = ObstacleType.Normal;
	private float _currentScale = 1.0f;

	public override void _Ready()
	{
		AddToGroup("obstacle");

		_meshInstance = GetNode<MeshInstance3D>("MeshInstance3D");
		_collisionShape = GetNode<CollisionShape3D>("CollisionShape3D");

		// Duplicate resources so each obstacle can change size independently.
		_boxMesh = ((BoxMesh)_meshInstance.Mesh).Duplicate() as BoxMesh;
		_boxShape = ((BoxShape3D)_collisionShape.Shape).Duplicate() as BoxShape3D;
		_meshInstance.Mesh = _boxMesh;
		_collisionShape.Shape = _boxShape;

		ApplyCurrentSetup();
	}

	public void Configure(ObstacleType type, float scaleFactor)
	{
		_currentType = type;
		_currentScale = scaleFactor;

		if (_boxMesh == null || _boxShape == null)
		{
			return;
		}

		ApplyCurrentSetup();
	}

	private void ApplyCurrentSetup()
	{
		Vector3 baseSize = _currentType switch
		{
			ObstacleType.Wide => new Vector3(2.2f, 1.0f, 1.25f),
			ObstacleType.High => new Vector3(1.0f, 2.2f, 1.0f),
			_ => Vector3.One
		};

		Vector3 finalSize = baseSize * _currentScale;
		_boxMesh.Size = finalSize;
		_boxShape.Size = finalSize;

		float halfHeight = finalSize.Y * 0.5f;
		_meshInstance.Position = new Vector3(0.0f, halfHeight, 0.0f);
		_collisionShape.Position = new Vector3(0.0f, halfHeight, 0.0f);
	}
}
