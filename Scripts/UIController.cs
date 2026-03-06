using Godot;

public partial class UIController : CanvasLayer
{
	private Label _scoreLabel;
	private Label _speedLabel;
	private Label _gameOverLabel;
	private Button _startButton;
	private Button _restartButton;

	public override void _Ready()
	{
		_scoreLabel = GetNode<Label>("ScoreLabel");
		_speedLabel = GetNode<Label>("SpeedLabel");
		_gameOverLabel = GetNode<Label>("GameOverLabel");
		_startButton = GetNode<Button>("StartButton");
		_restartButton = GetNode<Button>("RestartButton");

		_startButton.Pressed += OnStartPressed;
		_restartButton.Pressed += OnRestartPressed;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.ScoreChanged += OnScoreChanged;
			GameManager.Instance.SpeedChanged += OnSpeedChanged;
			GameManager.Instance.StateChanged += OnStateChanged;
			GameManager.Instance.GameOverTriggered += OnGameOverTriggered;

			OnScoreChanged(GameManager.Instance.CurrentScore);
			OnSpeedChanged(GameManager.Instance.CurrentSpeed);
			OnStateChanged((int)GameManager.Instance.State);
		}
	}

	public override void _ExitTree()
	{
		_startButton.Pressed -= OnStartPressed;
		_restartButton.Pressed -= OnRestartPressed;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.ScoreChanged -= OnScoreChanged;
			GameManager.Instance.SpeedChanged -= OnSpeedChanged;
			GameManager.Instance.StateChanged -= OnStateChanged;
			GameManager.Instance.GameOverTriggered -= OnGameOverTriggered;
		}
	}

	private void OnStartPressed()
	{
		GameManager.Instance?.StartGame();
	}

	private void OnRestartPressed()
	{
		GameManager.Instance?.RestartGame();
	}

	private void OnScoreChanged(int newScore)
	{
		_scoreLabel.Text = $"Score: {newScore}";
	}

	private void OnSpeedChanged(float newSpeed)
	{
		_speedLabel.Text = $"Velocidade: {newSpeed:0.0}";
	}

	private void OnStateChanged(int newState)
	{
		GameManager.RunState state = (GameManager.RunState)newState;
		_startButton.Visible = state == GameManager.RunState.WaitingToStart;
		_restartButton.Visible = state == GameManager.RunState.GameOver;
		_gameOverLabel.Visible = state == GameManager.RunState.GameOver;
	}

	private void OnGameOverTriggered()
	{
		_gameOverLabel.Visible = true;
		_restartButton.Visible = true;
	}
}
