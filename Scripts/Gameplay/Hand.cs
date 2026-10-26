using Godot;
using System;

public partial class Hand : Container
{
	[Export] private PackedScene TestCard;

	[Export] public Curve HandCurve { get; set; }
	[Export] public Curve RotationCurve { get; set; }


	[Export] public int MaxRotationDegrees { get; set; } = 5;
	[Export] public int XSeperation { get; set; } = 10;
	[Export] public int YMinimum { get; set; } = 0;
	[Export] public int YMaximum { get; set; } = 15;

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}

	public void Draw()
	{
		//SpawnCards.SpawnCard
	}
}
