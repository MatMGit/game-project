using Godot;
using System;

public partial class SceneLoader : Node
{
	[Signal] delegate void ProgressChanged(float progress);
	[Signal] delegate void LoadFinished;

	public PackedScene LoadingScreen = null;
	public PackedScene LoadingResource;
	public String ScenePath;
	public Array Progress;
	public bool UseSubThreads = true;

	public override void _Ready()
	{
		set_process(false)
	}

	public void LoadScene(String scenePath)
	{
		public var newLoadingScreen = LoadingScreen.Instantiate<>(); // idk type
		newLoadingScreen.ScenePath = scenePath; 
		AddChild(newLoadingScreen);
		ProgressChanged.connect(newLoadingScreen.OnProgressChanged);
		LoadFinished.connect(newLoadingScreen.OnLoadFinished);

		await.newLoadingScreen.LoadingScreenReady;

		StartLoad();
	}
	public void StartLoad()
	{
		public var State = ResourceLoader.LoadThreadedRequest(ScenePath, "", UseSubThreads); // idk type
		if (state == OK) { set_process(true) };
	}
	public override void _Process()
	{
		var loadStatus = ResourceLoader.LoadThreadedGetStatus(ScenePath, Progress)
		ProgressChanged.emit(progress[0])
		switch (loadStatus)
		{
			case ResourceLoader.ThreadLoadInvalidResource, ResourceLoader.ThreadLoadFailed: 
				set_process(false);
			case ResourceLoader.ThreadLoadLoaded: 
				LoadedResource = ResourceLoader,LoadThreadedGet(ScenePath);
				GetTree().ChangeScenetoPacked(LoadedResource);
				LoadFinished.emit;
			default: return null;
		};
	}
}
