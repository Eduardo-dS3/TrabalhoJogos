using Godot;

public partial class SpawnManager : Node3D
{
	[Export] public float InitialSpawnInterval = 1.25f;
	[Export] public float MinSpawnInterval = 0.45f;
	[Export] public float SpawnIntervalDecay = 0.02f;
	[Export] public float SpawnAheadDistance = 30.0f;
	[Export] public float RemoveBehindDistance = 24.0f;

	private readonly float[] _lanes = { -2.0f, 0.0f, 2.0f };
	private readonly RandomNumberGenerator _rng = new();

	private PackedScene _obstacleScene;
	private Player _player;
	private float _spawnTimer;
	private bool _enabled;
	private int _lastPatternA = -1;
	private int _lastPatternB = -1;

	public override void _Ready()
	{
		_rng.Randomize();
		_obstacleScene = GD.Load<PackedScene>("res://Scenes/Obstacle.tscn");
	}

	public override void _Process(double delta)
	{
		if (!_enabled || _player == null || _obstacleScene == null || !GameManager.Instance.IsPlaying)
		{
			return;
		}

		CleanupOldObstacles();

		float dt = (float)delta;
		_spawnTimer += dt;

		float runTime = GameManager.Instance.RunTimeSeconds;
		float currentInterval = Mathf.Max(MinSpawnInterval, InitialSpawnInterval - (SpawnIntervalDecay * runTime));
		if (_spawnTimer >= currentInterval)
		{
			_spawnTimer -= currentInterval;
			SpawnWave(runTime);
		}
	}

	public void RegisterPlayer(Player player)
	{
		_player = player;
	}

	public void SetEnabled(bool enabled)
	{
		_enabled = enabled;
	}

	public void ResetSpawns()
	{
		_spawnTimer = 0.0f;
		_lastPatternA = -1;
		_lastPatternB = -1;
		ClearObstacles();
	}

	public void ClearObstacles()
	{
		foreach (Node child in GetChildren())
		{
			child.QueueFree();
		}
	}

	private void SpawnWave(float runTime)
	{
		int pattern = GeneratePattern(runTime);
		float baseZ = _player.GlobalPosition.Z - SpawnAheadDistance - _rng.RandfRange(0.0f, 6.0f);

		for (int lane = 0; lane < _lanes.Length; lane++)
		{
			if ((pattern & (1 << lane)) == 0)
			{
				continue;
			}

			Obstacle obstacle = _obstacleScene.Instantiate<Obstacle>();
			AddChild(obstacle);
			obstacle.GlobalPosition = new Vector3(_lanes[lane], 0.0f, baseZ);
			obstacle.Configure(GetObstacleType(runTime), _rng.RandfRange(0.85f, 1.35f));
		}

		_lastPatternB = _lastPatternA;
		_lastPatternA = pattern;
	}

	private int GeneratePattern(float runTime)
	{
		float multiChance = Mathf.Min(0.85f, 0.28f + (runTime * 0.018f));
		int pattern = 0;

		for (int attempts = 0; attempts < 10; attempts++)
		{
			int freeLane = _rng.RandiRange(0, _lanes.Length - 1);
			int laneA = (freeLane + 1) % _lanes.Length;
			int laneB = (freeLane + 2) % _lanes.Length;

			if (_rng.Randf() < multiChance)
			{
				pattern = (1 << laneA) | (1 << laneB);
			}
			else
			{
				int lane = _rng.Randf() < 0.5f ? laneA : laneB;
				pattern = 1 << lane;
			}

			if (!(pattern == _lastPatternA && pattern == _lastPatternB))
			{
				return pattern;
			}
		}

		// Safe fallback to avoid 3 repeated patterns.
		return _lastPatternA ^ 0b111;
	}

	private Obstacle.ObstacleType GetObstacleType(float runTime)
	{
		float tallChance = Mathf.Min(0.4f, 0.12f + runTime * 0.006f);
		float wideChance = Mathf.Min(0.4f, 0.16f + runTime * 0.005f);
		float roll = _rng.Randf();

		if (roll < tallChance)
		{
			return Obstacle.ObstacleType.High;
		}

		if (roll < tallChance + wideChance)
		{
			return Obstacle.ObstacleType.Wide;
		}

		return Obstacle.ObstacleType.Normal;
	}

	private void CleanupOldObstacles()
	{
		float removeZ = _player.GlobalPosition.Z + RemoveBehindDistance;
		foreach (Node child in GetChildren())
		{
			if (child is Node3D obstacle && obstacle.GlobalPosition.Z > removeZ)
			{
				obstacle.QueueFree();
			}
		}
	}
}
