using Godot;
using System;

public partial class SceneLoader : Node
{
	[Signal]
	public delegate void ProgressChangedEventHandler(float progress);

	[Signal]
	public delegate void LoadFinishedEventHandler();

	// Assign this before calling LoadScene. The loading screen is expected to
	// expose ScenePath, emit LoadingScreenReady, and implement the two handlers.
	public PackedScene LoadingScreen { get; set; }
	public PackedScene LoadingResource { get; private set; }
	public string ScenePath { get; private set; } = string.Empty;
	public Godot.Collections.Array Progress { get; } = new();
	public bool UseSubThreads { get; set; } = true;

	private Node _loadingScreenInstance;

	public override void _Ready()
	{
		SetProcess(false);
	}

	public async void LoadScene(string scenePath)
	{
		if (string.IsNullOrWhiteSpace(scenePath))
		{
			GD.PushError("SceneLoader.LoadScene was given an empty scene path.");
			return;
		}

		if (LoadingScreen == null)
		{
			GD.PushError("SceneLoader.LoadingScreen has not been assigned.");
			return;
		}

		ScenePath = scenePath;
		_loadingScreenInstance = LoadingScreen.Instantiate();
		_loadingScreenInstance.Set("ScenePath", ScenePath);
		AddChild(_loadingScreenInstance);

		Connect("ProgressChanged", new Callable(_loadingScreenInstance, "OnProgressChanged"));
		Connect("LoadFinished", new Callable(_loadingScreenInstance, "OnLoadFinished"));

		await ToSignal(_loadingScreenInstance, "LoadingScreenReady");
		StartLoad();
	}

	public void StartLoad()
	{
		Error requestResult = ResourceLoader.LoadThreadedRequest(ScenePath, "", UseSubThreads);
		if (requestResult == Error.Ok)
		{
			SetProcess(true);
		}
		else
		{
			SetProcess(false);
			GD.PushError($"Could not start loading '{ScenePath}': {requestResult}.");
		}
	}

	public override void _Process(double delta)
	{
		Progress.Clear();
		ResourceLoader.ThreadLoadStatus loadStatus =
			ResourceLoader.LoadThreadedGetStatus(ScenePath, Progress);

		if (Progress.Count > 0)
		{
			EmitSignal("ProgressChanged", Progress[0].AsSingle());
		}

		switch (loadStatus)
		{
			case ResourceLoader.ThreadLoadStatus.InvalidResource:
			case ResourceLoader.ThreadLoadStatus.Failed:
				SetProcess(false);
				GD.PushError($"Loading '{ScenePath}' failed (status: {loadStatus}).");
				break;

			case ResourceLoader.ThreadLoadStatus.Loaded:
				LoadingResource = ResourceLoader.LoadThreadedGet(ScenePath) as PackedScene;
				SetProcess(false);

				if (LoadingResource == null)
				{
					GD.PushError($"Loaded resource '{ScenePath}' is not a PackedScene.");
					break;
				}

				Error changeResult = GetTree().ChangeSceneToPacked(LoadingResource);
				if (changeResult != Error.Ok)
				{
					GD.PushError($"Could not change to scene '{ScenePath}': {changeResult}.");
					break;
				}

				EmitSignal("LoadFinished");
				break;

			case ResourceLoader.ThreadLoadStatus.InProgress:
				break;
		}
	}
}
