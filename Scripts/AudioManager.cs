using Godot;

public partial class AudioManager : Node
{
	public static AudioManager Instance { get; private set; }

	[Export] public float MusicVolumeDb = -22.0f;
	[Export] public float SfxVolumeDb = -10.0f;

	private AudioStreamPlayer _musicPlayer;
	private AudioStreamGeneratorPlayback _musicPlayback;
	private float _musicPhase;
	private int _musicMixRate = 44100;

	public override void _Ready()
	{
		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this;
		InitializeMusic();
	}

	public override void _Process(double delta)
	{
		FillMusicBuffer();
	}

	public void PlayButton()
	{
		PlayTone(740.0f, 0.09f, 0.20f);
	}

	public void PlayScore()
	{
		PlayTone(980.0f, 0.07f, 0.14f);
	}

	public void PlayCollision()
	{
		PlayTone(180.0f, 0.22f, 0.40f);
	}

	public void PlayGameOver()
	{
		PlayTone(240.0f, 0.16f, 0.25f);
		PlayTone(170.0f, 0.25f, 0.25f);
	}

	private void InitializeMusic()
	{
		_musicPlayer = new AudioStreamPlayer();
		AddChild(_musicPlayer);

		AudioStreamGenerator stream = new AudioStreamGenerator();
		stream.MixRate = _musicMixRate;
		stream.BufferLength = 0.5f;

		_musicPlayer.Stream = stream;
		_musicPlayer.VolumeDb = MusicVolumeDb;
		_musicPlayer.Play();
		_musicPlayback = (AudioStreamGeneratorPlayback)_musicPlayer.GetStreamPlayback();
	}

	private void FillMusicBuffer()
	{
		if (_musicPlayback == null)
		{
			return;
		}

		int framesToFill = _musicPlayback.GetFramesAvailable();
		for (int i = 0; i < framesToFill; i++)
		{
			float sampleA = Mathf.Sin(_musicPhase * Mathf.Tau) * 0.06f;
			float sampleB = Mathf.Sin((_musicPhase * 0.5f) * Mathf.Tau) * 0.04f;
			float sample = sampleA + sampleB;

			_musicPlayback.PushFrame(new Vector2(sample, sample));
			_musicPhase += 220.0f / _musicMixRate;

			if (_musicPhase >= 1.0f)
			{
				_musicPhase -= 1.0f;
			}
		}
	}

	private void PlayTone(float frequency, float durationSeconds, float amplitude)
	{
		AudioStreamPlayer sfxPlayer = new AudioStreamPlayer();
		AddChild(sfxPlayer);
		sfxPlayer.VolumeDb = SfxVolumeDb;

		AudioStreamGenerator stream = new AudioStreamGenerator();
		stream.MixRate = 44100;
		stream.BufferLength = Mathf.Max(0.12f, durationSeconds + 0.08f);
		sfxPlayer.Stream = stream;
		sfxPlayer.Play();

		AudioStreamGeneratorPlayback playback = (AudioStreamGeneratorPlayback)sfxPlayer.GetStreamPlayback();
		int sampleCount = Mathf.CeilToInt(stream.MixRate * durationSeconds);
		float phase = 0.0f;

		for (int i = 0; i < sampleCount; i++)
		{
			float envelope = 1.0f - (i / (float)sampleCount);
			float sample = Mathf.Sin(phase * Mathf.Tau) * amplitude * envelope;
			playback.PushFrame(new Vector2(sample, sample));

			phase += frequency / stream.MixRate;
			if (phase >= 1.0f)
			{
				phase -= 1.0f;
			}
		}

		SceneTreeTimer timer = GetTree().CreateTimer(durationSeconds + 0.2f);
		timer.Timeout += () => sfxPlayer.QueueFree();
	}
}
