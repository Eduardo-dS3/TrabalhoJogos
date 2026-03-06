using Godot;

public partial class Main : Node3D
{
	public override void _Ready()
	{
		Player player = GetNode<Player>("Player");
		SpawnManager spawnManager = GetNode<SpawnManager>("ObstacleRoot");

		GameManager.Instance?.RegisterLevel(player, spawnManager);
	}
}
