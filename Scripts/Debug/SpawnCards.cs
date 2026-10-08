using Godot;
using System;

public partial class SpawnCards : Node2D
{
	[Export] private PackedScene cardVisuals;
	public override void _Ready()
	{
	}

	public void _on_button_pressed()
	{
		Node2D NewCard = cardVisuals.Instantiate<Node2D>();
		AddChild(NewCard);
	}
}