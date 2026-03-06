using Godot;

public partial class GameManager : Node
{
	public enum RunState
	{
		WaitingToStart,
		Playing,
		GameOver
	}

	public static GameManager Instance { get; private set; }

	[Signal] public delegate void ScoreChangedEventHandler(int newScore);
	[Signal] public delegate void SpeedChangedEventHandler(float newSpeed);
	[Signal] public delegate void StateChangedEventHandler(int newState);
	[Signal] public delegate void GameOverTriggeredEventHandler();
	[Signal] public delegate void RunStartedEventHandler();

	public int CurrentScore { get; private set; }
	public RunState State { get; private set; } = RunState.WaitingToStart;
	public bool IsGameOver => State == RunState.GameOver;
	public bool IsPlaying => State == RunState.Playing;
	public float CurrentSpeed { get; private set; }
	public float RunTimeSeconds { get; private set; }

	[ExportGroup("Speed")]
	[Export] public float BaseSpeed = 10.0f;
	[Export] public float AccelerationRate = 0.2f;

	private Player _player;
	private SpawnManager _spawnManager;
	private float _scoreAccumulator;
	private int _lastScoreSfxMark;

	public override void _Ready()
	{
		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this;
		ResetRunData();
		State = RunState.WaitingToStart;
		EmitSignal(SignalName.StateChanged, (int)State);
	}

	public override void _Process(double delta)
	{
		if (!IsPlaying)
		{
			return;
		}

		float dt = (float)delta;
		RunTimeSeconds += dt;

		float newSpeed = BaseSpeed + (AccelerationRate * RunTimeSeconds);
		if (!Mathf.IsEqualApprox(newSpeed, CurrentSpeed))
		{
			CurrentSpeed = newSpeed;
			EmitSignal(SignalName.SpeedChanged, CurrentSpeed);
		}

		_scoreAccumulator += dt * 6.0f;
		while (_scoreAccumulator >= 1.0f)
		{
			_scoreAccumulator -= 1.0f;
			CurrentScore += 1;
			EmitSignal(SignalName.ScoreChanged, CurrentScore);

			int scoreSfxMark = CurrentScore / 5;
			if (scoreSfxMark > _lastScoreSfxMark)
			{
				_lastScoreSfxMark = scoreSfxMark;
				AudioManager.Instance?.PlayScore();
			}
		}
	}

	public void RegisterLevel(Player player, SpawnManager spawnManager)
	{
		_player = player;
		_spawnManager = spawnManager;
		_spawnManager?.RegisterPlayer(_player);
		ResetToWaitingState();
	}

	public void StartGame()
	{
		if (_player == null || _spawnManager == null)
		{
			return;
		}

		AudioManager.Instance?.PlayButton();
		ResetRunData();
		_player.ResetPlayer();
		_spawnManager.ResetSpawns();
		_spawnManager.SetEnabled(true);

		State = RunState.Playing;
		EmitSignal(SignalName.StateChanged, (int)State);
		EmitSignal(SignalName.ScoreChanged, CurrentScore);
		EmitSignal(SignalName.SpeedChanged, CurrentSpeed);
		EmitSignal(SignalName.RunStarted);
	}

	public void RestartGame()
	{
		StartGame();
	}

	public void ResetToWaitingState()
	{
		if (_player != null)
		{
			_player.ResetPlayer();
		}

		ResetRunData();
		_spawnManager?.ResetSpawns();
		_spawnManager?.SetEnabled(false);

		State = RunState.WaitingToStart;
		EmitSignal(SignalName.StateChanged, (int)State);
		EmitSignal(SignalName.ScoreChanged, CurrentScore);
		EmitSignal(SignalName.SpeedChanged, CurrentSpeed);
	}

	public void OnPlayerHitObstacle()
	{
		if (!IsPlaying)
		{
			return;
		}

		AudioManager.Instance?.PlayCollision();
		TriggerGameOver();
	}

	public void TriggerGameOver()
	{
		if (State == RunState.GameOver)
		{
			return;
		}

		State = RunState.GameOver;
		_spawnManager?.SetEnabled(false);
		AudioManager.Instance?.PlayGameOver();

		EmitSignal(SignalName.StateChanged, (int)State);
		EmitSignal(SignalName.GameOverTriggered);
	}

	private void ResetRunData()
	{
		CurrentScore = 0;
		CurrentSpeed = BaseSpeed;
		RunTimeSeconds = 0.0f;
		_scoreAccumulator = 0.0f;
		_lastScoreSfxMark = 0;
	}
}
